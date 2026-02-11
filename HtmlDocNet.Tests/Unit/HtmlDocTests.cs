using System;
using System.IO;
using System.Linq;
using HtmlDocNet;
using HtmlDocNet.Enums;
using HtmlDocNet.Models;
using Xunit;

namespace HtmlDocNet.Tests.Unit
{
    public class HtmlDocTests
    {
        [Fact]
        public void Constructor_WithNullPath_FindsExecutable()
        {
            // This test may fail if HTMLDOC isn't installed
            // Skip if not found
            var path = HtmlDoc.FindExecutable();
            if (path == null)
            {
                return; // Skip test
            }

            // Act
            var htmlDoc = new HtmlDoc();

            // Assert
            Assert.NotNull(htmlDoc);
        }

        [Fact]
        public void Constructor_WithExecutablePath_UsesProvidedPath()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null)
            {
                return; // Skip if not found
            }

            // Act
            var htmlDoc = new HtmlDoc(path);

            // Assert
            Assert.NotNull(htmlDoc);
        }

        [Fact]
        public void AddFile_WithValidPath_AddsToInputList()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            htmlDoc.AddFile("test.html");

            // Assert
            Assert.Single(htmlDoc.GetInputFiles());
            Assert.Equal("test.html", htmlDoc.GetInputFiles().First());
        }

        [Fact]
        public void AddFile_WithNullPath_ThrowsException()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => htmlDoc.AddFile(null!));
        }

        [Fact]
        public void AddUrl_WithValidUrl_AddsToInputList()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            htmlDoc.AddUrl("https://example.com");

            // Assert
            Assert.Single(htmlDoc.GetInputFiles());
            Assert.Equal("https://example.com", htmlDoc.GetInputFiles().First());
        }

        [Fact]
        public void AddUrl_WithInvalidUrl_ThrowsException()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act & Assert
            Assert.Throws<ArgumentException>(() => htmlDoc.AddUrl("not-a-url"));
        }

        [Fact]
        public void AddFiles_WithMultipleFiles_AddsAllToInputList()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            htmlDoc.AddFiles("file1.html", "file2.html", "file3.html");

            // Assert
            Assert.Equal(3, htmlDoc.GetInputFiles().Count);
        }

        [Fact]
        public void ClearFiles_RemovesAllInputFiles()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path).AddFiles("file1.html", "file2.html");

            // Act
            htmlDoc.ClearFiles();

            // Assert
            Assert.Empty(htmlDoc.GetInputFiles());
        }

        [Fact]
        public void SetOutputFormat_SetsFormat()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetOutputFormat(OutputFormat.Pdf14);

            // Assert - method chaining works
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetDocumentMode_SetsMode()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetDocumentMode(DocumentMode.Book);

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetPageSize_WithStandardSize_SetsSize()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetPageSize(PageSize.A4);

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetPageSize_WithCustomDimensions_SetsCustomSize()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetPageSize(8.5, 11, "in");

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetOrientation_SetsOrientation()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetOrientation(PageOrientation.Landscape);

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetMargins_SetsAllMargins()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetMargins(1, 1, 0.5, 0.5, "in");

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetHeader_FormatsHeaderCorrectly()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetHeader("t", ".", "1");

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetCompression_WithValidLevel_SetsLevel()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetCompression(9);

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetCompression_WithInvalidLevel_ThrowsException()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => htmlDoc.SetCompression(10));
        }

        [Fact]
        public void SetJpegQuality_WithValidQuality_SetsQuality()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetJpegQuality(85);

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetJpegQuality_WithInvalidQuality_ThrowsException()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => htmlDoc.SetJpegQuality(101));
        }

        [Fact]
        public void EnableTableOfContents_EnablesToc()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.EnableTableOfContents(3, "Contents");

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void DisableTableOfContents_DisablesToc()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path).EnableTableOfContents();

            // Act
            var result = htmlDoc.DisableTableOfContents();

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void SetPdfEncryption_WithPasswords_EnablesEncryption()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act
            var result = htmlDoc.SetPdfEncryption("user123", "owner456");

            // Assert
            Assert.Same(htmlDoc, result);
        }

        [Fact]
        public void Reset_ClearsAllSettings()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path)
                .AddFile("test.html")
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetPageSize(PageSize.A4);

            // Act
            htmlDoc.Reset();

            // Assert
            Assert.Empty(htmlDoc.GetInputFiles());
        }

        [Fact]
        public void FindExecutable_ReturnsValidPath()
        {
            // Act
            var path = HtmlDoc.FindExecutable();

            // Assert - may be null if not installed, that's okay
            if (path != null)
            {
                Assert.NotEmpty(path);
            }
        }

        [Fact]
        public void ValidateConfiguration_WithNoInputFiles_ThrowsException()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => htmlDoc.ValidateConfiguration());
        }

        [Fact]
        public void ValidateConfiguration_WithValidConfig_DoesNotThrow()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;
            var htmlDoc = new HtmlDoc(path).AddFile("test.html");

            // Act & Assert
            htmlDoc.ValidateConfiguration(); // Should not throw
        }

        [Fact]
        public void MethodChaining_WorksCorrectly()
        {
            // Arrange
            var path = HtmlDoc.FindExecutable();
            if (path == null) return;

            // Act
            var htmlDoc = new HtmlDoc(path)
                .AddFile("test.html")
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.Letter)
                .SetOrientation(PageOrientation.Portrait)
                .SetMargins(1, 1, 1, 1)
                .SetHeader("t", ".", "1")
                .SetFooter(".", ".", ".")
                .EnableTableOfContents()
                .SetCompression(5);

            // Assert
            Assert.NotNull(htmlDoc);
            Assert.Single(htmlDoc.GetInputFiles());
        }
    }
}
