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
            public readonly bool Female;

            public CharacterLook(string name, Color32 bodyColor, float height, string controllerPath, AnimatorCullingMode culling,
                bool female = false)
            {
                Female = female;
                Name = name;
                BodyColor = bodyColor;
                Height = height;
                ControllerPath = controllerPath;
                Culling = culling;
            }

            public string BodyPath => Female ? CharacterAnimationImport.FemaleModelPath : CharacterAnimationImport.BaseModelPath;
            public string MaterialPath => $"Assets/_Project/Art/Materials/M_Char_{Name}.mat";
        }

        // Player: AXIOM's navy academy uniform (the costume pieces go on top); always animated (the camera follows him).
        public static readonly CharacterLook Player = new CharacterLook("Player", new Color32(0x1F, 0x2D, 0x52, 0xFF), 1.78f,
            CharacterAnimatorBuilder.PlayerControllerPath, AnimatorCullingMode.AlwaysAnimate);

        // Guard: skin (the grey wool uniform is a costume piece, CostumeKit.DressGuard); skips bone updates while off
        // screen to save CPU.
        public static readonly CharacterLook Guard = new CharacterLook("Guard", new Color32(0xB8, 0x92, 0x7A, 0xFF), 1.85f,
            CharacterAnimatorBuilder.GuardControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        // Civilians have their own controller (NpcAnimatorBuilder: Speed, Crouch for cowering, talking and sitting). Their bodies are skin: the clothes are
        // costume pieces (CostumeLooks.DressStudent / DressJanitor).
        public static readonly CharacterLook Student = new CharacterLook("Student", new Color32(0xC9, 0xA2, 0x86, 0xFF), 1.72f,
            NpcAnimatorBuilder.CivilianControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        public static readonly CharacterLook Janitor = new CharacterLook("Janitor", new Color32(0xA8, 0x80, 0x66, 0xFF), 1.76f,
            NpcAnimatorBuilder.CivilianControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        // R5 (REDESIGN_PLAN §7): the girls and Prof. Vale on the female body, the other professors on the male one.
        public static readonly CharacterLook Girl = new CharacterLook("Girl", new Color32(0xD6, 0xAE, 0x94, 0xFF), 1.64f,
            NpcAnimatorBuilder.CivilianControllerPath, AnimatorCullingMode.CullUpdateTransforms, true);

        public static readonly CharacterLook Vale = new CharacterLook("Vale", new Color32(0xDC, 0xB8, 0xA2, 0xFF), 1.66f,
            NpcAnimatorBuilder.CivilianControllerPath, AnimatorCullingMode.CullUpdateTransforms, true);

        public static readonly CharacterLook Professor = new CharacterLook("Professor", new Color32(0xCE, 0xA4, 0x8A, 0xFF), 1.77f,
            NpcAnimatorBuilder.CivilianControllerPath, AnimatorCullingMode.CullUpdateTransforms);

        public static bool IsAvailable(CharacterLook look) =>
            AssetDatabase.LoadAssetAtPath<GameObject>(CharacterAnimationImport.BaseModelPath) != null &&
            AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(look.ControllerPath) != null;

        // Replaces any previous "Model" child. Returns the model's Animator, or null if the art is not set up yet.
        public static Animator AddModel(Transform parent, CharacterLook look, int layer)
        {
            if (look.Female) CharacterAnimationImport.EnsureFemaleBody();
            if (look.ControllerPath == NpcAnimatorBuilder.CivilianControllerPath) NpcAnimatorBuilder.EnsureCivilian();
            var modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(look.BodyPath);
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
            var normalMap = AssetDatabase.LoadAssetAtPath<Texture2D>(look.Female ? CharacterAnimationImport.FemaleNormalMapPath
                : CharacterAnimationImport.BodyNormalMapPath);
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
