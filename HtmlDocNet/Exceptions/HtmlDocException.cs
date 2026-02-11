using System;
using System.Collections.Generic;
using System.Linq;
using HtmlDocNet.Models;

namespace HtmlDocNet.Exceptions
{
    /// <summary>
    /// Exception thrown when HTMLDOC execution fails or encounters errors.
    /// </summary>
    public class HtmlDocException : Exception
    {
        /// <summary>
        /// Gets the primary error code (from the first error message).
        /// </summary>
        public int? ErrorCode { get; }

        /// <summary>
        /// Gets all error messages from the HTMLDOC execution.
        /// </summary>
        public List<ErrorMessage> AllErrors { get; }

        /// <summary>
        /// Gets the standard error output from HTMLDOC.
        /// </summary>
        public string StdErr { get; }

        /// <summary>
        /// Gets the exit code from the HTMLDOC process.
        /// </summary>
        public int ExitCode { get; }

        /// <summary>
        /// Initializes a new instance of the HtmlDocException class from an HtmlDocResult.
        /// </summary>
        /// <param name="result">The result containing error information.</param>
        public HtmlDocException(HtmlDocResult result)
            : base(BuildMessage(result))
        {
            if (result == null)
                throw new ArgumentNullException(nameof(result));

            AllErrors = result.ErrorMessages;
            ErrorCode = AllErrors.FirstOrDefault(e => e.Severity == ErrorSeverity.Error)?.ErrorCode;
            StdErr = result.StdErr;
            ExitCode = result.ExitCode;
        }

        /// <summary>
        /// Initializes a new instance of the HtmlDocException class with a specified error message.
        /// </summary>
        /// <param name="message">The error message.</param>
        public HtmlDocException(string message)
            : base(message)
        {
            AllErrors = new List<ErrorMessage>();
            StdErr = string.Empty;
        }

        /// <summary>
        /// Initializes a new instance of the HtmlDocException class with a specified error message and inner exception.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="innerException">The inner exception.</param>
        public HtmlDocException(string message, Exception innerException)
            : base(message, innerException)
        {
            AllErrors = new List<ErrorMessage>();
            StdErr = string.Empty;
        }

        /// <summary>
        /// Builds an error message from the result.
        /// </summary>
        private static string BuildMessage(HtmlDocResult? result)
        {
            if (result == null)
                return "HTMLDOC execution failed.";

            var errors = result.ErrorMessages
                .Where(e => e.Severity == ErrorSeverity.Error)
                .ToList();

            if (errors.Any())
            {
                if (errors.Count == 1)
                    return $"HTMLDOC execution failed: {errors[0].Message}";
                else
                    return $"HTMLDOC execution failed with {errors.Count} error(s): {errors[0].Message}";
            }

            return $"HTMLDOC execution failed with exit code {result.ExitCode}.";
        }
    }
}
