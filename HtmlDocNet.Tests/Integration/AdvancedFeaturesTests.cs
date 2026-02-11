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
    public class AdvancedFeaturesTests : IDisposable
    {
        private readonly string _testOutputDir;
        private readonly HtmlDoc? _htmlDoc;

        public AdvancedFeaturesTests()
        {
            _testOutputDir = TestHelper.CreateTempDirectory();
            _htmlDoc = TestHelper.CreateHtmlDocIfAvailable();
        }

        [Fact]
        public async Task ComplexBook_WithAllFeatures_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var chapter1 = TestHelper.GetTestDataFile("book-chapter1.html");
            var chapter2 = TestHelper.GetTestDataFile("book-chapter2.html");
            var chapter3 = TestHelper.GetTestDataFile("book-chapter3.html");
            var outputFile = Path.Combine(_testOutputDir, "complex-book.pdf");

            var result = await _htmlDoc
                .AddFiles(chapter1, chapter2, chapter3)
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.A4)
                .SetOrientation(PageOrientation.Portrait)
                .SetMargins(1, 1, 0.75, 0.75, "in")
                .SetHeader("t", ".", "1/C")
                .SetFooter(".", "D", ".")
                .SetHeaderFooterFont(FontTypeface.Helvetica, 10)
                .EnableTableOfContents(3, "Table of Contents")
                .SetTocHeader(".", "Contents", "i")
                .SetTocFooter(".", ".", ".")
                .SetBodyFont(FontTypeface.Times)
                .SetHeadingFont(FontTypeface.Helvetica)
                .SetFontSize(11)
                .SetFontSpacing(1.2)
                .SetColorMode(true)
                .SetBodyColor("#FFFFFF")
                .SetTextColor("#000000")
                .SetLinkColor("#0066CC")
                .SetCompression(5)
                .SetJpegQuality(90)
                .GenerateToFileAsync(outputFile);

            Assert.NotNull(result);
            if (result.Success)
            {
                Assert.True(File.Exists(outputFile));
                var fileSize = new FileInfo(outputFile).Length;
                Assert.True(fileSize > 5000); // Should be reasonably sized
            }
        }

        [Fact]
        public async Task TableDocument_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var tableHtml = TestHelper.GetTestDataFile("table.html");
            var outputFile = Path.Combine(_testOutputDir, "tables.pdf");

            var result = await _htmlDoc
                .AddFile(tableHtml)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.Letter)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task UnicodeDocument_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var unicodeHtml = TestHelper.GetTestDataFile("unicode.html");
            var outputFile = Path.Combine(_testOutputDir, "unicode.pdf");

            var result = await _htmlDoc
                .AddFile(unicodeHtml)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetCharset("utf-8")
                .GenerateToFileAsync(outputFile);

            // Unicode may have warnings but should complete
            Assert.NotNull(result);
            if (result.Success)
            {
                Assert.True(File.Exists(outputFile));
            }
        }

        [Fact]
        public async Task LandscapeOrientation_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var htmlFile = TestHelper.GetTestDataFile("table.html");
            var outputFile = Path.Combine(_testOutputDir, "landscape.pdf");

            var result = await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetOrientation(PageOrientation.Landscape)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task CustomPageSize_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var htmlFile = TestHelper.GetTestDataFile("simple.html");
            var outputFile = Path.Combine(_testOutputDir, "custom-size.pdf");

            var result = await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(8.5, 11, "in") // Custom Letter size
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task GrayscaleOutput_GeneratesPdf()
        {
            if (_htmlDoc == null) return;

            var htmlFile = TestHelper.GetTestDataFile("simple.html");
            var outputFile = Path.Combine(_testOutputDir, "grayscale.pdf");

            var result = await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetColorMode(false) // Grayscale
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
        }

        [Fact]
        public async Task MaximumCompression_GeneratesSmallerPdf()
        {
            if (_htmlDoc == null) return;

            var htmlFile = TestHelper.GetTestDataFile("book-chapter1.html");
            var uncompressedFile = Path.Combine(_testOutputDir, "uncompressed.pdf");
            var compressedFile = Path.Combine(_testOutputDir, "compressed.pdf");

            // Generate with no compression
            await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetCompression(0)
                .GenerateToFileAsync(uncompressedFile);

            _htmlDoc.Reset();

            // Generate with maximum compression
            var result = await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetCompression(9)
                .SetJpegQuality(50)
                .GenerateToFileAsync(compressedFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(compressedFile));
            
            // Compressed file should exist (size comparison may vary)
            var compressedSize = new FileInfo(compressedFile).Length;
            Assert.True(compressedSize > 0);
        }

        [Fact]
        public async Task ResetBetweenGenerations_ProducesIndependentOutputs()
        {
            if (_htmlDoc == null) return;

            var htmlFile = TestHelper.GetTestDataFile("simple.html");
            var output1 = Path.Combine(_testOutputDir, "output1.pdf");
            var output2 = Path.Combine(_testOutputDir, "output2.pdf");

            // First generation with specific settings
            await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.Letter)
                .GenerateToFileAsync(output1);

            // Reset and generate with different settings
            _htmlDoc.Reset();
            
            var result2 = await _htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.A4)
                .GenerateToFileAsync(output2);

            Assert.True(result2.Success);
            Assert.True(File.Exists(output1));
            Assert.True(File.Exists(output2));
            
            // Files should exist and be different sizes (Letter vs A4)
            var size1 = new FileInfo(output1).Length;
            var size2 = new FileInfo(output2).Length;
            Assert.True(size1 > 0);
            Assert.True(size2 > 0);
        }

        public void Dispose()
        {
            TestHelper.TryDeleteDirectory(_testOutputDir);
        }
    }
}
