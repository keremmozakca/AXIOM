// RUN STATS — what the victory screen reports about this run, and the title it earns.
//   Time       : seconds actually played (paused time does not count: Time.timeSinceLevelLoad follows timeScale). Time and all
//                counters stop when the last objective is done, so the closing film does not count.
//   Detections : how often the world went to Alarm because a guard was chasing the player (the tower's general
//                alarm does not count).
//   Takedowns  : guards knocked out (PlayerTakedown.Performed).
//   Gadgets    : charges spent (GadgetBelt.ChargesChanged going down).
//   Title      : Ghost = never detected; Brute = detected bruteDetections times or more; Strategist = the rest.
// "Restart from checkpoint" reloads the scene, so the numbers live in static fields that survive the reload;
// they start from zero when a run begins from the start (no checkpoint restored). Everything arrives as an event.
using System.Collections.Generic;
using Axiom.AI;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.Player;
using UnityEngine;

namespace Axiom.Core
{
    public enum RunTitle { Ghost, Strategist, Brute }

    public class RunStats : MonoBehaviour
    {
        [SerializeField] private CheckpointManager checkpoints;
        [Tooltip("The run ends with its last objective.")]
        [SerializeField] private ObjectiveManager objectives;
        [SerializeField] private AlertLevelManager alertLevel;
        [SerializeField] private PlayerTakedown takedown;
        [SerializeField] private GadgetBelt belt;
        [Tooltip("Detected this many times or more = Brute.")]
        [SerializeField, Min(1)] private int bruteDetections = 3;

        private static float carriedTime; // seconds played in earlier loads of this run
        private static int detections, takedowns, gadgetsUsed;

        private float finishedAt = -1f; // seconds of this load; -1 = the run goes on

        private readonly Dictionary<GadgetData, int> lastCharges = new Dictionary<GadgetData, int>();

        public float Seconds => carriedTime + (finishedAt >= 0f ? finishedAt : Time.timeSinceLevelLoad);
        public int Detections => detections;
        public int Takedowns => takedowns;
        public int GadgetsUsed => gadgetsUsed;
        public RunTitle Title => detections == 0 ? RunTitle.Ghost : detections >= bruteDetections ? RunTitle.Brute : RunTitle.Strategist;

        // Statics are not cleared when Domain Reload is off in the Editor; clear them at every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => ResetRun();

        private static void ResetRun()
        {
            carriedTime = 0f;
            detections = takedowns = gadgetsUsed = 0;
        }

        private void OnEnable()
        {
            alertLevel.LevelChanged += OnAlertLevelChanged;
            takedown.Performed += OnTakedown;
            belt.ChargesChanged += OnChargesChanged;
            objectives.AllCompleted += OnRunFinished;
        }

        private void OnDisable()
        {
            objectives.AllCompleted -= OnRunFinished;
            StopCounting();
        }

        private void OnRunFinished()
        {
            finishedAt = Time.timeSinceLevelLoad;
            StopCounting();
        }

        private void StopCounting()
        {
            alertLevel.LevelChanged -= OnAlertLevelChanged;
            takedown.Performed -= OnTakedown;
            belt.ChargesChanged -= OnChargesChanged;
        }

        private void Start()
        {
            if (checkpoints.Current == null) ResetRun(); // a run from the very start
        }

        // The scene is being unloaded (checkpoint reload, main menu): keep the time played so far.
        private void OnDestroy() => carriedTime += Time.timeSinceLevelLoad;

        private void OnAlertLevelChanged(AlertLevel level)
        {
            if (level == AlertLevel.Alarm && !alertLevel.IsGeneralAlarm) detections++;
        }

        private void OnTakedown() => takedowns++;

        private void OnChargesChanged(GadgetData gadget, int current, int max)
        {
            if (lastCharges.TryGetValue(gadget, out int last) && current < last) gadgetsUsed += last - current;
            lastCharges[gadget] = current;
        }
    }
}
