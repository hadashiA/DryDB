using DryDB.Unity;
using NUnit.Framework;
using Unity.Collections;

namespace DryDB.Tests
{
    [TestFixture]
    public class NativeArrayBufferWriterTest
    {
        [Test]
        public void PreservesWrittenDataWhenBufferGrows()
        {
            using var writer = new NativeArrayBufferWriter<byte>(4, Allocator.Persistent);

            var first = writer.GetSpan(4);
            for (var i = 0; i < 4; i++) first[i] = (byte)(i + 1);
            writer.Advance(4);

            // Requesting more than the free capacity forces Expand().
            var second = writer.GetSpan(8);
            Assert.That(writer.Capacity, Is.GreaterThanOrEqualTo(12));
            for (var i = 0; i < 8; i++) second[i] = (byte)(i + 5);
            writer.Advance(8);

            var written = writer.WrittenSpan.ToArray();
            Assert.That(written, Is.EqualTo(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 }));
        }
    }
}
