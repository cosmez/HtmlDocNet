namespace HtmlDocNet.Helpers
{
    /// <summary>
    /// Provides constants and helper methods for formatting HTMLDOC headers and footers.
    /// </summary>
    /// <remarks>
    /// HTMLDOC headers and footers use format codes to specify content in left, center, and right positions.
    /// Common format codes include:
    /// <list type="bullet">
    /// <item><description><c>.</c> - Blank (no content)</description></item>
    /// <item><description><c>t</c> - Document title from HTML title tag</description></item>
    /// <item><description><c>c</c> - Current chapter heading (H1)</description></item>
    /// <item><description><c>h</c> - Current heading text</description></item>
    /// <item><description><c>1</c> - Page number in Arabic numerals (1, 2, 3...)</description></item>
    /// <item><description><c>i</c> - Page number in lowercase Roman numerals (i, ii, iii...)</description></item>
    /// <item><description><c>I</c> - Page number in uppercase Roman numerals (I, II, III...)</description></item>
    /// <item><description><c>a</c> - Page number in lowercase letters (a, b, c...)</description></item>
    /// <item><description><c>A</c> - Page number in uppercase letters (A, B, C...)</description></item>
    /// <item><description><c>C</c> - Current chapter number</description></item>
    /// <item><description><c>d</c> - Current date (MM/DD/YYYY)</description></item>
    /// <item><description><c>D</c> - Current date and time</description></item>
    /// <item><description><c>T</c> - Current time</description></item>
    /// <item><description><c>u</c> - URL/filename of current document</description></item>
    /// <item><description><c>l</c> - Logo image</description></item>
    /// </list>
    /// </remarks>
    public static class HeaderFooterFormatter
    {
        /// <summary>
        /// Blank/empty content
        /// </summary>
        public const string Blank = ".";

        /// <summary>
        /// Document title from HTML title tag
        /// </summary>
        public const string Title = "t";

        /// <summary>
        /// Current chapter heading (H1 element text)
        /// </summary>
        public const string ChapterHeading = "c";

        /// <summary>
        /// Current heading text (any level)
        /// </summary>
        public const string Heading = "h";

        /// <summary>
        /// Current chapter number
        /// </summary>
        public const string ChapterNumber = "C";

        /// <summary>
        /// Page number in Arabic numerals (1, 2, 3...)
        /// </summary>
        public const string PageNumber = "1";

        /// <summary>
        /// Page number in lowercase Roman numerals (i, ii, iii...)
        /// </summary>
        public const string PageNumberRomanLower = "i";

        /// <summary>
        /// Page number in uppercase Roman numerals (I, II, III...)
        /// </summary>
        public const string PageNumberRomanUpper = "I";

        /// <summary>
        /// Page number in lowercase letters (a, b, c...)
        /// </summary>
        public const string PageNumberLettersLower = "a";

        /// <summary>
        /// Page number in uppercase letters (A, B, C...)
        /// </summary>
        public const string PageNumberLettersUpper = "A";

        /// <summary>
        /// Total page count
        /// </summary>
        public const string TotalPages = "/C";

        /// <summary>
        /// Current date in MM/DD/YYYY format
        /// </summary>
        public const string Date = "d";

        /// <summary>
        /// Current date and time
        /// </summary>
        public const string DateTime = "D";

        /// <summary>
        /// Current time
        /// </summary>
        public const string Time = "T";

        /// <summary>
        /// URL or filename of current document
        /// </summary>
        public const string FileName = "u";

        /// <summary>
        /// Logo image
        /// </summary>
        public const string Logo = "l";

        /// <summary>
        /// Creates a page number with total pages (e.g., "Page 1 of 10")
        /// </summary>
        /// <returns>Format string for page number with total pages</returns>
        public static string PageNumberWithTotal()
        {
            return $"{PageNumber}/{TotalPages}";
        }

        /// <summary>
        /// Creates a common header with title centered and page number on the right
        /// </summary>
        /// <returns>Format string array: [left, center, right]</returns>
        public static (string Left, string Center, string Right) TitleWithPageNumber()
        {
            return (Blank, Title, PageNumber);
        }

        /// <summary>
        /// Creates a common footer with date on the left and page number on the right
        /// </summary>
        /// <returns>Format string array: [left, center, right]</returns>
        public static (string Left, string Center, string Right) DateWithPageNumber()
        {
            return (Date, Blank, PageNumber);
        }

        /// <summary>
        /// Creates a header/footer with chapter heading centered
        /// </summary>
        /// <returns>Format string array: [left, center, right]</returns>
        public static (string Left, string Center, string Right) CenteredChapterHeading()
        {
            return (Blank, ChapterHeading, Blank);
        }

        /// <summary>
        /// Creates a header with title left and date right
        /// </summary>
        /// <returns>Format string array: [left, center, right]</returns>
        public static (string Left, string Center, string Right) TitleWithDate()
        {
            return (Title, Blank, Date);
        }

        /// <summary>
        /// Creates a completely blank header/footer
        /// </summary>
        /// <returns>Format string array: [left, center, right]</returns>
        public static (string Left, string Center, string Right) Empty()
        {
            return (Blank, Blank, Blank);
        }

        /// <summary>
        /// Creates a Table of Contents header with Roman numeral page numbers
        /// </summary>
        /// <returns>Format string array: [left, center, right]</returns>
        public static (string Left, string Center, string Right) TocWithRomanNumerals()
        {
            return (Blank, Blank, PageNumberRomanLower);
        }
    }
}
