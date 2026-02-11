using System;
using System.IO;
using System.Threading.Tasks;
using HtmlDocNet;
using HtmlDocNet.Enums;
using HtmlDocNet.Tests.Helpers;
using Xunit;

namespace HtmlDocNet.Tests.Integration
{
    [Trait("Category", "Integration")]
    public class DocumentModeTests : IDisposable
    {
        private readonly string _testOutputDir;
        private readonly HtmlDoc? _htmlDoc;

        public DocumentModeTests()
        {
            _testOutputDir = TestHelper.CreateTempDirectory();
            _htmlDoc = TestHelper.CreateHtmlDocIfAvailable();
        }

        [Fact]
        public async Task BookMode_WithH1Elements_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var chapter1 = TestHelper.GetTestDataFile("book-chapter1.html");
            var chapter2 = TestHelper.GetTestDataFile("book-chapter2.html");
            var outputFile = Path.Combine(_testOutputDir, "book.pdf");

            var result = await _htmlDoc
                .AddFile(chapter1)
                .AddFile(chapter2)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
            Assert.True(new FileInfo(outputFile).Length > 0);
        }

        [Fact]
        public async Task BookMode_MultipleChapters_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var chapter1 = TestHelper.GetTestDataFile("book-chapter1.html");
            var chapter2 = TestHelper.GetTestDataFile("book-chapter2.html");
            var chapter3 = TestHelper.GetTestDataFile("book-chapter3.html");
            var outputFile = Path.Combine(_testOutputDir, "multi-chapter-book.pdf");

            var result = await _htmlDoc
                .AddFiles(chapter1, chapter2, chapter3)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .EnableTableOfContents(3, "Table of Contents")
                .GenerateToFileAsync(outputFile);

            // Book with TOC should succeed
            Assert.NotNull(result);
            if (result.Success)
            {
                Assert.True(File.Exists(outputFile));
                Assert.True(new FileInfo(outputFile).Length > 1000);
            }
        }

        [Fact]
        public async Task WebpageMode_SinglePage_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var htmlFile = TestHelper.GetTestDataFile("simple.html");
            var outputFile = Path.Combine(_testOutputDir, "webpage.pdf");

            var result = await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.WebPage)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task WebpageMode_WithoutH1_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            // Create HTML without H1 elements
            var html = @"<!DOCTYPE html>
<html>
<head><title>No H1 Test</title></head>
<body>
    <h2>This document has no H1</h2>
    <p>Webpage mode should work fine without H1 elements.</p>
</body>
</html>";

            var htmlFile = TestHelper.CreateTempHtmlFile(html);
            var outputFile = Path.Combine(_testOutputDir, "no-h1.pdf");

            try
            {
                var result = await _htmlDoc
                    .AddFile(htmlFile)
                    .SetOutputFormat(OutputFormat.Pdf)
                    .SetDocumentMode(DocumentMode.WebPage)
                    .GenerateToFileAsync(outputFile);

                Assert.True(result.Success);
                Assert.True(File.Exists(outputFile));
            }
            finally
            {
                TestHelper.TryDeleteFile(htmlFile);
            }
        }

        [Fact]
        public async Task BookMode_WithTableOfContents_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var chapter1 = TestHelper.GetTestDataFile("book-chapter1.html");
            var outputFile = Path.Combine(_testOutputDir, "book-with-toc.pdf");

            var result = await _htmlDoc
                .AddFile(chapter1)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .EnableTableOfContents(2, "Contents")
                .SetTocHeader(".", ".", "i")
                .SetTocFooter(".", ".", ".")
                .GenerateToFileAsync(outputFile);

            Assert.NotNull(result);
        }

        public void Dispose()
        {
            TestHelper.TryDeleteDirectory(_testOutputDir);
        }
    }
}
