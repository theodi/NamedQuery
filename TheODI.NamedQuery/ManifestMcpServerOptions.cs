using Microsoft.Extensions.Options;
using ModelContextProtocol.Server;
using System.Reflection;

namespace TheODI.NamedQuery;

/// <summary>Describes the MCP server with the manifest: its name and its description as server instructions.</summary>
/// <remarks>The version is that of the host application, as the MCP SDK does by default.</remarks>
internal sealed class ManifestMcpServerOptions(Resources resources) : IConfigureOptions<McpServerOptions>
{
    public void Configure(McpServerOptions options)
    {
        var manifest = resources.Manifest.Node;

        options.ServerInfo = new()
        {
            Name = manifest.Name,
            Version = (Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly()).GetName().Version?.ToString() ?? "1.0.0",
        };
        options.ServerInstructions = manifest.Description;
    }
}
