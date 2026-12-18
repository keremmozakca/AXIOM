// RADIO — lets NPCs warn each other through the GuardAlertChannel asset.
//   Broadcast(point, radius): "intruder at <point>", heard by every listener within <radius> of the caller.
//   AlertReceived: fires on the other NPCs; the guard brain turns it into an Investigate order.
// A chasing guard broadcasts once when it starts chasing; civilians will use the same channel to report.
using System;
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.AI
{
    public class AlertBroadcaster : MonoBehaviour
    {
        [SerializeField] private GuardAlertChannel alertChannel;
        [Tooltip("Off for civilians: they can report, but do not receive radio calls.")]
        [SerializeField] private bool receivesAlerts = true;

        public event Action<Vector3> AlertReceived;

        private void OnEnable() => alertChannel.Raised += OnAlert;

        private void OnDisable() => alertChannel.Raised -= OnAlert;

        public void Broadcast(Vector3 reportedPoint, float radius)
        {
            alertChannel.Raise(new GuardAlert(reportedPoint, transform.position, radius, this));
        }

        private void OnAlert(GuardAlert alert)
        {
            if (!receivesAlerts || alert.Sender == this) return;
            if ((alert.SenderPosition - transform.position).sqrMagnitude > alert.Radius * alert.Radius) return;
            AlertReceived?.Invoke(alert.ReportedPoint);
        }
    }
}
