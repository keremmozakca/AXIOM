// The "!" above a civilian's head (GDD: "freezes, a '!' appears above its head"). Shown while the civilian is
// scared (Notice, Flee, Report, Cower), red while it runs to report; hidden in Routine and Calm.
// It changes only on CivilianBrain.StateChanged; the per-frame work (facing the camera) runs only while shown.
using TMPro;
using UnityEngine;

namespace Axiom.AI.Civilian
{
    public class CivilianAlertMark : MonoBehaviour
    {
        [SerializeField] private CivilianBrain brain;
        [SerializeField] private TextMeshPro mark;
        [Tooltip("The Main Camera. Set on each scene instance by the civilian setup tool.")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Color scaredColour = new Color(1f, 0.8f, 0.2f);
        [SerializeField] private Color reportColour = new Color(1f, 0.23f, 0.18f);

        // Subscribed in Awake (not OnEnable): the component switches itself off whenever the mark is hidden.
        private void Awake()
        {
            brain.StateChanged += OnStateChanged;
            Show(false);
        }

        private void OnDestroy() => brain.StateChanged -= OnStateChanged;

        private void OnStateChanged(string state)
        {
            bool scared = state != "Routine" && state != "Calm" && state != "Retreat";
            mark.color = state == "Report" ? reportColour : scaredColour;
            Show(scared);
        }

        private void Show(bool visible)
        {
            mark.enabled = visible;
            enabled = visible;
        }

        private void LateUpdate()
        {
            if (cameraTransform != null) transform.rotation = Quaternion.LookRotation(transform.position - cameraTransform.position);
        }
    }
}
