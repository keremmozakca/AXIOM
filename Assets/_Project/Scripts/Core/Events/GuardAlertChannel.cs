// The guards' radio. A guard that starts chasing (and later a civilian who reports AXIOM) raises an alert;
// every guard within the alert radius of the sender goes to investigate the reported point.
using UnityEngine;

namespace Axiom.Core.Events
{
    public readonly struct GuardAlert
    {
        public readonly Vector3 ReportedPoint;  // where the player was seen
        public readonly Vector3 SenderPosition; // where the radio call came from
        public readonly float Radius;
        public readonly Object Sender;

        public GuardAlert(Vector3 reportedPoint, Vector3 senderPosition, float radius, Object sender)
        {
            ReportedPoint = reportedPoint;
            SenderPosition = senderPosition;
            Radius = radius;
            Sender = sender;
        }
    }

    [CreateAssetMenu(fileName = "GuardAlertChannel", menuName = "AXIOM/Events/Guard Alert Channel")]
    public class GuardAlertChannel : EventChannel<GuardAlert> { }
}
