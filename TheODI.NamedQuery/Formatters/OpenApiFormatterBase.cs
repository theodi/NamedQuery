using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.OpenApi;
using System.Text;

namespace TheODI.NamedQuery.Formatters;

internal abstract class OpenApiFormatterBase : TextOutputFormatter
{
    private readonly string format;

    protected OpenApiFormatterBase(string mediaType, string format)
    {
        this.format = format;

        SupportedMediaTypes.Add(mediaType);
        SupportedEncodings.Add(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
    }

    public override Task WriteResponseBodyAsync(OutputFormatterWriteContext context, Encoding _) =>
        ((OpenApiDocument)context.Object!).SerializeAsync(
            context.HttpContext.Response.Body,
            OpenApiSpecVersion.OpenApi3_2,
            format,
            context.HttpContext.RequestAborted);

    protected override bool CanWriteType(Type? type) => typeof(OpenApiDocument).IsAssignableFrom(type);
}
