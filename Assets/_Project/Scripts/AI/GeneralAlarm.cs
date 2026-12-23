// GENERAL ALARM — the finale. GDD: after the broadcast "every guard heads for the tower".
// When its trigger objective (the broadcast) is completed, for `seconds` (60):
//   - AlertLevelManager is held at Alarm (the alarm music layer plays),
//   - the tower's red alarm lamps switch on and the bell tolls every bellInterval seconds,
//   - every recallInterval seconds each conscious guard gets a rally point in the tower as a new point of
//     interest (GuardBrain.ReceiveStimulus), so even the Courtyard guards walk all the way to the tower.
//     A guard already chasing the player ignores it and keeps chasing.
//   - the civilians withdraw to a safe place until it is over (CivilianBrain.Withdraw).
// Then the lamps go off and the guards finish their search on their own. Update runs only during the alarm.
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Audio;
using Axiom.Core.Objectives;
using UnityEngine;

namespace Axiom.AI
{
    public class GeneralAlarm : MonoBehaviour
    {
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("The alarm starts when this objective is completed (the broadcast).")]
        [SerializeField] private ObjectiveData triggerObjective;
        [SerializeField] private AlertLevelManager alertLevel;
        [Tooltip("Every guard in the level.")]
        [SerializeField] private GuardBrain[] guards;
        [Tooltip("Every civilian in the level.")]
        [SerializeField] private CivilianBrain[] civilians;
        [Tooltip("Points in the tower the guards are sent to (spread out, so they do not all stand on one spot).")]
        [SerializeField] private Transform[] rallyPoints;
        [SerializeField, Min(1f)] private float seconds = 60f;
        [Tooltip("How often (s) the guards are sent to the tower again while the alarm lasts.")]
        [SerializeField, Min(1f)] private float recallInterval = 8f;

        [Header("Lamps and bell")]
        [SerializeField] private GameObject alarmLights;
        [SerializeField] private AudioSource bellSource;
        [SerializeField] private SoundSet bellSound;
        [SerializeField, Min(0.5f)] private float bellInterval = 3f;

        public bool IsActive { get; private set; }

        private float endTime;
        private float nextRecall;
        private float nextBell;

        private void Awake()
        {
            alarmLights.SetActive(false);
            objectives.ObjectiveCompleted += OnObjectiveCompleted;
            enabled = false;
        }

        private void OnDestroy() => objectives.ObjectiveCompleted -= OnObjectiveCompleted;

        private void OnObjectiveCompleted(ObjectiveData objective, bool instant)
        {
            if (objective == triggerObjective && !instant && !IsActive) Raise();
        }

        public void Raise()
        {
            IsActive = true;
            endTime = Time.time + seconds;
            nextRecall = Time.time;
            nextBell = Time.time;
            alarmLights.SetActive(true);
            alertLevel.RaiseGeneralAlarm(seconds);
            foreach (CivilianBrain civilian in civilians) civilian.Withdraw(seconds);
            Debug.Log($"[AXIOM] General alarm for {seconds:0} s");
            enabled = true;
        }

        private void Update()
        {
            if (Time.time >= endTime)
            {
                End();
                return;
            }
            if (Time.time >= nextRecall)
            {
                nextRecall += recallInterval;
                SendGuardsToTower();
            }
            if (Time.time >= nextBell)
            {
                nextBell += bellInterval;
                if (bellSound != null) bellSound.PlayOn(bellSource);
            }
        }

        private void SendGuardsToTower()
        {
            for (int i = 0; i < guards.Length; i++)
            {
                if (guards[i] == null || guards[i].IsUnconscious) continue;
                guards[i].ReceiveStimulus(rallyPoints[i % rallyPoints.Length].position);
            }
        }

        private void End()
        {
            IsActive = false;
            enabled = false;
            alarmLights.SetActive(false);
            Debug.Log("[AXIOM] General alarm over");
        }
    }
}
