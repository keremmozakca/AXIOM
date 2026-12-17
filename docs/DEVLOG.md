# AXIOM Devlog

Short dated log of what was done each session.

## 2026-12-18

- Moved `settings.json` to `.claude/settings.json` and `GDD.md` to `docs/GDD.md`.
- Added `README.md` skeleton (track, controls, rubric table, credits) and this devlog.
- Created the `Assets/_Project` folder tree from the GDD, defined physics layers, created `MainMenu` and `Academy` scenes.
- Player controller: `PlayerInputReader`, `PlayerMotor` (CharacterController, walk/sprint/jump, coyote time,
  jump buffer, 45° slope limit, steep-slope slide), `PlayerStance` (toggle crouch, ceiling check),
  `PlayerCameraLook`, `CursorLockController`. Values in `PlayerMovementSettings` and `CameraLookSettings` assets.
- Added Left Ctrl as a second crouch binding.
- Cinemachine 3 shoulder camera (Third Person Follow with obstacle avoidance) and a grey-box player test yard
  in `Academy.unity`, built by the `AXIOM/Setup/2. Build Player and Camera (Academy)` menu tool.
