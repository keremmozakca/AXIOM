# The trailer

Everything in the picture is the real game, filmed in Play mode by an Editor tool; the cut, the titles and the sound are scripts.

1. Unity, `Academy` open: `AXIOM > Art > Record Trailer Scenes`. The cameras and the list of scenes are in `cameras.txt`. Pictures: `Screenshots/Trailer/`.
2. `blender -b --factory-startup --python decode.py -- <work>` turns the sounds and the music of the project into arrays.
3. `python mix.py <work> <work>/mix.wav` mixes music, voices and effects (-14 LUFS). It prints how far each voice stands above the rest.
4. `python render.py <work> <work>/out 0 2644` draws the finished pictures (black bars, colours, titles). The cut itself is `cut.py`.
5. `blender -b --factory-startup --python encode.py -- <work>/out <work>/mix.wav <film.mp4>` makes the film (H.264, AAC).
6. `python subtitles.py <work> <folder>` writes the English and Turkish subtitles.

`<work>` is an empty folder with an absolute path. `youtube.txt`: title, description and credits for YouTube.

**The German film:** set `TRAILER_LANG=DE` before steps 3, 4 and 6 (PowerShell: `$env:TRAILER_LANG='DE'`) and draw 2784 pictures instead of 2644. The German sentences are longer,
so the part before the march is 4.7 s longer; everything after it is the same cut. `youtube_de.txt` is its text for YouTube.
