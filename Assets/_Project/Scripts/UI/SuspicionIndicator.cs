// WORLD-SPACE SUSPICION INDICATOR — the small sign above every guard's head that shows what it thinks.
//   bar fill  = suspicion 0..1, colour white → yellow → red
//   "?"       = Suspicious, Investigate or Search
//   "!"       = Chase or Attack (red)
//   hidden    = calm patrol with no suspicion, or knocked out
// It redraws only on SuspicionMeter.ValueChanged and GuardBrain.StateChanged. The only per-frame work is
// turning to face the camera (billboard), which has to follow the camera every frame.
using Axiom.AI;
using Axiom.AI.Guard;
using UnityEngine;

namespace Axiom.UI
{
    public class SuspicionIndicator : MonoBehaviour
    {
        [SerializeField] private SuspicionMeter suspicion;
        [SerializeField] private GuardBrain brain;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private RectTransform fill;
        [SerializeField] private UnityEngine.UI.Image fillImage;
        [SerializeField] private TMPro.TMP_Text symbol;
        [Tooltip("The Main Camera. Set on each scene instance by the guard setup tool.")]
        [SerializeField] private Transform cameraTransform;

        [Header("Colours")]
        [SerializeField] private Color calmColour = Color.white;
        [SerializeField] private Color suspiciousColour = new Color(1f, 0.8f, 0.2f);
        [SerializeField] private Color hostileColour = new Color(1f, 0.23f, 0.18f);

        private void OnEnable()
        {
            suspicion.ValueChanged += OnSuspicionChanged;
            brain.StateChanged += OnStateChanged;
            Refresh();
        }

        private void OnDisable()
        {
            suspicion.ValueChanged -= OnSuspicionChanged;
            brain.StateChanged -= OnStateChanged;
        }

        private void LateUpdate()
        {
            if (cameraTransform != null) transform.rotation = cameraTransform.rotation;
        }

        private void OnSuspicionChanged(float value) => Refresh();

        private void OnStateChanged(string stateName) => Refresh();

        private void Refresh()
        {
            if (brain.IsUnconscious)
            {
                group.alpha = 0f;
                return;
            }

            float value = suspicion.Value;
            bool hostile = brain.IsInCombat;
            bool alert = !brain.IsCalm;

            group.alpha = value > 0f || alert ? 1f : 0f;

            Vector2 anchorMax = fill.anchorMax;
            anchorMax.x = value;
            fill.anchorMax = anchorMax;

            Color colour = hostile ? hostileColour : Color.Lerp(calmColour, suspiciousColour, value);
            fillImage.color = colour;
            symbol.color = colour;
            symbol.text = hostile ? "!" : alert ? "?" : string.Empty;
        }
    }
}
