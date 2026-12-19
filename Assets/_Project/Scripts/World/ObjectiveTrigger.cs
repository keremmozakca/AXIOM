// An invisible box that completes an objective when the player walks into it ("Leave the amphitheatre",
// "Enter the Great Library"). ObjectiveManager ignores it unless its objective is the current one.
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(BoxCollider))]
    public class ObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private ObjectiveData objective;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) objectives.Complete(objective);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.3f, 0.25f);
            Gizmos.matrix = transform.localToWorldMatrix;
            var box = GetComponent<BoxCollider>();
            Gizmos.DrawCube(box.center, box.size);
        }
    }
}
