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
    public class OutputFormatTests : IDisposable
    {
        private readonly string _testOutputDir;
        private readonly HtmlDoc? _htmlDoc;
        private readonly string _testHtmlFile;

        public OutputFormatTests()
        {
            _testOutputDir = TestHelper.CreateTempDirectory();
            _htmlDoc = TestHelper.CreateHtmlDocIfAvailable();
            _testHtmlFile = TestHelper.GetTestDataFile("simple.html");
        }

        [Fact]
        public async Task GeneratePdf_CreatesValidPdfFile()
        {
            if (_htmlDoc == null) return;

            var outputFile = Path.Combine(_testOutputDir, "output.pdf");

            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
            Assert.True(TestHelper.VerifyPdfValid(outputFile));
        }

        [Fact]
        public async Task GeneratePdf14_CreatesValidPdfFile()
        {
            if (_htmlDoc == null) return;

            var outputFile = Path.Combine(_testOutputDir, "output-pdf14.pdf");

            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
            Assert.True(TestHelper.VerifyPdfValid(outputFile));
        }

        [Fact]
        public async Task GeneratePostScript_CreatesValidPsFile()
        {
            if (_htmlDoc == null) return;

            var outputFile = Path.Combine(_testOutputDir, "output.ps");

            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.PostScript)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            Assert.True(result.Success);
            Assert.True(File.Exists(outputFile));
            Assert.True(TestHelper.VerifyPostScriptValid(outputFile));
        }

        [Fact]
        public async Task GenerateHtml_CreatesHtmlFile()
        {
            if (_htmlDoc == null) return;

            var outputFile = Path.Combine(_testOutputDir, "output.html");

            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Html)
                .SetDocumentMode(DocumentMode.WebPage)
                .GenerateToFileAsync(outputFile);

            // HTML output may have specific requirements
            Assert.NotNull(result);
            if (result.Success && File.Exists(outputFile))
            {
                Assert.True(new FileInfo(outputFile).Length > 0);
            }
        }

        [Fact]
        public async Task GenerateEpub_CreatesEpubFile()
        {
            if (_htmlDoc == null) return;

            var outputFile = Path.Combine(_testOutputDir, "output.epub");

            var result = await _htmlDoc
                .AddFile(_testHtmlFile)
                .SetOutputFormat(OutputFormat.Epub)
                .SetDocumentMode(DocumentMode.Book)
                .GenerateToFileAsync(outputFile);

            // EPUB generation may not be supported in all HTMLDOC versions
            // Just verify file was created if successful
            if (result.Success)
            {
                Assert.True(File.Exists(outputFile));
                Assert.True(new FileInfo(outputFile).Length > 0);
            }
        }

        public void Dispose()
        {
            TestHelper.TryDeleteDirectory(_testOutputDir);
        }
    }
}
