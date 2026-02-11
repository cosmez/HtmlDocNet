using HtmlDocNet.Enums;
using HtmlDocNet.Models;
using HtmlDocNet.Exceptions;
using Xunit;

namespace HtmlDocNet.Tests.Unit;

public class ModelsTests
{
    #region CustomPageSize Tests

    [Fact]
    public void CustomPageSize_Constructor_SetsProperties()
    {
        // Arrange & Act
        var pageSize = new CustomPageSize(8.5, 11, "in");

        // Assert
        Assert.Equal(8.5, pageSize.Width);
        Assert.Equal(11, pageSize.Height);
        Assert.Equal("in", pageSize.Unit);
    }

    [Fact]
    public void CustomPageSize_Constructor_DefaultsToInches()
    {
        // Arrange & Act
        var pageSize = new CustomPageSize(210, 297);

        // Assert
        Assert.Equal("in", pageSize.Unit);
    }

    [Fact]
    public void CustomPageSize_ToString_ReturnsCorrectFormat()
    {
        // Arrange
        var pageSize = new CustomPageSize(8.5, 11, "in");

        // Act
        var result = pageSize.ToString();

        // Assert
        Assert.Equal("8.5x11in", result);
    }

    [Fact]
    public void CustomPageSize_Constructor_ThrowsOnZeroWidth()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CustomPageSize(0, 11));
    }

    [Fact]
    public void CustomPageSize_Constructor_ThrowsOnNegativeHeight()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CustomPageSize(8.5, -11));
    }

    [Theory]
    [InlineData(210, 297, "mm", "210x297mm")]
    [InlineData(21, 29.7, "cm", "21x29.7cm")]
    [InlineData(612, 792, "pt", "612x792pt")]
    public void CustomPageSize_ToString_HandlesVariousUnits(double width, double height, string unit, string expected)
    {
        // Arrange
        var pageSize = new CustomPageSize(width, height, unit);

        // Act
        var result = pageSize.ToString();

        // Assert
        Assert.Equal(expected, result);
    }

    #endregion

    #region ErrorMessage Tests

    [Fact]
    public void ErrorMessage_Constructor_SetsProperties()
    {
        // Arrange & Act
        var error = new ErrorMessage(5, "File not found", ErrorSeverity.Error);

        // Assert
        Assert.Equal(5, error.ErrorCode);
        Assert.Equal("File not found", error.Message);
        Assert.Equal(ErrorSeverity.Error, error.Severity);
    }

    [Fact]
    public void ErrorMessage_ToString_ReturnsFormattedError()
    {
        // Arrange
        var error = new ErrorMessage(5, "File not found");

        // Act
        var result = error.ToString();

        // Assert
        Assert.Equal("ERR005: File not found", result);
    }

    [Theory]
    [InlineData(1, "ERR001")]
    [InlineData(13, "ERR013")]
    [InlineData(404, "ERR404")]
    public void ErrorMessage_ToString_FormatsErrorCodeCorrectly(int code, string expectedPrefix)
    {
        // Arrange
        var error = new ErrorMessage(code, "Test message");

        // Act
        var result = error.ToString();

        // Assert
        Assert.StartsWith(expectedPrefix, result);
    }

    #endregion

    #region HtmlDocResult Tests

    [Fact]
    public void HtmlDocResult_Success_WhenNoErrors()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = true,
            ExitCode = 0,
            ErrorMessages = new List<ErrorMessage>()
        };

        // Act & Assert
        Assert.True(result.Success);
        Assert.False(result.HasErrors);
        Assert.False(result.HasWarnings);
    }

    [Fact]
    public void HtmlDocResult_HasErrors_WhenErrorMessagesPresent()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = false,
            ExitCode = 1,
            ErrorMessages = new List<ErrorMessage>
            {
                new ErrorMessage(5, "File not found", ErrorSeverity.Error)
            }
        };

        // Act & Assert
        Assert.False(result.Success);
        Assert.True(result.HasErrors);
        Assert.False(result.HasWarnings);
    }

    [Fact]
    public void HtmlDocResult_HasWarnings_WhenWarningMessagesPresent()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = true,
            ErrorMessages = new List<ErrorMessage>
            {
                new ErrorMessage(13, "HTML error", ErrorSeverity.Warning)
            }
        };

        // Act & Assert
        Assert.False(result.HasErrors);
        Assert.True(result.HasWarnings);
    }

    [Fact]
    public void HtmlDocResult_ThrowIfError_ThrowsWhenHasErrors()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = false,
            ExitCode = 1,
            ErrorMessages = new List<ErrorMessage>
            {
                new ErrorMessage(5, "File not found", ErrorSeverity.Error)
            }
        };

        // Act & Assert
        Assert.Throws<HtmlDocException>(() => result.ThrowIfError());
    }

    [Fact]
    public void HtmlDocResult_ThrowIfError_DoesNotThrowWhenSuccessful()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = true,
            ExitCode = 0
        };

        // Act & Assert (should not throw)
        result.ThrowIfError();
    }

    [Fact]
    public void HtmlDocResult_PageCount_CanBeNull()
    {
        // Arrange & Act
        var result = new HtmlDocResult();

        // Assert
        Assert.Null(result.PageCount);
    }

    [Fact]
    public void HtmlDocResult_BytesWritten_CanBeSet()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            BytesWritten = 123456
        };

        // Act & Assert
        Assert.Equal(123456, result.BytesWritten);
    }

    #endregion

    #region HtmlDocException Tests

    [Fact]
    public void HtmlDocException_Constructor_FromResult_ExtractsErrorCode()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = false,
            ExitCode = 1,
            ErrorMessages = new List<ErrorMessage>
            {
                new ErrorMessage(5, "File not found", ErrorSeverity.Error)
            }
        };

        // Act
        var exception = new HtmlDocException(result);

        // Assert
        Assert.Equal(5, exception.ErrorCode);
        Assert.Single(exception.AllErrors);
        Assert.Equal(1, exception.ExitCode);
    }

    [Fact]
    public void HtmlDocException_Constructor_FromResult_BuildsMessage()
    {
        // Arrange
        var result = new HtmlDocResult
        {
            Success = false,
            ExitCode = 1,
            ErrorMessages = new List<ErrorMessage>
            {
                new ErrorMessage(5, "File not found", ErrorSeverity.Error)
            }
        };

        // Act
        var exception = new HtmlDocException(result);

        // Assert
        Assert.Contains("File not found", exception.Message);
    }

    [Fact]
    public void HtmlDocException_Constructor_StringMessage_CreatesException()
    {
        // Act
        var exception = new HtmlDocException("Test error message");

        // Assert
        Assert.Equal("Test error message", exception.Message);
        Assert.Empty(exception.AllErrors);
    }

    [Fact]
    public void HtmlDocException_Constructor_FromResult_ThrowsOnNull()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new HtmlDocException((HtmlDocResult)null!));
    }

    #endregion

    #region PdfPermission Tests

    [Fact]
    public void PdfPermission_All_CombinesAllPermissions()
    {
        // Arrange
        var expected = PdfPermission.Print | PdfPermission.Copy | 
                      PdfPermission.Modify | PdfPermission.Annotate;

        // Act & Assert
        Assert.Equal(PdfPermission.All, expected);
    }

    [Fact]
    public void PdfPermission_CanCombineFlags()
    {
        // Arrange & Act
        var permissions = PdfPermission.Print | PdfPermission.Copy;

        // Assert
        Assert.True(permissions.HasFlag(PdfPermission.Print));
        Assert.True(permissions.HasFlag(PdfPermission.Copy));
        Assert.False(permissions.HasFlag(PdfPermission.Modify));
    }

    #endregion
}
