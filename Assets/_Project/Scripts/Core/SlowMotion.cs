// SLOW MOTION — time holds its breath for a moment when the Mesmer Lens gives an order, so that the player sees it take hold.
// Listens to MesmerLens.Used, sets Time.timeScale to `scale`, holds it for `hold` real seconds and eases back to 1.
// GameStateManager owns the time scale for pausing (0) and for a new game (1): if somebody else changed it meanwhile, this
// script lets go at once and never overwrites it.
using System.Collections;
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.Core
{
    public class SlowMotion : MonoBehaviour
    {
        [SerializeField] private MesmerLens lens;
        [SerializeField, Range(0.05f, 1f)] private float scale = 0.3f;
        [Tooltip("Real seconds at the slow speed.")]
        [SerializeField, Min(0f)] private float hold = 0.45f;
        [Tooltip("Real seconds to get back to normal speed.")]
        [SerializeField, Min(0.01f)] private float recover = 0.35f;

        private Coroutine running;
        private float mine; // the value this script set last

        private void OnEnable() => lens.Used += OnUsed;

        private void OnDisable()
        {
            lens.Used -= OnUsed;
            if (running != null && IsMine) Time.timeScale = 1f;
            running = null;
        }

        private bool IsMine => Mathf.Approximately(Time.timeScale, mine);

        private void OnUsed(ICommandable target, MesmerOrder order)
        {
            if (running == null && Mathf.Approximately(Time.timeScale, 1f)) running = StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            Set(scale);
            for (float t = 0f; t < hold + recover && IsMine; t += Time.unscaledDeltaTime)
            {
                Set(Mathf.Lerp(scale, 1f, (t - hold) / recover));
                yield return null;
            }
            if (IsMine) Time.timeScale = 1f;
            running = null;
        }

        private void Set(float value) => Time.timeScale = mine = value;
    }
}
