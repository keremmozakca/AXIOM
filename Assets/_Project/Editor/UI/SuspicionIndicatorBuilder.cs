// Builds the world-space suspicion indicator under a guard (part of the guard prefab):
// a small World Space canvas 2.25 m up (1 canvas unit = 1 cm), a "?" / "!" symbol and a thin bar.
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.UI;
using TMPro;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class SuspicionIndicatorBuilder
    {
        public static SuspicionIndicator Build(Transform guard, SuspicionMeter suspicion, GuardBrain brain)
        {
            var go = new GameObject("SuspicionIndicator", typeof(RectTransform));
            go.layer = LayerMask.NameToLayer("UI");
            var rect = (RectTransform)go.transform;
            rect.SetParent(guard, false);
            rect.localPosition = new Vector3(0f, 2.25f, 0f);
            rect.sizeDelta = new Vector2(100f, 50f);
            rect.localScale = Vector3.one * 0.01f;

            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var group = go.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            TextMeshProUGUI symbol = UiKit.Text(rect, "Symbol", string.Empty, 40f, Color.white, style: FontStyles.Bold);
            UiKit.Place(symbol.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(100f, 40f));

            UnityEngine.UI.Image bar = UiKit.Image(rect, "Bar", new Color(0f, 0f, 0f, 0.6f));
            UiKit.Place(bar.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 2f), new Vector2(80f, 8f));
            UnityEngine.UI.Image fill = UiKit.Image(bar.transform, "Fill", Color.white);
            UiKit.Stretch(fill.rectTransform);
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);

            var indicator = go.AddComponent<SuspicionIndicator>();
            EditorAssetUtils.Wire(indicator, ("suspicion", suspicion), ("brain", brain), ("group", group),
                ("fill", fill.rectTransform), ("fillImage", fill), ("symbol", symbol));
            return indicator;
        }
    }
}
