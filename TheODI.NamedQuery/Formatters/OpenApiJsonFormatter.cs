using Microsoft.OpenApi;

namespace TheODI.NamedQuery.Formatters;

internal class OpenApiJsonFormatter : OpenApiFormatterBase
{
    internal const string MediaType = "application/openapi+json; version=3.2";

    protected override string SupportedMediaType => MediaType;

    protected override IOpenApiWriter CreateWriter(TextWriter writer) => new OpenApiJsonWriter(writer);
}
