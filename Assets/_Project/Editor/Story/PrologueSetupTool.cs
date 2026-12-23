// Edit-mode tool for ROADMAP 3.7, the prologue. Menu: AXIOM/Setup/23. Add Prologue (Academy).
//   1. "Prologue" root: Lenz (at the lectern), Kessler and his escort (outside the door, hidden), all PrologueActors
//      on the NavMesh; four fixed cut cameras; the PlayableDirector with the Timeline (PrologueTimelineBuilder).
//   2. The controls written in chalk on the blackboard (GDD: the lecture teaches the controls).
//   3. UI: Prologue_Canvas with the dialogue box and the "ENTER  SKIP" hint; a CanvasGroup on the HUD to hide it.
//   4. The Mesmer Lens now starts empty: Lenz's book on Lucian's desk (objective 00, built by step 14 through
//      BuildBook) gives its 3 charges (GadgetGrantOnObjective).
// Run after steps 2, 5, 14 and 22 (step 15 runs it at the end). Saves Academy.unity. Safe to run again.
using System.Linq;
using Axiom.AI.Guard;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.Story;
using Axiom.UI;
using Axiom.World;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Axiom.EditorTools
{
    public static class PrologueSetupTool
    {
        public const string BookObjectiveName = "00_TakeLenzBook";
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string MesmerDataPath = "Assets/_Project/Data/Gadgets/GadgetData_MesmerLens.asset";
        private static readonly Vector3 BookPosition = new Vector3(-5.5f, -0.24f, 10.3f); // on Lucian's desk, tier 2

        // Called by step 14: Lenz's book on Lucian's desk. TAKE LENZ'S LENS hides the lens and completes objective 00.
        public static void BuildBook(Transform amphiGameplay, ObjectiveManager manager, ObjectiveData objective)
        {
            var root = new GameObject("LenzBook") { layer = LayerMask.NameToLayer("Interactable") };
            root.transform.SetParent(amphiGameplay, false);
            root.transform.SetPositionAndRotation(BookPosition, Quaternion.Euler(0f, 8f, 0f));
            KitPlacer.Prop(root.transform, "Book", Vector3.zero, new Vector3(0.24f, 0.05f, 0.17f), "Wood");
            GameObject lens = KitPlacer.Prop(root.transform, "Lens", new Vector3(0.02f, 0.035f, 0f), new Vector3(0.07f, 0.012f, 0.07f), "Concordat");
            var glow = AssetDatabase.LoadAssetAtPath<Material>(LightingSetupTool.LightingFolder + "/M_Lamp_Warm.mat");
            if (glow != null) lens.GetComponent<MeshRenderer>().sharedMaterial = glow;
            // The player's line of sight must end above the desk's collider (its top is 4 cm above the book's centre).
            var focus = new GameObject("Focus").transform;
            focus.SetParent(root.transform, false);
            focus.localPosition = new Vector3(0f, 0.1f, 0f);
            var use = root.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(use, ("objectives", manager), ("objective", objective), ("hideWhenUsed", lens), ("focusPoint", focus));
            WorldPropsBuilder.SetString(use, "promptKey", "prompt.take_lens");
        }

        [MenuItem("AXIOM/Setup/23. Add Prologue (Academy)")]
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
            Transform ui = EditorAssetUtils.FindOrCreateRoot("UI").transform;
            Transform hud = ui.Find("HUD_Canvas");
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            var book = AssetDatabase.LoadAssetAtPath<ObjectiveData>($"Assets/_Project/Data/Objectives/{BookObjectiveName}.asset");
            GameObject lens = GameObject.Find("LenzBook/Lens");
            var mesmer = AssetDatabase.LoadAssetAtPath<GadgetData>(MesmerDataPath);
            if (!player.TryGetComponent(out PlayerInputReader input) || !player.TryGetComponent(out GadgetBelt belt) || hud == null ||
                objectives == null || book == null || lens == null || mesmer == null)
            {
                Debug.LogError("[AXIOM] Player, HUD, objectives, Lenz's book or the Mesmer data missing. Run steps 2, 5, 14 and 22 first.");
                return;
            }

            mesmer.startCharges = 0; // found in Lenz's book
            EditorUtility.SetDirty(mesmer);
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<GadgetGrantOnObjective>(player),
                ("objectives", objectives), ("objective", book), ("belt", belt), ("gadget", mesmer));

            GameObject old = GameObject.Find("Prologue");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject("Prologue").transform;
            int npc = LayerMask.NameToLayer("NPC");
            var cast = new PrologueTimelineBuilder.Cast
            {
                lenz = Actor(root, "Lenz", CharacterModelKit.Professor, FacultyLooks.DressLenz, new Vector3(0f, -2.5f, 2f), 0f, npc, true),
                kessler = Actor(root, "Kessler", CharacterModelKit.Guard, Armed(OfficerLooks.DressKessler), new Vector3(0f, 0f, 22.5f), 180f, npc, false),
                escort = Actor(root, "Escort", CharacterModelKit.Guard, Armed(OfficerLooks.DressGreatcoat), new Vector3(0.8f, 0f, 23.3f), 180f, npc, false),
                camLecture = CutCamera(root, "Cam_Lecture", new Vector3(0f, 0.6f, 13f), new Vector3(0f, -1.3f, 2f)),
                camBoard = CutCamera(root, "Cam_Board", new Vector3(0f, -0.6f, 6.5f), new Vector3(0f, 0.4f, 0.1f)),
                camDoor = CutCamera(root, "Cam_Door", new Vector3(0f, -1.0f, 5f), new Vector3(0f, 1.0f, 19.5f)),
                camLucian = CutCamera(root, "Cam_Lucian", new Vector3(-2f, 0.3f, 14f), new Vector3(-5f, -0.4f, 10.6f)),
                lens = lens,
            };
            BuildBoardText(root);

            Transform oldCanvas = ui.Find("Prologue_Canvas");
            if (oldCanvas != null) Object.DestroyImmediate(oldCanvas.gameObject);
            Canvas canvas = UiKit.ScreenCanvas(ui, "Prologue_Canvas", 5);
            cast.dialogue = BuildDialogueBox(canvas.transform, out GameObject skipHint);
            // The overheard conversation in the meeting room (step 14) shares this box; it stops when its officer is alarmed.
            Transform officer = EditorAssetUtils.FindOrCreateRoot("NPCs").transform.Find(GuardSetupTool.MeetingOfficerName);
            foreach (var talk in Object.FindObjectsByType<OverheardConversation>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                EditorAssetUtils.Wire(talk, ("view", cast.dialogue), ("guard", officer != null ? officer.GetComponent<GuardBrain>() : null));

            var directorGo = new GameObject("Director");
            directorGo.transform.SetParent(root, false);
            var director = directorGo.AddComponent<PlayableDirector>();
            director.playOnAwake = false;
            director.extrapolationMode = DirectorWrapMode.None;
            PrologueTimelineBuilder.Build(director, cast);

            var skip = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Data/Input/InputSystem_Actions.inputactions")
                .OfType<InputActionReference>().FirstOrDefault(r => r.action != null && r.action.name == "Submit");
            var prologue = directorGo.AddComponent<PrologueDirector>();
            EditorAssetUtils.Wire(prologue, ("director", director), ("objectives", objectives), ("firstObjective", book),
                ("playerInput", input), ("hud", EditorAssetUtils.GetOrAdd<CanvasGroup>(hud.gameObject)), ("skip", skip),
                ("skipHint", skipHint));
            EditorAssetUtils.WireArray(prologue, "actors", new Object[] { cast.lenz, cast.kessler, cast.escort });
            EditorAssetUtils.WireArray(prologue, "showWhenDone", new Object[] { lens });

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log($"[AXIOM] Prologue added: Lenz, Kessler and escort, 4 cut cameras, {PrologueTimelineBuilder.Duration:0} s Timeline, dialogue box, chalk controls, lens in the book.");
        }

        // Kessler and his escort carry the Concordat's weapons on their belts.
        private static System.Action<Animator> Armed(System.Action<Animator> dress) => model =>
        {
            dress(model);
            GuardArmory.Equip(model);
        };

        private static GameObject Actor(Transform parent, string name, CharacterModelKit.CharacterLook look,
            System.Action<Animator> dress, Vector3 position, float yaw, int layer, bool active)
        {
            var root = new GameObject(name) { layer = layer };
            root.transform.SetParent(parent, false);
            root.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            Animator animator = CharacterModelKit.AddModel(root.transform, look, layer);
            if (animator != null) dress(animator);
            var agent = root.AddComponent<NavMeshAgent>();
            agent.radius = 0.3f;
            agent.height = 1.8f;
            agent.acceleration = 8f;
            agent.angularSpeed = 300f;
            agent.stoppingDistance = 0.2f;
            agent.avoidancePriority = 30;
            EditorAssetUtils.Wire(root.AddComponent<PrologueActor>(), ("agent", agent));
            if (animator != null) EditorAssetUtils.Wire(root.AddComponent<Axiom.AI.NavAgentAnimator>(), ("agent", agent), ("animator", animator));
            root.SetActive(active);
            return root;
        }

        // A fixed shot: no Follow or LookAt, just a position and the rotation towards one point. Inactive until the
        // Timeline switches it on; its priority beats the follow camera.
        private static GameObject CutCamera(Transform parent, string name, Vector3 position, Vector3 lookAt)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt - position));
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Priority = 100;
            LensSettings lens = cam.Lens;
            lens.FieldOfView = 50f;
            lens.NearClipPlane = 0.1f;
            cam.Lens = lens;
            go.SetActive(false);
            return go;
        }

        // GDD: "the controls are taught on the blackboard during the lecture". Chalk-coloured text on the slate's
        // lower band, facing the students (+Z).
        private static void BuildBoardText(Transform root)
        {
            var go = new GameObject("Blackboard_Controls");
            go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(new Vector3(0f, -0.38f, 0.17f), Quaternion.Euler(0f, 180f, 0f));
            var text = go.AddComponent<TextMeshPro>();
            text.font = TMP_Settings.defaultFontAsset;
            UiKit.Localized(text, "board.controls");
            text.fontSize = 1.6f;
            text.enableAutoSizing = true;
            text.fontSizeMin = 0.6f;
            text.textWrappingMode = TextWrappingModes.NoWrap; // the two lines of the table stay two lines in every language
            text.fontSizeMax = 1.6f;
            text.alignment = TextAlignmentOptions.Center;
            text.color = new Color(0.92f, 0.9f, 0.82f, 0.9f);
            text.rectTransform.sizeDelta = new Vector2(7.6f, 0.65f);
        }

        private static DialogueBoxView BuildDialogueBox(Transform canvas, out GameObject skipHint)
        {
            var bottom = new Vector2(0.5f, 0f);
            UnityEngine.UI.Image frame = UiKit.Image(canvas, "DialogueBox", UiKit.Gold);
            UiKit.Place(frame.rectTransform, bottom, bottom, new Vector2(0f, 70f), Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Ink, 3f, new RectOffset(34, 34, 20, 24), 8f, fixedWidth: 900f); // grows upwards
            UiSkin.Card(frame, box);
            TextMeshProUGUI speaker = UiKit.LocalText(box.transform, "Speaker", "", 24f, UiKit.Gold, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UiLayout.Fitted(speaker, wraps: false);
            TextMeshProUGUI line = UiKit.LocalText(box.transform, "Line", "", 28f, UiKit.Paper, TextAlignmentOptions.MidlineLeft);
            UiLayout.Fitted(line, wraps: true);
            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.interactable = false;
            group.blocksRaycasts = false;
            var view = frame.gameObject.AddComponent<DialogueBoxView>();
            EditorAssetUtils.Wire(view, ("group", group), ("speakerLabel", speaker.GetComponent<LocalizedText>()),
                ("lineLabel", line.GetComponent<LocalizedText>()));

            var corner = new Vector2(1f, 0f);
            TextMeshProUGUI hint = UiKit.LocalText(canvas, "SkipHint", "prompt.skip", 20f, UiKit.Paper, TextAlignmentOptions.BottomRight, FontStyles.Bold);
            UiKit.Place(hint.rectTransform, corner, corner, new Vector2(-40f, 24f), new Vector2(460f, 32f));
            skipHint = hint.gameObject;
            skipHint.SetActive(false);
            return view;
        }
    }
}
