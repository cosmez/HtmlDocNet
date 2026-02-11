# HtmlDocNet

A comprehensive .NET wrapper for the [HTMLDOC](https://www.msweet.org/htmldoc/) command-line tool, enabling conversion of HTML and Markdown files to PDF, PostScript, and EPUB formats.

## Features

- 🚀 **Async-first API** - Modern async/await pattern with cancellation support
- 🎯 **Type-safe configuration** - Strongly-typed enums and models for all options
- 📦 **Multiple output methods** - Generate to file, stream, byte array, or stdout
- ⚡ **Cross-framework support** - Targets .NET Standard 2.0, .NET 6.0, and .NET 8.0
- 🔍 **Comprehensive error parsing** - Structured error messages with severity levels
- 📊 **Generation statistics** - Page count and byte count extraction
- 🛡️ **PDF security** - Support for encryption, passwords, and permissions
- 📖 **Table of contents** - Automatic TOC generation for book mode

## Installation

### Prerequisites

You must have HTMLDOC installed on your system:

**Windows:**
- Download from [HTMLDOC Releases](https://github.com/michaelrsweet/htmldoc/releases)
- Install to default location: `C:\Program Files\HTMLDOC\htmldoc.exe`

**Linux/macOS:**
```bash
# Ubuntu/Debian
sudo apt-get install htmldoc

# macOS (Homebrew)
brew install htmldoc

# Fedora/RHEL
sudo dnf install htmldoc
```

### NuGet Package

```bash
dotnet add package HtmlDocNet
```

*Note: Package not yet published - coming soon!*

## Quick Start

### Basic PDF Generation

```csharp
using HtmlDocNet;
using HtmlDocNet.Enums;

// Create instance (auto-discovers HTMLDOC executable)
var htmlDoc = new HtmlDoc();

// Generate PDF from HTML file
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf14)
    .SetDocumentMode(DocumentMode.Book)
    .GenerateToFileAsync("output.pdf");

if (result.Success)
{
    Console.WriteLine($"Generated {result.PageCount} pages");
    Console.WriteLine($"Output size: {result.BytesWritten} bytes");
}
else
{
    Console.WriteLine($"Errors: {result.Errors.Count}");
    foreach (var error in result.Errors)
    {
        Console.WriteLine($"  {error.Severity}: {error.Message}");
    }
}
```

### Custom Page Layout

```csharp
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetPageSize(PageSize.A4)
    .SetOrientation(PageOrientation.Landscape)
    .SetMargins(1, 1, 0.75, 0.75, "in")
    .GenerateToFileAsync("output.pdf");
```

### Headers and Footers

```csharp
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetHeader("t", "c", "1")  // Title, center, page number
    .SetFooter(".", "D", ".")   // Nothing, date, nothing
    .SetHeaderFooterFont(FontTypeface.Helvetica, 10)
    .GenerateToFileAsync("output.pdf");
```

**Header/Footer Format Codes:**
- `.` - Blank
- `t` - Document title
- `c` - Chapter heading (current H1)
- `1` - Page number (1, 2, 3, ...)
- `i` - Page number (i, ii, iii, ...)
- `D` - Date (MM/DD/YYYY)
- `d` - Date (DD/MM/YYYY)
- `T` - Time

### Table of Contents

```csharp
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .EnableTableOfContents(3, "Table of Contents")
    .SetTocHeader(".", ".", "i")  // TOC uses roman numerals
    .SetTocFooter(".", ".", ".")
    .GenerateToFileAsync("output.pdf");
```

### PDF Security

```csharp
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetPdfEncryption(
        userPassword: "read123",
        ownerPassword: "edit456",
        encryption128Bit: true
    )
    .SetPdfPermissions(
        PdfPermission.PrintDocument | 
        PdfPermission.CopyText |
        PdfPermission.AnnotateDocument
    )
    .GenerateToFileAsync("output.pdf");
```

### Multiple Input Files

```csharp
var result = await htmlDoc
    .AddFiles("chapter1.html", "chapter2.html", "chapter3.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetPageSize(PageSize.Letter)
    .GenerateToFileAsync("book.pdf");
```

### Generate to Stream

```csharp
using (var fileStream = File.Create("output.pdf"))
{
    var result = await htmlDoc
        .AddFile("document.html")
        .SetOutputFormat(OutputFormat.Pdf)
        .SetDocumentMode(DocumentMode.Book)
        .GenerateToStreamAsync(fileStream);
}
```

### Generate to Byte Array

```csharp
byte[] pdfBytes = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .GenerateToBytesAsync();

// Use bytes (e.g., send in HTTP response, save to database, etc.)
await File.WriteAllBytesAsync("output.pdf", pdfBytes);
```

### Font and Color Customization

```csharp
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetBodyFont(FontTypeface.Times)
    .SetHeadingFont(FontTypeface.Helvetica)
    .SetFontSize(11)
    .SetFontSpacing(1.2)
    .SetColorMode(true)
    .SetBodyColor("#FFFFFF")
    .SetTextColor("#333333")
    .SetLinkColor("#0066CC")
    .GenerateToFileAsync("output.pdf");
```

### Compression and Quality

```csharp
var result = await htmlDoc
    .AddFile("document.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetCompression(9)      // 0-9 (9 = maximum compression)
    .SetJpegQuality(85)     // 0-100 (85 = good quality/size balance)
    .GenerateToFileAsync("output.pdf");
```

### Custom Executable Path

```csharp
// Specify custom HTMLDOC location
var htmlDoc = new HtmlDoc("/custom/path/to/htmldoc");

// Or find it manually
var executablePath = HtmlDoc.FindExecutable();
if (executablePath != null)
{
    var htmlDoc = new HtmlDoc(executablePath);
}
```

### Method Chaining (Optional)

While all configuration methods return `this` for chaining, you can also use a traditional imperative style:

```csharp
var htmlDoc = new HtmlDoc();
htmlDoc.AddFile("document.html");
htmlDoc.SetOutputFormat(OutputFormat.Pdf);
htmlDoc.SetDocumentMode(DocumentMode.Book);
htmlDoc.SetPageSize(PageSize.A4);
htmlDoc.SetMargins(1, 1, 1, 1, "in");

var result = await htmlDoc.GenerateToFileAsync("output.pdf");
```

## API Reference

### HtmlDoc Class

#### Constructor
- `HtmlDoc()` - Auto-discovers HTMLDOC executable
- `HtmlDoc(string executablePath)` - Uses specified executable path

#### Input Management
- `AddFile(string filePath)` - Add single HTML/Markdown file
- `AddUrl(string url)` - Add single URL
- `AddFiles(params string[] filePaths)` - Add multiple files
- `AddFiles(IEnumerable<string> filePaths)` - Add file collection
- `ClearFiles()` - Remove all input files
- `GetInputFiles()` - Get list of current input files

#### Output Format & Mode
- `SetOutputFormat(OutputFormat format)` - PDF, PS, EPUB, HTML
- `SetDocumentMode(DocumentMode mode)` - Book or Webpage

#### Page Layout
- `SetPageSize(PageSize size)` - A4, Letter, Legal, etc.
- `SetPageSize(double width, double height, string units)` - Custom size
- `SetOrientation(PageOrientation orientation)` - Portrait or Landscape
- `SetMargins(double top, double right, double bottom, double left, string units)` - Page margins
- `EnableLandscape()` / `DisableLandscape()` - Landscape mode

#### Headers & Footers
- `SetHeader(string left, string center, string right)` - Page header
- `SetFooter(string left, string center, string right)` - Page footer
- `SetHeaderFooterFont(FontTypeface typeface, double size)` - Header/footer font
- `SetTocHeader(string left, string center, string right)` - TOC header
- `SetTocFooter(string left, string center, string right)` - TOC footer

#### Fonts & Colors
- `SetBodyFont(FontTypeface typeface)` - Body text font
- `SetHeadingFont(FontTypeface typeface)` - Heading font
- `SetFontSize(double size)` - Base font size
- `SetFontSpacing(double spacing)` - Line height multiplier
- `SetColorMode(bool enabled)` - Enable/disable color
- `SetBodyColor(string hexColor)` - Background color
- `SetTextColor(string hexColor)` - Text color
- `SetLinkColor(string hexColor)` - Hyperlink color

#### Table of Contents
- `EnableTableOfContents(int levels, string title)` - Enable TOC
- `DisableTableOfContents()` - Disable TOC
- `SetTocLevels(int levels)` - TOC depth (1-6)
- `SetTocTitle(string title)` - TOC title page text

#### PDF Security
- `SetPdfEncryption(string userPassword, string ownerPassword, bool encryption128Bit)` - Encrypt PDF
- `SetPdfPermissions(PdfPermission permissions)` - Set PDF permissions

#### Compression & Quality
- `SetCompression(int level)` - Compression level (0-9)
- `SetJpegQuality(int quality)` - JPEG quality (0-100)

#### Output Control
- `SetOutputDirectory(string directory)` - Output directory (HTML only)
- `SetCharacterSet(string charset)` - Character encoding
- `SetTitleFile(string filePath)` - Custom title page

#### Output Generation
- `GenerateToFileAsync(string outputPath, CancellationToken cancellationToken = default)` - Generate to file
- `GenerateToStreamAsync(Stream outputStream, CancellationToken cancellationToken = default)` - Generate to stream
- `GenerateToBytesAsync(CancellationToken cancellationToken = default)` - Generate to byte array
- `GenerateToStdoutAsync(CancellationToken cancellationToken = default)` - Capture stdout

#### Utilities
- `ValidateConfiguration()` - Validate current settings (throws if invalid)
- `Reset()` - Clear all settings to defaults
- `static FindExecutable()` - Find HTMLDOC executable path

### Enums

#### OutputFormat
- `Pdf`, `Pdf11`, `Pdf12`, `Pdf13`, `Pdf14` - PDF versions
- `Ps`, `Ps1`, `Ps2`, `Ps3` - PostScript versions
- `Html` - HTML output
- `Epub` - EPUB ebook format

#### DocumentMode
- `Book` - Book mode with chapters (requires H1 headings)
- `Webpage` - Single continuous webpage

#### PageSize
- `Letter`, `Legal`, `A4`, `A3`, `A5`, `B4`, `B5`, `Tabloid`, `Universal`

#### PageOrientation
- `Portrait`, `Landscape`

#### FontTypeface
- `Courier`, `Times`, `Helvetica`, `Monospace`, `Sans`, `Serif`

#### PdfPermission (Flags Enum)
- `PrintDocument`, `ModifyDocument`, `CopyText`, `AnnotateDocument`

### HtmlDocResult Class

Properties returned after generation:

```csharp
public class HtmlDocResult
{
    public bool Success { get; set; }           // True if no errors
    public int ExitCode { get; set; }           // Process exit code
    public string StdOut { get; set; }          // Standard output
    public string StdErr { get; set; }          // Standard error
    public List<ErrorMessage> Errors { get; set; }  // Parsed errors/warnings
    public int? PageCount { get; set; }         // Pages generated (if available)
    public long? BytesWritten { get; set; }     // Bytes written (if available)
    public bool HasErrors { get; }              // True if any error-severity messages
    public bool HasWarnings { get; }            // True if any warnings
}
```

## Advanced Usage

### Error Handling

```csharp
try
{
    var htmlDoc = new HtmlDoc();
    
    // ValidateConfiguration throws InvalidOperationException if settings are invalid
    htmlDoc.ValidateConfiguration();
    
    var result = await htmlDoc
        .AddFile("document.html")
        .SetOutputFormat(OutputFormat.Pdf)
        .SetDocumentMode(DocumentMode.Book)
        .GenerateToFileAsync("output.pdf");
    
    if (!result.Success)
    {
        Console.WriteLine($"Generation failed with exit code {result.ExitCode}");
        
        foreach (var error in result.Errors)
        {
            Console.WriteLine($"[{error.Severity}] ERR{error.Code:D3}: {error.Message}");
        }
    }
}
catch (FileNotFoundException ex)
{
    Console.WriteLine("HTMLDOC not found. Please install HTMLDOC.");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Invalid configuration: {ex.Message}");
}
```

### Cancellation Support

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));

try
{
    var result = await htmlDoc
        .AddFile("large-document.html")
        .SetOutputFormat(OutputFormat.Pdf)
        .SetDocumentMode(DocumentMode.Book)
        .GenerateToFileAsync("output.pdf", cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Generation cancelled or timed out");
}
```

### Reusing HtmlDoc Instance

```csharp
var htmlDoc = new HtmlDoc();

// Generate first document
await htmlDoc
    .AddFile("doc1.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .GenerateToFileAsync("output1.pdf");

// Reset and generate second document
htmlDoc.Reset();

await htmlDoc
    .AddFile("doc2.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.Book)
    .SetPageSize(PageSize.A4)
    .GenerateToFileAsync("output2.pdf");
```

## Troubleshooting

### HTMLDOC Not Found

**Error:** `FileNotFoundException: Could not find HTMLDOC executable`

**Solution:**
1. Ensure HTMLDOC is installed on your system
2. Verify installation location matches expected paths
3. Use custom path: `new HtmlDoc("/path/to/htmldoc")`
4. Check if executable is in PATH: `HtmlDoc.FindExecutable()`

### Empty PDF Output

**Error:** Generated PDF has 0 pages

**Common Causes:**
1. Missing `SetDocumentMode()` - must specify `Book` or `Webpage`
2. In Book mode, content before first `<H1>` tag is ignored
3. Invalid HTML structure

**Solution:**
```csharp
// Always set document mode
htmlDoc.SetDocumentMode(DocumentMode.Book);  // or DocumentMode.Webpage

// In Book mode, ensure HTML has H1 headings
```

### Directory Output Error

**Error:** `OutputDirectory is incompatible with PDF/EPUB formats`

**Solution:**
```csharp
// OutputDirectory only works with HTML format
htmlDoc
    .SetOutputFormat(OutputFormat.Html)  // Not PDF!
    .SetOutputDirectory("./output-html/");
```

### Invalid Compression Range

**Error:** `Compression level must be between 0 and 9`

**Solution:**
```csharp
htmlDoc.SetCompression(9);  // Valid: 0-9
```

### Invalid JPEG Quality

**Error:** `JPEG quality must be between 0 and 100`

**Solution:**
```csharp
htmlDoc.SetJpegQuality(85);  // Valid: 0-100
```

## Requirements

- .NET Standard 2.0, .NET 6.0, or .NET 8.0 compatible runtime
- HTMLDOC 1.9.x or later installed on the system

## Supported Platforms

- Windows (x64, x86)
- Linux (x64, ARM)
- macOS (x64, ARM64)

## Project Structure

```
HtmlDocNet/
├── Enums/              # OutputFormat, PageSize, FontTypeface, etc.
├── Models/             # HtmlDocOptions, HtmlDocResult, ErrorMessage
├── Exceptions/         # HtmlDocException
├── HtmlDoc.cs          # Main public API
├── HtmlDocProcess.cs   # Process execution wrapper
└── ErrorParser.cs      # Error message parser

HtmlDocNet.Tests/
├── Unit/              # Unit tests for all components
└── Integration/       # Integration tests with real HTMLDOC
```

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

MIT License - see LICENSE file for details

## Acknowledgments

- [HTMLDOC](https://www.msweet.org/htmldoc/) by Michael R Sweet - The underlying HTML to PDF converter
- Inspired by the need for a modern, type-safe .NET wrapper

## See Also

- [HTMLDOC Documentation](https://www.msweet.org/htmldoc/htmldoc.html)
- [HTMLDOC GitHub](https://github.com/michaelrsweet/htmldoc)

## Version History

### 1.0.0 (Planned)
- Initial release
- Support for 36 core HTMLDOC options
- Async-first API
- Multi-framework targeting (.NET Standard 2.0, .NET 6.0, .NET 8.0)
- Comprehensive error parsing
- 175 unit and integration tests

---

## About This Package

This package was generated using **GitHub Copilot**.

Manually tested and built for my own needs. **Use with care**.
