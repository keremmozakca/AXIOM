// Builds the opening film (I11) for setup step 23, in front of the lecture: root "Opening" with the film camera, the sets of
// people and lamps (OpeningSetBuilder), two music sources, the PlayableDirector and its Timeline (Data/Story/Opening.playable),
// written from OpeningScript with FilmKit. PrologueDirector plays it first, then the lecture's own Timeline.
//   The camera has its own Volume (blurred background, darker corners); how strong it is belongs to the shot.
using System.Collections.Generic;
using System.Linq;
using Axiom.Story;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.EditorTools
{
    public static class OpeningBuilder
    {
        public const string TimelinePath = "Assets/_Project/Data/Story/Opening.playable";

        public static PlayableDirector Build(Transform ui)
        {
            GameObject old = GameObject.Find("Opening");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject("Opening").transform;
            ShotCamera camera = FilmKit.Camera(root, FilmKit.OpeningCamera);
            Dictionary<string, GameObject> sets = OpeningSetBuilder.Build(root);
            var music = new Dictionary<string, AudioSource>
            {
                { "March", FilmKit.Source(root, "Music_March") }, { "Violin", FilmKit.Source(root, "Music_Violin") },
            };
            OpeningUiBuilder.Screen screen = OpeningUiBuilder.Build(ui);
            PlayableDirector director = FilmKit.Director(root);
            WriteTimeline(director, camera, sets, music, screen);
            return director;
        }

        private static void WriteTimeline(PlayableDirector director, ShotCamera camera, Dictionary<string, GameObject> sets,
            Dictionary<string, AudioSource> music, OpeningUiBuilder.Screen screen)
        {
            const float end = OpeningScript.Duration;
            TimelineAsset timeline = FilmKit.NewTimeline(director, TimelinePath);
            FilmKit.Shots(director, timeline, camera, OpeningScript.Shots, end, sets);
            FilmKit.Lines(director, timeline, "Thoughts", screen.thoughts, OpeningScript.Lines.Select(l => (l.start, l.end, "", l.key)));
            FilmKit.Lines(director, timeline, "Name cards", screen.card, OpeningScript.Cards);
            FilmKit.Fade(director, timeline, "Black", screen.black, OpeningScript.Black);
            FilmKit.Fade(director, timeline, "Bars", screen.bars, (0f, end, 0f, 1.6f));
            FilmKit.Fade(director, timeline, "Title", screen.title, (OpeningScript.TitleAt, OpeningScript.TitleEnd, 0.12f, 0.3f));

            foreach (var parts in OpeningScript.Music.GroupBy(m => m.source))
            {
                FilmMusicTrack track = FilmKit.MusicTrack(director, timeline, parts.Key, music[parts.Key]);
                bool march = parts.Key == "March";
                AudioClip piece = FilmKit.Piece(march ? "KevinMacLeod_EvilMarch.mp3" : "peastman_Lament.ogg");
                foreach (var (_, start, stop, from, fadeIn, fadeOut) in parts) // the voice stays more than 10 dB in front (Check Opening)
                    FilmKit.Music(track, piece, (start, stop, from, fadeIn, fadeOut), march ? 0.8f : 0.95f, march ? 0.06f : 0.08f, 600f, OpeningScript.Lines);
            }
            EditorUtility.SetDirty(timeline);
            AssetDatabase.SaveAssets();
        }
    }
}
