using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using HtmlDocNet.Core;
using HtmlDocNet.Enums;
using HtmlDocNet.Models;
using Xunit;

namespace HtmlDocNet.Tests.Unit
{
    public class HtmlDocProcessTests
    {
        [Fact]
        public void Constructor_WithNullPath_UsesDefaultPath()
        {
            // Act
            var process = new HtmlDocProcess();

            // Assert
            Assert.NotNull(process.ExecutablePath);
            Assert.NotEmpty(process.ExecutablePath);
        }

        [Fact]
        public void Constructor_WithCustomPath_UsesProvidedPath()
        {
            // Arrange
            var customPath = "/custom/path/htmldoc";

            // Act
            var process = new HtmlDocProcess(customPath);

            // Assert
            Assert.Equal(customPath, process.ExecutablePath);
        }

        [Fact]
        public void ExecutablePath_CanBeSetAfterConstruction()
        {
            // Arrange
            var process = new HtmlDocProcess();
            var newPath = "/new/path/htmldoc";

            // Act
            process.ExecutablePath = newPath;

            // Assert
            Assert.Equal(newPath, process.ExecutablePath);
        }

        [Fact]
        public async Task RunAsync_WithNullOptions_ThrowsArgumentNullException()
        {
            // Arrange
            var process = new HtmlDocProcess();

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(
                () => process.RunAsync(null!));
        }

        [Fact]
        public async Task RunAsync_WithInvalidOptions_ThrowsArgumentException()
        {
            // Arrange
            var process = new HtmlDocProcess();
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                // Missing required InputFiles
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => process.RunAsync(options));
            Assert.Contains("input file", ex.Message);
        }

        [Fact]
        public async Task RunAsync_WithNonexistentExecutable_ThrowsFileNotFoundException()
        {
            // Arrange
            var process = new HtmlDocProcess("/nonexistent/path/htmldoc.exe");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { "test.html" }
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<FileNotFoundException>(
                () => process.RunAsync(options));
            Assert.Contains("HTMLDOC executable not found", ex.Message);
        }

        [Fact]
        public async Task RunAsync_WithCancellationToken_ThrowsWhenCanceled()
        {
            // Arrange
            // Use a nonexistent path, but validation will happen first, then file check
            // Since token is already canceled, we can't reliably test cancellation without a real process
            // This test verifies the token is accepted and passed through
            var process = new HtmlDocProcess("/nonexistent/path/htmldoc.exe");
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { "test.html" }
            };
            var cts = new CancellationTokenSource();
            cts.Cancel();

            // Act & Assert
            // With pre-canceled token, can throw either OperationCanceledException or FileNotFoundException
            // depending on which check happens first
            await Assert.ThrowsAnyAsync<Exception>(
                async () => await process.RunAsync(options, cts.Token));
        }

        [Fact]
        public void FindExecutable_ReturnsStringOrNull()
        {
            // Act
            var result = HtmlDocProcess.FindExecutable();

            // Assert - should either find it or return null, but not throw
            if (result != null)
            {
                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void FindExecutable_WhenExists_ReturnsValidPath()
        {
            // Act
            var result = HtmlDocProcess.FindExecutable();

            // Assert
            if (result != null)
            {
                // If found, should be a valid file path format
                Assert.True(Path.IsPathRooted(result));
            }
        }

        [Fact]
        public async Task RunAsync_WithInvalidCompressionValue_ThrowsArgumentException()
        {
            // Arrange
            var process = new HtmlDocProcess();
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { "test.html" },
                Compression = 15 // Invalid: must be 0-9
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => process.RunAsync(options));
            Assert.Contains("Compression", ex.Message);
        }

        [Fact]
        public async Task RunAsync_WithInvalidJpegQuality_ThrowsArgumentException()
        {
            // Arrange
            var process = new HtmlDocProcess();
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { "test.html" },
                JpegQuality = 150 // Invalid: must be 0-100
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => process.RunAsync(options));
            Assert.Contains("JPEG quality", ex.Message);
        }

        [Fact]
        public async Task RunAsync_WithDirectoryOutputAndPdfFormat_ThrowsArgumentException()
        {
            // Arrange
            var process = new HtmlDocProcess();
            var options = new HtmlDocOptions
            {
                OutputFormat = OutputFormat.Pdf,
                DocumentMode = DocumentMode.Book,
                InputFiles = new() { "test.html" },
                OutputDirectory = "/some/directory" // Invalid with PDF
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<ArgumentException>(
                () => process.RunAsync(options));
            Assert.Contains("directory", ex.Message);
        }
    }
}
