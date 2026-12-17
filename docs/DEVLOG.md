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
- Play-mode test in the Editor: walk (~2.6 m/s), sprint (~5.5 m/s), jump (1.2 m), crouch (1.8 → 1.1 m) work,
  Console clean. Fixed a camera jump when the cursor gets locked (mouse look ignored while unlocked and for
  3 frames after locking).
- Grey-box for Zone 1 Amphitheatre (sunken lecture hall, 5 seating tiers, 3 aisle ramps, back door to the
  Courtyard) and Zone 2 Courtyard (arcades, fountain, hedges, sandbags, crates, searchlight platform, locked
  gate), built by `AXIOM/Setup/3. Build Academy Greybox`. Gameplay markers placed (player spawn, student spots,
  guard post, patrol routes A/B, resonator pickups, checkpoint, searchlight mount).
- One `NavMeshSurface` on `Level` (agent radius 0.35, height 1.8, climb 0.35). Walls, roofs and props are
  marked Not Walkable, so NPCs only get floor destinations. Player test yard parked at x = -100 (EditorOnly).
- Play test: seat → west aisle ramp → back walkway → door → Courtyard works; Console clean.
