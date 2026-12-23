// Edit-mode helpers for building uGUI hierarchies: canvases, rect placement, images, TextMeshPro text,
// buttons and the EventSystem. Colours follow the GDD palette (brass frames, paper panels, ink text).
// Placeholder font: TextMeshPro's LiberationSans until Cinzel / EB Garamond are imported.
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
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
        {
            RectTransform rect = Rect(parent, name);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = TMP_Settings.defaultFontAsset;
            label.text = text;
            label.fontSize = size;
            label.color = colour;
            label.alignment = alignment;
            label.fontStyle = style;
            label.raycastTarget = false;
            return label;
        }

        // A label with words: the text of its key, in the player's language. German is longer than English, so a text that
        // does not fit its box gets smaller (down to SmallestShare of its size).
        public static TextMeshProUGUI LocalText(Transform parent, string name, string key, float size, Color colour,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center, FontStyles style = FontStyles.Normal)
        {
            TextMeshProUGUI label = Text(parent, name, "", size, colour, alignment, style);
            label.enableAutoSizing = true;
            label.fontSizeMax = size;
            label.fontSizeMin = size * SmallestShare;
            Localized(label, key);
            return label;
        }

        // Puts a LocalizedText next to a label. Key "" = a view fills the label while the game runs.
        public static LocalizedText Localized(TMP_Text label, string key = "")
        {
            LanguageSettings language = LocalizationSetupTool.LoadOrCreateSettings();
            var text = EditorAssetUtils.GetOrAdd<LocalizedText>(label.gameObject);
            EditorAssetUtils.Wire(text, ("language", language), ("label", label));
            WorldPropsBuilder.SetString(text, "key", key);
            label.text = key.Length > 0 ? language.Table.Get(key, Language.English) : ""; // so the scene looks right in edit mode
            return text;
        }

        // Brass button with ink text; gold when highlighted or selected (so gamepad focus is visible).
        public static UnityEngine.UI.Button Button(Transform parent, string name, string labelKey)
        {
            UnityEngine.UI.Image background = Image(parent, name, Color.white, raycastTarget: true);
            var button = background.gameObject.AddComponent<UnityEngine.UI.Button>();
            UnityEngine.UI.ColorBlock colours = button.colors;
            colours.normalColor = Brass;
            colours.highlightedColor = Gold;
            colours.selectedColor = Gold;
            colours.pressedColor = new Color32(0x8A, 0x6C, 0x3F, 0xFF);
            colours.disabledColor = new Color(0.45f, 0.42f, 0.38f, 0.6f);
            button.colors = colours;

            var layout = background.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
            layout.preferredHeight = 64f;

            TextMeshProUGUI text = LocalText(background.transform, "Label", labelKey, 32f, Ink, style: FontStyles.Bold);
            Stretch(text.rectTransform);
            text.margin = new Vector4(14f, 0f, 14f, 0f);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return button;
        }

        // Horizontal 0..1 slider: ink track, brass fill, dark brass handle that turns gold when selected (so keyboard and
        // gamepad focus is visible). Same parts as Unity's default slider, built in code.
        public static UnityEngine.UI.Slider Slider(Transform parent, string name)
        {
            RectTransform root = Rect(parent, name);
            var bar = new Vector2(0f, 0.38f);
            var barTop = new Vector2(1f, 0.62f);

            UnityEngine.UI.Image track = Image(root, "Track", Ink, raycastTarget: true);
            SetAnchors(track.rectTransform, bar, barTop);
            RectTransform fillArea = Rect(root, "FillArea");
            SetAnchors(fillArea, bar, barTop);
            UnityEngine.UI.Image fill = Image(fillArea, "Fill", Brass);
            SetAnchors(fill.rectTransform, Vector2.zero, new Vector2(0f, 1f));

            RectTransform handleArea = Rect(root, "HandleArea");
            Stretch(handleArea);
            handleArea.offsetMin = new Vector2(12f, 0f);
            handleArea.offsetMax = new Vector2(-12f, 0f);
            UnityEngine.UI.Image handle = Image(handleArea, "Handle", Color.white, raycastTarget: true);
            SetAnchors(handle.rectTransform, Vector2.zero, new Vector2(0f, 1f));
            handle.rectTransform.sizeDelta = new Vector2(24f, 0f);

            var slider = root.gameObject.AddComponent<UnityEngine.UI.Slider>();
            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            UnityEngine.UI.ColorBlock colours = slider.colors;
            colours.normalColor = new Color32(0x8A, 0x6C, 0x3F, 0xFF); // dark brass: visible on the paper box
            colours.highlightedColor = Gold;
            colours.selectedColor = Gold;
            colours.pressedColor = Gold;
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
            var layout = column.gameObject.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            return column;
        }

        // One EventSystem per scene, driven by the project's Input Actions asset (its "UI" map).
        public static EventSystem EventSystem(InputActionAsset actions)
        {
            GameObject go = EditorAssetUtils.FindOrCreateRoot("EventSystem");
            var eventSystem = EditorAssetUtils.GetOrAdd<EventSystem>(go);
            var module = EditorAssetUtils.GetOrAdd<InputSystemUIInputModule>(go);
            module.actionsAsset = actions;
            return eventSystem;
        }
    }
}
