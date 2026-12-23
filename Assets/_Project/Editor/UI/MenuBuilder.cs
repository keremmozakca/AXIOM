// Builds one in-game menu panel in edit mode: a full-screen dim layer (blocks clicks to the game),
// a brass frame with a box inside, a title and a column of buttons. Used for Pause and Game Over.
using TMPro;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class MenuBuilder
    {
        public readonly struct Panel
        {
            public readonly GameObject Root;
            public readonly CanvasGroup Group;
            public readonly UnityEngine.UI.Button[] Buttons;

            public Panel(GameObject root, CanvasGroup group, UnityEngine.UI.Button[] buttons)
            {
                Root = root;
                Group = group;
                Buttons = buttons;
            }
        }

        private const float ButtonHeight = 64f;
        private const float ButtonSpacing = 16f;

        public static Panel Build(Transform canvas, string name, string titleKey, Color titleColour, Color boxColour,
            Color dimColour, params (string name, string key)[] buttonSpecs)
        {
            UnityEngine.UI.Image dim = UiKit.Image(canvas, name, dimColour, raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();

            float columnHeight = buttonSpecs.Length * ButtonHeight + (buttonSpecs.Length - 1) * ButtonSpacing;
            var centre = new Vector2(0.5f, 0.5f);
            var top = new Vector2(0.5f, 1f);

            UnityEngine.UI.Image frame = UiKit.Image(dim.transform, "Frame", UiKit.Brass);
            UiKit.Place(frame.rectTransform, centre, centre, Vector2.zero, new Vector2(680f, 190f + columnHeight + 50f));
            UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", boxColour);
            UiKit.Stretch(box.rectTransform, 6f);

            TextMeshProUGUI titleText = UiKit.LocalText(box.transform, "Title", titleKey, 56f, titleColour, style: FontStyles.Bold);
            UiKit.Place(titleText.rectTransform, top, top, new Vector2(0f, -40f), new Vector2(620f, 90f));

            RectTransform column = UiKit.ButtonColumn(box.transform, "Buttons", ButtonSpacing);
            UiKit.Place(column, top, top, new Vector2(0f, -170f), new Vector2(440f, columnHeight));

            var buttons = new UnityEngine.UI.Button[buttonSpecs.Length];
            for (int i = 0; i < buttonSpecs.Length; i++)
                buttons[i] = UiKit.Button(column, buttonSpecs[i].name + "Button", buttonSpecs[i].key);

            return new Panel(dim.gameObject, group, buttons);
        }
    }
}
