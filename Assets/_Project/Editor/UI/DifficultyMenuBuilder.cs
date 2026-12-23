// Builds the main menu's difficulty page in edit mode (used by MainMenuSetupTool), in the settings panel's style: a brass
// frame, the title, one card per level (name and what it means, both from the DifficultyProfile), a note and Back.
// The page starts hidden.
using Axiom.Core;
using Axiom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axiom.EditorTools
{
    public static class DifficultyMenuBuilder
    {
        private const float CardHeight = 112f;
        private const float CardSpacing = 18f;

        public static DifficultyMenuView Build(Transform canvas, EventSystem eventSystem, Color dimColour)
        {
            DifficultySettings settings = DifficultySetupTool.LoadOrCreateSettings();
            UnityEngine.UI.Image dim = UiKit.Image(canvas, "DifficultyMenu", dimColour, raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();
            var centre = new Vector2(0.5f, 0.5f);
            var top = new Vector2(0.5f, 1f);
            var bottom = new Vector2(0.5f, 0f);
            float cards = settings.Count * CardHeight + (settings.Count - 1) * CardSpacing;

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, new Vector2(1000f, 160f + cards + 200f));
            UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", UiKit.Paper);
            UiKit.Stretch(box.rectTransform, 6f);
            TextMeshProUGUI title = UiKit.Text(box.transform, "Title", "DIFFICULTY", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiKit.Place(title.rectTransform, top, top, new Vector2(0f, -40f), new Vector2(920f, 90f));

            RectTransform column = UiKit.ButtonColumn(box.transform, "Levels", CardSpacing);
            UiKit.Place(column, top, top, new Vector2(0f, -150f), new Vector2(880f, cards));
            var buttons = new Object[settings.Count];
            for (int i = 0; i < settings.Count; i++) buttons[i] = Card(column, settings.Level(i));

            TextMeshProUGUI note = UiKit.Text(box.transform, "Note", "The way through the Academy is the same at every level. You can change this later in Settings.",
                21f, UiKit.Ink, style: FontStyles.Italic);
            UiKit.Place(note.rectTransform, bottom, bottom, new Vector2(0f, 122f), new Vector2(900f, 36f));
            RectTransform footer = UiKit.ButtonColumn(box.transform, "Footer", 0f);
            UiKit.Place(footer, bottom, bottom, new Vector2(0f, 40f), new Vector2(320f, 64f));
            UnityEngine.UI.Button back = UiKit.Button(footer, "BackButton", "Back");

            var view = dim.gameObject.AddComponent<DifficultyMenuView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", back), ("eventSystem", eventSystem),
                ("difficulty", settings), ("backButton", back));
            EditorAssetUtils.WireArray(view, "levelButtons", buttons);
            group.alpha = 0f; // hidden in edit mode too (the view also hides itself in Awake)
            return view;
        }

        // The name in the upper half of the button, the description below it.
        private static UnityEngine.UI.Button Card(Transform column, DifficultyProfile level)
        {
            UnityEngine.UI.Button button = UiKit.Button(column, $"{level.displayName}Button", level.displayName);
            button.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = CardHeight;
            RectTransform name = button.GetComponentInChildren<TextMeshProUGUI>().rectTransform;
            name.anchorMin = new Vector2(0f, 0.45f);
            TextMeshProUGUI description = UiKit.Text(button.transform, "Description", level.description, 23f, UiKit.Ink);
            UiKit.Stretch(description.rectTransform);
            description.rectTransform.anchorMin = new Vector2(0.02f, 0.08f);
            description.rectTransform.anchorMax = new Vector2(0.98f, 0.5f);
            return button;
        }
    }
}
