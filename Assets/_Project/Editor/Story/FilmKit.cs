// What the two films share (OpeningBuilder, ClosingBuilder): the film camera with its own Volume, cuts without a blend, the
// sources for the music, and the writing of the Timeline: one clip per shot, the sets of people and lamps that belong to it,
// spoken lines, fades and music.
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
    public static class FilmKit
    {
        private const string LookPath = "Assets/_Project/Data/Story/OpeningLook.asset", BlendsPath = "Assets/_Project/Data/Story/OpeningBlends.asset";
        private const string MusicFolder = "Assets/_Project/Audio/Music/";

        public const string OpeningCamera = "Cam_Opening", ClosingCamera = "Cam_Closing";

        // ---------- in the scene ----------

        public static PlayableDirector Director(Transform root)
        {
            var director = new GameObject("Director").AddComponent<PlayableDirector>();
            director.transform.SetParent(root, false);
            director.playOnAwake = false;
            director.extrapolationMode = DirectorWrapMode.None;
            return director;
        }

        public static ShotCamera Camera(Transform root, string name)
        {
            CutsWithoutBlend();
            var go = new GameObject(name);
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

        public static AudioSource Source(Transform root, string name, string mixerGroup = "Music")
        {
            var source = new GameObject(name).AddComponent<AudioSource>();
            source.transform.SetParent(root, false);
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0f; // FilmMusicTrack
            source.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency = 22000f; // closes under the spoken lines
            source.outputAudioMixerGroup = AudioMixerBuilder.Group(AudioMixerBuilder.LoadOrCreateMixer(), mixerGroup);
            return source;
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

        // The brain cuts to and from the film cameras: without that it would fly 2 s through the walls.
        private static void CutsWithoutBlend()
        {
            var blends = EditorAssetUtils.LoadOrCreate<CinemachineBlenderSettings>(BlendsPath);
            var cut = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.Cut, 0f);
            const string any = "**ANY CAMERA**"; // Cinemachine's own name for it
            blends.CustomBlends = new[] { OpeningCamera, ClosingCamera }.SelectMany(film => new[]
            {
                new CinemachineBlenderSettings.CustomBlend { From = any, To = film, Blend = cut },
                new CinemachineBlenderSettings.CustomBlend { From = film, To = any, Blend = cut },
            }).ToArray();
            EditorUtility.SetDirty(blends);
            var brain = Object.FindFirstObjectByType<CinemachineBrain>(FindObjectsInactive.Include);
            brain.CustomBlends = blends;
            EditorUtility.SetDirty(brain);
        }

        // ---------- in the Timeline ----------

        public static TimelineAsset NewTimeline(PlayableDirector director, string path)
        {
            AssetDatabase.DeleteAsset(path);
            var timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, path);
            director.playableAsset = timeline;
            return timeline;
        }

        // One clip per shot, and one track per set: it is there in all its shots.
        public static void Shots(PlayableDirector director, TimelineAsset timeline, ShotCamera camera, OpeningScript.Shot[] script, float end,
            Dictionary<string, GameObject> sets)
        {
            PrologueTimelineBuilder.Show(director, timeline, "Camera on", camera.gameObject, ActivationTrack.PostPlaybackState.Inactive,
                (script[0].Start, end - script[0].Start));
            var shots = timeline.CreateTrack<CameraShotTrack>(null, "Shots");
            director.SetGenericBinding(shots, camera);
            float Length(int i) => (i + 1 < script.Length ? script[i + 1].Start : end) - script[i].Start;
            for (int i = 0; i < script.Length; i++)
            {
                TimelineClip clip = Clip<CameraShotClip>(shots, script[i].Start, Length(i), $"{i + 1} {(script[i].Set == "" ? "Place" : script[i].Set)}");
                ((CameraShotClip)clip.asset).shot = script[i].Camera;
                EditorUtility.SetDirty(clip.asset);
            }
            foreach (var set in Enumerable.Range(0, script.Length).Where(i => script[i].Set != "").GroupBy(i => script[i].Set))
                PrologueTimelineBuilder.Show(director, timeline, "Set " + set.Key, sets[set.Key], ActivationTrack.PostPlaybackState.Inactive,
                    set.Select(i => (script[i].Start, Length(i))).ToArray());
        }

        public static void Lines(PlayableDirector director, TimelineAsset timeline, string name, DialogueBoxView view, IEnumerable<(float start, float end, string upper, string lower)> lines)
        {
            var track = timeline.CreateTrack<DialogueTrack>(null, name);
            director.SetGenericBinding(track, view);
            foreach (var (start, end, upper, lower) in lines) PrologueTimelineBuilder.Line(track, start, end, upper, lower);
        }

        public static void Fade(PlayableDirector director, TimelineAsset timeline, string name, CanvasGroup group,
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

        public static FilmMusicTrack MusicTrack(PlayableDirector director, TimelineAsset timeline, string name, AudioSource source)
        {
            var track = timeline.CreateTrack<FilmMusicTrack>(null, name);
            director.SetGenericBinding(track, source);
            return track;
        }

        // cutoff: how much of its brightness the sound keeps under a spoken line.
        public static void Music(FilmMusicTrack track, AudioClip piece, (float start, float end, float from, float fadeIn, float fadeOut) part,
            float volume, float underSpeech, float cutoff, (float start, float end, string key)[] lines)
        {
            if (piece == null) Debug.LogWarning($"[AXIOM] The film has no sound file for {track.name}.");
            TimelineClip clip = Clip<FilmMusicClip>(track, part.start, part.end - part.start, track.name);
            var asset = (FilmMusicClip)clip.asset;
            asset.music = piece;
            asset.from = part.from;
            asset.volume = volume;
            asset.volumeUnderSpeech = underSpeech;
            asset.cutoffUnderSpeech = cutoff;
            asset.spoken = lines.Select(line => Spoken(line.key, line.start, line.end) - Vector2.one * part.start).ToArray();
            EditorUtility.SetDirty(asset);
            clip.easeInDuration = part.fadeIn;
            clip.easeOutDuration = part.fadeOut;
        }

        public static AudioClip Piece(string file) => AssetDatabase.LoadAssetAtPath<AudioClip>(MusicFolder + file);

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
    }
}
