// Edit-mode tool for INNOVATION_PLAN P3. Menu: AXIOM/Setup/31. Add Hiding Bodies (Academy).
//   1. Player: PlayerBodyDrag, the "Drag" state of his Animator (DragStateBuilder) and PlayerDragPose on his body.
//   2. "HidingPlaces": the canvas sheets a knocked-out guard can be put under. The table Places below is the balance: one body
//      per sheet, one or two sheets per zone, all beside the guards' rounds and not on them.
//   3. HUD: the hint while he drags (hint.body in AXIOM_Texts.csv). The interact prompt is wired here too.
//   4. The scraping sound of the boots (NoiseType.Drag).
// The guards' side (GuardBody) is part of their prefab: step 4. Run after steps 4, 8, 11 and 14 (step 15 does), before 29.
// Saves Academy.unity. Safe to run again.
using Axiom.Audio;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class BodyHidingSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string MovementSettingsPath = "Assets/_Project/Data/Player/PlayerMovementSettings.asset";
        private const string RootName = "HidingPlaces";
        private const float Gallery = LibraryBuilder.GalleryHeight, TowerGallery = TowerBuilder.Gallery1;

        // yaw 0 = the sheet lies along north-south (Z), 90 = east-west. World positions, on the floor.
        private static readonly (string name, Vector3 position, float yaw)[] Places =
        {
            ("Canvas_GrandCorridor", new Vector3(-18.6f, 0f, 21.3f), 90f),
            ("Canvas_EastCorridor", new Vector3(15.8f, 0.02f, -10.4f), 0f),           // past the meeting room door; its edge lies on the carpet
            ("Canvas_Theatre", new Vector3(-33.8f, 0f, 18f), 0f),                     // outside, left of the west door
            ("Canvas_Courtyard_WestArcade", new Vector3(-19f, 0f, 45f), 0f),
            ("Canvas_Courtyard_Crates", new Vector3(14.7f, 0f, 50.8f), 0f),
            ("Canvas_Library_Alcove", new Vector3(-14.6f, 0f, 76.5f), 90f),
            ("Canvas_Library_Gallery", new Vector3(12.4f, Gallery, 83.7f), 90f),
            ("Canvas_Lab_NorthEast", new Vector3(15f, 0f, 115.2f), 0f),
            ("Canvas_Lab_SouthWest", new Vector3(-7f, 0f, 100.7f), 0f),
            ("Canvas_ServiceWalk", new Vector3(17.2f, 0f, 100.2f), 0f),
            ("Canvas_Tower_Ground", TowerBuilder.Offset + new Vector3(7.6f, 0f, 148.7f), 90f),
            ("Canvas_Tower_Gallery", TowerBuilder.Offset + new Vector3(8.4f, TowerGallery, 148.8f), 90f),
        };

        [MenuItem("AXIOM/Setup/31. Add Hiding Bodies (Academy)")]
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
            var movement = AssetDatabase.LoadAssetAtPath<PlayerMovementSettings>(MovementSettingsPath);
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(CharacterAnimatorBuilder.PlayerControllerPath);
            var noiseSounds = Object.FindFirstObjectByType<NoiseSoundPlayer>();
            var prompt = Object.FindFirstObjectByType<InteractPromptView>();
            if (hud == null || animator == null || controller == null || noiseSounds == null || prompt == null ||
                !DragStateBuilder.Add(controller, movement.dragSpeed))
            {
                Debug.LogError("[AXIOM] HUD, player body, interact prompt or sounds missing. Run setup steps 5, 8, 11 and 14 first.");
                return;
            }

            var drag = EditorAssetUtils.GetOrAdd<PlayerBodyDrag>(player);
            EditorAssetUtils.Wire(drag, ("input", player.GetComponent<PlayerInputReader>()), ("motor", player.GetComponent<PlayerMotor>()),
                ("stance", player.GetComponent<PlayerStance>()), ("health", player.GetComponent<PlayerHealth>()));
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<PlayerDragPose>(animator.gameObject), ("animator", animator), ("drag", drag));
            EditorAssetUtils.Wire(prompt, ("drag", drag));
            BuildHint(hud, drag);
            AudioSetupTool.WireNoiseSounds(noiseSounds, SoundLibraryBuilder.Build());
            BuildPlaces();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[AXIOM] Hiding bodies added: {Places.Length} canvas sheets, the drag state, prompt, hint and sound.");
        }

        private static void BuildPlaces()
        {
            Transform root = EditorAssetUtils.FindOrCreateRoot(RootName).transform;
            for (int i = root.childCount - 1; i >= 0; i--) Object.DestroyImmediate(root.GetChild(i).gameObject);
            var pool = Object.FindFirstObjectByType<AudioOneShotPool>();
            SoundSet sound = SoundLibraryBuilder.Set("SS_CanvasCover", "World/canvas_cover_", 0.8f, 0.95f, 1.05f, 1f, 14f);
            Physics.SyncTransforms();
            int environment = LayerMask.GetMask("Environment", "VisionBlocker");

            foreach ((string name, Vector3 position, float yaw) in Places)
            {
                Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
                if (Physics.CheckBox(position + Vector3.up * 0.5f, new Vector3(0.6f, 0.4f, 1.1f), turn, environment))
                    Debug.LogWarning($"[AXIOM] {name}: the canvas lies in something at {position}.");
                if (!Physics.Raycast(position + Vector3.up * 0.4f, Vector3.down, 0.5f, environment))
                    Debug.LogWarning($"[AXIOM] {name}: no floor under the canvas at {position}.");
                if (!NavMesh.SamplePosition(position, out _, 1.2f, NavMesh.AllAreas))
                    Debug.LogWarning($"[AXIOM] {name}: nobody can walk to the canvas at {position}.");

                var sheet = new GameObject(name) { layer = LayerMask.NameToLayer("Interactable") };
                sheet.transform.SetParent(root, false);
                sheet.transform.SetPositionAndRotation(position, turn);
                GameObject flat = Look(sheet.transform, "Flat", "PROP_Canvas_Flat");
                GameObject covered = Look(sheet.transform, "Covered", "PROP_Canvas_Covered");
                var solid = covered.AddComponent<BoxCollider>(); // nobody walks through the body
                solid.center = new Vector3(0f, 0.17f, 0f);
                solid.size = new Vector3(0.7f, 0.34f, 1.8f);
                covered.SetActive(false);
                EditorAssetUtils.Wire(sheet.AddComponent<HidingPlace>(), ("flat", flat), ("covered", covered),
                    ("audioPool", pool), ("coverSound", sound));
            }
        }

        private static GameObject Look(Transform sheet, string name, string prop)
        {
            var look = new GameObject(name) { layer = sheet.gameObject.layer };
            look.transform.SetParent(sheet, false);
            if (PropKit.Place(look.transform, prop, Vector3.zero) == null)
                Debug.LogWarning($"[AXIOM] Prop {prop} is missing: run Tools/blender/build_interior_props.py.");
            return look;
        }

        // Bottom left, above the health bar: the middle of the screen belongs to the body.
        private static void BuildHint(Transform hud, PlayerBodyDrag drag)
        {
            Transform old = hud.Find("BodyHint");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Vector2 corner = Vector2.zero;
            UnityEngine.UI.Image frame = UiKit.Image(hud, "BodyHint", UiKit.Brass);
            UiKit.Place(frame.rectTransform, corner, corner, new Vector2(48f, 142f), Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Ink, 3f, new RectOffset(24, 24, 14, 14), fixedWidth: 520f);
            UiSkin.Card(frame, box, 0.95f);
            TextMeshProUGUI label = UiKit.LocalText(box.transform, "Label", "", 19f, UiKit.Paper, TextAlignmentOptions.MidlineLeft);
            UiLayout.Fitted(label, wraps: true);
            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            EditorAssetUtils.Wire(frame.gameObject.AddComponent<BodyHintView>(), ("drag", drag), ("group", group),
                ("label", label.GetComponent<LocalizedText>()), ("difficulty", DifficultySetupTool.LoadOrCreateSettings()));
        }
    }
}
