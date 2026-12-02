using System;
using System.Globalization;
using System.IO;
using Xunit;

namespace gdidrop.Tests
{
    [Trait("Category", "General")]
    public sealed class ConversionGeometryTests
    {
        [Theory]
        [InlineData("00:59:74", 4499)]
        [InlineData("01:00:00", 4500)]
        public void MinuteBoundaryCopiesOnlyTheIntendedSuffixAndPreservesUnicodeNames(string index, int skippedSectors)
        {
            using var disc = new TemporaryDisc();
            string filename = "Pistá con espacios.bin";
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track(filename, indices: $"INDEX 00 00:00:00\nINDEX 01 {index}"));
            byte[] expected = WritePatternedTail(disc.PathTo(filename), skippedSectors);

            GdiConverter.Convert(cue);

            Assert.Equal(expected, File.ReadAllBytes(disc.PathTo("Pistá con espacios [gdidrop].bin")));
            Assert.Equal(new[]
            {
                "1",
                FormattableString.Invariant($"1 {skippedSectors} 4 2352 \"Pistá con espacios [gdidrop].bin\" 0")
            }, File.ReadAllLines(disc.PathTo("disc.gdi")));
        }

        [Theory]
        [InlineData("FILE\t\"track.bin\"\tBINARY\r\nTRACK\t01\tMODE1/2352\r\nINDEX\t01\t00:00:00", "en-US")]
        [InlineData("file track.bin binary\ntrack 01 mode1/2352\nindex 01 00:00:00", "tr-TR")]
        [InlineData("REM\nFILE track.bin BINARY\nTRACK 01 MODE1/2352\nINDEX 01 00:00:00", "en-US")]
        public void ParsesWhitespaceAndCaseIndependentlyOfCulture(string contents, string culture)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(contents);
            File.WriteAllBytes(disc.PathTo("track.bin"), new byte[2352]);
            CultureInfo original = CultureInfo.CurrentCulture;

            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
                GdiConverter.Convert(cue);
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }

            Assert.Equal(new[] { "1", "1 0 4 2352 \"track [gdidrop].bin\" 0" },
                File.ReadAllLines(disc.PathTo("disc.gdi")));
        }

        [Theory]
        [InlineData("09:59:73", 44998, 45000)]
        [InlineData("09:59:74", 44999, 45000)]
        [InlineData("10:00:00", 45000, 45001)]
        public void DensityMarkerRaisesOnlyTheFollowingTrackAndNeverMovesItBackwards(
            string index, int skippedSectors, int nextSector)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin", indices: $"INDEX 00 00:00:00\nINDEX 01 {index}")
                + "REM HIGH-DENSITY AREA\n" + TemporaryDisc.Track("second.bin", number: "02", mode: "AUDIO"));
            byte[] tail = WritePatternedTail(disc.PathTo("first.bin"), skippedSectors);
            File.WriteAllBytes(disc.PathTo("second.bin"), new byte[2352]);

            GdiConverter.Convert(cue);

            Assert.Equal(tail, File.ReadAllBytes(disc.PathTo("first [gdidrop].bin")));
            Assert.Equal(new[]
            {
                "2",
                FormattableString.Invariant($"1 {skippedSectors} 4 2352 \"first [gdidrop].bin\" 0"),
                FormattableString.Invariant($"2 {nextSector} 0 2352 \"second [gdidrop].raw\" 0")
            }, File.ReadAllLines(disc.PathTo("disc.gdi")));
        }

        private static byte[] WritePatternedTail(string path, int skippedSectors)
        {
            using FileStream file = File.Create(path);
            long start = (long)skippedSectors * 2352;
            file.Position = start - 1;
            file.WriteByte(0xE3);
            byte[] expected = new byte[2352];
            for (int i = 0; i < expected.Length; i++)
                expected[i] = (byte)(i % 251);
            file.Write(expected, 0, expected.Length);
            return expected;
        }
    }
}
