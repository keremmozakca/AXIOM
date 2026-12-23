// Edit-mode tool for INNOVATION_PLAN I5. Menu: AXIOM/Setup/28. Add Gadget Use (Academy).
//   1. "Pickups": the spare gadgets of the level, each in an open case (PROP_GadgetCase) with a small lamp. The table
//      Spares below is the balance: which gadget, where, turned which way.
//   2. Player: GadgetAnimator (throw and place animations, the resonator in his right hand), SlowMotion (Mesmer order)
//      and the wall mask of PlayerTakedown.
//   3. HUD: the usage hint above the gadget wheel; the hint texts live in the GadgetData assets.
// Run after steps 7, 8, 18, 19 and 22 (step 15 does). Saves Academy.unity. Safe to run again.
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class GadgetUseSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string DataFolder = "Assets/_Project/Data/Gadgets/GadgetData_";
        private const string Resonator = "AcousticResonator", Volta = "VoltaTrap", Mesmer = "MesmerLens";

        // yaw 0 = the open side of the case looks north (+Z). World positions.
        private static readonly (string name, string gadget, Vector3 position, float yaw)[] Spares =
        {
            ("Pickup_Resonator_Courtyard_W", Resonator, new Vector3(-18f, 0f, 30f), 90f),
            ("Pickup_Resonator_Courtyard_E", Resonator, new Vector3(18f, 0f, 42f), 180f),
            ("Pickup_Resonator_Library", Resonator, new Vector3(-15.4f, 0f, 72.5f), 90f),             // the west alcove
            ("Pickup_Volta_Archive", Volta, new Vector3(5.2f, 0f, 96f), 180f),                        // the last room before the Laboratory
            ("Pickup_Resonator_Tower", Resonator, TowerBuilder.Offset + new Vector3(11.2f, 0f, 148.6f), 180f),
            ("Pickup_Volta_Tower", Volta, TowerBuilder.Offset + new Vector3(4.5f, TowerBuilder.Gallery1, 149f), 180f),
        };

        private static readonly (string gadget, string hint)[] Hints =
        {
            (Resonator, "Hold [RMB] to aim, [LMB] to throw. Guards inside the ring walk over to the sound."),
            (Volta, "Hold [RMB] to see the spot, [LMB] to set it. A guard who steps in falls and lies there for a while. It also opens electric door panels."),
            (Mesmer, "[Q] while a guard looks at you, before he raises the alarm: he sleeps. With [RMB] held he goes to search where you aim."),
        };

        [MenuItem("AXIOM/Setup/28. Add Gadget Use (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            Animator animator = player.GetComponentInChildren<Animator>();
            if (hud == null || animator == null || !player.TryGetComponent(out GadgetBelt belt) || !player.TryGetComponent(out MesmerLens lens) ||
                !player.TryGetComponent(out ResonatorThrower thrower) || !player.TryGetComponent(out VoltaPlacer placer))
            {
                Debug.LogError("[AXIOM] HUD, player body or a gadget missing. Run setup steps 5, 7, 8, 18 and 22 first.");
                return;
            }

            WriteHints();
            BuildSpares();

            Transform hand = GuardArmory.InRightHand(animator, "Resonator_InHand", 0.09f); // the grip is below its middle
            ResonatorPrefabBuilder.BuildModel(hand);
            hand.gameObject.SetActive(false);
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<GadgetAnimator>(player), ("animator", animator), ("thrower", thrower),
                ("placer", placer), ("heldResonator", hand.gameObject));
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<SlowMotion>(player), ("lens", lens));
            EditorAssetUtils.SetInt(player.GetComponent<PlayerTakedown>(), "blockingLayers", LayerMask.GetMask("Environment", "VisionBlocker"));
            BuildHint(hud, belt);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Gadget use added: {Spares.Length} spares, throw and place animation, HUD hints, slow motion.");
        }

        private static GadgetData Data(string gadget) => AssetDatabase.LoadAssetAtPath<GadgetData>($"{DataFolder}{gadget}.asset");

        // Only fills an empty text, so a text edited in the Inspector is kept. (The old Volta text named 7 seconds, which is
        // only true on Normal.)
        private static void WriteHints()
        {
            foreach ((string gadget, string hint) in Hints)
            {
                GadgetData data = Data(gadget);
                if (data == null || !string.IsNullOrEmpty(data.usageHint) && !data.usageHint.Contains("7 seconds")) continue;
                data.usageHint = hint;
                EditorUtility.SetDirty(data);
            }
            AssetDatabase.SaveAssets();
        }

        private static void BuildSpares()
        {
            Transform root = EditorAssetUtils.FindOrCreateRoot("Pickups").transform;
            for (int i = root.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.GetChild(i).gameObject);
            var audioPool = Object.FindFirstObjectByType<AudioOneShotPool>();
            var sound = SoundLibraryBuilder.Set("SS_GadgetTake", "World/metalLatch", 0.7f, 1.2f, 1.35f, 1f, 10f);
            Physics.SyncTransforms();
            int environment = LayerMask.GetMask("Environment");

            foreach ((string name, string gadget, Vector3 position, float yaw) in Spares)
            {
                if (Physics.CheckBox(position + Vector3.up * 0.4f, new Vector3(0.24f, 0.3f, 0.24f), Quaternion.Euler(0f, yaw, 0f), environment))
                    Debug.LogWarning($"[AXIOM] {name}: the case stands inside something at {position}.");
                if (!Physics.Raycast(position + Vector3.up * 0.4f, Vector3.down, 0.5f, environment))
                    Debug.LogWarning($"[AXIOM] {name}: no floor under the case at {position}.");

                var spare = new GameObject(name) { layer = LayerMask.NameToLayer("Interactable") };
                spare.transform.SetParent(root, false);
                spare.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
                PropKit.Place(spare.transform, "PROP_GadgetCase", Vector3.zero);

                var content = new GameObject("Content") { layer = spare.layer };
                content.transform.SetParent(spare.transform, false);
                content.transform.localPosition = Vector3.up * 0.045f; // on the velvet
                if (gadget == Resonator) StandResonator(content.transform);
                else PropKit.Place(content.transform, "PROP_VoltaTrap", Vector3.zero);
                AddLamp(content.transform, gadget == Volta ? LabLightsBuilder.TeslaBlue : UiKit.Gold);

                var trigger = spare.AddComponent<SphereCollider>();
                trigger.isTrigger = true;
                trigger.radius = 0.9f;
                trigger.center = new Vector3(0f, 0.6f, 0f);
                EditorAssetUtils.Wire(spare.AddComponent<Pickup>(), ("gadget", Data(gadget)), ("content", content),
                    ("audioPool", audioPool), ("takeSound", sound));
            }
        }

        // It leans back against the lid, the prongs up.
        private static void StandResonator(Transform content)
        {
            GameObject model = ResonatorPrefabBuilder.BuildModel(content);
            if (model == null) return;
            model.transform.localScale = Vector3.one * 1.25f;
            model.transform.localPosition = new Vector3(0f, 0.165f, -0.05f);
            model.transform.localRotation = Quaternion.Euler(-12f, 0f, 0f) * model.transform.localRotation;
        }

        // A small lamp in the lid, so that a spare is noticed in the dark. It goes out with the gadget.
        private static void AddLamp(Transform content, Color colour)
        {
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(content, false);
            lamp.transform.localPosition = new Vector3(0f, 0.42f, 0.12f);
            lamp.type = LightType.Point;
            lamp.color = colour;
            lamp.intensity = 1.6f;
            lamp.range = 1.8f;
            lamp.shadows = LightShadows.None;
        }

        private static void BuildHint(Transform hud, GadgetBelt belt)
        {
            Transform old = hud.Find("GadgetHint");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var corner = new Vector2(1f, 0f);
            UnityEngine.UI.Image frame = UiKit.Image(hud, "GadgetHint", UiKit.Brass);
            UiKit.Place(frame.rectTransform, corner, corner, new Vector2(-48f, 232f), new Vector2(460f, 104f));
            UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", UiKit.Ink);
            UiKit.Stretch(box.rectTransform, 3f);
            TextMeshProUGUI label = UiKit.Text(box.transform, "Label", "", 19f, UiKit.Paper, TextAlignmentOptions.MidlineLeft);
            UiKit.Stretch(label.rectTransform, 12f);
            label.enableAutoSizing = true;
            label.fontSizeMin = 15f;
            label.fontSizeMax = 20f;
            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            EditorAssetUtils.Wire(frame.gameObject.AddComponent<GadgetHintView>(), ("belt", belt),
                ("objectives", Object.FindFirstObjectByType<ObjectiveManager>()), ("group", group), ("label", label));
        }
    }
}
