using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace CJKFix
{
    public sealed class CJKFixMod : Mod
    {
        public CJKFixMod(ModContentPack content) : base(content)
        {
            new Harmony("io.github.kyuubiran.cjkfix").PatchAll();
        }
    }

    [HarmonyPatch(typeof(Text), nameof(Text.StartOfOnGUI))]
    internal static class Text_StartOfOnGUI_Patch
    {
        private static void Postfix()
        {
            CJKFontFix.Apply();
        }
    }

    internal static class CJKFontFix
    {
        private static readonly FieldInfo FontStylesField =
            AccessTools.Field(typeof(Text), "fontStyles");

        private static readonly string[] PreferredFonts =
        {
            "PingFang SC",
            "Hiragino Sans GB",
            "Heiti SC",
            "Songti SC",
            "Arial Unicode MS"
        };

        private static readonly HashSet<Font> PatchedFonts = new HashSet<Font>();
        private static bool logged;

        internal static void Apply()
        {
            if (Application.platform != RuntimePlatform.OSXPlayer)
            {
                return;
            }

            PatchSkin(GUI.skin);
            PatchStyle(Text.CurFontStyle);

            GUIStyle[] styles = FontStylesField != null
                ? FontStylesField.GetValue(null) as GUIStyle[]
                : null;
            if (styles == null)
            {
                return;
            }

            foreach (GUIStyle style in styles)
            {
                PatchStyle(style);
            }
        }

        private static void PatchSkin(GUISkin skin)
        {
            if (skin == null)
            {
                return;
            }

            PatchFont(skin.font);
            PatchStyle(skin.box);
            PatchStyle(skin.button);
            PatchStyle(skin.toggle);
            PatchStyle(skin.label);
            PatchStyle(skin.textField);
            PatchStyle(skin.textArea);
            PatchStyle(skin.window);

            foreach (GUIStyle style in skin.customStyles ?? Array.Empty<GUIStyle>())
            {
                PatchStyle(style);
            }
        }

        private static void PatchStyle(GUIStyle style)
        {
            if (style != null)
            {
                PatchFont(style.font);
            }
        }

        private static void PatchFont(Font font)
        {
            if (font == null || PatchedFonts.Contains(font))
            {
                return;
            }

            string[] current = font.fontNames ?? Array.Empty<string>();
            string[] next = PreferredFonts.Concat(current).Distinct().ToArray();
            if (!current.SequenceEqual(next))
            {
                font.fontNames = next;
                if (!logged)
                {
                    Log.Message("[CJKFix] fontNames: " + string.Join(", ", font.fontNames));
                    logged = true;
                }
            }

            PatchedFonts.Add(font);
        }
    }
}
