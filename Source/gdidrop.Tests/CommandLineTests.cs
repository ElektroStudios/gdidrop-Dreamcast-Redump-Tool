using System.Collections.Generic;
using System.IO;
using Xunit;

namespace gdidrop.Tests
{
    [Trait("Category", "General")]
    public sealed class CommandLineTests
    {
        [Theory]
        [InlineData("missing.cue", false)]
        [InlineData("disc.cue.backup", true)]
        [InlineData("folder.cue", false)]
        public void InvalidCuePathReturnsExitCodeOneWithoutStartingConversion(string name, bool createFile)
        {
            using var disc = new TemporaryDisc();
            if (createFile)
                disc.WriteCue("REM test", name);
            if (name == "folder.cue")
                disc.Directory.CreateSubdirectory(name);
            Dictionary<string, byte[]> before = disc.Snapshot();
            using var output = new StringWriter();

            int code = CommandLine.Run(disc.PathTo(name), output);

            Assert.Equal(1, code);
            Assert.Contains("Invalid cue file path.", output.ToString());
            Assert.Contains(CommandLine.Usage, output.ToString());
            Assert.DoesNotContain("Starting conversion", output.ToString());
            disc.AssertUnchanged(before);
        }

        [Fact]
        public void UppercaseCueExtensionReachesConversionAndFailureReturnsExitCodeTwo()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("missing.bin"), name: "disc.CUE");
            Dictionary<string, byte[]> before = disc.Snapshot();
            using var output = new StringWriter();

            int code = CommandLine.Run(cue.FullName, output);

            Assert.Equal(2, code);
            Assert.Contains("Conversion failed.", output.ToString());
            Assert.Contains("missing.bin", output.ToString());
            Assert.DoesNotContain("Conversion completed.", output.ToString());
            disc.AssertUnchanged(before);
        }
    }
}
