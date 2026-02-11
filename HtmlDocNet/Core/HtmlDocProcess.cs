using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using HtmlDocNet.Models;

namespace HtmlDocNet.Core
{
    /// <summary>
    /// Manages the execution of the HTMLDOC command-line process.
    /// </summary>
    public class HtmlDocProcess
    {
        private const string DefaultWindowsPath = @"C:\Program Files\HTMLDOC\htmldoc.exe";
        private const string DefaultLinuxPath = "/usr/bin/htmldoc";
        private const string EnvironmentVariableName = "HTMLDOC_NOCGI";

        /// <summary>
        /// Gets or sets the path to the htmldoc.exe executable.
        /// </summary>
        public string ExecutablePath { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="HtmlDocProcess"/> class.
        /// </summary>
        /// <param name="executablePath">The path to htmldoc.exe. If null, attempts to use default path.</param>
        public HtmlDocProcess(string? executablePath = null)
        {
            ExecutablePath = executablePath ?? GetDefaultExecutablePath();
        }

        /// <summary>
        /// Executes HTMLDOC with the specified options.
        /// </summary>
        /// <param name="options">The options to pass to HTMLDOC.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A tuple containing the exit code, stdout, and stderr.</returns>
        /// <exception cref="ArgumentNullException">Thrown when options is null.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the HTMLDOC executable is not found.</exception>
        /// <exception cref="OperationCanceledException">Thrown when the operation is canceled.</exception>
        internal async Task<(int exitCode, string stdout, string stderr)> RunInternalAsync(
            HtmlDocOptions options,
            CancellationToken cancellationToken = default)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            // Validate options before running
            try
            {
                options.Validate();
            }
            catch (InvalidOperationException ex)
            {
                throw new ArgumentException(ex.Message, nameof(options), ex);
            }

            if (!File.Exists(ExecutablePath))
            {
                throw new FileNotFoundException($"HTMLDOC executable not found at: {ExecutablePath}", ExecutablePath);
            }

            var arguments = options.BuildCommandLineArguments();
            return await ExecuteProcessAsync(arguments, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// Executes HTMLDOC with the specified options and returns a structured result.
        /// </summary>
        /// <param name="options">The options to pass to HTMLDOC.</param>
        /// <param name="cancellationToken">Token to cancel the operation.</param>
        /// <returns>A structured result containing exit code, errors, and statistics.</returns>
        /// <exception cref="ArgumentNullException">Thrown when options is null.</exception>
        /// <exception cref="FileNotFoundException">Thrown when the HTMLDOC executable is not found.</exception>
        /// <exception cref="OperationCanceledException">Thrown when the operation is canceled.</exception>
        public async Task<HtmlDocResult> RunAsync(
            HtmlDocOptions options,
            CancellationToken cancellationToken = default)
        {
            var (exitCode, stdout, stderr) = await RunInternalAsync(options, cancellationToken).ConfigureAwait(false);
            return ErrorParser.CreateResult(exitCode, stdout, stderr);
        }

        /// <summary>
        /// Executes the HTMLDOC process with the specified arguments.
        /// </summary>
        private async Task<(int exitCode, string stdout, string stderr)> ExecuteProcessAsync(
            List<string> arguments,
            CancellationToken cancellationToken)
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = ExecutablePath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            // Add all arguments
            foreach (var arg in arguments)
            {
#if NETSTANDARD2_0
                // .NET Standard 2.0 doesn't have ArgumentList, use Arguments string
                if (startInfo.Arguments.Length > 0)
                {
                    startInfo.Arguments += " ";
                }
                startInfo.Arguments += EscapeArgument(arg);
#else
                startInfo.ArgumentList.Add(arg);
#endif
            }

            // Set environment variable to disable CGI mode
            startInfo.Environment[EnvironmentVariableName] = "1";

            using (var process = new Process { StartInfo = startInfo })
            {
                // StringBuilder for capturing output
                var stdoutBuilder = new StringBuilder();
                var stderrBuilder = new StringBuilder();

                // Event handlers for output
                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        stdoutBuilder.AppendLine(e.Data);
                    }
                };

                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        stderrBuilder.AppendLine(e.Data);
                    }
                };

                // Start the process
                if (!process.Start())
                {
                    throw new InvalidOperationException("Failed to start HTMLDOC process.");
                }

                // Begin async reading
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                // Wait for exit with cancellation support
                await WaitForExitAsync(process, cancellationToken).ConfigureAwait(false);

                // Ensure all output is read
                process.WaitForExit();

                var exitCode = process.ExitCode;
                var stdout = stdoutBuilder.ToString();
                var stderr = stderrBuilder.ToString();

                return (exitCode, stdout, stderr);
            }
        }

        /// <summary>
        /// Waits for the process to exit, with cancellation support.
        /// </summary>
        private static async Task WaitForExitAsync(Process process, CancellationToken cancellationToken)
        {
#if NET6_0_OR_GREATER
            // .NET 6+ has native WaitForExitAsync
            try
            {
                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                // Kill the process if canceled
                if (!process.HasExited)
                {
                    process.Kill();
                }
                throw;
            }
#else
            // .NET Standard 2.0 - use polling
            using (cancellationToken.Register(() =>
            {
                if (!process.HasExited)
                {
                    try
                    {
                        process.Kill();
                    }
                    catch
                    {
                        // Process may have already exited
                    }
                }
            }))
            {
                await Task.Run(() => process.WaitForExit(), cancellationToken).ConfigureAwait(false);
            }
#endif
        }

#if NETSTANDARD2_0
        /// <summary>
        /// Escapes an argument for use in a command line (shell escaping).
        /// </summary>
        private static string EscapeArgument(string argument)
        {
            if (string.IsNullOrEmpty(argument))
            {
                return "\"\"";
            }

            // If no special characters, return as-is
            if (!argument.Contains(" ") && !argument.Contains("\"") && !argument.Contains("\\"))
            {
                return argument;
            }

            // Escape quotes and backslashes
            var escaped = argument.Replace("\\", "\\\\").Replace("\"", "\\\"");
            return $"\"{escaped}\"";
        }
#endif

        /// <summary>
        /// Gets the default HTMLDOC executable path for the current platform.
        /// </summary>
        private static string GetDefaultExecutablePath()
        {
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                // Check both Program Files locations on Windows
                if (File.Exists(DefaultWindowsPath))
                {
                    return DefaultWindowsPath;
                }

                var programFilesX86 = Environment.GetEnvironmentVariable("ProgramFiles(x86)");
                if (!string.IsNullOrEmpty(programFilesX86))
                {
                    var x86Path = Path.Combine(programFilesX86, "HTMLDOC", "htmldoc.exe");
                    if (File.Exists(x86Path))
                    {
                        return x86Path;
                    }
                }

                return DefaultWindowsPath; // Return default even if not found, let validation handle it
            }
            else
            {
                // Linux/macOS - check common locations
                if (File.Exists(DefaultLinuxPath))
                {
                    return DefaultLinuxPath;
                }

                var localPath = "/usr/local/bin/htmldoc";
                if (File.Exists(localPath))
                {
                    return localPath;
                }

                return DefaultLinuxPath; // Return default even if not found
            }
        }

        /// <summary>
        /// Attempts to find the HTMLDOC executable in common locations or the system PATH.
        /// </summary>
        /// <returns>The path to the HTMLDOC executable, or null if not found.</returns>
        public static string? FindExecutable()
        {
            var defaultPath = GetDefaultExecutablePath();
            if (File.Exists(defaultPath))
            {
                return defaultPath;
            }

            // Try to find in PATH
            var pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrEmpty(pathEnv))
            {
                var isWindows = Environment.OSVersion.Platform == PlatformID.Win32NT;
                var exeName = isWindows ? "htmldoc.exe" : "htmldoc";

                foreach (var path in pathEnv.Split(Path.PathSeparator))
                {
                    try
                    {
                        var fullPath = Path.Combine(path, exeName);
                        if (File.Exists(fullPath))
                        {
                            return fullPath;
                        }
                    }
                    catch
                    {
                        // Invalid path in PATH variable, skip
                    }
                }
            }

            return null;
        }
    }
}
