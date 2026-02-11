using System.Threading;
using System.Threading.Tasks;
using HtmlDocNet.Enums;
using HtmlDocNet.Models;

namespace HtmlDocNet
{
    public partial class HtmlDoc
    {
        /// <summary>
        /// Creates a new HtmlDoc instance configured for book mode with the specified input files.
        /// </summary>
        /// <param name="inputFiles">One or more HTML or Markdown files to include in the book</param>
        /// <returns>A new HtmlDoc instance configured for book mode</returns>
        public static HtmlDoc CreateBook(params string[] inputFiles)
        {
            var doc = new HtmlDoc();
            doc.SetDocumentMode(DocumentMode.Book);
            doc.SetOutputFormat(OutputFormat.Pdf);
            
            if (inputFiles.Length > 0)
            {
                doc.AddFiles(inputFiles);
            }
            
            return doc;
        }

        /// <summary>
        /// Creates a new HtmlDoc instance configured for webpage mode with the specified input files.
        /// </summary>
        /// <param name="inputFiles">One or more HTML or Markdown files to include</param>
        /// <returns>A new HtmlDoc instance configured for webpage mode</returns>
        public static HtmlDoc CreateWebPage(params string[] inputFiles)
        {
            var doc = new HtmlDoc();
            doc.SetDocumentMode(DocumentMode.WebPage);
            doc.SetOutputFormat(OutputFormat.Pdf);
            
            if (inputFiles.Length > 0)
            {
                doc.AddFiles(inputFiles);
            }
            
            return doc;
        }

        /// <summary>
        /// Quick conversion utility for simple PDF generation from a single HTML file.
        /// </summary>
        /// <param name="inputFile">Path to the input HTML file</param>
        /// <param name="outputFile">Path to the output PDF file</param>
        /// <param name="format">Output format (default is PDF)</param>
        /// <param name="mode">Document mode (default is WebPage)</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Result of the conversion</returns>
        public static async Task<HtmlDocResult> QuickConvertAsync(
            string inputFile, 
            string outputFile,
            OutputFormat format = OutputFormat.Pdf,
            DocumentMode mode = DocumentMode.WebPage,
            CancellationToken cancellationToken = default)
        {
            var doc = new HtmlDoc();
            return await doc
                .AddFile(inputFile)
                .SetOutputFormat(format)
                .SetDocumentMode(mode)
                .GenerateToFileAsync(outputFile, cancellationToken);
        }

        /// <summary>
        /// Quick conversion utility for generating a book from multiple HTML files with a table of contents.
        /// </summary>
        /// <param name="outputFile">Path to the output PDF file</param>
        /// <param name="tocTitle">Title for the table of contents</param>
        /// <param name="tocLevels">Number of heading levels to include in TOC (1-6)</param>
        /// <param name="inputFiles">HTML files to include in the book</param>
        /// <returns>Result of the conversion</returns>
        public static async Task<HtmlDocResult> QuickBookWithTocAsync(
            string outputFile,
            string tocTitle,
            int tocLevels,
            params string[] inputFiles)
        {
            var doc = CreateBook(inputFiles);
            doc.EnableTableOfContents(tocLevels, tocTitle);
            
            return await doc.GenerateToFileAsync(outputFile);
        }
    }
}
