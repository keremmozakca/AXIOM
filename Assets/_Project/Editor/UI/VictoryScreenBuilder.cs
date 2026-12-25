// Edit-mode tool. Menu: AXIOM/Setup/16. Add Victory Screen (Academy).
// GDD: "Victory: a newspaper-headline style stats screen". Builds it into the existing Menu_Canvas (the HUD tool
// keeps an existing UI, so this adds to it): a slightly tilted front page of THE ALDENMOOR HERALD with the
// headline, the run's numbers, a red stamp with the title and two buttons. Adds RunStats to "Systems" and wires
// it. Safe to run again (the old page is replaced). Saves Academy.unity.
using Axiom.AI;
using Axiom.Core;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axiom.EditorTools
{
    public static class VictoryScreenBuilder
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string PanelName = "VictoryScreen";

        [MenuItem("AXIOM/Setup/16. Add Victory Screen (Academy)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            GameObject systems = EditorAssetUtils.FindOrCreateRoot("Systems");
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            Transform menus = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("Menu_Canvas");
            var eventSystem = Object.FindFirstObjectByType<EventSystem>();
            if (!systems.TryGetComponent(out GameStateManager gameState) || !systems.TryGetComponent(out CheckpointManager checkpoints)
                || !systems.TryGetComponent(out AlertLevelManager alertLevel) || !player.TryGetComponent(out PlayerTakedown takedown)
                || !player.TryGetComponent(out GadgetBelt belt) || menus == null || eventSystem == null)
            {
                Debug.LogError("[AXIOM] Victory screen needs the game state, checkpoints, music (alert level), takedown, " +
                               "gadget belt and menus. Run setup steps 5, 7, 10 and 13 first.");
                return;
            }

            var stats = EditorAssetUtils.GetOrAdd<RunStats>(systems);
            EditorAssetUtils.Wire(stats, ("checkpoints", checkpoints), ("objectives", Object.FindFirstObjectByType<Axiom.Core.Objectives.ObjectiveManager>()), ("alertLevel", alertLevel), ("takedown", takedown), ("belt", belt));

            Transform old = menus.Find(PanelName);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            BuildPage(menus, gameState, stats, eventSystem);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Victory screen and run stats added.");
        }

        private static void BuildPage(Transform menus, GameStateManager gameState, RunStats stats, EventSystem eventSystem)
        {
            var centre = new Vector2(0.5f, 0.5f);
            var top = new Vector2(0.5f, 1f);

            UnityEngine.UI.Image dim = UiKit.Image(menus, PanelName, new Color(0.05f, 0.06f, 0.1f, 0.92f), raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f; // hidden in edit mode too, so the Game view is clear

            UnityEngine.UI.Image page = UiKit.Image(dim.transform, "FrontPage", UiKit.Paper);
            UiKit.Place(page.rectTransform, centre, centre, Vector2.zero, new Vector2(960f, 800f));
            UiSkin.Dress(page, "UI_Paper");
            page.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -1.5f);
            Transform p = page.transform;

            Text(p, "Masthead", "victory.masthead", 46f, UiKit.Ink, FontStyles.Normal, top, new Vector2(0f, -24f), new Vector2(880f, 66f), font: UiFont.Newspaper);
            Rule(p, "Rule_Top", -92f, 4f);
            Text(p, "Dateline", "victory.dateline", 18f, UiKit.Ink, FontStyles.Italic, top,
                new Vector2(0f, -100f), new Vector2(880f, 28f));
            Rule(p, "Rule_Under", -132f, 2f);
            Text(p, "Headline", "victory.headline", 54f, UiKit.Ink, FontStyles.Bold, top, new Vector2(0f, -150f),
                new Vector2(900f, 130f));
            Text(p, "Subhead", "victory.subhead", 30f, UiKit.Blood, FontStyles.Italic, top, new Vector2(0f, -285f),
                new Vector2(880f, 44f));
            Rule(p, "Rule_Stats", -345f, 2f);

            string[] names = { "victory.time", "victory.alarms", "victory.takedowns", "victory.gadgets" };
            var values = new TextMeshProUGUI[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                float y = -370f - i * 56f;
                Text(p, $"Stat_{i}_Name", names[i], 28f, UiKit.Ink, FontStyles.Normal, top, new Vector2(-190f, y), new Vector2(500f, 48f),
                    TextAlignmentOptions.Left);
                values[i] = Number(p, $"Stat_{i}_Value", 30f, UiKit.Ink, FontStyles.Bold, top, new Vector2(110f, y), new Vector2(100f, 48f),
                    TextAlignmentOptions.Right);
            }

            // The red stamp with the title, tilted the other way.
            UnityEngine.UI.Image stampFrame = UiSkin.Dress(UiKit.Image(p, "Stamp", Color.white), "UI_Stamp", UiKit.Blood);
            UiKit.Place(stampFrame.rectTransform, top, top, new Vector2(320f, -430f), new Vector2(230f, 105f));
            stampFrame.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 8f);
            UnityEngine.UI.Image stampInside = UiKit.Image(stampFrame.transform, "Inside", Color.clear);
            UiKit.Stretch(stampInside.rectTransform, 6f);
            TextMeshProUGUI stamp = UiKit.LocalText(stampInside.transform, "Title", "victory.ghost", 42f, UiKit.Blood, font: UiFont.Typewriter);
            UiKit.Stretch(stamp.rectTransform, 8f);
            stamp.textWrappingMode = TextWrappingModes.NoWrap;
            TextMeshProUGUI titleLine = Text(p, "TitleLine", "", 20f, UiKit.Ink, FontStyles.Italic, top, new Vector2(320f, -562f),
                new Vector2(260f, 60f));

            UnityEngine.UI.Button again = UiKit.Button(p, "PlayAgainButton", "menu.play_again");
            UiKit.Place((RectTransform)again.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-215f, 40f), new Vector2(400f, 64f));
            UnityEngine.UI.Button menu = UiKit.Button(p, "MainMenuButton", "menu.main_menu");
            UiKit.Place((RectTransform)menu.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(215f, 40f), new Vector2(400f, 64f));

            var view = dim.gameObject.AddComponent<VictoryView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", again), ("eventSystem", eventSystem),
                ("gameState", gameState), ("stats", stats), ("timeLabel", values[0]), ("detectionsLabel", values[1]),
                ("takedownsLabel", values[2]), ("gadgetsLabel", values[3]), ("titleStamp", stamp.GetComponent<LocalizedText>()),
                ("titleLine", titleLine.GetComponent<LocalizedText>()),
                ("playAgainButton", again), ("mainMenuButton", menu));
        }

        private static TextMeshProUGUI Number(Transform parent, string name, float size, Color colour, FontStyles style,
            Vector2 anchor, Vector2 position, Vector2 boxSize, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI label = UiKit.Text(parent, name, "0", size, colour, alignment, style);
            UiKit.Place(label.rectTransform, anchor, anchor, position, boxSize);
            return label;
        }

        private static TextMeshProUGUI Text(Transform parent, string name, string key, float size, Color colour, FontStyles style,
            Vector2 anchor, Vector2 position, Vector2 boxSize, TextAlignmentOptions alignment = TextAlignmentOptions.Center,
            UiFont font = UiFont.Auto)
        {
            TextMeshProUGUI label = UiKit.LocalText(parent, name, key, size, colour, alignment, style, font);
            UiKit.Place(label.rectTransform, anchor, anchor, position, boxSize);
            return label;
        }

        private static void Rule(Transform parent, string name, float y, float thickness)
        {
            UnityEngine.UI.Image line = UiKit.Image(parent, name, UiKit.Ink);
            var top = new Vector2(0.5f, 1f);
            UiKit.Place(line.rectTransform, top, top, new Vector2(0f, y), new Vector2(880f, thickness));
        }
    }
}
