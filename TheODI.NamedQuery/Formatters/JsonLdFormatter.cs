using Microsoft.AspNetCore.Mvc.Formatters;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using TheODI.NamedQuery.Model;
using VDS.RDF;
using VDS.RDF.JsonLd;
using VDS.RDF.Writing;

namespace TheODI.NamedQuery.Formatters;

internal class JsonLdFormatter : TextOutputFormatter
{
    public JsonLdFormatter()
    {
        foreach (var mime in MimeTypesHelper.JsonLd)
        {
            SupportedMediaTypes.Add(mime);
        }

        SupportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        using var streamWriter = new StreamWriter(context.HttpContext.Response.Body, selectedEncoding);

        var container = (Response)context.Object!;

        var ts = new TripleStore();
        ts.Add(container.Graph);

        if (container.Frame is JToken frame)
        {
            var jsonLdNode = new JsonLdWriter().SerializeStore(ts);
            using var writer = new JsonTextWriter(streamWriter);
            await JsonLdProcessor
                .Frame(jsonLdNode, frame, new JsonLdProcessorOptions())
                .WriteToAsync(writer);
        }
        else
        {
            new JsonLdWriter().Save(ts, streamWriter);
        }
    }

    protected override bool CanWriteType(Type? type) => typeof(Response).IsAssignableFrom(type);
}
