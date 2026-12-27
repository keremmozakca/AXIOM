// Builds the demo of the main menu (called by MainMenuSetupTool): the small "Play a Demo" button under the column of buttons and the
// "DemoPlayer" object with its line for the corner of the screen. Edit-mode tool.
using Axiom.Autoplay;
using Axiom.Core;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class DemoMenuBuilder
    {
        private const string DifficultyPath = "Assets/_Project/Data/Difficulty/DifficultySettings.asset";

        public static UnityEngine.UI.Button Button(Transform menu, float leftSide)
        {
            UnityEngine.UI.Button button = UiKit.Button(menu, "DemoButton", "menu.demo");
            UiKit.Place((RectTransform)button.transform, new Vector2(leftSide, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 104f), Vector2.zero);
            var fitter = button.gameObject.AddComponent<UnityEngine.UI.ContentSizeFitter>();
            fitter.horizontalFit = fitter.verticalFit = UnityEngine.UI.ContentSizeFitter.FitMode.PreferredSize;
            UiLayout.Min(button.gameObject, 230f).preferredHeight = 46f;
            var label = button.GetComponentInChildren<TextMeshProUGUI>();
            label.fontSizeMax *= 0.7f;
            label.fontSizeMin *= 0.7f;
            UiLayout.Apply(button);
            return button;
        }

        public static DemoPlayer Player()
        {
            GameObject go = EditorAssetUtils.FindOrCreateRoot("DemoPlayer");
            Transform old = go.transform.Find("DemoCaption");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            Canvas canvas = UiKit.ScreenCanvas(go.transform, "DemoCaption", 100); // above the HUD and the films
            TextMeshProUGUI line = UiKit.LocalText(canvas.transform, "Line", "demo.caption", 26f, UiKit.Gold,
                TextAlignmentOptions.TopRight, FontStyles.Bold);
            UiKit.Place(line.rectTransform, Vector2.one, Vector2.one, new Vector2(-48f, -44f), new Vector2(620f, 44f));
            canvas.gameObject.SetActive(false);

            var demo = EditorAssetUtils.GetOrAdd<DemoPlayer>(go);
            EditorAssetUtils.Wire(demo, ("difficulty", AssetDatabase.LoadAssetAtPath<DifficultySettings>(DifficultyPath)),
                ("caption", canvas.gameObject));
            return demo;
        }
    }
}
