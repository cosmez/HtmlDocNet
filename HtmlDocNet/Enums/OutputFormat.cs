namespace HtmlDocNet.Enums
{
    /// <summary>
    /// Specifies the output format for document generation.
    /// </summary>
    public enum OutputFormat
    {
        /// <summary>
        /// Generate a PDF file (version 1.4, compatible with Acrobat Reader 5.0 and later).
        /// </summary>
        Pdf,

        /// <summary>
        /// Generate a PDF 1.1 file (compatible with Acrobat Reader 2.0 and later).
        /// </summary>
        Pdf11,

        /// <summary>
        /// Generate a PDF 1.2 file (compatible with Acrobat Reader 3.0 and later).
        /// </summary>
        Pdf12,

        /// <summary>
        /// Generate a PDF 1.3 file (compatible with Acrobat Reader 4.0 and later).
        /// </summary>
        Pdf13,

        /// <summary>
        /// Generate a PDF 1.4 file (compatible with Acrobat Reader 5.0 and later).
        /// </summary>
        Pdf14,

        /// <summary>
        /// Generate PostScript files (Level 2).
        /// </summary>
        PostScript,

        /// <summary>
        /// Generate Level 1 PostScript files.
        /// </summary>
        PostScript1,

        /// <summary>
        /// Generate Level 2 PostScript files.
        /// </summary>
        PostScript2,

        /// <summary>
        /// Generate Level 3 PostScript files.
        /// </summary>
        PostScript3,

        /// <summary>
        /// Generate one or more indexed HTML files.
        /// </summary>
        Html,

        /// <summary>
        /// Generate separate HTML files for each heading in the table of contents.
        /// </summary>
        HtmlSep,

        /// <summary>
        /// Generate an EPUB electronic book file.
        /// </summary>
        Epub
    }
}
