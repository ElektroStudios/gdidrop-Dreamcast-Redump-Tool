using System;
using System.IO;
using Xunit;

namespace gdidrop.Tests
{
    [Trait("Category", "General")]
    public sealed class TrackCopyTests
    {
        [Fact]
        public void ReassemblesShortReadsWithinThePlannedRange()
        {
            byte[] data = { 30, 50, 10, 20, 40, 60, 80, 90 };
            using var input = new PartialReadStream(data, data.Length);
            using var output = new MemoryStream();

            GdiConverter.CopyTrackData(input, output, 2, data.Length, new byte[4]);

            Assert.Equal(new byte[] { 10, 20, 40, 60, 80, 90 }, output.ToArray());
        }

        [Fact]
        public void UnexpectedEndOfSourceRaisesAnErrorEvenWhenItsReportedLengthMatches()
        {
            byte[] data = { 15, 25, 30, 35, 40 };
            using var input = new PartialReadStream(data, data.Length, cutoff: 3);
            using var output = new MemoryStream();

            Assert.Throws<EndOfStreamException>(() =>
                GdiConverter.CopyTrackData(input, output, 1, data.Length, new byte[4]));

            Assert.Equal(new byte[] { 25, 30 }, output.ToArray());
        }

        [Fact]
        public void DetectsLengthChangeBeforeWritingAnyBytes()
        {
            using var input = new MemoryStream(new byte[8]);
            using var output = new MemoryStream();

            IOException error = Assert.Throws<IOException>(() =>
                GdiConverter.CopyTrackData(input, output, 0, 7, new byte[4]));

            Assert.Contains("before copying", error.Message);
            Assert.Equal(0, output.Length);
        }

        [Fact]
        public void RejectsGrowingInputWithoutCopyingBeyondThePlannedEnd()
        {
            byte[] data = { 1, 2, 3, 4, 5, 6 };
            using var input = new PartialReadStream(data, reportedLength: 4, growOnRead: true);
            using var output = new MemoryStream();

            IOException error = Assert.Throws<IOException>(() =>
                GdiConverter.CopyTrackData(input, output, 0, 4, new byte[5]));

            Assert.Contains("while copying", error.Message);
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, output.ToArray());
        }

        private sealed class PartialReadStream : MemoryStream
        {
            private readonly int reportedLength;
            private readonly int cutoff;
            private readonly bool growOnRead;
            private bool hasRead;

            internal PartialReadStream(byte[] data, int reportedLength, int cutoff = int.MaxValue, bool growOnRead = false)
                : base(data)
            {
                this.reportedLength = reportedLength;
                this.cutoff = Math.Min(cutoff, data.Length);
                this.growOnRead = growOnRead;
            }

            public override long Length => hasRead && growOnRead ? base.Length : reportedLength;

            public override int Read(byte[] buffer, int offset, int count)
            {
                hasRead = true;
                int remaining = Math.Max(0, cutoff - (int)Position);
                return base.Read(buffer, offset, Math.Min(Math.Min(count, remaining), 2));
            }
        }
    }
}
