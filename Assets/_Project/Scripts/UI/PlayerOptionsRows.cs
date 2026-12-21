// The control and graphics rows of the settings panel (below the volume sliders): a look-sensitivity slider
// ("1.0x"), an Invert Y button and a Quality button that steps through the quality levels. Each change goes
// straight to PlayerOptions, which saves it and applies it at once. SettingsMenuView calls Refresh when it opens.
using System.Globalization;
using Axiom.Player;
using TMPro;
using UnityEngine;

namespace Axiom.UI
{
    public class PlayerOptionsRows : MonoBehaviour
    {
        [SerializeField] private PlayerOptions options;
        [SerializeField] private UnityEngine.UI.Slider sensitivitySlider;
        [SerializeField] private TextMeshProUGUI sensitivityLabel;
        [SerializeField] private UnityEngine.UI.Button invertButton;
        [SerializeField] private TextMeshProUGUI invertLabel;
        [SerializeField] private UnityEngine.UI.Button qualityButton;
        [SerializeField] private TextMeshProUGUI qualityLabel;

        private void Awake()
        {
            sensitivitySlider.minValue = PlayerOptions.MinSensitivity;
            sensitivitySlider.maxValue = PlayerOptions.MaxSensitivity;
            sensitivitySlider.onValueChanged.AddListener(options.SetLookSensitivity);
            invertButton.onClick.AddListener(() => options.SetInvertY(!options.InvertY));
            qualityButton.onClick.AddListener(options.CycleQuality);
        }

        private void OnEnable() => options.Changed += Refresh;

        private void OnDisable() => options.Changed -= Refresh;

        public void Refresh()
        {
            sensitivitySlider.SetValueWithoutNotify(options.LookSensitivity);
            sensitivityLabel.text = options.LookSensitivity.ToString("0.0", CultureInfo.InvariantCulture) + "x";
            invertLabel.text = options.InvertY ? "Invert Y: On" : "Invert Y: Off";
            qualityLabel.text = "Quality: " + options.QualityLabel(options.Quality);
        }
    }
}
