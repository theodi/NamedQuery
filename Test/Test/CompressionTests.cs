using System.IO.Compression;
using VDS.RDF;

namespace Test;

[TestClass]
public sealed class CompressionTests
{
    private static readonly MyWebApplication app = new();

    public static IEnumerable<object[]> Responses =>
    [
        .. MediaTypes("endpoint2", definition => definition.CanWriteSparqlResults),
        .. MediaTypes("endpoint4", definition => definition.CanWriteRdf || definition.CanWriteRdfDatasets),
        ["endpoint5", "application/ld+json"], // Framed
    ];

    public required TestContext TestContext { get; set; }

    [TestMethod]
    [DynamicData(nameof(Responses))]
    public async Task CompressesEveryFormat(string path, string mediaType)
    {
        foreach (var encoding in new[] { "br", "gzip" })
        {
            var response = await Get(path, mediaType, encoding);

            response.Should().Be200Ok();
            response.Content.Headers.ContentEncoding.Should().Equal(encoding);
            response.Headers.Vary.Should().Contain("Accept-Encoding");

            await using var body = await response.Content.ReadAsStreamAsync(TestContext.CancellationToken);
            await using Stream decompressed = encoding == "br"
                ? new BrotliStream(body, CompressionMode.Decompress)
                : new GZipStream(body, CompressionMode.Decompress);
            using var reader = new StreamReader(decompressed);

            (await reader.ReadToEndAsync(TestContext.CancellationToken)).Should().NotBeEmpty();
        }
    }

    [TestMethod]
    public async Task DoesNotCompressUnlessAccepted()
    {
        var response = await Get("endpoint4", "text/turtle");

        response.Should().Be200Ok();
        response.Content.Headers.ContentEncoding.Should().BeEmpty();
    }

    private static IEnumerable<object[]> MediaTypes(string path, Func<MimeTypeDefinition, bool> canWrite) =>
        MimeTypesHelper.Definitions.Where(canWrite).Select(definition => definition.CanonicalMimeType).Distinct().Select(mediaType => new object[] { path, mediaType });

    private async Task<HttpResponseMessage> Get(string path, string mediaType, string? encoding = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Accept.ParseAdd(mediaType);
        if (encoding is not null)
        {
            request.Headers.AcceptEncoding.ParseAdd(encoding);
        }

        return await app.Client.SendAsync(request, TestContext.CancellationToken);
    }
}
