// Watches which device the player uses (next to the EventSystem in both scenes) and tells InputGlyphs, so that the prompts show
// keyboard keys or gamepad buttons. Works on the Input System's own event: every action that is performed names its device.
using UnityEngine;
using UnityEngine.InputSystem;

namespace Axiom.UI
{
    public class InputDeviceWatcher : MonoBehaviour
    {
        [SerializeField] private InputGlyphs glyphs;

        private void OnEnable() => InputSystem.onActionChange += OnActionChange;

        private void OnDisable() => InputSystem.onActionChange -= OnActionChange;

        private void OnActionChange(object source, InputActionChange change)
        {
            if (change != InputActionChange.ActionPerformed || source is not InputAction { activeControl: { } control }) return;
            glyphs.Use(control.device is Gamepad);
        }
    }
}
