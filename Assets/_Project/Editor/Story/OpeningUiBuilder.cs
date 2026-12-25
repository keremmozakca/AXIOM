// The screen of the opening film, "Opening_Canvas" (under the menus, over the HUD): the black, the two black bars, Lucian's
// thoughts in the lower bar, the name cards at the left and the title with AXIOM's sign. FadeTrack and DialogueTrack show them.
using Axiom.Story;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class OpeningUiBuilder
    {
        private const float BarHeight = 128f; // of 1080

        public struct Screen
        {
            public CanvasGroup black, bars, title;
            public DialogueBoxView thoughts, card;
        }

        public static Screen Build(Transform ui)
        {
            Transform old = ui.Find("Opening_Canvas");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform canvas = UiKit.ScreenCanvas(ui, "Opening_Canvas", 4).transform;
            var screen = new Screen { bars = Bars(canvas) };
            screen.title = Title(canvas);
            screen.black = Black(canvas);
            screen.thoughts = Subtitles(canvas, "Thoughts");

            CanvasGroup card = Group(canvas, "Card");
            var left = new Vector2(0f, 0f);
            var at = new Vector2(120f, BarHeight + 74f);
            UiKit.Place(UiSkin.Dress(UiKit.Image(card.transform, "Shade", Color.white), "UI_Shade", new Color(0f, 0f, 0f, 0.8f)).rectTransform, left, left,
                new Vector2(0f, BarHeight), new Vector2(1000f, 1080f - 2f * BarHeight)); // dark behind the name, whatever the picture shows there
            TextMeshProUGUI name = UiKit.LocalText(card.transform, "Name", "", 44f, UiKit.Gold, TextAlignmentOptions.BottomLeft, FontStyles.Bold);
            UiKit.Place(name.rectTransform, left, left, at + new Vector2(0f, 58f), new Vector2(1000f, 64f));
            UiKit.Place(UiKit.Image(card.transform, "Rule", UiKit.Gold).rectTransform, left, left, at + new Vector2(0f, 50f), new Vector2(420f, 2f));
            TextMeshProUGUI role = UiKit.LocalText(card.transform, "Role", "", 29f, UiKit.Paper, TextAlignmentOptions.TopLeft, FontStyles.Italic);
            UiKit.Place(role.rectTransform, left, left, at, new Vector2(1000f, 44f));
            screen.card = View(card, name, role, 0.5f);
            return screen;
        }

        internal static CanvasGroup Bars(Transform canvas)
        {
            CanvasGroup bars = Group(canvas, "Bars");
            foreach (float edge in new[] { 0f, 1f })
            {
                RectTransform bar = UiKit.Image(bars.transform, edge > 0f ? "Top" : "Bottom", Color.black).rectTransform;
                bar.anchorMin = new Vector2(0f, edge);
                bar.anchorMax = new Vector2(1f, edge);
                bar.pivot = new Vector2(0.5f, edge);
                bar.anchoredPosition = Vector2.zero;
                bar.sizeDelta = new Vector2(0f, BarHeight);
            }
            return bars;
        }

        internal static CanvasGroup Black(Transform canvas)
        {
            CanvasGroup black = Group(canvas, "Black");
            UiKit.Stretch(UiKit.Image(black.transform, "Fill", Color.black).rectTransform);
            return black;
        }

        // One or two lines in the lower bar.
        internal static DialogueBoxView Subtitles(Transform canvas, string name)
        {
            var bottom = new Vector2(0.5f, 0f);
            CanvasGroup group = Group(canvas, name);
            TextMeshProUGUI line = UiKit.LocalText(group.transform, "Line", "", 34f, UiKit.Paper, TextAlignmentOptions.Center, FontStyles.Italic);
            UiKit.Place(line.rectTransform, bottom, bottom, new Vector2(0f, 14f), new Vector2(1300f, BarHeight - 28f));
            return View(group, null, line, 0.25f);
        }

        private static CanvasGroup Title(Transform canvas) => Title(canvas, new Vector2(0.66f, 0.5f), "menu.title", "menu.subtitle");

        // ∴ in gold, three dots; under it a word (the name of the game) and a line.
        internal static CanvasGroup Title(Transform canvas, Vector2 middle, string nameKey, string lineKey)
        {
            CanvasGroup title = Group(canvas, "Title");
            foreach (Vector2 dot in new[] { new Vector2(0f, 205f), new Vector2(-42f, 133f), new Vector2(42f, 133f) })
                UiKit.Place(UiSkin.Dress(UiKit.Image(title.transform, "Dot", Color.white), "UI_Knob").rectTransform, middle, new Vector2(0.5f, 0.5f), dot, Vector2.one * 38f);
            TextMeshProUGUI name = UiKit.LocalText(title.transform, "Name", nameKey, 150f, UiKit.Gold, style: FontStyles.Bold);
            UiKit.Place(name.rectTransform, middle, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(900f, 170f));
            TextMeshProUGUI under = UiKit.LocalText(title.transform, "Subtitle", lineKey, 46f, UiKit.Paper, style: FontStyles.Italic);
            UiKit.Place(under.rectTransform, middle, new Vector2(0.5f, 0.5f), new Vector2(0f, -100f), new Vector2(900f, 70f));
            return title;
        }

        private static CanvasGroup Group(Transform parent, string name)
        {
            RectTransform rect = UiKit.Stretch(UiKit.Rect(parent, name));
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            return group;
        }

        private static DialogueBoxView View(CanvasGroup group, TMP_Text speaker, TMP_Text line, float fade)
        {
            var view = group.gameObject.AddComponent<DialogueBoxView>();
            EditorAssetUtils.Wire(view, ("group", group), ("lineLabel", line.GetComponent<LocalizedText>()));
            if (speaker != null) EditorAssetUtils.Wire(view, ("speakerLabel", speaker.GetComponent<LocalizedText>()));
            EditorAssetUtils.SetFloat(view, "fadeSeconds", fade);
            return view;
        }
    }
}
