// Builds the opening film (I11) for setup step 23, in front of the lecture: root "Opening" with the film camera, the sets of
// people and lamps (OpeningSetBuilder), two music sources, the PlayableDirector and its Timeline (Data/Story/Opening.playable),
// written from OpeningScript. PrologueDirector plays it first, then the lecture's own Timeline.
//   The camera has its own Volume (blurred background, darker corners); how strong it is belongs to the shot.
//   The brain cuts to and from this camera (Data/Story/OpeningBlends): without that it would fly 2 s through the walls.
using System.Collections.Generic;
using System.Linq;
using Axiom.Story;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;

namespace Axiom.EditorTools
{
    public static class OpeningBuilder
    {
        public const string TimelinePath = "Assets/_Project/Data/Story/Opening.playable";
        private const string LookPath = "Assets/_Project/Data/Story/OpeningLook.asset", BlendsPath = "Assets/_Project/Data/Story/OpeningBlends.asset";
        private const string CameraName = "Cam_Opening", MusicFolder = "Assets/_Project/Audio/Music/";

        public static PlayableDirector Build(Transform ui)
        {
            GameObject old = GameObject.Find("Opening");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = new GameObject("Opening").transform;
            ShotCamera camera = FilmCamera(root);
            CutsWithoutBlend();
            Dictionary<string, GameObject> sets = OpeningSetBuilder.Build(root);
            var music = new Dictionary<string, AudioSource>
            {
                { "March", Source(root, "Music_March") }, { "Violin", Source(root, "Music_Violin") },
            };
            OpeningUiBuilder.Screen screen = OpeningUiBuilder.Build(ui);

            var director = new GameObject("Director").AddComponent<PlayableDirector>();
            director.transform.SetParent(root, false);
            director.playOnAwake = false;
            director.extrapolationMode = DirectorWrapMode.None;
            WriteTimeline(director, camera, sets, music, screen);
            return director;
        }

        private static void WriteTimeline(PlayableDirector director, ShotCamera camera, Dictionary<string, GameObject> sets,
            Dictionary<string, AudioSource> music, OpeningUiBuilder.Screen screen)
        {
            AssetDatabase.DeleteAsset(TimelinePath);
            var timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, TimelinePath);
            director.playableAsset = timeline;

            const float end = OpeningScript.Duration;
            PrologueTimelineBuilder.Show(director, timeline, "Camera on", camera.gameObject, ActivationTrack.PostPlaybackState.Inactive, (0f, end));
            var shots = timeline.CreateTrack<CameraShotTrack>(null, "Shots");
            director.SetGenericBinding(shots, camera);
            for (int i = 0; i < OpeningScript.Shots.Length; i++)
            {
                OpeningScript.Shot shot = OpeningScript.Shots[i];
                float length = (i + 1 < OpeningScript.Shots.Length ? OpeningScript.Shots[i + 1].Start : end) - shot.Start;
                TimelineClip clip = Clip<CameraShotClip>(shots, shot.Start, length, $"{i + 1} {(shot.Set == "" ? "Place" : shot.Set)}");
                ((CameraShotClip)clip.asset).shot = shot.Camera;
                EditorUtility.SetDirty(clip.asset);
                if (shot.Set != "")
                    PrologueTimelineBuilder.Show(director, timeline, "Set " + shot.Set, sets[shot.Set], ActivationTrack.PostPlaybackState.Inactive, (shot.Start, length));
            }

            var thoughts = timeline.CreateTrack<DialogueTrack>(null, "Thoughts");
            director.SetGenericBinding(thoughts, screen.thoughts);
            foreach ((float start, float stop, string key) in OpeningScript.Lines) PrologueTimelineBuilder.Line(thoughts, start, stop, "", key);
            var cards = timeline.CreateTrack<DialogueTrack>(null, "Name cards");
            director.SetGenericBinding(cards, screen.card);
            foreach ((float start, float stop, string name, string role) in OpeningScript.Cards) PrologueTimelineBuilder.Line(cards, start, stop, name, role);

            Fade(director, timeline, "Black", screen.black, OpeningScript.Black);
            Fade(director, timeline, "Bars", screen.bars, (0f, end, 0f, 1.6f));
            Fade(director, timeline, "Title", screen.title, (OpeningScript.TitleAt, OpeningScript.TitleEnd, 0.12f, 0.3f));

            foreach (var part in OpeningScript.Music.GroupBy(m => m.source))
            {
                var track = timeline.CreateTrack<FilmMusicTrack>(null, part.Key);
                director.SetGenericBinding(track, music[part.Key]);
                bool march = part.Key == "March";
                var piece = AssetDatabase.LoadAssetAtPath<AudioClip>(MusicFolder + (march ? "KevinMacLeod_EvilMarch.mp3" : "peastman_Lament.ogg"));
                foreach (var (_, start, stop, from, fadeIn, fadeOut) in part)
                {
                    TimelineClip clip = Clip<FilmMusicClip>(track, start, stop - start, part.Key);
                    var asset = (FilmMusicClip)clip.asset;
                    asset.music = piece;
                    asset.from = from;
                    asset.volume = march ? 0.8f : 0.95f;
                    asset.volumeUnderSpeech = march ? 0.06f : 0.08f; // the voice stays more than 10 dB in front (Check Opening)
                    asset.spoken = OpeningScript.Lines.Select(line => Spoken(line.key, line.start, line.end) - Vector2.one * start).ToArray();
                    EditorUtility.SetDirty(asset);
                    clip.easeInDuration = fadeIn;
                    clip.easeOutDuration = fadeOut;
                }
            }
            EditorUtility.SetDirty(timeline);
            AssetDatabase.SaveAssets();
        }

        // From the first to the last word of a line; without a recording, as long as it is shown.
        private static Vector2 Spoken(string key, float start, float end)
        {
            float spoken = StoryVoiceBuilder.Longest(key);
            return new Vector2(start, spoken > 0f ? start + spoken : end);
        }

        private static TimelineClip Clip<T>(TrackAsset track, float start, float length, string name) where T : ScriptableObject, IPlayableAsset
        {
            TimelineClip clip = track.CreateClip<T>();
            clip.start = start;
            clip.duration = length;
            clip.displayName = name;
            return clip;
        }

        private static void Fade(PlayableDirector director, TimelineAsset timeline, string name, CanvasGroup group,
            params (float start, float end, float close, float open)[] spans)
        {
            var track = timeline.CreateTrack<FadeTrack>(null, name);
            director.SetGenericBinding(track, group);
            foreach ((float start, float end, float close, float open) in spans)
            {
                TimelineClip clip = Clip<FadeClip>(track, start, end - start, name);
                clip.easeInDuration = close;
                clip.easeOutDuration = open;
            }
        }

        private static ShotCamera FilmCamera(Transform root)
        {
            var go = new GameObject(CameraName);
            go.transform.SetParent(root, false);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Priority = 110; // over the lecture's cameras
            LensSettings lens = cam.Lens;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 300f;
            cam.Lens = lens;
            var look = go.AddComponent<Volume>();
            look.isGlobal = true;
            look.priority = 10f;
            look.sharedProfile = Look();
            var shot = go.AddComponent<ShotCamera>();
            EditorAssetUtils.Wire(shot, ("cam", cam), ("look", look));
            go.SetActive(false);
            return shot;
        }

        private static VolumeProfile Look()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(LookPath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, LookPath);
            }
            DepthOfField depth = Part<DepthOfField>(profile);
            depth.mode.Override(DepthOfFieldMode.Bokeh);
            depth.focusDistance.Override(3f);
            depth.focalLength.Override(70f);
            depth.aperture.Override(4f);
            Part<Vignette>(profile).intensity.Override(0.38f);
            EditorUtility.SetDirty(profile);
            return profile;
        }

        private static T Part<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T part)) return part;
            part = profile.Add<T>();
            part.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(part, profile);
            return part;
        }

        private static void CutsWithoutBlend()
        {
            var blends = EditorAssetUtils.LoadOrCreate<CinemachineBlenderSettings>(BlendsPath);
            var cut = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            const string any = "**ANY CAMERA**"; // Cinemachine's own name for it
            blends.CustomBlends = new[]
            {
                new CinemachineBlenderSettings.CustomBlend { From = any, To = CameraName, Blend = cut },
                new CinemachineBlenderSettings.CustomBlend { From = CameraName, To = any, Blend = cut },
            };
            EditorUtility.SetDirty(blends);
            var brain = Object.FindFirstObjectByType<CinemachineBrain>(FindObjectsInactive.Include);
            brain.CustomBlends = blends;
            EditorUtility.SetDirty(brain);
        }

        private static AudioSource Source(Transform root, string name)
        {
            var source = new GameObject(name).AddComponent<AudioSource>();
            source.transform.SetParent(root, false);
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0f; // FilmMusicTrack
            source.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency = 22000f; // closes under the spoken lines
            source.outputAudioMixerGroup = AudioMixerBuilder.Group(AudioMixerBuilder.LoadOrCreateMixer(), "Music");
            return source;
        }
    }
}
