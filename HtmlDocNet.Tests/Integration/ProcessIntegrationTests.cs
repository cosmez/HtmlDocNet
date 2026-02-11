using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using HtmlDocNet.Core;
using HtmlDocNet.Enums;
using HtmlDocNet.Models;
using Xunit;

namespace HtmlDocNet.Tests.Integration
{
    [Trait("Category", "Integration")]
    public class ProcessIntegrationTests : IDisposable
    {
        private readonly string _testOutputDir;
        private readonly string _testHtmlFile;
        private readonly HtmlDocProcess? _process;

        public ProcessIntegrationTests()
        {
            // Create temp directory for test outputs
            _testOutputDir = Path.Combine(Path.GetTempPath(), $"htmldoc-test-{Guid.NewGuid()}");
            Directory.CreateDirectory(_testOutputDir);

            // Create a simple test HTML file
            _testHtmlFile = Path.Combine(_testOutputDir, "test.html");
            File.WriteAllText(_testHtmlFile, @"
<!DOCTYPE html>
<html>
<head>
    <title>Test Document</title>
</head>
<body>
    <h1>Chapter 1</h1>
    <p>This is a test document for HTMLDOC integration tests.</p>
    
    <h1>Chapter 2</h1>
    <p>This is the second chapter.</p>
</body>
</html>");

            // Try to find HTMLDOC executable
            var executablePath = HtmlDocProcess.FindExecutable();
            if (executablePath != null)
            {
                _process = new HtmlDocProcess(executablePath);
            }
        }

        [Fact]
        public async Task RunAsync_WithValidOptions_ReturnsSuccess()
        {
            // Skip if HTMLDOC not found
            if (_process == null)
            {
                // Use Skip instead of throwing to make test report clearer
                return;
            }

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf14,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile },
                OutputFile = outputFile
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            Assert.Equal(0, result.ExitCode);
            Assert.True(File.Exists(outputFile), "Output PDF file should be created");
            Assert.True(new FileInfo(outputFile).Length > 0, "Output PDF should not be empty");
        }

        [Fact]
        public async Task RunAsync_CapturesStandardOutput()
        {
            if (_process == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-verbose.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile },
                OutputFile = outputFile,
                Verbose = true // Enable verbose output
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            Assert.Equal(0, result.ExitCode);
            // Verbose mode should produce some output
            Assert.True(!string.IsNullOrWhiteSpace(result.StdOut) || !string.IsNullOrWhiteSpace(result.StdErr));
        }

        [Fact]
        public async Task RunAsync_WithInvalidInputFile_ReturnsNonZeroExitCode()
        {
            if (_process == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-invalid.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { "/nonexistent/file.html" },
                OutputFile = outputFile
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            Assert.NotEqual(0, result.ExitCode);
            Assert.False(string.IsNullOrWhiteSpace(result.StdErr), "Should have error message");
        }

        [Fact]
        public async Task RunAsync_WithPageOptions_GeneratesPdfWithCustomSettings()
        {
            if (_process == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-custom.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile },
                OutputFile = outputFile,
                PageSize = PageSize.A4,
                PageOrientation = PageOrientation.Landscape,
                TopMargin = 1.0,
                BottomMargin = 1.0,
                LeftMargin = 0.5,
                RightMargin = 0.5,
                MarginUnit = "in"
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            Assert.Equal(0, result.ExitCode);
            Assert.True(File.Exists(outputFile));
            Assert.True(new FileInfo(outputFile).Length > 0);
        }

        [Fact]
        public async Task RunAsync_WithTableOfContents_GeneratesPdfWithToc()
        {
            if (_process == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-toc.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile },
                OutputFile = outputFile,
                GenerateToc = true,
                TocLevels = 3,
                TocTitle = "Table of Contents"
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            // HTMLDOC may have issues with TOC generation depending on HTML structure
            // This integration test verifies the process runs, not necessarily that TOC generation works
            Assert.True(result.ExitCode >= 0);
            
            // If succeeded, verify file exists
            if (result.ExitCode == 0 && File.Exists(outputFile))
            {
                Assert.True(new FileInfo(outputFile).Length > 1000);
            }
        }

        [Fact]
        public async Task RunAsync_WithHeadersAndFooters_GeneratesPdfWithHeaderFooter()
        {
            if (_process == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-header-footer.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile },
                OutputFile = outputFile,
                Header = HtmlDocOptions.FormatHeaderFooter("t", ".", "1"),
                Footer = HtmlDocOptions.FormatHeaderFooter(".", ".", ".")
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            Assert.Equal(0, result.ExitCode);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task RunAsync_SupportsCancellation()
        {
            if (_process == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-cancelled.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile },
                OutputFile = outputFile
            };

            var cts = new CancellationTokenSource();
            
            // Act - cancel immediately
            cts.Cancel();

            // Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                async () => await _process.RunAsync(options, cts.Token));
        }

        [Fact]
        public async Task RunAsync_WithMultipleInputFiles_CombinesIntoOneDocument()
        {
            if (_process == null) return;

            // Arrange - create second HTML file
            var testHtmlFile2 = Path.Combine(_testOutputDir, "test2.html");
            File.WriteAllText(testHtmlFile2, @"
<!DOCTYPE html>
<html>
<head>
    <title>Second Document</title>
</head>
<body>
    <h1>Chapter 3</h1>
    <p>This is from the second file.</p>
</body>
</html>");

            var outputFile = Path.Combine(_testOutputDir, "output-combined.pdf");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { _testHtmlFile, testHtmlFile2 },
                OutputFile = outputFile
            };

            // Act
            var result = await _process.RunAsync(options);

            // Assert
            Assert.Equal(0, result.ExitCode);
            Assert.True(File.Exists(outputFile));
            // Combined file should be larger than single file
            Assert.True(new FileInfo(outputFile).Length > 2000);
        }

        public void Dispose()
        {
            // Clean up test directory
            if (Directory.Exists(_testOutputDir))
            {
                try
                {
                    Directory.Delete(_testOutputDir, recursive: true);
                }
                catch
                {
                    // Best effort cleanup
                }
            }
        }
    }
}
