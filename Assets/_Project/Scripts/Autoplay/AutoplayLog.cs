// AUTOPLAY LOG — what happened during an Autoplay run: one "[AUTOPLAY]" line per event in the Console and, in the Editor's tests, a
// screenshot per objective, alarm and death in <project>/Screenshots/Autoplay (not in git), and a summary at the end.
using System.Collections.Generic;
using System.IO;
using System.Text;
using Axiom.AI.Guard;
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEngine;

namespace Axiom.Autoplay
{
    public sealed class AutoplayLog
    {
        private const string Folder = "Screenshots/Autoplay";

        private readonly float startTime = Time.realtimeSinceStartup;
        private readonly StringBuilder summary = new StringBuilder();
        private readonly HashSet<GuardBrain> chasing = new HashSet<GuardBrain>();
        private float objectiveStart;
        private string objectiveName;
        private float lastHealth = -1f, damageHere;
        private int alarmsHere, deathsHere, shot;
        private readonly bool pictures;

        public AutoplayLog(bool pictures)
        {
            this.pictures = pictures;
            if (!pictures) return;
            if (Directory.Exists(Folder))
                foreach (string old in Directory.GetFiles(Folder, "*.png")) File.Delete(old); // the previous run's pictures
            Directory.CreateDirectory(Folder);
        }

        public void Write(string message) => Debug.Log($"[AUTOPLAY] {Time.realtimeSinceStartup - startTime:0}s {message}");

        public void Listen(GuardBrain[] guards)
        {
            lastHealth = -1f;
            chasing.Clear();
            foreach (GuardBrain guard in guards) guard.StateChanged += state => OnGuardState(guard, state);
        }

        private void OnGuardState(GuardBrain guard, string state)
        {
            if (state is "Patrol" or "Post" or "Search" or "Unconscious") chasing.Remove(guard);
            if (state != "Chase" || !chasing.Add(guard)) return;
            alarmsHere++;
            Write($"seen by {guard.name} at {guard.Vision.DistanceToTarget:0.0} m ({(guard.Target.IsLit ? "lit" : "dark")})");
            Shot("alarm");
        }

        public void Watch(PlayerHealth health)
        {
            if (lastHealth >= 0f && health.Current < lastHealth) damageHere += lastHealth - health.Current;
            lastHealth = health.Current;
        }

        public void Objective(ObjectiveData next)
        {
            Close();
            objectiveName = next != null ? next.name : null;
            objectiveStart = Time.realtimeSinceStartup;
            damageHere = 0f;
            alarmsHere = deathsHere = 0;
            if (next == null) return;
            Write($"now {objectiveName}");
            Shot(objectiveName);
        }

        public void Death(Vector3 position, int count)
        {
            deathsHere = count;
            Write($"DIED at {position:F1} ({count}x at this objective)");
            Shot("death");
        }

        public void Summary(string result)
        {
            Close();
            Shot(result);
            Debug.Log($"[AUTOPLAY] {result} after {Time.realtimeSinceStartup - startTime:0} s\n{summary}[AUTOPLAY] end of report");
        }

        private void Close()
        {
            if (objectiveName == null) return;
            summary.AppendLine($"  {objectiveName,-22} {Time.realtimeSinceStartup - objectiveStart,5:0} s   seen {alarmsHere}   " +
                               $"damage {damageHere,4:0}   deaths {deathsHere}");
            objectiveName = null;
        }

        private void Shot(string label)
        {
            if (pictures) ScreenCapture.CaptureScreenshot($"{Folder}/{shot++:00}_{label.Replace(' ', '_')}.png");
        }
    }
}
