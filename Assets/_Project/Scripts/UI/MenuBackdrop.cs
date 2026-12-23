// MENU BACKDROP — brings the night picture behind the main menu to life. The picture has three layers (sky, city, Academy; made by
// AXIOM/Art/Render Main Menu Backdrop). They drift slowly from side to side, the near one farther than the far one, which gives
// depth. Two strips of fog pass by, and the lit windows flicker like gaslight.
using System;
using UnityEngine;

namespace Axiom.UI
{
    public class MenuBackdrop : MonoBehaviour
    {
        [Serializable]
        public struct Layer
        {
            public RectTransform rect;
            [Tooltip("How far it drifts to each side, in canvas units. Keep it below the overhang of the picture (54).")]
            public float drift;
        }

        [Serializable]
        public struct Fog
        {
            public UnityEngine.UI.RawImage image;
            [Tooltip("Share of the strip that passes per second.")]
            public float speed;
        }

        [SerializeField] private Layer[] layers = Array.Empty<Layer>();
        [SerializeField, Min(1f)] private float driftSeconds = 48f;
        [SerializeField] private Fog[] fogs = Array.Empty<Fog>();
        [Tooltip("The lit windows once more, above the Academy.")]
        [SerializeField] private CanvasGroup windows;
        [SerializeField, Range(0f, 1f)] private float windowsMin = 0.1f;
        [SerializeField, Range(0f, 1f)] private float windowsMax = 0.75f;
        [SerializeField, Min(0f)] private float flickerSpeed = 1.6f;

        private void Update()
        {
            float now = Time.unscaledTime;
            float side = Mathf.Sin(now * 2f * Mathf.PI / driftSeconds);
            foreach (Layer layer in layers) layer.rect.anchoredPosition = new Vector2(side * layer.drift, 0f);
            foreach (Fog fog in fogs)
            {
                Rect part = fog.image.uvRect;
                part.x = Mathf.Repeat(now * fog.speed, 1f);
                fog.image.uvRect = part;
            }
            windows.alpha = Mathf.Lerp(windowsMin, windowsMax, Mathf.PerlinNoise(now * flickerSpeed, 0.5f));
        }
    }
}
