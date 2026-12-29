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
- Acoustic Resonator. `GadgetData` SO (3 charges, 12 m noise radius, 2 s ring, throw 15 m/s lobbed 20°),
  `GadgetBelt` (charges, `ChargesChanged` event), `ResonatorThrower` (hold Aim = RMB / LT to draw the arc,
  UseGadget = LMB / RT to throw), `ThrowTrajectory` (ballistic arc + landing marker), `AcousticResonator`
  (Rigidbody; first impact raises a `Resonator` noise event and lights a gold ring light, returns to the pool
  after 8 s), `Pickup` (+1 charge), `GadgetChargesView` (HUD panel bottom right, event driven). The input
  action `Attack` was renamed to `UseGadget`; `Aim` was added.
- `AXIOM/Setup/7. Add Acoustic Resonator (Academy)` builds the prefab, a pre-placed disabled pool of 4 under
  `Pools/ResonatorPool`, the player's thrower and arc, two Courtyard pickups and the HUD panel.
- Play test: throws use a charge (3 → 2 → 1); a guard 9.8 m away (path 11.1 m, limit 18 m) went to Investigate
  at the landing point, while a throw onto the fountain 14.6–15.8 m from both guards was correctly not heard;
  the Courtyard pickup refilled a charge (1 → 2). Console clean.
- Asset research (characters, architecture, props, audio, VFX/UI, AI-3D tools) summarised in `docs/ASSET_PLAN.md`:
  free sources, licenses, LFS budget, what to model in Blender and the order of work.
- Animated characters. Quaternius Universal Base Characters (male body) and Universal Animation Library 1 + 2
  (CC0, in-place) imported as Humanoid. `PlayerAnimator` (Speed, Crouch, Grounded with 0.15 s grace, Jump trigger)
  and `NavAgentAnimator` (Speed from the agent's horizontal velocity). Blend thresholds are the clips' measured
  root speeds (walk 0.97, jog 5.36, sprint 8.25, crouch walk 0.75 m/s); a gameplay speed above the fastest clip
  speeds that clip up (crouch walk ×1.87).
- `AXIOM/Setup/8. Build Animated Characters (Academy)` sets the import options, builds `AC_Player` / `AC_Guard`,
  swaps the player capsule for the body and rebuilds the guard prefab (tools 2 and 4 now use the body too).
  Interim look: flat palette materials (player #1E2130, guard #5A6068) until the Blender outfits.
- Play test: player idle / walk / crouch and guard patrol walk animate; Console clean.
- Night lighting and atmosphere, built by `AXIOM/Setup/9. Build Lighting and Atmosphere (Academy)`:
  Poly Haven `kloppenheim_02_puresky` HDRI as a cubemap skybox (tinted night blue), three-colour ambient
  gradient, exponential-squared night fog, the directional light turned into a cool blue moon from the west.
  Global Volume `VP_Academy_Night` (ACES, colour adjustments, split toning blue shadows / sepia highlights, Bloom
  above HDR 1.0, vignette, light film grain); URP colour grading switched to HDR, post-processing on the camera.
- Zone lights follow the GDD light language: gold lamps on the way forward (Amphitheatre exit, Courtyard
  checkpoint door, Library gate), red Concordat lamps on the sandbags, hanging lamps and a blackboard spot in the
  Amphitheatre, and a sweeping searchlight (`SearchlightSweep`, ±45° every 12 s, the only shadow-casting lamp:
  point-light shadows overflowed the shadow atlas). The searchlight is visual only for now.
- Play test: Amphitheatre and Courtyard checked in Play (first pass was far too dark: sRGB ambient colours are
  much darker in linear space, so ambient, moon, lamps and exposure were raised). Player walk, sprint and jump
  poses seen in Play; guards still chase and shoot. Console clean.

## 2026-12-19

- Light now matters for stealth. `LightZone` boxes cover the pools of lamp light (whole Amphitheatre, the
  Courtyard door, the Library gate post); `PlayerLightExposure` checks every frame whether the player's chest is
  inside one (or was touched by the searchlight beam in the last 0.2 s) and raises `LitChanged` on a flip.
  `StealthTarget.IsLit` passes it on, and `VisionSensor.CurrentRange` multiplies the vision range by the
  profile's `darkRangeMultiplier` (0.5: 14 m lit, 7 m dark).
- `SearchlightDetector` on the sweeping searchlight: player within the beam's range and cone and not behind
  Environment / VisionBlocker for 0.6 s → it lights the player and radios a guard alert (40 m, 6 s cooldown)
  through a send-only `AlertBroadcaster`. Built by `LightGameplayBuilder`, called from tool 9.
- Zone checks are point-in-box tests instead of trigger enter/exit counting, so a teleport (checkpoint respawn)
  cannot leave the counter wrong.
- Fix: the lamp glow materials lost `_EMISSION` on every reimport because their GI flags were `None`; they are
  now `BakedEmissive`, like the Inspector's Emission toggle sets them.
- Play test (guard transition log now prints distance, lit/dark and vision range): in the dark Courtyard a guard
  noticed the player only at 5.7 m (range 7 m); in the beam's rest spot the searchlight spotted the player and
  the guard went Investigate → Chase with range 14 m while lit. Console clean.
- Takedown (GDD: hold E / X, Lucian never kills). `PlayerTakedown` picks the closest guard within 1.6 m that
  allows it (`GuardTakedownTarget`: player inside a 140° cone behind the guard, guard not in Chase / Attack);
  `TargetChanged` drives the HUD prompt "HOLD [E]  TAKEDOWN". When the Interact hold completes the player turns
  to the guard, is rooted for 1.1 s (`PlayerMotor.MovementLocked`), and a 3 m `Takedown` noise goes out.
- The guard enters the new permanent `Unconscious` state (no senses, no transitions, ignores noises and radio),
  its collider switches off, the suspicion sign hides and it plays the fall clip (`Death01`, KnockedOut from
  any state). The player plays `Melee_Hook`. Guards are found through `ITakedownable` / `TakedownTargets`.
- `AXIOM/Setup/10. Add Takedown (Academy)` reruns tool 8 (controllers, guard prefab) and wires the player and HUD.
- Play test: behind Guard A the prompt appeared; holding E knocked it out (state Unconscious, lying on the ground,
  collider off). In front of Guard B no prompt appeared and the guard saw the player (? then !). Console clean.
- Found bodies raise the alarm (GDD). A knocked-out guard waits in `GuardTakedownTarget.UnreportedBodies`;
  `GuardBodyDetector` (4 checks a second) asks `VisionSensor.CanSeePoint` (same cone and walls as for the player,
  dark range if the body lies outside every light zone, `LightZone.IsLit`). The finder shouts, investigates the
  body and radios guards within the profile's radio radius; each body is reported once.
- Play test: knocked out Guard A, moved its body 4 m in front of Guard B: B logged "found a body" and went
  Patrol → Investigate once. Console clean. Not tested: a third guard answering the radio call (only two guards).
- Sound effects, built by `AXIOM/Setup/11. Add Sound Effects (Academy)`. Kenney Impact Sounds and RPG Audio
  (CC0; raw packs in `AXIOM_RawAssets/kenney_audio`, only 27 clips copied, ~0.5 MB) plus a synthesized pistol
  shot (`Tools/synth_pistol.py`: noise crack + low thump + echo tail).
- `SoundSet` assets (Data/Audio): clips picked at random, volume, pitch range, 3D min/max distance.
  `AudioOneShotPool`: 12 pre-placed 3D AudioSources under `Audio/OneShotPool`.
- `NoiseSoundPlayer` listens to the same NoiseChannel as the guards' ears, so the player hears exactly what the
  guards hear: walking steps play at sqrt(3/8) = 0.61 volume, sprinting at 1.0, crouching is silent for both.
  Landing, resonator bell, glass, gunshot and takedown (punch + body) come from their noise events too.
  `NpcFootsteps` (guard prefab, own AudioSource) steps every 0.75 m of real agent movement; `PlayerHurtSound`
  plays on health loss. Kenney packs also hold the Interface Sounds for the menus (not used yet).
- Play test (log toggle on NoiseSoundPlayer): resonator bells at both impact points, walking steps at 0.61,
  sprinting steps at 1.00, guard pistol shots at the guard. Not checked by ear (only the log): guard footsteps,
  the hurt sound and the takedown sounds. Console clean. AudioMixer, music layers and ambience come next.
- AudioMixer and settings menu. `Audio/Mixer/AXIOM_Mixer.mixer`: Master > Music, SFX, Voice, each volume exposed
  (MasterVolume, MusicVolume, SFXVolume, VoiceVolume). Built by `AudioMixerBuilder` through the Audio Mixer window's
  internal editor class (reflection, editor-only; Unity has no public API for it). All effect sources (pool and
  guard footsteps) play through SFX.
- `VolumeSettings` asset: four channels, slider 0..1 converted to dB (20 log10), saved in PlayerPrefs.
  `VolumeStartup` applies them in Start (SetFloat is ignored in Awake). `SettingsMenuView`: one slider row per
  channel with a percentage and Back; opened from the pause menu and the main menu. Tool
  `12. Add Settings Menu (Academy + Main Menu)` rebuilds both menus with a Settings button.
- Play test: Music starts at -2 dB (0.8); Effects slider at 45% showed SFX -7 dB in the Audio Mixer window;
  the value survived a Play restart; Esc while in settings unpauses and closes the panel; Back returns to the
  pause / main menu. Effects set back to 100% afterwards. Console clean. Not tested: gamepad/keyboard slider
  navigation, and hearing the change by ear.
- Layered music. `AlertLevelManager` (on Systems) listens to every guard's StateChanged and keeps the world
  alert level: Alarm if a guard chases or attacks, Tense if one is suspicious / investigating / searching, else
  Calm. It rises at once and drops only after 6 s at the lower level. `MusicLayerController` plays three looping
  2D layers through the mixer's Music group and crossfades to the current level in 2.5 s (unscaled time).
  Tracks: Kevin MacLeod, CC BY 4.0 (credited in README), MP3 kept as is (Unity re-encodes to Vorbis; no ffmpeg
  here), streamed from disk. Main menu plays the calm track. Tool `13. Add Music (Academy + Main Menu)`.
- Play test: player teleported in front of Guard B gave Calm -> Tense -> Alarm, with Music_Alarm at 0.8 and
  Music_Calm at 0; after moving away the guard searched and the level went Alarm -> Tense (13:31:34) -> Calm
  (13:31:49), Music_Calm back at 0.8. Console clean. Not tested: the main menu music in Play, and how the
  crossfades sound by ear.
- Wrote `docs/ROADMAP.md`: the ordered plan to the 21 Dec demo and the 28 Dec submission. Work follows it step by step.
- ROADMAP 1.1, gothic architecture kit. `Tools/blender/build_architecture_kit.py` builds ten modules in Blender
  on a 4 m grid (plain / pointed-arch door / lancet window walls, column, corner pier, floor, stairs with a hidden
  `COL_` ramp, railing, 45 degree roof panel, gable) with 2 m world-scale box UVs, and exports one FBX each.
  `Tools/prepare_pbr_textures.py` turns seven Poly Haven CC0 sets into URP inputs: colour (graded to a cold grey
  palette), OpenGL normal, and one mask (R metal, G AO, A smoothness) used as both metallic and occlusion map.
- `AXIOM/Art/Build Architecture Kit + Test Scene` makes the URP materials, prefabs on the Environment layer
  (static, mesh colliders; stairs collide with the ramp) plus material variants, then builds
  `Scenes/Dev/KitTest.unity`: an 8 x 16 m hall with forecourt, gallery, stairs and roof.
- Check: every module measures as designed in Unity (walls 4 x 4 m, floor top at 0, stairs rise 2 m over 4 m);
  NavMesh paths forecourt -> hall and hall -> up the stairs -> gallery are both PathComplete; Console clean.
  Not tested: walking the player through the kit (the test scene has no player; that comes with the Academy
  rebuild in 1.2) and how it looks from inside.
- ROADMAP 1.2, Amphitheatre and Courtyard rebuilt with the kit. `AXIOM/Setup/3. Build Academy Level` now replaces
  each zone's `Geometry` (and the ground) and keeps its `Markers`, so spawn, checkpoint, patrol routes, pickups
  and every reference to them stay as they were. `KitPlacer` places modules, fills wall spans with the module
  count closest to 4 m (stretched to fit, e.g. 9 x 3.94 m), and builds textured boxes (generated meshes with
  2 m UVs, shared assets in Art/Models/Generated) for tiers, ramps, desks, fountain and stand-in props.
- Kit additions: an 8 m `Wall_Gate_4m` with a monumental pointed arch (Library gate); window panes are now
  `GLASS_` children on Ignore Raycast with an invisible box (block the player, not guard vision or light, no
  shadow). Amphitheatre: plaster walls with lancet windows on both sides, timber ceiling with beams, marble
  walkway and aisles, two new stage wall lamps so the tiers are readable. Courtyard: two-storey walls with lit
  windows, kit columns in the arcades, cobbles, hedge / sandbag / crate stand-ins with tinted textures.
- `AXIOM/Art/Capture Level Shots` renders seven fixed viewpoints to `Screenshots/LevelShots` (git-ignored) to
  review the art without Play mode.
- Check: the level tool's NavMesh checks are PathComplete for every leg of both patrol routes and for the player
  spawn -> Library gate. In Play the player walked from the seat up the west aisle to the walkway; guards' debug
  labels moved along their routes; Console clean (no NavMeshAgent warnings). Not tested: walking through the
  door into the Courtyard by hand (editor clicks stopped reaching Unity during Play), and a full stealth run.
- ROADMAP 1.3, objectives and interaction. `IInteractable` + `Interactables` registry; `PlayerInteractor` focuses
  the closest usable object within 2 m, in front of the player and in clear view (Linecast vs Environment and
  VisionBlocker), uses it on the same hold-E input as the takedown, and gives way to a takedown target.
  `ObjectiveData` assets + `ObjectiveManager` (strict order; only the current objective can be completed;
  the index is saved when a checkpoint is reached and restored after a checkpoint reload, earlier objectives
  are replayed with instant = true). World: `ObjectiveTrigger`, `ObjectiveInteractable`, `LeverHandle`,
  `ZoneGate` (barrier sinks into the ground, NavMeshObstacle stops carving, Machinery noise radius 14 m).
  HUD: `ObjectiveTextView` (top left, typewriter via maxVisibleCharacters, unscaled time) and
  `InteractPromptView` ("HOLD [E]   RELEASE WINCH").
- Tool `14. Add Objectives and Gates (Academy)`: three objectives (leave the amphitheatre -> release the gate
  winch in the east arcade -> enter the Great Library), the winch under a gold lamp with a LightZone, the
  Library gate, triggers, a temporary invisible pocket behind the gate (until 1.4), the HUD parts; re-bakes and
  re-checks the NavMesh. `AXIOM/Debug/Teleport/...` moves the player in Play mode for testing.
- Play test: objective 1 completed at the amphitheatre door, the HUD typed objective 2; at the winch the prompt
  showed, holding E completed it and the gate sank; walking through completed objective 3 (list done, panel
  hidden); the pocket stopped the player. Restart from the Courtyard checkpoint restored "all done". Console
  clean. Not tested: whether nearby guards came to investigate the gate noise, the sounds by ear, and the
  gate's instant-open look after a reload (only the log was checked).
- ROADMAP 1.4, the Great Library (zone 3, z 56..100 behind the Courtyard gate). `LibraryBuilder`: 12 m reading
  hall with moonlit top windows, a U-shaped gallery at 4 m (two kit stairs with landings, columns, railings),
  the low dark archive behind a door under the north gallery, the Laboratory door in the back wall.
  `LibraryFurnitureBuilder`: tall shelf bands (dark lanes), reading desks (each a desk-lamp light island with
  a LightZone), Lenz's desk, alcove shelves under the galleries, archive stacks. Two guards: hall loop and the
  archivist on the galleries (`GuardKeyCarrier`: the archive key can be taken only from his unconscious body).
  Objectives 04-08: Lenz's notes (one objective with Count 3, HUD "(1/3)"), take the key, unlock the archive
  (door slides into the wall, quiet), release the Laboratory bolt (lever), enter the Laboratory (temporary
  invisible pocket until 1.5). Library checkpoint. Tool `15. Build Library (Zone 3) and Rewire Academy`.
- NavMesh lessons: a "not walkable" block whose top meets a stair flight cuts the mesh (stair bases are
  walkable floors now); closed doors' carving NavMeshObstacles also carve in edit mode, so path checks stop at
  doors. All route legs and door-to-door stretches PathComplete.
- Play test: notes 1/3 -> 2/3 -> done (real hold-E on all three), objective text typed with the counter;
  restart at the Library checkpoint restored objective 04; prompt TAKE ARCHIVE KEY on the archivist's body,
  key taken; UNLOCK ARCHIVE opened the door and the player walked into the archive; RELEASE BOLT sank the
  Laboratory door; walking through completed the list. Console clean. Not tested: a real takedown of the
  archivist (he was knocked out with the debug menu; teleporting behind him caught him turning), whether the
  hall guard's new start point plays well, sounds by ear. Found in play: the Courtyard gate noise brings the
  Courtyard guards into the Library; the hall guard used to start on the Library checkpoint (moved).
- ROADMAP 1.5, the Laboratory wing (zone 4, z 97..135 behind the archive). `LabBuilder`: 8 m main lab and a
  12 m capacitor hall; `LabFurnitureBuilder`: workbenches (crouch cover), machine cabinets, entrance crates,
  two Tesla coils, the HELIOS capacitor body. `LabLightsBuilder`: a Powered group (flickering blue-violet coil
  lights, bench work lamps, gold fuse box lamp, red panel door lamp and all their LightZones) and an Emergency
  group (red, no LightZones, saved inactive). Three guards (west and east loops, capacitor keeper).
- New scripts: `LabPowerGrid` (30 s blackout: Powered off, Emergency on, then restore), `FuseBox` (CUT POWER,
  reusable; sends the nearest conscious lab guard to the box via ReceiveStimulus), `PanelDoorLock` (OPEN PANEL
  DOOR only during a blackout), `CapacitorOverload` (4 s flicker build-up, then a loud blast, glow dies,
  objective done -> tower door sinks), `LightFlicker`. Objectives 09-12, Lab checkpoint, tower pocket until 1.6.
  Setup step 15 is now "Rebuild Academy Zones and Rewire".
- Bug found in play: CapacitorOverload registered itself in Start, which never runs on a component disabled in
  Awake, so the console had no prompt. It registers in Awake now.
- Play test: fuse box -> blackout (dark, red emergency light, Guard_Lab_West sent, power back after 30 s);
  panel door prompt only in the blackout, door slid open; capacitor prompt, flicker, blast, glow off, objective
  12 started; walking through the tower door finished the list, the pocket held. Console clean. Not tested:
  the whole wing played stealthily in one go (steps were reached with debug teleports and objective skips),
  a guard actually walking to the fuse box, sounds by ear. Found: the capacitor keeper shot the player after
  the blast while standing at the console (intended pressure, maybe too harsh).
- ROADMAP 1.6, the Clock Tower (zone 5, x -4..12, z 133.5..149.5, behind the capacitor hall). `TowerBuilder`: a
  12 m atrium with two galleries (y 4: north + east bands; y 8: north band under the clock face), three kit
  stair runs (A west, B east, C west going south to the roof), a roof deck with parapets, a belfry and the
  escape point. `TowerLightsBuilder`: backlit gold clock face with hands and a light over the atrium, gold
  lamps at the entrance, plans, console and escape flare, pulsing red Alarm lamps (saved inactive).
  Two tower guards. Objectives 13-15: take the HELIOS plans, broadcast the manifesto, escape from the roof.
- New: `GeneralAlarm` (on the broadcast: 60 s Alarm level, red lamps, belfry bell every 3 s, every guard sent
  to 8 rally points in the tower every 8 s), `AlertLevelManager.RaiseGeneralAlarm`, `ObjectiveManager.AllCompleted`
  and `GameStateManager` switching to Victory on it. Tower checkpoint. Path checks: tower routes, entrance to
  plans, console, roof and every rally point (an old Courtyard-to-roof check was wrong: closed doors carve).
- Play test: plans prompt and pickup; broadcast prompt -> "General alarm for 60 s", guards' labels turned to
  Investigate; roof escape trigger -> all objectives done -> "[AXIOM] Victory". Console clean. Not tested: a
  whole run without debug skips, whether every guard really reaches the tower in 60 s, the bell by ear, the
  Victory state has no screen yet (1.7), so the game simply freezes there.
- ROADMAP 1.7, the victory screen. `RunStats` (on Systems): time played (Time.timeSinceLevelLoad, so pauses do
  not count, carried over checkpoint reloads in static fields), times the world went to Alarm because of a
  chase (the tower's general alarm excluded via `AlertLevelManager.IsGeneralAlarm`), takedowns
  (PlayerTakedown.Performed), gadget charges spent (GadgetBelt.ChargesChanged going down); title Ghost (never
  detected) / Strategist / Brute (3+ detections). `VictoryView`: a tilted front page of THE ALDENMOOR HERALD
  ("AXIOM SPEAKS FROM THE CLOCK TOWER"), the numbers, a red title stamp, Play Again / Main Menu; it clears the
  checkpoint save. Setup tool `16. Add Victory Screen (Academy)` adds it to the existing Menu_Canvas; step 15
  now runs it too. Phase 1 is complete.
- Bug found in play: finishing the last objective while paused did not win (only Playing could). Victory now
  comes from Playing or Paused.
- Play test: objectives skipped with the debug menu, one resonator thrown, last objective done -> "[AXIOM]
  Victory", the front page showed 0:40, 0 alarms, 0 takedowns, 1 gadget, GHOST; Main Menu loaded the menu
  with Continue disabled. Console clean. Not tested: Play Again, a detected run (Strategist / Brute), the
  stamp after the last layout nudge (stats column moved left so the stamp no longer overlaps it).
- ROADMAP 2.1: GuardBrain split (249 -> 214 lines), behaviour unchanged. `GuardMovement` (MoveTo, Stop,
  HasArrived, Repath, FaceTowards, FaceRotation) and `GuardPerception` (Sense: vision + suspicion, last known
  position, point of interest, new-stimulus flag) are plain classes the brain creates in Awake; the states call
  `Move.*` (GuardState.Move) and LookAround takes the GuardMovement. The transitions stay in the brain.
  No serialized field changed, so no scene rewiring. Play test: Courtyard guards patrolled, one investigated
  the resonator, another went to Attack and shot the player, Chase after teleporting away. Console clean.
  Not watched: a full Search -> Patrol return.
- ROADMAP 2.2, civilian AI (GDD NPC type B, 6 states, one class each): Routine (activity points with waits),
  Notice (freeze 1 s, "!" mark), Flee (nearest safe point away from the threat), Report (run to the nearest
  awake guard who is not already fighting, report on the guards' radio channel -> the guard investigates),
  Cower (crouch while AXIOM is within 4 m, flee once he is beyond 6 m), Calm (10 s, then Routine).
  `CivilianBrain` senses with the guards' VisionSensor / SuspicionMeter / HearingSensor (scared when suspicion
  is full, by gunshots and takedowns heard, by knocked-out guards seen); transitions in one ChooseNextState.
  `CivilianProfile` (Data/Civilians) holds every number. `GuardMovement` became the shared `NpcMovement`.
  Setup tool `17. Place Civilians`: student and janitor prefabs (player controller for Crouch), markers under
  each zone, 6 students in the Amphitheatre (no guard: they flee), 3 students + a janitor in the Library
  (they report to the two Library guards). All 22 route legs PathComplete. Debug menu `Log All NPC States`.
- Found in play: with a guard already shooting, every gunshot sent the civilians back to report to him in a
  loop; guards in combat are no longer report targets (they flee instead). Also: the Editor pauses the game
  while it is not focused, so play tests need the Game view clicked.
- Play test: janitor Routine -> Notice -> Report -> "reported to Guard_Library_Hall" -> guard Patrol ->
  Investigate -> Chase; after the fix students reported to the archivist while the hall guard was fighting;
  Amphitheatre students Notice -> Flee -> Calm -> Routine. Console clean. Not seen: Cower, a body or gunshot
  scaring a civilian on its own, the crouch animation.
- ROADMAP 2.3, Volta trap + Stunned. `VoltaTrap` (2 pre-placed, disabled traps in Pools/VoltaPool; armed after
  0.6 s, 1.5 m trigger, kinematic Rigidbody; stuns an IStunnable on the NPC layer for 5 s, flash + crack + small
  Machinery noise, back to the pool). `VoltaPlacer`: Use Gadget while the trap is in hand puts it on the floor
  1.2 m ahead, or fixes it to a Volta socket in reach. `PanelDoorLock` is an `IVoltaSocket`: a trap on the keypad
  opens the capacitor door without the blackout (and completes "cut the power" if still open).
  `GuardStunnedState` (8th guard state: no senses, then Investigate the spot), `GuardStunReceiver` (IStunnable:
  KnockedOut trigger + blue sparks, Recover trigger when it ends; the guard Animator got a KnockedOut ->
  Locomotion transition, patched into the existing controller). `GadgetBelt` now has a selected gadget
  (Select / SelectNext / SelectionChanged); the resonator and the trap only react while selected; the HUD panel
  follows the selection. Civilians do not report to stunned guards. Setup tool `18. Add Volta Trap`; debug
  menus `Select Next Gadget` (until 2.4's keys) and `Stun Nearest Guard`.
- Play test: trap on the keypad -> 09 and 10 completed, door open, HUD 1/2; a trap in the doorway ->
  "Guard_Lab_Capacitor: Chase -> Stunned" and the crack heard by the other guards; debug stun -> Stunned ->
  Investigate -> Search. Console clean. Not seen: the fall and get-up animation and the sparks by eye (the lab
  guards killed the player first), the trap visuals on the floor.
- ROADMAP 2.4, gadget selection. Input actions: Gadget1-3 on keys 1, 2, 3 (new), Next = mouse wheel up + D-pad
  right, Previous = mouse wheel down + D-pad left (keys 1/2 moved off them); edited in the .inputactions JSON with
  the existing ids kept. PlayerInputReader fires GadgetSlotPressed / NextGadgetPressed / PreviousGadgetPressed;
  `GadgetSelector` passes them to GadgetBelt (SelectIndex, SelectNext, SelectPrevious). `GadgetWheelView`: three
  HUD slots above the charges panel (key, short name, charges; gold = in hand, dark = empty slot for the Mesmer
  Lens). GadgetData got a shortName. Setup tool `19. Add Gadget Selection`; step 15 runs it.
- Play test: 2 -> Volta (slot 2 gold, panel "VOLTA TRAP 2/2"), 3 -> nothing, 1 -> resonator, wheel up -> Volta,
  wheel down -> resonator. Console clean. Not tested: the gamepad D-pad.
- ROADMAP 3.1, AXIOM's costume, modelled in Blender on the Quaternius body (AXIOM_RawAssets/blender/
  AXIOM_Costume.blend, exported to Art/Models/Characters/Costume/AXIOM_Costume.fbx): porcelain mask shrink-
  wrapped over the face with eye holes, a gold ∴ on the forehead, a high standing collar open at the throat,
  a cape from the shoulders to mid-thigh with soft folds, silver buttons on the chest; the body material is now
  uniform navy. Each piece is skinned in Blender (mask to Head, collar to neck/spine_03, cape blending
  spine_03 -> pelvis, buttons to the spine). `CostumeKit` (setup step 20, also called when the player's body is
  rebuilt) re-binds the pieces to the player's own skeleton: the two FBX files have different bone axes, so a
  temporary copy of the costume is aligned to the body by pelvis/head/clavicles and new bind poses are computed
  from the player's bones (meshes saved as Art/Models/Generated/Costume_*).
- Found while checking the costume: the base body FBX faces -Z, so every character (player, guards, civilians)
  had been walking backwards (invisible on the faceless mannequin). CharacterModelKit now turns the model 180°;
  guards and civilians rebuilt (steps 4, 17), the player turned by step 20.
- Checked: in Play, walking left shows the mask on the left of the head, walking towards the camera shows the
  mask's face; front and back level shots (21, 22). Running (forward and sideways) and crouch-walking: the cape
  stays behind, the arms swing in front of it, no clipping visible at Game view size. The guard and civilian
  prefabs carry the same 180° model turn as the player. Not checked: close-up clipping during the takedown and
  jump animations; guards and civilians watched walking in Play (faceless mannequins, hard to read by eye).
- ROADMAP 3.2, the Concordat guard, modelled on the same body (AXIOM_RawAssets/blender/AXIOM_GuardCostume.blend ->
  Costume/GUARD_Costume.fbx). Pieces cut from the body itself keep its bone weights and deform exactly like it:
  a field-grey wool uniform (body from the neck to below the knees, muscles smoothed away, kept outside the
  skin), leather boots, gloves and belt, a red armband. Rigid pieces: a steel helmet low over the brow and flared
  at the nape with a red crest, a red chest badge (Head / spine_03), a baton and a holstered pistol on the hips
  (pelvis). The guard's body material is now skin (only face and neck show). GuardPrefabBuilder dresses the
  prefab through CostumeKit.DressGuard (step 4).
- Bug found: costume renderers saved in a prefab had empty bounds (a prefab is never rendered before it is
  saved), so the pieces were culled and the guard looked naked. CostumeKit now sets each renderer's bounds in its
  root bone's space with 0.4 m of slack (AXIOM re-dressed too). Level shots 23 and 24 are guard portraits (front
  and back) with a temporary fill light; AXIOM's portraits get it too.
- Checked: guard portraits front and back after every change (uniform reads as cloth, no skin at knees or hips,
  red details visible), the archivist's key still on the hip bone after the prefab rebuild. Console clean.
  Not checked: a dressed guard walking up close in Play (only seen far away in the dark Library).
- ROADMAP 3.3, civilians (AXIOM_RawAssets/blender/AXIOM_CivilianCostume.blend -> STUDENT_Costume.fbx and
  JANITOR_Costume.fbx), cut from the body like the guard's uniform. Student: academy jacket to the hips, trousers,
  shoes, a white collar, hair (hairline above the brow, over the ears) and a satchel on the right hip; two colour
  schemes (navy jacket + dark hair, burgundy jacket + fair hair) as Civilian_Student and Civilian_StudentB,
  given out in turn by step 17. Janitor: work shirt with rolled sleeves, brown trousers, canvas apron, flat cap
  with a brim. Civilian body materials are skin now. Lenz and Kessler are left for the prologue (3.7): they
  appear nowhere else, and the roadmap cuts them first if time runs short.
- CostumeKit split: the recipes (pieces and colours per character) moved to CostumeLooks; CostumeKit keeps the
  re-binding. Re-bound meshes are now refilled in place (same asset, same GUID) instead of deleted and
  re-created, so the two student prefabs can share them; the first try with CopySerialized left the GPU copy
  stale (hair invisible), the Mesh API refill works.
- Checked: front and back portraits of both students and the janitor (level shots 25-27). Console clean.
  Not checked: civilians walking and cowering in Play with their clothes.

## 2026-12-20

- ROADMAP 3.4, prop set, modelled in Blender (AXIOM_RawAssets/blender/AXIOM_Props.blend) by four agents working
  side by side in one scene (Library, Military, Lab, Lecture collections), sharing 23 M_PROP_* materials. 22 props,
  one mesh each, origin at the bottom centre, 800-6000 triangles: Bookshelf (double-sided, gothic valances, varied
  books), ArchiveShelf, ReadingDesk, BankerLamp, ReadingLectern, SandbagWall, Crate, SearchlightBase/Drum, Poster
  (Concordat gear-and-sword), Barrel, Fountain, TeslaCoil, Capacitor, Workbench, MachineCabinet, FuseBox, Lectern,
  LectureDesk, Blackboard (chalk optics drawings), RadioConsole, Bell. Exported one FBX each to Art/Models/Props.
- New editor helper PropKit: materials made by name (URP Lit, remapped on import), `Dress(box, prop, yaw)` swaps a
  placeholder box's mesh for the model and keeps its collider (NavMesh unchanged), `Place` for props without a box,
  `OnWall` for posters (ray to the wall). Footprint fitted to the box, height kept real. Every builder falls back to
  the old box when a prop file is missing.
- Bug found: props import facing Unity -Z (posters showed their backs). PropKit turns every model 180 degrees so the
  builders' yaws mean "front faces +Z"; after the fix the blackboard drawings and poster faces show.
- Checked: step 15 rebuild, 132 NavMesh path checks PathComplete, level shots of every zone (library shelves and
  desks, courtyard fountain/sandbags/posters, lab coils/capacitor/benches/crates, amphitheatre desks/blackboard,
  tower bell). Console clean. Not checked: walking past the props in Play, the radio console and fuse box up close.

## 2026-12-21

- ROADMAP 3.5, VFX and feedback (setup step 21, also run at the end of step 15). Pools/VfxPool holds pre-placed
  particle systems (3 sound rings, 4 dust puffs, 4 spark bursts); NoiseVfxPlayer plays them from the shared
  NoiseChannel like NoiseSoundPlayer plays sounds: resonator -> rings out to the real hearing radius + dust,
  takedown and hard landing -> dust, machinery (Volta, capacitor, gate lock) -> sparks. Each Volta trap has a
  VoltaArc (a LineRenderer bolt re-drawn with new kinks every 40 ms, plus blue sparks at the guard). AmbientVFX:
  crackling sparks on both Tesla coils and warm motes over the Library desk lamps. Textures (soft dot, ring,
  beam) are generated by VfxAssets; materials are URP Particles/Unlit.
- Camera shake with Cinemachine Impulse: a listener on the follow camera; impulse sources on the player
  (PlayerHurtShake, force grows with the damage), on each Volta trap and on the capacitor console (blast).
- Bug found by measuring: the first hit never shook the camera (PlayerHealth sends no event at full health, and
  the first change was skipped as "setup"). Fixed by starting from max health. Shake strengths were then cut to a
  third: measured largest camera move per frame 4.5 cm for a 20 HP hit, 12 cm for a Volta discharge next to the
  player.
- New debug commands for the demo: Drop Volta Under Nearest Guard, Damage Player (20).
- Checked in Play: resonator rings on the amphitheatre floor (a student turned to the noise), Volta trap dropped
  under the archivist and the hall guard (blue flash, guard stunned), hurt and Volta shake measured. Console clean.
  Not checked by eye: the arc itself (hidden behind the railing and HUD each time), the dust puffs, the coil
  sparks and Library motes, the capacitor blast shake.
- ROADMAP 3.6, Mesmer Lens + Commanded state (setup step 22, also run at the end of step 15). New Mesmer action
  (Q / RB) in the Input Actions asset; GadgetData_MesmerLens (3 uses, 15 m, 20 s sleep) sits in belt slot 3, so
  the gadget wheel shows its charges. MesmerLens picks, every frame, the registered ICommandable closest to the
  screen centre (20 degrees) within range with a clear line of sight, and raises TargetChanged only when it
  changes. Eligible = eye contact before the alarm: the guard sees the player, is not chasing or shooting, his
  suspicion is under the chase threshold, and he was never commanded (once per NPC). Orders: OpenDoor for the
  archivist while the key objective is current (GuardDoorOrder walks him to the archive door and completes the
  key and unlock objectives), SearchThere at the aim point while aiming, ForgetAndSleep otherwise.
  GuardCommandedState: no senses, carries out the order, forgets it (suspicion cleared), back to Patrol.
  Visuals: a gold ring with the ∴ under the target (grey and crossed out once used), a gold ∴ and flare light on
  AXIOM's left eye, and a HUD prompt "[Q] MESMER: <order>". Debug: Teleport In Front Of Archivist.
- Bug found in Play: the archivist obeyed but never reached the door; the 30 s walk timeout was shorter than the
  walk from the gallery down to the hall. Timeout raised to 90 s.
- Checked in Play: face to face with the archivist the HUD showed "[Q] MESMER: OPEN THE DOOR"; Q switched him
  Patrol/Suspicious -> Commanded (at suspicion 0.79 once, before the chase threshold), the prompt turned to
  "ALREADY COMMANDED", the wheel went to Mesmer 2/3, he walked to the archive door, the objectives went
  05 -> 06 -> 07 and the door opened, then he went back to Patrol. When the camera was not on him, he raised the
  alarm as designed. Console clean. Not checked: SearchThere and ForgetAndSleep (sleep animation and wake-up),
  the target ring and the eye glyph by eye, civilians (they cannot be commanded yet).
- ROADMAP 3.7, the prologue (setup step 23, also run at the end of step 15). Lenz wears the student cut in brown
  tweed with white hair; Kessler the guard set in black leather with a black helmet, red crest and armband (no
  baton or pistol; CostumeKit.Dress can now leave unlisted pieces off). A 40 s Timeline (Data/Story/Prologue):
  activation tracks switch four fixed CinemachineCameras and show the actors; a custom ActorWalkTrack sends the
  PrologueActors (NavMeshAgent + NavAgentAnimator, no AI) walking; a custom DialogueTrack drives the dialogue box
  (the mixer only redraws when the line changes). Lenz lectures, the controls are chalked on the blackboard,
  Kessler and an escort come in, Lenz is led away and on his way slips the lens onto Lucian's book. New first
  objective 00_TakeLenzBook: TAKE LENZ'S LENS gives the Mesmer Lens its 3 charges (it now starts empty;
  GadgetGrantOnObjective also grants them when a checkpoint replays the objective). PrologueDirector plays the
  scene only while objective 00 is current (runs after the ObjectiveManager restores a checkpoint), switches the
  player's input and the HUD off, and Enter / Space / A skips it.
- Bugs found in Play: the book could not be used (the player's line of sight ended inside the desk's collider;
  the book now has a focus point 10 cm higher), and the activation tracks' "inactive after playback" did not
  hide Kessler and the escort after the scene; PrologueDirector now hides the actors and shows the lens itself.
- Checked in Play: the whole scene once (lecture, chalk controls readable, Kessler's entrance and line, Lenz at
  Lucian's desk, Clara's line, back to the follow camera); Restart from Checkpoint replays it; Enter skipped it
  at 20 s, the actors were gone, TAKE LENZ'S LENS showed, Mesmer went 0/3 -> 3/3 and the objective moved on to
  01. Console clean. Not checked: every dialogue line on screen (the captures fell between some of them), the
  gamepad skip, a reload from a later checkpoint (prologue must not play, lens must be granted).

## 2026-12-22

- Faz 4, ambient sound (setup step 24, also run at the end of step 15). The five loops are synthesised by
  Tools/Audio/synth_ambience.py (numpy; noise shaped in the frequency domain, so every loop is seamless; fixed
  seed): night wind, stone-hall room tone, Tesla hum (50 Hz harmonics + crackle), the tower clock's tick-tock,
  crickets. Original sounds, nothing to credit (the Freesound recordings in ASSET_PLAN need a login to download).
  AmbientZone: a trigger box per area fades its 2D loop in and out as the player enters and leaves (room tone in
  the Amphitheatre, Library, Laboratory; wind + crickets in the Courtyard; muffled wind in the tower, open wind on
  the roof). 3D loops: a hum on each Tesla coil under the lab's Powered lights (silent while the power is cut), a
  deeper one on the capacitor under its live visuals (silent once it blows), the clock tick under the clock face.
  Debug: Log Ambient Sound (each loop, its volume, the player's position).
- Bug found: the Amphitheatre bed never started, because the player starts inside the zone and stands still;
  the zones now have a kinematic Rigidbody. Learned: with the Editor in the background the game does not tick, so
  audio checks must be done with Unity in front.
- Checked in Play (logged volumes): Amphitheatre 0.35 at the start, Courtyard wind 0.35 + crickets 0.25 after
  arriving there, roof wind 0.55, coil / capacitor hum and clock tick playing. Console clean. Not checked: hearing
  any of it (no audio output to me), a zone fading out when walking out through a door (debug teleports switch
  the player's collider off and on, so they skip the exit), the hum stopping when the power is cut.
- Faz 4, guard voices and the menu music (setup step 25, also run at the end of step 15; step 13 for the menu).
  Downloaded (with permission) Piper 2023.11.14-2 for Windows and the en_GB-vctk-medium voice, kept outside the
  project in AXIOM_RawAssets/downloads. That old piper.exe rejects the voice file's diphthong phonemes ("aɪ is not
  a single codepoint"); removing the five multi-codepoint keys from the .onnx.json phoneme map fixed it. Lines
  made with: echo "<line>" | piper.exe --model en_GB-vctk-medium.onnx --speaker <95|60|76> --length_scale 0.95
  --output_file VO_<key>_<speaker>.wav (VCTK p226, p232, p254). The 10 lines the guard AI already barks (Who's
  there?, Intruder! Stop right there!, Man down!...) x 3 voices -> Data/Audio/GuardVoiceSet. GuardVoice on each
  guard listens to GuardBrain.Barked and plays his voice's recording from a 3D source at his head (Voice mixer
  group); a newer line cuts the older one, the same line waits 8 s. "Lament" (peastman, CC-BY 3.0) now plays in
  the main menu. Credits added to the README.
- Checked in Play: face to face with the archivist, the log showed "Guard_Library_Archivist says VO_Chase_95".
  Console clean. Not checked: hearing the voices, the main menu music in Play.
- Faz 4, settings and the Controls page (setup step 12 rebuilds the pause menu, settings and main menu).
  PlayerOptions (Data/Player): look sensitivity 0.25x..3x, invert Y and the quality level, saved in PlayerPrefs,
  loaded by VolumeStartup in Awake; PlayerCameraLook multiplies its sensitivity and flips Y with them. The
  settings panel has a Look slider and Invert Y / Quality buttons under the volumes (PlayerOptionsRows), in the
  pause menu and the main menu. The pause menu now reads Resume, Settings, Controls, Restart from Checkpoint, Main
  Menu; the Controls page (ControlsMenuView, table written by ControlsMenuBuilder from the real bindings) lists
  every action for keys + mouse and gamepad.
- Bug found: the Quality button could not change anything. The URP template's "Mobile" level was excluded from
  desktop, so only one level existed there. Step 12 now allows both levels everywhere and names them Low and High
  (High stays the default). Also the sensitivity read "1,0x" on a Turkish system; it is formatted invariantly now.
- Checked in Play: the settings rows (keyboard: Master 100 -> 90 %, Look 1.0x -> 1.3x, Invert Y on / off,
  Quality Low -> High with a visibly sharper image), values kept when the panel is opened again, Back, the
  Controls page opens and Back returns to the pause menu. Console clean. Not checked: the camera actually turning
  faster / inverted in play, the gamepad, the main menu's settings panel. Note for testing: my synthetic key
  presses often lose every second press, so navigation looked broken before it turned out to be the tool.
- Faz 4, balance (first pass). Guard log lines now carry Time.time, so detection can be measured.
  Measured (archivist, 4.4 m, dark, standing): Suspicious -> Chase in 0.96 s, exactly the formula
  fill/s = fillRate x visibility x lerp(0.4, 2.5, 1 - distance / range). Too short to react or to use the Mesmer
  Lens before the alarm, so GuardProfile_Concordat suspicionFillRate 0.6 -> 0.45 and suspicionDrainRate
  0.15 -> 0.2 (a glimpse is forgotten faster). Now, standing, from 0.3 to chase: 4.4 m dark 1.28 s, 4.5 m lit
  0.84 s (measured 0.83 s), 7 m lit 1.6 s, 12 m lit 3.0 s; crouching doubles all of them. Damage left at the GDD
  values (pistol 10, baton 20, 0.8 s aim; player 100 HP, regen after 6 s).
- Bug found playing: right after the prologue three Amphitheatre students noticed Lucian at his own desk and fled.
  They are his classmates: step 17 gives the six Amphitheatre students CivilianProfile_Classmate (a copy of the
  student profile with no suspicion fill) on their SuspicionMeter; they still hear noises and react to them.
  Checked: 12 s at the desk after the prologue, no student changed state.
- Not done yet: the three full playthroughs from start to escape (needs a human player; my input is too
  unreliable for a whole run).
- Faz 4, performance. New debug tool Measure Frame Rate (5 s): average FPS, 1 % low, worst frame, plus the CPU
  main thread and GPU frame times from ProfilerRecorder (the work of a frame without the wait for the screen; the
  frame rate itself sits at ~60 because of a display / driver cap, not the game). Game view at 1920x1080, High:
  every zone needs 4.8-6.0 ms CPU and 3.1-5.3 ms GPU per frame, against a 16.7 ms budget for 60 FPS (Editor
  overhead included). The 20-35 ms worst frames line up with my own menu clicks and teleports.
- Occlusion culling baked (setup step 26, also the last part of step 15): smallest occluder 2 m, smallest hole
  0.25 m, ~290 KB of data, 4 s. Courtyard CPU 6.0 -> 4.8 ms and 1 % low 44 -> 53 FPS, Library 5.6 -> 5.1 ms and
  41 -> 51 FPS; nothing visible went missing in the shots.
- Baked lighting deliberately not done: the Laboratory blackout turns its lamps off and on at runtime (baked light
  cannot), the frame budget is already met, and this machine's memory is too tight for lightmap baking.
- The quality Low level (added with the settings) is there for weaker laptops. Not checked: a Windows build
  (postponed earlier), the Unity Profiler window itself (for the README screenshot in Faz 5).

## 2026-12-22

- Redesign plan written (`docs/REDESIGN_PLAN.md`) and approved. Started **R1 – the new route as a greybox**,
  built with the existing kit by the level tool (setup step 3, also part of step 15):
  - Main block (`MainBlockBuilder`): a 3-storey north facade with a barred central gate, the Grand Corridor
    (z 20.5-26.5), the east corridor, Lucian's dormitory, Lenz's and Vale's offices, the meeting room, the west
    door out to the theatre.
  - Open-air antique theatre (`TheatreBuilder`): sunken bowl 4 m deep, 8 stone tiers, an aisle ramp, a stage
    with six columns.
  - Courtyard widened to x -20..44 with a balustrade and a west gate; the Clock Tower moved into the courtyard as
    a free-standing building (`TowerBuilder.Offset`), with its own south door.
  - Service Walk (`ServiceWalkBuilder`): from the Laboratory's new east service door back to the courtyard,
    along a low wall with railings and an invisible 3 m blocker (the player cannot climb out).
- New objective chain 00-18 with plain B2 English texts (old assets 01-15 deleted). Lenz's three notes now show
  their text in a paper card (`NoteView` on the HUD, `NoteText` next to each note).
- Mask moment: the player starts in the academy uniform (STUDENT pieces, their own meshes with a `Costume_Student`
  tag so the shared ones are not overwritten). The wardrobe in the dormitory (PUT ON THE MASK) completes
  objective 01; `PlayerCostumeSwitch` hears it and swaps to AXIOM's mask and cape. The west door opens only then.
- New guards: east corridor, Grand Corridor, theatre, tower yard, Service Walk. New lamps (corridor wall lamps,
  office desk lamps, theatre torches and Service Walk lamps on stone posts) with light zones, new ambience zones,
  dorm and Service Walk checkpoints, new debug teleports and level shots.
- Checked: compile clean; step 15 runs with every NavMesh check PathComplete (178 lines, 0 partial; first run
  found two office doors without a walkable threshold, fixed). In Play: take the lens -> objective 01 text ->
  wardrobe prompt -> costume swaps to the mask and cape -> west door open -> trigger 02 -> theatre (guard
  patrolling) -> trigger 03 at the west gate -> 04/05 by debug -> Lenz's desk note shows its text (1/3). Console
  clean. Fixed on the way: the wardrobe box was rotated wrong and hid its own focus point.
- Not checked yet: the rest of the chain after 06 on the new map (Service Walk trigger 14, the tower's new door),
  walking the whole route by hand.
- Prologue: Lenz now gives a real lecture before the raid (§9.2, plain B2 English): light and lenses, the focal
  point, the lens formula, resonance, "a small sound can travel very far". The Timeline is 62 s (was 40); the raid
  and everything after it moved 22 s later (`PrologueTimelineBuilder.Raid`). Watched in Play: the lines, the
  board camera, the raid and the hand-off to gameplay are on time.
- Meeting room (§9.4): an officer (guard, paces at the head of the table) and Prof. Hale and Prof. Marsh (civilians
  with a new professor look and `CivilianProfile_Professor`: slower suspicion, they cower instead of running).
  `OverheardConversation` plays their four lines on the prologue's dialogue box when the player walks past the
  door in the east corridor (on the way to the dormitory). Checked in Play: the lines play in order.
- `MaskRecognition` on every civilian (§8.1): before the mask they know Lucian (Classmate profile, no suspicion
  from seeing him); after `PlayerCostumeSwitch.Masked` their own profile counts. Not checked in Play yet: a
  civilian growing suspicious of the masked AXIOM.
- Mask moment effects (§8.1, `MaskMoment` on the wardrobe, wired by step 14): for 2.5 s (Cinemachine's blend in
  and out included) a close-up camera beside the wardrobe looks at the player's head, with a warm fill light and
  the player's input off; the ∴ mark on the mask flares 6x and fades back (MaterialPropertyBlock, the material
  asset is untouched); the music holds its Tense layer for 20 s (`MusicLayerController.Hold`). Skipped on a
  checkpoint replay (`PlayerCostumeSwitch.Masked` now passes the replay flag). Checked in Play: the camera cut,
  the flare and its fade. Not checked: hearing the Tense layer come in (no audio in my tests).
- Fixed: running step 14 on its own rebuilt Lenz's book and left the prologue pointing at the old lens (skipping
  the prologue then threw UnassignedReferenceException). Step 14 from the menu now rebuilds the prologue too.
  The occlusion bake reports "0 KB" although it writes the data (510 KB on disk): only the log line is wrong.
- **R2 – architecture.** 16 new modules from `tools/blender/build_redesign_kit.py` (reuses the kit script's helpers,
  same 4 m grid; triangles 36-1212 each, all inside the plan's budgets): brick wall, two-storey lancet window with
  tracery and glass, buttress, pinnacle, rose window, balustrade, pediment, cornice, central spire, groin vault,
  wainscot wall, theatre entablature, broken column, the theatre's tiers as smooth arcs, clock face (separate
  hands), belfry. New texture: Poly Haven red_brick_03 (CC0, 2k, prepared by `prepare_pbr_textures.py`, 7.4 MB).
  `RedesignKitBuilder` turns them into prefabs (new materials Copper and Metal) during every level build.
  - Main block (`MainBlockOrnaments`): Courtyard facade's two lower storeys are tall brick lancets; buttresses with
    pinnacles at every second joint, moulded cornice, balustrade, corner pinnacles, a brick central tower over the
    gate with the rose window and the copper spire (top ~34 m), pediments on the east and west ends; groin vaults
    under the Grand Corridor and east corridor ceilings, oak wainscot on their walls.
  - Clock Tower: brick body with a stone top course, a clock on each face (`ClockHands` turns the hands from 23:30
    with game time), a small belfry with a copper spire on the roof (scaled 0.55 so the roof walkway and the
    north-east escape stay free).
  - Theatre: the tier boxes are invisible colliders now, the smooth tier mesh is the look; marble entablature on the
    stage columns, two broken columns. Courtyard west edge: stone balustrade on a 0.4 m plinth.
  - Skipped from the plan: A12 ornate double door (gameplay doors stay boxes), K1 as a single shell (the tower uses
    brick wall modules instead).
- Checked: step 15 clean (182 NavMesh checks complete, no warnings; one poster lost its wall behind a wider window
  and now sits on a buttress), level shots of the facade, tower, corridor and theatre. Frame time in the Courtyard
  (Play, 1080p High, two runs): CPU 6.2-7.2 ms, GPU 5.1-5.4 ms (budget 10 / 9 ms; it was 4.8 / ~4 ms before R2).
  The Editor showed 45-48 FPS average there, below the earlier ~60: to check in a Windows build (R6).
- **R3 – interiors.** 34 prop files from `Tools/blender/build_interior_props.py` (32.6k triangles for the whole set) and
  one shared 2048 px texture painted by `Tools/make_interior_atlas.py` (eight invented founders' portraits, the
  Concordat banner, the HELIOS map, globe, papers, curfew decree, chalkboard, carpet).
  - Placement: `RoomFurnitureBuilder` (dormitory, Lenz's office left in a hurry, Vale's office with the glowing radium
    samples, meeting room with the 6 m table, ten chairs, map and banners) and `CorridorFurnitureBuilder`. `Furnish`
    puts pieces on the floor or against the wall a ray hits: a box collider (cover, not walkable) plus the model.
  - Lamps (`LampModels`): gas lamps on walls, chandeliers with a rod up to the ceiling, cast-iron street lamps on the
    Service Walk, iron fire bowls in the theatre. They replace the glowing boxes there and in the older zones, except
    the laboratory, the tower and a few single lamps. Fires in Lenz's office and the meeting room.
  - The wardrobe has a model with AXIOM's cloak and mask hanging inside; `MaskMoment.hideWhenMasked` removes them when
    Lucian puts them on (also on a checkpoint replay).
  - Done besides the plan's list: Vale's radium cabinet (P17, optional). Not done: P15 violin case, P24 truck
    (optional); a Hale office does not exist in the built layout.
- Fixed from R2: the corridor vaults were wrong (faces pointing up, so the timber ceiling showed through, and a closed
  dome per bay). They are real groin vaults now. The R2 commit had also missed `Tools/` (git tracks it with a capital
  T): committed separately. Fixed from R1: the dormitory ceiling and the east corridor floor showed through the lecture
  hall's walls; one corridor lamp hung in the mouth of the east corridor.
- Checked: step 15 clean (182 NavMesh checks complete, 0 warnings), 43 level shots. In Play: wardrobe with the cloak ->
  mask on -> wardrobe empty; objective 14 (Service Walk) and 15 (the tower's new door, open after 13), reached with
  the debug menu; no errors or warnings in the Console.
- Frame time: absolute numbers were useless this time (laptop on battery, 0.7 GB RAM free: 15 FPS cap and ~40 ms CPU in
  every zone, the unchanged Library too). New debug tool Compare Interior Props Cost shows and hides the props in
  turns in one session: east corridor CPU 40 ms with / 35 ms without, GPU 9.9 / 9.6 ms, 546 / 339 draw calls. So the
  props add about 15 % CPU there. To measure again on mains power.
- **R4 – forest and city.** New step 27, Build Landscape (also in step 15): the "Landscape" root is scenery only, without
  colliders, so the NavMesh and the way the player is kept on the hilltop do not change.
  - `LandscapeShape` is one height function for everything: the Academy on a hilltop, wooded slopes falling 13 m in the
    west, north and south, a valley at -17 m in the east with the far side climbing again. (The plan put the city only
    down in the valley; behind the 1.2 m wall it would not have been visible.)
  - `ForestBuilder`: 125 detailed trees (pines, oaks, dead trees with painted leaf cards) within 34 m of the walls, 300
    simple ones behind them, bushes, grass, rocks. The theatre's cobbled yard became a garden with eight trees and two
    rocks inside the walls; their trunks are cover.
  - `CityBuilder`: 41 terraces of four houses in six rows (simple models from the third row on), a cathedral, two
    factories with smoking chimneys, Concordat banners, two searchlights sweeping the sky.
  - Service Walk: the Concordat's checkpoint (sandbags with a gap, crates, barrels, searchlight, banners, posters).
    Cast-iron spear fences on every low wall and on the tower roof. New sound loop AMB_City.
  - Models from `Tools/blender/build_landscape_kit.py`, leaf and beam textures from `Tools/make_foliage_textures.py`,
    ground and bark from ambientCG (CC0, 1K). Poly Haven's download server was not reachable from this network; the grass
    and leaf textures of the plan are painted instead of downloaded.
  - Fog 0.018 -> 0.0075 and bluer: before, only 4 % of the light came through 100 m. This thins the haze indoors too.
- Checked: step 15 clean (182 NavMesh checks complete, 0 warnings), 49 level shots, in Play the theatre rim, the
  Courtyard and the Service Walk (AMB_City playing), Console clean. Cost, shown / hidden in one session (laptop on
  battery, so only the difference counts): Courtyard +1 ms CPU and +2.6 ms GPU before the simple far houses, no
  measurable difference after; 1.80 M -> 1.38 M triangles in view (limit 1.5 M), of which the landscape 0.20 M.
- Not done: C7 zeppelin and P24 truck (optional). Absolute frame time on mains power still to be measured.
- R5, characters (REDESIGN_PLAN §7). `Tools/blender/build_wardrobe.py` cuts clothes out of the CC0 base bodies (jackets,
  trousers, skirts, coat tails, boots) and adds hair from the same pack; `MEN_Costume.fbx`, `WOMEN_Costume.fbx`,
  `PROP_HandLantern.fbx`. The female body has the same 65 bones as the male one, so all animations are shared.
- New people: Prof. Vale sits in her office, Hale and Marsh talk at the meeting table (`NpcPose` + `AC_Civilian`), Clara
  sits near Lucian, three more girls in the Amphitheatre and the Library. Lenz, Kessler and the escort have new
  clothes; the boys, the janitor, the plain guards and AXIOM's legs were re-dressed too (no painted-on trousers any more).
- Guards by post (`GuardPrefabBuilder.Look`): greatcoats outdoors, officers in the meeting room and the tower gallery,
  lantern bearers in the Grand Corridor and the theatre (`HangingLantern`: hangs straight, goes out when he is down).
- Dressed characters draw a SKIN piece (head, hands) instead of the whole body, so skin cannot poke through the cloth.
  `PlayerCostumeSwitch` now shows the full body only under the AXIOM costume.
- The overheard meeting breaks off when its officer is alarmed (he used to go on talking while shooting).
- New tools: `AXIOM/Art/Capture Characters` (line-up: standing, back, walking) and `... Level Shots (Portraits)`.
- Play test: prologue, mask moment, professors report and flee from the masked AXIOM, calm and interrupted meeting talk,
  stunned lantern guard. Step 15 clean (188 paths, 0 warnings), Console clean. On mains power, in the Editor at 1080p High:
  CPU main thread 6.9 ms and GPU 6.5 ms in the Courtyard (41 FPS average with the Editor's own cost). Not measured in a build.
- Planning only, no game change: `docs/INNOVATION_PLAN.md` orders the next work as I1-I12 (Innovation Cycle) and P1-P4
  (Perfection Cycle), before R6. Found by reading the code, still to be confirmed in Play: a search after a noise uses
  (0, 0, 0) when the guard never saw the player; the professors' cower thresholds are reversed (15 m in, 6 m out);
  crouching (1.4 m/s) is slower than a patrolling guard (1.6 m/s); no Volta pickups; no alert level on the HUD.
- I1, first complete playthrough. New Editor test tool `AXIOM/Debug/Autoplay`: a virtual gamepad plays the real game
  (walking, stealth, gadgets, interaction, menus) and logs time, sightings, damage and deaths per objective.
- Fixed: guards search around the last thing they saw or heard (it was the world origin if they never saw the player) and
  only at points a short walk away (`NavPaths`); professors keep cowering until AXIOM is 18 m away; crouching is 2 m/s, so
  a walking guard can be caught from behind; pausing in the prologue or the mask moment no longer returns the controls
  early; no error when the scene is left during the prologue; the workbench that blocked the service door moved; the
  Library and Clock Tower checkpoints are as wide as their halls.
- Checked in Play: main menu to victory in one run (261 s, no death, no errors); restart at all seven checkpoints plus
  Continue from the main menu; paths through all seven doors; search, cowering and pausing (10 of 10 checks).
- Not checked: a person playing. The pilot knows the map and skips the prologue, so its times say nothing about difficulty.
- I2, guard perception. Visibility is one formula in `VisionSensor`: G (sight points) x A (angle) x I (light) x H (motion)
  x D (1 - (distance / 16 m)^2); suspicion rises by k = 0.9 times that per second. New: side vision to 95 degrees within
  8 m, a near sense within 1.8 m except behind the guard, soft light edges, darkness slows recognition instead of halving
  the range. Lantern guards light the ground ahead of them (`LanternLight`), until they fall. Civilians use it too.
- Checked in Play: the eight rows of the plan's table within 0.1 s (`Measure Vision Table`), 13 of 13 behaviour checks
  (`Check NPC Behaviour`), and one full autoplay run (248 s, no death, 110 damage). Civilian times were not measured.
- I3, guard behaviour and posts. One table, `GuardCast`, holds every guard's stops, waits and look points; step 4 builds the
  markers from it. Three duties: patrol, post (`GuardPostState`: calm looks, folded arms through `GuardIdlePose`) and escort (the
  officer beside Prof. Hale). `LookAround` looks at the stop's "Look At" and turns away from walls (`VisionSensor.FreeDistance`).
- Teamwork (`GuardSquad`): the nearest two guards answer a noise, the others only look (`GuardListenState`); two searchers take
  different points; a radio call only moves guards within a 40 m walk, 15 m for a post. `RoomEntryAlert`: walking upright into
  the meeting room or Prof. Vale's office turns everybody to the door, crouching does not.
- Checked in Play: 15 of 15 guards in the three-minute watch, 5 of 5 teamwork checks, 13 of 13 behaviour checks, four full autoplay runs to victory. The pilot died in the Library in every one of them (once in the last, 338 s): it
  passes the winch guard unhidden and brings the Courtyard guards along. Left for the balance work in I7.
- I4, visible weapons. Revolver, baton, holster and baton loop modelled in Blender; `GuardArmory` hangs them on the belt over any
  coat and puts a second copy into the hand. `GuardWeapon` shows the right one for each state, two new Animator layers
  (`WeaponLayerBuilder`) move the arms while the legs keep walking. A lantern guard hooks his lantern to the belt in a fight.
- Combat: a baton blow lands 0.46 s after the swing starts and only within 2.4 m, so stepping back avoids it. Shots go through
  the new `ShotEventChannel`: muzzle flash, tracer and sparks come from the pool. Hit chances and damage are unchanged.
- Checked in Play: 20 of 20 weapon checks on four guard looks with pictures, 13 of 13 behaviour checks, one full autoplay run
  (victory after 371 s, two deaths in the Library). The Library stays the hardest place; its balance belongs to I7.
- I5, takedown and gadgets. The takedown is one timed move now (`PlayerTakedown.Strike`): the guard is held, AXIOM glides behind
  him, the punch lands after 0.34 s and pushes him forward while he falls. A guard on the floor (Volta, Mesmer) can be taken down
  from every side. Not through walls any more; neither does a Volta trap go through one.
- Gadgets: brass tuning fork, glass-and-coil trap and carrying case modelled in Blender (`Tools/blender/build_gadgets.py`);
  throw and place animations on a new player Animator layer; a ring shows who will hear the resonator, a ghost and a ring show
  where the trap goes. Volta lies 7 s (was 5), three at most, and has spares for the first time. Six open cases: Courtyard 2,
  Library 1, before the Laboratory 1, Clock Tower 2.
- Mesmer: order "Forget" for frightened civilians, the prompt names the reason when the lens does not work, a short slow motion
  during the order, and `GuardSleeperCheck`: a colleague who sees the sleeper walks over and wakes him. `GadgetHintView` shows how
  the selected gadget is used until it was used twice.
- Fixed on the way: a resonator that landed on a tall crate was heard by nobody (its noise now counts from the floor beside it);
  a guard who lies no longer blocks the way with his standing collider.
- New Editor checks with real gamepad input: `Check Takedown`, `Check Gadgets`, `Check Mesmer` (and `... on Students`), `Check Gadget Hints and Spares`.
- Checked in Play: takedown 6 of 6, resonator and Volta 4 of 4, Mesmer 6 of 6, students 3 of 3, hints and spares 7 of 7, the older
  checks 13 of 13, 5 of 5 and 20 of 20, two full autoplay runs (victory after 365 s with two deaths and 328 s with one, all in the Library).
  Not checked: mouse and keyboard, a person playing, the lens with the camera squeezed into a corner after its fix.
- I6, civilians. `CivilianPerception` (new, like the guard's) decides how easily somebody is frightened: relaxed, hiding or scared.
  A person who hides stays 20 s and is only disturbed by AXIOM in sight within 6 m; before, any glimpse started the flee, calm,
  notice loop again. `SafePlaces` picks a place AXIOM cannot see, on a way that does not lead past him.
- Reactions by role (`CivilianProfile.role`): students run and hide, professors take shelter behind a guard (new state Shelter)
  or cower, the janitor reports. Panic spreads once within 5 m, never further. A fighting guard frightens people too. In the
  general alarm everybody withdraws until it is over (new state Retreat).
- The report can be seen now: the guard stops and turns, the janitor points (new Animator layer on the right arm), the guard
  answers and goes. Prof. Vale gets up from her chair (`Sitting_Exit`) and sits down on the same spot again. Every activity
  point has a "Look At", so readers face their shelf and students the blackboard.
- Janitors have their own profile (`CivilianProfile_Janitor`). New Editor checks: `Check Civilians in the Main Block`, `... Library`, `... Alarm`.
- Checked in Play: civilians 13 of 13, the older checks 13 of 13 (behaviour), 5 of 5 (teamwork) and 3 of 3 (Mesmer on students), one
  full autoplay run (victory after 307 s, one death at the Library entrance). Not run again: weapons, gadgets, takedown.
  Not checked: a person playing.
- I7, difficulty. Three `DifficultyProfile` assets (Easy, Normal, Hard) multiply guard and gadget values and never copy them; Normal is x1.
  `DifficultySettings` holds the saved choice and the level in force, `DifficultyDirector` puts the choice into force when the
  Academy loads and at every checkpoint. New main menu page after Start, new row in Settings.
- What changes: suspicion speed, guard damage, pistol accuracy, aiming time, Volta duration, charges after a restart, hints. The
  number of guards, their routes and the objectives are the same at every level.
- Library balance: the gate from the Courtyard now shuts behind AXIOM (`GateShutsBehindPlayer`), so guards who chased him
  outside no longer follow him in. It waits until he is 3 m inside and the doorway is free.
- Autoplay: the pilot hides out of sight while it is hunted (it stood in the open at the checkpoint before) and keeps its last
  lens charge for the archivist.
- New Editor checks: `Check Difficulty`, `Check Difficulty Menus`, and `AXIOM/Debug/Difficulty` to choose a level for a test.
- Checked in Play: difficulty 24 of 24, menus 5 of 5, hints and spares 7 of 7, weapons 20 of 20, teamwork 5 of 5; one full autoplay run per level, each a
  victory with one death (Easy 372 s, Normal 303 s, Hard 298 s). One run per level cannot rank the levels.
  Not checked: a person playing at any level. Left open: crouching onto the side edge of a staircase holds the pilot up for a few seconds.
- I8, languages. All 187 texts moved from code, scenes and data assets to `Data/Localization/AXIOM_Texts.csv` (key; english; german; note).
  `TextTable` reads the file, `LanguageSettings` holds the choice, a `LocalizedText` next to every label writes the text of its key.
  New Language button in Settings; it works in the middle of the game. German system -> German at the first start.
- Data assets, the prologue Timeline and the guard barks hold text keys now, so a recording is found by its key and can differ per language.
- The German column is still empty (I12) and falls back to English.
- Long texts get smaller inside their box (`UiKit.LocalText`, down to 60 %).
- Found on the way: TextMeshPro's Upper Case style writes "ACOUSTİC" on a Turkish Windows; `LocalizedText.upperCase` does it independent of the system.
- New Editor checks: `Check Texts` (unknown, unused and missing keys) and `Check Language` (pseudo German in Play mode).
- Checked in Play: `Check Language` 5 of 5, `Check Texts` clean, Mesmer prompts 6 of 6, difficulty menus 5 of 5, hints and spares 7 of 7, weapons 20 of 20; a full autoplay run that dies once at every
  checkpoint: 7 of 7 restored (also the Library, behind the gate that shuts), victory after 313 s, clean Console. Not checked: a German system at the first
  start, editing the file while the game runs, the voices by ear (the recordings are found by their new keys).
- I8, second round: the game is really in German now. All 187 texts translated; fonts and UI materials for I9 downloaded or made.
  Fonts by role (`UiFonts`), boxes that take the size of their text (`UiLayout`), menus and HUD rebuilt on them.
  `Art/UI`: brass parts rendered in Blender, public domain Art Nouveau frames, paper, fog, key icons. Not on the screens yet (I9).
- `Check Language` plays the real German: 75 HUD texts in both languages fit their boxes, every label changes, back to English without a trace.
- A full autoplay run in German: victory after 256 s, no exception. Difficulty menus 5/5, hints and spares 7/7, Mesmer 6/6.
  The difficulty check failed first: a screenshot made one frame 0.22 s long and swallowed the 0.12 s press of the test pad.
  The menu was fine; `AutoplayPad` now holds every press for at least two frames.
- Lenz's notes use Garamond Italic: the handwriting font was too fine to read. It waits for the blackboard (I10).
- Not checked: the German by a native speaker. Guard voices are still English (P2).

## 2026-12-24

- I9, the interface. `UiSkin` puts the brass and paper pictures on every menu, button, slider and HUD box; the builders only ask for a page, a card or a button.
- Main menu: a moving night picture of the Academy in four layers, rendered from the level itself (`AXIOM/Art/Render Main Menu Backdrop`),
  with drifting layers, fog and flickering windows (`MenuBackdrop`). New Controls and Credits pages (`MenuPageView`, before: `ControlsMenuView`).
- HUD: the alarm eye at the top centre (`AlertLevelView`, only on `AlertLevelManager.LevelChanged`), pictures in the gadget wheel, wax seal on notes.
- Key names in texts are pictures now and follow the device: `[E]` is the E key or the Y button (`InputGlyphs`, `InputDeviceWatcher`).
- Found on the way: an Image with a simple sprite reports the size of the picture to the layout, so every paper page was at least 768 high. The paper is sliced now.
- New Editor check `Check UI` (1280 x 720): alarm eye, key pictures, main menu with the gamepad only and with the keyboard only: 4 of 4.
  Its first run failed on the key pictures, because it read the Controls page instead of the HUD hint. The check was wrong, not the game.
- Also in Play: `Check Language` clean in both languages, `Check Texts` 210 of 210, difficulty menus 5 of 5, hints and spares 7 of 7, Mesmer 6 of 6.
  A full autoplay run from the main menu: victory after 330 s, one death at the archivist, no exception.
  Frame in the Amphitheatre (1080p High): CPU 8.2 ms, GPU 6.5 ms, inside the budget of 10 / 9 ms; the Editor itself showed 34 FPS. Not measured in a build.
- Not checked: a person playing, the pause and last pages with the keyboard only.
- I10, blackboard and flags. New board model without the old chalk geometry; lens construction, string, `1/f = 1/u + 1/v`, `f = v / 2L` and the
  therefore sign are one picture (`Tools/make_board_and_flags.py`). The titles and the controls are texts (`BlackboardBuilder`), so they follow the language and the device.
- While Lenz speaks about the formula, resonance or the board, that part lights up in warm chalk (`ChalkHighlight`, activation tracks "Chalk ..." in the prologue Timeline).
- Two flagpoles right of the Library gate (`FlagsBuilder`): the Concordat's flag is bigger and hangs higher. The cloth waves in the vertex shader `AXIOM/Flag`.
- Found on the way: the moulding of the wall came through the slate (board moved 6 cm forward); the cloth, which is not static, was culled when seen
  from the west gate (`allowOcclusionWhenDynamic` off); poles in one line hid each other from there (now on a slant).
- New Editor check `Check Blackboard`: the right part is lit at the right time, all texts fit in both languages, with keyboard and gamepad pictures.
- Also in Play: `Check Language` clean, `Check Texts` 213 of 213, `Check UI` 4 of 4. A full autoplay run from the main menu: victory after 326 s, one death at the archivist, no exception.
  Frame in the Amphitheatre (1080p High): CPU 7.4 ms, GPU 5.8 ms; the Editor itself showed 38 FPS. Not measured in a build.
- I11, opening film. 64 s, 13 shots, before the lecture; the lecture itself is unchanged. Lucian tells the story as a proof: the facts one by one, "Therefore:", AXIOM.
  Everything that can be tuned (times, camera moves, lines, name cards, music) is in `Editor/Story/OpeningScript.cs`; step 23 builds the film into the scene.
- One Cinemachine camera follows a Timeline track (`CameraShotTrack`); the last shot ends exactly where the lecture's first camera stands. People stand in the scene, switched on for their own shot only.
- Enter skips the film to the lecture, a second Enter skips the lecture. Only a new game has the film.
- The wardrobe holds the real mask now (it was an egg shape), and the sign on the mask is gold instead of white.
- Found on the way: Unity's own audio track plays on while the game is paused, so the march ran away from the cuts. `FilmMusicTrack` keeps the music on the film's clock.
  The film started again after a death at the first checkpoint, now only the lecture does. The autoplay pilot had never tested that checkpoint: it died in the old scene, before the new game was loaded.
  The language check measured the lecture's texts in the name card of the film; it picks the boxes by name now.
- New Editor checks `Check Opening`, `Check Opening (German)` and `Check Opening (Skip)`. In Play: all clean, also `Check Blackboard`, `Check Language` (90 texts), `Check UI` and `Check NPC Behaviour`;
  `Check Texts` 233 of 233. A run that dies at every checkpoint: 7 of 7, victory after 317 s, no exception. A run from the main menu: victory after 262 s, no death, no exception.
  The Editor showed 32 to 36 FPS during the film. Not checked: a person watching it, the balance of music and sounds by ear, the frame rate in a build.
- P1, English voices. 32 story lines (film, lecture, meeting, notes, four new loudspeaker announcements) and the guards' "waking up" line in three voices.
  Three models, so that no two people sound alike: Lenz and Kessler Pocket TTS, Lucian and Clara Kokoro-82M, officer, Hale, Marsh and guards Piper (VCTK).
  Only ready voices whose licence allows commercial use. The models stand outside the project in `~/axiom-voices` (Python 3.12, `tokenizers<1` for Pocket TTS).
- `Tools/Audio/make_voices.py` reads the words from the text table, adds hall, room or loudspeaker, evens the loudness and says whether a line fits its time.
  Pocket TTS reads every line three times; the take closest to a plain Kokoro reading of the same words wins (distance about 1.6, a wrong text 2.2).
- In the game: `VoiceLibrary` (key -> recording), `LineVoice` (hears the boxes and the notes, speaks from the speaker's mouth), `LoudspeakerAnnouncer`
  (Kessler after four objectives). The music steps back under speech, in the film and in the game. German texts have the English voice until P2.
- The lecture is 5.5 s longer (67.5 s), because Lenz needs more time to speak than a reader to read. Long pauses in the recordings are cut to 0.28 s.
- New Editor check `Check Voices`: every line sounds, from the right place; pause, skip, announcements, quieter music (0.80 -> 0.36). All clean.
  Two failures of its first version were its own: it listened to a line that was already over, and it waited on the game's clock during the pause.
- Also in Play: `Check Opening`, `Check Blackboard`, `Check NPC Behaviour`, `Check Language` clean, `Check Texts` 237 of 237. A run that dies at every checkpoint:
  7 of 7, victory after 319 s, no exception. Not checked: how natural the voices sound and the balance by ear, the meeting overheard by a walking player with sound.

## 2026-12-25

- P2, German voices: the same 32 story lines and the guards' 11 lines in three voices (`make_voices.py DE`). Lenz and Kessler are Pocket TTS's German model with
  the same two voices as in English; Lucian is Piper thorsten, Clara Piper kerstin (both CC0); officer, Hale, Marsh and guards are five speakers of Piper mls
  (CC BY 4.0), chosen from 120 measured ones by pitch and by how close they are to a plain reading.
- Not used: the German Kokoro voices "Martin" and "Victoria" (trained on recordings that another, unnamed speech tool made), thorsten-high (made from the
  English lessac voice), pavoque (non-commercial).
- `GuardVoice` follows the language of the game now. Film, lecture and announcements keep one set of times; step 25 measures the longer of the two recordings.
  Only one line needed more time (Lenz's page 42, 0.4 s).
- The guards' recordings were read from the disk when they were first said; they are loaded with the scene now.
- `Check Voices (German)`, and both checks test all 11 lines of all 15 guards: 38 of 38 in both languages. One earlier run said that the officer's "investigate"
  line was not playing one frame after it began. The cause is not certain; the test stood on one guard whose own AI was awake, now it is off and all are tested.
- Also in Play: `Check Language`, `Check Opening (German)` and `Check Blackboard` clean; `Check Texts` 237 of 237. A run in German that dies at every checkpoint: 7 of 7, victory after 326 s, no warning, no exception.
  Not checked: how natural the voices sound, by ear or by a native speaker.
- After listening: German was spoken too fast and the film's music covered the voice. Measured: 4.9 syllables/s against 3.9 in English; between 300 and 4000 Hz
  the German narrator was only 2-7 dB over the music.
- Tempo: `make_voices.py` has a `TEMPO` for German (4.4 syllables/s without the pauses; 3.7 with them). Piper reads a fast line again more slowly, Pocket TTS
  has no speed and is stretched without changing the pitch (WSOLA). The guards' shouts were slow enough and stay.
- The film is 2 s longer (65.5 s, Lucian's own shot), the lecture 5.7 s (73.2 s); the cuts still fall on the beats of the march.
- Film sound: under a line the music is softer and muffled (`FilmMusicClip.volumeUnderSpeech`, `cutoffUnderSpeech` 600 Hz, a low-pass filter on the two music
  sources) and comes back between the lines. Lucian is louder (English +2 dB, the same readings), his German voice has less bass and clearer consonants.
- `Check Opening` measures it now while the film plays (`FilmSoundCheck`): the voice is 11-26 dB in front in German, 13-23 dB in English.
  `Check Voices (German)` 38 of 38, `Check Blackboard` clean.
## 2026-12-26

- P3, hiding a knocked-out guard. Hold E at his shoulders: AXIOM steps to the head end, crouches and pulls him backwards at 1.3 m/s. The scraping is heard at
  2.5 m; no gadget, takedown or jump while he drags. E lays him down; running, a hit, a fall or caught legs let go too.
- Beside a free canvas sheet E hides him for good: 12 sheets, one body each (step 31, now part of step 15). In the dark he is only found from half the distance.
- New: `PlayerBodyDrag`, `PlayerDragPose` (hands by IK), `GuardBody` (`IDraggable`: the feet move on the NavMesh, the shoulders follow the hands), `HidingPlace`,
  `BodyHintView` (always on Easy, the first two bodies on Normal, never on Hard). Canvas models from Blender, sounds from `Tools/Audio/synth_drag.py`.
- Found while testing: the feet hung behind the gallery railing and he lost the body at the top of the Library stairs; now they go round a corner along the
  NavMesh path. The first hit of a game did not let go of the body. The hint covered the body and stands above the health bar now.
- In Play: `Check Body Hiding` 11 of 11 and the new `Check Body Hiding (Key and Hit)` 2 of 2 (the archive key can be taken from a hidden body), `Check Takedown`,
  `Check Gadgets`, `Check NPC Behaviour`, `Check Language` clean, `Check Texts` 241 of 241. A run from the lecture: victory after 274 s, no death, no exception
  (the pilot does not drag anybody).
- `Check Guard Teamwork` failed once on the far radio call and passed the next time. Probably the patrol was out of the radio's 25 m; the test logs the distance
  and waits for him now. Not proven, because the failed run did not log it.
- Not checked: a person dragging with mouse and keyboard, the sounds by ear, the balance of the 12 places.
- P5, the closing film. After the escape from the roof AXIOM's manifesto comes out of a radio (40.5 s, six shots, six lines in English and German): Clara at the
  radio, the Concordat's flag over the city, the two courtyard flags, soldiers under the tower, AXIOM on the roof with his own flag, then the sign and Q.E.D.
  The newspaper comes after it; its time stops before the film. Enter skips it after 2 s, Esc pauses it.
- New: game state `Closing`, `ClosingDirector`, step 32 (part of step 15) with `ClosingScript`, `ClosingSetBuilder`, `ClosingSetupTool`. `FilmKit` holds what both
  films need. Radio model from Blender, AXIOM's flag from `Tools/make_board_and_flags.py`, voice effect `radio` in `make_voices.py`, noise from `synth_radio.py`.
- Found while testing: after a skip the last subtitle stayed behind the newspaper, because the victory screen stops the game's clock while it fades (real time now).
  The first shot cut in before the black had closed.
- The Editor crashed once while the new preview drew 12 pictures in one frame: the graphics driver got no more memory (8 GB computer). It waits between them now.
- In Play: `Check Closing` in both languages and `(Skip)` clean, the voice 12-18 dB over music and noise; `Check Opening` clean; `Check Texts` 249 of 249;
  step 15: 168 complete paths, no warning. A run from the lecture: victory after 256 s, no death,
  no exception (the pilot skips the film). `Check Voices` 38 of 38, `Check Language` clean.
- Not checked: the voice and the radio noise by ear, the German by a native speaker.
- The closing film seemed not to play: the test player (`Autoplay`) was made to skip it, and `Check Closing` started while it ran got its film skipped as well.
  The test player now watches the closing film to its end, and a check that starts takes the controls from it.
  In Play: `Check Closing` started during a test run is clean; a full run from the main menu played the whole film (41 s) before the victory screen.

## 2026-12-28

- The player no longer gets stuck when he walks onto a staircase from its side (Library and clock tower). The round foot of the controller reports a steep
  normal on the edge of a step, so `PlayerMotor` pushed him back at 6 m/s. It now looks under his middle: walkable ground within one step means it is only an edge.
- New check: `AXIOM > Debug > Check Stair Edges`. Before: stuck in 11 of 24 walks. After: none, each takes about 0.5 s. He still slides down a slope of
  55 degrees and still falls off a high edge.
  A full test run from the lecture: victory after 283 s, no death, no exception, not stuck on any stairs.
- "Play a Demo" / "Demo ansehen": a small button in the main menu. The game plays itself from the opening film to the victory screen, in a build, too. The test player
  of the Editor (`Autoplay`) moved to `Scripts/Autoplay` for this; `DemoPlayer` in `MainMenu.unity` owns it. Enter skips a film, Esc opens the pause menu, Main Menu ends
  the demo. The person's saved game and difficulty are put back afterwards.
- New: `AXIOM > Setup > 33. Rebuild Main Menu`, `AXIOM > Debug > Check Demo` and `Check Demo (to the Victory)`.
  `Check Demo` clean, the whole demo with its films reached the victory screen after 426 s, `Check UI` reaches the new button, 251 of 251 texts. `Check Player Scripts`
  (new) shows that the scripts compile for a Windows build; a build itself has not been made yet.
- Icon of the game: `Assets/_Project/Art/UI/AppIcon/AppIcon.png`, drawn by `Tools/make_app_icon.py`. AXIOM's mask (Blender render of the game's model, `Tools/icon/axiom_portrait.png`)
  between three gold seals (∴), the clock face behind, a strip of the Concordat's banner below. The hood exists only in this picture.
- **First Windows build** (version 1.0.0, 311 MB, `Builds/`, not in git; name, version and icon set in Player Settings). Played on a GTX 1650 with 8 GB of memory at 1920 x 1080:
  the demo ran from the main menu through both films to the victory screen (442 s, quality Low, no exception, no death). About one more minute on quality High, pause, end of the demo,
  settings, English and German, Quit: all fine. The saved game was as before.
  Known: while the Academy loads, the log of the build says 31 times "Failed to create agent because there is no valid NavMesh" (the characters wake before the NavMesh);
  they stand on it a moment later, walk and chase as in the Editor. Frame rate not measured.
- README filled in: rubric table (counted in the scene and the code: 15 guards, 15 civilians, 7 checkpoints, 19 objectives, 52 light zones), measured frame times, AI tools, fonts, audio, four pictures.
  Removed the control "Objectives and notes (Tab)", which the game does not have. The Profiler screenshot was added afterwards. The build is on GitHub as release v1.0.0 and linked there.
- Trailer for YouTube (88 s, 1920 x 1080). New: `AXIOM > Art > Record Trailer Scenes` (`Editor/Trailer`) plays 16 moments of the game by itself and films them with up to four cameras
  at once, one picture per frame; the cameras are lines in `Tools/trailer/cameras.txt`. Cut, titles, colours and sound mix are scripts in `Tools/trailer` (see its README).
  The video itself is not in git.
- The trailer is on YouTube (https://youtu.be/fFDNIXe8-wo) and linked at the top of the README.
- The trailer has a German version of its own (German voices of the game, titles, end card, subtitles). The scripts choose it with `TRAILER_LANG=DE`; the English cut did not change.
- The German trailer is on YouTube too (https://youtu.be/-V2z8fB-CTk) and linked in the README.
- New check for the gameplay video: `AXIOM > Debug > Check Video Route` starts Play itself and tries four moments with every guard and civilian awake.
  4 of 4: takedown, drag and hide at the dormitory door (10 s, nobody noticed); Mesmer in the Grand Corridor from 13.9 m; Volta and a takedown in the
  Laboratory; shot in the open Courtyard (first hit after 9 s, dead after 22 s).

## 2026-12-30

- Showcase video: about 30 seconds for each criterion of the rubric, with a short text below. New: `AXIOM > Art > Record Showcase Scenes` (`Editor/Showcase`) plays the game with a
  virtual Xbox controller, films it (player view and outside view) and draws the senses of the guards from their real values: sight cone, rays, noise rings, radio calls, paths, NavMesh.
  Cut, captions, panels, QR codes and sound are scripts in `Tools/showcase`; the timeline is `docs/SHOWCASE.md`. No code, scene or asset of the game was changed. The video is not in git.
