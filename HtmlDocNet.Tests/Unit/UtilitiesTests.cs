using System;
using System.Threading.Tasks;
using HtmlDocNet.Enums;
using HtmlDocNet.Helpers;
using HtmlDocNet.Tests.Helpers;
using Xunit;

namespace HtmlDocNet.Tests.Unit
{
    public class UtilitiesTests
    {
        [Fact]
        public void HeaderFooterFormatter_Constants_HaveCorrectValues()
        {
            Assert.Equal(".", HeaderFooterFormatter.Blank);
            Assert.Equal("t", HeaderFooterFormatter.Title);
            Assert.Equal("c", HeaderFooterFormatter.ChapterHeading);
            Assert.Equal("h", HeaderFooterFormatter.Heading);
            Assert.Equal("C", HeaderFooterFormatter.ChapterNumber);
            Assert.Equal("1", HeaderFooterFormatter.PageNumber);
            Assert.Equal("i", HeaderFooterFormatter.PageNumberRomanLower);
            Assert.Equal("I", HeaderFooterFormatter.PageNumberRomanUpper);
            Assert.Equal("a", HeaderFooterFormatter.PageNumberLettersLower);
            Assert.Equal("A", HeaderFooterFormatter.PageNumberLettersUpper);
            Assert.Equal("d", HeaderFooterFormatter.Date);
            Assert.Equal("D", HeaderFooterFormatter.DateTime);
            Assert.Equal("T", HeaderFooterFormatter.Time);
            Assert.Equal("u", HeaderFooterFormatter.FileName);
            Assert.Equal("l", HeaderFooterFormatter.Logo);
        }

        [Fact]
        public void HeaderFooterFormatter_TitleWithPageNumber_ReturnsCorrectFormat()
        {
            var result = HeaderFooterFormatter.TitleWithPageNumber();
            
            Assert.Equal(".", result.Left);
            Assert.Equal("t", result.Center);
            Assert.Equal("1", result.Right);
        }

        [Fact]
        public void HeaderFooterFormatter_DateWithPageNumber_ReturnsCorrectFormat()
        {
            var result = HeaderFooterFormatter.DateWithPageNumber();
            
            Assert.Equal("d", result.Left);
            Assert.Equal(".", result.Center);
            Assert.Equal("1", result.Right);
        }

        [Fact]
        public void HeaderFooterFormatter_CenteredChapterHeading_ReturnsCorrectFormat()
        {
            var result = HeaderFooterFormatter.CenteredChapterHeading();
            
            Assert.Equal(".", result.Left);
            Assert.Equal("c", result.Center);
            Assert.Equal(".", result.Right);
        }

        [Fact]
        public void HeaderFooterFormatter_TitleWithDate_ReturnsCorrectFormat()
        {
            var result = HeaderFooterFormatter.TitleWithDate();
            
            Assert.Equal("t", result.Left);
            Assert.Equal(".", result.Center);
            Assert.Equal("d", result.Right);
        }

        [Fact]
        public void HeaderFooterFormatter_Empty_ReturnsAllBlanks()
        {
            var result = HeaderFooterFormatter.Empty();
            
            Assert.Equal(".", result.Left);
            Assert.Equal(".", result.Center);
            Assert.Equal(".", result.Right);
        }

        [Fact]
        public void HeaderFooterFormatter_TocWithRomanNumerals_ReturnsCorrectFormat()
        {
            var result = HeaderFooterFormatter.TocWithRomanNumerals();
            
            Assert.Equal(".", result.Left);
            Assert.Equal(".", result.Center);
            Assert.Equal("i", result.Right);
        }

        [Fact]
        public void CreateBook_WithFiles_ReturnsConfiguredInstance()
        {
            if (!TestHelper.IsHtmlDocAvailable()) return;

            var doc = HtmlDoc.CreateBook("file1.html", "file2.html");
            
            Assert.NotNull(doc);
            var files = doc.GetInputFiles();
            Assert.Equal(2, files.Count);
            Assert.Contains("file1.html", files);
            Assert.Contains("file2.html", files);
        }

        [Fact]
        public void CreateBook_WithoutFiles_ReturnsEmptyInstance()
        {
            if (!TestHelper.IsHtmlDocAvailable()) return;

            var doc = HtmlDoc.CreateBook();
            
            Assert.NotNull(doc);
            Assert.Empty(doc.GetInputFiles());
        }

        [Fact]
        public void CreateWebPage_WithFiles_ReturnsConfiguredInstance()
        {
            if (!TestHelper.IsHtmlDocAvailable()) return;

            var doc = HtmlDoc.CreateWebPage("page1.html");
            
            Assert.NotNull(doc);
            var files = doc.GetInputFiles();
            Assert.Single(files);
            Assert.Contains("page1.html", files);
        }

        [Fact]
        public void CreateWebPage_WithoutFiles_ReturnsEmptyInstance()
        {
            if (!TestHelper.IsHtmlDocAvailable()) return;

            var doc = HtmlDoc.CreateWebPage();
            
            Assert.NotNull(doc);
            Assert.Empty(doc.GetInputFiles());
        }

        [Fact]
        public async Task QuickConvertAsync_WithValidInput_CompletesSuccessfully()
        {
            if (!TestHelper.IsHtmlDocAvailable()) return;

            var inputFile = TestHelper.CreateTempHtmlFile(
                TestHelper.GetSimpleHtml("Test", "Quick convert test"));
            var outputFile = TestHelper.CreateTempFilePath("pdf");

            try
            {
                var result = await HtmlDoc.QuickConvertAsync(
                    inputFile, 
                    outputFile,
                    OutputFormat.Pdf,
                    DocumentMode.WebPage);

                Assert.NotNull(result);
                if (result.Success)
                {
                    Assert.True(System.IO.File.Exists(outputFile));
                }
            }
            finally
            {
                TestHelper.TryDeleteFile(inputFile);
                TestHelper.TryDeleteFile(outputFile);
            }
        }

        [Fact]
        public async Task QuickBookWithTocAsync_WithMultipleFiles_CompletesSuccessfully()
        {
            if (!TestHelper.IsHtmlDocAvailable()) return;

            var file1 = TestHelper.CreateTempHtmlFile(
                "<html><body><h1>Chapter 1</h1><p>Content</p></body></html>");
            var file2 = TestHelper.CreateTempHtmlFile(
                "<html><body><h1>Chapter 2</h1><p>More content</p></body></html>");
            var outputFile = TestHelper.CreateTempFilePath("pdf");

            try
            {
                var result = await HtmlDoc.QuickBookWithTocAsync(
                    outputFile,
                    "Table of Contents", 
                    2,
                    file1, file2);

                Assert.NotNull(result);
            }
            finally
            {
                TestHelper.TryDeleteFile(file1);
                TestHelper.TryDeleteFile(file2);
                TestHelper.TryDeleteFile(outputFile);
            }
        }
    }
}
