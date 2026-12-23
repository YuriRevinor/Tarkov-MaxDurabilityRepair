using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace MaxDurabilityRepair;

[BepInPlugin("com.yurir.maxdurabilityrepair", "MaxDurabilityRepair", "1.0.0")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger { get; private set; } = null!;

    internal static ConfigEntry<bool> ShowConfirmation { get; private set; } = null!;

    public override void Load()
    {
        Logger = Log;
        ShowConfirmation = Config.Bind("General", "ShowConfirmation", false,
            "Ask for confirmation before repairing. When off, clicking the option pays and repairs immediately.");
        var harmony = new Harmony("com.yurir.maxdurabilityrepair");
        harmony.PatchAll(typeof(ContextMenuPatch));
        try
        {
            harmony.PatchAll(typeof(MenuButton));
        }
        catch (Exception e)
        {
            // 不影响修复功能，选项留在菜单末尾
            Log.LogWarning($"无法调整菜单选项位置：{e}");
        }

        Log.LogInfo("MaxDurabilityRepair 已加载");
    }
}
