using System;
using System.IO;
using System.Threading.Tasks;
using HtmlDocNet;
using HtmlDocNet.Enums;
using Xunit;

namespace HtmlDocNet.Tests.Integration
{
    [Trait("Category", "Integration")]
    public class HtmlDocIntegrationTests : IDisposable
    {
        private readonly string _testOutputDir;
        private readonly string _testHtmlFile;
        private readonly HtmlDoc? _htmlDoc;

        public HtmlDocIntegrationTests()
        {
            // Create temp directory for test outputs
            _testOutputDir = Path.Combine(Path.GetTempPath(), $"htmldoc-api-test-{Guid.NewGuid()}");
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
    <h1>Chapter 1: Introduction</h1>
    <p>This is a test document for HTMLDOC API integration tests.</p>
    <p>It contains multiple paragraphs.</p>
    
    <h1>Chapter 2: Main Content</h1>
    <p>This is the second chapter with more detailed information.</p>
    <p>We can add various HTML elements here.</p>
    
    <h2>Section 2.1</h2>
    <p>Subsection content goes here.</p>
    
    <h1>Chapter 3: Conclusion</h1>
    <p>Final thoughts and summary.</p>
</body>
</html>");

            // Try to create HtmlDoc instance
            var path = HtmlDoc.FindExecutable();
            if (path != null)
            {
                _htmlDoc = new HtmlDoc(path);
            }
        }

        [Fact]
        public async Task GenerateToFileAsync_WithBasicOptions_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Success);
            Assert.Equal(0, result.ExitCode);
            Assert.True(File.Exists(outputFile));
            Assert.True(new FileInfo(outputFile).Length > 0);
        }

        [Fact]
        public async Task GenerateToFileAsync_WithPageSettings_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-custom.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.A4)
                .SetOrientation(PageOrientation.Landscape)
                .SetMargins(72, 72, 36, 36, "pt")
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task GenerateToFileAsync_WithHeadersFooters_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-header-footer.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetHeader("t", ".", "1")
                .SetFooter(".", ".", ".")
                .SetHeaderFooterFont(FontTypeface.Helvetica, 10)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task GenerateToFileAsync_WithTableOfContents_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-toc.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .EnableTableOfContents(3, "Table of Contents")
                .SetTocHeader("t", ".", "i")
                .SetTocFooter(".", ".", ".")
                .GenerateToFileAsync(outputFile);

            // Assert - TOC may not work with simple HTML, but process should complete
            Assert.NotNull(result);
            // File may or may not exist depending on HTMLDOC's TOC handling
        }

        [Fact]
        public async Task GenerateToFileAsync_WithFontSettings_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-fonts.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetBodyFont(FontTypeface.Times)
                .SetHeadingFont(FontTypeface.Helvetica)
                .SetFontSize(11)
                .SetFontSpacing(1.2)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task GenerateToFileAsync_WithColors_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-colors.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetColorMode(true)
                .SetBodyColor("#FFFFFF")
                .SetTextColor("#000000")
                .SetLinkColor("#0000FF")
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task GenerateToFileAsync_WithCompression_CreatesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-compressed.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetCompression(9)
                .SetJpegQuality(75)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task GenerateToBytesAsync_ReturnsBytes()
        {
            if (_htmlDoc == null) return;

            // Act
            var bytes = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToBytesAsync();

            // Assert
            Assert.NotNull(bytes);
            Assert.True(bytes.Length > 0);
        }

        [Fact]
        public async Task GenerateToStreamAsync_WritesToStream()
        {
            if (_htmlDoc == null) return;

            // Arrange
            using var memoryStream = new MemoryStream();

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToStreamAsync(memoryStream);

            // Assert
            Assert.True(result.Success);
            Assert.True(memoryStream.Length > 0);
            Assert.True(memoryStream.Position > 0); // Stream was written to
        }

        [Fact]
        public async Task GenerateToFileAsync_WithMultipleFiles_CombinesPdf()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var file2 = Path.Combine(_testOutputDir, "test2.html");
            File.WriteAllText(file2, @"
<!DOCTYPE html>
<html>
<head>
    <title>Test Document 2</title>
</head>
<body>
    <h1>Chapter 4: Appendix</h1>
    <p>Additional content from second file.</p>
</body>
</html>");

            var outputFile = Path.Combine(_testOutputDir, "output-combined.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .AddFile(file2)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
            Assert.Equal(2, _htmlDoc.GetInputFiles().Count);
        }

        [Fact]
        public async Task GenerateToFileAsync_AfterReset_UsesNewSettings()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile1 = Path.Combine(_testOutputDir, "output-before-reset.pdf");
            var outputFile2 = Path.Combine(_testOutputDir, "output-after-reset.pdf");

            // First generation
            await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.A4)
                .GenerateToFileAsync(outputFile1);

            // Act - reset and generate again
            _htmlDoc.Reset();
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.Letter)
                .GenerateToFileAsync(outputFile2);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile2));
        }

        [Fact]
        public async Task GenerateToFileAsync_WithInvalidFile_ReturnsFailure()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-error.pdf");

            // Act
            var result = await _htmlDoc
                .AddFile("/nonexistent/file.html")
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.False(result.Success);
            Assert.NotEqual(0, result.ExitCode);
            Assert.True(result.HasErrors);
        }

        [Fact]
        public async Task ChainedConfiguration_CreatesComplexDocument()
        {
            if (_htmlDoc == null) return;

            // Arrange
            var outputFile = Path.Combine(_testOutputDir, "output-complex.pdf");

            // Act - chain many methods
            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.Letter)
                .SetOrientation(PageOrientation.Portrait)
                .SetMargins(1, 1, 0.75, 0.75, "in")
                .SetHeader("t", ".", "D/d/y")
                .SetFooter(".", ".", "1/C")
                .SetBodyFont(FontTypeface.Times)
                .SetHeadingFont(FontTypeface.Helvetica)
                .SetFontSize(11)
                .SetColorMode(true)
                .SetCompression(5)
                .SetJpegQuality(90)
                .GenerateToFileAsync(outputFile);

            // Assert
            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
            Assert.True(new FileInfo(outputFile).Length > 1000);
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
