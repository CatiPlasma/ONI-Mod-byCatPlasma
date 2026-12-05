#region

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using KMod;
using UnityEngine;

#endregion

namespace CatUtilLib;

public static class CatUtils
{
    public static bool IsModLoaded(string modId)
    {
        return Global.Instance.modManager.mods.Any(mod => mod.staticID == modId && mod.IsActive());
    }

    public static bool HasBiome(GameObject go, string biomeId)
    {
        foreach (string biome in go.GetMyWorld().Biomes)
        {
            if (biomeId == biome)
                return true;
        }

        return false;
    }

    public static bool HasWorldTrait(GameObject go, string traitId)
    {
        WorldContainer world = go.GetMyWorld();
        if (world == null)
            return false;
        return world.WorldTraitIds.Contains(traitId);
    }

    private static bool GetDebugState()
    {
        Type? type = Asm.GetTypes().FirstOrDefault(t => typeof(UserMod2).IsAssignableFrom(t));
        if (type == null)
            return false;
        const BindingFlags flags = BindingFlags.Static | BindingFlags.Public;
        FieldInfo? field = type.GetField("IsDebug", flags);
        if (field == null || field.FieldType != typeof(bool))
            return false;
        return (bool)field.GetValue(null);
    }

    private static readonly Assembly Asm = Assembly.GetExecutingAssembly();
    internal static readonly bool IsDebug = GetDebugState();
    public static readonly string ModName = Assembly.GetExecutingAssembly().GetName().Name[..^8];
}

public class CatTagBuilder(string id)
{
    private string name = "";
    private readonly List<Tag> include = new();
    private readonly List<Tag> exclude = new();

    public static readonly Dictionary<Tag, TagSet> CachedTags = new();

    public CatTagBuilder SetName(string newName)
    {
        name = newName;
        return this;
    }

    public CatTagBuilder Include(params ReadOnlySpan<Tag> tags)
    {
        foreach (Tag tag in tags)
            include.Add(tag);
        return this;
    }

    public CatTagBuilder Include(params ReadOnlySpan<string> tags)
    {
        foreach (Tag tag in tags)
            include.Add(tag);
        return this;
    }

    public CatTagBuilder Exclude(params ReadOnlySpan<Tag> tags)
    {
        foreach (Tag tag in tags)
            exclude.Add(tag);
        return this;
    }

    public CatTagBuilder Exclude(params ReadOnlySpan<string> tags)
    {
        foreach (Tag tag in tags)
            exclude.Add(tag);
        return this;
    }

    public Tag ToTag(bool addToElement = false)
    {
        Tag finalTag;
        HashSet<Tag> valid = new();
        if (exclude.Count == 0)
        {
            finalTag = TagManager.Create($"{CatUtils.ModName}_{id}", name);
            foreach (Tag tag in include)
            {
                if (CachedTags.TryGetValue(tag, out TagSet tagSet))
                {
                    valid.UnionWith(tagSet);
                    continue;
                }

                CachedTags[tag] = BuildCache(tag);
                valid.UnionWith(CachedTags.GetValueSafe(tag));
            }
            goto AddToElement;
        }

        foreach (Tag tag in include)
        {
            if (CachedTags.TryGetValue(tag, out TagSet tagSet))
            {
                valid.UnionWith(tagSet);
                continue;
            }
            CachedTags[tag] = BuildCache(tag);
            valid.UnionWith(CachedTags.GetValueSafe(tag));
        }
        foreach (Tag tag in exclude)
        {
            if (CachedTags.TryGetValue(tag, out TagSet tagSet))
            {
                valid.RemoveWhere(t => tagSet.Contains(t));
                continue;
            }
            CachedTags[tag] = BuildCache(tag);
            valid.RemoveWhere(t => CachedTags.GetValueSafe(tag).Contains(t));
        }

        finalTag = TagManager.Create($"{CatUtils.ModName}_{id}", name);

        AddToElement:
        if (!addToElement)
            return finalTag;

        foreach (Tag tag in valid)
        {
            ref Tag[] elementTag = ref ElementLoader.FindElementByTag(tag).oreTags;
            HashSet<Tag> elementTagHash = [.. elementTag, finalTag];
            elementTag = [.. elementTagHash.Order()];
        }

        return finalTag;
    }

    private static TagSet BuildCache(Tag tag)
    {
        TagSet set = new();

        set.Union(
            new(
                ElementLoader
                    .elements.Where(e =>
                        e.IsSolid && !e.disabled && (e.tag == tag || e.HasTag(tag))
                    )
                    .Select(e => e.tag)
                    .ToArray()
            )
        );
        set.Union(
            new(
                GameTags
                    .MaterialBuildingElements.Where(t => t == tag)
                    .SelectMany(Assets.GetPrefabsWithTag)
                    .Select(go => go.GetComponent<KPrefabID>())
                    .Where(prefab => prefab != null)
                    .Select(prefab => prefab.PrefabTag)
                    .ToArray()
            )
        );

        return set;
    }
}
