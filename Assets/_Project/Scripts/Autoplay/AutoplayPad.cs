// AUTOPLAY PAD — a virtual gamepad for the automatic player and the checks (a plain class). It sends the same input events a
// real controller would, so the whole chain is tested: Input Actions, PlayerInputReader, motor, camera, interaction.
//   Steer(direction, sprint) : left stick towards a world direction; the right stick turns the camera that way.
//   Tap / Hold               : presses a button for a moment (Hold is long enough for the Interact action).
//   Aim, Fire                : the left trigger while true, a pull of the right one (the gadget checks).
//   Send()                   : queues the state; called once per frame.
// Only one exists at a time: a new one switches the old one off (IsDisposed), so that a check that starts during an automatic run
// is not disturbed by its key presses. While it runs, input also arrives when the window is not in front.
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Axiom.Autoplay
{
    public sealed class AutoplayPad
    {
        private const float TapSeconds = 0.12f;
        private const float HoldSeconds = 0.8f;
        private const float ReleaseSeconds = 0.25f;
        private const int PressFrames = 2; // a slow frame (a screenshot, a loading scene) must not swallow a tap

        private readonly Gamepad pad;
#if UNITY_EDITOR
        private readonly InputSettings.EditorInputBehaviorInPlayMode oldEditorBehaviour;
#endif
        private readonly InputSettings.BackgroundBehavior oldBackground;
        private readonly bool oldRunInBackground;
        private Vector2 leftStick, rightStick;
        private bool sprint;
        private GamepadButton button;
        private float buttonUntil = float.NegativeInfinity, fireUntil = float.NegativeInfinity;
        private int framesPressed = PressFrames, lastFrame;

        public AutoplayPad()
        {
            active?.Dispose();
            active = this;
            oldBackground = InputSystem.settings.backgroundBehavior;
            oldRunInBackground = Application.runInBackground;
#if UNITY_EDITOR
            oldEditorBehaviour = InputSystem.settings.editorInputBehaviorInPlayMode;
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            Application.runInBackground = true;
            pad = InputSystem.AddDevice<Gamepad>("AutoplayPad");
        }

        private static AutoplayPad active;

        // Statics are not cleared when Domain Reload is off in the Editor; clear them at every Play.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => active = null;

        public bool IsDisposed { get; private set; }
        public bool Aim { get; set; }

        public void Fire() => fireUntil = Time.realtimeSinceStartup + TapSeconds;

        public bool IsPressing => Time.realtimeSinceStartup < buttonUntil || framesPressed < PressFrames;

        public void Tap(GamepadButton which) => Press(which, TapSeconds);

        public void Hold(GamepadButton which) => Press(which, HoldSeconds);

        private void Press(GamepadButton which, float seconds)
        {
            if (IsPressing || Time.realtimeSinceStartup < buttonUntil + ReleaseSeconds) return; // let go first, or a second hold never starts
            button = which;
            buttonUntil = Time.realtimeSinceStartup + seconds;
            framesPressed = 0;
        }

        public void Stop()
        {
            leftStick = rightStick = Vector2.zero;
            sprint = false;
        }

        public void Steer(Vector3 worldDirection, bool run, Transform camera)
        {
            worldDirection.y = 0f;
            if (worldDirection.sqrMagnitude < 0.0001f || camera == null)
            {
                Stop();
                return;
            }
            float turn = Mathf.DeltaAngle(camera.eulerAngles.y, Quaternion.LookRotation(worldDirection).eulerAngles.y);
            Vector3 local = Quaternion.Euler(0f, turn, 0f) * Vector3.forward; // the direction as seen from the camera
            leftStick = new Vector2(local.x, local.z);
            float pitch = Mathf.DeltaAngle(0f, camera.eulerAngles.x);
            rightStick = new Vector2(Mathf.Clamp(turn / 40f, -1f, 1f), Mathf.Clamp((pitch - 12f) / 40f, -1f, 1f));
            sprint = run;
        }

        public void Send()
        {
            if (IsDisposed) return;
            var state = new GamepadState { leftStick = leftStick, rightStick = rightStick,
                leftTrigger = Aim ? 1f : 0f, rightTrigger = Time.realtimeSinceStartup < fireUntil ? 1f : 0f };
            if (sprint) state = state.WithButton(GamepadButton.LeftStick);
            if (IsPressing)
            {
                state = state.WithButton(button);
                if (Time.frameCount != lastFrame) framesPressed++;
                lastFrame = Time.frameCount;
                buttonUntil = Mathf.Max(buttonUntil, Time.realtimeSinceStartup); // the pause before the next press starts at the real release
            }
            InputSystem.QueueStateEvent(pad, state);
        }

        public void Dispose()
        {
            if (IsDisposed) return;
            IsDisposed = true;
            if (active == this) active = null;
            if (pad != null && pad.added) InputSystem.RemoveDevice(pad);
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEditorBehaviour;
#endif
            InputSystem.settings.backgroundBehavior = oldBackground;
            Application.runInBackground = oldRunInBackground;
        }
    }
}
