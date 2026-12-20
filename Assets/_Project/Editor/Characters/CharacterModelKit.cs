// Puts the animated base character (Quaternius Universal Base Characters, CC0) under a Player or NPC root in
// edit mode: instantiates the model as a child called "Model", scales it to the character's height, colours it
// and gives its Animator the right controller. Used by the player setup and the guard prefab builder.
// Until the Blender outfits exist, every character is the same body in a flat palette colour (a "mannequin"),
// so player and guards are told apart by colour and stay in the GDD palette.
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class CharacterModelKit
    {
        public const string ModelChildName = "Model";
        private const string EyesMaterialPath = "Assets/_Project/Art/Materials/M_Char_Eyes.mat";

        public readonly struct CharacterLook
        {
            public readonly string Name;
            public readonly Color32 BodyColor;
            public readonly float Height;
            public readonly string ControllerPath;
            public readonly AnimatorCullingMode Culling;

            public CharacterLook(string name, Color32 bodyColor, float height, string controllerPath, AnimatorCullingMode culling)
            {
                Name = name;
                BodyColor = bodyColor;
                Height = height;
                ControllerPath = controllerPath;
                Culling = culling;
            }

            public string MaterialPath => $"Assets/_Project/Art/Materials/M_Char_{Name}.mat";
        }

        // Player: AXIOM's navy academy uniform (the costume pieces go on top); always animated (the camera follows him).
        public static readonly CharacterLook Player = new CharacterLook("Player", new Color32(0x1F, 0x2D, 0x52, 0xFF), 1.78f,
            CharacterAnimatorBuilder.PlayerControllerPath, AnimatorCullingMode.AlwaysAnimate);

        // Guard: skin (the grey wool uniform is a costume piece, CostumeKit.DressGuard); skips bone updates while off
        // screen to save CPU.
        public static readonly CharacterLook Guard = new CharacterLook("Guard", new Color32(0xB8, 0x92, 0x7A, 0xFF), 1.85f,
            CharacterAnimatorBuilder.GuardControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        // Civilians use the player's controller (Speed + Crouch, for cowering). Their bodies are skin: the clothes are
        // costume pieces (CostumeLooks.DressStudent / DressJanitor).
        public static readonly CharacterLook Student = new CharacterLook("Student", new Color32(0xC9, 0xA2, 0x86, 0xFF), 1.72f,
            CharacterAnimatorBuilder.PlayerControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        public static readonly CharacterLook Janitor = new CharacterLook("Janitor", new Color32(0xA8, 0x80, 0x66, 0xFF), 1.76f,
            CharacterAnimatorBuilder.PlayerControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        public static bool IsAvailable(CharacterLook look) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(CharacterAnimationImport.BaseModelPath) != null &&
            AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(look.ControllerPath) != null;

        // Replaces any previous "Model" child. Returns the model's Animator, or null if the art is not set up yet.
        public static Animator AddModel(Transform parent, CharacterLook look, int layer)
        {
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterAnimationImport.BaseModelPath);
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(look.ControllerPath);
            if (modelAsset == null || controller == null) return null;

            Transform old = parent.Find(ModelChildName);
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, parent);
            model.name = ModelChildName;
            model.transform.localPosition = Vector3.zero;
            // The base FBX faces -Z; turned round so the body faces the character's forward (+Z), the way it walks.
            model.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            model.transform.localScale = Vector3.one;
            float height = MeasureHeight(model);
            if (height > 0.01f) model.transform.localScale = Vector3.one * (look.Height / height);

            foreach (Transform t in model.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer;
            ApplyMaterials(model, look);

            Animator animator = EditorAssetUtils.GetOrAdd<Animator>(model);
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = look.Culling;
            return animator;
        }

        private static float MeasureHeight(GameObject model)
        {
            Renderer[] renderers = model.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return 0f;
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers.Skip(1)) bounds.Encapsulate(r.bounds);
            return bounds.size.y;
        }

        private static void ApplyMaterials(GameObject model, CharacterLook look)
        {
            Material body = LoadOrCreateBodyMaterial(look);
            Material eyes = EditorAssetUtils.LoadOrCreateLitMaterial(EyesMaterialPath, new Color32(0x14, 0x15, 0x1A, 0xFF));
            foreach (SkinnedMeshRenderer r in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                Material material = r.name == "Eyes" ? eyes : body;
                r.sharedMaterials = Enumerable.Repeat(material, r.sharedMaterials.Length).ToArray();
            }
        }

        // Flat palette colour plus the body's normal map, so muscles and folds still catch the light.
        private static Material LoadOrCreateBodyMaterial(CharacterLook look)
        {
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial(look.MaterialPath, look.BodyColor);
            var normalMap = AssetDatabase.LoadAssetAtPath<Texture2D>(CharacterAnimationImport.BodyNormalMapPath);
            if (normalMap != null && material.GetTexture("_BumpMap") != normalMap)
            {
                material.SetTexture("_BumpMap", normalMap);
                material.EnableKeyword("_NORMALMAP");
                EditorUtility.SetDirty(material);
                AssetDatabase.SaveAssets();
            }
            return material;
        }
    }
}
