using Microsoft.OpenApi;

namespace TheODI.NamedQuery.Formatters;

internal class OpenApiYamlFormatter : OpenApiFormatterBase
{
    internal const string MediaType = "application/openapi+yaml; version=3.2";

    protected override string SupportedMediaType => MediaType;

    protected override IOpenApiWriter CreateWriter(TextWriter writer) => new OpenApiYamlWriter(writer);
}
