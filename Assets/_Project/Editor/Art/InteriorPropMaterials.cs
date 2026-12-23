// Materials of the interior props (REDESIGN_PLAN §6, Tools/blender/build_interior_props.py) that the plain colour
// table in PropKit cannot describe: glowing ones (gas lamp glass, flames, embers, radium), see-through glass and the
// painted pictures (atlas with portraits, wall map, banner, papers, carpet: Tools/make_interior_atlas.py; the lecture
// blackboard: Tools/make_board_and_flags.py).
// PropKit maps them onto the FBX files by name. Built once per editor session, then reused.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class InteriorPropMaterials
    {
        private const string Folder = "Assets/_Project/Art/Materials/Props";
        private const string AtlasPath = "Assets/_Project/Art/Textures/Props/interior_atlas.png";

        private static Dictionary<string, Material> cache;

        public static IReadOnlyDictionary<string, Material> All()
        {
            if (cache != null && cache["M_PROP_Atlas"] != null) return cache;
            cache = new Dictionary<string, Material>
            {
                { "M_PROP_LampGlass", Glowing("LampGlass", new Color(1f, 0.86f, 0.62f), new Color(1f, 0.6f, 0.24f) * 1.5f) },
                { "M_PROP_Flame", Glowing("Flame", new Color(1f, 0.6f, 0.25f), new Color(1f, 0.42f, 0.1f) * 2.2f) },
                { "M_PROP_Ember", Glowing("Ember", new Color(0.35f, 0.08f, 0.03f), new Color(1f, 0.22f, 0.04f) * 2.5f) },
                { "M_PROP_Radium", Glowing("Radium", new Color(0.45f, 0.9f, 0.55f), new Color(0.25f, 1f, 0.42f) * 1.3f) },
                { "M_PROP_Tesla", Glowing("Tesla", new Color(0.55f, 0.8f, 1f), new Color(0.3f, 0.6f, 1f) * 2.6f) },
                { "M_PROP_ClearGlass", ClearGlass() },
                { "M_PROP_Atlas", Painted("Atlas", AtlasPath) },
                { "M_PROP_Blackboard", Painted("Blackboard", PropTextureImport.Folder + "blackboard.png") },
            };
            AssetDatabase.SaveAssets();
            return cache;
        }

        private static Material Glowing(string name, Color colour, Color emission)
        {
            Material material = Load(name, colour, 0.5f);
            material.SetColor("_EmissionColor", emission);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; // keeps the keyword alive
            return material;
        }

        private static Material ClearGlass()
        {
            Material material = Load("ClearGlass", new Color(0.8f, 0.92f, 0.95f, 0.13f), 0.95f);
            MakeTransparent(material);
            return material;
        }

        // The switches the material inspector sets for Surface Type = Transparent, alpha blended, no shadow.
        public static void MakeTransparent(Material material)
        {
            material.SetFloat("_Surface", 1f);
            material.SetFloat("_Blend", 0f);
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            material.SetShaderPassEnabled("ShadowCaster", false);
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        private static Material Painted(string name, string picture)
        {
            Material material = Load(name, Color.white, 0.2f);
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(picture));
            return material;
        }

        private static Material Load(string name, Color colour, float smoothness)
        {
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial($"{Folder}/M_PROP_{name}.mat", colour);
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
