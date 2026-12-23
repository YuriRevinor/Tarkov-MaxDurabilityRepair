using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace MaxDurabilityRepair;

[BepInPlugin("local.maxdurabilityrepair", "MaxDurabilityRepair", "1.0.0")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger { get; private set; } = null!;

    public override void Load()
    {
        Logger = Log;
        new Harmony("local.maxdurabilityrepair").PatchAll(typeof(ContextMenuPatch));
        Log.LogInfo("MaxDurabilityRepair 已加载");
    }
}
