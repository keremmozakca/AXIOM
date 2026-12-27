# AXIOM: Theorem of Rebellion

A third-person stealth game made with **Unity 6.3 LTS (URP)** for the CSE 4213 Game Programming final project.

A bored physics student puts on a porcelain mask and turns the science he learned in class into tools of a silent
rebellion against the army that occupied his academy. One night, five zones, 5–10 minutes.

> Status: in development. This README is a skeleton and will be completed before submission.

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
| Objectives and notes | Tab | Select |
| Pause | Esc | Start |

## Rubric mapping

| Criterion | Points | How AXIOM meets it | Where it is shown |
| --- | --- | --- | --- |
| NPC and enemy AI | 25 | _TBD_ | _TBD_ |
| Player control and camera | 15 | _TBD_ | _TBD_ |
| Core loop and game state | 10 | _TBD_ | _TBD_ |
| Level and environment design | 10 | _TBD_ | _TBD_ |
| 3D physics and interaction | 8 | _TBD_ | _TBD_ |
| UI and HUD | 7 | _TBD_ | _TBD_ |
| Animation and visual feedback | 8 | _TBD_ | _TBD_ |
| Audio | 5 | _TBD_ | _TBD_ |
| Code architecture | 7 | _TBD_ | _TBD_ |
| Build, stability and performance | 5 | _TBD_ | _TBD_ |
| **Total** | **100** | | |

## Build

Windows 10 / 11, 64 bit, version 1.0.0. Unzip the whole folder and start `AXIOM Theorem of Rebellion.exe`; the `.exe` does not run without the files next to it.
**Play a Demo** in the main menu shows the game playing itself from the opening film to the victory screen (about 7 minutes; Enter skips a film, Esc pauses).

To build it yourself: Unity 6000.3.27f2, *File > Build Profiles > Windows > Build* (scenes `MainMenu` and `Academy`).

_TBD: download link._

## Performance

_TBD: Profiler screenshot._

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

_TBD_

### Fonts

_TBD_

### Audio

_TBD_
