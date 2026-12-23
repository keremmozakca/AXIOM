// Builds the HUD parts of setup step 14 under UI/HUD_Canvas:
//   ObjectivePanel (top left): a dark ink card with a brass edge, "OBJECTIVE" and the typed objective text.
//   InteractPrompt (lower middle): same frame as the takedown prompt, "HOLD [E]   <verb>".
//   NoteView (middle): a paper card for the text of Lenz's notes (BuildNoteView, called before the zone gameplay).
// Both are rebuilt on every run.
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class ObjectiveHudBuilder
    {
        public static void Build(ObjectiveManager manager, PlayerInteractor interactor)
        {
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            if (hud == null)
            {
                Debug.LogWarning("[AXIOM] No UI/HUD_Canvas. Run setup step 5, then this step again.");
                return;
            }
            BuildObjectivePanel(hud, manager);
            BuildInteractPrompt(hud, interactor);
        }

        private static void BuildObjectivePanel(Transform hud, ObjectiveManager manager)
        {
            Remove(hud, "ObjectivePanel");
            var topLeft = new Vector2(0f, 1f);
            Image edge = UiKit.Image(hud, "ObjectivePanel", UiKit.Brass);
            UiKit.Place(edge.rectTransform, topLeft, topLeft, new Vector2(36f, -36f), new Vector2(600f, 132f));
            Image card = UiKit.Image(edge.transform, "Card", new Color(0.09f, 0.1f, 0.13f, 0.82f));
            UiKit.Stretch(card.rectTransform, 2f);

            TextMeshProUGUI header = UiKit.LocalText(card.transform, "Header", "hud.objective", 17f, UiKit.Gold,
                TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UiKit.Place(header.rectTransform, topLeft, topLeft, new Vector2(18f, -10f), new Vector2(520f, 24f));
            header.characterSpacing = 8f;
            TextMeshProUGUI body = UiKit.LocalText(card.transform, "Text", "", 21f, UiKit.Paper,
                TextAlignmentOptions.TopLeft);
            UiKit.Place(body.rectTransform, topLeft, topLeft, new Vector2(18f, -38f), new Vector2(564f, 88f));
            body.textWrappingMode = TextWrappingModes.Normal;

            var group = edge.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            EditorAssetUtils.Wire(edge.gameObject.AddComponent<ObjectiveTextView>(),
                ("objectives", manager), ("label", body.GetComponent<LocalizedText>()), ("group", group));
        }

        private static void BuildInteractPrompt(Transform hud, PlayerInteractor interactor)
        {
            Remove(hud, "InteractPrompt");
            var bottom = new Vector2(0.5f, 0f);
            Image frame = UiKit.Image(hud, "InteractPrompt", UiKit.Gold);
            UiKit.Place(frame.rectTransform, bottom, bottom, new Vector2(0f, 160f), new Vector2(420f, 52f));
            Image box = UiKit.Image(frame.transform, "Box", UiKit.Ink);
            UiKit.Stretch(box.rectTransform, 3f);
            TextMeshProUGUI label = UiKit.LocalText(box.transform, "Label", "", 24f, UiKit.Paper,
                TextAlignmentOptions.Center, FontStyles.Bold);
            UiKit.Stretch(label.rectTransform);

            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            EditorAssetUtils.Wire(frame.gameObject.AddComponent<InteractPromptView>(),
                ("interactor", interactor), ("group", group), ("label", label.GetComponent<LocalizedText>()));
        }

        public static NoteView BuildNoteView()
        {
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            if (hud == null) return null;
            Remove(hud, "NoteView");
            var centre = new Vector2(0.5f, 0.5f);
            Image edge = UiKit.Image(hud, "NoteView", UiKit.Brass);
            UiKit.Place(edge.rectTransform, centre, centre, new Vector2(0f, -40f), new Vector2(760f, 240f));
            Image paper = UiKit.Image(edge.transform, "Paper", UiKit.Paper);
            UiKit.Stretch(paper.rectTransform, 4f);
            TextMeshProUGUI title = UiKit.LocalText(paper.transform, "Title", "", 24f, UiKit.Ink, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UiKit.Stretch(title.rectTransform, 22f);
            TextMeshProUGUI body = UiKit.LocalText(paper.transform, "Body", "", 24f, UiKit.Ink, TextAlignmentOptions.TopLeft, FontStyles.Italic);
            UiKit.Stretch(body.rectTransform, 22f);
            body.rectTransform.offsetMax = new Vector2(-22f, -60f);
            body.textWrappingMode = TextWrappingModes.Normal;
            var group = edge.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            var view = edge.gameObject.AddComponent<NoteView>();
            EditorAssetUtils.Wire(view, ("group", group), ("titleLabel", title.GetComponent<LocalizedText>()),
                ("bodyLabel", body.GetComponent<LocalizedText>()));
            return view;
        }

        private static void Remove(Transform parent, string name)
        {
            Transform old = parent.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
        }
    }
}
