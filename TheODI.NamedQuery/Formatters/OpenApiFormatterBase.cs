using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.OpenApi;
using System.Text;

namespace TheODI.NamedQuery.Formatters;

internal abstract class OpenApiFormatterBase : TextOutputFormatter
{
    protected OpenApiFormatterBase()
    {
        SupportedMediaTypes.Add(SupportedMediaType);
        SupportedEncodings.Add(Encoding.UTF8);
    }

    protected abstract string SupportedMediaType { get; }

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding selectedEncoding)
    {
        await using var textWriter = context.WriterFactory(context.HttpContext.Response.Body, selectedEncoding);

        await ((OpenApiDocument)context.Object!).SerializeAsync(
            CreateWriter(textWriter),
            OpenApiSpecVersion.OpenApi3_2,
            context.HttpContext.RequestAborted);
    }

    protected abstract IOpenApiWriter CreateWriter(TextWriter writer);

    protected override bool CanWriteType(Type? type) => typeof(OpenApiDocument).IsAssignableFrom(type);
}
