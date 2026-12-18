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
- Guard AI, first slice. Perception: `VisionSensor` (range → angle → 3 Linecasts to head/chest/feet, crouch ×0.5),
  `SuspicionMeter` (fills with visibility × distance, drains when unseen), `HearingSensor` (noise channel + NavMesh
  path length ≤ radius × 1.5), `AlertBroadcaster` (radio over a ScriptableObject event channel, 25 m),
  `StuckDetector`. Shared values in `PerceptionProfile`, guard values in `GuardProfile`.
- `GuardBrain` state machine with 6 states, one class each: Patrol, Suspicious, Investigate, Chase, Attack, Search.
  All transitions live in `GuardBrain.ChooseNextState()`. Scene label shows state + suspicion; optional
  "Log Transitions" checkbox writes every change to the Console.
- Player stealth parts: `PlayerHealth` (100 HP, regen after 6 s), `PlayerNoiseEmitter` (walk 3 m, sprint 8 m,
  crouch silent, hard landing 6 m), `StealthTarget`.
- `AXIOM/Setup/4. Place Guards (Courtyard)` builds `Guard_Concordat.prefab` and places two patrol guards on
  routes A and B under `NPCs`.
- Play test (log): Patrol → Suspicious → Chase → Attack; sprinting behind a guard → Investigate → Chase;
  player out of sight → Search after 4 s → Patrol after 15 s; a second guard joined by radio/gunshot.
  Console clean apart from the opt-in transition logs.
- Game state and HUD. `GameStateManager` (Playing / Paused / Game Over; Esc or Start pauses; time scale,
  player input and cursor lock change in one `SetState`), `CheckpointManager` + `Checkpoint` triggers at the
  Amphitheatre spawn and the Courtyard entrance (restart reloads the scene and respawns at the last checkpoint;
  saved in PlayerPrefs for Continue).
- HUD and menus (uGUI + TextMeshPro, built by `AXIOM/Setup/5. Build Game State, HUD and Menus (Academy)`):
  event-driven health bar, red damage flash, Pause menu, "AXIOM HAS FALLEN" Game Over screen. Main menu scene
  (Start / Continue / Quit) built by `AXIOM/Setup/6. Build Main Menu Scene`.
- World-space suspicion indicator on the guard prefab: bar fills with suspicion, "?" when alert, red "!" in
  combat; redraws only on events. TMP Essential Resources imported.
- Play test: pause/resume, death → Game Over → Last Checkpoint respawns at the Courtyard, Main Menu → Continue
  returns to the saved checkpoint. Console clean.
- Guard damage tuning (GDD damage numbers kept). Fixed a bug where re-entering Attack reset the cooldown to
  0.4 s, so flickering line of sight made guards fire too fast; the next-attack time now survives state changes.
  Guards aim 0.8 s before the first attack, pistol hit chance falls from 70 % (2 m) to 30 % (12 m), and guards
  close in to 8 m before attacking (Attack still holds up to 12 m). "Log Transitions" now also logs every shot.
- Play test: standing still in the open against both guards, death after ~24 s (was ~10 s); shots every 1.5 s.
- Checkpoints only move forward: walking back into an earlier checkpoint (or the spawn trigger at Play start)
  no longer overwrites a later save.
