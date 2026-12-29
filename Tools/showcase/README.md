# The feature showcase

A video that shows every criterion of the rubric for about 30 seconds. The game is filmed by an Editor tool; panel, captions, cut and sound are scripts. No code of the game is changed for it.

1. Unity: `AXIOM > Art > Record Showcase Scenes`. It opens the main menu, starts and ends Play mode itself. `scenes.txt` says which scenes are filmed. Pictures, sound and data go to `Screenshots/Showcase/`.
   Do not click into the game meanwhile. Options, volumes, language and the saved game are put back at the end.
2. `python check.py` tells which clips are missing or too short.
3. `python mix.py <work> <work>/mix.wav` puts the sound together (-16 LUFS). `<work>` needs the decoded music of [the trailer](../trailer/README.md), step 2.
4. `python render.py <work>/out 0 99999` draws the finished pictures. Several at once: give each its own range of frames.
5. `blender -b --factory-startup --python ../trailer/encode.py -- <work>/out <work>/mix.wav <film.mp4>`
6. `python document.py` writes `docs/SHOWCASE.md` and `youtube.txt`.

| File | What it does |
| --- | --- |
| `timeline.py` | The cut: chapters, clips, seconds, sentences, panels |
| `render.py`, `panel.py`, `cards.py` | The picture: layout, the column at the right, drawn cards |
| `qr.py` | Makes the QR codes of the end card and reads them back |
| `sheet.py` | A contact sheet of clips |
| `Assets/_Project/Editor/Showcase/` | The recorder: gamepad, scenes, drawn senses, data for the panel |

**Other QR codes:** put them as `qr_trailer.png`, `qr_trailer_de.png` and `qr_gameplay.png` into this folder (or change `TRAILER` and `GAMEPLAY` in `timeline.py`), draw only the end card again
(`python timeline.py` prints when it begins; 30 frames are one second) and repeat step 5.
