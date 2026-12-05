#region

using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using PeterHan.PLib.UI;
using UnityEngine;

#endregion

namespace CatUtilLib;

public static class CatUIUtils
{
    public static GameObject MakeContainer(string name, GameObject parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent.transform, false);
        return go;
    }

    public static void BuildMaterialSelectorUI(
        string name,
        GameObject parent,
        Tag tag,
        float mass,
        Action<Tag> onSelected,
        int perRow = 5
    )
    {
        List<Tag> validMaterials = MaterialSelector.GetValidMaterials(tag);
        PPanel materialGrid = new($"Grid{name}")
        {
            Direction = PanelDirection.Vertical,
            Spacing = 2,
        };

        for (int i = 0; i < validMaterials.Count / perRow + 1; i++)
        {
            PPanel row = new($"Row{i}") { Direction = PanelDirection.Horizontal, Spacing = 2 };
            foreach (Tag material in validMaterials.Skip(perRow * i).Take(perRow))
            {
                float availableKG = ClusterManager.Instance.activeWorld.worldInventory.GetAmount(
                    material,
                    true
                );
                Tuple<Sprite, Color> materialSprite = Def.GetUISprite(material);
                row.AddChild(
                    new PButton($"Material{material.Name}")
                    {
                        Text = material.ProperName(),
                        Sprite = materialSprite.first,
                        SpriteTint =
                            availableKG >= mass ? materialSprite.second : new(1f, 1f, 1f, 0.4f),
                        TextStyle = PUITuning.Fonts.UIDarkStyle,
                        ToolTip =
                            $"{material.ProperName()}  {GameUtil.GetFormattedMass(availableKG)}",
                        OnClick = _ => onSelected(material),
                        SpriteSize = new Vector2(16f, 16f),
                    }
                );
            }

            materialGrid.AddChild(row);
        }

        new PScrollPane
        {
            Child = materialGrid,
            ScrollVertical = true,
            FlexSize = new Vector2(1f, 1f),
        }.AddTo(parent);
    }

    public static void Clear1Px(GameObject go)
    {
        BoxLayoutGroup blg = go.GetComponent<BoxLayoutGroup>();
        if (blg == null)
            return;
        blg.Params.Margin = new(0, 0, 0, blg.Params.Margin.bottom);
        PUIUtils.ForceLayoutRebuild(go);
    }

    public static GameObject? GetMaterialSelectorTemplate() =>
        DetailsScreen
            .Instance?.GetTabOfType(DetailsScreen.SidescreenTabTypes.Material)
            .bodyInstance?.GetComponentInChildren<MaterialSelectionPanel>(true)
            ?.MaterialSelectorTemplate;

    public static GameObject? GetHeaderPrefab() =>
        Traverse
            .Create(PlanScreen.Instance)
            .Field("subgroupPrefab")
            .GetValue<GameObject>()
            ?.transform.Find("Header")
            ?.gameObject;

    public static GameObject? GetTabTitleBar() =>
        DetailsScreen
            .Instance?.GetTabOfType(DetailsScreen.SidescreenTabTypes.Config)
            ?.bodyInstance?.GetComponent<HierarchyReferences>()
            .GetReference("Title")
            .gameObject;

    public static GameObject? GetRebuildStyleButton() =>
        (
            DetailsScreen
                .Instance?.GetTabOfType(DetailsScreen.SidescreenTabTypes.Material)
                ?.bodyInstance?.GetComponentInChildren<DetailsScreenMaterialPanel>(true)
                is { } target
                ? AccessTools
                    .Field(typeof(DetailsScreenMaterialPanel), "orderChangeMaterialButton")
                    ?.GetValue(target) as KButton
                : null
        )?.gameObject;
}
