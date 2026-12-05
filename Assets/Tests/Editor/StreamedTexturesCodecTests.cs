using System;
using System.Reflection;
using AzureDreamsReimagined;
using NUnit.Framework;

/// <summary>
/// Container routing for StreamingAssets/HdArt blobs. Every container a .dxt5z can use has to be
/// decoded by tools/webgl_hd_texture_worker.js: managed GZipStream is a hard trap on WebGL, because
/// Unity 6 compiles DeflateStreamNative_CreateZStream down to an unreachable instruction.
/// </summary>
public sealed class StreamedTexturesCodecTests
{
    private const BindingFlags Flags = BindingFlags.Static | BindingFlags.NonPublic;

    private static bool DecodesInWorker(byte[] blob) =>
        (bool)typeof(StreamedTextures).GetMethod("DecodesInWorker", Flags).Invoke(null, new object[] { blob });

    [Test]
    public void GzipBlobDecodesInTheWorker()
    {
        var blob = new byte[24];
        blob[0] = 0x1f;
        blob[1] = 0x8b;
        blob[2] = 0x08;
        Assert.That(DecodesInWorker(blob), Is.True, "tools/webgl_hd_texture_worker.js inflates gzip");
    }

    [Test]
    public void BrotliBlobDecodesInTheWorker() =>
        Assert.That(DecodesInWorker(Marked("ADBR")), Is.True);

    [Test]
    public void DeltaBlobDecodesInTheWorker() =>
        Assert.That(DecodesInWorker(Marked("ADDX")), Is.True);

    [Test]
    public void UnmarkedBlobStaysOutOfTheWorker() =>
        Assert.That(DecodesInWorker(new byte[32]), Is.False, "an uncompressed mip chain is already raw");

    [Test]
    public void UnknownFourCcStaysOutOfTheWorker() =>
        Assert.That(DecodesInWorker(Marked("ADXZ")), Is.False);

    [Test]
    public void BlobTooShortForAnyHeaderStaysOutOfTheWorker()
    {
        Assert.That(DecodesInWorker(new byte[] { 0x1f, 0x8b }), Is.False);
        Assert.That(DecodesInWorker(Array.Empty<byte>()), Is.False);
        Assert.That(DecodesInWorker(null), Is.False);
    }

    private static byte[] Marked(string fourCc)
    {
        var blob = new byte[16];
        System.Text.Encoding.ASCII.GetBytes(fourCc).CopyTo(blob, 0);
        return blob;
    }
}
