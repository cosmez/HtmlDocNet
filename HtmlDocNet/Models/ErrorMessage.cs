namespace HtmlDocNet.Models
{
    /// <summary>
    /// Represents an error message from HTMLDOC execution.
    /// </summary>
    public class ErrorMessage
    {
        /// <summary>
        /// Gets or sets the error code (e.g., 1 for ERR001).
        /// </summary>
        public int ErrorCode { get; set; }

        /// <summary>
        /// Gets or sets the error message text.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the severity of the error.
        /// </summary>
        public ErrorSeverity Severity { get; set; }

        /// <summary>
        /// Initializes a new instance of the ErrorMessage class.
        /// </summary>
        public ErrorMessage()
        {
        }

        /// <summary>
        /// Initializes a new instance of the ErrorMessage class with specified values.
        /// </summary>
        /// <param name="errorCode">The error code.</param>
        /// <param name="message">The error message.</param>
        /// <param name="severity">The error severity.</param>
        public ErrorMessage(int errorCode, string message, ErrorSeverity severity = ErrorSeverity.Error)
        {
            ErrorCode = errorCode;
            Message = message;
            Severity = severity;
        }

        /// <summary>
        /// Returns a string representation of the error.
        /// </summary>
        public override string ToString()
        {
            return $"ERR{ErrorCode:D3}: {Message}";
        }
    }

    /// <summary>
    /// Specifies the severity level of an error message.
    /// </summary>
    public enum ErrorSeverity
    {
        /// <summary>
        /// Informational message.
        /// </summary>
        Info,

        /// <summary>
        /// Warning message that doesn't prevent execution.
        /// </summary>
        Warning,

        /// <summary>
        /// Error message indicating a problem.
        /// </summary>
        Error
    }
}
