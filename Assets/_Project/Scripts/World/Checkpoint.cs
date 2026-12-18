// A checkpoint at a zone entrance: a trigger box placed in the scene. When the player walks into it,
// Reached fires and CheckpointManager remembers it. SpawnPoint is where (and facing where) the player
// reappears after "Restart from checkpoint".
using System;
using UnityEngine;

namespace Axiom.World
{
    [RequireComponent(typeof(BoxCollider))]
    public class Checkpoint : MonoBehaviour
    {
        [Tooltip("Unique name, saved so the main menu's Continue can find this checkpoint again.")]
        [SerializeField] private string id;
        [SerializeField] private Transform spawnPoint;

        public string Id => id;
        public Transform SpawnPoint => spawnPoint != null ? spawnPoint : transform;
        public event Action<Checkpoint> Reached;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) Reached?.Invoke(this);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0.3f, 1f, 0.4f, 0.25f);
            Gizmos.matrix = transform.localToWorldMatrix;
            var box = GetComponent<BoxCollider>();
            Gizmos.DrawCube(box.center, box.size);
        }
    }
}
