using System;
using System.IO;
using HtmlDocNet;

namespace HtmlDocNet.Tests.Helpers
{
    /// <summary>
    /// Helper utilities for test execution
    /// </summary>
    public static class TestHelper
    {
        /// <summary>
        /// Gets the path to the TestData directory
        /// </summary>
        public static string TestDataPath
        {
            get
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var testDataPath = Path.Combine(baseDir, "..", "..", "..", "TestData");
                return Path.GetFullPath(testDataPath);
            }
        }

        /// <summary>
        /// Gets the full path to a test data file
        /// </summary>
        /// <param name="fileName">The name of the test file</param>
        /// <returns>Full path to the test file</returns>
        public static string GetTestDataFile(string fileName)
        {
            return Path.Combine(TestDataPath, fileName);
        }

        /// <summary>
        /// Checks if HTMLDOC is installed and available
        /// </summary>
        /// <returns>True if HTMLDOC is found, false otherwise</returns>
        public static bool IsHtmlDocAvailable()
        {
            return HtmlDoc.FindExecutable() != null;
        }

        /// <summary>
        /// Creates a new HtmlDoc instance if available, null otherwise
        /// </summary>
        /// <returns>HtmlDoc instance or null</returns>
        public static HtmlDoc? CreateHtmlDocIfAvailable()
        {
            var path = HtmlDoc.FindExecutable();
            return path != null ? new HtmlDoc(path) : null;
        }

        /// <summary>
        /// Creates a temporary file path with the specified extension
        /// </summary>
        /// <param name="extension">File extension (e.g., "pdf", "ps")</param>
        /// <returns>Full path to a temporary file</returns>
        public static string CreateTempFilePath(string extension)
        {
            var fileName = $"htmldoc-test-{Guid.NewGuid()}.{extension.TrimStart('.')}";
            return Path.Combine(Path.GetTempPath(), fileName);
        }

        /// <summary>
        /// Creates a temporary directory for test outputs
        /// </summary>
        /// <returns>Path to the temporary directory</returns>
        public static string CreateTempDirectory()
        {
            var dirPath = Path.Combine(Path.GetTempPath(), $"htmldoc-test-{Guid.NewGuid()}");
            Directory.CreateDirectory(dirPath);
            return dirPath;
        }

        /// <summary>
        /// Verifies that a PDF file is valid (basic check)
        /// </summary>
        /// <param name="filePath">Path to the PDF file</param>
        /// <returns>True if the file appears to be a valid PDF</returns>
        public static bool VerifyPdfValid(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length == 0)
                return false;

            // Check PDF magic number (%PDF-)
            using var fs = File.OpenRead(filePath);
            var buffer = new byte[5];
            var bytesRead = fs.Read(buffer, 0, 5);
            
            if (bytesRead < 5)
                return false;

            return buffer[0] == 0x25 && // %
                   buffer[1] == 0x50 && // P
                   buffer[2] == 0x44 && // D
                   buffer[3] == 0x46 && // F
                   buffer[4] == 0x2D;   // -
        }

        /// <summary>
        /// Verifies that a PostScript file is valid (basic check)
        /// </summary>
        /// <param name="filePath">Path to the PS file</param>
        /// <returns>True if the file appears to be a valid PostScript file</returns>
        public static bool VerifyPostScriptValid(string filePath)
        {
            if (!File.Exists(filePath))
                return false;

            var fileInfo = new FileInfo(filePath);
            if (fileInfo.Length == 0)
                return false;

            // Check PostScript magic number (%!PS-)
            using var fs = File.OpenRead(filePath);
            var buffer = new byte[5];
            var bytesRead = fs.Read(buffer, 0, 5);
            
            if (bytesRead < 5)
                return false;

            return buffer[0] == 0x25 && // %
                   buffer[1] == 0x21 && // !
                   buffer[2] == 0x50 && // P
                   buffer[3] == 0x53 && // S
                   buffer[4] == 0x2D;   // -
        }

        /// <summary>
        /// Compares two files to see if they have the same content
        /// </summary>
        /// <param name="file1">Path to first file</param>
        /// <param name="file2">Path to second file</param>
        /// <returns>True if files have identical content</returns>
        public static bool CompareFileContent(string file1, string file2)
        {
            var info1 = new FileInfo(file1);
            var info2 = new FileInfo(file2);

            if (!info1.Exists || !info2.Exists)
                return false;

            if (info1.Length != info2.Length)
                return false;

            using var fs1 = File.OpenRead(file1);
            using var fs2 = File.OpenRead(file2);

            int byte1, byte2;
            do
            {
                byte1 = fs1.ReadByte();
                byte2 = fs2.ReadByte();
                
                if (byte1 != byte2)
                    return false;
            }
            while (byte1 != -1 && byte2 != -1);

            return true;
        }

        /// <summary>
        /// Deletes a file if it exists, ignoring errors
        /// </summary>
        /// <param name="filePath">Path to the file to delete</param>
        public static void TryDeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
            catch
            {
                // Ignore deletion errors
            }
        }

        /// <summary>
        /// Deletes a directory and all its contents if it exists, ignoring errors
        /// </summary>
        /// <param name="directoryPath">Path to the directory to delete</param>
        public static void TryDeleteDirectory(string directoryPath)
        {
            try
            {
                if (Directory.Exists(directoryPath))
                    Directory.Delete(directoryPath, recursive: true);
            }
            catch
            {
                // Ignore deletion errors
            }
        }

        /// <summary>
        /// Gets a simple HTML content string for testing
        /// </summary>
        /// <param name="title">Document title</param>
        /// <param name="content">Document content</param>
        /// <returns>Complete HTML document string</returns>
        public static string GetSimpleHtml(string title = "Test", string content = "Test content")
        {
            return $@"<!DOCTYPE html>
<html>
<head>
    <title>{title}</title>
</head>
<body>
    <h1>{title}</h1>
    <p>{content}</p>
</body>
</html>";
        }

        /// <summary>
        /// Creates a temporary HTML file with the specified content
        /// </summary>
        /// <param name="content">HTML content</param>
        /// <returns>Path to the created file</returns>
        public static string CreateTempHtmlFile(string content)
        {
            var filePath = CreateTempFilePath("html");
            File.WriteAllText(filePath, content);
            return filePath;
        }
    }
}
