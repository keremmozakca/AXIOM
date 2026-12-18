// Puts the saved volume settings into the mixer when a scene starts. It runs in Start, not Awake,
// because AudioMixer.SetFloat is ignored if it is called before the mixer has started up.
using UnityEngine;

namespace Axiom.Audio
{
    public class VolumeStartup : MonoBehaviour
    {
        [SerializeField] private VolumeSettings settings;

        private void Start() => settings.ApplyAll();
    }
}
