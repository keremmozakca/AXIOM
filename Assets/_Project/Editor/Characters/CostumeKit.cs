// Dresses a character model in costume pieces modelled in Blender (Art/Models/Characters/Costume/*.fbx;
// source file: AXIOM_RawAssets/blender/AXIOM_Costume.blend). Every piece in the costume FBX is a skinned mesh
// weighted to the same skeleton as the base body (Quaternius), so it is re-bound to the model's own bones by
// name: it then follows every animation (the mask on the head, the cape on the spine and pelvis).
// Pieces go under the model in a "Costume" group that is rebuilt on every run.
// Menu: AXIOM/Setup/20. Dress AXIOM (Costume) — dresses the player in Academy without rebuilding the body.
// The Concordat guard's costume (AXIOM_RawAssets/blender/AXIOM_GuardCostume.blend) is put on by GuardPrefabBuilder
// (step 4): a grey wool uniform (the body with its muscles smoothed away), steel helmet with a red crest, leather
// boots, gloves and belt, red armband and chest badge, a baton and a holstered pistol.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CostumeKit
    {
        public const string AxiomCostumePath = "Assets/_Project/Art/Models/Characters/Costume/AXIOM_Costume.fbx";
        public const string GuardCostumePath = "Assets/_Project/Art/Models/Characters/Costume/GUARD_Costume.fbx";
        private const string MaterialFolder = "Assets/_Project/Art/Materials";
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string GroupName = "Costume";

        // GDD: navy academy uniform with silver buttons, black high-collared cloak, white porcelain mask, gold ∴.
        public static readonly Color UniformNavy = new Color32(0x1F, 0x2D, 0x52, 0xFF);

        [MenuItem("AXIOM/Setup/20. Dress AXIOM (Costume)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            Transform model = EditorAssetUtils.FindOrCreateRoot("Player").transform.Find(CharacterModelKit.ModelChildName);
            Animator animator = model != null ? model.GetComponent<Animator>() : null;
            if (animator == null)
            {
                Debug.LogError("[AXIOM] The player has no animated body. Run '8. Build Animated Characters' first.");
                return;
            }
            model.localRotation = Quaternion.Euler(0f, 180f, 0f); // face forward (see CharacterModelKit.AddModel)
            int pieces = DressAxiom(animator);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] AXIOM dressed: {pieces} costume pieces on the player.");
        }

        // Also called by CharacterSetupTool whenever the player's body is rebuilt.
        public static int DressAxiom(Animator model)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Player.MaterialPath);
            if (body != null)
            {
                body.SetColor("_BaseColor", UniformNavy);
                EditorUtility.SetDirty(body);
            }
            var materials = new Dictionary<string, Material>
            {
                { "AXIOM_Mask", Lit("M_AXIOM_Porcelain", new Color(0.93f, 0.92f, 0.88f), 0f, 0.75f) },
                { "AXIOM_MaskMark", Glow(Lit("M_AXIOM_Gold", new Color(1f, 0.72f, 0.36f), 1f, 0.7f), new Color(1f, 0.72f, 0.36f) * 1.5f) },
                { "AXIOM_Collar", Lit("M_AXIOM_Cloak", new Color(0.03f, 0.03f, 0.04f), 0f, 0.15f) },
                { "AXIOM_Cape", Lit("M_AXIOM_Cloak", new Color(0.03f, 0.03f, 0.04f), 0f, 0.15f) },
                { "AXIOM_Buttons", Lit("M_AXIOM_Silver", new Color(0.8f, 0.82f, 0.86f), 1f, 0.8f) },
            };
            return Dress(model, AxiomCostumePath, materials);
        }

        // Re-binds each costume piece to the model's own skeleton. The costume FBX and the body FBX come from
        // different exporters, so their bones' local axes differ: reusing the costume's bind poses would turn every
        // piece round its bone. Instead, a temporary copy of the costume is laid over the model (both are in the same
        // rest pose; the copy is aligned by the pelvis, head and clavicle positions), each piece's vertices are taken
        // into the model's space and new bind poses are computed from the model's bones. The re-bound meshes are
        // saved in Art/Models/Generated.
        // The uniform is its own piece now, so the guard's body material is only his face, neck and the gaps: skin.
        public static readonly Color GuardSkin = new Color32(0xB8, 0x92, 0x7A, 0xFF);

        public static int DressGuard(Animator model)
        {
            var body = AssetDatabase.LoadAssetAtPath<Material>(CharacterModelKit.Guard.MaterialPath);
            if (body != null)
            {
                body.SetColor("_BaseColor", GuardSkin);
                EditorUtility.SetDirty(body);
            }
            Material leather = Lit("M_GUARD_Leather", new Color(0.05f, 0.04f, 0.035f), 0f, 0.45f);
            Material red = Lit("M_GUARD_Red", new Color(0.62f, 0.07f, 0.05f), 0f, 0.25f);
            Material steel = Lit("M_GUARD_Steel", new Color(0.22f, 0.24f, 0.26f), 0.75f, 0.55f);
            Material wool = Lit("M_GUARD_Wool", new Color(0.24f, 0.26f, 0.25f), 0f, 0.05f); // Concordat field grey
            var materials = new Dictionary<string, Material>
            {
                { "GUARD_Boots", leather }, { "GUARD_Gloves", leather }, { "GUARD_Belt", leather },
                { "GUARD_Holster", leather }, { "GUARD_Baton", leather },
                { "GUARD_Armband", red }, { "GUARD_Crest", red }, { "GUARD_Emblem", red },
                { "GUARD_Helmet", steel }, { "GUARD_Pistol", steel }, { "GUARD_Tunic", wool },
            };
            return Dress(model, GuardCostumePath, materials);
        }

        public static int Dress(Animator model, string costumePath, Dictionary<string, Material> materials)
        {
            ConfigureImporter(costumePath);
            var costume = AssetDatabase.LoadAssetAtPath<GameObject>(costumePath);
            if (costume == null)
            {
                Debug.LogWarning($"[AXIOM] Costume not found: {costumePath}");
                return 0;
            }

            Transform root = model.transform;
            Transform old = root.Find(GroupName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Dictionary<string, Transform> bones = BoneMap(root);
            var group = new GameObject(GroupName) { layer = root.gameObject.layer };
            group.transform.SetParent(root, false);

            var temp = (GameObject)Object.Instantiate(costume);
            int count = 0;
            try
            {
                Dictionary<string, Transform> costumeBones = BoneMap(temp.transform);
                Matrix4x4 align = Frame(bones) * Frame(costumeBones).inverse; // costume world -> model world
                foreach (SkinnedMeshRenderer source in temp.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var piece = new GameObject(source.name) { layer = root.gameObject.layer };
                    piece.transform.SetParent(group.transform, false);
                    var renderer = piece.AddComponent<SkinnedMeshRenderer>();
                    Transform[] pieceBones = source.bones.Select(b => b != null && bones.TryGetValue(b.name, out Transform t) ? t : null).ToArray();
                    if (pieceBones.Any(b => b == null))
                    {
                        Debug.LogWarning($"[AXIOM] {source.name}: some bones were not found on {root.name}; piece skipped.");
                        Object.DestroyImmediate(piece);
                        continue;
                    }
                    renderer.sharedMesh = Rebind(source, align * source.transform.localToWorldMatrix, piece.transform, pieceBones);
                    renderer.bones = pieceBones;
                    renderer.rootBone = bones.TryGetValue("pelvis", out Transform pelvis) ? pelvis : root;
                    renderer.localBounds = BoundsIn(renderer.sharedMesh, piece.transform, renderer.rootBone);
                    materials.TryGetValue(source.name, out Material material);
                    renderer.sharedMaterials = Enumerable.Repeat(material, source.sharedMaterials.Length).ToArray();
                    count++;
                }
            }
            finally
            {
                Object.DestroyImmediate(temp);
            }
            AssetDatabase.SaveAssets();
            return count;
        }

        // A copy of the piece's mesh with its vertices in the new renderer's space and bind poses from the model's bones.
        private static Mesh Rebind(SkinnedMeshRenderer source, Matrix4x4 meshToWorld, Transform piece, Transform[] pieceBones)
        {
            Mesh mesh = Object.Instantiate(source.sharedMesh);
            mesh.name = $"Costume_{source.name}";
            Matrix4x4 toPiece = piece.worldToLocalMatrix * meshToWorld;
            Vector3[] vertices = mesh.vertices;
            Vector3[] normals = mesh.normals;
            Vector4[] tangents = mesh.tangents;
            for (int i = 0; i < vertices.Length; i++) vertices[i] = toPiece.MultiplyPoint3x4(vertices[i]);
            for (int i = 0; i < normals.Length; i++) normals[i] = toPiece.MultiplyVector(normals[i]).normalized;
            for (int i = 0; i < tangents.Length; i++)
            {
                Vector3 t = toPiece.MultiplyVector(tangents[i]).normalized;
                tangents[i] = new Vector4(t.x, t.y, t.z, tangents[i].w);
            }
            mesh.vertices = vertices;
            mesh.normals = normals;
            if (tangents.Length > 0) mesh.tangents = tangents;
            mesh.bindposes = pieceBones.Select(b => b.worldToLocalMatrix * piece.localToWorldMatrix).ToArray();
            mesh.RecalculateBounds();

            string path = $"Assets/_Project/Art/Models/Generated/{mesh.name}.asset";
            if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }

        // The renderer's bounds are kept in its root bone's space. Saved prefabs are never rendered before they are
        // used, so the bounds must be set here, or they stay empty and the piece is culled. 0.4 m of slack covers the
        // limbs moving away from the rest pose.
        private static Bounds BoundsIn(Mesh mesh, Transform piece, Transform rootBone)
        {
            Matrix4x4 toRoot = rootBone.worldToLocalMatrix * piece.localToWorldMatrix;
            Vector3[] vertices = mesh.vertices;
            var bounds = new Bounds(toRoot.MultiplyPoint3x4(vertices[0]), Vector3.zero);
            foreach (Vector3 v in vertices) bounds.Encapsulate(toRoot.MultiplyPoint3x4(v));
            bounds.Expand(0.4f);
            return bounds;
        }

        private static Dictionary<string, Transform> BoneMap(Transform root)
        {
            var map = new Dictionary<string, Transform>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                if (!map.ContainsKey(t.name)) map.Add(t.name, t);
            return map;
        }

        // A frame on the skeleton: origin at the pelvis, up to the head, right across the clavicles, scaled by the
        // pelvis-head distance. Two skeletons in the same pose give the transform between their worlds.
        private static Matrix4x4 Frame(Dictionary<string, Transform> bones)
        {
            Vector3 pelvis = bones["pelvis"].position;
            Vector3 up = bones["Head"].position - pelvis;
            Vector3 right = bones["clavicle_r"].position - bones["clavicle_l"].position;
            Vector3 y = up.normalized;
            Vector3 x = (right - Vector3.Dot(right, y) * y).normalized;
            Vector3 z = Vector3.Cross(x, y);
            return Matrix4x4.TRS(pelvis, Quaternion.LookRotation(z, y), Vector3.one * up.magnitude);
        }

        // A plain skinned mesh: no avatar, no animation, no imported materials (the kit assigns its own).
        private static void ConfigureImporter(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is ModelImporter importer)) return;
            if (importer.animationType == ModelImporterAnimationType.Generic && !importer.importAnimation &&
                importer.materialImportMode == ModelImporterMaterialImportMode.None) return;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.SaveAndReimport();
        }

        private static Material Lit(string name, Color colour, float metallic, float smoothness)
        {
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial($"{MaterialFolder}/{name}.mat", colour);
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material Glow(Material material, Color emission)
        {
            material.SetColor("_EmissionColor", emission);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            return material;
        }
    }
}
