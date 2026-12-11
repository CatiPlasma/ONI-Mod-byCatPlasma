#region

using System;
using TMPro;
using UnityEngine;

#endregion

namespace CatUtilLib;

public static class CatAnimUtils
{
    public static void TintParts(
        KBatchedAnimController controller,
        Element element,
        params ReadOnlySpan<string> partNames
    )
    {
        if (element?.substance == null)
            return;

        Color.RGBToHSV(element.substance.colour, out float h, out float s, out float v);
        s = Mathf.Clamp01(s * 2.5f);
        v = Mathf.Lerp(0.4f, 0.95f, element.hardness / 255f);

        Color c = Color.HSVToRGB(h, s, v);
        c.a = 1f;
        c = Color.Lerp(c, Color.white, 0.15f);

        foreach (string partName in partNames)
        {
            foreach (string name in partName.Split('&'))
            {
                controller.SetSymbolVisiblity(name, true);
                controller.SetSymbolTint(name, c);
                controller.SetSymbolVisiblity($"fg_{name}", true);
                controller.SetSymbolTint($"fg_{name}", c);
            }
        }
    }

    public static void TintParts(
        KBatchedAnimController controller,
        Tag tag,
        params ReadOnlySpan<string> partNames
    )
    {
        if (tag.IsValid)
            TintParts(controller, ElementLoader.FindElementByTag(tag), partNames);
    }

    public static void TintPartsTransparent(
        KBatchedAnimController controller,
        params ReadOnlySpan<string> partNames
    )
    {
        foreach (string partName in partNames)
        {
            foreach (string name in partName.Split('&'))
            {
                controller.SetSymbolVisiblity(name, false);
                controller.SetSymbolVisiblity($"fg_{name}", false);
            }
        }
    }

    public class CatTMPSpriteBuilder : TMP_Sprite
    {
        public CatTMPSpriteBuilder SetName(string name)
        {
            this.name = name;
            hashCode = TMP_TextUtilities.GetSimpleHashCode(name);
            return this;
        }

        public CatTMPSpriteBuilder SetSprite(Sprite sprite)
        {
            this.sprite = sprite;
            return this;
        }

        public CatTMPSpriteBuilder SetId(TMP_SpriteAsset targetSpriteAsset)
        {
            id = targetSpriteAsset.spriteInfoList.Count;
            return this;
        }

        public CatTMPSpriteBuilder SetXY(float x, float y)
        {
            this.x = x;
            this.y = y;
            return this;
        }

        public CatTMPSpriteBuilder SetXY()
        {
            return SetXY(sprite?.rect.x ?? 0.5f, sprite?.rect.y ?? 0.5f);
        }

        public CatTMPSpriteBuilder SetWH(float w, float h)
        {
            width = w;
            height = h;
            xAdvance = w;
            return this;
        }

        public CatTMPSpriteBuilder SetWH()
        {
            return SetWH(sprite?.rect.width ?? 1, sprite?.rect.height ?? 1);
        }

        public CatTMPSpriteBuilder SetPivot(Vector2 pivot)
        {
            this.pivot = pivot;
            return this;
        }

        public CatTMPSpriteBuilder SetPivot()
        {
            return SetPivot(sprite?.pivot ?? default);
        }

        public CatTMPSpriteBuilder SetScale(float scale = 1f)
        {
            this.scale = scale;
            return this;
        }

        public TMP_Sprite ToSprite()
        {
            return this;
        }
    }
}
