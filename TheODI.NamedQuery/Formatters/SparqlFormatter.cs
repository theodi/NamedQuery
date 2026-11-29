using Microsoft.AspNetCore.Mvc.Formatters;
using System.Text;
using VDS.RDF;
using VDS.RDF.Query;

namespace TheODI.NamedQuery.Formatters;

internal class SparqlFormatter : TextOutputFormatter
{
    public SparqlFormatter()
    {
        foreach (var mime in MediaTypes)
        {
            SupportedMediaTypes.Add(mime);
        }

        SupportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    internal static IEnumerable<string> MediaTypes => MimeTypesHelper.Definitions
        .Where(static definition => definition.CanWriteSparqlResults)
        .Select(static definition => definition.CanonicalMimeType)
        .Distinct();

    public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        var writer = MimeTypesHelper
            .GetDefinitions([context.ContentType.ToString(), .. MimeTypesHelper.SparqlResults])
            .Where(static definition => definition.CanWriteSparqlResults)
            .Select(static definition => definition.GetSparqlResultsWriter())
            .First();

        var results = (SparqlResultSet)context.Object!;
        using var streamWriter = new StreamWriter(context.HttpContext.Response.Body, selectedEncoding);
        writer.Save(results, streamWriter);
        return Task.CompletedTask;
    }

    protected override bool CanWriteType(Type? type) => typeof(SparqlResultSet).IsAssignableFrom(type);
}
