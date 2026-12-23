// Boxes that take the size of their content, built from Unity's own layout components (no code runs for it in the game):
//   VerticalLayoutGroup   : stacks the children and passes the size of the widest / all of them on to its parent;
//   ContentSizeFitter     : on the outermost box; gives it that size, at its own anchor and pivot.
// So when LocalizedText writes the German words, the button, the column and the whole menu grow with them.
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Axiom.EditorTools
{
    public static class UiLayout
    {
        public static VerticalLayoutGroup Column(GameObject go, RectOffset padding, float spacing,
            TextAnchor alignment = TextAnchor.UpperCenter, bool sameWidth = true)
        {
            var layout = go.AddComponent<VerticalLayoutGroup>();
            layout.padding = padding;
            layout.spacing = spacing;
            layout.childAlignment = alignment;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = sameWidth;
            layout.childForceExpandHeight = false;
            return layout;
        }

        public static RectTransform Row(Transform parent, string name, float spacing)
        {
            RectTransform row = UiKit.Rect(parent, name);
            var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = layout.childControlHeight = true;
            layout.childForceExpandWidth = layout.childForceExpandHeight = false;
            return row;
        }

        // Turns a placed image into an edge around a box that fits its content. fixedWidth: the text wraps and the box grows in
        // height only; without it the box is as wide as its longest line. Returns the box; its children are stacked.
        public static Image FitBox(Image edge, Color fill, float edgeWidth, RectOffset padding, float spacing = 0f,
            float fixedWidth = 0f, float minWidth = 0f, float minHeight = 0f, string name = "Box")
        {
            int e = Mathf.RoundToInt(edgeWidth);
            Column(edge.gameObject, new RectOffset(e, e, e, e), 0f);
            var fitter = edge.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = fixedWidth > 0f ? ContentSizeFitter.FitMode.Unconstrained : ContentSizeFitter.FitMode.PreferredSize;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            if (fixedWidth > 0f) edge.rectTransform.sizeDelta = new Vector2(fixedWidth, 0f);

            Image box = UiKit.Image(edge.transform, name, fill);
            Column(box.gameObject, padding, spacing, minHeight > 0f ? TextAnchor.MiddleCenter : TextAnchor.UpperCenter);
            Min(box.gameObject, minWidth, minHeight);
            return box;
        }

        // The box follows this label, so the label keeps its full size. wraps = in a box with a fixed width.
        public static TextMeshProUGUI Fitted(TextMeshProUGUI label, bool wraps)
        {
            label.enableAutoSizing = false;
            label.fontSize = label.fontSizeMax;
            label.textWrappingMode = wraps ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            return label;
        }

        public static LayoutElement Min(GameObject go, float width = 0f, float height = 0f)
        {
            LayoutElement size = EditorAssetUtils.GetOrAdd<LayoutElement>(go);
            if (width > 0f) size.minWidth = width;
            if (height > 0f) size.minHeight = height;
            return size;
        }

        public static void Height(GameObject go, float height) => EditorAssetUtils.GetOrAdd<LayoutElement>(go).preferredHeight = height;

        // A centred page button that keeps its own width instead of filling the box.
        public static Button Footer(Transform box, string buttonName, string key)
        {
            RectTransform row = Row(box, "Footer", 0f);
            Button button = UiKit.Button(row, buttonName, key);
            Min(button.gameObject, 320f).flexibleWidth = 0f;
            return button;
        }

        // The scene is saved with the sizes of the English texts, so that it also looks right in edit mode.
        public static void Apply(Component root) => LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)root.transform);
    }
}
