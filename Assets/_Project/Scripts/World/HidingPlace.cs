// HIDING PLACE — a canvas sheet on the floor. A knocked-out guard who is laid here is covered up and never found.
// It has two looks, both pre-placed in the scene: `flat` (the sheet lies there, free) and `covered` (the sheet over a body).
// Every place adds itself to a list, so the player's drag script can look for the nearest free one without any Find.
// One body per place: that is the limit on how many guards can disappear for good.
using System.Collections;
using System.Collections.Generic;
using Axiom.Audio;
using UnityEngine;

namespace Axiom.World
{
    public class HidingPlace : MonoBehaviour
    {
        [SerializeField] private GameObject flat;
        [SerializeField] private GameObject covered;
        [SerializeField] private AudioOneShotPool audioPool;
        [SerializeField] private SoundSet coverSound;
        [Tooltip("Seconds until the sheet has settled over the body.")]
        [SerializeField, Min(0.05f)] private float coverSeconds = 0.3f;

        private static readonly List<HidingPlace> all = new List<HidingPlace>();
        public static IReadOnlyList<HidingPlace> All => all;

        public bool IsFree { get; private set; } = true;

        private void Awake() => covered.SetActive(false);

        private void OnEnable() => all.Add(this);

        private void OnDisable() => all.Remove(this);

        // The nearest free place within reach (m) of a point, or null.
        public static HidingPlace Nearest(Vector3 point, float reach)
        {
            HidingPlace best = null;
            foreach (HidingPlace place in all)
            {
                float distance = Vector3.Distance(point, place.transform.position);
                if (!place.IsFree || distance > reach) continue;
                best = place;
                reach = distance;
            }
            return best;
        }

        // Somebody is being laid here: nobody else fits.
        public void Reserve() => IsFree = false;

        // He lies in place: the sheet goes over him.
        public void Cover()
        {
            flat.SetActive(false);
            covered.SetActive(true);
            if (audioPool != null) audioPool.Play(coverSound, transform.position);
            StartCoroutine(Settle());
        }

        private IEnumerator Settle()
        {
            Transform sheet = covered.transform;
            for (float t = 0f; t < coverSeconds; t += Time.deltaTime)
            {
                sheet.localScale = new Vector3(1f, Mathf.SmoothStep(1.6f, 1f, t / coverSeconds), 1f); // thrown over, then it sinks
                yield return null;
            }
            sheet.localScale = Vector3.one;
        }
    }
}
