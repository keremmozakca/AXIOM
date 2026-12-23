// Builds one in-game menu panel in edit mode: a full-screen dim layer (blocks clicks to the game),
// a page in a brass frame (UiSkin), a title and a column of buttons. Used for Pause and Game Over.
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

        private const float ButtonSpacing = 16f;

        public static Panel Build(Transform canvas, string name, string titleKey, Color titleColour, bool dark,
            Color dimColour, params (string name, string key)[] buttonSpecs)
        {
            UnityEngine.UI.Image dim = UiKit.Image(canvas, name, dimColour, raycastTarget: true);
            UiKit.Stretch(dim.rectTransform);
            var group = dim.gameObject.AddComponent<CanvasGroup>();

            UnityEngine.UI.Image box = UiSkin.Page(dim.transform, 32f, 640f, dark);
            UiSkin.Crown(box);

            TextMeshProUGUI titleText = UiKit.LocalText(box.transform, "Title", titleKey, 56f, titleColour, style: FontStyles.Bold);
            UiLayout.Fitted(titleText, wraps: false);
            RectTransform column = UiKit.ButtonColumn(box.transform, "Buttons", ButtonSpacing);
            var buttons = new UnityEngine.UI.Button[buttonSpecs.Length];
            for (int i = 0; i < buttonSpecs.Length; i++)
                buttons[i] = UiKit.Button(column, buttonSpecs[i].name + "Button", buttonSpecs[i].key);

            UiLayout.Apply(box.transform.parent);
            return new Panel(dim.gameObject, group, buttons);
        }
    }
}
