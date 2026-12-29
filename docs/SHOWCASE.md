# Feature showcase: timeline

The video goes through the rubric, about 30 seconds for each criterion. Length: **8:08**. Everything in it is the real game, filmed in Play mode by `AXIOM > Art > Record Showcase Scenes`;
a virtual Xbox controller plays, and the guards decide for themselves. How it is made: [Tools/showcase/README.md](../Tools/showcase/README.md).

**The picture:** the game stands at the left. At the right: the controller with what is pressed in this moment, the state machine and the sight formula of the guard, events in the code. Below: the chapter, its points, one short sentence and the progress of the video.

**The senses:** white to red cone = sight and suspicion, blue = side vision, orange = close range, green ray = the guard can see this part of the body, red ray = a wall blocks it, light blue rings = noise, pink rings = radio call, dashed line = way on the NavMesh.

| Time | Chapter | Points |
| --- | --- | --- |
| 0:00 | Title and contents |  |
| 0:13 | 1. Opening film |  |
| 0:40 | 2. The last lecture |  |
| 1:15 | 3. Player and camera | 15 points |
| 1:35 | 4. NPC and enemy AI: sight | 25 points, part 1 of 3 |
| 2:07 | 5. NPC and enemy AI: teamwork | 25 points, part 2 of 3 |
| 2:39 | 6. Civilians and the Mesmer Lens | 25 points, part 3 of 3 |
| 3:19 | 7. Core loop and game state | 10 points |
| 3:45 | 8. Level and environment | 10 points |
| 4:17 | 9. Physics and interaction | 8 points |
| 4:49 | 10. User interface and controls | 7 points |
| 5:17 | 11. Two languages |  |
| 5:55 | 12. Animation and feedback | 8 points |
| 6:21 | 13. Audio | 5 points |
| 6:40 | 14. Code architecture | 7 points |
| 7:02 | 15. Build and performance | 5 points |
| 7:18 | 16. Closing film |  |
| 7:56 | End card: both trailers and the full gameplay as QR codes |  |

## 1. Opening film (0:13 to 0:40)

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 0:13 | 7.7 | `film.opening` (game) | An occupied city. The film is played by the game itself: its own models, lights and voices. |
| 0:20 | 6.5 | `film.opening` (game) | Colonel Kessler and HELIOS, the weapon that burns a city with sunlight. |
| 0:27 | 13.4 | `film.opening` (game) | Lucian tells it like a proof: first the facts, then the conclusion. |

## 2. The last lecture (0:40 to 1:15)

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 0:40 | 16.2 | `film.lecture` (game) | Professor Lenz teaches optics and resonance. The class listens. |
| 0:56 | 13.4 | `film.lecture` (game) | Colonel Kessler breaks into the lesson and takes Lenz away. |
| 1:10 | 4.9 | `film.lecture` (game) | In secret, Lenz leaves a lens and a note in Lucian’s book. |

## 3. Player and camera (1:15 to 1:35) · 15 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 1:15 | 7.8 | `move.corridor` (game) | Walk, run, jump and crouch with a CharacterController. The left stick sets the speed; crouching makes him slower, darker and quieter. |
| 1:22 | 4.9 | `move.stairs` (game) | Stairs and slopes up to 45 degrees: he neither slides nor sticks. |
| 1:27 | 7.4 | `move.camera` (player view, outside view in the corner) | Back to the wall: the Cinemachine camera comes closer instead of going through the stone. |

## 4. NPC and enemy AI: sight (1:35 to 2:07) · 25 points, part 1 of 3

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 1:35 | 8.5 | `machine` (drawing) | A guard is a state machine with one class per state. What he sees and hears moves him from one state to the next. |
| 1:43 | 9.0 | `ai.sight` (outside view, player view in the corner) | Three rays look for head, chest and feet. Angle, light, movement and distance decide how fast the suspicion grows. |
| 1:52 | 4.3 | `ai.sight` (outside view, player view in the corner) | Behind the corner the wall stops the rays. The guard walks to the place where he saw him last. |
| 1:57 | 5.4 | `ai.dark` (game) | Darkness helps: 52 light boxes tell the guards how bright a place is. Crouched in the dark he is not seen a few metres away. |
| 2:02 | 4.6 | `ai.lit` (game) | The same guard, the same hall, in the light of the desk lamp: the suspicion rises at once. |

## 5. NPC and enemy AI: teamwork (2:07 to 2:39) · 25 points, part 2 of 3

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 2:07 | 11.6 | `ai.hearing` (outside view, player view in the corner) | Hearing: a noise travels along the NavMesh, not through walls. The guards inside the ring walk over and look. |
| 2:18 | 7.8 | `ai.chase` (outside view, player view in the corner) | He is seen: the guard calls the others by radio, runs, shoots, and strikes with the baton when he is close. |
| 2:26 | 8.0 | `ai.search` (game) | Out of sight: they share out the area, and each one searches other places near the last position. |
| 2:34 | 5.4 | `ai.body` (game) | A guard finds a knocked-out colleague and raises the alarm. So bodies are better hidden. |

## 6. Civilians and the Mesmer Lens (2:39 to 3:19) · 25 points, part 3 of 3

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 2:39 | 7.2 | `civ.student` (game) | A student sees the mask: he freezes, runs and hides. |
| 2:47 | 6.2 | `civ.janitor` (game) | The janitor runs to the nearest guard and tells him where AXIOM was. |
| 2:53 | 6.0 | `civ.professors` (game) | The professors take cover behind the table while the officer draws his pistol. |
| 2:59 | 4.4 | `mes.sleep` (game) | The Mesmer Lens needs eye contact and gives one order, once per person. Forget and sleep. |
| 3:03 | 4.4 | `mes.search` (game) | Search there: the guard walks to the place AXIOM looks at. |
| 3:08 | 4.2 | `mes.forget` (game) | Forget: a frightened student goes back to his work. |
| 3:12 | 3.4 | `mes.door` (game) | Open the door: the archivist unlocks the archive for AXIOM. |
| 3:15 | 3.6 | `mes.door_opens` (game) | Open the door: the archivist unlocks the archive for AXIOM. |

## 7. Core loop and game state (3:19 to 3:45) · 10 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 3:19 | 4.2 | `menu.difficulty` (game) | Start, difficulty, 19 objectives, 7 checkpoints, game over, victory: one run lasts 5 to 10 minutes. |
| 3:23 | 1.7 | `film.lecture` (game) | An objective leads to the next one. The first: take the lens out of the book. |
| 3:25 | 2.2 | `loop.lens` (game) | An objective leads to the next one. The first: take the lens out of the book. |
| 3:27 | 5.6 | `loop.mask` (game) | Lucian puts on the mask. From now on the guards are looking for AXIOM. |
| 3:32 | 7.6 | `loop.death` (game) | Shot down: game over. Last Checkpoint starts again at the last safe place with the objectives of that moment. |
| 3:40 | 4.8 | `loop.pause` (game) | Pause stops the game time; the menu works with the gamepad. |

## 8. Level and environment (3:45 to 4:17) · 10 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 3:45 | 3.4 | `level.amphitheatre` (game) | Five zones and a main block, built in edit mode from a Gothic kit of our own. First the Amphitheatre. |
| 3:48 | 3.2 | `level.corridor` (game) | The Grand Corridor of the main block. |
| 3:51 | 3.4 | `level.courtyard` (game) | The Courtyard with its tower guard and searchlights. |
| 3:55 | 3.2 | `level.library` (game) | The Great Library: shelves, galleries and very little light. |
| 3:58 | 3.2 | `level.laboratory` (game) | The Laboratory. |
| 4:01 | 3.2 | `level.capacitor` (game) | The hall of the great capacitor. |
| 4:04 | 3.2 | `level.tower` (game) | The Clock Tower and its roof, the way out. |
| 4:08 | 5.4 | `level.navmesh` (game) | One baked NavMesh: where people can walk. The guards’ rounds are waypoints in the scene. |
| 4:13 | 4.4 | `level.light` (game) | Light boxes make light part of the play: warm is dangerous, blue is safe. |

## 9. Physics and interaction (4:17 to 4:49) · 8 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 4:17 | 4.6 | `phy.throw` (player view, outside view in the corner) | The Acoustic Resonator is a thrown Rigidbody. The arc and the ring show where it lands and how far it is heard. |
| 4:22 | 2.4 | `phy.volta_set` (game) | The Volta trap is placed on the floor. |
| 4:24 | 3.8 | `phy.volta_hit` (game) | The trigger of the trap stuns the first guard who steps in: seven seconds without eyes and ears. |
| 4:28 | 2.1 | `phy.winch` (game) | A winch opens the gate of the Library. |
| 4:30 | 2.6 | `phy.gate` (game) | A winch opens the gate of the Library. |
| 4:33 | 3.6 | `phy.note` (game) | Three notes by Professor Lenz explain HELIOS, the lock and the capacitor. |
| 4:37 | 2.9 | `phy.fuse` (outside view, player view in the corner) | The fuse box puts out the lights: a magnetic lock needs power. |
| 4:39 | 3.4 | `phy.panel` (game) | Without power the door to the capacitor opens. |
| 4:43 | 6.6 | `phy.overload` (game) | The capacitor is overloaded: HELIOS is finished. |

## 10. User interface and controls (4:49 to 5:17) · 7 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 4:49 | 10.8 | `menu.main` (game) | Main menu and settings: volumes, look speed, inverted Y, quality, difficulty and language, all with keyboard, mouse or gamepad. |
| 5:00 | 5.4 | `menu.controls` (game) | The Controls page: keyboard and mouse on the left, Xbox controller on the right. |
| 5:06 | 7.2 | `ui.glyphs` (game) | The key pictures follow the hands: keyboard keys after a key press, Xbox buttons after a button press. |
| 5:13 | 4.6 | `menu.credits` (game) | Credits: every font, sound, texture and voice with its author and licence. |

## 11. Two languages (5:17 to 5:55)

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 5:17 | 7.6 | `lang.switch` (game) | One button in the settings changes the whole game from English to German while it runs. |
| 5:25 | 3.2 | `lang.settings` (English and German, wipe) | Every page exists in both languages: settings, |
| 5:28 | 3.2 | `lang.controls` (English and German, wipe) | controls, |
| 5:31 | 3.0 | `lang.credits` (English and German, wipe) | credits, |
| 5:34 | 3.4 | `lang.hud` (English and German, wipe) | the HUD with objectives and hints, |
| 5:38 | 3.2 | `lang.note` (English and German, wipe) | the notes, |
| 5:41 | 3.0 | `lang.pause` (English and German, wipe) | the pause menu, |
| 5:44 | 3.2 | `lang.newspaper` (English and German, wipe) | and the newspaper at the end. |
| 5:47 | 7.8 | `film.lecture_de` (game) | The speakers have German voices as well. |

## 12. Animation and feedback (5:55 to 6:21) · 8 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 5:55 | 4.2 | `anim.takedown` (outside view, player view in the corner) | Takedown from behind: both bodies move together, down to the floor. |
| 5:59 | 4.0 | `mes.sleep` (game) | Every state has its own movement: a guard falls asleep, |
| 6:03 | 4.8 | `civ.professors` (game) | professors duck and cover their heads, an officer draws his pistol. |
| 6:08 | 2.6 | `phy.volta_hit` (game) | The Volta trap: arc, light, particles and a body that falls. |
| 6:11 | 4.2 | `phy.overload` (game) | The capacitor blows up: flash, sparks, camera shake, and the lights go out. |
| 6:15 | 5.9 | `anim.drag` (outside view, player view in the corner) | He drags the body backwards and hides it under a canvas sheet. |

## 13. Audio (6:21 to 6:40) · 5 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 6:21 | 12.0 | `aud.layers` (game) | Three music layers follow the alert level: calm, search, alarm. Listen to them cross-fade. |
| 6:33 | 7.0 | `aud.sliders` (game) | Four volume sliders work on the Audio Mixer. Steps, calls and machines are 3D sounds. |

## 14. Code architecture (6:40 to 7:02) · 7 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 6:40 | 8.0 | `channels` (drawing) | Small components that do not know each other. They talk through ScriptableObject event channels and interfaces. |
| 6:48 | 5.0 | `ai.chase` (player view, outside view in the corner) | The same chase, seen from the code: every line is an event that another system listens to. |
| 6:53 | 9.6 | `arch.tweak` (game) | Balance without code: change Vision Angle and Vision Range in a GuardProfile, and the guard sees differently at once. |

## 15. Build and performance (7:02 to 7:18) · 5 points

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 7:02 | 2.9 | `demo.button` (game) | The Windows build has a button for the hurried visitor: Play a Demo. |
| 7:05 | 3.8 | `demo.play` (game) | The game plays itself, with the same inputs a player has. |
| 7:09 | 3.0 | `demo.play` (game) | The game plays itself, with the same inputs a player has. |
| 7:12 | 6.5 | `perf` (drawing) | Occlusion culling, the SRP Batcher and pools of objects keep the work for a frame below 16.7 ms. |

## 16. Closing film (7:18 to 7:56)

| Time | Seconds | What is seen | Text below |
| --- | --- | --- | --- |
| 7:18 | 24.0 | `film.closing` (game) | The manifesto sounds from a radio, over the whole city. The night ends on the roof. |
| 7:42 | 9.0 | `film.closing` (game) | The manifesto sounds from a radio, over the whole city. The night ends on the roof. |
| 7:51 | 5.0 | `film.closing` (game) | The morning paper: the result of the run. |
