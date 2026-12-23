// Edit-mode helpers for building uGUI hierarchies: canvases, rect placement, images, TextMeshPro text,
// buttons and the EventSystem. Colours follow the GDD palette (brass frames, paper panels, ink text).
// Fonts: UiFonts. Boxes that grow with their text: UiLayout.
using Axiom.Core;
using Axiom.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

namespace Axiom.EditorTools
{
    public static class UiKit
    {
        public static readonly Color Brass = new Color32(0xB0, 0x8D, 0x57, 0xFF);
        public static readonly Color DarkBrass = new Color32(0x73, 0x52, 0x24, 0xFF); // brass writing on paper
        public static readonly Color Gold = new Color32(0xD9, 0xB7, 0x6A, 0xFF);
        public static readonly Color Paper = new Color32(0xE8, 0xDF, 0xC8, 0xFF);
        public static readonly Color Ink = new Color32(0x2B, 0x2D, 0x31, 0xFF);
        public static readonly Color Blood = new Color32(0x9E, 0x1B, 0x1B, 0xFF);
        public static readonly Color Night = new Color32(0x1C, 0x23, 0x40, 0xFF);

        private const float SmallestShare = 0.6f;

        // TextMeshPro needs its Essential Resources (default font, settings) in the project.
        // Imports them silently the first time; the caller should stop and be run again after the import.
        public static bool EnsureTmpEssentials()
        {
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length > 0) return true;
            TMP_PackageResourceImporter.ImportResources(true, false, false);
            Debug.Log("[AXIOM] Imported TextMeshPro Essential Resources. Run the same menu item again.");
            return false;
        }

        public static Canvas ScreenCanvas(Transform parent, string name, int sortingOrder)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        // Anchors and pivot first, then position and size (see the uGUI anchoring rules).
        public static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        public static RectTransform Stretch(RectTransform rect, float inset = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
            return rect;
        }

        public static UnityEngine.UI.Image Image(Transform parent, string name, Color colour, bool raycastTarget = false)
        {
            RectTransform rect = Rect(parent, name);
            var image = rect.gameObject.AddComponent<UnityEngine.UI.Image>();
            image.color = colour;
            image.raycastTarget = raycastTarget;
            return image;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float size, Color colour,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal, UiFont font = UiFont.Auto)
        {
            RectTransform rect = Rect(parent, name);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            (TMP_FontAsset asset, float scale) = UiFonts.Get(UiFonts.Role(font, style));
            label.font = asset; // bold and italic are fonts of their own here, not a style
            label.text = text;
            label.fontSize = size * scale;
            label.color = colour;
            label.alignment = alignment;
            label.raycastTarget = false;
            label.spriteAsset = UiGlyphs.Icons(); // pictures of keys inside the text
            return label;
        }

        // A label with words: the text of its key, in the player's language. German is longer than English, so a text that
        // does not fit its box gets smaller (down to SmallestShare of its size).
        public static TextMeshProUGUI LocalText(Transform parent, string name, string key, float size, Color colour,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal, UiFont font = UiFont.Auto)
        {
            TextMeshProUGUI label = Text(parent, name, "", size, colour, alignment, style, font);
            label.enableAutoSizing = true;
            label.fontSizeMax = label.fontSize;
            label.fontSizeMin = label.fontSize * SmallestShare;
            Localized(label, key);
            return label;
        }

        // Puts a LocalizedText next to a label. Key "" = a view fills the label while the game runs.
        public static LocalizedText Localized(TMP_Text label, string key = "")
        {
            LanguageSettings language = LocalizationSetupTool.LoadOrCreateSettings();
            var text = EditorAssetUtils.GetOrAdd<LocalizedText>(label.gameObject);
            EditorAssetUtils.Wire(text, ("language", language), ("glyphs", UiGlyphs.LoadOrCreate()), ("label", label));
            WorldPropsBuilder.SetString(text, "key", key);
            label.text = key.Length > 0 ? UiGlyphs.LoadOrCreate().Fill(language.Table.Get(key, Language.English)) : ""; // so the scene looks right in edit mode
            return text;
        }

        // Brass plate with ink text; it lights up when highlighted or selected (so gamepad focus is visible). In a ButtonColumn it
        // asks for the width of its text, so the column (and the menu around it) follows the longest button of the language.
        public static UnityEngine.UI.Button Button(Transform parent, string name, string labelKey)
        {
            UnityEngine.UI.Image background = Image(parent, name, Color.white, raycastTarget: true);
            var button = background.gameObject.AddComponent<UnityEngine.UI.Button>();
            button.targetGraphic = background;
            UiSkin.Button(button);

            var layout = background.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            layout.preferredHeight = 64f;
            UiLayout.Column(background.gameObject, new RectOffset(44, 44, 4, 4), 0f, TextAnchor.MiddleCenter);

            TextMeshProUGUI text = LocalText(background.transform, "Label", labelKey, 32f, Ink, style: FontStyles.Bold);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return button;
        }

        // Horizontal 0..1 slider: an ink groove with a brass rim, brass fill, and a knob that shines when selected (so keyboard
        // and gamepad focus is visible). Same parts as Unity's default slider, built in code.
        public static UnityEngine.UI.Slider Slider(Transform parent, string name)
        {
            RectTransform root = Rect(parent, name);
            var bar = new Vector2(0f, 0.32f);
            var barTop = new Vector2(1f, 0.68f);

            UnityEngine.UI.Image track = Image(root, "Track", Ink, raycastTarget: true);
            SetAnchors(track.rectTransform, bar, barTop);
            RectTransform fillArea = Rect(root, "FillArea");
            SetAnchors(fillArea, bar, barTop);
            UnityEngine.UI.Image fill = Image(fillArea, "Fill", Brass);
            SetAnchors(fill.rectTransform, Vector2.zero, new Vector2(0f, 1f));
            SetAnchors(UiSkin.Dress(Image(root, "Rim", Color.white), "UI_Bar", border: 0.45f).rectTransform, bar, barTop);

            RectTransform handleArea = Rect(root, "HandleArea");
            Stretch(handleArea);
            handleArea.offsetMin = new Vector2(12f, 0f);
            handleArea.offsetMax = new Vector2(-12f, 0f);
            UnityEngine.UI.Image handle = Image(handleArea, "Handle", Color.white, raycastTarget: true);
            SetAnchors(handle.rectTransform, Vector2.zero, new Vector2(0f, 1f));
            handle.rectTransform.sizeDelta = new Vector2(44f, -6f);
            handle.sprite = UiSkin.Sprite("Sprites/UI_Knob");
            handle.preserveAspect = true;

            var slider = root.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            UnityEngine.UI.ColorBlock colours = slider.colors;
            colours.normalColor = new Color(0.62f, 0.58f, 0.52f);
            colours.highlightedColor = colours.selectedColor = colours.pressedColor = Color.white;
            slider.colors = colours;
            return slider;
        }

        private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        // Column of buttons: the layout group sets every child's width and keeps their preferred height.
        public static RectTransform ButtonColumn(Transform parent, string name, float spacing)
        {
            RectTransform column = Rect(parent, name);
            UiLayout.Column(column.gameObject, new RectOffset(), spacing);
            return column;
        }

        // One EventSystem per scene, driven by the project's Input Actions asset (its "UI" map).
        public static EventSystem EventSystem(InputActionAsset actions)
        {
            GameObject go = EditorAssetUtils.FindOrCreateRoot("EventSystem");
            var eventSystem = EditorAssetUtils.GetOrAdd<EventSystem>(go);
            var module = EditorAssetUtils.GetOrAdd<InputSystemUIInputModule>(go);
            module.actionsAsset = actions;
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<InputDeviceWatcher>(go), ("glyphs", UiGlyphs.LoadOrCreate()));
            return eventSystem;
        }
    }
}
