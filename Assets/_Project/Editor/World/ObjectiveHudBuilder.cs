// Builds the HUD parts of setup step 14 under UI/HUD_Canvas:
//   AlertLevel (top centre): the alarm eye (AlertIndicatorBuilder).
//   ObjectivePanel (top left): a dark card with a brass edge, "OBJECTIVE" and the typed objective text.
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
            AlertIndicatorBuilder.Build(hud);
        }

        private static void BuildObjectivePanel(Transform hud, ObjectiveManager manager)
        {
            Remove(hud, "ObjectivePanel");
            var topLeft = new Vector2(0f, 1f);
            Image edge = UiKit.Image(hud, "ObjectivePanel", UiKit.Brass);
            UiKit.Place(edge.rectTransform, topLeft, topLeft, new Vector2(36f, -36f), Vector2.zero);
            Image card = UiLayout.FitBox(edge, new Color(0.09f, 0.1f, 0.13f, 0.82f), 2f, new RectOffset(24, 24, 16, 18), 4f, fixedWidth: 600f, name: "Card");
            UiSkin.Card(edge, card, 0.92f);

            TextMeshProUGUI header = UiKit.LocalText(card.transform, "Header", "hud.objective", 17f, UiKit.Gold,
                TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UiLayout.Fitted(header, wraps: false);
            header.characterSpacing = 8f;
            TextMeshProUGUI body = UiKit.LocalText(card.transform, "Text", "", 21f, UiKit.Paper,
                TextAlignmentOptions.TopLeft);
            UiLayout.Fitted(body, wraps: true); // the box grows downwards with the lines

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
            UiKit.Place(frame.rectTransform, bottom, bottom, new Vector2(0f, 160f), Vector2.zero);
            Image box = UiLayout.FitBox(frame, UiKit.Ink, 3f, new RectOffset(28, 28, 6, 6), minWidth: 360f, minHeight: 56f);
            UiSkin.Card(frame, box);
            TextMeshProUGUI label = UiKit.LocalText(box.transform, "Label", "", 24f, UiKit.Paper,
                TextAlignmentOptions.Center, FontStyles.Bold);
            UiLayout.Fitted(label, wraps: false);

            var group = frame.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            EditorAssetUtils.Wire(frame.gameObject.AddComponent<InteractPromptView>(),
                ("interactor", interactor), ("drag", EditorAssetUtils.GetOrAdd<PlayerBodyDrag>(interactor.gameObject)),
                ("group", group), ("label", label.GetComponent<LocalizedText>()));
        }

        public static NoteView BuildNoteView()
        {
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            if (hud == null) return null;
            Remove(hud, "NoteView");
            var centre = new Vector2(0.5f, 0.5f);
            Image edge = UiKit.Image(hud, "NoteView", UiKit.Brass);
            UiKit.Place(edge.rectTransform, centre, centre, new Vector2(0f, -40f), Vector2.zero);
            Image paper = UiLayout.FitBox(edge, UiKit.Paper, 4f, new RectOffset(72, 72, 58, 66), 14f, fixedWidth: 860f, name: "Paper");
            UiSkin.Dress(paper, "UI_Paper");
            UiSkin.Overlay(paper.transform, "Leaves", "UI_LeafFrame", new Color(0.45f, 0.33f, 0.16f, 0.4f), 0.4f, 20f);
            Image seal = UiSkin.Overlay(edge.transform, "Seal", "UI_Seal");
            UiKit.Place(seal.rectTransform, new Vector2(1f, 0f), new Vector2(0.5f, 0.5f), new Vector2(-66f, 26f), new Vector2(112f, 112f));
            TextMeshProUGUI title = UiKit.LocalText(paper.transform, "Title", "", 24f, UiKit.Ink, TextAlignmentOptions.TopLeft, FontStyles.Bold);
            UiLayout.Fitted(title, wraps: false);
            TextMeshProUGUI body = UiKit.LocalText(paper.transform, "Body", "", 24f, UiKit.Ink, TextAlignmentOptions.TopLeft, FontStyles.Italic);
            UiLayout.Fitted(body, wraps: true);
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
