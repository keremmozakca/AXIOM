// LAB POWER GRID — the Laboratory wing's electricity. Normally the work lamps, the Tesla coils and their
// LightZones are on (Powered group). CutPower() (the fuse box) starts a blackout:
//   - the Powered group is switched off: lamps go dark, and because its LightZones are disabled too, the player
//     counts as "in the dark" everywhere, so guards see only half as far;
//   - the Emergency group (dim red lamps, no LightZones) is switched on;
//   - after blackoutSeconds the guards have "fixed the fuses" and the power comes back (Restore).
// PowerChanged(true/false) fires on every change (the fuse box handle, the panel door listen to it).
// Update runs only during a blackout to count down (the component switches itself off otherwise).
using System;
using Axiom.Audio;
using UnityEngine;

namespace Axiom.World
{
    public class LabPowerGrid : MonoBehaviour
    {
        [Tooltip("Lamps, coil lights and their LightZones that the wing's power feeds.")]
        [SerializeField] private GameObject poweredGroup;
        [Tooltip("Red emergency lamps, on only during a blackout (they have no LightZones).")]
        [SerializeField] private GameObject emergencyGroup;
        [Tooltip("How long (s) the wing stays dark before the guards restore the power.")]
        [SerializeField, Min(1f)] private float blackoutSeconds = 30f;

        [Header("Sound")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private SoundSet powerDownSound;
        [SerializeField] private SoundSet powerUpSound;

        public bool IsBlackout { get; private set; }
        public float SecondsLeft { get; private set; }
        public event Action<bool> PowerChanged; // true = power on

        private void Awake()
        {
            emergencyGroup.SetActive(false);
            enabled = false;
        }

        public void CutPower()
        {
            if (IsBlackout) return;
            IsBlackout = true;
            SecondsLeft = blackoutSeconds;
            SetLights(false);
            if (powerDownSound != null) powerDownSound.PlayOn(audioSource);
            Debug.Log($"[AXIOM] Lab blackout for {blackoutSeconds:0} s");
            enabled = true;
            PowerChanged?.Invoke(false);
        }

        private void Update()
        {
            SecondsLeft -= Time.deltaTime;
            if (SecondsLeft <= 0f) Restore();
        }

        private void Restore()
        {
            IsBlackout = false;
            enabled = false;
            SetLights(true);
            if (powerUpSound != null) powerUpSound.PlayOn(audioSource);
            Debug.Log("[AXIOM] Lab power restored");
            PowerChanged?.Invoke(true);
        }

        private void SetLights(bool powered)
        {
            poweredGroup.SetActive(powered);
            emergencyGroup.SetActive(!powered);
        }
    }
}
