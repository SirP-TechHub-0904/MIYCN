using System;
using System.IO;

namespace Application.Common
{
    /// <summary>
    /// Lightweight zero-dependency helper to load environment variables from a .env file.
    /// Compatible with standard .NET configuration providers and Linux environment variables.
    /// </summary>
    public static class DotEnv
    {
        public static void Load(string? filePath = null)
        {
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                LoadFile(filePath);
                return;
            }

            // Search in typical paths:
            // 1. Current working directory
            // 2. Application base directory (where DLL resides)
            // 3. Parent directories up to 5 levels
            var searchRoots = new[]
            {
                Directory.GetCurrentDirectory(),
                AppContext.BaseDirectory
            };

            foreach (var root in searchRoots)
            {
                var dir = new DirectoryInfo(root);
                for (int i = 0; i < 5 && dir != null; i++)
                {
                    var envCandidate = Path.Combine(dir.FullName, ".env");
                    if (File.Exists(envCandidate))
                    {
                        LoadFile(envCandidate);
                        return;
                    }
                    dir = dir.Parent;
                }
            }
        }

        private static void LoadFile(string path)
        {
            try
            {
                var lines = File.ReadAllLines(path);
                foreach (var rawLine in lines)
                {
                    var line = rawLine.Trim();

                    // Skip empty lines or comment lines
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    var separatorIndex = line.IndexOf('=');
                    if (separatorIndex <= 0)
                        continue;

                    var key = line.Substring(0, separatorIndex).Trim();
                    var value = line.Substring(separatorIndex + 1).Trim();

                    // Strip matching wrapping quotes if present
                    if ((value.StartsWith("\"") && value.EndsWith("\"")) ||
                        (value.StartsWith("'") && value.EndsWith("'")))
                    {
                        if (value.Length >= 2)
                        {
                            value = value.Substring(1, value.Length - 2);
                        }
                    }

                    if (string.IsNullOrEmpty(key))
                        continue;

                    SetEnvironmentVariable(key, value);

                    // Cross-register double-underscore and colon notation for ASP.NET Core IConfiguration
                    if (key.Contains(":"))
                    {
                        SetEnvironmentVariable(key.Replace(":", "__"), value);
                    }
                    else if (key.Contains("__"))
                    {
                        SetEnvironmentVariable(key.Replace("__", ":"), value);
                    }

                    // Friendly aliases
                    if (key.Equals("AppConnection", StringComparison.OrdinalIgnoreCase))
                    {
                        SetEnvironmentVariable("ConnectionStrings__AppConnection", value);
                        SetEnvironmentVariable("ConnectionStrings:AppConnection", value);
                    }
                    else if (key.Equals("POSTMARK_SERVER_TOKEN", StringComparison.OrdinalIgnoreCase) ||
                             key.Equals("PostmarkToken", StringComparison.OrdinalIgnoreCase))
                    {
                        SetEnvironmentVariable("PostmarkSettings__ServerToken", value);
                        SetEnvironmentVariable("PostmarkSettings:ServerToken", value);
                    }
                    else if (key.Equals("AWS_ACCESS_KEY_ID", StringComparison.OrdinalIgnoreCase) ||
                             key.Equals("AWSAccessKey", StringComparison.OrdinalIgnoreCase))
                    {
                        SetEnvironmentVariable("AwsConfiguration__AWSAccessKey", value);
                        SetEnvironmentVariable("AwsConfiguration:AWSAccessKey", value);
                    }
                    else if (key.Equals("AWS_SECRET_ACCESS_KEY", StringComparison.OrdinalIgnoreCase) ||
                             key.Equals("AWSSecretKey", StringComparison.OrdinalIgnoreCase))
                    {
                        SetEnvironmentVariable("AwsConfiguration__AWSSecretKey", value);
                        SetEnvironmentVariable("AwsConfiguration:AWSSecretKey", value);
                    }
                    else if (key.Equals("JWT_SECRET", StringComparison.OrdinalIgnoreCase))
                    {
                        SetEnvironmentVariable("Jwt__Secret", value);
                        SetEnvironmentVariable("Jwt:Secret", value);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[DotEnv] Warning: Could not read .env file at {path}: {ex.Message}");
            }
        }

        private static void SetEnvironmentVariable(string key, string value)
        {
            Environment.SetEnvironmentVariable(key, value, EnvironmentVariableTarget.Process);
        }
    }
}
