using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Xunit;

namespace gdidrop.Tests
{
    internal sealed class TemporaryDisc : IDisposable
    {
        internal readonly DirectoryInfo Directory = System.IO.Directory.CreateTempSubdirectory("gdidrop-tests-");

        internal string PathTo(string name) => Path.Combine(Directory.FullName, name);

        internal FileInfo WriteCue(string contents, string name = "disc.cue")
        {
            string path = PathTo(name);
            File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            return new FileInfo(path);
        }

        internal static string Track(string name, string number = "01", string mode = "MODE1/2352",
            string indices = "INDEX 01 00:00:00")
        {
            return $"FILE \"{name}\" BINARY\n  TRACK {number} {mode}\n    {indices}\n";
        }

        internal Dictionary<string, byte[]> Snapshot()
        {
            return System.IO.Directory.GetFiles(Directory.FullName, "*", SearchOption.AllDirectories)
                .ToDictionary(path => Path.GetRelativePath(Directory.FullName, path), File.ReadAllBytes, StringComparer.Ordinal);
        }

        internal void AssertUnchanged(Dictionary<string, byte[]> before)
        {
            Dictionary<string, byte[]> after = Snapshot();
            Assert.Equal(before.Keys.OrderBy(name => name, StringComparer.Ordinal),
                after.Keys.OrderBy(name => name, StringComparer.Ordinal));
            foreach (KeyValuePair<string, byte[]> file in before)
                Assert.Equal(file.Value, after[file.Key]);

            Assert.Empty(Directory.GetDirectories(".gdidrop-*"));
        }

        public void Dispose() => Directory.Delete(recursive: true);
    }
}
