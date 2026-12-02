using System;
using System.IO;

namespace gdidrop
{
    internal static class CommandLine
    {
        internal const string Usage = "Usage: gdidrop <path_to_cue_file>";

        internal static bool IsCuePath(string path)
        {
            return File.Exists(path) && string.Equals(Path.GetExtension(path), ".cue", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Runs a CLI conversion using the existing exit code contract.</summary>
        internal static int Run(string cuePath, TextWriter output)
        {
            if (!IsCuePath(cuePath))
            {
                output.WriteLine("Invalid cue file path.");
                output.WriteLine(Usage);
                return 1;
            }

            output.WriteLine("Starting conversion...");
            try
            {
                GdiConverter.Convert(new FileInfo(cuePath));
            }
            catch (Exception ex)
            {
                output.WriteLine("Conversion failed.");
                output.WriteLine(ex.Message);
                return 2;
            }

            output.WriteLine("Conversion completed.");
            return 0;
        }
    }
}
