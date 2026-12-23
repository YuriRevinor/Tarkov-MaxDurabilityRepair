using SPTarkov.Server.Core.Models.Spt.Mod;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace MaxDurabilityRepair.Server;

public record ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.yurir.maxdurabilityrepair";
    public string Name { get; init; } = "MaxDurabilityRepair";
    public string Author { get; init; } = "local";
    public List<string>? Contributors { get; init; } = null;
    public Version Version { get; init; } = new("1.0.0");
    public Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; } = false;
    public List<string>? Incompatibilities { get; init; } = null;
    public Dictionary<string, Range>? ModDependencies { get; init; } = null;
    public string? Url { get; init; } = null;
    public string License { get; init; } = "GPL-3.0";
}
