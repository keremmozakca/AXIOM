// Settings panel: one slider per VolumeSettings channel (Master, Music, Effects, Voice), the control and graphics
// rows (PlayerOptionsRows: look sensitivity, invert Y, quality) and a Back button.
// Opened from the pause menu and the main menu; whoever opens it listens to Closed to show itself again.
// Moving a slider changes the mixer at once and saves the value. In the Academy it also closes itself when
// the game is unpaused (Esc), so it never stays on screen during play.
using System;
using Axiom.Audio;
using Axiom.Core;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class SettingsMenuView : MenuPanel
    {
        [SerializeField] private VolumeSettings volume;
        [Tooltip("One slider per volume channel, in the same order.")]
        [SerializeField] private UnityEngine.UI.Slider[] sliders;
        [SerializeField] private TextMeshProUGUI[] valueLabels;
        [Tooltip("Optional. Look sensitivity, invert Y and quality.")]
        [SerializeField] private PlayerOptionsRows optionRows;
        [SerializeField] private UnityEngine.UI.Button backButton;
        [Tooltip("Optional (Academy only): closes the panel when the game stops being paused.")]
        [SerializeField] private GameStateManager gameState;

        public event Action Closed;

        private bool isOpen;

        private void Awake()
        {
            for (int i = 0; i < sliders.Length; i++)
            {
                int channel = i; // each listener keeps its own index
                sliders[i].onValueChanged.AddListener(value => OnSliderMoved(channel, value));
            }
            backButton.onClick.AddListener(Close);
            Show(false);
        }

        private void OnEnable()
        {
            if (gameState != null) gameState.StateChanged += OnStateChanged;
        }

        private void OnDisable()
        {
            if (gameState != null) gameState.StateChanged -= OnStateChanged;
        }

        public void Open()
        {
            for (int i = 0; i < sliders.Length; i++)
            {
                float value = volume.GetVolume(i);
                sliders[i].SetValueWithoutNotify(value);
                valueLabels[i].text = Percent(value);
            }
            if (optionRows != null) optionRows.Refresh();
            isOpen = true;
            Show(true);
        }

        private void Close()
        {
            isOpen = false;
            Show(false);
            Closed?.Invoke();
        }

        private void OnSliderMoved(int channel, float value)
        {
            volume.SetVolume(channel, value);
            valueLabels[channel].text = Percent(value);
        }

        private void OnStateChanged(GameState state)
        {
            if (!isOpen || state == GameState.Paused) return;
            isOpen = false;
            Show(false);
        }

        private static string Percent(float value) => Mathf.RoundToInt(value * 100f) + "%";
    }
}
