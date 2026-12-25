// GUARD BODY — a knocked-out guard as something the player can drag away (IDraggable) and hide.
// It is an IInteractable too: "HOLD [E] DRAG BODY" over his shoulders, once he lies still. It gives way to every other
// interactable in reach (the archive key on his belt comes first).
// How the dragging works (Follow, once per frame):
//   - the player holds the shoulders at the grip point; his feet trail behind like a trailer (they stay where they are until
//     the body's length pulls them along), so the body turns by itself when the player goes round a corner;
//   - the feet move with NavMeshAgent.Move, which keeps them on the NavMesh: he is never pulled through a wall. When they hang
//     behind a corner, they go round it: towards the first corner of the NavMesh path to the hands (FreeFeet);
//   - the model is tilted round the feet so that the shoulders hang in the player's hands, also on stairs.
// The guards' and civilians' senses need no change: GuardTakedownTarget.Position follows his hips, so they see the body where
// it lies now, and only at the short dark range when it lies outside the light. HideIn takes it off their list.
using System.Collections;
using Axiom.Core;
using Axiom.Player;
using Axiom.World;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.AI.Guard
{
    public class GuardBody : MonoBehaviour, IInteractable, IDraggable
    {
        [SerializeField] private GuardBrain brain;
        [SerializeField] private GuardTakedownTarget target;
        [SerializeField] private Animator animator;
        [Tooltip("Optional. Switched off when he is knocked out: being dragged must not sound like walking.")]
        [SerializeField] private Behaviour footsteps;
        [SerializeField] private string promptKey = "prompt.drag_body";
        [Tooltip("Seconds after the knock-out until he lies still and can be taken.")]
        [SerializeField, Min(0f)] private float settleTime = 1.6f;
        [Tooltip("Seconds until he lies flat again after the player lets go, or lies in the hiding place.")]
        [SerializeField, Min(0.05f)] private float layDownTime = 0.35f;

        private Transform chest;
        private Transform model;
        private Vector3 modelPosition;
        private Quaternion modelRotation;
        private float lyingSince = float.PositiveInfinity;
        private bool held;
        private bool hidden;

        // Measured when he is grabbed, in his own space: from the feet to the shoulders along the floor, and their height.
        private Vector3 spine = Vector3.back;
        private float restHeight;
        private float tilt;
        private const float CaughtDistance = 0.05f; // the shoulders are this far (m) ahead of the hands: the feet hang behind something
        private NavMeshPath way;

        public Transform LeftArm { get; private set; }
        public Transform RightArm { get; private set; }
        public Vector3 FeetPoint => transform.position;
        public Vector3 GripPoint => new Vector3(chest.position.x, transform.position.y, chest.position.z);
        public bool IsHidden => hidden;

        // IInteractable
        public Vector3 Position => chest.position + Vector3.up * 0.25f;
        public string PromptKey => promptKey;
        public bool GivesWay => true;
        public bool CanInteract => brain.IsUnconscious && !held && !hidden && Time.time >= lyingSince + settleTime;

        private void Awake()
        {
            way = new NavMeshPath();
            model = animator.transform;
            modelPosition = model.localPosition;
            modelRotation = model.localRotation;
            chest = animator.GetBoneTransform(HumanBodyBones.UpperChest);
            if (chest == null) chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            LeftArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            RightArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        }

        private void OnEnable()
        {
            Interactables.Register(this);
            brain.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            Interactables.Unregister(this);
            brain.StateChanged -= OnStateChanged;
        }

        private void OnStateChanged(string state)
        {
            if (!brain.IsUnconscious) return;
            lyingSince = Time.time;
            if (footsteps != null) footsteps.enabled = false;
        }

        public void Interact(GameObject interactor)
        {
            if (CanInteract && interactor.TryGetComponent(out PlayerBodyDrag drag)) drag.Take(this);
        }

        // ---------- Dragging ----------

        public void Grab()
        {
            StopAllCoroutines();
            held = true;
            SetTilt(0f);
            Vector3 local = transform.InverseTransformPoint(chest.position);
            restHeight = local.y;
            spine = new Vector3(local.x, 0f, local.z);
            brain.Agent.updateRotation = false; // this script turns him now
        }

        public float Follow(Vector3 grip, float lift)
        {
            float length = spine.magnitude;
            Vector3 feet = transform.position;
            Vector3 wanted = grip + Flat(feet - grip).normalized * length;
            NavMeshAgent agent = brain.Agent;
            if (agent.isOnNavMesh)
            {
                agent.Move(Flat(wanted - feet));
                float caught = Flat(grip - agent.nextPosition).magnitude - length;
                if (caught > CaughtDistance) FreeFeet(agent, grip, caught);
            }
            feet = agent.nextPosition;

            Vector3 toShoulders = Flat(grip - feet);
            if (toShoulders.sqrMagnitude > 0.01f) transform.rotation = Facing(toShoulders);
            float rise = grip.y + lift - feet.y - restHeight;
            SetTilt(Mathf.Asin(Mathf.Clamp(rise / length, -0.6f, 0.6f)) * Mathf.Rad2Deg);
            return Mathf.Abs(toShoulders.magnitude - length);
        }

        private void FreeFeet(NavMeshAgent agent, Vector3 grip, float distance)
        {
            if (!NavMesh.SamplePosition(grip, out NavMeshHit hands, 1f, NavMesh.AllAreas) ||
                !NavMesh.CalculatePath(agent.nextPosition, hands.position, NavMesh.AllAreas, way) || way.corners.Length < 2) return;
            agent.Move(Vector3.ClampMagnitude(Flat(way.corners[1] - agent.nextPosition), distance));
        }

        public void Drop()
        {
            held = false;
            StartCoroutine(LayDown(transform.position, transform.rotation, null));
        }

        public void HideIn(HidingPlace place)
        {
            held = false;
            hidden = true;
            target.MarkReported(); // off the list: nobody can find him any more
            brain.Agent.enabled = false; // the place may be off the NavMesh, close to a wall
            place.Reserve();
            // Along the sheet, whichever way round is the shorter turn; his middle on the middle of the sheet.
            Vector3 along = place.transform.forward;
            if (Vector3.Dot(along, transform.TransformDirection(spine)) < 0f) along = -along;
            StartCoroutine(LayDown(place.transform.position - along * (spine.magnitude * 0.65f), Facing(along), place));
        }

        private IEnumerator LayDown(Vector3 position, Quaternion rotation, HidingPlace place)
        {
            Vector3 fromPosition = transform.position;
            Quaternion fromRotation = transform.rotation;
            float fromTilt = tilt;
            for (float t = 0f; t < layDownTime; t += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, t / layDownTime);
                if (place != null) transform.SetPositionAndRotation(Vector3.Lerp(fromPosition, position, k), Quaternion.Slerp(fromRotation, rotation, k));
                SetTilt(Mathf.Lerp(fromTilt, 0f, k));
                yield return null;
            }
            SetTilt(0f);
            if (place == null) yield break;
            transform.SetPositionAndRotation(position, rotation);
            foreach (Renderer part in GetComponentsInChildren<Renderer>()) part.enabled = false; // the covered sheet stands in for him
            place.Cover();
        }

        // Turns the body so that his shoulders point along `toShoulders`.
        private Quaternion Facing(Vector3 toShoulders) => Quaternion.LookRotation(toShoulders) * Quaternion.Inverse(Quaternion.LookRotation(spine));

        // Lifts the shoulders by turning the model round the feet (the root itself stays level for the NavMeshAgent).
        private void SetTilt(float degrees)
        {
            tilt = degrees;
            Quaternion lift = Quaternion.AngleAxis(degrees, Vector3.Cross(spine, Vector3.up));
            model.SetLocalPositionAndRotation(lift * modelPosition, lift * modelRotation);
        }

        private static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
