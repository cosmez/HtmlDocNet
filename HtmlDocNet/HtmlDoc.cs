using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using HtmlDocNet.Core;
using HtmlDocNet.Enums;
using HtmlDocNet.Models;

namespace HtmlDocNet
{
    /// <summary>
    /// Main API class for generating PDF, PostScript, HTML, and EPUB documents from HTML/Markdown files.
    /// </summary>
    public partial class HtmlDoc
    {
        private readonly HtmlDocProcess _process;
        private readonly HtmlDocOptions _options;

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="HtmlDoc"/> class.
        /// </summary>
        /// <param name="executablePath">
        /// Optional path to the htmldoc executable. If not provided, attempts to find it in default locations.
        /// </param>
        public HtmlDoc(string? executablePath = null)
        {
            var path = executablePath ?? HtmlDocProcess.FindExecutable();
            if (path == null)
            {
                throw new FileNotFoundException(
                    "HTMLDOC executable not found. Please install HTMLDOC or provide the executable path explicitly.");
            }

            _process = new HtmlDocProcess(path);
            _options = new HtmlDocOptions();
        }

        #endregion

        #region Input Management

        /// <summary>
        /// Adds a single HTML or Markdown file to the input list.
        /// </summary>
        /// <param name="filePath">The path to the file.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc AddFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));
            }

            _options.InputFiles.Add(filePath);
            return this;
        }

        /// <summary>
        /// Adds a URL to the input list.
        /// </summary>
        /// <param name="url">The URL to add.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc AddUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                throw new ArgumentException("URL cannot be null or empty.", nameof(url));
            }

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || 
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new ArgumentException("URL must be a valid HTTP or HTTPS URL.", nameof(url));
            }

            _options.InputFiles.Add(url);
            return this;
        }

        /// <summary>
        /// Adds multiple files to the input list.
        /// </summary>
        /// <param name="filePaths">The file paths to add.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc AddFiles(IEnumerable<string> filePaths)
        {
            if (filePaths == null)
            {
                throw new ArgumentNullException(nameof(filePaths));
            }

            foreach (var file in filePaths)
            {
                AddFile(file);
            }

            return this;
        }

        /// <summary>
        /// Adds multiple files to the input list.
        /// </summary>
        /// <param name="filePaths">The file paths to add.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc AddFiles(params string[] filePaths)
        {
            return AddFiles((IEnumerable<string>)filePaths);
        }

        /// <summary>
        /// Clears all input files.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc ClearFiles()
        {
            _options.InputFiles.Clear();
            return this;
        }

        /// <summary>
        /// Gets a read-only collection of input files.
        /// </summary>
        /// <returns>The input files.</returns>
        public IReadOnlyList<string> GetInputFiles()
        {
            return _options.InputFiles.AsReadOnly();
        }

        #endregion

        #region Output Format & Mode

        /// <summary>
        /// Sets the output format.
        /// </summary>
        /// <param name="format">The output format.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetOutputFormat(OutputFormat format)
        {
            _options.OutputFormat = format;
            return this;
        }

        /// <summary>
        /// Sets the document mode.
        /// </summary>
        /// <param name="mode">The document mode.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetDocumentMode(DocumentMode mode)
        {
            _options.DocumentMode = mode;
            return this;
        }

        #endregion

        #region Page Layout

        /// <summary>
        /// Sets the page size.
        /// </summary>
        /// <param name="size">The page size.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetPageSize(PageSize size)
        {
            _options.PageSize = size;
            return this;
        }

        /// <summary>
        /// Sets a custom page size.
        /// </summary>
        /// <param name="width">The page width.</param>
        /// <param name="height">The page height.</param>
        /// <param name="unit">The unit (in, cm, mm, pt). Default is inches.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetPageSize(double width, double height, string unit = "in")
        {
            _options.PageSize = PageSize.Custom;
            _options.CustomPageSize = new CustomPageSize(width, height, unit);
            return this;
        }

        /// <summary>
        /// Sets a custom page size.
        /// </summary>
        /// <param name="customSize">The custom page size.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetPageSize(CustomPageSize customSize)
        {
            _options.PageSize = PageSize.Custom;
            _options.CustomPageSize = customSize ?? throw new ArgumentNullException(nameof(customSize));
            return this;
        }

        /// <summary>
        /// Sets the page orientation.
        /// </summary>
        /// <param name="orientation">The page orientation.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetOrientation(PageOrientation orientation)
        {
            _options.PageOrientation = orientation;
            return this;
        }

        /// <summary>
        /// Sets the page margins.
        /// </summary>
        /// <param name="top">Top margin.</param>
        /// <param name="bottom">Bottom margin.</param>
        /// <param name="left">Left margin.</param>
        /// <param name="right">Right margin.</param>
        /// <param name="unit">The unit (in, cm, mm, pt). Default is points.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetMargins(double? top = null, double? bottom = null, double? left = null, double? right = null, string unit = "pt")
        {
            _options.TopMargin = top;
            _options.BottomMargin = bottom;
            _options.LeftMargin = left;
            _options.RightMargin = right;
            _options.MarginUnit = unit;
            return this;
        }

        /// <summary>
        /// Sets the browser width in pixels (used for HTML rendering).
        /// </summary>
        /// <param name="pixels">The width in pixels.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetBrowserWidth(int pixels)
        {
            _options.BrowserWidth = pixels;
            return this;
        }

        #endregion

        #region Headers & Footers

        /// <summary>
        /// Sets the page header.
        /// </summary>
        /// <param name="left">Left header content (t=title, h=heading, l=logo, 1=page#, etc.).</param>
        /// <param name="center">Center header content. Default is "." (blank).</param>
        /// <param name="right">Right header content. Default is "." (blank).</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetHeader(string left, string center = ".", string right = ".")
        {
            _options.Header = HtmlDocOptions.FormatHeaderFooter(left, center, right);
            return this;
        }

        /// <summary>
        /// Sets the page footer.
        /// </summary>
        /// <param name="left">Left footer content.</param>
        /// <param name="center">Center footer content. Default is "." (blank).</param>
        /// <param name="right">Right footer content. Default is "." (blank).</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetFooter(string left, string center = ".", string right = ".")
        {
            _options.Footer = HtmlDocOptions.FormatHeaderFooter(left, center, right);
            return this;
        }

        /// <summary>
        /// Sets the first page header (for title page).
        /// </summary>
        /// <param name="left">Left header content.</param>
        /// <param name="center">Center header content. Default is "." (blank).</param>
        /// <param name="right">Right header content. Default is "." (blank).</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetFirstPageHeader(string left, string center = ".", string right = ".")
        {
            _options.Header1 = HtmlDocOptions.FormatHeaderFooter(left, center, right);
            return this;
        }

        /// <summary>
        /// Sets the font and size for headers and footers.
        /// </summary>
        /// <param name="font">The font typeface.</param>
        /// <param name="size">The font size in points.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetHeaderFooterFont(FontTypeface font, double size)
        {
            _options.HeaderFooterFont = font;
            _options.HeaderFooterSize = size;
            return this;
        }

        /// <summary>
        /// Disables headers.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc DisableHeaders()
        {
            _options.Header = null;
            _options.Header1 = null;
            return this;
        }

        /// <summary>
        /// Disables footers.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc DisableFooters()
        {
            _options.Footer = null;
            return this;
        }

        #endregion

        #region Fonts & Colors

        /// <summary>
        /// Sets the body font.
        /// </summary>
        /// <param name="font">The font typeface.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetBodyFont(FontTypeface font)
        {
            _options.BodyFont = font;
            return this;
        }

        /// <summary>
        /// Sets the heading font.
        /// </summary>
        /// <param name="font">The font typeface.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetHeadingFont(FontTypeface font)
        {
            _options.HeadingFont = font;
            return this;
        }

        /// <summary>
        /// Sets the base font size in points.
        /// </summary>
        /// <param name="size">The font size.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetFontSize(double size)
        {
            _options.FontSize = size;
            return this;
        }

        /// <summary>
        /// Sets the line spacing multiplier.
        /// </summary>
        /// <param name="spacing">The spacing multiplier (e.g., 1.2 for 120%).</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetFontSpacing(double spacing)
        {
            _options.FontSpacing = spacing;
            return this;
        }

        /// <summary>
        /// Sets the color mode.
        /// </summary>
        /// <param name="color">True for color output, false for grayscale.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetColorMode(bool color)
        {
            _options.ColorOutput = color;
            return this;
        }

        /// <summary>
        /// Sets the page background color.
        /// </summary>
        /// <param name="color">The color (e.g., "#FFFFFF" or "white").</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetBodyColor(string color)
        {
            _options.BodyColor = color;
            return this;
        }

        /// <summary>
        /// Sets the text color.
        /// </summary>
        /// <param name="color">The color (e.g., "#000000" or "black").</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetTextColor(string color)
        {
            _options.TextColor = color;
            return this;
        }

        /// <summary>
        /// Sets the hyperlink color.
        /// </summary>
        /// <param name="color">The color (e.g., "#0000FF" or "blue").</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetLinkColor(string color)
        {
            _options.LinkColor = color;
            return this;
        }

        #endregion

        #region TOC & Title Page

        /// <summary>
        /// Enables the title page.
        /// </summary>
        /// <param name="titleFile">Optional HTML file for custom title page.</param>
        /// <param name="titleImage">Optional image for title page.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc EnableTitlePage(string? titleFile = null, string? titleImage = null)
        {
            _options.GenerateTitle = true;
            _options.TitleFile = titleFile;
            _options.TitleImage = titleImage;
            return this;
        }

        /// <summary>
        /// Disables the title page.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc DisableTitlePage()
        {
            _options.GenerateTitle = false;
            _options.TitleFile = null;
            _options.TitleImage = null;
            return this;
        }

        /// <summary>
        /// Enables the table of contents.
        /// </summary>
        /// <param name="levels">Number of heading levels to include (1-6). Default is 3.</param>
        /// <param name="title">Title for the TOC. Default is "Table of Contents".</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc EnableTableOfContents(int? levels = null, string? title = null)
        {
            _options.GenerateToc = true;
            _options.TocLevels = levels;
            _options.TocTitle = title;
            return this;
        }

        /// <summary>
        /// Disables the table of contents.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc DisableTableOfContents()
        {
            _options.GenerateToc = false;
            _options.TocLevels = null;
            _options.TocTitle = null;
            return this;
        }

        /// <summary>
        /// Sets the TOC page header.
        /// </summary>
        /// <param name="left">Left header content.</param>
        /// <param name="center">Center header content. Default is "." (blank).</param>
        /// <param name="right">Right header content. Default is "." (blank).</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetTocHeader(string left, string center = ".", string right = ".")
        {
            _options.TocHeader = HtmlDocOptions.FormatHeaderFooter(left, center, right);
            return this;
        }

        /// <summary>
        /// Sets the TOC page footer.
        /// </summary>
        /// <param name="left">Left footer content.</param>
        /// <param name="center">Center footer content. Default is "." (blank).</param>
        /// <param name="right">Right footer content. Default is "." (blank).</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetTocFooter(string left, string center = ".", string right = ".")
        {
            _options.TocFooter = HtmlDocOptions.FormatHeaderFooter(left, center, right);
            return this;
        }

        #endregion

        #region PDF Security

        /// <summary>
        /// Enables PDF encryption with optional passwords.
        /// </summary>
        /// <param name="userPassword">Password for opening the PDF. Can be null.</param>
        /// <param name="ownerPassword">Password for modifying permissions. Can be null.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetPdfEncryption(string? userPassword = null, string? ownerPassword = null)
        {
            _options.EnableEncryption = true;
            _options.UserPassword = userPassword;
            _options.OwnerPassword = ownerPassword;
            return this;
        }

        /// <summary>
        /// Sets PDF permissions.
        /// </summary>
        /// <param name="permissions">The permissions flags.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetPdfPermissions(PdfPermission permissions)
        {
            _options.Permissions = permissions;
            return this;
        }

        /// <summary>
        /// Disables PDF encryption.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc DisablePdfEncryption()
        {
            _options.EnableEncryption = false;
            _options.UserPassword = null;
            _options.OwnerPassword = null;
            return this;
        }

        #endregion

        #region Compression & Quality

        /// <summary>
        /// Sets the compression level.
        /// </summary>
        /// <param name="level">Compression level (0=none, 1-9=increasing compression). Default is 1.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetCompression(int level)
        {
            if (level < 0 || level > 9)
            {
                throw new ArgumentOutOfRangeException(nameof(level), "Compression level must be between 0 and 9.");
            }

            _options.Compression = level;
            return this;
        }

        /// <summary>
        /// Sets the JPEG compression quality.
        /// </summary>
        /// <param name="quality">Quality level (0-100). Default is 90.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetJpegQuality(int quality)
        {
            if (quality < 0 || quality > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(quality), "JPEG quality must be between 0 and 100.");
            }

            _options.JpegQuality = quality;
            return this;
        }

        /// <summary>
        /// Enables or disables font embedding.
        /// </summary>
        /// <param name="embed">True to embed fonts, false otherwise.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc EnableEmbedFonts(bool embed = true)
        {
            _options.EmbedFonts = embed;
            return this;
        }

        #endregion

        #region Output Control

        /// <summary>
        /// Enables verbose output.
        /// </summary>
        /// <param name="verbose">True to enable verbose output.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetVerbose(bool verbose = true)
        {
            _options.Verbose = verbose;
            return this;
        }

        /// <summary>
        /// Enables quiet mode (suppresses informational messages).
        /// </summary>
        /// <param name="quiet">True to enable quiet mode.</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetQuiet(bool quiet = true)
        {
            _options.Quiet = quiet;
            return this;
        }

        /// <summary>
        /// Sets the character set.
        /// </summary>
        /// <param name="charset">The character set (e.g., "utf-8", "iso-8859-1").</param>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc SetCharset(string charset)
        {
            _options.Charset = charset;
            return this;
        }

        #endregion

        #region Output Generation

        /// <summary>
        /// Generates the document to a file.
        /// </summary>
        /// <param name="outputPath">The output file path.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The result of the operation.</returns>
        public async Task<HtmlDocResult> GenerateToFileAsync(string outputPath, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException("Output path cannot be null or empty.", nameof(outputPath));
            }

            _options.OutputFile = outputPath;
            _options.OutputDirectory = null;

            return await _process.RunAsync(_options, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Generates the document to a stream.
        /// </summary>
        /// <param name="outputStream">The output stream to write to.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The result of the operation.</returns>
        public async Task<HtmlDocResult> GenerateToStreamAsync(Stream outputStream, CancellationToken cancellationToken = default)
        {
            if (outputStream == null)
            {
                throw new ArgumentNullException(nameof(outputStream));
            }

            if (!outputStream.CanWrite)
            {
                throw new ArgumentException("Stream must be writable.", nameof(outputStream));
            }

            // Create temp file for HTMLDOC output
            var tempFile = Path.GetTempFileName();
            try
            {
                _options.OutputFile = tempFile;
                _options.OutputDirectory = null;

                var result = await _process.RunAsync(_options, cancellationToken).ConfigureAwait(false);

                if (result.Success && File.Exists(tempFile))
                {
                    using (var fileStream = File.OpenRead(tempFile))
                    {
                        await fileStream.CopyToAsync(outputStream, 81920, cancellationToken).ConfigureAwait(false);
                    }
                }

                return result;
            }
            finally
            {
                // Clean up temp file
                if (File.Exists(tempFile))
                {
                    try
                    {
                        File.Delete(tempFile);
                    }
                    catch
                    {
                        // Best effort cleanup
                    }
                }
            }
        }

        /// <summary>
        /// Generates the document to a byte array.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The generated document as a byte array.</returns>
        public async Task<byte[]> GenerateToBytesAsync(CancellationToken cancellationToken = default)
        {
            using (var memoryStream = new MemoryStream())
            {
                await GenerateToStreamAsync(memoryStream, cancellationToken).ConfigureAwait(false);
                return memoryStream.ToArray();
            }
        }

        /// <summary>
        /// Generates the document and returns the result with output data.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The result containing stdout with generated content.</returns>
        public async Task<HtmlDocResult> GenerateToStdoutAsync(CancellationToken cancellationToken = default)
        {
            // Create temp file for HTMLDOC output
            var tempFile = Path.GetTempFileName();
            try
            {
                _options.OutputFile = tempFile;
                _options.OutputDirectory = null;

                var result = await _process.RunAsync(_options, cancellationToken).ConfigureAwait(false);

                return result;
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    try
                    {
                        File.Delete(tempFile);
                    }
                    catch
                    {
                        // Best effort cleanup
                    }
                }
            }
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Finds the HTMLDOC executable in common locations.
        /// </summary>
        /// <returns>The path to the executable, or null if not found.</returns>
        public static string? FindExecutable()
        {
            return HtmlDocProcess.FindExecutable();
        }

        /// <summary>
        /// Validates the current configuration without executing.
        /// </summary>
        public void ValidateConfiguration()
        {
            _options.Validate();
        }

        /// <summary>
        /// Resets all settings to defaults, keeping only the executable path.
        /// </summary>
        /// <returns>This instance for method chaining.</returns>
        public HtmlDoc Reset()
        {
            // Clear all options
            var newOptions = new HtmlDocOptions();
            
            // Copy properties using reflection or manually
            _options.OutputFormat = newOptions.OutputFormat;
            _options.DocumentMode = newOptions.DocumentMode;
            _options.InputFiles = new List<string>();
            _options.OutputFile = null;
            _options.OutputDirectory = null;
            _options.PageSize = newOptions.PageSize;
            _options.CustomPageSize = null;
            _options.PageOrientation = newOptions.PageOrientation;
            _options.TopMargin = null;
            _options.BottomMargin = null;
            _options.LeftMargin = null;
            _options.RightMargin = null;
            _options.MarginUnit = newOptions.MarginUnit;
            _options.BrowserWidth = newOptions.BrowserWidth;
            _options.Header = null;
            _options.Footer = null;
            _options.Header1 = null;
            _options.HeaderFooterFont = newOptions.HeaderFooterFont;
            _options.HeaderFooterSize = newOptions.HeaderFooterSize;
            _options.GenerateTitle = newOptions.GenerateTitle;
            _options.TitleFile = null;
            _options.TitleImage = null;
            _options.GenerateToc = newOptions.GenerateToc;
            _options.TocLevels = newOptions.TocLevels;
            _options.TocTitle = null;
            _options.TocHeader = null;
            _options.TocFooter = null;
            _options.BodyFont = newOptions.BodyFont;
            _options.HeadingFont = newOptions.HeadingFont;
            _options.FontSize = newOptions.FontSize;
            _options.FontSpacing = newOptions.FontSpacing;
            _options.ColorOutput = newOptions.ColorOutput;
            _options.BodyColor = null;
            _options.TextColor = null;
            _options.LinkColor = null;
            _options.EnableEncryption = newOptions.EnableEncryption;
            _options.UserPassword = null;
            _options.OwnerPassword = null;
            _options.Permissions = newOptions.Permissions;
            _options.Compression = newOptions.Compression;
            _options.JpegQuality = newOptions.JpegQuality;
            _options.EmbedFonts = newOptions.EmbedFonts;
            _options.Verbose = newOptions.Verbose;
            _options.Quiet = newOptions.Quiet;
            _options.Charset = null;

            return this;
        }

        #endregion
    }
}
