namespace HtmlDocNet.Enums
{
    /// <summary>
    /// Specifies standard page sizes for document output.
    /// </summary>
    public enum PageSize
    {
        /// <summary>
        /// Letter size (8.5 x 11 inches). Standard US page size.
        /// </summary>
        Letter,

        /// <summary>
        /// A4 size (210 x 297 mm or 8.27 x 11.69 inches). Standard international page size.
        /// </summary>
        A4,

        /// <summary>
        /// A3 size (297 x 420 mm or 11.69 x 16.54 inches).
        /// </summary>
        A3,

        /// <summary>
        /// Legal size (8.5 x 14 inches).
        /// </summary>
        Legal,

        /// <summary>
        /// Tabloid size (11 x 17 inches).
        /// </summary>
        Tabloid,

        /// <summary>
        /// Universal size (8.27 x 11 inches). Fits within both Letter and A4.
        /// </summary>
        Universal,

        /// <summary>
        /// Custom page size. Use CustomPageSize to specify dimensions.
        /// </summary>
        Custom
    }
}
