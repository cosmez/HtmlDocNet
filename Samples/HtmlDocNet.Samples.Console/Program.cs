using System;
using System.IO;
using System.Threading.Tasks;
using HtmlDocNet;
using HtmlDocNet.Enums;
using HtmlDocNet.Helpers;
using HtmlDocNet.Models;

namespace HtmlDocNet.Samples.Console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            System.Console.WriteLine("╔════════════════════════════════════════════════╗");
            System.Console.WriteLine("║   HtmlDocNet - Sample Console Application     ║");
            System.Console.WriteLine("╚════════════════════════════════════════════════╝");
            System.Console.WriteLine();

            // Check if HTMLDOC is installed
            var executablePath = HtmlDoc.FindExecutable();
            if (executablePath == null)
            {
                System.Console.ForegroundColor = ConsoleColor.Red;
                System.Console.WriteLine("ERROR: HTMLDOC executable not found!");
                System.Console.ResetColor();
                System.Console.WriteLine("\nPlease install HTMLDOC:");
                System.Console.WriteLine("  Windows: https://github.com/michaelrsweet/htmldoc/releases");
                System.Console.WriteLine("  Linux:   sudo apt-get install htmldoc");
                System.Console.WriteLine("  macOS:   brew install htmldoc");
                return;
            }

            System.Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine($"✓ HTMLDOC found at: {executablePath}");
            System.Console.ResetColor();
            System.Console.WriteLine();

            // Create output directory
            var outputDir = Path.Combine(Environment.CurrentDirectory, "output");
            Directory.CreateDirectory(outputDir);

            // Parse command-line arguments
            var command = args.Length > 0 ? args[0].ToLower() : "-all";

            try
            {
                switch (command)
                {
                    case "-simple":
                        await RunSimpleConversionDemo(outputDir);
                        break;
                    case "-book":
                        await RunBookDemo(outputDir);
                        break;
                    case "-custom":
                        await RunCustomFormattingDemo(outputDir);
                        break;
                    case "-secure":
                        await RunSecurePdfDemo(outputDir);
                        break;
                    case "-quick":
                        await RunQuickConversionDemo(outputDir);
                        break;
                    case "-all":
                        await RunAllDemos(outputDir);
                        break;
                    default:
                        ShowUsage();
                        break;
                }

                System.Console.WriteLine();
                System.Console.ForegroundColor = ConsoleColor.Cyan;
                System.Console.WriteLine($"Output files saved to: {outputDir}");
                System.Console.ResetColor();
            }
            catch (Exception ex)
            {
                System.Console.ForegroundColor = ConsoleColor.Red;
                System.Console.WriteLine($"\n✗ Error: {ex.Message}");
                System.Console.ResetColor();
            }
        }

        static void ShowUsage()
        {
            System.Console.WriteLine("Usage: HtmlDocNet.Samples.Console [command]");
            System.Console.WriteLine();
            System.Console.WriteLine("Commands:");
            System.Console.WriteLine("  -simple   Simple HTML to PDF conversion");
            System.Console.WriteLine("  -book     Multi-chapter book with table of contents");
            System.Console.WriteLine("  -custom   Custom headers, footers, and formatting");
            System.Console.WriteLine("  -secure   Password-protected PDF with permissions");
            System.Console.WriteLine("  -quick    Quick conversion using factory methods");
            System.Console.WriteLine("  -all      Run all demos (default)");
            System.Console.WriteLine();
        }

        static async Task RunAllDemos(string outputDir)
        {
            await RunSimpleConversionDemo(outputDir);
            System.Console.WriteLine();
            await RunBookDemo(outputDir);
            System.Console.WriteLine();
            await RunCustomFormattingDemo(outputDir);
            System.Console.WriteLine();
            await RunSecurePdfDemo(outputDir);
            System.Console.WriteLine();
            await RunQuickConversionDemo(outputDir);
        }

        static async Task RunSimpleConversionDemo(string outputDir)
        {
            System.Console.WriteLine("═══ Demo 1: Simple HTML to PDF Conversion ═══");

            // Create a simple HTML file
            var htmlFile = Path.Combine(outputDir, "simple.html");
            File.WriteAllText(htmlFile, @"
<!DOCTYPE html>
<html>
<head>
    <title>Simple Document</title>
</head>
<body>
    <h1>Simple HTML to PDF Demo</h1>
    <p>This demonstrates basic conversion from HTML to PDF using HtmlDocNet.</p>
    <h2>Features</h2>
    <ul>
        <li>Type-safe API</li>
        <li>Async/await support</li>
        <li>Cross-platform</li>
    </ul>
</body>
</html>");

            var outputFile = Path.Combine(outputDir, "simple-output.pdf");

            var htmlDoc = new HtmlDoc();
            var result = await htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.WebPage)
                .SetPageSize(PageSize.Letter)
                .GenerateToFileAsync(outputFile);

            PrintResult(result, outputFile);
        }

        static async Task RunBookDemo(string outputDir)
        {
            System.Console.WriteLine("═══ Demo 2: Multi-Chapter Book with TOC ═══");

            // Create multiple chapter files
            var chapter1File = Path.Combine(outputDir, "chapter1.html");
            File.WriteAllText(chapter1File, @"
<!DOCTYPE html>
<html>
<head><title>Chapter 1</title></head>
<body>
    <h1>Chapter 1: Introduction</h1>
    <h2>1.1 Overview</h2>
    <p>This is the first chapter of our sample book.</p>
    <h2>1.2 Getting Started</h2>
    <p>Learn the basics of HtmlDocNet.</p>
</body>
</html>");

            var chapter2File = Path.Combine(outputDir, "chapter2.html");
            File.WriteAllText(chapter2File, @"
<!DOCTYPE html>
<html>
<head><title>Chapter 2</title></head>
<body>
    <h1>Chapter 2: Advanced Features</h1>
    <h2>2.1 Configuration</h2>
    <p>Configure documents with custom options.</p>
    <h2>2.2 Output Formats</h2>
    <p>Support for PDF, PostScript, HTML, and EPUB.</p>
</body>
</html>");

            var chapter3File = Path.Combine(outputDir, "chapter3.html");
            File.WriteAllText(chapter3File, @"
<!DOCTYPE html>
<html>
<head><title>Chapter 3</title></head>
<body>
    <h1>Chapter 3: Conclusion</h1>
    <h2>3.1 Summary</h2>
    <p>Review of key concepts.</p>
    <h2>3.2 Next Steps</h2>
    <p>Where to go from here.</p>
</body>
</html>");

            var outputFile = Path.Combine(outputDir, "book-with-toc.pdf");

            var htmlDoc = new HtmlDoc();
            var (left, center, right) = HeaderFooterFormatter.TocWithRomanNumerals();
            var (hLeft, hCenter, hRight) = (HeaderFooterFormatter.ChapterHeading, HeaderFooterFormatter.Blank, HeaderFooterFormatter.PageNumber);
            
            var result = await htmlDoc
                .AddFiles(chapter1File, chapter2File, chapter3File)
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.A4)
                .EnableTableOfContents(2, "Table of Contents")
                .SetTocHeader(HeaderFooterFormatter.Blank, HeaderFooterFormatter.Title, HeaderFooterFormatter.PageNumberRomanLower)
                .SetHeader(hLeft, hCenter, hRight)
                .SetFooter(HeaderFooterFormatter.Date, HeaderFooterFormatter.Blank, HeaderFooterFormatter.Blank)
                .GenerateToFileAsync(outputFile);

            PrintResult(result, outputFile);
        }

        static async Task RunCustomFormattingDemo(string outputDir)
        {
            System.Console.WriteLine("═══ Demo 3: Custom Headers, Footers, and Formatting ═══");

            var htmlFile = Path.Combine(outputDir, "formatted.html");
            File.WriteAllText(htmlFile, @"
<!DOCTYPE html>
<html>
<head><title>Formatted Document</title></head>
<body>
    <h1>Custom Formatting Demo</h1>
    <p>This document demonstrates custom page layout, fonts, and colors.</p>
    <h2>Typography</h2>
    <p>Body text uses Times font, while headings use Helvetica.</p>
    <h2>Page Layout</h2>
    <p>Custom margins and orientation optimize the reading experience.</p>
</body>
</html>");

            var outputFile = Path.Combine(outputDir, "formatted-output.pdf");

            // Use helper for headers/footers
            var headerFormat = HeaderFooterFormatter.TitleWithDate();
            var footerFormat = HeaderFooterFormatter.DateWithPageNumber();

            var htmlDoc = new HtmlDoc();
            var result = await htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf)
                .SetDocumentMode(DocumentMode.Book)
                .SetPageSize(PageSize.Letter)
                .SetOrientation(PageOrientation.Portrait)
                .SetMargins(1.5, 1, 1, 1, "in")
                .SetHeader(headerFormat.Left, headerFormat.Center, headerFormat.Right)
                .SetFooter(footerFormat.Left, footerFormat.Center, footerFormat.Right)
                .SetHeaderFooterFont(FontTypeface.Helvetica, 9)
                .SetBodyFont(FontTypeface.Times)
                .SetHeadingFont(FontTypeface.Helvetica)
                .SetFontSize(11)
                .SetFontSpacing(1.3)
                .SetColorMode(true)
                .SetBodyColor("#FFFFFF")
                .SetTextColor("#333333")
                .SetLinkColor("#0066CC")
                .SetCompression(7)
                .SetJpegQuality(85)
                .GenerateToFileAsync(outputFile);

            PrintResult(result, outputFile);
        }

        static async Task RunSecurePdfDemo(string outputDir)
        {
            System.Console.WriteLine("═══ Demo 4: Password-Protected Secure PDF ═══");

            var htmlFile = Path.Combine(outputDir, "confidential.html");
            File.WriteAllText(htmlFile, @"
<!DOCTYPE html>
<html>
<head><title>Confidential Document</title></head>
<body>
    <h1>Confidential Document</h1>
    <p><strong>This is a confidential document protected with password encryption.</strong></p>
    <h2>Security Features</h2>
    <ul>
        <li>User password: <code>view123</code></li>
        <li>Owner password: <code>admin456</code></li>
        <li>Permissions: Print and Copy only</li>
    </ul>
    <p>Try opening the PDF and notice the security restrictions.</p>
</body>
</html>");

            var outputFile = Path.Combine(outputDir, "secure-output.pdf");

            var htmlDoc = new HtmlDoc();
            var result = await htmlDoc
                .AddFile(htmlFile)
                .SetOutputFormat(OutputFormat.Pdf14)
                .SetDocumentMode(DocumentMode.WebPage)
                .SetPageSize(PageSize.Letter)
                .SetPdfEncryption("view123", "admin456")
                .SetPdfPermissions(PdfPermission.Print | PdfPermission.Copy)
                .GenerateToFileAsync(outputFile);

            PrintResult(result, outputFile);
            System.Console.ForegroundColor = ConsoleColor.Yellow;
            System.Console.WriteLine("  User password: view123");
            System.Console.WriteLine("  Owner password: admin456");
            System.Console.ResetColor();
        }

        static async Task RunQuickConversionDemo(string outputDir)
        {
            System.Console.WriteLine("═══ Demo 5: Quick Conversion Using Factory Methods ═══");

            var htmlFile = Path.Combine(outputDir, "quick.html");
            File.WriteAllText(htmlFile, @"
<!DOCTYPE html>
<html>
<head><title>Quick Conversion</title></head>
<body>
    <h1>Quick Conversion Demo</h1>
    <p>This demonstrates using the static factory methods for rapid PDF generation.</p>
</body>
</html>");

            var outputFile = Path.Combine(outputDir, "quick-output.pdf");

            // Using static QuickConvertAsync method
            var result = await HtmlDoc.QuickConvertAsync(
                htmlFile,
                outputFile,
                OutputFormat.Pdf,
                DocumentMode.WebPage);

            PrintResult(result, outputFile);
            System.Console.WriteLine("  Used: HtmlDoc.QuickConvertAsync()");
        }

        static void PrintResult(HtmlDocResult result, string outputFile)
        {
            if (result.Success)
            {
                System.Console.ForegroundColor = ConsoleColor.Green;
                System.Console.WriteLine("  ✓ Success!");
                System.Console.ResetColor();
                System.Console.WriteLine($"  Pages: {result.PageCount ?? 0}");
                System.Console.WriteLine($"  Size: {result.BytesWritten ?? 0:N0} bytes");
                System.Console.WriteLine($"  File: {Path.GetFileName(outputFile)}");
            }
            else
            {
                System.Console.ForegroundColor = ConsoleColor.Yellow;
                System.Console.WriteLine("  ⚠ Completed with warnings/errors");
                System.Console.ResetColor();
                System.Console.WriteLine($"  Exit Code: {result.ExitCode}");
                if (result.ErrorMessages.Count > 0)
                {
                    System.Console.WriteLine("  Errors:");
                    foreach (var error in result.ErrorMessages)
                    {
                        System.Console.WriteLine($"    [{error.Severity}] {error.Message}");
                    }
                }
            }
        }
    }
}

