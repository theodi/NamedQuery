using Microsoft.Extensions.DependencyInjection;
using TheODI.NamedQuery;
using TheODI.NamedQuery.Model;
using VDS.RDF;
using VDS.RDF.Parsing;

namespace Test;

[TestClass]
public sealed class ManifestTests
{
    private static readonly Resources resources = new MyWebApplication().Services.GetRequiredService<Resources>();

    [TestMethod]
    public void EnumeratesEndpoints()
    {
        resources.Manifest.Node.Endpoint.Select(endpoint => endpoint.Path).Should().BeEquivalentTo("endpoint1", "endpoint2", "endpoint3/something", "endpoint4", "endpoint5", "endpoint6");
    }

    [TestMethod]
    public void ReadsTitle()
    {
        resources.Manifest.Node.Title.Should().Be("Test endpoints");
    }

    [TestMethod]
    [DataRow("endpoint1", false)]
    [DataRow("endpoint2", true)]
    public void ReadsMcpFlagDefaultingToTrue(string path, bool expected)
    {
        resources.Manifest[path]!.IsMcpTool.Should().Be(expected);
    }

    [TestMethod]
    public void ReadsVersion()
    {
        resources.Manifest.Node.ApiVersion.Should().Be("1.2.3");
    }

    [TestMethod]
    public void VersionDefaultsTo000()
    {
        var graph = new Graph();
        graph.LoadFromString("""
            PREFIX : <http://example.org/namedquery/>
            [ :title "unversioned" ; :endpoint [ :path "e" ; :sparql "./e.sparql" ] ] .
            """, new TurtleParser());

        Manifest.Wrap(graph).Node.ApiVersion.Should().Be("0.0.0");
    }

    [TestMethod]
    public void ReadsParameters()
    {
        resources.Manifest["endpoint6"]!.Parameters.Should().ContainSingle().Which.Should().Match<Parameter>(parameter =>
            parameter.Name == "value" &&
            parameter.Datatype == new Uri("http://www.w3.org/2001/XMLSchema#string"));
    }

    [TestMethod]
    public void ReadsEndpointDocumentation()
    {
        resources.Manifest["endpoint6"]!.Should().Match<Endpoint>(endpoint =>
            endpoint.Name == "Triples by object" &&
            endpoint.Description == "Selects triples whose object is the supplied value.");
    }

    [TestMethod]
    public void ReadsParameterDocumentation()
    {
        resources.Manifest["endpoint6"]!.Parameters.Should().ContainSingle().Which.Should().Match<Parameter>(parameter =>
            parameter.Description == "Literal object to match." &&
            parameter.Example == "example");
    }

    [TestMethod]
    public void EndpointWithoutParametersHasNone()
    {
        resources.Manifest["endpoint1"]!.Parameters.Should().BeEmpty();
    }

    [TestMethod]
    public void FindsEndpointByPath()
    {
        resources.Manifest["endpoint1"].Should().NotBeNull().And.Subject.As<Endpoint>().Path.Should().Be("endpoint1");
    }

    [TestMethod]
    public void UnknownPathIsNull()
    {
        resources.Manifest["unknown"].Should().BeNull();
    }

    [TestMethod]
    public void ResolvesSparqlResourceName()
    {
        resources.Manifest["endpoint1"]!.SparqlResourceName.Should().Be("endpoint1.sparql");
    }

    [TestMethod]
    public void ReadsQuery()
    {
        resources.Query(resources.Manifest["endpoint2"]!).Should().StartWith("# LocalDevelopmentEndpointDefinitions/endpoint2.sparql").And.EndWith("ASK {}");
    }
}
