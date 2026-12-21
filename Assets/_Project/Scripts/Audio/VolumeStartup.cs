// Puts the saved settings to work when a scene starts: the volumes into the mixer (in Start, not Awake, because
// AudioMixer.SetFloat is ignored before the mixer has started up) and the player's options (look, quality).
using Axiom.Player;
using UnityEngine;

namespace Axiom.Audio
{
    public class VolumeStartup : MonoBehaviour
    {
        [SerializeField] private VolumeSettings settings;
        [Tooltip("Optional. Loaded in Awake so the camera has the saved sensitivity from its first frame.")]
        [SerializeField] private PlayerOptions options;

        private void Awake()
        {
            if (options != null) options.Load();
        }

        private void Start() => settings.ApplyAll();
    }
}
