# HtmlDocNet Sample Console Application

This console application demonstrates common usage scenarios of the HtmlDocNet library.

## Features

The sample application includes 5 demo scenarios:

1. **Simple Conversion** - Basic HTML to PDF conversion
2. **Book with TOC** - Multi-chapter book with table of contents
3. **Custom Formatting** - Custom headers, footers, fonts, and colors
4. **Secure PDF** - Password-protected PDF with permissions
5. **Quick Conversion** - Using static factory methods

## Prerequisites

- .NET 8.0 or later
- HTMLDOC installed on your system

## Running the Samples

```bash
# Run all demos (default)
dotnet run

# Run specific demo
dotnet run -- -simple
dotnet run -- -book
dotnet run -- -custom
dotnet run -- -secure
dotnet run -- -quick
```

## Demo Descriptions

### 1. Simple Conversion (-simple)
Demonstrates basic HTML to PDF conversion with minimal configuration.

**Output:** `output/simple-output.pdf`

### 2. Book with TOC (-book)
Creates a multi-chapter book from three HTML files with:
- Table of contents with Roman numeral page numbers
- Chapter headings in headers
- Date in footers
- A4 page size

**Output:** `output/book-with-toc.pdf`

### 3. Custom Formatting (-custom)
Shows advanced formatting options:
- Custom page margins
- Custom header and footer using `HeaderFooterFormatter` helpers
- Different fonts for body and headings
- Custom colors and spacing
- Compression settings

**Output:** `output/formatted-output.pdf`

### 4. Secure PDF (-secure)
Demonstrates PDF security features:
- User password: `view123`
- Owner password: `admin456`
- Permissions: Print and Copy only

**Output:** `output/secure-output.pdf`

### 5. Quick Conversion (-quick)
Uses the static `QuickConvertAsync` factory method for rapid PDF generation with minimal code.

**Output:** `output/quick-output.pdf`

## Output Location

All generated PDFs are saved to the `output` directory in the same folder as the executable.

## Code Examples

### Simple Conversion
```csharp
var htmlDoc = new HtmlDoc();
var result = await htmlDoc
    .AddFile("simple.html")
    .SetOutputFormat(OutputFormat.Pdf)
    .SetDocumentMode(DocumentMode.WebPage)
    .SetPageSize(PageSize.Letter)
    .GenerateToFileAsync("output.pdf");
```

### Using Header/Footer Formatter
```csharp
var headerFormat = HeaderFooterFormatter.TitleWithDate();
var footerFormat = HeaderFooterFormatter.DateWithPageNumber();

var result = await htmlDoc
    .SetHeader(headerFormat.Left, headerFormat.Center, headerFormat.Right)
    .SetFooter(footerFormat.Left, footerFormat.Center, footerFormat.Right)
    .GenerateToFileAsync("output.pdf");
```

### Quick Conversion
```csharp
var result = await HtmlDoc.QuickConvertAsync(
    "input.html",
    "output.pdf",
    OutputFormat.Pdf,
    DocumentMode.WebPage);
```

## Learning More

- See [README.md](../../README.md) for full API documentation
- Explore the source code in [Program.cs](Program.cs) for implementation details
- Review the test suite in `HtmlDocNet.Tests` for more examples
