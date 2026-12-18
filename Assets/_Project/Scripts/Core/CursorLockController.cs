// Locks and hides the mouse cursor while playing, and locks it again when the game window regains focus.
// GameStateManager calls SetLocked(false) for the pause and game over menus, and SetLocked(true) when play resumes.
using UnityEngine;

namespace Axiom.Core
{
    public class CursorLockController : MonoBehaviour
    {
        [SerializeField] private bool lockOnStart = true;

        private bool locked;

        private void Start() => SetLocked(lockOnStart);

        public void SetLocked(bool value)
        {
            locked = value;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && locked) SetLocked(true);
        }
    }
}
