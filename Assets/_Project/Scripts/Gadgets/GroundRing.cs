// GROUND RING — a flat circle of light on the floor that shows how far a gadget reaches while the player aims:
// who will hear the resonator (12 m), who will step into the Volta trap (1.5 m). One LineRenderer, pre-placed in the scene
// and switched off; Show moves it and sets its size, Hide puts it out.
using UnityEngine;

namespace Axiom.Gadgets
{
    [RequireComponent(typeof(LineRenderer))]
    public class GroundRing : MonoBehaviour
    {
        [SerializeField] private LineRenderer line;
        [SerializeField, Range(16, 128)] private int segments = 72;
        [Tooltip("Metres above the floor, so that it does not flicker inside it.")]
        [SerializeField, Min(0f)] private float height = 0.06f;

        private static readonly Quaternion LookingUp = Quaternion.LookRotation(Vector3.up, Vector3.forward); // the circle is drawn in its XY plane

        private float drawnRadius = -1f;

        private void Awake() => Hide();

        public void Show(Vector3 centre, float radius)
        {
            transform.SetPositionAndRotation(centre + Vector3.up * height, LookingUp);
            if (!Mathf.Approximately(radius, drawnRadius)) Draw(radius);
            line.enabled = true;
        }

        public void Hide() => line.enabled = false;

        // The points are local to this object, so the circle is only built once per size.
        private void Draw(float radius)
        {
            drawnRadius = radius;
            line.positionCount = segments;
            for (int i = 0; i < segments; i++)
            {
                float angle = i * 2f * Mathf.PI / segments;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
        }
    }
}
