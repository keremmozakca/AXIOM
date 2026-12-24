// Writes the prologue Timeline (Data/Story/Prologue.playable) for setup step 23 and binds its tracks on the
// PlayableDirector. About 73 s, GDD prologue: Lenz's last lecture (optics and resonance, the lens formula and the
// controls on the blackboard; REDESIGN_PLAN §9.2), Kessler's raid,
// Lenz led away; on his way he slips the Mesmer Lens into Lucian's book.
//   Cameras  : activation tracks switch four fixed CinemachineCameras (higher priority than the follow camera).
//   Actors   : activation tracks show Lenz, Kessler and the escort; ActorWalkTrack clips walk them on the NavMesh.
//   Dialogue : one DialogueTrack, one clip per line, long enough for its recording (setup step 25 warns if it is not).
//   Chalk    : activation tracks light up the formula, the string or the controls on the blackboard (ChalkHighlight).
//   The lens : appears on Lucian's desk when Lenz reaches it and stays there afterwards.
using Axiom.Story;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Axiom.EditorTools
{
    public static class PrologueTimelineBuilder
    {
        public const string TimelinePath = "Assets/_Project/Data/Story/Prologue.playable";
        public const float Raid = 32.1f;             // when Kessler comes in, after the old 12.5 s start
        public const float Duration = 41.1f + Raid;  // 73.2 s

        public struct Cast
        {
            public GameObject camLecture, camBoard, camDoor, camLucian, lenz, kessler, escort, lens;
            public DialogueBoxView dialogue;
            public BlackboardBuilder.Highlights chalk;
        }

        public static TimelineAsset Build(PlayableDirector director, Cast c)
        {
            AssetDatabase.DeleteAsset(TimelinePath);
            System.IO.Directory.CreateDirectory("Assets/_Project/Data/Story");
            var timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, TimelinePath);
            director.playableAsset = timeline;

            // REDESIGN_PLAN §9.2: a real lecture first (light, lenses, resonance in plain B2 English), then the raid.
            // Everything after the lecture is counted from Raid. Every line has time for the longer of its two recordings.
            const float r = Raid;
            Show(director, timeline, "Cam Lecture", c.camLecture, ActivationTrack.PostPlaybackState.Inactive, (0f, 14.5f), (21.4f, 16.3f), (19f + r, 6f));
            Show(director, timeline, "Cam Board", c.camBoard, ActivationTrack.PostPlaybackState.Inactive, (14.5f, 6.9f), (37.7f, 6.9f));
            Show(director, timeline, "Cam Door", c.camDoor, ActivationTrack.PostPlaybackState.Inactive, (12.5f + r, 6.5f));
            Show(director, timeline, "Cam Lucian", c.camLucian, ActivationTrack.PostPlaybackState.Inactive, (25f + r, 13.1f));
            Show(director, timeline, "Lenz", c.lenz, ActivationTrack.PostPlaybackState.Inactive, (0f, Duration));
            Show(director, timeline, "Kessler", c.kessler, ActivationTrack.PostPlaybackState.Inactive, (12.5f + r, Duration - 12.5f - r));
            Show(director, timeline, "Escort", c.escort, ActivationTrack.PostPlaybackState.Inactive, (12.5f + r, Duration - 12.5f - r));
            Show(director, timeline, "Lens on desk", c.lens, ActivationTrack.PostPlaybackState.Active, (29f + r, Duration - 29f - r));

            // The line of the blackboard that Lenz is talking about.
            Show(director, timeline, "Chalk Lens", c.chalk.lens, ActivationTrack.PostPlaybackState.Inactive, BlackboardBuilder.LensTime);
            Show(director, timeline, "Chalk Resonance", c.chalk.resonance, ActivationTrack.PostPlaybackState.Inactive, BlackboardBuilder.ResonanceTime);
            Show(director, timeline, "Chalk Rules", c.chalk.rules, ActivationTrack.PostPlaybackState.Inactive, BlackboardBuilder.RulesTime);

            // Walks (positions are world = Amphitheatre zone; the stage pit is y -2.5, Lucian's tier y -1.0).
            Walk(director, timeline, "Lenz walks", c.lenz,
                (19f + r, new Vector3(-4.3f, -1f, 11.2f), 1.5f, 270f),   // up the aisle to Lucian's desk
                (33.5f + r, new Vector3(0f, 0f, 22.5f), 1.5f, 0f));      // and out through the door
            Walk(director, timeline, "Kessler walks", c.kessler,
                (12.6f + r, new Vector3(0f, -2.5f, 5.5f), 1.6f, 180f),   // down to the stage, facing Lenz
                (29f + r, new Vector3(0f, 0f, 22.5f), 1.8f, 0f));
            Walk(director, timeline, "Escort walks", c.escort,
                (12.8f + r, new Vector3(1.4f, 0f, 18.4f), 1.6f, 180f),   // holds the door
                (31f + r, new Vector3(0.8f, 0f, 23.5f), 1.6f, 0f));

            var talk = timeline.CreateTrack<DialogueTrack>(null, "Dialogue");
            director.SetGenericBinding(talk, c.dialogue);
            Line(talk, 0.5f, 5.4f, "speaker.lenz", "prologue.welcome");
            Line(talk, 5.6f, 14.4f, "speaker.lenz", "prologue.light");
            Line(talk, 14.6f, 21.3f, "speaker.lenz", "prologue.formula");
            Line(talk, 21.5f, 32.3f, "speaker.lenz", "prologue.resonance");
            Line(talk, 32.5f, 37.6f, "speaker.lenz", "prologue.far");
            Line(talk, 37.8f, 44.4f, "speaker.lenz", "prologue.board");
            Line(talk, 14f + r, 18.3f + r, "speaker.kessler", "prologue.over");
            Line(talk, 18.5f + r, 21.8f + r, "speaker.lenz", "prologue.no_crime");
            Line(talk, 22f + r, 27.4f + r, "speaker.kessler", "prologue.hands");
            Line(talk, 29.3f + r, 35.9f + r, "speaker.lenz", "prologue.page");
            Line(talk, 36.1f + r, 39.6f + r, "speaker.clara", "prologue.book");

            EditorUtility.SetDirty(timeline);
            AssetDatabase.SaveAssets();
            return timeline;
        }

        internal static void Show(PlayableDirector director, TimelineAsset timeline, string name, GameObject target,
            ActivationTrack.PostPlaybackState after, params (float start, float length)[] spans)
        {
            var track = timeline.CreateTrack<ActivationTrack>(null, name);
            track.postPlaybackState = after;
            director.SetGenericBinding(track, target);
            foreach ((float start, float length) in spans)
            {
                TimelineClip clip = track.CreateDefaultClip();
                clip.start = start;
                clip.duration = length;
                clip.displayName = "Active";
            }
        }

        private static void Walk(PlayableDirector director, TimelineAsset timeline, string name, GameObject actor,
            params (float start, Vector3 to, float speed, float yaw)[] walks)
        {
            var track = timeline.CreateTrack<ActorWalkTrack>(null, name);
            director.SetGenericBinding(track, actor.GetComponent<PrologueActor>());
            foreach ((float start, Vector3 to, float speed, float yaw) in walks)
            {
                TimelineClip clip = track.CreateClip<ActorWalkClip>();
                clip.start = start;
                clip.duration = 1f;
                clip.displayName = $"Walk to {to}";
                var asset = (ActorWalkClip)clip.asset;
                asset.destination = to;
                asset.speed = speed;
                asset.faceYaw = yaw;
                EditorUtility.SetDirty(asset);
            }
        }

        internal static void Line(DialogueTrack track, float start, float end, string speakerKey, string lineKey)
        {
            TimelineClip clip = track.CreateClip<DialogueClip>();
            clip.start = start;
            clip.duration = end - start;
            clip.displayName = lineKey;
            var asset = (DialogueClip)clip.asset;
            asset.speakerKey = speakerKey;
            asset.lineKey = lineKey;
            EditorUtility.SetDirty(asset);
        }
    }
}
