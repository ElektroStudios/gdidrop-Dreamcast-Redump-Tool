using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using CueSharp;
using Index = CueSharp.Index;

namespace gdidrop
{
    internal static class GdiConverter
    {
        private const int SectorSize = 2352;
        private const int HighDensityStart = 45000;
        private static readonly char[] PathSeparators = { '\\', '/' };
        private static readonly char[] InvalidPathCharacters = { '<', '>', ':', '"', '|', '?', '*' };

        /// <summary>
        /// Converts one CUE containing separate raw track files and publishes the GDI after its tracks.
        /// Progress reports the number of tracks staged and the total number of tracks.
        /// </summary>
        internal static void Convert(FileInfo cueFile, Action<int, int> reportProgress = null)
        {
            if (cueFile == null)
                throw new ArgumentNullException(nameof(cueFile));

            CueSheet cueSheet;
            using (var reader = new StreamReader(cueFile.FullName, Encoding.Default))
            {
                cueSheet = new CueSheet(reader);
            }

            string directory = cueFile.DirectoryName;
            string descriptorName = Path.GetFileNameWithoutExtension(cueFile.Name) + ".gdi";
            string descriptorPath = Path.Combine(directory, descriptorName);
            EnsureDestinationAbsent(descriptorPath);

            var plans = new List<TrackPlan>(cueSheet.Tracks.Length);
            try
            {
                var descriptor = new StringBuilder();
                PlanTracks(directory, cueSheet.Tracks, descriptorName, plans, descriptor);
                reportProgress?.Invoke(0, plans.Count);
                StageAndPublish(directory, plans, descriptorPath, descriptor.ToString(), reportProgress);
            }
            finally
            {
                foreach (TrackPlan plan in plans)
                    plan.Input.Dispose();
            }
        }

        private static void PlanTracks(string directory, Track[] tracks, string descriptorName,
            List<TrackPlan> plans, StringBuilder descriptor)
        {
            var outputNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { descriptorName };
            var inputPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            long currentSector = 0;
            descriptor.AppendLine(tracks.Length.ToString(CultureInfo.InvariantCulture));

            for (int i = 0; i < tracks.Length; i++)
            {
                Track track = tracks[i];
                if (track.TrackNumber != i + 1)
                    throw new InvalidDataException("TRACK numbers must be consecutive and start at 01.");

                int skippedSectors = GetSkippedSectors(track);
                string inputPath = ResolveInputPath(directory, track.DataFile.Filename);
                if (!inputPaths.Add(inputPath))
                    throw new InvalidDataException("Each track must have a separate input file: " + track.DataFile.Filename);

                bool isAudio = track.TrackDataType == DataType.AUDIO;
                string outputName = Path.GetFileNameWithoutExtension(inputPath) + " [gdidrop]." + (isAudio ? "raw" : "bin");
                if (!outputNames.Add(outputName))
                    throw new InvalidDataException("Multiple tracks use the same output filename: " + outputName);

                string outputPath = Path.Combine(directory, outputName);
                EnsureDestinationAbsent(outputPath);

                FileStream input = File.Open(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                try
                {
                    long length = input.Length;
                    long offset = checked((long)skippedSectors * SectorSize);
                    if (length % SectorSize != 0 || offset >= length)
                        throw new InvalidDataException("Track must contain whole sectors and data after its INDEX 01: " + track.DataFile.Filename);

                    currentSector = checked(currentSector + skippedSectors);
                    long endSector = checked(currentSector + (length - offset) / SectorSize);
                    if (endSector > int.MaxValue)
                        throw new InvalidDataException("Track sectors exceed the GDI sector range.");

                    descriptor.AppendFormat(CultureInfo.InvariantCulture, "{0} {1} {2} 2352 \"{3}\" 0",
                        track.TrackNumber, currentSector, isAudio ? 0 : 4, outputName);
                    descriptor.AppendLine();

                    currentSector = endSector;
                    if (Array.IndexOf(track.Comments, CueSheet.HighDensityAreaComment) >= 0)
                        currentSector = Math.Max(currentSector, HighDensityStart);

                    plans.Add(new TrackPlan(input, outputPath, offset, length));
                }
                catch
                {
                    input.Dispose();
                    throw;
                }
            }
        }

        private static int GetSkippedSectors(Track track)
        {
            Index[] indices = track.Indices;
            if (indices.Length == 1 && indices[0].Number == 1 && CountFrames(indices[0]) == 0)
                return 0;

            if (indices.Length == 2 && indices[0].Number == 0 && indices[1].Number == 1
                && CountFrames(indices[0]) == 0)
            {
                return CountFrames(indices[1]);
            }

            throw new InvalidDataException("Expected INDEX 01 at zero or an INDEX 00/01 pair starting at zero.");
        }

        private static int CountFrames(Index index)
        {
            if (index.Minutes < 0 || index.Minutes > 99 || index.Seconds < 0 || index.Seconds >= 60
                || index.Frames < 0 || index.Frames >= 75)
            {
                throw new InvalidDataException("Invalid INDEX time. Expected minutes 0–99, seconds 0–59 and frames 0–74.");
            }

            return checked((index.Minutes * 60 + index.Seconds) * 75 + index.Frames);
        }

        private static string ResolveInputPath(string directory, string fileName)
        {
            string path = directory;
            FileAttributes attributes = FileAttributes.Directory;
            foreach (string part in fileName.Split(PathSeparators))
            {
                if (part == ".")
                    continue;

                if (part.Length == 0 || part.EndsWith(".", StringComparison.Ordinal)
                    || part.EndsWith(" ", StringComparison.Ordinal) || part.IndexOfAny(InvalidPathCharacters) >= 0
                    || IsDeviceName(part))
                {
                    throw new InvalidDataException("Invalid relative track filename: " + fileName);
                }

                foreach (char character in part)
                {
                    if (character < ' ')
                        throw new InvalidDataException("Invalid character in track filename: " + fileName);
                }

                path = Path.Combine(path, part);
                attributes = File.GetAttributes(path);
                if ((attributes & FileAttributes.ReparsePoint) != 0)
                    throw new InvalidDataException("Track references cannot pass through a reparse point: " + fileName);
            }

            if ((attributes & FileAttributes.Directory) != 0)
                throw new InvalidDataException("Track reference is a directory: " + fileName);

            return path;
        }

        private static bool IsDeviceName(string part)
        {
            string name = part.Split('.')[0].TrimEnd(' ').ToUpperInvariant();
            return name == "CON" || name == "PRN" || name == "AUX" || name == "NUL"
                || name == "CONIN$" || name == "CONOUT$"
                || (name.Length == 4 && (name.StartsWith("COM", StringComparison.Ordinal)
                    || name.StartsWith("LPT", StringComparison.Ordinal)) && "0123456789¹²³".IndexOf(name[3]) >= 0);
        }

        private static void EnsureDestinationAbsent(string path)
        {
            try
            {
                File.GetAttributes(path);
            }
            catch (FileNotFoundException)
            {
                return;
            }

            throw new IOException("An output already exists: " + path);
        }

        private static void StageAndPublish(string directory, List<TrackPlan> plans, string descriptorPath,
            string descriptor, Action<int, int> reportProgress)
        {
            string stagingDirectory = Path.Combine(directory, ".gdidrop-" + Guid.NewGuid().ToString("N"));
            EnsureDestinationAbsent(stagingDirectory);
            Directory.CreateDirectory(stagingDirectory);
            var stagedPaths = new List<string>(plans.Count + 1);
            int published = 0;
            Exception operationError = null;

            try
            {
                byte[] buffer = new byte[128 * 1024];
                for (int i = 0; i < plans.Count; i++)
                {
                    TrackPlan plan = plans[i];
                    using (FileStream output = OpenStagingFile(stagingDirectory, stagedPaths))
                    {
                        CopyTrackData(plan.Input, output, plan.Offset, plan.Length, buffer);
                    }

                    if (new FileInfo(stagedPaths[i]).Length != plan.Length - plan.Offset)
                        throw new IOException("The staged track has an unexpected length: " + plan.Destination);

                    reportProgress?.Invoke(i + 1, plans.Count);
                }

                using (FileStream output = OpenStagingFile(stagingDirectory, stagedPaths))
                using (var writer = new StreamWriter(output))
                {
                    writer.Write(descriptor);
                }

                // Recheck destinations before making the first result visible.
                EnsureDestinationAbsent(descriptorPath);
                foreach (TrackPlan plan in plans)
                    EnsureDestinationAbsent(plan.Destination);

                foreach (TrackPlan plan in plans)
                {
                    File.Move(stagedPaths[published], plan.Destination);
                    published++;
                }

                File.Move(stagedPaths[published], descriptorPath);
                published++;
            }
            catch (Exception ex)
            {
                operationError = ex;
                if (published != 0)
                {
                    operationError = new IOException(
                        $"Publication stopped after moving {published} of {plans.Count} tracks. "
                        + "The GDI descriptor was not published. " + ex.Message, ex);
                    throw operationError;
                }

                throw;
            }
            finally
            {
                try
                {
                    // A moved path is no longer ours. Delete only the remaining staged artifacts.
                    for (int i = published; i < stagedPaths.Count; i++)
                        File.Delete(stagedPaths[i]);
                    Directory.Delete(stagingDirectory);
                }
                catch (Exception cleanupError) when (cleanupError is IOException || cleanupError is UnauthorizedAccessException)
                {
                    string message = "Could not clean the staging directory: " + stagingDirectory;
                    if (operationError != null)
                        throw new AggregateException(operationError.Message + " " + message, operationError, cleanupError);
                    throw new IOException("The GDI was published. " + message, cleanupError);
                }
            }
        }

        private static FileStream OpenStagingFile(string directory, List<string> stagedPaths)
        {
            string path = Path.Combine(directory, stagedPaths.Count.ToString(CultureInfo.InvariantCulture));
            FileStream stream = File.Open(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            stagedPaths.Add(path);
            return stream;
        }

        /// <summary>
        /// Copies the planned byte range and rejects input whose actual size differs from the plan.
        /// </summary>
        internal static void CopyTrackData(Stream input, Stream output, long offset, long expectedLength, byte[] buffer)
        {
            if (input.Length != expectedLength)
                throw new IOException("The source track size changed before copying.");

            input.Position = offset;
            long remaining = expectedLength - offset;
            while (remaining > 0)
            {
                int count = input.Read(buffer, 0, (int)Math.Min(remaining, buffer.Length));
                if (count == 0)
                    throw new EndOfStreamException("The source track ended before all expected bytes were copied.");

                output.Write(buffer, 0, count);
                remaining -= count;
            }

            if (input.Length != expectedLength)
                throw new IOException("The source track size changed while copying.");
        }

        private sealed class TrackPlan
        {
            internal TrackPlan(FileStream input, string destination, long offset, long length)
            {
                Input = input;
                Destination = destination;
                Offset = offset;
                Length = length;
            }

            internal FileStream Input { get; }
            internal string Destination { get; }
            internal long Offset { get; }
            internal long Length { get; }
        }
    }
}
