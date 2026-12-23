// The fonts of the UI (GDD: Cinzel for headings, EB Garamond for text) as TextMeshPro assets, made from Art/UI/Fonts.
// A label asks for its font by role; every font has the German letters. The assets are made once and then only loaded:
// a fixed set of letters in a fixed picture, so playing the game never changes the files.
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Axiom.EditorTools
{
    public enum UiFont
    {
        Auto,       // bold = Heading, italic = Italic, else Body
        Heading,    // Cinzel Bold: titles, buttons, HUD captions
        Body,       // EB Garamond: everything that is read
        Italic,     // EB Garamond Italic
        Newspaper,  // Unifraktur: name of the Aldenmoor Herald (blackletter, never in capitals only)
        Typewriter, // Special Elite: the red stamp
        Hand,       // La Belle Aurore: chalk on the blackboard (too fine for a note that has to be read)
    }

    public static class UiFonts
    {
        private const string Folder = "Assets/_Project/Art/UI/Fonts/";
        private const string Punctuation = "–—‘’‚“”„…•";

        // Fonts look different in size at the same number, so each has its share (Garamond is small, Cinzel is wide).
        public static (TMP_FontAsset asset, float scale) Get(UiFont font) => font switch
        {
            UiFont.Heading => (Load("Cinzel-Bold", 96, 2048), 0.92f),
            UiFont.Italic => (Load("EBGaramond-Italic", 60, 1024), 1.2f),
            UiFont.Newspaper => (Load("UnifrakturMaguntia-Book", 60, 1024), 1.35f),
            UiFont.Typewriter => (Load("SpecialElite-Regular", 60, 1024), 1f),
            UiFont.Hand => (Load("LaBelleAurore", 60, 1024), 1.35f),
            _ => (Load("EBGaramond-Regular", 60, 1024), 1.2f),
        };

        public static UiFont Role(UiFont font, FontStyles style)
        {
            if (font != UiFont.Auto) return font;
            if ((style & FontStyles.Bold) != 0) return UiFont.Heading;
            return (style & FontStyles.Italic) != 0 ? UiFont.Italic : UiFont.Body;
        }

        private static TMP_FontAsset Load(string name, int size, int atlas)
        {
            string path = $"{Folder}{name} SDF.asset";
            var asset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (asset != null) return asset;

            var source = AssetDatabase.LoadAssetAtPath<Font>($"{Folder}{name}.ttf");
            asset = TMP_FontAsset.CreateFontAsset(source, size, 6, GlyphRenderMode.SDFAA, atlas, atlas);
            string letters = string.Concat(Enumerable.Range(32, 95).Concat(Enumerable.Range(160, 96)).Select(i => (char)i)
                .Where(c => !"²³¹÷".Contains(c))) + Punctuation; // not in every font, and no text uses them
            if (!asset.TryAddCharacters(letters, out string missing)) Debug.LogWarning($"[AXIOM] {name} has no letter for: {missing}");
            asset.atlasPopulationMode = AtlasPopulationMode.Static;
            AssetDatabase.CreateAsset(asset, path);
            asset.atlasTexture.name = $"{name} Atlas";
            asset.material.name = $"{name} Material";
            AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
            AssetDatabase.AddObjectToAsset(asset.material, asset);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            return asset;
        }
    }
}
