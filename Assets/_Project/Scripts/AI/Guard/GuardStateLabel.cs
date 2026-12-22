// STATE LABEL — writes the guard's current state and suspicion above his head in the Scene view (for the live demo).
// Editor only: in a build this component does nothing.
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardStateLabel : MonoBehaviour
    {
        [SerializeField] private GuardBrain brain;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (brain == null) return;
            string suspicion = brain.Suspicion != null ? $" {brain.Suspicion.Value:P0}" : string.Empty;
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2.4f, brain.CurrentStateName + suspicion);
        }
#endif
    }
}
