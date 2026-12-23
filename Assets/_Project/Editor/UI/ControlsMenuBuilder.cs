// Builds the Controls page of the pause menu in edit mode, in the settings panel's style: a dim layer, a brass
// frame, the title, a three-column table (action, keyboard + mouse, gamepad) and a Back button. The rows follow
// the bindings in Data/Input/InputSystem_Actions (Player map, plus UI Submit for skipping the prologue); change
// their texts in AXIOM_Texts.csv if a binding changes. The page starts hidden.
using Axiom.Core;
using Axiom.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Axiom.EditorTools
{
    public static class ControlsMenuBuilder
    {
        private const float RowHeight = 40f;

        // Each row is three texts: controls.<row>.action, .keys and .pad.
        private static readonly string[] Rows =
        {
            "move", "look", "run", "crouch", "jump", "interact", "aim", "throw", "choose", "mesmer", "pause", "skip",
        };

        public static ControlsMenuView Build(Transform canvas, EventSystem eventSystem, GameStateManager gameState, Color dimColour)
        {
            UnityEngine.UI.Image dim = UiKit.Image(canvas, "ControlsMenu", dimColour, raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();
            var centre = new Vector2(0.5f, 0.5f);
            var top = new Vector2(0.5f, 1f);
            var bottom = new Vector2(0.5f, 0f);
            float tableHeight = (Rows.Length + 1) * RowHeight;

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, new Vector2(1040f, 160f + tableHeight + 130f));
            UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", UiKit.Paper);
            UiKit.Stretch(box.rectTransform, 6f);
            TextMeshProUGUI title = UiKit.LocalText(box.transform, "Title", "controls.title", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiKit.Place(title.rectTransform, top, top, new Vector2(0f, -40f), new Vector2(960f, 90f));

            RectTransform table = UiKit.Rect(box.transform, "Table");
            UiKit.Place(table, top, top, new Vector2(0f, -150f), new Vector2(940f, tableHeight));
            Row(table, 0, "header");
            for (int i = 0; i < Rows.Length; i++) Row(table, i + 1, Rows[i]);

            RectTransform footer = UiKit.ButtonColumn(box.transform, "Footer", 0f);
            UiKit.Place(footer, bottom, bottom, new Vector2(0f, 40f), new Vector2(320f, 64f));
            UnityEngine.UI.Button back = UiKit.Button(footer, "BackButton", "menu.back");

            var view = dim.gameObject.AddComponent<ControlsMenuView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", back), ("eventSystem", eventSystem),
                ("backButton", back), ("gameState", gameState));
            group.alpha = 0f; // hidden in edit mode too (the view also hides itself in Awake)
            return view;
        }

        private static void Row(RectTransform table, int index, string name)
        {
            bool header = index == 0;
            RectTransform row = UiKit.Rect(table, $"Row_{index}");
            row.anchorMin = new Vector2(0f, 1f);
            row.anchorMax = new Vector2(1f, 1f);
            row.pivot = new Vector2(0.5f, 1f);
            row.anchoredPosition = new Vector2(0f, -index * RowHeight);
            row.sizeDelta = new Vector2(0f, RowHeight);
            Color colour = header ? UiKit.Brass : UiKit.Ink;
            FontStyles style = header ? FontStyles.Bold : FontStyles.Normal;
            Cell(row, "Action", $"controls.{name}.action", 0f, 0.36f, colour, FontStyles.Bold);
            Cell(row, "Keyboard", $"controls.{name}.keys", 0.38f, 0.68f, colour, style);
            Cell(row, "Gamepad", $"controls.{name}.pad", 0.70f, 1f, colour, style);
        }

        private static void Cell(RectTransform row, string name, string key, float from, float to, Color colour, FontStyles style)
        {
            TextMeshProUGUI label = UiKit.LocalText(row, name, key, 26f, colour, TextAlignmentOptions.MidlineLeft, style);
            label.rectTransform.anchorMin = new Vector2(from, 0f);
            label.rectTransform.anchorMax = new Vector2(to, 1f);
            label.rectTransform.offsetMin = Vector2.zero;
            label.rectTransform.offsetMax = Vector2.zero;
        }
    }
}
