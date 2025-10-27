using System;
using System.IO;

namespace Eskadenia.Framework.Core.Security
{
    /// <summary></summary>
    public static class CoreIntegrationHelper
    {
        public static void LogError(string errorText)
        {
            try
            {
                //Todo: Replace with Custom Login for Cross OS
                string path = CoreIntegrationConfigurationManager.CoreIntegrationLogFile;

                // Create directory if it doesn't exist
                string? directoryPath = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(directoryPath) && !Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    writer.WriteLine("---------------------------------------------");
                    writer.WriteLine(DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss tt"));
                    writer.WriteLine("---------------------------------------------");
                    writer.WriteLine(errorText);
                    writer.WriteLine("---------------------------------------------");

                    writer.Close();
                }
            }
            catch (Exception ex)
            {
                // If logging fails, we don't want to crash the application
                // Could optionally write to Event Log or Debug output as fallback
                System.Diagnostics.Debug.WriteLine($"Failed to log error: {ex.Message}");
            }
        }
    }
}
