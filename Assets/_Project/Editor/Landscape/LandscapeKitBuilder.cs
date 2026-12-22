// Imports the forest and city models (Art/Models/Landscape, from Tools/blender/build_landscape_kit.py) and builds their
// materials: leaf cards (alpha cut, two-sided, painted by Tools/make_foliage_textures.py), bark and forest floor
// (ambientCG, CC0), lit and dark windows, street lamps, the searchlight beam. Walls and roofs reuse the architecture kit.
// Place() puts a model into the scene without colliders and without static flags: nobody can walk there, the SRP
// batcher draws them cheaply and the occlusion bake stays as small as it was.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Axiom.EditorTools
{
    public static class LandscapeKitBuilder
    {
        private const string ModelFolder = "Assets/_Project/Art/Models/Landscape";
        private const string TextureFolder = "Assets/_Project/Art/Textures/Landscape";
        private const string MaterialFolder = "Assets/_Project/Art/Materials/Landscape";

        private static readonly Dictionary<string, GameObject> Models = new();
        public static Material Ground { get; private set; }

        public static void Init()
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/_Project/Art/Materials", "Landscape");
            Models.Clear();
            Ground = Textured("Ground", "Ground037", new Color(0.62f, 0.6f, 0.55f), 0.8f);
            BuildGardenFloor();
            var materials = new Dictionary<string, Material>
            {
                { "Bark", Textured("Bark", "Bark012", new Color(0.75f, 0.7f, 0.66f), 1f) },
                { "Foliage", Foliage() },
                { "FarTree", Flat("FarTree", new Color(0.15f, 0.2f, 0.125f), 0.05f) },
                { "WindowLit", Glow("WindowLit", new Color(0.5f, 0.34f, 0.16f), new Color(1f, 0.56f, 0.2f) * 1.25f) },
                { "WindowDark", Flat("WindowDark", new Color(0.02f, 0.03f, 0.06f), 0.85f) },
                { "StreetLamp", Glow("StreetLamp", new Color(1f, 0.8f, 0.5f), new Color(1f, 0.62f, 0.26f) * 2.5f) },
                { "Beam", Beam() },
                { "Rock", KitPlacer.Mat("Stone") },
            };
            foreach (string kit in new[] { "Brick", "Stone", "Plaster", "Roof", "Copper", "Metal", "Wood" }) materials[kit] = KitPlacer.Mat(kit);
            foreach (string guid in AssetDatabase.FindAssets("t:Model", new[] { ModelFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Import(path, materials);
                var model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Models[model.name] = model;
            }
            AssetDatabase.SaveAssets();
        }

        public static GameObject Place(Transform parent, string model, Vector3 position, float yaw, float scale = 1f, bool shadows = false)
        {
            if (!Models.TryGetValue(model, out GameObject source))
            {
                Debug.LogWarning($"[AXIOM] Missing landscape model {model}: run Tools/blender/build_landscape_kit.py.");
                return null;
            }
            var go = (GameObject)PrefabUtility.InstantiatePrefab(source, parent);
            go.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            go.transform.localScale = Vector3.one * scale;
            foreach (MeshRenderer renderer in go.GetComponentsInChildren<MeshRenderer>())
            {
                renderer.shadowCastingMode = shadows ? ShadowCastingMode.On : ShadowCastingMode.Off;
                renderer.lightProbeUsage = LightProbeUsage.Off;
            }
            return go;
        }

        // The forest floor for the kit's floor boxes (surface "Garden"; their UVs repeat every 2 m instead of 5 m).
        private static void BuildGardenFloor()
        {
            const string path = "Assets/_Project/Art/Materials/Architecture/M_Arch_Garden.mat";
            Material garden = EditorAssetUtils.LoadOrCreateLitMaterial(path, Color.white);
            garden.CopyPropertiesFromMaterial(Ground);
            garden.SetTextureScale("_BaseMap", Vector2.one * 0.4f);
            EditorUtility.SetDirty(garden);
        }

        // A tree or rock inside the Academy's walls: it gets a box collider for the trunk (cover, not walkable).
        public static void Planted(Transform group, string model, Vector3 position, float yaw, float scale, float trunk)
        {
            GameObject go = Place(group, model, position, yaw, scale, true);
            if (go == null) return;
            var body = new GameObject($"{model}_Trunk") { layer = LayerMask.NameToLayer("Environment") };
            body.transform.SetParent(group, false);
            body.transform.localPosition = position + Vector3.up * 1.5f;
            body.AddComponent<BoxCollider>().size = new Vector3(trunk, 3f, trunk);
            var modifier = body.AddComponent<Unity.AI.Navigation.NavMeshModifier>();
            modifier.overrideArea = true;
            modifier.area = 1; // Not Walkable
        }

        // Only reimports when something changed, so running the step again is quick.
        private static void Import(string path, Dictionary<string, Material> materials)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            bool changed = importer.importAnimation || importer.importCameras || importer.importLights || !importer.bakeAxisConversion;
            importer.importAnimation = importer.importCameras = importer.importLights = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.bakeAxisConversion = true;
            var map = importer.GetExternalObjectMap();
            foreach (var (slot, material) in materials)
            {
                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), slot);
                if (map.TryGetValue(id, out Object current) && current == material) continue;
                importer.AddRemap(id, material);
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }

        private static Material Load(string name)
        {
            string path = $"{MaterialFolder}/M_Land_{name}.mat";
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial(path, Color.white);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Flat(string name, Color colour, float smoothness)
        {
            Material material = Load(name);
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Smoothness", smoothness);
            return material;
        }

        private static Material Glow(string name, Color colour, Color emission)
        {
            Material material = Flat(name, colour, 0.4f);
            material.SetColor("_EmissionColor", emission);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive; // keeps the keyword alive
            return material;
        }

        // Same three maps as the architecture kit (Tools/prepare_pbr_textures.py).
        private static Material Textured(string name, string set, Color tint, float bump)
        {
            string folder = $"{TextureFolder}/{set}/{set}";
            Material material = Flat(name, tint, 0.6f);
            material.SetTexture("_BaseMap", Texture($"{folder}_BaseColor.jpg", false, true));
            material.SetTexture("_BumpMap", Texture($"{folder}_Normal.jpg", true, false));
            material.SetFloat("_BumpScale", bump);
            material.EnableKeyword("_NORMALMAP");
            Texture2D mask = Texture($"{folder}_Mask.png", false, false);
            material.SetTexture("_MetallicGlossMap", mask);
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            material.SetTexture("_OcclusionMap", mask);
            material.EnableKeyword("_OCCLUSIONMAP");
            return material;
        }

        private static Material Foliage()
        {
            string path = $"{TextureFolder}/foliage_atlas.png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (!importer.alphaIsTransparency || !importer.mipMapsPreserveCoverage)
            {
                importer.alphaIsTransparency = true;
                importer.mipMapsPreserveCoverage = true; // far leaves would thin out to nothing
                importer.alphaTestReferenceValue = 0.4f;
                importer.SaveAndReimport();
            }
            Material material = Flat("Foliage", new Color(1.25f, 1.35f, 1.15f), 0.1f);
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(path));
            material.SetFloat("_AlphaClip", 1f);
            material.SetFloat("_Cutoff", 0.4f);
            material.EnableKeyword("_ALPHATEST_ON");
            material.SetFloat("_Cull", (float)CullMode.Off);
            material.SetOverrideTag("RenderType", "TransparentCutout");
            material.renderQueue = (int)RenderQueue.AlphaTest;
            return material;
        }

        private static Material Beam()
        {
            Material material = VfxAssets.Mat("M_VFX_SkyBeam", AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureFolder}/sky_beam.png"), true);
            material.SetColor("_BaseColor", new Color(0.62f, 0.72f, 1f, 0.3f));
            material.SetFloat("_Cull", (float)CullMode.Off);
            return material;
        }

        private static Texture2D Texture(string path, bool normal, bool sRGB)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            TextureImporterType type = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != type || importer.sRGBTexture != sRGB || importer.anisoLevel != 4)
            {
                importer.textureType = type;
                importer.sRGBTexture = sRGB;
                importer.anisoLevel = 4;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
