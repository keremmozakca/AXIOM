// Import settings of the UI pictures (Art/UI/Sprites, Icons and Backdrop): sprites without mipmaps, with the borders for 9-slicing,
// so that a frame or a button keeps its corners at every size. The brass parts are rendered by Tools/blender/render_ui_kit.py,
// the flat ones by Tools/make_ui_textures.py; both list what each picture is for.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public class UiSpriteImport : AssetPostprocessor
    {
        private const string Folder = "Assets/_Project/Art/UI/";

        private static readonly Dictionary<string, float> Borders = new()
        {
            ["UI_Frame"] = 44f, ["UI_Slot"] = 26f, ["UI_Bar"] = 22f, ["UI_LeafFrame"] = 183f, ["UI_Stamp"] = 24f, ["UI_Paper"] = 48f,
            ["UI_Button_Normal"] = 34f, ["UI_Button_Selected"] = 34f, ["UI_Button_Pressed"] = 34f, ["UI_Button_Disabled"] = 34f,
        };

        // Raise it when the settings below change: Unity then imports the pictures again.
        public override uint GetVersion() => 2;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder)) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.CompressedHQ; // no bands in the night sky and the metal
            importer.wrapMode = assetPath.Contains("UI_Fog") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (Borders.TryGetValue(Path.GetFileNameWithoutExtension(assetPath), out float border)) importer.spriteBorder = Vector4.one * border;
        }
    }
}
