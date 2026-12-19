// Makes a light shimmer like a Tesla coil's discharge: its intensity follows smooth noise around its base value.
// Purely visual; runs only while the light's GameObject is active (a blackout switches the coils off).
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(Light))]
    public class LightFlicker : MonoBehaviour
    {
        [SerializeField] private Light target;
        [Tooltip("Lowest and highest intensity, as a fraction of the base intensity.")]
        [SerializeField] private Vector2 range = new Vector2(0.55f, 1.25f);
        [Tooltip("How fast the shimmer changes.")]
        [SerializeField, Min(0.1f)] private float speed = 9f;

        private float baseIntensity;
        private float seed;

        private void Awake()
        {
            baseIntensity = target.intensity;
            seed = Random.value * 100f;
        }

        private void Update() =>
            target.intensity = baseIntensity * Mathf.Lerp(range.x, range.y, Mathf.PerlinNoise(seed, Time.time * speed));
    }
}
