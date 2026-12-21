// Debug tool for ROADMAP Faz 4 (performance). Menu: AXIOM/Debug/Measure Frame Rate (5 s), in Play mode.
// For five seconds it records every frame's unscaled time and then logs the average FPS, the 1 % low (the
// average of the slowest 1 % of frames) and the worst frame, with the player's position and the Game view
// size. Editor numbers include the Editor's own overhead, so a build is faster; use it to compare zones and
// changes, and set the Game view to 1920x1080 for the GPU cost of the target resolution. VSync and the target
// frame rate are lifted while it measures (and put back after). If the driver still caps the frame rate, the
// CPU and GPU frame times (the work of a frame, without the wait for the screen) show the real headroom.
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class FrameRateProbe
    {
        private const double Seconds = 5.0;
        private static readonly List<float> frames = new List<float>();
        private static double end;
        private static int lastFrame;
        private static int savedVSync, savedTarget;
        private static ProfilerRecorder cpuRecorder, gpuRecorder;
        private static readonly List<double> cpuTimes = new List<double>(), gpuTimes = new List<double>();

        [MenuItem("AXIOM/Debug/Measure Frame Rate (5 s)")]
        private static void Start()
        {
            frames.Clear();
            cpuTimes.Clear();
            gpuTimes.Clear();
            cpuRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Main Thread Frame Time");
            gpuRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "GPU Frame Time");
            savedVSync = QualitySettings.vSyncCount;
            savedTarget = Application.targetFrameRate;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            lastFrame = Time.frameCount;
            end = EditorApplication.timeSinceStartup + Seconds;
            EditorApplication.update -= Sample;
            EditorApplication.update += Sample;
        }

        [MenuItem("AXIOM/Debug/Measure Frame Rate (5 s)", true)]
        private static bool InPlayMode() => EditorApplication.isPlaying;

        private static void Sample()
        {
            if (Time.frameCount != lastFrame) // one sample per rendered frame
            {
                lastFrame = Time.frameCount;
                frames.Add(Time.unscaledDeltaTime);
                if (cpuRecorder.Valid && cpuRecorder.LastValue > 0) cpuTimes.Add(cpuRecorder.LastValue * 1e-6);
                if (gpuRecorder.Valid && gpuRecorder.LastValue > 0) gpuTimes.Add(gpuRecorder.LastValue * 1e-6);
            }
            if (EditorApplication.timeSinceStartup < end || !EditorApplication.isPlaying) return;
            EditorApplication.update -= Sample;
            QualitySettings.vSyncCount = savedVSync;
            Application.targetFrameRate = savedTarget;
            cpuRecorder.Dispose();
            gpuRecorder.Dispose();
            if (frames.Count == 0) return;
            float average = frames.Count / frames.Sum();
            List<float> slowest = frames.OrderByDescending(t => t).Take(Mathf.Max(1, frames.Count / 100)).ToList();
            var player = Object.FindFirstObjectByType<CharacterController>();
            Debug.Log($"[AXIOM] Frame rate at {(player != null ? player.transform.position.ToString("0") : "?")}, " +
                      $"{Screen.width}x{Screen.height}, quality {QualitySettings.names[QualitySettings.GetQualityLevel()]}: " +
                      $"average {average:0} FPS, 1% low {1f / slowest.Average():0} FPS, worst frame {frames.Max() * 1000f:0.0} ms ({frames.Count} frames); " +
                      $"CPU main thread {Ms(cpuTimes)}, GPU {Ms(gpuTimes)}");
        }

        private static string Ms(List<double> times) =>
            times.Count == 0 ? "n/a" : $"{times.Average():0.0} ms avg / {times.Max():0.0} ms max";
    }
}
