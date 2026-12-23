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

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Paper, 6f, new RectOffset(56, 56, 40, 40), 26f, minWidth: 980f);
            TextMeshProUGUI title = UiKit.LocalText(box.transform, "Title", "difficulty.title", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiLayout.Fitted(title, wraps: false);

            RectTransform column = UiKit.ButtonColumn(box.transform, "Levels", CardSpacing);
            var buttons = new Object[settings.Count];
            for (int i = 0; i < settings.Count; i++) buttons[i] = Card(column, settings.Level(i));

            TextMeshProUGUI note = UiKit.LocalText(box.transform, "Note", "difficulty.note",
                21f, UiKit.Ink, style: FontStyles.Italic);
            UiLayout.Fitted(note, wraps: false);
            UnityEngine.UI.Button back = UiLayout.Footer(box.transform, "BackButton", "menu.back");
            UiLayout.Apply(frame);

            var view = dim.gameObject.AddComponent<DifficultyMenuView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", back), ("eventSystem", eventSystem),
                ("difficulty", settings), ("backButton", back));
            EditorAssetUtils.WireArray(view, "levelButtons", buttons);
            group.alpha = 0f; // hidden in edit mode too (the view also hides itself in Awake)
            return view;
        }

        // The name and the description below it; the button's own layout stacks them.
        private static UnityEngine.UI.Button Card(Transform column, DifficultyProfile level)
        {
            UnityEngine.UI.Button button = UiKit.Button(column, level.name.Replace("Difficulty_", "") + "Button", level.NameKey);
            button.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight = CardHeight;
            TextMeshProUGUI description = UiKit.LocalText(button.transform, "Description", level.DescriptionKey, 22f, UiKit.Ink);
            UiLayout.Fitted(description, wraps: false);
            return button;
        }
    }
}
