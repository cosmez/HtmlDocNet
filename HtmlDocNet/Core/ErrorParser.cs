using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HtmlDocNet.Models;

namespace HtmlDocNet.Core
{
    /// <summary>
    /// Parses error messages and statistics from HTMLDOC output.
    /// </summary>
    public static class ErrorParser
    {
        // Regex patterns (compiled for performance)
        private static readonly Regex ErrorPattern = new Regex(
            @"ERR(\d{3}):\s*(.+)",
            RegexOptions.Compiled | RegexOptions.Multiline);

        private static readonly Regex PageCountPattern = new Regex(
            @"PAGES:\s*(\d+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex BytesWrittenPattern = new Regex(
            @"BYTES:\s*(\d+)",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>
        /// Parses error messages from HTMLDOC stderr output.
        /// </summary>
        /// <param name="stderr">The stderr output from HTMLDOC.</param>
        /// <returns>A list of parsed error messages.</returns>
        public static List<ErrorMessage> ParseErrors(string? stderr)
        {
            var errors = new List<ErrorMessage>();

            if (string.IsNullOrWhiteSpace(stderr))
            {
                return errors;
            }

            var matches = ErrorPattern.Matches(stderr);
            foreach (Match match in matches)
            {
                if (match.Success && match.Groups.Count >= 3)
                {
                    if (int.TryParse(match.Groups[1].Value, out int errorCode))
                    {
                        var message = match.Groups[2].Value.Trim();
                        var severity = GetSeverity(errorCode);
                        errors.Add(new ErrorMessage(errorCode, message, severity));
                    }
                }
            }

            return errors;
        }

        /// <summary>
        /// Extracts the page count from HTMLDOC output.
        /// </summary>
        /// <param name="output">The stdout or stderr output from HTMLDOC.</param>
        /// <returns>The page count, or null if not found.</returns>
        public static int? GetPageCount(string? output)
        {
            if (string.IsNullOrWhiteSpace(output))
            {
                return null;
            }

            var match = PageCountPattern.Match(output);
            if (match.Success && int.TryParse(match.Groups[1].Value, out int pageCount))
            {
                return pageCount;
            }

            return null;
        }

        /// <summary>
        /// Extracts the bytes written from HTMLDOC output.
        /// </summary>
        /// <param name="output">The stdout or stderr output from HTMLDOC.</param>
        /// <returns>The number of bytes written, or null if not found.</returns>
        public static long? GetBytesWritten(string? output)
        {
            if (string.IsNullOrWhiteSpace(output))
            {
                return null;
            }

            var match = BytesWrittenPattern.Match(output);
            if (match.Success && long.TryParse(match.Groups[1].Value, out long bytesWritten))
            {
                return bytesWritten;
            }

            return null;
        }

        /// <summary>
        /// Determines the severity level based on error code.
        /// </summary>
        /// <param name="errorCode">The error code from HTMLDOC.</param>
        /// <returns>The severity level.</returns>
        private static ErrorSeverity GetSeverity(int errorCode)
        {
            // Fatal errors (process terminating)
            if (errorCode >= 1 && errorCode <= 12)
            {
                return ErrorSeverity.Error;
            }

            // HTML parsing errors (non-fatal)
            if (errorCode == 13)
            {
                return ErrorSeverity.Warning;
            }

            // Content layout issues
            if (errorCode == 14)
            {
                return ErrorSeverity.Warning;
            }

            // Unresolved hyperlinks
            if (errorCode == 15)
            {
                return ErrorSeverity.Warning;
            }

            // Bad header/footer command
            if (errorCode == 16)
            {
                return ErrorSeverity.Error;
            }

            // HTTP status codes (100-505)
            if (errorCode >= 100 && errorCode <= 505)
            {
                // 4xx and 5xx are errors
                if (errorCode >= 400)
                {
                    return ErrorSeverity.Error;
                }
                // 1xx, 2xx, 3xx are informational
                return ErrorSeverity.Info;
            }

            // Unknown error codes - treat as error to be safe
            return ErrorSeverity.Error;
        }

        /// <summary>
        /// Creates a complete HtmlDocResult from process output.
        /// </summary>
        /// <param name="exitCode">The process exit code.</param>
        /// <param name="stdout">The standard output.</param>
        /// <param name="stderr">The standard error output.</param>
        /// <returns>A populated HtmlDocResult.</returns>
        public static HtmlDocResult CreateResult(int exitCode, string stdout, string stderr)
        {
            var errors = ParseErrors(stderr);
            
            // Try to get page count from both stdout and stderr
            var pageCount = GetPageCount(stdout) ?? GetPageCount(stderr);
            
            // Try to get bytes written from both stdout and stderr
            var bytesWritten = GetBytesWritten(stdout) ?? GetBytesWritten(stderr);

            // Success is exit code 0 and no error-level messages
            var hasErrorMessages = errors.Any(e => e.Severity == ErrorSeverity.Error);

            return new HtmlDocResult
            {
                Success = exitCode == 0 && !hasErrorMessages,
                ExitCode = exitCode,
                ErrorMessages = errors,
                PageCount = pageCount,
                BytesWritten = bytesWritten,
                StdOut = stdout,
                StdErr = stderr
            };
        }
    }
}
