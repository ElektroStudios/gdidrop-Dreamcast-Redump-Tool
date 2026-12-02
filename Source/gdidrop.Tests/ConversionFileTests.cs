using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace gdidrop.Tests
{
    [Trait("Category", "General")]
    public sealed class ConversionFileTests
    {
        [Theory]
        [InlineData(0, "INDEX 01 00:00:00")]
        [InlineData(2351, "INDEX 01 00:00:00")]
        [InlineData(2353, "INDEX 01 00:00:00")]
        [InlineData(2352, "INDEX 00 00:00:00\nINDEX 01 00:00:01")]
        [InlineData(2352, "INDEX 00 00:00:00\nINDEX 01 00:00:02")]
        [InlineData(2352, "INDEX 00 00:00:00\nINDEX 01 99:59:74")]
        public void RejectsEmptyUnalignedOrExhaustedTrackAfterAValidTrack(int length, string indices)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin")
                + TemporaryDisc.Track("second.bin", number: "02", indices: indices));
            File.WriteAllBytes(disc.PathTo("first.bin"), new byte[2352]);
            File.WriteAllBytes(disc.PathTo("second.bin"), new byte[length]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains("whole sectors", error.Message);
            Assert.Contains("second.bin", error.Message);
            disc.AssertUnchanged(before);
        }

        [Theory]
        [InlineData("track.bin.")]
        [InlineData("track.bin ")]
        [InlineData("track?.bin")]
        [InlineData("folder")]
        public void RejectsInvalidRawFileNamesAndDirectoryReferences(string name)
        {
            using var disc = new TemporaryDisc();
            disc.Directory.CreateSubdirectory("folder");
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track(name));
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains(name, error.Message);
            disc.AssertUnchanged(before);
        }

        [Fact]
        public void MissingLaterTrackLeavesFirstTrackUnchangedAndReleasesItsHandle()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin")
                + TemporaryDisc.Track("missing.bin", number: "02"));
            string firstPath = disc.PathTo("first.bin");
            File.WriteAllBytes(firstPath, new byte[2352]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            Assert.Throws<FileNotFoundException>(() => GdiConverter.Convert(cue));

            using (FileStream source = File.Open(firstPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.Equal(2352, source.Length);
            disc.AssertUnchanged(before);
        }

        [Theory]
        [InlineData("disc.gdi", "INDEX 01 00:00:00")]
        [InlineData("track [gdidrop].bin", "INDEX 01 00:00:00")]
        [InlineData("track [gdidrop].bin", "INDEX 00 00:00:00\nINDEX 01 00:00:01")]
        public void NeverReplacesAnExistingTrackOrDescriptor(string existingName, string indices)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("track.bin", indices: indices));
            File.WriteAllBytes(disc.PathTo("track.bin"), new byte[4704]);
            byte[] existingBytes = new byte[7000];
            Array.Fill(existingBytes, (byte)0xA7);
            File.WriteAllBytes(disc.PathTo(existingName), existingBytes);
            Dictionary<string, byte[]> before = disc.Snapshot();

            IOException error = Assert.Throws<IOException>(() => GdiConverter.Convert(cue));

            Assert.Contains("already exists", error.Message);
            Assert.Contains(existingName, error.Message);
            disc.AssertUnchanged(before);
        }

        [Fact]
        public void RejectsCaseInsensitiveOutputCollisionAcrossDifferentInputDirectories()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("one/Track.bin")
                + TemporaryDisc.Track("two\\TRACK.bin", number: "02"));
            disc.Directory.CreateSubdirectory("one");
            disc.Directory.CreateSubdirectory("two");
            File.WriteAllBytes(disc.PathTo("one/Track.bin"), new byte[2352]);
            File.WriteAllBytes(disc.PathTo("two/TRACK.bin"), new byte[2352]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains("same output filename", error.Message);
            disc.AssertUnchanged(before);
        }

        [Fact]
        public void CannotPublishOverAnInputThatAlreadyUsesTheOutputNamingConvention()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("track.bin")
                + TemporaryDisc.Track("track [gdidrop].bin", number: "02"));
            File.WriteAllBytes(disc.PathTo("track.bin"), new byte[2352]);
            File.WriteAllBytes(disc.PathTo("track [gdidrop].bin"), new byte[4704]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            Assert.Throws<IOException>(() => GdiConverter.Convert(cue));

            disc.AssertUnchanged(before);
        }

        [Fact]
        public void RejectsTheSameInputFileEvenWhenTrackTypesProduceDifferentOutputExtensions()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("track.bin")
                + TemporaryDisc.Track("./track.bin", number: "02", mode: "AUDIO"));
            File.WriteAllBytes(disc.PathTo("track.bin"), new byte[2352]);
            Dictionary<string, byte[]> before = disc.Snapshot();

            InvalidDataException error = Assert.Throws<InvalidDataException>(() => GdiConverter.Convert(cue));

            Assert.Contains("separate input file", error.Message);
            disc.AssertUnchanged(before);
        }

        [Theory]
        [InlineData("second [gdidrop].bin")]
        [InlineData("disc.gdi")]
        public void OutputAppearingDuringStagingSurvivesAndNoOtherResultIsPublished(string name)
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin")
                + TemporaryDisc.Track("second.bin", number: "02"));
            File.WriteAllBytes(disc.PathTo("first.bin"), new byte[2352]);
            File.WriteAllBytes(disc.PathTo("second.bin"), new byte[2352]);
            Dictionary<string, byte[]> expected = disc.Snapshot();
            byte[] lateOutput = { 6, 9, 12 };
            expected.Add(name, lateOutput);

            IOException error = Assert.Throws<IOException>(() => GdiConverter.Convert(cue, (completed, total) =>
            {
                if (completed == total)
                {
                    Assert.False(File.Exists(disc.PathTo("first [gdidrop].bin")));
                    Assert.False(File.Exists(disc.PathTo("disc.gdi")));
                    File.WriteAllBytes(disc.PathTo(name), lateOutput);
                }
            }));

            Assert.Contains("already exists", error.Message);
            disc.AssertUnchanged(expected);
        }

        [Fact]
        public async Task ConcurrentConversionsPublishOneCompleteSet()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin")
                + TemporaryDisc.Track("second.bin", number: "02", mode: "AUDIO"));
            byte[] firstTrack = new byte[2352];
            byte[] secondTrack = new byte[2352];
            firstTrack[0] = 17;
            secondTrack[0] = 29;
            File.WriteAllBytes(disc.PathTo("first.bin"), firstTrack);
            File.WriteAllBytes(disc.PathTo("second.bin"), secondTrack);
            Dictionary<string, byte[]> originals = disc.Snapshot();
            using var barrier = new Barrier(2);
            CancellationToken cancellationToken = TestContext.Current.CancellationToken;

            Task<Exception> Convert() => Task.Run(() => Record.Exception(() => GdiConverter.Convert(cue, (completed, _) =>
            {
                if (completed == 0 && !barrier.SignalAndWait(TimeSpan.FromSeconds(15), cancellationToken))
                    throw new TimeoutException("Both conversions must finish planning before either stages output.");
            })), cancellationToken);

            Exception[] outcomes = await Task.WhenAll(Convert(), Convert());

            Assert.Single(outcomes, error => error == null);
            Assert.IsAssignableFrom<IOException>(Assert.Single(outcomes, error => error != null));
            Assert.Equal(new[]
            {
                "2",
                "1 0 4 2352 \"first [gdidrop].bin\" 0",
                "2 1 0 2352 \"second [gdidrop].raw\" 0"
            }, File.ReadAllLines(disc.PathTo("disc.gdi")));
            Dictionary<string, byte[]> after = disc.Snapshot();
            Assert.Equal(firstTrack, after["first [gdidrop].bin"]);
            Assert.Equal(secondTrack, after["second [gdidrop].raw"]);
            Assert.Equal(originals.Count + 3, after.Count);
            foreach (KeyValuePair<string, byte[]> original in originals)
                Assert.Equal(original.Value, after[original.Key]);
            Assert.Empty(disc.Directory.GetDirectories(".gdidrop-*"));
        }

        [Fact]
        public void FailureAfterStagingATrackRemovesTemporaryFilesAndReleasesAllInputHandles()
        {
            using var disc = new TemporaryDisc();
            FileInfo cue = disc.WriteCue(TemporaryDisc.Track("first.bin")
                + TemporaryDisc.Track("second.bin", number: "02"));
            string firstPath = disc.PathTo("first.bin");
            string secondPath = disc.PathTo("second.bin");
            File.WriteAllBytes(firstPath, new byte[2352]);
            File.WriteAllBytes(secondPath, new byte[2352]);
            Dictionary<string, byte[]> before = disc.Snapshot();
            var interrupted = new IOException("Synthetic interruption.");

            IOException error = Assert.Throws<IOException>(() => GdiConverter.Convert(cue, (completed, _) =>
            {
                if (completed == 1)
                    throw interrupted;
            }));

            Assert.Same(interrupted, error);
            using (FileStream first = File.Open(firstPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            using (FileStream second = File.Open(secondPath, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.Equal(first.Length, second.Length);
            disc.AssertUnchanged(before);
        }
    }
}
