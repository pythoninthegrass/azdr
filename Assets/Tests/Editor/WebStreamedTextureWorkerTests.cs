using System;
using System.IO;
using AzureDreamsReimagined.Editor;
using NUnit.Framework;
using UnityEditor.Build;

/// <summary>
/// StreamingAssets/HdArt/brotli-worker.js is the only decoder WebGL has for streamed HD art, so it
/// has to ship with every build. It is assembled from the two decoders that sit next to the WebGL
/// tools plus tools/webgl_hd_texture_worker.js.
/// </summary>
public sealed class WebStreamedTextureWorkerTests
{
    private string _output;

    [SetUp]
    public void SetUp() => _output = Path.Combine(Path.GetTempPath(), "ad-hd-worker-" + Guid.NewGuid().ToString("N"));

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_output)) Directory.Delete(_output, recursive: true);
    }

    [Test]
    public void WebGLBuildToolsResolvesToTheInstalledTools()
    {
        string tools = WebStreamedTextureDeduplication.WebGLBuildTools();
        Assert.That(Directory.Exists(tools), Is.True, $"not a real folder: {tools}");
        Assert.That(File.Exists(Path.Combine(tools, "UnityLoader", "Brotli.js")), Is.True);
        Assert.That(File.Exists(Path.Combine(tools, "UnityLoader", "Gzip.js")), Is.True);
    }

    [Test]
    public void BuildShipsTheDecoderWorkerWithBothDecoders()
    {
        string worker = WebStreamedTextureDeduplication.ShipDecoderWorker(_output);

        Assert.That(File.Exists(worker), Is.True);
        string source = File.ReadAllText(worker);
        Assert.That(source, Does.Contain("const requireBrotli = function require("));
        Assert.That(source, Does.Contain("const requireGzip = function require("));
        Assert.That(source, Does.Contain("self.onmessage"), "the worker logic must come from tools/webgl_hd_texture_worker.js");
        Assert.That(source, Does.Contain("0x1f && bytes[1] === 0x8b"), "the worker has to inflate the gzip blobs the packager leaves alone");
        Assert.That(new FileInfo(worker).Length, Is.GreaterThan(100_000), "both decoders are inlined");
    }

    [Test]
    public void MissingDecoderFailsTheBuildInsteadOfShippingBrokenArt()
    {
        Assert.That(() => WebStreamedTextureDeduplication.ShipDecoderWorker(_output, Path.Combine(_output, "no-tools")),
            Throws.TypeOf<BuildFailedException>());
        Assert.That(File.Exists(Path.Combine(_output, "brotli-worker.js")), Is.False);
    }
}
