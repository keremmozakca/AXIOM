// The player's control and graphics choices from the settings menu (Faz 4): look sensitivity, invert Y and the
// quality level. Saved in PlayerPrefs like the volumes, so they survive restarts. Load() runs once per scene
// (VolumeStartup); PlayerCameraLook reads the two cached values every frame (no PlayerPrefs reads per frame).
//   Look sensitivity : a multiplier on CameraLookSettings (mouse and stick), 0.25x .. 3x.
//   Invert Y         : flips the vertical look, on top of CameraLookSettings.invertY.
//   Quality          : a Unity quality level (ProjectSettings > Quality: Low, High), applied at once.
using System;
using UnityEngine;

namespace Axiom.Player
{
    [CreateAssetMenu(fileName = "PlayerOptions", menuName = "AXIOM/Player/Player Options")]
    public class PlayerOptions : ScriptableObject
    {
        private const string SensitivityKey = "options.lookSensitivity";
        private const string InvertKey = "options.invertY";
        private const string QualityKey = "options.quality";

        public const float MinSensitivity = 0.25f;
        public const float MaxSensitivity = 3f;

        public float LookSensitivity { get; private set; } = 1f;
        public bool InvertY { get; private set; }
        public int Quality => QualitySettings.GetQualityLevel();
        public int QualityCount => QualitySettings.names.Length;

        public event Action Changed;

        public void Load()
        {
            LookSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 1f), MinSensitivity, MaxSensitivity);
            InvertY = PlayerPrefs.GetInt(InvertKey, 0) == 1;
            int quality = PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
            if (quality >= 0 && quality < QualityCount && quality != QualitySettings.GetQualityLevel())
                QualitySettings.SetQualityLevel(quality, true);
        }

        public void SetLookSensitivity(float value)
        {
            LookSensitivity = Mathf.Clamp(value, MinSensitivity, MaxSensitivity);
            PlayerPrefs.SetFloat(SensitivityKey, LookSensitivity);
            Changed?.Invoke();
        }

        public void SetInvertY(bool invert)
        {
            InvertY = invert;
            PlayerPrefs.SetInt(InvertKey, invert ? 1 : 0);
            Changed?.Invoke();
        }

        public void CycleQuality()
        {
            int next = (Quality + 1) % QualityCount;
            QualitySettings.SetQualityLevel(next, true);
            PlayerPrefs.SetInt(QualityKey, next);
            Changed?.Invoke();
        }

        // The text key of a quality level: "quality.low", "quality.high".
        public string QualityKeyOf(int level) => "quality." + QualitySettings.names[level].ToLowerInvariant();
    }
}
