// The redesign's architecture modules (REDESIGN_PLAN §3, §5.1, §5.2; FBX files from tools/blender/build_redesign_kit.py)
// turned into prefabs next to the original kit, by the same rules (ArchitectureKitBuilder.SavePrefab: Environment
// layer, static, mesh colliders, GLASS_ panes see-through). Called at the end of ArchitectureKitBuilder.BuildPrefabs,
// so every level build (step 3) keeps them up to date.
//   New materials: Copper (green patina roofs and spires), Metal (dark iron: clock hands and marks). Brick is a
//   textured surface in ArchitectureKitBuilder.Surfaces.
//   Clock hands (HAND_ children of ClockFace_4m) get no collider and are not static: a script turns them.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class RedesignKitBuilder
    {
        public static readonly string[] Modules =
        {
            "Fence_Iron_4m", "Wall_Brick_4m", "Wall_TallWindow_4x8", "Buttress_8m", "Pinnacle_3m", "RoseWindow_6m", "Balustrade_4m",
            "Pediment_8m", "Cornice_4m", "Spire_Central", "Vault_Ceiling_4x4", "Wainscot_Wall_4m", "Entablature_8m",
            "Column_Broken", "Theatre_Tiers", "ClockFace_4m", "Belfry_Spire",
        };

        public static void BuildPrefabs(Dictionary<string, Material> materials)
        {
            var remap = new Dictionary<string, Material>
            {
                { "Stone", materials["Stone"] }, { "Brick", materials["Brick"] }, { "Glass", materials["Glass"] },
                { "Wood", materials["Wood"] }, { "Roof", materials["Roof"] }, { "Plaster", materials["Plaster"] },
                { "Marble", materials["Marble"] }, { "Copper", Flat("Copper", new Color(0.24f, 0.46f, 0.4f), 0.35f, 0.45f) },
                { "Metal", Flat("Metal", new Color(0.08f, 0.08f, 0.09f), 0.8f, 0.5f) },
            };
            foreach (string module in Modules)
            {
                string path = $"{ArchitectureKitBuilder.ModelFolder}/{module}.fbx";
                if (AssetImporter.GetAtPath(path) == null)
                {
                    Debug.LogWarning($"[AXIOM] Missing {path}: run tools/blender/build_redesign_kit.py in Blender.");
                    continue;
                }
                GameObject model = ArchitectureKitBuilder.ImportModel(path, remap);
                ArchitectureKitBuilder.SavePrefab(model, module, RemoveHandColliders);
            }
        }

        private static void RemoveHandColliders(GameObject instance)
        {
            foreach (Transform t in instance.GetComponentsInChildren<Transform>(true))
            {
                if (!t.name.StartsWith("HAND_")) continue;
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0); // static batching would freeze it
                if (t.TryGetComponent(out MeshCollider collider)) Object.DestroyImmediate(collider);
            }
        }

        // An untextured URP Lit material (copper patina, iron).
        private static Material Flat(string name, Color colour, float metallic, float smoothness)
        {
            Material material = ArchitectureKitBuilder.LoadOrCreate($"{ArchitectureKitBuilder.MaterialFolder}/M_Arch_{name}.mat");
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
