// MESMER EYE GLYPH — GDD: "a gold ∴ ring appears in Lucian's left eye". A small glowing ∴ on the mask's left eye
// (a child of the head bone) plus a gold point light. The glyph shows while the lens has a target it can use
// (eye contact made) and the light flares for flashSeconds when an order is given, so the moment reads even from
// the shoulder camera behind the head. Driven by MesmerLens events only.
using System.Collections;
using Axiom.Core;
using Axiom.Gadgets;
using UnityEngine;

namespace Axiom.VFX
{
    public class MesmerEyeGlyph : MonoBehaviour
    {
        [SerializeField] private MesmerLens lens;
        [SerializeField] private GameObject glyph;
        [SerializeField] private Light flare;
        [SerializeField, Min(0f)] private float flareIntensity = 6f;
        [SerializeField, Min(0.1f)] private float flashSeconds = 1.2f;

        private bool targetReady;

        private void OnEnable()
        {
            lens.TargetChanged += OnTargetChanged;
            lens.Used += OnUsed;
            glyph.SetActive(false);
            flare.enabled = false;
        }

        private void OnDisable()
        {
            lens.TargetChanged -= OnTargetChanged;
            lens.Used -= OnUsed;
        }

        private void OnTargetChanged(ICommandable target, MesmerOrder order)
        {
            targetReady = target != null && !target.WasCommanded;
            glyph.SetActive(targetReady || flare.enabled);
        }

        private void OnUsed(ICommandable target, MesmerOrder order)
        {
            StopAllCoroutines();
            StartCoroutine(Flash());
        }

        // The light flares up and fades out; the glyph stays lit until the flare is gone.
        private IEnumerator Flash()
        {
            glyph.SetActive(true);
            flare.enabled = true;
            for (float t = 0f; t < flashSeconds; t += Time.deltaTime)
            {
                flare.intensity = flareIntensity * (1f - t / flashSeconds);
                yield return null;
            }
            flare.enabled = false;
            glyph.SetActive(targetReady);
        }
    }
}
