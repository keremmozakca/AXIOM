// LIGHT ZONE — an invisible box laid over the pool of light around a lamp.
// PlayerLightExposure asks every frame how much light there is at the player's chest: 0 outside every zone, rising to 1
// over the first edgeFade metres inside (soft edge). Guards then see him more clearly. Asking each frame (instead of counting trigger enter/exit) stays correct
// when the player is teleported to a checkpoint. Every enabled zone adds itself to the shared All list,
// so nothing has to be found or wired by hand. The yellow gizmo shows the zone in the Scene view.
using System.Collections.Generic;
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(BoxCollider))]
    public class LightZone : MonoBehaviour
    {
        [SerializeField] private BoxCollider box;
        [Tooltip("Metres from the edge of the zone inwards until the light counts as full.")]
        [SerializeField, Min(0.01f)] private float edgeFade = 0.75f;

        private static readonly List<LightZone> all = new List<LightZone>();
        public static IReadOnlyList<LightZone> All => all;

        // Is this point inside any light zone? Used for the player and for knocked-out bodies.
        public static bool IsLit(Vector3 worldPoint)
        {
            foreach (LightZone zone in all)
                if (zone.Contains(worldPoint)) return true;
            return false;
        }

        // 0 = dark, 1 = full light; the brightest zone counts.
        public static float LevelAt(Vector3 worldPoint)
        {
            float level = 0f;
            foreach (LightZone zone in all) level = Mathf.Max(level, zone.Level(worldPoint));
            return level;
        }

        private void OnEnable() => all.Add(this);

        private void OnDisable() => all.Remove(this);

        // The box is checked in its own local space, so a rotated zone works too.
        public bool Contains(Vector3 worldPoint)
        {
            Vector3 local = transform.InverseTransformPoint(worldPoint) - box.center;
            Vector3 half = box.size * 0.5f;
            return Mathf.Abs(local.x) <= half.x && Mathf.Abs(local.y) <= half.y && Mathf.Abs(local.z) <= half.z;
        }

        private float Level(Vector3 worldPoint)
        {
            if (!Contains(worldPoint)) return 0f;
            Vector3 local = transform.InverseTransformPoint(worldPoint) - box.center;
            float inside = Mathf.Min(box.size.x * 0.5f - Mathf.Abs(local.x), box.size.z * 0.5f - Mathf.Abs(local.z));
            return Mathf.Clamp01(inside / edgeFade);
        }

        private void OnDrawGizmos()
        {
            if (box == null) return;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.75f, 0.3f, 0.12f);
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = new Color(1f, 0.75f, 0.3f, 0.6f);
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
