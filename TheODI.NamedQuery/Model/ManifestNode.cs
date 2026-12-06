namespace TheODI.NamedQuery.Model;

internal partial class ManifestNode
{
    private const string DefaultVersion = "0.0.0";

    public string ApiVersion => Version ?? DefaultVersion;
}
