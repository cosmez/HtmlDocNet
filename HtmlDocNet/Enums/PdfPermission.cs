using System;

namespace HtmlDocNet.Enums
{
    /// <summary>
    /// Specifies PDF document permissions and restrictions.
    /// Can be combined using bitwise OR operations.
    /// </summary>
    [Flags]
    public enum PdfPermission
    {
        /// <summary>
        /// No permissions granted. Document is fully restricted.
        /// </summary>
        None = 0,

        /// <summary>
        /// Allow printing of the PDF document.
        /// </summary>
        Print = 1 << 0,

        /// <summary>
        /// Allow copying of text and graphics from the PDF document.
        /// </summary>
        Copy = 1 << 1,

        /// <summary>
        /// Allow modification of the PDF document.
        /// </summary>
        Modify = 1 << 2,

        /// <summary>
        /// Allow adding annotations and form fields to the PDF document.
        /// </summary>
        Annotate = 1 << 3,

        /// <summary>
        /// Disallow printing of the PDF document.
        /// </summary>
        NoPrint = 1 << 4,

        /// <summary>
        /// Disallow copying of text and graphics from the PDF document.
        /// </summary>
        NoCopy = 1 << 5,

        /// <summary>
        /// Disallow modification of the PDF document.
        /// </summary>
        NoModify = 1 << 6,

        /// <summary>
        /// Disallow adding annotations and form fields to the PDF document.
        /// </summary>
        NoAnnotate = 1 << 7,

        /// <summary>
        /// All permissions granted. No restrictions.
        /// </summary>
        All = Print | Copy | Modify | Annotate
    }
}
