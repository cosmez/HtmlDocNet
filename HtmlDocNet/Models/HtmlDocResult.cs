using System.Collections.Generic;
using System.Linq;

namespace HtmlDocNet.Models
{
    /// <summary>
    /// Represents the result of an HTMLDOC document generation operation.
    /// </summary>
    public class HtmlDocResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether the operation was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets the exit code returned by the HTMLDOC process.
        /// 0 indicates success, non-zero indicates an error.
        /// </summary>
        public int ExitCode { get; set; }

        /// <summary>
        /// Gets or sets the list of error messages generated during execution.
        /// </summary>
        public List<ErrorMessage> ErrorMessages { get; set; } = new List<ErrorMessage>();

        /// <summary>
        /// Gets or sets the number of pages generated (PDF and PostScript only).
        /// Null if page count was not reported or not applicable for the output format.
        /// </summary>
        public int? PageCount { get; set; }

        /// <summary>
        /// Gets or sets the number of bytes written to the output.
        /// Null if not reported.
        /// </summary>
        public long? BytesWritten { get; set; }

        /// <summary>
        /// Gets or sets the standard output from the HTMLDOC process.
        /// </summary>
        public string StdOut { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the standard error output from the HTMLDOC process.
        /// </summary>
        public string StdErr { get; set; } = string.Empty;

        /// <summary>
        /// Gets a value indicating whether there are any errors.
        /// </summary>
        public bool HasErrors => ErrorMessages.Any(e => e.Severity == ErrorSeverity.Error);

        /// <summary>
        /// Gets a value indicating whether there are any warnings.
        /// </summary>
        public bool HasWarnings => ErrorMessages.Any(e => e.Severity == ErrorSeverity.Warning);

        /// <summary>
        /// Throws an HtmlDocException if the result indicates failure.
        /// </summary>
        public void ThrowIfError()
        {
            if (!Success || HasErrors)
            {
                throw new Exceptions.HtmlDocException(this);
            }
        }
    }
}
