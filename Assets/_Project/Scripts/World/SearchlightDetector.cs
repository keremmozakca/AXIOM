// SEARCHLIGHT DETECTOR — the searchlight works like one more Concordat eye.
// Every frame it asks "is the player inside my beam?", cheapest check first:
//   1. Distance: closer than the Spot Light's range?
//   2. Angle:    inside the cone (half of the Spot Light's spot angle)?
//   3. Line of sight: a Linecast from the lens to the player's chest (walls, hedges and smoke block it).
// While the player is in the beam they count as lit, so guards see them at full range.
// After spotTime seconds in the beam it radios every guard within alertRadius to investigate the player's
// position (the same GuardAlertChannel the guards use), then waits cooldown seconds before calling again.
using Axiom.AI;
using Axiom.Player;
using UnityEngine;

namespace Axiom.World
{
    public class SearchlightDetector : MonoBehaviour
    {
        [SerializeField] private Light beam;
        [SerializeField] private StealthTarget target;
        [SerializeField] private PlayerLightExposure exposure;
        [SerializeField] private AlertBroadcaster radio;
        [Tooltip("Layers that block the beam. Environment + VisionBlocker.")]
        [SerializeField] private LayerMask occlusionMask;

        [Tooltip("Seconds the player must stay in the beam before the searchlight calls the guards.")]
        [SerializeField, Min(0f)] private float spotTime = 0.6f;
        [SerializeField, Min(0f)] private float alertRadius = 40f;
        [Tooltip("Seconds between two radio calls.")]
        [SerializeField, Min(0f)] private float cooldown = 6f;
        [SerializeField] private bool logDetections;

        private readonly Vector3[] sightPoints = new Vector3[StealthTarget.SightPointCount];
        private float timeInBeam;
        private float nextAlertTime;

        public bool PlayerInBeam { get; private set; }

        private void Update()
        {
            PlayerInBeam = IsPlayerInBeam();
            if (!PlayerInBeam)
            {
                timeInBeam = 0f;
                return;
            }

            exposure.LightByBeam();
            timeInBeam += Time.deltaTime;
            if (timeInBeam < spotTime || Time.time < nextAlertTime) return;

            radio.Broadcast(target.Position, alertRadius);
            nextAlertTime = Time.time + cooldown;
            if (logDetections) Debug.Log($"[AXIOM] Searchlight spotted the player at {target.Position}.", this);
        }

        private bool IsPlayerInBeam()
        {
            if (target.IsDead) return false;
            target.GetSightPoints(sightPoints);
            Vector3 origin = beam.transform.position;
            Vector3 chest = sightPoints[1];
            Vector3 toChest = chest - origin;

            if (toChest.sqrMagnitude > beam.range * beam.range) return false;                       // 1. distance
            if (Vector3.Angle(beam.transform.forward, toChest) > beam.spotAngle * 0.5f) return false; // 2. angle
            return !Physics.Linecast(origin, chest, occlusionMask, QueryTriggerInteraction.Ignore);    // 3. sight
        }

        private void OnDrawGizmosSelected()
        {
            if (beam == null) return;
            Gizmos.color = PlayerInBeam ? new Color(1f, 0.3f, 0.2f) : new Color(1f, 0.8f, 0.4f, 0.6f);
            Gizmos.DrawRay(beam.transform.position, beam.transform.forward * beam.range);
        }
    }
}
