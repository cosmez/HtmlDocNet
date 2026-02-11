using System;
using System.Collections.Generic;
using HtmlDocNet.Enums;

namespace HtmlDocNet.Models
{
    /// <summary>
    /// Represents configuration options for HTMLDOC document generation.
    /// </summary>
    public class HtmlDocOptions
    {
        #region Core Options

        /// <summary>
        /// Gets or sets the output format.
        /// </summary>
        public OutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// Gets or sets the document generation mode.
        /// </summary>
        public DocumentMode? DocumentMode { get; set; }

        /// <summary>
        /// Gets or sets the list of input files or URLs.
        /// </summary>
        public List<string> InputFiles { get; set; } = new List<string>();

        /// <summary>
        /// Gets or sets the output file path.
        /// </summary>
        public string? OutputFile { get; set; }

        /// <summary>
        /// Gets or sets the output directory (not compatible with PDF/EPUB).
        /// </summary>
        public string? OutputDirectory { get; set; }

        #endregion

        #region Page Layout

        /// <summary>
        /// Gets or sets the page size.
        /// </summary>
        public PageSize? PageSize { get; set; }

        /// <summary>
        /// Gets or sets the custom page size (when PageSize is Custom).
        /// </summary>
        public CustomPageSize? CustomPageSize { get; set; }

        /// <summary>
        /// Gets or sets the page orientation.
        /// </summary>
        public PageOrientation? PageOrientation { get; set; }

        /// <summary>
        /// Gets or sets the top margin.
        /// </summary>
        public double? TopMargin { get; set; }

        /// <summary>
        /// Gets or sets the bottom margin.
        /// </summary>
        public double? BottomMargin { get; set; }

        /// <summary>
        /// Gets or sets the left margin.
        /// </summary>
        public double? LeftMargin { get; set; }

        /// <summary>
        /// Gets or sets the right margin.
        /// </summary>
        public double? RightMargin { get; set; }

        /// <summary>
        /// Gets or sets the unit for margins (pt, in, cm, mm). Default is pt.
        /// </summary>
        public string MarginUnit { get; set; } = "pt";

        /// <summary>
        /// Gets or sets the browser width in pixels for scaling.
        /// </summary>
        public int? BrowserWidth { get; set; }

        #endregion

        #region Headers and Footers

        /// <summary>
        /// Gets or sets the page header format string (left, center, right).
        /// </summary>
        public string? Header { get; set; }

        /// <summary>
        /// Gets or sets the page footer format string (left, center, right).
        /// </summary>
        public string? Footer { get; set; }

        /// <summary>
        /// Gets or sets the first page header format string.
        /// </summary>
        public string? Header1 { get; set; }

        /// <summary>
        /// Gets or sets the header/footer font.
        /// </summary>
        public FontTypeface? HeaderFooterFont { get; set; }

        /// <summary>
        /// Gets or sets the header/footer font size in points.
        /// </summary>
        public double? HeaderFooterSize { get; set; }

        #endregion

        #region Table of Contents and Title Page

        /// <summary>
        /// Gets or sets a value indicating whether to generate a title page.
        /// </summary>
        public bool? GenerateTitle { get; set; }

        /// <summary>
        /// Gets or sets the title page file (HTML/Markdown).
        /// </summary>
        public string? TitleFile { get; set; }

        /// <summary>
        /// Gets or sets the title page image file.
        /// </summary>
        public string? TitleImage { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to generate a table of contents.
        /// </summary>
        public bool? GenerateToc { get; set; }

        /// <summary>
        /// Gets or sets the number of heading levels in the TOC (1-6).
        /// </summary>
        public int? TocLevels { get; set; }

        /// <summary>
        /// Gets or sets the TOC title.
        /// </summary>
        public string? TocTitle { get; set; }

        /// <summary>
        /// Gets or sets the TOC header format string.
        /// </summary>
        public string? TocHeader { get; set; }

        /// <summary>
        /// Gets or sets the TOC footer format string.
        /// </summary>
        public string? TocFooter { get; set; }

        #endregion

        #region Fonts and Colors

        /// <summary>
        /// Gets or sets the body text font.
        /// </summary>
        public FontTypeface? BodyFont { get; set; }

        /// <summary>
        /// Gets or sets the heading font.
        /// </summary>
        public FontTypeface? HeadingFont { get; set; }

        /// <summary>
        /// Gets or sets the base font size in points.
        /// </summary>
        public double? FontSize { get; set; }

        /// <summary>
        /// Gets or sets the font spacing multiplier.
        /// </summary>
        public double? FontSpacing { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to use color output (true) or grayscale (false).
        /// </summary>
        public bool? ColorOutput { get; set; }

        /// <summary>
        /// Gets or sets the body background color (HTML color name or #RRGGBB).
        /// </summary>
        public string? BodyColor { get; set; }

        /// <summary>
        /// Gets or sets the text color.
        /// </summary>
        public string? TextColor { get; set; }

        /// <summary>
        /// Gets or sets the link color.
        /// </summary>
        public string? LinkColor { get; set; }

        #endregion

        #region PDF Security

        /// <summary>
        /// Gets or sets a value indicating whether PDF encryption is enabled.
        /// </summary>
        public bool? EnableEncryption { get; set; }

        /// <summary>
        /// Gets or sets the user password for viewing the PDF.
        /// </summary>
        public string? UserPassword { get; set; }

        /// <summary>
        /// Gets or sets the owner password for PDF permissions.
        /// </summary>
        public string? OwnerPassword { get; set; }

        /// <summary>
        /// Gets or sets the PDF permissions.
        /// </summary>
        public PdfPermission? Permissions { get; set; }

        #endregion

        #region Compression and Quality

        /// <summary>
        /// Gets or sets the compression level (0 for none, 1-9 for Flate compression).
        /// </summary>
        public int? Compression { get; set; }

        /// <summary>
        /// Gets or sets the JPEG quality (0-100).
        /// </summary>
        public int? JpegQuality { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to embed fonts.
        /// </summary>
        public bool? EmbedFonts { get; set; }

        #endregion

        #region Output Control

        /// <summary>
        /// Gets or sets a value indicating whether to display verbose output.
        /// </summary>
        public bool Verbose { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to suppress error messages.
        /// </summary>
        public bool Quiet { get; set; }

        /// <summary>
        /// Gets or sets the character set encoding.
        /// </summary>
        public string? Charset { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Validates the options for compatibility and correctness.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when options are invalid or incompatible.</exception>
        public void Validate()
        {
            // Check for incompatible output directory with PDF/EPUB
            if (!string.IsNullOrWhiteSpace(OutputDirectory))
            {
                if (OutputFormat == Enums.OutputFormat.Pdf || 
                    OutputFormat == Enums.OutputFormat.Pdf11 ||
                    OutputFormat == Enums.OutputFormat.Pdf12 ||
                    OutputFormat == Enums.OutputFormat.Pdf13 ||
                    OutputFormat == Enums.OutputFormat.Pdf14 ||
                    OutputFormat == Enums.OutputFormat.Epub)
                {
                    throw new InvalidOperationException(
                        "Output directory (-d) is not compatible with PDF or EPUB formats. Use output file (-f) instead.");
                }
            }

            // Validate compression level
            if (Compression.HasValue && (Compression.Value < 0 || Compression.Value > 9))
            {
                throw new InvalidOperationException("Compression level must be between 0 (none) and 9 (maximum).");
            }

            // Validate JPEG quality
            if (JpegQuality.HasValue && (JpegQuality.Value < 0 || JpegQuality.Value > 100))
            {
                throw new InvalidOperationException("JPEG quality must be between 0 and 100.");
            }

            // Validate TOC levels
            if (TocLevels.HasValue && (TocLevels.Value < 1 || TocLevels.Value > 6))
            {
                throw new InvalidOperationException("TOC levels must be between 1 and 6.");
            }

            // Validate that input files are provided
            if (InputFiles == null || InputFiles.Count == 0)
            {
                throw new InvalidOperationException("At least one input file must be specified.");
            }
        }

        /// <summary>
        /// Builds the command-line arguments for HTMLDOC.
        /// </summary>
        /// <returns>A list of command-line arguments.</returns>
        public List<string> BuildCommandLineArguments()
        {
            var args = new List<string>();

            // Output format
            if (OutputFormat.HasValue)
            {
                args.Add("-t");
                args.Add(GetFormatString(OutputFormat.Value));
            }

            // Document mode
            if (DocumentMode.HasValue)
            {
                args.Add(GetDocumentModeString(DocumentMode.Value));
            }

            // Output file or directory
            if (!string.IsNullOrWhiteSpace(OutputFile))
            {
                args.Add("-f");
                args.Add(OutputFile!);
            }
            else if (!string.IsNullOrWhiteSpace(OutputDirectory))
            {
                args.Add("-d");
                args.Add(OutputDirectory!);
            }

            // Page size
            if (PageSize.HasValue)
            {
                if (PageSize.Value == Enums.PageSize.Custom && CustomPageSize != null)
                {
                    args.Add("--size");
                    args.Add(CustomPageSize.ToString());
                }
                else if (PageSize.Value != Enums.PageSize.Custom)
                {
                    args.Add("--size");
                    args.Add(GetPageSizeString(PageSize.Value));
                }
            }

            // Page orientation
            if (PageOrientation.HasValue)
            {
                args.Add(PageOrientation.Value == Enums.PageOrientation.Portrait 
                    ? "--portrait" 
                    : "--landscape");
            }

            // Margins
            if (TopMargin.HasValue)
            {
                args.Add("--top");
                args.Add(FormatMargin(TopMargin.Value, MarginUnit));
            }
            if (BottomMargin.HasValue)
            {
                args.Add("--bottom");
                args.Add(FormatMargin(BottomMargin.Value, MarginUnit));
            }
            if (LeftMargin.HasValue)
            {
                args.Add("--left");
                args.Add(FormatMargin(LeftMargin.Value, MarginUnit));
            }
            if (RightMargin.HasValue)
            {
                args.Add("--right");
                args.Add(FormatMargin(RightMargin.Value, MarginUnit));
            }

            // Browser width
            if (BrowserWidth.HasValue)
            {
                args.Add("--browserwidth");
                args.Add(BrowserWidth.Value.ToString());
            }

            // Headers and footers
            if (!string.IsNullOrWhiteSpace(Header))
            {
                args.Add("--header");
                args.Add(Header!);
            }
            if (!string.IsNullOrWhiteSpace(Footer))
            {
                args.Add("--footer");
                args.Add(Footer!);
            }
            if (!string.IsNullOrWhiteSpace(Header1))
            {
                args.Add("--header1");
                args.Add(Header1!);
            }

            // Header/footer font
            if (HeaderFooterFont.HasValue)
            {
                args.Add("--headfootfont");
                args.Add(GetFontString(HeaderFooterFont.Value));
            }
            if (HeaderFooterSize.HasValue)
            {
                args.Add("--headfootsize");
                args.Add(HeaderFooterSize.Value.ToString("F1"));
            }

            // Title page
            if (GenerateTitle.HasValue)
            {
                args.Add(GenerateTitle.Value ? "--title" : "--no-title");
            }
            if (!string.IsNullOrWhiteSpace(TitleFile))
            {
                args.Add("--titlefile");
                args.Add(TitleFile!);
            }
            if (!string.IsNullOrWhiteSpace(TitleImage))
            {
                args.Add("--titleimage");
                args.Add(TitleImage!);
            }

            // Table of contents
            if (GenerateToc.HasValue)
            {
                args.Add(GenerateToc.Value ? "--toc" : "--no-toc");
            }
            if (TocLevels.HasValue)
            {
                args.Add("--toclevels");
                args.Add(TocLevels.Value.ToString());
            }
            if (!string.IsNullOrWhiteSpace(TocTitle))
            {
                args.Add("--toctitle");
                args.Add(TocTitle!);
            }
            if (!string.IsNullOrWhiteSpace(TocHeader))
            {
                args.Add("--tocheader");
                args.Add(TocHeader!);
            }
            if (!string.IsNullOrWhiteSpace(TocFooter))
            {
                args.Add("--tocfooter");
                args.Add(TocFooter!);
            }

            // Fonts
            if (BodyFont.HasValue)
            {
                args.Add("--bodyfont");
                args.Add(GetFontString(BodyFont.Value));
            }
            if (HeadingFont.HasValue)
            {
                args.Add("--headingfont");
                args.Add(GetFontString(HeadingFont.Value));
            }
            if (FontSize.HasValue)
            {
                args.Add("--fontsize");
                args.Add(FontSize.Value.ToString("F1"));
            }
            if (FontSpacing.HasValue)
            {
                args.Add("--fontspacing");
                args.Add(FontSpacing.Value.ToString("F2"));
            }

            // Colors
            if (ColorOutput.HasValue)
            {
                args.Add(ColorOutput.Value ? "--color" : "--gray");
            }
            if (!string.IsNullOrWhiteSpace(BodyColor))
            {
                args.Add("--bodycolor");
                args.Add(BodyColor!);
            }
            if (!string.IsNullOrWhiteSpace(TextColor))
            {
                args.Add("--textcolor");
                args.Add(TextColor!);
            }
            if (!string.IsNullOrWhiteSpace(LinkColor))
            {
                args.Add("--linkcolor");
                args.Add(LinkColor!);
            }

            // PDF Security
            if (EnableEncryption.HasValue)
            {
                args.Add(EnableEncryption.Value ? "--encryption" : "--no-encryption");
            }
            if (!string.IsNullOrWhiteSpace(UserPassword))
            {
                args.Add("--user-password");
                args.Add(UserPassword!);
            }
            if (!string.IsNullOrWhiteSpace(OwnerPassword))
            {
                args.Add("--owner-password");
                args.Add(OwnerPassword!);
            }
            if (Permissions.HasValue)
            {
                args.Add("--permissions");
                args.Add(GetPermissionsString(Permissions.Value));
            }

            // Compression and quality
            if (Compression.HasValue)
            {
                if (Compression.Value == 0)
                {
                    args.Add("--no-compression");
                }
                else
                {
                    args.Add($"--compression={Compression.Value}");
                }
            }
            if (JpegQuality.HasValue)
            {
                args.Add($"--jpeg={JpegQuality.Value}");
            }
            if (EmbedFonts.HasValue)
            {
                args.Add(EmbedFonts.Value ? "--embedfonts" : "--no-embedfonts");
            }

            // Output control
            if (Verbose)
            {
                args.Add("--verbose");
            }
            if (Quiet)
            {
                args.Add("--quiet");
            }
            if (!string.IsNullOrWhiteSpace(Charset))
            {
                args.Add("--charset");
                args.Add(Charset!);
            }

            // Input files (must be last)
            args.AddRange(InputFiles);

            return args;
        }

        /// <summary>
        /// Formats a header or footer string from left, center, and right components.
        /// </summary>
        /// <param name="left">Left content (use "." for blank).</param>
        /// <param name="center">Center content (use "." for blank).</param>
        /// <param name="right">Right content (use "." for blank).</param>
        /// <returns>A three-character format string.</returns>
        public static string FormatHeaderFooter(string left, string center, string right)
        {
            if (string.IsNullOrEmpty(left)) left = ".";
            if (string.IsNullOrEmpty(center)) center = ".";
            if (string.IsNullOrEmpty(right)) right = ".";

            // Ensure single character for each position
            left = left.Length > 1 ? left.Substring(0, 1) : left;
            center = center.Length > 1 ? center.Substring(0, 1) : center;
            right = right.Length > 1 ? right.Substring(0, 1) : right;

            return left + center + right;
        }

        #endregion

        #region Private Helper Methods

        private string GetFormatString(OutputFormat format)
        {
            return format switch
            {
                Enums.OutputFormat.Pdf => "pdf",
                Enums.OutputFormat.Pdf11 => "pdf11",
                Enums.OutputFormat.Pdf12 => "pdf12",
                Enums.OutputFormat.Pdf13 => "pdf13",
                Enums.OutputFormat.Pdf14 => "pdf14",
                Enums.OutputFormat.PostScript => "ps",
                Enums.OutputFormat.PostScript1 => "ps1",
                Enums.OutputFormat.PostScript2 => "ps2",
                Enums.OutputFormat.PostScript3 => "ps3",
                Enums.OutputFormat.Html => "html",
                Enums.OutputFormat.HtmlSep => "htmlsep",
                Enums.OutputFormat.Epub => "epub",
                _ => "pdf"
            };
        }

        private string GetDocumentModeString(DocumentMode mode)
        {
            return mode switch
            {
                Enums.DocumentMode.Book => "--book",
                Enums.DocumentMode.WebPage => "--webpage",
                Enums.DocumentMode.Continuous => "--continuous",
                _ => "--book"
            };
        }

        private string GetPageSizeString(PageSize size)
        {
            return size switch
            {
                Enums.PageSize.Letter => "Letter",
                Enums.PageSize.A4 => "A4",
                Enums.PageSize.A3 => "A3",
                Enums.PageSize.Legal => "Legal",
                Enums.PageSize.Tabloid => "Tabloid",
                Enums.PageSize.Universal => "Universal",
                _ => "Letter"
            };
        }

        private string GetFontString(FontTypeface font)
        {
            return font switch
            {
                FontTypeface.Arial => "Arial",
                FontTypeface.Courier => "Courier",
                FontTypeface.Helvetica => "Helvetica",
                FontTypeface.Monospace => "Monospace",
                FontTypeface.Sans => "Sans",
                FontTypeface.Serif => "Serif",
                FontTypeface.Times => "Times",
                _ => "Helvetica"
            };
        }

        private string FormatMargin(double value, string unit)
        {
            return $"{value}{unit}";
        }

        private string GetPermissionsString(PdfPermission permissions)
        {
            var permList = new List<string>();

            if (permissions.HasFlag(PdfPermission.All))
            {
                return "all";
            }
            if (permissions == PdfPermission.None)
            {
                return "none";
            }

            if (permissions.HasFlag(PdfPermission.Print))
                permList.Add("print");
            if (permissions.HasFlag(PdfPermission.Copy))
                permList.Add("copy");
            if (permissions.HasFlag(PdfPermission.Modify))
                permList.Add("modify");
            if (permissions.HasFlag(PdfPermission.Annotate))
                permList.Add("annotate");

            if (permissions.HasFlag(PdfPermission.NoPrint))
                permList.Add("no-print");
            if (permissions.HasFlag(PdfPermission.NoCopy))
                permList.Add("no-copy");
            if (permissions.HasFlag(PdfPermission.NoModify))
                permList.Add("no-modify");
            if (permissions.HasFlag(PdfPermission.NoAnnotate))
                permList.Add("no-annotate");

            return string.Join(",", permList);
        }

        #endregion
    }
}
