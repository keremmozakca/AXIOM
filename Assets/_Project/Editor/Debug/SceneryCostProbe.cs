// Debug tool: what does a part of the scenery cost? Menus, in Play mode:
//   AXIOM/Debug/Compare Interior Props Cost (12 s) : the "Furniture_*" groups and every lamp model (R3)
//   AXIOM/Debug/Compare Landscape Cost (12 s)      : the forest and the city, the whole "Landscape" root (R4)
// Four 3 s rounds at the player's position: shown, hidden, shown, hidden. It logs the median CPU, GPU and frame time of both states and the scene's draw calls and triangles.
// Comparing inside one session leaves out the state of the machine (battery, memory, other programs), which a single
// measurement cannot. Everything is always shown again at the end.
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class SceneryCostProbe
    {
        private const double RoundSeconds = 3.0;
        private const int Rounds = 4, WarmUpFrames = 5;
        private static readonly string[] Counters =
            { "CPU Main Thread Frame Time", "GPU Frame Time", "Draw Calls Count", "SetPass Calls Count", "Triangles Count" };

        private static string label;
        private static List<GameObject> props;
        private static List<double>[,] samples; // [hidden ? 1 : 0, counter]; the last column is the frame time
        private static ProfilerRecorder[] recorders;
        private static int round, lastFrame, skip;
        private static double roundEnd;

        [MenuItem("AXIOM/Debug/Compare Interior Props Cost (12 s)")]
        private static void InteriorProps() => Start("Interior props", t => t.name.StartsWith("Furniture_") || t.name == "LampModel");

        [MenuItem("AXIOM/Debug/Compare Landscape Cost (12 s)")]
        private static void Landscape() => Start("Landscape", t => t.parent == null && t.name == "Landscape");

        private static void Start(string what, System.Func<Transform, bool> belongs)
        {
            label = what;
            props = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(belongs).Select(t => t.gameObject).ToList();
            samples = new List<double>[2, Counters.Length + 1];
            for (int s = 0; s < 2; s++)
            for (int c = 0; c <= Counters.Length; c++) samples[s, c] = new List<double>();
            recorders = Counters.Select((name, i) =>
                ProfilerRecorder.StartNew(i == 0 ? ProfilerCategory.Internal : ProfilerCategory.Render, name)).ToArray();
            round = -1;
            NextRound();
            EditorApplication.update -= Sample;
            EditorApplication.update += Sample;
        }

        [MenuItem("AXIOM/Debug/Compare Interior Props Cost (12 s)", true)]
        [MenuItem("AXIOM/Debug/Compare Landscape Cost (12 s)", true)]
        private static bool InPlayMode() => EditorApplication.isPlaying;

        private static void NextRound()
        {
            round++;
            foreach (GameObject prop in props) if (prop != null) prop.SetActive(round % 2 == 0);
            skip = WarmUpFrames;
            lastFrame = Time.frameCount;
            roundEnd = EditorApplication.timeSinceStartup + RoundSeconds;
        }

        private static void Sample()
        {
            if (Time.frameCount != lastFrame)
            {
                lastFrame = Time.frameCount;
                if (skip-- <= 0)
                {
                    for (int c = 0; c < Counters.Length; c++)
                        if (recorders[c].Valid && recorders[c].LastValue > 0) samples[round % 2, c].Add(recorders[c].LastValue);
                    samples[round % 2, Counters.Length].Add(Time.unscaledDeltaTime * 1000.0);
                }
            }
            if (EditorApplication.isPlaying && EditorApplication.timeSinceStartup < roundEnd) return;
            NextRound();
            if (EditorApplication.isPlaying && round < Rounds) return; // round == Rounds is even: props are shown again
            EditorApplication.update -= Sample;
            foreach (ProfilerRecorder recorder in recorders) recorder.Dispose();
            if (!EditorApplication.isPlaying) return;
            Debug.Log($"[AXIOM] {label} cost ({props.Count} objects): with {Line(0)} | without {Line(1)}");
        }

        private static string Line(int state) =>
            $"CPU {Median(state, 0) * 1e-6:0.0} ms, GPU {Median(state, 1) * 1e-6:0.0} ms, frame {Median(state, 5):0.0} ms, " +
            $"{Median(state, 2):0} draws, {Median(state, 3):0} set-pass, {Median(state, 4) / 1000.0:0}k tris";

        private static double Median(int state, int counter)
        {
            List<double> values = samples[state, counter].OrderBy(v => v).ToList();
            return values.Count == 0 ? 0 : values[values.Count / 2];
        }
    }
}
