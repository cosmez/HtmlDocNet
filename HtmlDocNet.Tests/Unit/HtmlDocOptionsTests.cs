using HtmlDocNet.Enums;
using HtmlDocNet.Models;
using Xunit;

namespace HtmlDocNet.Tests.Unit;

public class HtmlDocOptionsTests
{
    #region Validation Tests

    [Fact]
    public void Validate_ThrowsWhenNoInputFiles()
    {
        // Arrange
        var options = new HtmlDocOptions();

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
        Assert.Contains("input file", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_ThrowsWhenDirectoryOutputWithPdf()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "test.html" },
            OutputFormat = OutputFormat.Pdf,
            OutputDirectory = "output"
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
        Assert.Contains("not compatible", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Validate_ThrowsWhenDirectoryOutputWithEpub()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "test.html" },
            OutputFormat = OutputFormat.Epub,
            OutputDirectory = "output"
        };

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => options.Validate());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(10)]
    [InlineData(100)]
    public void Validate_ThrowsWhenCompressionOutOfRange(int compression)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "test.html" },
            Compression = compression
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
        Assert.Contains("Compression", ex.Message);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    [InlineData(200)]
    public void Validate_ThrowsWhenJpegQualityOutOfRange(int quality)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "test.html" },
            JpegQuality = quality
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
        Assert.Contains("JPEG", ex.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(-1)]
    public void Validate_ThrowsWhenTocLevelsOutOfRange(int levels)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "test.html" },
            TocLevels = levels
        };

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => options.Validate());
        Assert.Contains("TOC", ex.Message);
    }

    [Fact]
    public void Validate_SucceedsWithValidOptions()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "test.html" },
            OutputFormat = OutputFormat.Pdf,
            Compression = 5,
            JpegQuality = 85,
            TocLevels = 3
        };

        // Act & Assert (should not throw)
        options.Validate();
    }

    #endregion

    #region BuildCommandLineArguments Tests

    [Fact]
    public void BuildArguments_IncludesOutputFormat()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            OutputFormat = OutputFormat.Pdf,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("-t", args);
        Assert.Contains("pdf", args);
    }

    [Theory]
    [InlineData(OutputFormat.Pdf, "pdf")]
    [InlineData(OutputFormat.Pdf11, "pdf11")]
    [InlineData(OutputFormat.Pdf14, "pdf14")]
    [InlineData(OutputFormat.PostScript, "ps")]
    [InlineData(OutputFormat.PostScript2, "ps2")]
    [InlineData(OutputFormat.Html, "html")]
    [InlineData(OutputFormat.HtmlSep, "htmlsep")]
    [InlineData(OutputFormat.Epub, "epub")]
    public void BuildArguments_HandlesAllOutputFormats(OutputFormat format, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            OutputFormat = format,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains(expected, args);
    }

    [Theory]
    [InlineData(DocumentMode.Book, "--book")]
    [InlineData(DocumentMode.WebPage, "--webpage")]
    [InlineData(DocumentMode.Continuous, "--continuous")]
    public void BuildArguments_HandlesDocumentModes(DocumentMode mode, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            DocumentMode = mode,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains(expected, args);
    }

    [Fact]
    public void BuildArguments_IncludesOutputFile()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            OutputFile = "output.pdf",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("-f", args);
        Assert.Contains("output.pdf", args);
    }

    [Fact]
    public void BuildArguments_IncludesOutputDirectory()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            OutputDirectory = "output",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("-d", args);
        Assert.Contains("output", args);
    }

    [Theory]
    [InlineData(PageSize.Letter, "Letter")]
    [InlineData(PageSize.A4, "A4")]
    [InlineData(PageSize.Legal, "Legal")]
    public void BuildArguments_HandlesStandardPageSizes(PageSize size, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            PageSize = size,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--size", args);
        Assert.Contains(expected, args);
    }

    [Fact]
    public void BuildArguments_HandlesCustomPageSize()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            PageSize = PageSize.Custom,
            CustomPageSize = new CustomPageSize(8.5, 11, "in"),
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--size", args);
        Assert.Contains("8.5x11in", args);
    }

    [Theory]
    [InlineData(PageOrientation.Portrait, "--portrait")]
    [InlineData(PageOrientation.Landscape, "--landscape")]
    public void BuildArguments_HandlesPageOrientation(PageOrientation orientation, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            PageOrientation = orientation,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains(expected, args);
    }

    [Fact]
    public void BuildArguments_IncludesMargins()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            TopMargin = 1.0,
            BottomMargin = 1.0,
            LeftMargin = 0.75,
            RightMargin = 0.75,
            MarginUnit = "in",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--top", args);
        Assert.Contains("1in", args);
        Assert.Contains("--bottom", args);
        Assert.Contains("--left", args);
        Assert.Contains("0.75in", args);
        Assert.Contains("--right", args);
    }

    [Fact]
    public void BuildArguments_IncludesBrowserWidth()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            BrowserWidth = 800,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--browserwidth", args);
        Assert.Contains("800", args);
    }

    [Fact]
    public void BuildArguments_IncludesHeaderAndFooter()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Header = ".t.",
            Footer = ".1/",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--header", args);
        Assert.Contains(".t.", args);
        Assert.Contains("--footer", args);
        Assert.Contains(".1/", args);
    }

    [Fact]
    public void BuildArguments_IncludesHeaderFooterFont()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            HeaderFooterFont = FontTypeface.Helvetica,
            HeaderFooterSize = 10.0,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--headfootfont", args);
        Assert.Contains("Helvetica", args);
        Assert.Contains("--headfootsize", args);
        Assert.Contains("10.0", args);
    }

    [Fact]
    public void BuildArguments_IncludesTitlePageOptions()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            GenerateTitle = true,
            TitleFile = "title.html",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--title", args);
        Assert.Contains("--titlefile", args);
        Assert.Contains("title.html", args);
    }

    [Fact]
    public void BuildArguments_IncludesNoTitle()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            GenerateTitle = false,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--no-title", args);
    }

    [Fact]
    public void BuildArguments_IncludesTocOptions()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            GenerateToc = true,
            TocLevels = 3,
            TocTitle = "Contents",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--toc", args);
        Assert.Contains("--toclevels", args);
        Assert.Contains("3", args);
        Assert.Contains("--toctitle", args);
        Assert.Contains("Contents", args);
    }

    [Fact]
    public void BuildArguments_IncludesFontOptions()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            BodyFont = FontTypeface.Times,
            HeadingFont = FontTypeface.Helvetica,
            FontSize = 12.0,
            FontSpacing = 1.2,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--bodyfont", args);
        Assert.Contains("Times", args);
        Assert.Contains("--headingfont", args);
        Assert.Contains("Helvetica", args);
        Assert.Contains("--fontsize", args);
        Assert.Contains("12.0", args);
        Assert.Contains("--fontspacing", args);
        var spacingIndex = args.IndexOf("--fontspacing");
        Assert.StartsWith("1.2", args[spacingIndex + 1]);
    }

    [Theory]
    [InlineData(true, "--color")]
    [InlineData(false, "--gray")]
    public void BuildArguments_HandlesColorOutput(bool color, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            ColorOutput = color,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains(expected, args);
    }

    [Fact]
    public void BuildArguments_IncludesColorOptions()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            BodyColor = "#FFFFFF",
            TextColor = "#000000",
            LinkColor = "#0000FF",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--bodycolor", args);
        Assert.Contains("#FFFFFF", args);
        Assert.Contains("--textcolor", args);
        Assert.Contains("#000000", args);
        Assert.Contains("--linkcolor", args);
        Assert.Contains("#0000FF", args);
    }

    [Fact]
    public void BuildArguments_IncludesPdfSecurity()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            EnableEncryption = true,
            UserPassword = "user123",
            OwnerPassword = "owner456",
            Permissions = PdfPermission.Print | PdfPermission.Copy,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--encryption", args);
        Assert.Contains("--user-password", args);
        Assert.Contains("user123", args);
        Assert.Contains("--owner-password", args);
        Assert.Contains("owner456", args);
        Assert.Contains("--permissions", args);
        var permIndex = args.IndexOf("--permissions");
        Assert.Contains("print", args[permIndex + 1]);
        Assert.Contains("copy", args[permIndex + 1]);
    }

    [Theory]
    [InlineData(0, "--no-compression")]
    [InlineData(5, "--compression=5")]
    [InlineData(9, "--compression=9")]
    public void BuildArguments_HandlesCompression(int level, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Compression = level,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains(expected, args);
    }

    [Fact]
    public void BuildArguments_IncludesJpegQuality()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            JpegQuality = 85,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--jpeg=85", args);
    }

    [Theory]
    [InlineData(true, "--embedfonts")]
    [InlineData(false, "--no-embedfonts")]
    public void BuildArguments_HandlesEmbedFonts(bool embed, string expected)
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            EmbedFonts = embed,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains(expected, args);
    }

    [Fact]
    public void BuildArguments_IncludesVerbose()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Verbose = true,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--verbose", args);
    }

    [Fact]
    public void BuildArguments_IncludesQuiet()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Quiet = true,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--quiet", args);
    }

    [Fact]
    public void BuildArguments_IncludesCharset()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Charset = "utf-8",
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("--charset", args);
        Assert.Contains("utf-8", args);
    }

    [Fact]
    public void BuildArguments_IncludesInputFiles()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            InputFiles = new List<string> { "file1.html", "file2.html", "file3.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("file1.html", args);
        Assert.Contains("file2.html", args);
        Assert.Contains("file3.html", args);
        // Input files should be at the end
        Assert.Equal("file3.html", args[^1]);
    }

    [Fact]
    public void BuildArguments_ComplexScenario()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            OutputFormat = OutputFormat.Pdf14,
            DocumentMode = DocumentMode.Book,
            OutputFile = "output.pdf",
            PageSize = PageSize.Letter,
            PageOrientation = PageOrientation.Portrait,
            TopMargin = 1,
            BottomMargin = 1,
            LeftMargin = 0.75,
            RightMargin = 0.75,
            MarginUnit = "in",
            Header = ".t1",
            Footer = "../",
            GenerateToc = true,
            TocLevels = 3,
            BodyFont = FontTypeface.Times,
            FontSize = 11,
            Compression = 6,
            InputFiles = new List<string> { "ch1.html", "ch2.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        Assert.Contains("-t", args);
        Assert.Contains("pdf14", args);
        Assert.Contains("--book", args);
        Assert.Contains("-f", args);
        Assert.Contains("output.pdf", args);
        Assert.Contains("--size", args);
        Assert.Contains("Letter", args);
        Assert.Contains("--portrait", args);
        Assert.Contains("--compression=6", args);
        Assert.Contains("ch1.html", args);
        Assert.Contains("ch2.html", args);
    }

    #endregion

    #region FormatHeaderFooter Tests

    [Fact]
    public void FormatHeaderFooter_CreatesThreeCharacterString()
    {
        // Act
        var result = HtmlDocOptions.FormatHeaderFooter("t", ".", "1");

        // Assert
        Assert.Equal("t.1", result);
    }

    [Fact]
    public void FormatHeaderFooter_HandlesEmptyStrings()
    {
        // Act
        var result = HtmlDocOptions.FormatHeaderFooter("", "", "");

        // Assert
        Assert.Equal("...", result);
    }

    [Fact]
    public void FormatHeaderFooter_TruncatesLongStrings()
    {
        // Act
        var result = HtmlDocOptions.FormatHeaderFooter("title", "center", "page");

        // Assert
        Assert.Equal("tcp", result);
        Assert.Equal(3, result.Length);
    }

    [Theory]
    [InlineData(".", "t", "1", ".t1")]
    [InlineData("d", ".", "D", "d.D")]
    [InlineData("t", "c", "/", "tc/")]
    public void FormatHeaderFooter_HandlesVariousCombinations(string left, string center, string right, string expected)
    {
        // Act
        var result = HtmlDocOptions.FormatHeaderFooter(left, center, right);

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region Permissions Tests

    [Fact]
    public void BuildArguments_PermissionsAll()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Permissions = PdfPermission.All,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        var permIndex = args.IndexOf("--permissions");
        Assert.NotEqual(-1, permIndex);
        Assert.Equal("all", args[permIndex + 1]);
    }

    [Fact]
    public void BuildArguments_PermissionsNone()
    {
        // Arrange
        var options = new HtmlDocOptions
        {
            Permissions = PdfPermission.None,
            InputFiles = new List<string> { "test.html" }
        };

        // Act
        var args = options.BuildCommandLineArguments();

        // Assert
        var permIndex = args.IndexOf("--permissions");
        Assert.NotEqual(-1, permIndex);
        Assert.Equal("none", args[permIndex + 1]);
    }

    #endregion
}
