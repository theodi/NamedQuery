using System.Text;

namespace TheODI.NamedQuery.Model;

internal partial class ManifestNode
{
    private const string DefaultVersion = "0.0.0";

    public string ApiVersion => Version ?? DefaultVersion;

    public string McpServerName => Name ?? KebabCase(Title);

    internal static string KebabCase(string title)
    {
        var result = new StringBuilder(title.Length);

        foreach (var c in title.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(c))
            {
                result.Append(c);
            }
            else if (result.Length != 0 && result[^1] != '-')
            {
                result.Append('-');
            }
        }

        return result.ToString().TrimEnd('-');
    }
}
