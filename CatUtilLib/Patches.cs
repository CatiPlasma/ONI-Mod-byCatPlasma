#region

using System;
using System.Reflection;
using HarmonyLib;

#endregion

namespace CatUtilLib;

[HarmonyPatch]
public class Patches
{
    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    [HarmonyPostfix]
    public static void RegisterModLocalization()
    {
        foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
        {
            if (type.Name != "STRINGS")
                continue;
            LocalizationUtil.RegisterLocalization(type);
        }
    }

    [HarmonyPatch(typeof(Game), nameof(Game.OnDestroy))]
    [HarmonyPostfix]
    public static void ClearCachedTags() => CatTagBuilder.CachedTags.Clear();
}
