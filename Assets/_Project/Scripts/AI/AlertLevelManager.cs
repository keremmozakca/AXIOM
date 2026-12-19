// ALERT LEVEL MANAGER — turns the states of all guards into one world alert level: Calm, Tense or Alarm.
//   Alarm: at least one guard is in Chase or Attack.
//   Tense: at least one guard is Suspicious, Investigating or Searching.
//   Calm:  everyone else (patrolling, or knocked out for good).
// It listens to every guard's StateChanged event, so nothing is polled. The level goes UP at once, but comes
// DOWN only after it has stayed lower for a few seconds (calmDownDelay), so a guard that loses sight of the
// player for a moment does not make the music jump back and forth. LevelChanged fires on every change.
// RaiseGeneralAlarm(seconds) (the tower broadcast) holds the level at Alarm for that long, whatever the
// guards are doing; afterwards the level follows the guards again.
using System;
using Axiom.AI.Guard;
using Axiom.Core;
using UnityEngine;

namespace Axiom.AI
{
    public class AlertLevelManager : MonoBehaviour
    {
        [Tooltip("Every guard in the level (filled in by the music setup tool).")]
        [SerializeField] private GuardBrain[] guards;
        [Tooltip("Seconds a lower level must last before the alert level drops to it.")]
        [SerializeField, Min(0f)] private float calmDownDelay = 6f;
        [Tooltip("Write every level change to the Console (off by default; handy in the demo).")]
        [SerializeField] private bool logChanges;

        public event Action<AlertLevel> LevelChanged;

        public AlertLevel Level { get; private set; } = AlertLevel.Calm;
        public bool IsGeneralAlarm => Time.time < forcedUntil;

        private AlertLevel pendingLevel = AlertLevel.Calm;
        private float dropTime = float.PositiveInfinity; // when the pending lower level takes over
        private float forcedUntil = float.NegativeInfinity; // general alarm end time

        private void OnEnable()
        {
            foreach (GuardBrain guard in guards) guard.StateChanged += OnGuardStateChanged;
        }

        private void OnDisable()
        {
            foreach (GuardBrain guard in guards) guard.StateChanged -= OnGuardStateChanged;
        }

        // Only runs the timer of a pending drop; returns at once in every other frame.
        private void Update()
        {
            if (Time.time < dropTime) return;
            dropTime = float.PositiveInfinity;
            SetLevel(HighestGuardLevel()); // the guards' level right now (also when a general alarm runs out)
        }

        public void RaiseGeneralAlarm(float seconds)
        {
            forcedUntil = Time.time + seconds;
            dropTime = forcedUntil; // look at the guards again when it ends
            SetLevel(AlertLevel.Alarm);
        }

        private void OnGuardStateChanged(string stateName)
        {
            if (Time.time < forcedUntil) return; // held at Alarm by the general alarm
            AlertLevel highest = HighestGuardLevel();
            if (highest >= Level)
            {
                dropTime = float.PositiveInfinity; // cancel any pending drop
                SetLevel(highest);
            }
            else if (highest != pendingLevel || float.IsPositiveInfinity(dropTime))
            {
                pendingLevel = highest;
                dropTime = Time.time + calmDownDelay;
            }
        }

        private AlertLevel HighestGuardLevel()
        {
            AlertLevel highest = AlertLevel.Calm;
            foreach (GuardBrain guard in guards)
            {
                if (guard.IsInCombat) return AlertLevel.Alarm;
                if (!guard.IsCalm && !guard.IsUnconscious) highest = AlertLevel.Tense;
            }
            return highest;
        }

        private void SetLevel(AlertLevel level)
        {
            pendingLevel = level;
            if (level == Level) return;
            if (logChanges) Debug.Log($"[AXIOM] alert level {Level} -> {level}", this);
            Level = level;
            LevelChanged?.Invoke(level);
        }
    }
}
