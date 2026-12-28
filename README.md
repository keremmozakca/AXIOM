# AXIOM: Theorem of Rebellion

A third-person stealth game made with **Unity 6.3 LTS (URP)** for the CSE 4213 Game Programming final project.

A bored physics student puts on a porcelain mask and turns the science he learned in class into tools of a silent
rebellion against the army that occupied his academy. One night, five zones, 5–10 minutes.

**[Watch the trailer on YouTube](https://youtu.be/fFDNIXe8-wo)** (1:28) · **[Trailer auf Deutsch](https://youtu.be/-V2z8fB-CTk)** (1:33)

[![Trailer of AXIOM](docs/images/trailer.jpg)](https://youtu.be/fFDNIXe8-wo)

![Main menu](docs/images/main_menu.jpg)

| Courtyard | Grand corridor | Capacitor hall |
| --- | --- | --- |
| ![Courtyard](docs/images/courtyard.jpg) | ![Grand corridor](docs/images/grand_corridor.jpg) | ![Capacitor hall](docs/images/capacitor_hall.jpg) |

**Win:** put on the mask, cross the Academy, sabotage the capacitor, read the manifesto from the Clock Tower and escape over the roof.
**Lose:** the guards shoot or beat you down; you go on from the last checkpoint.

Texts and voices in English and German, three difficulty levels, keyboard and mouse or gamepad.

## Track

**3D track** (100 points).

## Controls

| Action | Keyboard + mouse | Gamepad |
| --- | --- | --- |
| Move | WASD | Left stick |
| Camera | Mouse | Right stick |
| Sprint | Left Shift (hold) | Left stick press |
| Crouch | C / Left Ctrl | B / Circle |
| Jump | Space | A / Cross |
| Interact, takedown, drag a body | E (hold) | Y / Triangle (hold) |
| Aim | Right mouse (hold) | LT |
| Use / throw gadget | Left mouse | RT |
| Select gadget | 1–3 / mouse wheel | D-pad left / right |
| Mesmer Lens | Q | RB |
| Pause | Esc | Start |

## Rubric mapping

| Criterion | Points | How AXIOM meets it | Where it is shown |
| --- | --- | --- | --- |
| NPC and enemy AI | 25 | 15 guards (11 states) and 15 civilians (8 states: students, professors, a janitor), all `NavMeshAgent`s with one class per state. Sight is a formula (angle, distance, light, motion and three line-of-sight rays), hearing uses the length of the NavMesh path. Guards warn each other by radio, share out noises, find knocked-out colleagues; civilians run, hide, cower or report. `StuckDetector` as a safety net. All values in `GuardProfile` / `CivilianProfile` | `Scripts/AI`. Library: throw a resonator, two guards come; let a student see the mask; run from a chase and watch the search |
| Player control and camera | 15 | `CharacterController`, new Input System: walk, sprint, crouch, jump, 45 degree slope limit, no sticking on stairs. Cinemachine 3 third-person camera with collision, sensitivity and inverted Y in the settings | `PlayerMotor`, `PlayerCameraLook`. East corridor with the back to the wall; stairs of the Library |
| Core loop and game state | 10 | Main menu, pause, game over, restart from checkpoint, victory with time, alarms and a title (Ghost, Strategist, Brute). 19 objectives, 7 checkpoints, a saved game for Continue | `GameStateManager`, `ObjectiveManager`, `CheckpointManager`. Get caught, restart, finish |
| Level and environment design | 10 | Five zones (Amphitheatre, Courtyard, Library, Laboratory, Clock Tower) and the main block, built from a modular Gothic kit in edit mode; one baked NavMesh, occlusion culling. Warm light is dangerous, dark is safe: 52 light zones feed the guards' sight | Walk from the Courtyard to the tower roof |
| 3D physics and interaction | 8 | Resonators are thrown Rigidbodies with a preview of the arc; the Volta trap is a trigger. Levers, notes, pickups, a fuse box that blacks out the Laboratory, a panel door, the capacitor. Knocked-out guards can be dragged and hidden | `Scripts/Gadgets`, `Scripts/World`. Throw a resonator, cut the power, hide a body |
| UI and HUD | 7 | The HUD changes on events, never by polling. World-space suspicion marks over the heads, prompts, gadget wheel, objective text; menus work with a gamepad; key icons follow the device in use | `Scripts/UI`. The mark over a guard fills from white to yellow to red |
| Animation and visual feedback | 8 | Humanoid characters with blend trees for standing and crouching; the speed comes from the real movement. Throw, takedown, stun, cower and drag; pooled particles, Volta arc, camera shake, restrained post-processing; opening and closing film with Timeline | Takedown, Volta trap, both films |
| Audio | 5 | Three music layers (calm, tense, alarm) that cross-fade with the alert level; 3D footsteps, guard calls and ambience; spoken lines; mixer with four volume sliders | `MusicLayerController`. Start a chase, then calm down; change the sliders in Settings |
| Code architecture | 7 | Small components, tunable values in ScriptableObjects, event channels, eight interfaces (`IInteractable`, `IDamageable`, `IStunnable`, `ICommandable`, `INoiseListener`, ...). Everything stands in the scene in edit mode; temporary objects come from pre-placed pools | `Scripts/Core`; one state class next to its profile asset |
| Build, stability and performance | 5 | Windows build 1.0.0; the demo ran in it from the main menu to the victory screen without an error. Occlusion culling, SRP Batcher, a Low quality level | [Build](#build), [Performance](#performance) |
| **Total** | **100** | | |

## Build

Windows 10 / 11, 64 bit, version 1.0.0. Unzip the whole folder and start `AXIOM Theorem of Rebellion.exe`; the `.exe` does not run without the files next to it.
**Play a Demo** in the main menu shows the game playing itself from the opening film to the victory screen (about 7 minutes; Enter skips a film, Esc pauses).

To build it yourself: Unity 6000.3.27f2, *File > Build Profiles > Windows > Build* (scenes `MainMenu` and `Academy`).

**Download:** [AXIOM 1.0.0 for Windows (zip, 159 MB)](https://github.com/keremmozakca/AXIOM/releases/download/v1.0.0/AXIOM.-.Theorem.of.Rebellion.zip)
from the [release page](https://github.com/keremmozakca/AXIOM/releases/tag/v1.0.0). While the repository is private, the links work only for GitHub accounts with access to it.

## Performance

Target: 60 FPS (16.7 ms per frame) at 1920 x 1080 on a mid-range laptop. Measured in the Unity Editor on the development laptop
(Intel Core i5-12450H, NVIDIA GeForce GTX 1650, 8 GB RAM), quality High, with `AXIOM > Debug > Measure Frame Rate`:

| Place | CPU main thread | GPU |
| --- | --- | --- |
| Courtyard | 6.9 ms | 6.5 ms |
| Amphitheatre | 7.4 ms | 5.8 ms |

These are the times that a frame needs. The Editor itself showed 38 to 41 FPS there, because it has work of its own; the frame rate of the build has not been measured yet.

![Unity Profiler, CPU Usage, Timeline](docs/images/profiler.png)

The Unity Profiler in Play mode in the Editor. In the selected frame the game itself (`PlayerLoop`) takes 7.1 ms, most of it physics.
The rest of the frame is `EditorLoop` (76 ms), the work of the Editor and the open Profiler window. It is why the CPU bar is red, and it does not exist in the build.

## Credits

### Third-party assets

| Asset | Author | License | Used for |
| --- | --- | --- | --- |
| [Universal Base Characters](https://quaternius.itch.io/universal-base-characters) | Quaternius | CC0 1.0 | Male and female base bodies, hair |
| [Universal Animation Library](https://quaternius.itch.io/universal-animation-library) 1 and 2 | Quaternius | CC0 1.0 | Locomotion, crouch, jump and action clips |
| [Kloppenheim 02 (Pure Sky)](https://polyhaven.com/a/kloppenheim_02_puresky) HDRI | Poly Haven | CC0 1.0 | Night skybox and reflections |
| [Impact Sounds](https://kenney.nl/assets/impact-sounds) | Kenney | CC0 1.0 | Footsteps, landing, resonator bell, takedown, hits, glass, gate clang |
| [RPG Audio](https://kenney.nl/assets/rpg-audio) | Kenney | CC0 1.0 | Guard footsteps, gate winch latch, gate creaks |
| Pistol shot (`Tools/synth_pistol.py`) | This project | Own work | Guard pistol |
| "Long Note One", "Gloom Horizon", "Evil March" ([incompetech.com](https://incompetech.com)) | Kevin MacLeod | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Music layers: calm, tense, alarm; the march of the opening film |
| ["Lament"](https://opengameart.org/content/lament) | peastman | [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) | Main menu violin motif, Lenz in the opening film, closing film |
| [Pocket TTS](https://huggingface.co/kyutai/pocket-tts), ready voices "stuart_bell" and "peter_yearsley" (LibriVox readers, CC0), English and German model | Kyutai | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Synthetic voices of Lenz and Kessler (generated locally) |
| [Kokoro-82M](https://huggingface.co/hexgrad/Kokoro-82M), voices "bm_fable" and "bf_isabella" | hexgrad | Apache 2.0 | Synthetic voices of Lucian and Clara (generated locally) |
| [Piper TTS](https://github.com/rhasspy/piper) voice [en_GB-vctk-medium](https://huggingface.co/rhasspy/piper-voices) (VCTK corpus, speakers p226, p232, p254, p270, p286) | Rhasspy / CSTR, University of Edinburgh | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Synthetic voices of the guards, the officer, Hale and Marsh (generated locally) |
| Piper voice [de_DE-thorsten-medium](https://huggingface.co/rhasspy/piper-voices) ([Thorsten-Voice](https://github.com/thorstenMueller/Thorsten-Voice)) and [de_DE-kerstin-medium](https://huggingface.co/rhasspy/piper-voices) | Thorsten Müller; Kerstin dataset, Open Home Foundation | CC0 1.0 | Synthetic German voices of Lucian and Clara |
| Piper voice [de_DE-mls-medium](https://huggingface.co/rhasspy/piper-voices) ([Multilingual LibriSpeech](https://openslr.org/94/), speakers 7, 20, 81, 95, 112) | Pratap et al. | [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/) | Synthetic German voices of the guards, the officer, Hale and Marsh |
| [Cinzel](https://fonts.google.com/specimen/Cinzel) | Natanael Gama | [SIL OFL 1.1](https://openfontlicense.org) | Titles, buttons, HUD captions |
| [EB Garamond](https://fonts.google.com/specimen/EB+Garamond) | Georg Duffner, Octavio Pardo | SIL OFL 1.1 | Body text |
| [UnifrakturMaguntia](https://fonts.google.com/specimen/UnifrakturMaguntia) | j. 'mach' wust | SIL OFL 1.1 | Name of the newspaper |
| [La Belle Aurore](https://fonts.google.com/specimen/La+Belle+Aurore) | Kimberly Geswein | SIL OFL 1.1 | Chalk on the blackboard |
| [Special Elite](https://fonts.google.com/specimen/Special+Elite) | Astigmatic | Apache 2.0 | Red stamp on the last page |
| [Input Prompts](https://opengameart.org/content/input-prompts) | Kenney | CC0 1.0 | Key and gamepad icons |
| [Parchment textures](https://opengameart.org/content/parchement-textures) | vwolfdog | CC0 1.0 | Menu paper |
| Art Nouveau frames [1](https://commons.wikimedia.org/wiki/File:Art_Nouveau_frame.svg), [2](https://commons.wikimedia.org/wiki/File:Art_Nouveau_floral_frame_02.svg), [3](https://commons.wikimedia.org/wiki/File:Art_Nouveau_floral_frame,_Ser%C3%B5es,_1901,_02.svg) | Wikimedia Commons | Public domain | Ornaments of the menus |
| Brass UI parts, seal, emblem, gadget icons (`Tools/blender/render_ui_kit.py`) | This project | Own work | Menus and HUD |
| Icon of the game (`Tools/make_app_icon.py`; the portrait is a Blender render of the game's AXIOM model) | This project; head: Quaternius | Own work; CC0 | The .exe file |
| Main menu picture (four layers, rendered from the game's own level by `AXIOM/Art/Render Main Menu Backdrop`) | This project | Own work | Main menu |
| Dragging and canvas sounds (`Tools/Audio/synth_drag.py`) | This project | Own work | Pulling a knocked-out guard, covering him |
| Radio noise (`Tools/Audio/synth_radio.py`) | This project | Own work | The radio in the closing film |
| Ambient loops (`Tools/Audio/synth_ambience.py`) | This project | Own work | Wind, room tone, Tesla hum, clock tick, crickets, the far city |
| Medieval Blocks 02, Plastered Stone Wall, Worn Planks, Herringbone Parquet, Marble 01, Cobblestone Floor 08, Roof Slates 02, Red Brick 03 ([polyhaven.com](https://polyhaven.com/textures)) | Poly Haven | CC0 1.0 | Architecture kit surfaces (colour-graded, mask maps repacked for URP) |
| Ground037, Bark012 ([ambientcg.com](https://ambientcg.com)) | ambientCG (Lennart Demes) | CC0 1.0 | Forest floor and tree bark |
| Blackboard drawings, Concordat and Academy flags (`Tools/make_board_and_flags.py`), flag shader (`Art/Shaders/AxiomFlag.shader`) | This project (scripts written with Claude Code) | Own work | Lecture hall, Courtyard |
| Architecture kit, interior props, trees, city, character clothes and guard weapons (`Tools/blender/*.py`); portrait / map / carpet atlas and leaf cards (`Tools/make_interior_atlas.py`, `Tools/make_foliage_textures.py`) | This project (scripts written with Claude Code) | Own work | Academy buildings, furniture, lamps, paintings |

### AI tools

| Tool | Used for |
| --- | --- |
| [Claude Code](https://claude.com/claude-code) (Anthropic) | Wrote the C# scripts, the Editor tools, the Python and Blender scripts, the texts and most of the documentation, under the direction of the student. The sessions are recorded in [docs/DEVLOG.md](docs/DEVLOG.md) |
| [MCP for Blender](https://github.com/ahujasid/blender-mcp) | Let Claude Code run its scripts in Blender (models, clothes, UI parts, icon) |
| Pocket TTS, Kokoro-82M, Piper | All spoken lines are **synthetic voices**, generated on the development computer. No voice imitates a real person on purpose; the ready-made voices come from the open data sets listed above |

No AI image generator and no AI music generator was used: pictures and textures are drawn by the scripts in `Tools/`, rendered from the project's own models, or come from the sources above.

### Fonts

Cinzel, EB Garamond, UnifrakturMaguntia, La Belle Aurore (SIL OFL 1.1) and Special Elite (Apache 2.0). The licence texts are in `Assets/_Project/Art/UI/Fonts/Licenses`.

### Audio

"Long Note One", "Gloom Horizon", "Evil March": Kevin MacLeod (incompetech.com), licensed under Creative Commons: By Attribution 4.0,
https://creativecommons.org/licenses/by/4.0/

"Lament": peastman (opengameart.org), licensed under Creative Commons: By Attribution 3.0, https://creativecommons.org/licenses/by/3.0/

Sound effects: Kenney (CC0) and the project's own synthesised sounds. The music files are unchanged; the game fades and mixes them while it runs.
