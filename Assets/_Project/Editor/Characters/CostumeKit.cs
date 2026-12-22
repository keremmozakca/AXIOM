// Dresses a character model in costume pieces modelled in Blender (Art/Models/Characters/Costume/*.fbx;
// source file: AXIOM_RawAssets/blender/AXIOM_Costume.blend). Every piece in the costume FBX is a skinned mesh
// weighted to the same skeleton as the base body (Quaternius), so it is re-bound to the model's own bones by
// name: it then follows every animation (the mask on the head, the cape on the spine and pelvis).
// Pieces go under the model in a "Costume" group that is rebuilt on every run. Which pieces and colours each
// character wears is in CostumeLooks.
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
        private const string MaterialFolder = "Assets/_Project/Art/Materials";
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string GroupName = "Costume";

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
            int pieces = CostumeLooks.DressAxiom(animator);
            pieces += CostumeLooks.DressLucian(animator); // the academy uniform he wears until the mask (REDESIGN_PLAN §8.1)
            CostumeLooks.WireCostumeSwitch(EditorAssetUtils.FindOrCreateRoot("Player"), animator);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] AXIOM dressed: {pieces} costume pieces on the player.");
        }

        // Re-binds each costume piece to the model's own skeleton. The costume FBX and the body FBX come from
        // different exporters, so their bones' local axes differ: reusing the costume's bind poses would turn every
        // piece round its bone. Instead, a temporary copy of the costume is laid over the model (both are in the same
        // rest pose; the copy is aligned by the pelvis, head and clavicle positions), each piece's vertices are taken
        // into the model's space and new bind poses are computed from the model's bones. The re-bound meshes are
        // saved in Art/Models/Generated.
        // skipUnlisted: pieces with no entry in materials are left off (Kessler wears the guard set without the baton).
        // groupName: the child that holds the pieces (the player has two: "Costume" for AXIOM, "Costume_Student").
        // append: keeps the pieces already on the character (a suit from one file, trousers from another).
        public static int Dress(Animator model, string costumePath, Dictionary<string, Material> materials, bool skipUnlisted = false,
            string groupName = GroupName, bool append = false)
        {
            ConfigureImporter(costumePath);
            var costume = AssetDatabase.LoadAssetAtPath<GameObject>(costumePath);
            if (costume == null)
            {
                Debug.LogWarning($"[AXIOM] Costume not found: {costumePath}");
                return 0;
            }

            Transform root = model.transform;
            Transform old = root.Find(groupName);
            if (old != null && !append) Object.DestroyImmediate(old.gameObject);
            Dictionary<string, Transform> bones = BoneMap(root);
            GameObject group = append && old != null ? old.gameObject : new GameObject(groupName) { layer = root.gameObject.layer };
            group.transform.SetParent(root, false);

            var temp = (GameObject)Object.Instantiate(costume);
            int count = 0;
            try
            {
                Dictionary<string, Transform> costumeBones = BoneMap(temp.transform);
                Matrix4x4 align = Frame(bones) * Frame(costumeBones).inverse; // costume world -> model world
                foreach (SkinnedMeshRenderer source in temp.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (skipUnlisted && !materials.ContainsKey(source.name)) continue;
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
                    renderer.sharedMesh = Rebind(source, align * source.transform.localToWorldMatrix, piece.transform, pieceBones,
                        groupName == GroupName ? null : groupName);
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

        // Dressed characters show only the skin that their clothes leave free (the SKIN_ piece: head, hands, shins), so the
        // whole body is switched off: nothing can poke through the cloth.
        public static void HideBody(Animator model)
        {
            foreach (SkinnedMeshRenderer body in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (body.transform.parent == model.transform && body.name.StartsWith("Super", System.StringComparison.OrdinalIgnoreCase))
                    body.enabled = false;
        }

        // A copy of the piece's mesh with its vertices in the new renderer's space and bind poses from the model's bones.
        // meshTag: a costume dressed on a body of another size (Lucian's uniform on the taller player) gets its own
        // mesh assets, so it never overwrites the ones the NPC prefabs share.
        private static Mesh Rebind(SkinnedMeshRenderer source, Matrix4x4 meshToWorld, Transform piece, Transform[] pieceBones,
            string meshTag = null)
        {
            Mesh mesh = Object.Instantiate(source.sharedMesh);
            mesh.name = meshTag == null ? $"Costume_{source.name}" : $"{meshTag}_{source.name}";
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

            // Written over the existing asset (same GUID), so prefabs that already use it (another variant of the same
            // costume, say) keep their reference.
            string path = $"Assets/_Project/Art/Models/Generated/{mesh.name}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }
            existing.Clear();
            existing.vertices = mesh.vertices;
            existing.normals = mesh.normals;
            existing.tangents = mesh.tangents;
            existing.uv = mesh.uv;
            existing.boneWeights = mesh.boneWeights;
            existing.bindposes = mesh.bindposes;
            existing.subMeshCount = mesh.subMeshCount;
            for (int i = 0; i < mesh.subMeshCount; i++) existing.SetTriangles(mesh.GetTriangles(i), i);
            existing.RecalculateBounds();
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(mesh);
            return existing;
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

        internal static Material Lit(string name, Color colour, float metallic, float smoothness)
        {
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial($"{MaterialFolder}/{name}.mat", colour);
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            EditorUtility.SetDirty(material);
            return material;
        }

        // Cloth that is one layer thick (open jackets, skirts, coat tails): drawn from both sides.
        internal static Material Cloth(string name, Color colour, float smoothness = 0.08f)
        {
            Material material = Lit(name, colour, 0f, smoothness);
            material.SetFloat("_Cull", (float)UnityEngine.Rendering.CullMode.Off);
            material.doubleSidedGI = true;
            return material;
        }

        internal static Material Glow(Material material, Color emission)
        {
            material.SetColor("_EmissionColor", emission);
            material.EnableKeyword("_EMISSION");
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            return material;
        }
    }
}
