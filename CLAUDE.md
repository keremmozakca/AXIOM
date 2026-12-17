# AXIOM: Theorem of Rebellion

Unity 6.3 LTS (URP) third-person stealth game for the CSE 4213 Game Programming final project, **3D track**.
The full design is in `docs/GDD.md` (Turkish). Read it before starting any feature; the "Rubrik eşleştirme" and
"Teknik mimari ve Claude Code kuralları" sections are the source of truth.

I am a solo student developer. Talk to me in **Turkish**; code, comments, identifiers and commit messages in **English**.

## Non-negotiable rules

1. **Every GameObject lives in the scene in edit mode.** NPCs, patrol waypoints, doors, lights, pickups, checkpoints,
   UI canvases and managers must be visible in the Hierarchy without pressing Play. Never build the level, NPCs or UI
   with `Instantiate` at runtime. Temporary objects (VFX, audio one-shots, thrown resonators) come from a pool that is
   pre-placed (disabled) in the scene.
2. **How scene changes are made**, in order of preference:
   1. Unity MCP / Unity plugin tools, if they are connected in this session.
   2. An Editor-only `MenuItem` tool in `Assets/_Project/Editor/` that builds or arranges objects in edit mode, then
      saves the scene. Tell me which menu item to run.
   3. Clear step-by-step instructions for me to do it by hand in the Editor.
   Do not hand-edit `.unity` or `.prefab` YAML unless I ask for it.
3. **Small single-purpose MonoBehaviours.** Split a script when it passes ~250 lines. No god classes.
4. **Tunable values live in ScriptableObjects** (`GuardProfile`, `CivilianProfile`, `GadgetData`,
   `PlayerMovementSettings`, `NoiseSettings`) or in `[SerializeField]` fields. Nothing important is hard-coded.
5. **Communication between systems** uses ScriptableObject event channels or C# events, plus interfaces
   (`IInteractable`, `IDamageable`, `IStunnable`, `ICommandable`, `INoiseListener`).
6. **No `GameObject.Find`, `FindObjectOfType` / `FindFirstObjectByType` or `GetComponent` in `Update`** or other
   per-frame code. References are serialized and assigned in the Inspector.
7. **New Input System only** (one Input Actions asset, `Player` and `UI` maps). **Cinemachine 3** for the camera.
   **AI Navigation** (`NavMeshSurface`, `NavMeshAgent`) for NPCs.
8. **AI is a readable state machine:** one class per state with `Enter / Tick / Exit` and a short header comment.
   Transitions are easy to find. I must be able to explain every line in the live demo.
9. **HUD updates from events**, never by polling every frame.
10. **Console stays clean:** no errors or warnings left behind.

## Teaching mode

After you write or change a script, give me a short Turkish explanation: what it does, how it connects to other
scripts, and which Inspector values matter. AI, perception and game-state code needs the most careful explanation,
because the rubric scores any feature I cannot explain as Missing.

## Project layout

```
Assets/_Project/   Art, Audio, Data, Prefabs, Scenes, Scripts, Editor   (see docs/GDD.md for the full tree)
docs/GDD.md        Game design document
docs/DEVLOG.md     Short dated log of what was done each session (keep it updated)
```

Scenes: `Assets/_Project/Scenes/MainMenu.unity`, `Assets/_Project/Scenes/Academy.unity`.

## Git workflow

- You may run `git add`, `git commit`, `git push` and `git pull` yourself. I review history in GitHub Desktop.
- Commit after every small working step, with a Conventional Commit message:
  `feat(ai): add guard investigate state`, `fix(player): stop sliding on slopes`, `chore: add URP volume profile`.
- Before committing, run `git status` and make sure every new or moved asset has its `.meta` file staged with it.
- Push to `origin main` after each commit unless I say otherwise.
- Never force-push, rewrite history, or run `git reset --hard`.
- Never commit `Library/`, `Temp/`, `Logs/`, `obj/`, `Build/` or `UserSettings/` (the `.gitignore` covers them).
- No single file over 50 MB. If an asset is larger, tell me before adding it.
- Do not add any `Co-Authored-By` trailer or "Generated with" line to commits.

## Unity notes

- Unity owns `.meta` files, `Library/` and package resolution. After adding packages, ask me to focus the Editor so
  it imports them, then check the Console.
- Version control settings: Asset Serialization = Force Text, Visible Meta Files (Unity 6 defaults; do not change).
- Layers: `Player`, `NPC`, `Environment`, `Interactable`, `Throwable`, `VisionBlocker`, `Ragdoll/Unconscious`.
- Target 60 FPS at 1080p on a mid-range laptop. Prefer baked lighting, occlusion culling and SRP Batcher.
