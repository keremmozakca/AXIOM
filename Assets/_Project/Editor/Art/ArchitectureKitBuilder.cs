// Turns the gothic architecture kit (FBX files from Tools/blender/build_architecture_kit.py) into prefabs.
//   1. Texture import: colour maps sRGB, normal maps as Normal Map, masks linear (see Tools/prepare_pbr_textures.py).
//   2. URP Lit materials, one per surface (stone, plaster, planks, parquet, marble, cobble, roof, wood, glass),
//      tiled to the texture's real size (the kit's UVs repeat every 2 m).
//   3. FBX import: lightmap UVs, no animation, the Blender material slots remapped to those materials.
//   4. Prefabs in Prefabs/Architecture: Environment layer, static (lightmaps, occlusion, batching), mesh colliders
//      (the stairs use their hidden COL_ ramp instead, so walking up is smooth), window panes (GLASS_ children)
//      on "Ignore Raycast" with an invisible box: they block the player but not guard vision, light or the
//      NavMesh, and cast no shadow. Plus material variants
//      (plaster walls, parquet / marble / cobble floors, stone stairs).
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class ArchitectureKitBuilder
    {
        public const string PrefabFolder = "Assets/_Project/Prefabs/Architecture";
        internal const string ModelFolder = "Assets/_Project/Art/Models/Architecture";
        private const string TextureFolder = "Assets/_Project/Art/Textures/Architecture";
        internal const string MaterialFolder = "Assets/_Project/Art/Materials/Architecture";

        public static readonly string[] Modules =
        {
            "Wall_4m", "Wall_Door_4m", "Wall_Window_4m", "Wall_Gate_4m", "Column_4m", "Pillar_4m", "Floor_4x4",
            "Stairs_2m", "Railing_4m", "Roof_Slope_4m", "Wall_Gable_8m",
        };

        // material name -> (texture set, metres one texture covers, colour tint)
        private static readonly Dictionary<string, (string texture, float size, Color tint)> Surfaces = new()
        {
            { "Stone", ("medieval_blocks_02", 3f, Color.white) },
            { "Plaster", ("plastered_stone_wall", 2.5f, new Color(0.96f, 0.94f, 0.9f)) },
            { "Planks", ("worn_planks", 1.4f, Color.white) },
            { "Wood", ("worn_planks", 1.4f, new Color(0.82f, 0.7f, 0.6f)) },
            { "Parquet", ("herringbone_parquet", 3.4f, Color.white) },
            { "Marble", ("marble_01", 1.5f, Color.white) },
            { "Cobble", ("cobblestone_floor_08", 2f, Color.white) },
            { "Brick", ("red_brick_03", 1.6f, Color.white) },     // REDESIGN_PLAN §3: Victorian red brick
            { "Roof", ("roof_slates_02", 2f, new Color(0.8f, 0.82f, 0.88f)) },
            // Stand-ins until the props pass (Phase 3): tinted kit textures, not flat grey boxes.
            { "Hedge", ("plastered_stone_wall", 1.2f, new Color(0.45f, 0.62f, 0.33f)) },
            { "Sandbag", ("plastered_stone_wall", 1.5f, new Color(0.9f, 0.82f, 0.62f)) },
            { "Concordat", ("roof_slates_02", 2f, new Color(0.42f, 0.45f, 0.5f)) },
            { "Board", ("plastered_stone_wall", 3f, new Color(0.13f, 0.19f, 0.15f)) },
        };

        private const float KitTile = 2f; // metres per UV repeat in the kit meshes

        // Normal map strength where 1 looks too rough on large, grazing-lit walls.
        private static readonly Dictionary<string, float> BumpScales = new() { { "Stone", 0.5f }, { "Plaster", 0.7f } };

        public static Dictionary<string, Material> BuildMaterials()
        {
            EnsureFolder(MaterialFolder);
            var materials = new Dictionary<string, Material>();
            foreach (var (name, surface) in Surfaces)
                materials[name] = TexturedMaterial(name, surface.texture, surface.size, surface.tint);
            materials["Glass"] = StainedGlass();
            AssetDatabase.SaveAssets();
            return materials;
        }

        public static void BuildPrefabs(Dictionary<string, Material> materials)
        {
            EnsureFolder(PrefabFolder);
            var remap = new Dictionary<string, Material>
            {
                { "Stone", materials["Stone"] }, { "Glass", materials["Glass"] }, { "Wood", materials["Wood"] },
                { "Floor", materials["Planks"] }, { "Roof", materials["Roof"] },
            };
            foreach (string module in Modules)
            {
                GameObject model = ImportModel($"{ModelFolder}/{module}.fbx", remap);
                SavePrefab(model, module, null);
            }

            Variant("Wall_4m", "Wall_4m_Plaster", materials["Stone"], materials["Plaster"]);
            Variant("Wall_Door_4m", "Wall_Door_4m_Plaster", materials["Stone"], materials["Plaster"]);
            Variant("Wall_Window_4m", "Wall_Window_4m_Plaster", materials["Stone"], materials["Plaster"]);
            Variant("Floor_4x4", "Floor_4x4_Parquet", materials["Planks"], materials["Parquet"]);
            Variant("Floor_4x4", "Floor_4x4_Marble", materials["Planks"], materials["Marble"]);
            Variant("Floor_4x4", "Floor_4x4_Cobble", materials["Planks"], materials["Cobble"]);
            Variant("Floor_4x4", "Floor_4x4_Stone", materials["Planks"], materials["Stone"]);
            Variant("Stairs_2m", "Stairs_2m_Stone", materials["Planks"], materials["Stone"]);
            RedesignKitBuilder.BuildPrefabs(materials);
            AssetDatabase.SaveAssets();
        }

        public static GameObject Load(string prefabName) =>
            AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabFolder}/{prefabName}.prefab");

        private static Material TexturedMaterial(string name, string texture, float realSize, Color tint)
        {
            string folder = $"{TextureFolder}/{texture}";
            Texture2D baseMap = ImportTexture($"{folder}/{texture}_BaseColor.jpg", TextureImporterType.Default, true, 2048);
            Texture2D normal = ImportTexture($"{folder}/{texture}_Normal.jpg", TextureImporterType.NormalMap, false, 2048);
            Texture2D mask = ImportTexture($"{folder}/{texture}_Mask.png", TextureImporterType.Default, false, 1024);

            Material material = LoadOrCreate($"{MaterialFolder}/M_Arch_{name}.mat");
            material.SetTexture("_BaseMap", baseMap);
            material.SetColor("_BaseColor", tint);
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", BumpScales.TryGetValue(name, out float bump) ? bump : 1f);
            material.EnableKeyword("_NORMALMAP");
            material.SetTexture("_MetallicGlossMap", mask);    // R metallic, A smoothness
            material.SetFloat("_Smoothness", 0.85f);            // multiplier on the mask's smoothness
            material.SetFloat("_SmoothnessTextureChannel", 0f);
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            material.SetTexture("_OcclusionMap", mask);         // URP reads occlusion from G
            material.SetFloat("_OcclusionStrength", 1f);
            material.EnableKeyword("_OCCLUSIONMAP");
            float tiling = KitTile / realSize;                  // e.g. 2 m of UV over a 1.5 m texture = 1.33 repeats
            material.SetTextureScale("_BaseMap", new Vector2(tiling, tiling));
            EditorUtility.SetDirty(material);
            return material;
        }

        // Dark leaded glass with a faint warm glow, as if candles burned inside. BakedEmissive keeps _EMISSION alive.
        private static Material StainedGlass()
        {
            Material material = LoadOrCreate($"{MaterialFolder}/M_Arch_StainedGlass.mat");
            material.SetColor("_BaseColor", new Color(0.05f, 0.08f, 0.2f));
            material.SetFloat("_Smoothness", 0.9f);
            material.SetColor("_EmissionColor", new Color(0.55f, 0.32f, 0.12f) * 0.3f);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            EditorUtility.SetDirty(material);
            return material;
        }

        internal static Material LoadOrCreate(string path)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static Texture2D ImportTexture(string path, TextureImporterType type, bool sRGB, int maxSize)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.textureType != type || importer.sRGBTexture != sRGB || importer.maxTextureSize != maxSize)
            {
                importer.textureType = type;
                importer.sRGBTexture = sRGB;
                importer.maxTextureSize = maxSize;
                importer.anisoLevel = 4; // floors and walls are seen at grazing angles
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        internal static GameObject ImportModel(string path, Dictionary<string, Material> remap)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(path);
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            foreach (var (slot, material) in remap)
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), slot), material);
            importer.generateSecondaryUV = true;   // lightmap UVs
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importCameras = false;
            importer.importLights = false;
            importer.bakeAxisConversion = true;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        internal static void SavePrefab(GameObject source, string name, System.Action<GameObject> edit)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(source);
            int environment = LayerMask.NameToLayer("Environment");
            const StaticEditorFlags flags = StaticEditorFlags.ContributeGI | StaticEditorFlags.OccluderStatic |
                StaticEditorFlags.OccludeeStatic | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic;
            bool hasCollisionMesh = false;
            foreach (MeshFilter filter in instance.GetComponentsInChildren<MeshFilter>(true))
                hasCollisionMesh |= filter.name.StartsWith("COL_");

            foreach (Transform t in instance.GetComponentsInChildren<Transform>(true))
            {
                t.gameObject.layer = environment;
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
                if (!t.TryGetComponent(out MeshFilter filter)) continue;
                if (filter.name.StartsWith("GLASS_"))
                {
                    t.gameObject.layer = LayerMask.NameToLayer("Ignore Raycast");
                    t.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    Bounds pane = filter.sharedMesh.bounds;
                    BoxCollider blocker = EditorAssetUtils.GetOrAdd<BoxCollider>(t.gameObject);
                    blocker.center = pane.center;
                    blocker.size = new Vector3(pane.size.x, pane.size.y, 0.3f);
                    continue;
                }
                bool isCollision = filter.name.StartsWith("COL_");
                if (isCollision) t.GetComponent<MeshRenderer>().enabled = false; // invisible ramp
                if (isCollision || !hasCollisionMesh)
                    EditorAssetUtils.GetOrAdd<MeshCollider>(t.gameObject).sharedMesh = filter.sharedMesh;
            }
            edit?.Invoke(instance);
            PrefabUtility.SaveAsPrefabAsset(instance, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(instance);
        }

        private static void Variant(string basePrefab, string name, Material from, Material to)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(Load(basePrefab));
            foreach (MeshRenderer renderer in instance.GetComponentsInChildren<MeshRenderer>(true))
            {
                Material[] shared = renderer.sharedMaterials;
                for (int i = 0; i < shared.Length; i++)
                    if (shared[i] == from) shared[i] = to;
                renderer.sharedMaterials = shared;
            }
            PrefabUtility.SaveAsPrefabAsset(instance, $"{PrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(instance);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            EnsureFolder(Path.GetDirectoryName(path).Replace('\\', '/'));
            AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
        }
    }
}
