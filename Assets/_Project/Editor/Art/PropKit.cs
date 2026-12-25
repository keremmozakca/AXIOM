// Puts the Blender prop models (Art/Models/Props/PROP_*.fbx; source: AXIOM_RawAssets/blender/AXIOM_Props.blend) on
// the level's placeholder boxes. The box keeps its BoxCollider, its "not walkable" NavMesh modifier and its static
// flags, so collisions, cover and the NavMesh bake do not change; only its own mesh is hidden and the prop model is
// added as a child (no collider), standing on the bottom of the box, turned by `yaw` and fitted to the box size.
// When a prop file does not exist yet, the box simply stays visible.
// Prop materials are this project's URP materials (Art/Materials/Props), mapped onto the FBX by name (glowing, glass
// and painted ones: InteriorPropMaterials).
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class PropKit
    {
        public const string PropFolder = "Assets/_Project/Art/Models/Props";
        private const string MaterialFolder = "Assets/_Project/Art/Materials/Props";

        // Name -> (colour, metallic, smoothness). Same names as the Blender materials.
        private static readonly Dictionary<string, (Color colour, float metallic, float smoothness)> Materials = new()
        {
            { "M_PROP_DarkWood", (new Color(0.36f, 0.26f, 0.19f), 0f, 0.4f) }, { "M_PROP_Oak", (new Color(0.58f, 0.46f, 0.33f), 0f, 0.45f) },
            { "M_PROP_Brass", (new Color(0.89f, 0.77f, 0.52f), 1f, 0.65f) }, { "M_PROP_Copper", (new Color(0.91f, 0.67f, 0.51f), 1f, 0.7f) },
            { "M_PROP_Iron", (new Color(0.38f, 0.38f, 0.39f), 0.8f, 0.4f) }, { "M_PROP_Steel", (new Color(0.70f, 0.72f, 0.74f), 1f, 0.65f) },
            { "M_PROP_Glass", (new Color(0.88f, 0.93f, 0.95f), 0f, 0.95f) }, { "M_PROP_GreenGlass", (new Color(0.31f, 0.70f, 0.50f), 0f, 0.85f) },
            { "M_PROP_Paper", (new Color(0.95f, 0.92f, 0.86f), 0f, 0.2f) }, { "M_PROP_Burlap", (new Color(0.77f, 0.70f, 0.59f), 0f, 0.05f) },
            { "M_PROP_ConcordatRed", (new Color(0.80f, 0.29f, 0.25f), 0f, 0.4f) }, { "M_PROP_Black", (new Color(0.15f, 0.15f, 0.15f), 0f, 0.4f) },
            { "M_PROP_Cream", (new Color(0.93f, 0.91f, 0.84f), 0f, 0.4f) }, { "M_PROP_Slate", (new Color(0.29f, 0.37f, 0.33f), 0f, 0.2f) },
            { "M_PROP_Stone", (new Color(0.69f, 0.67f, 0.64f), 0f, 0.15f) }, { "M_PROP_Ceramic", (new Color(0.95f, 0.94f, 0.91f), 0f, 0.8f) },
            { "M_PROP_Bronze", (new Color(0.70f, 0.58f, 0.41f), 1f, 0.55f) }, { "M_PROP_GreenLeather", (new Color(0.31f, 0.51f, 0.38f), 0f, 0.5f) },
            { "M_PROP_Book_Red", (new Color(0.55f, 0.16f, 0.13f), 0f, 0.4f) }, { "M_PROP_Book_Green", (new Color(0.18f, 0.38f, 0.24f), 0f, 0.4f) },
            { "M_PROP_Book_Brown", (new Color(0.45f, 0.30f, 0.18f), 0f, 0.4f) }, { "M_PROP_Book_Navy", (new Color(0.16f, 0.22f, 0.42f), 0f, 0.4f) },
            { "M_PROP_Canvas", (new Color(0.42f, 0.41f, 0.32f), 0f, 0.12f) }, { "M_PROP_Book_Ochre", (new Color(0.72f, 0.55f, 0.25f), 0f, 0.4f) },
        };

        // Hides a placeholder box that a prop replaces as a whole (its collider stays).
        public static void Hide(GameObject box)
        {
            if (box.TryGetComponent(out MeshRenderer r)) Object.DestroyImmediate(r);
            if (box.TryGetComponent(out MeshFilter f)) Object.DestroyImmediate(f);
        }

        // Props are modelled facing Blender -Y, which imports facing Unity -Z. Every prop is turned by this much so its
        // front faces the holder's +Z; the builders' yaw values are relative to that.
        private const float FrontYaw = 180f;

        public static bool Exists(string prop) => AssetDatabase.LoadAssetAtPath<GameObject>($"{PropFolder}/{prop}.fbx") != null;

        // Dresses a placeholder box (made by KitPlacer.Box: pivot at its centre) with a prop. Returns the prop instance,
        // or null when the prop does not exist (the box then stays visible).
        public static GameObject Dress(GameObject box, string prop, float yaw = 0f)
        {
            var model = Load(prop);
            if (model == null) return null;
            var filter = box.GetComponent<MeshFilter>();
            var boxRenderer = box.GetComponent<MeshRenderer>();
            Vector3 size = box.TryGetComponent(out BoxCollider collider) ? collider.size : Vector3.one;
            if (boxRenderer != null) Object.DestroyImmediate(boxRenderer);
            if (filter != null) Object.DestroyImmediate(filter);

            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, box.transform);
            instance.name = prop;
            instance.transform.localPosition = new Vector3(0f, -size.y * 0.5f, 0f);
            instance.transform.localRotation = Quaternion.Euler(0f, yaw + FrontYaw, 0f);
            instance.transform.localScale = FitScale(model, size, yaw);
            CopyLayerAndFlags(instance, box);
            return instance;
        }

        // The prop takes the layer and static flags of what it stands in for (batching, GI, occlusion).
        private static void CopyLayerAndFlags(GameObject instance, GameObject source)
        {
            foreach (Transform t in instance.GetComponentsInChildren<Transform>(true))
            {
                t.gameObject.layer = source.layer;
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, GameObjectUtility.GetStaticEditorFlags(source));
            }
        }

        // Stands a prop on its own (no placeholder box): for props whose collider is made elsewhere or not needed.
        public static GameObject Place(Transform parent, string prop, Vector3 localPosition, float yaw = 0f)
        {
            var model = Load(prop);
            if (model == null) return null;
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, parent);
            instance.name = prop;
            instance.transform.SetLocalPositionAndRotation(localPosition, Quaternion.Euler(0f, yaw + FrontYaw, 0f));
            CopyLayerAndFlags(instance, parent.gameObject);
            return instance;
        }

        // Hangs a flat prop (centre of its bottom edge at the origin) on the first wall a ray from `from`
        // along `direction` hits, 4 cm off the collider (the stone mesh stands proud of it) and turned `tilt` degrees for a hand-pasted look. The ray hits
        // Environment colliders only, so the walls must be built first.
        public static GameObject OnWall(Transform parent, string prop, Vector3 from, Vector3 direction, float tilt = 0f)
        {
            if (!Exists(prop)) return null;
            Physics.SyncTransforms();
            if (!Physics.Raycast(from, direction, out RaycastHit hit, 20f, LayerMask.GetMask("Environment")))
            {
                Debug.LogWarning($"[AXIOM] No wall found for {prop} from {from}.");
                return null;
            }
            GameObject instance = Place(parent, prop, Vector3.zero);
            instance.transform.SetPositionAndRotation(hit.point + hit.normal * 0.04f,
                Quaternion.LookRotation(hit.normal) * Quaternion.Euler(0f, FrontYaw, tilt));
            return instance;
        }

        private static GameObject Load(string prop)
        {
            string path = $"{PropFolder}/{prop}.fbx";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null) return null;
            ConfigureImporter(path);
            return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }

        // The footprint (X and Z) is scaled so the model's bounds match the box (props are modelled at the box size, so
        // this is ~1); a model far off its box (more than 40 %) keeps its own size on that axis. The height is never
        // scaled: props keep their real height (a workbench with flasks on it is taller than its 0.9 m box).
        private static Vector3 FitScale(GameObject model, Vector3 boxSize, float yaw)
        {
            var renderers = model.GetComponentsInChildren<MeshFilter>(true);
            if (renderers.Length == 0 || renderers[0].sharedMesh == null) return Vector3.one;
            Vector3 m = renderers[0].sharedMesh.bounds.size;
            bool turned = Mathf.Abs(Mathf.Repeat(yaw, 180f) - 90f) < 1f;
            Vector3 target = turned ? new Vector3(boxSize.z, boxSize.y, boxSize.x) : boxSize;
            float Axis(float want, float have) => have > 0.001f && Mathf.Abs(want / have - 1f) <= 0.4f ? want / have : 1f;
            return new Vector3(Axis(target.x, m.x), 1f, Axis(target.z, m.z));
        }

        // A plain static mesh with this project's materials: no animation, no camera/light import.
        private static void ConfigureImporter(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is ModelImporter importer)) return;
            // Axis conversion baked into the mesh, so the model's root has no rotation of its own and yaw is all there is.
            bool changed = importer.animationType != ModelImporterAnimationType.None || importer.importAnimation ||
                           importer.importCameras || importer.importLights || !importer.bakeAxisConversion;
            importer.bakeAxisConversion = true;
            importer.animationType = ModelImporterAnimationType.None;
            importer.importAnimation = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            foreach (var pair in Materials)
            {
                Material material = MaterialFor(pair.Key);
                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key);
                if (importer.GetExternalObjectMap().TryGetValue(id, out Object current) && current == material) continue;
                importer.AddRemap(id, material);
                changed = true;
            }
            foreach (var pair in InteriorPropMaterials.All())
            {
                var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key);
                if (importer.GetExternalObjectMap().TryGetValue(id, out Object current) && current == pair.Value) continue;
                importer.AddRemap(id, pair.Value);
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }

        private static Material MaterialFor(string name)
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/_Project/Art/Materials", "Props");
            (Color colour, float metallic, float smoothness) = Materials[name];
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial($"{MaterialFolder}/{name}.mat", colour);
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
