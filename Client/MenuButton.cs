using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace MaxDurabilityRepair;

/// <summary>
/// 菜单按钮的图标与位置。游戏总把动态选项排在菜单末尾，因此在按钮创建后移到“修理”之后。
/// 游戏每次创建按钮时都会重新排到末尾，移动不影响下次打开的菜单。
/// </summary>
[HarmonyPatch]
internal static class MenuButton
{
    public const string Id = "MaxDurabilityRepair";

    private static Sprite? _icon;
    private static Transform? _repair;
    private static Transform? _insure;
    private static Transform? _last;

    public static Sprite? Icon
    {
        get
        {
            if (_icon == null)
            {
                try
                {
                    _icon = LoadIcon();
                }
                catch (Exception e)
                {
                    Plugin.Logger.LogWarning($"加载菜单图标失败：{e}");
                }
            }

            return _icon;
        }
    }

    /// <summary>打开菜单前调用，避免使用上一个菜单的按钮。</summary>
    public static void Reset() => _repair = _insure = _last = null;

    [HarmonyPatch(typeof(InteractionButtonsContainer), nameof(InteractionButtonsContainer.CreateContextButton),
        typeof(string), typeof(string), typeof(SimpleContextMenuButton), typeof(RectTransform), typeof(Sprite),
        typeof(Il2CppSystem.Action), typeof(Il2CppSystem.Action), typeof(bool), typeof(bool))]
    [HarmonyPostfix]
    private static void AfterCreate(string key, SimpleContextMenuButton __result)
    {
        if (__result == null)
        {
            return;
        }

        _last = __result.transform;
        if (key == nameof(EItemInfoButton.Repair))
        {
            _repair = _last;
        }
        else if (key == nameof(EItemInfoButton.Insure))
        {
            _insure = _last;
        }
    }

    [HarmonyPatch(typeof(InteractionButtonsContainer), nameof(InteractionButtonsContainer.CreateDynamicContextButton))]
    [HarmonyPostfix]
    private static void AfterCreateDynamic(DynamicContextInteraction interaction)
    {
        if (interaction?.Id != Id || _last == null)
        {
            return;
        }

        try
        {
            if (_last.GetComponent<ContextMenuButton>() is { } button && button._icon != null)
            {
                button._icon.preserveAspect = true;
            }

            // 近战武器等物品没有“修理”选项，改为放在“投保”之前。两者都没有时留在末尾
            if (IsSibling(_repair))
            {
                _last.SetSiblingIndex(_repair!.GetSiblingIndex() + 1);
            }
            else if (IsSibling(_insure))
            {
                _last.SetSiblingIndex(_insure!.GetSiblingIndex());
            }
        }
        catch (Exception e)
        {
            Plugin.Logger.LogWarning($"调整菜单选项位置失败：{e}");
        }
        finally
        {
            Reset();
        }
    }

    private static bool IsSibling(Transform? other) => other != null && other.parent == _last!.parent;

    private static Sprite LoadIcon()
    {
        using var stream = typeof(MenuButton).Assembly.GetManifestResourceStream("menu-icon.png")!;
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);

        // 切换场景时游戏会卸载未引用的资源，HideAndDontSave 使图标保留
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            hideFlags = HideFlags.HideAndDontSave,
        };
        if (!ImageConversion.LoadImage(texture, new Il2CppStructArray<byte>(buffer.ToArray())))
        {
            throw new InvalidDataException("menu-icon.png 无法解码");
        }

        var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }
}
