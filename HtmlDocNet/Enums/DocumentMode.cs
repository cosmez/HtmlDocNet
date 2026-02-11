namespace HtmlDocNet.Enums
{
    /// <summary>
    /// Specifies the document generation mode.
    /// </summary>
    public enum DocumentMode
    {
        /// <summary>
        /// Generate a structured book with chapters, headings, and optionally a table of contents.
        /// Requires at least one H1 element in the input.
        /// </summary>
        Book,

        /// <summary>
        /// Generate an unstructured web page with page breaks between each input file.
        /// No table of contents is generated.
        /// </summary>
        WebPage,

        /// <summary>
        /// Generate an unstructured document with no page breaks between input files.
        /// Similar to WebPage but continuous without breaks.
        /// </summary>
        Continuous
    }
}
