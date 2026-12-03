using FluentAssertions.Collections;
using System.Text;

namespace Test;

[TestClass]
public sealed class ByteOrderMarkTests
{
    private static readonly MyWebApplication app = new();

    public required TestContext TestContext { get; set; }

    [TestMethod]
    [DataRow("endpoint2", "application/sparql-results+json")]
    [DataRow("endpoint2", "text/csv")] // ASK
    [DataRow("endpoint2", "text/tab-separated-values")] // ASK
    [DataRow("endpoint4", "application/json")] // CONSTRUCT, RDF/JSON
    [DataRow("endpoint4", "text/csv")] // CONSTRUCT
    [DataRow("endpoint4", "text/tab-separated-values")] // CONSTRUCT
    [DataRow("endpoint4", "text/turtle")] // rdflib, pyoxigraph
    [DataRow("endpoint4", "application/n-triples")] // rdflib, pyoxigraph
    [DataRow("endpoint4", "application/n-quads")] // rdflib, pyoxigraph
    [DataRow("endpoint4", "application/trig")] // rdflib, pyoxigraph
    [DataRow("endpoint4", "text/n3")] // rdflib, pyoxigraph
    [DataRow("endpoint4", "application/ld+json")] // Not framed
    [DataRow("endpoint5", "application/ld+json")] // Framed
    [DataRow("openapi.json", "application/openapi+json")]
    public async Task ResponseHasNoByteOrderMark(string path, string mediaType)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Accept.ParseAdd(mediaType);

        var response = await app.Client.SendAsync(request, TestContext.CancellationToken);
        var body = await response.Content.ReadAsByteArrayAsync(TestContext.CancellationToken);

        body.Should().LackBom();
    }
}

internal static class ByteOrderMarkAssertions
{
    [CustomAssertion]
    internal static AndConstraint<GenericCollectionAssertions<byte>> LackBom(this GenericCollectionAssertions<byte> assertions)
    {
        assertions.CurrentAssertionChain
            .ForCondition(!assertions.Subject.ToArray().AsSpan().StartsWith(Encoding.UTF8.Preamble))
            .FailWith("Expected {context:collection} not to start with a UTF-8 byte order mark.");

        return new(assertions);
    }
}
