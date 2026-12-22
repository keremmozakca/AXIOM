// CIVILIAN COMMAND RECEIVER — lets the Mesmer Lens give a frightened civilian the order "Forget" (ICommandable, GDD "Siper
// alma: Unut emri"). He forgets what scared him, goes back to his work and does not notice AXIOM for the order's seconds:
// no scream, no report to the guards.
// Possible once per civilian, while he is alarmed or getting suspicious and looks at AXIOM; someone who cowers with his
// head covered is close enough to be spoken to and needs no eye contact.
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianCommandReceiver : MonoBehaviour, ICommandable
    {
        [SerializeField] private CivilianBrain brain;
        [SerializeField] private VisionSensor vision;
        [SerializeField] private SuspicionMeter suspicion;
        [Tooltip("Below this suspicion a calm civilian has not really noticed AXIOM: the lens ignores him.")]
        [SerializeField, Range(0f, 1f)] private float minimumSuspicion = 0.2f;
        [SerializeField] private float eyeHeight = 1.5f;

        public Transform Body => transform;
        public Vector3 EyePosition => transform.position + Vector3.up * eyeHeight;
        public MesmerOrder PreferredOrder => MesmerOrder.Forget;

        public MesmerBlock Block
        {
            get
            {
                if (!brain.IsScared && suspicion.Value < minimumSuspicion) return MesmerBlock.Unavailable;
                if (wasCommanded) return MesmerBlock.AlreadyCommanded;
                return brain.IsCowering || vision.CanSeeTarget ? MesmerBlock.None : MesmerBlock.NoEyeContact;
            }
        }

        private bool wasCommanded;

        private void OnEnable() => Commandables.Register(this);

        private void OnDisable() => Commandables.Unregister(this);

        public bool TryCommand(MesmerOrder order, Vector3 point, float seconds)
        {
            if (order != MesmerOrder.Forget || Block != MesmerBlock.None) return false;
            wasCommanded = true;
            brain.Forget(seconds);
            return true;
        }
    }
}
