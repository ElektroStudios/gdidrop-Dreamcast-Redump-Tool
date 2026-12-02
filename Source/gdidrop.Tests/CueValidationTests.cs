using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xunit;

namespace gdidrop.Tests
{
    [Trait("Category", "General")]
    public sealed class CueValidationTests
    {
        [Theory]
        [InlineData("", "between 1 and 99 tracks")]
        [InlineData("REM\nTITLE \"No tracks\"", "between 1 and 99 tracks")]
        [InlineData("FILE", "filename and a file type")]
        [InlineData("FILE \"track.bin BINARY", "invalid quoted filename")]
        [InlineData("FILE \"\" BINARY", "invalid quoted filename")]
        [InlineData("FILE \"track.bin\" ignored BINARY", "invalid quoted filename")]
        [InlineData("FILE track.bin UNKNOWN", "Unsupported FILE type")]
        [InlineData("FILE track.bin WAVE", "Unsupported FILE type")]
        [InlineData("FILE track.bin BINARY", "no TRACK")]
        [InlineData("FILE track.bin BINARY\nFILE other.bin BINARY", "no TRACK")]
        [InlineData("TRACK 01 AUDIO\nINDEX 01 00:00:00", "requires its own FILE")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 AUDIO\nTRACK 02 AUDIO", "requires its own FILE")]
        [InlineData("INDEX 01 00:00:00", "requires a current TRACK")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 MODE1/2048", "Unsupported TRACK mode")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 MODE2/2336", "Unsupported TRACK mode")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 CDG", "Unsupported TRACK mode")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 UNKNOWN", "Unsupported TRACK mode")]
        [InlineData("FILE track.bin BINARY\nTRACK 01", "track number and a data mode")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 AUDIO\nINDEX 01 00:00", "Expected MM:SS:FF")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 AUDIO\nINDEX 01 00:00:-1", "Invalid numeric value")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 AUDIO\nINDEX 01 99999999999:00:00", "Invalid numeric value")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 AUDIO\nPREGAP 00:00:01", "Nonzero PREGAP")]
        [InlineData("FILE track.bin BINARY\nTRACK 01 AUDIO\nPOSTGAP 00:00:01", "Nonzero POSTGAP")]
        public void RejectsMalformedOrUnsupportedCueWithoutChangingFiles(string contents, string diagnostic)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(contents);
            File.WriteAllBytes(disc.PathTo("track.bin"), new byte[2352]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains(diagnostic, error.Message);
            disc.AssertUnchanged(before);
        }

        [Theory]
        [InlineData("")]
        [InlineData("INDEX 00 00:00:00")]
        [InlineData("INDEX 01 00:00:01")]
        [InlineData("INDEX 01 00:00:00\nINDEX 01 00:00:01")]
        [InlineData("INDEX 01 00:00:00\nINDEX 00 00:00:01")]
        [InlineData("INDEX 00 00:00:01\nINDEX 01 00:00:02")]
        [InlineData("INDEX 00 00:00:00\nINDEX 01 00:00:01\nINDEX 02 00:00:02")]
        [InlineData("INDEX 00 00:00:00\nINDEX 01 00:60:00")]
        [InlineData("INDEX 00 00:00:00\nINDEX 01 00:00:75")]
        [InlineData("INDEX 00 00:00:00\nINDEX 01 100:00:00")]
        public void RejectsInvalidIndexLayoutsBeforeOpeningTrackFiles(string indices)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("missing.bin", indices: indices));
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains("INDEX", error.Message);
            disc.AssertUnchanged(before);
        }

        [Fact]
        public void RejectsTheHundredthTrackBeforeReadingAnyTrackFile()
        {
            using var disc = new TemporaryDisc();
            var text = new StringBuilder();
            for (int i = 1; i <= 100; i++)
                text.Append(TemporaryDisc.Track(FormattableString.Invariant($"track{i}.bin"),
                    number: FormattableString.Invariant($"{i:D2}")));
            FileInfo cue = disc.WriteCue(text.ToString());
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains("between 1 and 99 tracks", error.Message);
            disc.AssertUnchanged(before);
        }

        [Theory]
        [InlineData("00")]
        [InlineData("01")]
        [InlineData("03")]
        [InlineData("100")]
        public void RejectsDuplicateSkippedOrOutOfRangeTrackNumbers(string secondNumber)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin")
                + TemporaryDisc.Track("second.bin", number: secondNumber));
            File.WriteAllBytes(disc.PathTo("first.bin"), new byte[2352]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains("TRACK numbers", error.Message);
            disc.AssertUnchanged(before);
        }
    }
}
