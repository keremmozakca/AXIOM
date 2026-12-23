// Import settings of the pictures made by Tools/make_board_and_flags.py. They are seen at a slant and from far away, so they
// get anisotropic filtering, and the blackboard keeps its full size, so that the formulas stay sharp from the last row.
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public class PropTextureImport : AssetPostprocessor
    {
        public const string Folder = "Assets/_Project/Art/Textures/Props/";

        private void OnPreprocessTexture()
        {
            string name = Path.GetFileNameWithoutExtension(assetPath);
            if (!assetPath.StartsWith(Folder) || !(name.StartsWith("blackboard") || name.StartsWith("flag_") || name.StartsWith("chalk_"))) return;
            var importer = (TextureImporter)assetImporter;
            importer.maxTextureSize = 4096;
            importer.anisoLevel = 8;
            importer.textureCompression = TextureImporterCompression.CompressedHQ;
            importer.alphaIsTransparency = name is "blackboard_glow" or "chalk_grain";
            importer.wrapMode = name == "chalk_grain" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        }
    }
}
