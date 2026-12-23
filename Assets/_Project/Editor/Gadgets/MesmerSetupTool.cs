// Edit-mode tool for ROADMAP 3.6 (Mesmer Lens + Commanded state). Menu: AXIOM/Setup/22. Add Mesmer Lens (Academy).
//   1. GadgetData_MesmerLens (Data/Gadgets): 3 uses, 15 m range, 20 s sleep (GDD gadget table). Slot 3 of the belt.
//   2. Player: the Mesmer action (Q / RB) wired into PlayerInputReader; MesmerLens with a glassy chime.
//   3. Guards: a GuardCommandReceiver on every guard (the archivist's also gets his GuardDoorOrder, made by step 14).
//   4. Visuals: a gold ∴ target ring (grey and crossed out for a used guard), the gold ∴ on AXIOM's left eye with a
//      flare light, and the HUD prompt "[Q] MESMER: ..." above the interact prompt.
// Run after steps 2, 4, 5, 14 and 19 (step 15 runs it at the end). Saves Academy.unity. Safe to run again.
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Audio;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using Axiom.VFX;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class MesmerSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string DataPath = "Assets/_Project/Data/Gadgets/GadgetData_MesmerLens.asset";
        private static readonly Color Gold = new Color(1f, 0.78f, 0.3f);

        [MenuItem("AXIOM/Setup/22. Add Mesmer Lens (Academy)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            Camera mainCamera = Camera.main;
            if (!player.TryGetComponent(out PlayerInputReader input) || !player.TryGetComponent(out GadgetBelt belt) ||
                hud == null || mainCamera == null)
            {
                Debug.LogError("[AXIOM] Player input, gadget belt, HUD or main camera missing. Run steps 2, 5, 7 and 19 first.");
                return;
            }

            GadgetData data = LoadOrCreateData();
            EditorAssetUtils.Wire(input, ("mesmer", PlayerSetupTool.ActionRef("Mesmer")));
            var beltSo = new SerializedObject(belt);
            SerializedProperty gadgets = beltSo.FindProperty("gadgets");
            if (gadgets.arraySize < 3) gadgets.arraySize = 3;
            gadgets.GetArrayElementAtIndex(2).objectReferenceValue = data;
            beltSo.ApplyModifiedPropertiesWithoutUndo();

            var lens = EditorAssetUtils.GetOrAdd<MesmerLens>(player);
            var chime = SoundLibraryBuilder.Set("SS_MesmerUse", "Gadgets/impactBell_heavy", 0.7f, 1.8f, 2.1f, 2f, 15f);
            EditorAssetUtils.Wire(lens, ("data", data), ("belt", belt), ("input", input), ("cameraTransform", mainCamera.transform),
                ("audioPool", Object.FindFirstObjectByType<AudioOneShotPool>()), ("useSound", chime));
            EditorAssetUtils.SetInt(lens, "blockingLayers", LayerMask.GetMask("Environment", "VisionBlocker"));

            int guards = AddReceivers();
            BuildTargetRing(lens);
            BuildEyeGlyph(player, lens);
            BuildPrompt(hud, lens, belt, data);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Mesmer Lens added: Q / RB, 3 uses, {guards} guards can be commanded, target ring, eye glyph, HUD prompt.");
        }

        private static GadgetData LoadOrCreateData()
        {
            bool isNew = AssetDatabase.LoadAssetAtPath<GadgetData>(DataPath) == null;
            var data = EditorAssetUtils.LoadOrCreate<GadgetData>(DataPath);
            data.textKey = "gadget.mesmer";
            data.icon = UiSkin.Sprite("Sprites/UI_Icon_Mesmer");
            EditorUtility.SetDirty(data);
            if (!isNew) return data;
            data.startCharges = 3;
            data.maxCharges = 3;
            data.effectRadius = 15f;   // range
            data.effectDuration = 20f; // how long "Forget and sleep" lasts
            data.lifetime = 0f;
            AssetDatabase.SaveAssets();
            return data;
        }

        private static int AddReceivers()
        {
            GuardBrain[] brains = Object.FindObjectsByType<GuardBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (GuardBrain brain in brains)
            {
                var receiver = EditorAssetUtils.GetOrAdd<GuardCommandReceiver>(brain.gameObject);
                EditorAssetUtils.Wire(receiver, ("brain", brain), ("vision", brain.GetComponent<VisionSensor>()),
                    ("animator", brain.GetComponentInChildren<Animator>()), ("doorOrder", brain.GetComponent<GuardDoorOrder>()));
            }
            return brains.Length;
        }

        private static void BuildTargetRing(MesmerLens lens)
        {
            GameObject old = GameObject.Find("MesmerTargetRing");
            if (old != null) Object.DestroyImmediate(old);
            var root = new GameObject("MesmerTargetRing");
            Material gold = VfxAssets.Mat("M_VFX_MesmerRing", VfxAssets.Tex("T_VFX_MesmerRing", RingWithGlyph), true);
            Material used = VfxAssets.Mat("M_VFX_MesmerRingUsed", VfxAssets.Tex("T_VFX_MesmerRingUsed", RingCrossed), false);
            gold.SetColor("_BaseColor", Gold);
            used.SetColor("_BaseColor", new Color(0.6f, 0.6f, 0.6f, 0.8f));
            GameObject goldRing = FlatQuad(root.transform, "Gold", gold, 1.6f);
            GameObject usedRing = FlatQuad(root.transform, "Used", used, 1.6f);
            EditorAssetUtils.Wire(root.AddComponent<MesmerTargetRing>(), ("lens", lens), ("goldRing", goldRing), ("usedRing", usedRing));
        }

        // AXIOM's left eye on the mask: a tiny glowing ∴ facing forward, parented to the head bone.
        private static void BuildEyeGlyph(GameObject player, MesmerLens lens)
        {
            var animator = player.GetComponentInChildren<Animator>();
            Transform head = animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Head) : null;
            if (head == null)
            {
                Debug.LogWarning("[AXIOM] Player head bone not found: the Mesmer eye glyph was skipped.");
                return;
            }
            Transform old = head.Find("MesmerEyeGlyph");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var root = new GameObject("MesmerEyeGlyph").transform;
            root.SetParent(head, false);
            Transform body = player.transform;
            root.SetPositionAndRotation(head.position + body.forward * 0.1f + Vector3.up * 0.09f - body.right * 0.033f,
                Quaternion.LookRotation(-body.forward)); // a quad shows its face along -Z: turn it to face outwards

            Material glyphMat = VfxAssets.Mat("M_VFX_MesmerEye", VfxAssets.Tex("T_VFX_MesmerRing", RingWithGlyph), true);
            glyphMat.SetColor("_BaseColor", Gold);
            GameObject glyph = Quad(root, "Glyph", glyphMat, 0.05f);
            var flare = new GameObject("Flare").AddComponent<Light>();
            flare.transform.SetParent(root, false);
            flare.transform.localPosition = new Vector3(0f, 0f, -0.08f);
            flare.type = LightType.Point;
            flare.color = Gold;
            flare.range = 2.5f;
            flare.shadows = LightShadows.None;
            flare.enabled = false;
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<MesmerEyeGlyph>(player), ("lens", lens), ("glyph", glyph), ("flare", flare));
        }

        private static void BuildPrompt(Transform hud, MesmerLens lens, GadgetBelt belt, GadgetData data)
        {
            Transform old = hud.Find("MesmerPrompt");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var bottom = new Vector2(0.5f, 0f);
            UnityEngine.UI.Image frame = UiKit.Image(hud, "MesmerPrompt", UiKit.Gold);
            UiKit.Place(frame.rectTransform, bottom, bottom, new Vector2(0f, 232f), Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Ink, 3f, new RectOffset(28, 28, 5, 5), minWidth: 440f, minHeight: 54f);
            UiSkin.Card(frame, box);
            TextMeshProUGUI label = UiKit.LocalText(box.transform, "Label", "", 22f, Gold, TextAlignmentOptions.Center, FontStyles.Bold);
            UiLayout.Fitted(label, wraps: false);
            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            EditorAssetUtils.Wire(frame.gameObject.AddComponent<MesmerPromptView>(), ("lens", lens), ("belt", belt),
                ("lensData", data), ("group", group), ("label", label.GetComponent<LocalizedText>()));
        }

        private static GameObject FlatQuad(Transform parent, string name, Material material, float size)
        {
            GameObject quad = Quad(parent, name, material, size);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // lies on the floor, face up
            return quad;
        }

        private static GameObject Quad(Transform parent, string name, Material material, float size)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.transform.SetParent(parent, false);
            quad.transform.localScale = Vector3.one * size;
            var renderer = quad.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return quad;
        }

        // A thin ring with the ∴ sign inside (one dot on top, two below).
        private static float RingWithGlyph(float u, float v)
        {
            float d = Mathf.Sqrt(u * u + v * v);
            float ring = Mathf.Exp(-Mathf.Pow((d - 0.85f) / 0.05f, 2f));
            float dots = Dot(u, v, 0f, 0.3f) + Dot(u, v, -0.28f, -0.2f) + Dot(u, v, 0.28f, -0.2f);
            return ring + dots;
        }

        // The same ring, crossed out by a diagonal bar, without the ∴.
        private static float RingCrossed(float u, float v)
        {
            float d = Mathf.Sqrt(u * u + v * v);
            float ring = Mathf.Exp(-Mathf.Pow((d - 0.85f) / 0.05f, 2f));
            float bar = d < 0.85f ? Mathf.Exp(-Mathf.Pow((u - v) / 0.09f, 2f)) : 0f;
            return ring + bar;
        }

        private static float Dot(float u, float v, float x, float y) =>
            Mathf.Clamp01((0.13f - Mathf.Sqrt((u - x) * (u - x) + (v - y) * (v - y))) * 30f);
    }
}
