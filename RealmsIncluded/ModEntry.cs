#region

using System.Collections.Generic;
using HarmonyLib;
using KMod;

#endregion

namespace RealmsIncluded;

public class ModEntry : UserMod2
{
    public override void OnLoad(Harmony harmony)
    {
        base.OnLoad(harmony);
    }

    public override void OnAllModsLoaded(Harmony harmony, IReadOnlyList<Mod> mods) { }

    public static readonly bool IsDebug = true;
    public static readonly string ModId = "Realm";
}
