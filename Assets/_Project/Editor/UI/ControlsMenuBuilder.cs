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

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, Vector2.zero);
            UnityEngine.UI.Image box = UiLayout.FitBox(frame, UiKit.Paper, 6f, new RectOffset(56, 56, 40, 40), 26f, minWidth: 1000f);
            TextMeshProUGUI title = UiKit.LocalText(box.transform, "Title", "controls.title", 56f, UiKit.Ink, style: FontStyles.Bold);
            UiLayout.Fitted(title, wraps: false);

            RectTransform table = UiLayout.Row(box.transform, "Table", 48f);
            Column(table, "Action", FontStyles.Bold);
            Column(table, "Keys", FontStyles.Normal);
            Column(table, "Pad", FontStyles.Normal);
            UnityEngine.UI.Button back = UiLayout.Footer(box.transform, "BackButton", "menu.back");
            UiLayout.Apply(frame);

            var view = dim.gameObject.AddComponent<ControlsMenuView>();
            EditorAssetUtils.Wire(view, ("group", group), ("firstSelected", back), ("eventSystem", eventSystem),
                ("backButton", back), ("gameState", gameState));
            group.alpha = 0f; // hidden in edit mode too (the view also hides itself in Awake)
            return view;
        }

        // The table is built column by column: a column is as wide as its longest cell, and the row height is fixed, so the
        // cells of a row stay on one line.
        private static void Column(RectTransform table, string name, FontStyles style)
        {
            RectTransform column = UiKit.ButtonColumn(table, name, 0f);
            for (int i = 0; i <= Rows.Length; i++)
            {
                bool header = i == 0;
                string key = $"controls.{(header ? "header" : Rows[i - 1])}.{name.ToLowerInvariant()}";
                TextMeshProUGUI label = UiKit.LocalText(column, $"Row_{i}", key, 24f, header ? UiKit.Brass : UiKit.Ink,
                    TextAlignmentOptions.MidlineLeft, header ? FontStyles.Bold : style);
                UiLayout.Fitted(label, wraps: false);
                UiLayout.Height(label.gameObject, RowHeight);
            }
        }
    }
}
