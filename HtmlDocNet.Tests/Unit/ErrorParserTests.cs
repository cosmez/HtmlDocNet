using System;
using System.Linq;
using HtmlDocNet.Core;
using HtmlDocNet.Models;
using Xunit;

namespace HtmlDocNet.Tests.Unit
{
    public class ErrorParserTests
    {
        [Fact]
        public void ParseErrors_WithNullInput_ReturnsEmptyList()
        {
            // Act
            var result = ErrorParser.ParseErrors(null);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void ParseErrors_WithEmptyInput_ReturnsEmptyList()
        {
            // Act
            var result = ErrorParser.ParseErrors(string.Empty);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void ParseErrors_WithWhitespaceInput_ReturnsEmptyList()
        {
            // Act
            var result = ErrorParser.ParseErrors("   \n\t  ");

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public void ParseErrors_WithSingleError_ParsesCorrectly()
        {
            // Arrange
            var stderr = "ERR005: File 'missing.html' not found";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.Single(result);
            Assert.Equal(5, result[0].ErrorCode);
            Assert.Equal("File 'missing.html' not found", result[0].Message);
            Assert.Equal(ErrorSeverity.Error, result[0].Severity);
        }

        [Fact]
        public void ParseErrors_WithMultipleErrors_ParsesAllCorrectly()
        {
            // Arrange
            var stderr = @"ERR005: File 'missing.html' not found
ERR013: HTML parsing error on line 42
ERR015: Unresolved hyperlink to 'page.html'";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.Equal(3, result.Count);
            
            Assert.Equal(5, result[0].ErrorCode);
            Assert.Contains("missing.html", result[0].Message);
            Assert.Equal(ErrorSeverity.Error, result[0].Severity);
            
            Assert.Equal(13, result[1].ErrorCode);
            Assert.Contains("HTML parsing", result[1].Message);
            Assert.Equal(ErrorSeverity.Warning, result[1].Severity);
            
            Assert.Equal(15, result[2].ErrorCode);
            Assert.Contains("Unresolved hyperlink", result[2].Message);
            Assert.Equal(ErrorSeverity.Warning, result[2].Severity);
        }

        [Fact]
        public void ParseErrors_WithVariousSpacing_HandlesCorrectly()
        {
            // Arrange
            var stderr = @"ERR001:No files found
ERR002:  No pages generated
ERR003:   Too many files";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.Equal(3, result.Count);
            Assert.Equal("No files found", result[0].Message);
            Assert.Equal("No pages generated", result[1].Message);
            Assert.Equal("Too many files", result[2].Message);
        }

        [Fact]
        public void ParseErrors_WithHttpErrorCodes_ParsesCorrectly()
        {
            // Arrange
            var stderr = @"ERR404: Not found
ERR500: Internal server error
ERR200: OK";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.Equal(3, result.Count);
            
            Assert.Equal(404, result[0].ErrorCode);
            Assert.Equal(ErrorSeverity.Error, result[0].Severity);
            
            Assert.Equal(500, result[1].ErrorCode);
            Assert.Equal(ErrorSeverity.Error, result[1].Severity);
            
            Assert.Equal(200, result[2].ErrorCode);
            Assert.Equal(ErrorSeverity.Info, result[2].Severity);
        }

        [Fact]
        public void ParseErrors_WithNoErrors_ReturnsEmptyList()
        {
            // Arrange
            var stderr = "PAGES: 42\nBYTES: 123456\nProcessing complete";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetPageCount_WithValidInput_ReturnsPageCount()
        {
            // Arrange
            var output = "PAGES: 42\nBYTES: 123456";

            // Act
            var result = ErrorParser.GetPageCount(output);

            // Assert
            Assert.Equal(42, result);
        }

        [Fact]
        public void GetPageCount_WithNoPageInfo_ReturnsNull()
        {
            // Arrange
            var output = "BYTES: 123456";

            // Act
            var result = ErrorParser.GetPageCount(output);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetPageCount_WithNullInput_ReturnsNull()
        {
            // Act
            var result = ErrorParser.GetPageCount(null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetPageCount_WithCaseInsensitiveMatch_ReturnsPageCount()
        {
            // Arrange
            var output = "pages: 10";

            // Act
            var result = ErrorParser.GetPageCount(output);

            // Assert
            Assert.Equal(10, result);
        }

        [Fact]
        public void GetBytesWritten_WithValidInput_ReturnsBytesWritten()
        {
            // Arrange
            var output = "PAGES: 42\nBYTES: 123456";

            // Act
            var result = ErrorParser.GetBytesWritten(output);

            // Assert
            Assert.Equal(123456L, result);
        }

        [Fact]
        public void GetBytesWritten_WithNoBytesInfo_ReturnsNull()
        {
            // Arrange
            var output = "PAGES: 42";

            // Act
            var result = ErrorParser.GetBytesWritten(output);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetBytesWritten_WithNullInput_ReturnsNull()
        {
            // Act
            var result = ErrorParser.GetBytesWritten(null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetBytesWritten_WithLargeValue_ParsesCorrectly()
        {
            // Arrange
            var output = "BYTES: 9876543210";

            // Act
            var result = ErrorParser.GetBytesWritten(output);

            // Assert
            Assert.Equal(9876543210L, result);
        }

        [Fact]
        public void CreateResult_WithSuccessOutput_CreatesCompleteResult()
        {
            // Arrange
            var exitCode = 0;
            var stdout = "Processing...\nPAGES: 5\nBYTES: 50000";
            var stderr = "";

            // Act
            var result = ErrorParser.CreateResult(exitCode, stdout, stderr);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, result.ExitCode);
            Assert.True(result.Success);
            Assert.Empty(result.ErrorMessages);
            Assert.Equal(5, result.PageCount);
            Assert.Equal(50000L, result.BytesWritten);
            Assert.Equal(stdout, result.StdOut);
            Assert.Equal(stderr, result.StdErr);
        }

        [Fact]
        public void CreateResult_WithErrors_CreatesResultWithErrors()
        {
            // Arrange
            var exitCode = 1;
            var stdout = "";
            var stderr = "ERR005: File 'test.html' not found\nERR013: HTML parsing error";

            // Act
            var result = ErrorParser.CreateResult(exitCode, stdout, stderr);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.ExitCode);
            Assert.False(result.Success);
            Assert.Equal(2, result.ErrorMessages.Count);
            Assert.True(result.HasErrors);
        }

        [Fact]
        public void CreateResult_WithWarnings_DetectsWarnings()
        {
            // Arrange
            var exitCode = 0;
            var stdout = "PAGES: 3";
            var stderr = "ERR013: HTML parsing issue\nERR015: Unresolved link";

            // Act
            var result = ErrorParser.CreateResult(exitCode, stdout, stderr);

            // Assert
            Assert.Equal(2, result.ErrorMessages.Count);
            Assert.True(result.HasWarnings);
            Assert.All(result.ErrorMessages, e => Assert.Equal(ErrorSeverity.Warning, e.Severity));
        }

        [Fact]
        public void CreateResult_WithMixedOutput_ExtractsAllInformation()
        {
            // Arrange
            var exitCode = 1;
            var stdout = "Starting conversion...\nProcessing pages...";
            var stderr = @"ERR013: HTML warning on line 10
ERR005: Missing image file
PAGES: 12
BYTES: 234567";

            // Act
            var result = ErrorParser.CreateResult(exitCode, stdout, stderr);

            // Assert
            Assert.Equal(1, result.ExitCode);
            Assert.Equal(2, result.ErrorMessages.Count);
            Assert.Equal(12, result.PageCount);
            Assert.Equal(234567L, result.BytesWritten);
            Assert.True(result.HasWarnings);
            Assert.True(result.HasErrors);
        }

        [Fact]
        public void CreateResult_WithStatsInStdout_ExtractsCorrectly()
        {
            // Arrange
            var exitCode = 0;
            var stdout = "PAGES: 8\nBYTES: 100000";
            var stderr = "";

            // Act
            var result = ErrorParser.CreateResult(exitCode, stdout, stderr);

            // Assert
            Assert.Equal(8, result.PageCount);
            Assert.Equal(100000L, result.BytesWritten);
        }

        [Fact]
        public void CreateResult_WithStatsInStderr_ExtractsCorrectly()
        {
            // Arrange
            var exitCode = 0;
            var stdout = "";
            var stderr = "PAGES: 15\nBYTES: 250000";

            // Act
            var result = ErrorParser.CreateResult(exitCode, stdout, stderr);

            // Assert
            Assert.Equal(15, result.PageCount);
            Assert.Equal(250000L, result.BytesWritten);
        }

        [Fact]
        public void ParseErrors_SeverityMapping_FatalErrors()
        {
            // Arrange (ERR001-ERR012 are fatal)
            var stderr = @"ERR001: No files
ERR002: No pages
ERR004: Out of memory
ERR011: Cannot read file";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.All(result, e => Assert.Equal(ErrorSeverity.Error, e.Severity));
        }

        [Fact]
        public void ParseErrors_SeverityMapping_Warnings()
        {
            // Arrange (ERR013, ERR014, ERR015 are warnings)
            var stderr = @"ERR013: HTML parsing
ERR014: Content too large
ERR015: Unresolved link";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.All(result, e => Assert.Equal(ErrorSeverity.Warning, e.Severity));
        }

        [Fact]
        public void ParseErrors_SeverityMapping_HeaderFooterError()
        {
            // Arrange
            var stderr = "ERR016: Bad header/footer command";

            // Act
            var result = ErrorParser.ParseErrors(stderr);

            // Assert
            Assert.Single(result);
            Assert.Equal(ErrorSeverity.Error, result[0].Severity);
        }
    }
}
