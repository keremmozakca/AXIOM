// Writes the prologue Timeline (Data/Story/Prologue.playable) for setup step 23 and binds its tracks on the
// PlayableDirector. About 40 s, GDD prologue: Lenz's last lecture, the controls on the blackboard, Kessler's raid,
// Lenz led away; on his way he slips the Mesmer Lens into Lucian's book.
//   Cameras  : activation tracks switch four fixed CinemachineCameras (higher priority than the follow camera).
//   Actors   : activation tracks show Lenz, Kessler and the escort; ActorWalkTrack clips walk them on the NavMesh.
//   Dialogue : one DialogueTrack, one clip per line.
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
        public const float Duration = 40f;

        public struct Cast
        {
            public GameObject camLecture, camBoard, camDoor, camLucian, lenz, kessler, escort, lens;
            public DialogueBoxView dialogue;
        }

        public static TimelineAsset Build(PlayableDirector director, Cast c)
        {
            AssetDatabase.DeleteAsset(TimelinePath);
            System.IO.Directory.CreateDirectory("Assets/_Project/Data/Story");
            var timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, TimelinePath);
            director.playableAsset = timeline;

            Show(director, timeline, "Cam Lecture", c.camLecture, ActivationTrack.PostPlaybackState.Inactive, (0f, 6.5f), (19f, 6f));
            Show(director, timeline, "Cam Board", c.camBoard, ActivationTrack.PostPlaybackState.Inactive, (6.5f, 6f));
            Show(director, timeline, "Cam Door", c.camDoor, ActivationTrack.PostPlaybackState.Inactive, (12.5f, 6.5f));
            Show(director, timeline, "Cam Lucian", c.camLucian, ActivationTrack.PostPlaybackState.Inactive, (25f, 12f));
            Show(director, timeline, "Lenz", c.lenz, ActivationTrack.PostPlaybackState.Inactive, (0f, Duration));
            Show(director, timeline, "Kessler", c.kessler, ActivationTrack.PostPlaybackState.Inactive, (12.5f, Duration - 12.5f));
            Show(director, timeline, "Escort", c.escort, ActivationTrack.PostPlaybackState.Inactive, (12.5f, Duration - 12.5f));
            Show(director, timeline, "Lens on desk", c.lens, ActivationTrack.PostPlaybackState.Active, (29f, Duration - 29f));

            // Walks (positions are world = Amphitheatre zone; the stage pit is y -2.5, Lucian's tier y -1.0).
            Walk(director, timeline, "Lenz walks", c.lenz,
                (19f, new Vector3(-4.3f, -1f, 11.2f), 1.5f, 270f),   // up the aisle to Lucian's desk
                (32.5f, new Vector3(0f, 0f, 22.5f), 1.5f, 0f));      // and out through the door
            Walk(director, timeline, "Kessler walks", c.kessler,
                (12.6f, new Vector3(0f, -2.5f, 5.5f), 1.6f, 180f),   // down to the stage, facing Lenz
                (29f, new Vector3(0f, 0f, 22.5f), 1.8f, 0f));
            Walk(director, timeline, "Escort walks", c.escort,
                (12.8f, new Vector3(1.4f, 0f, 18.4f), 1.6f, 180f),   // holds the door
                (31f, new Vector3(0.8f, 0f, 23.5f), 1.6f, 0f));

            var talk = timeline.CreateTrack<DialogueTrack>(null, "Dialogue");
            director.SetGenericBinding(talk, c.dialogue);
            Line(talk, 0.5f, 6.2f, "PROF. LENZ", "Light never lies. Bend it through a lens and it still tells you the truth. That is all optics is.");
            Line(talk, 6.8f, 12.3f, "PROF. LENZ", "The board, everyone. Copy it down. One day you will need every line of it.");
            Line(talk, 14f, 18.6f, "COLONEL KESSLER", "Professor Lenz. Your lecture is over.");
            Line(talk, 19.2f, 21.8f, "PROF. LENZ", "Colonel. Optics is not a crime.");
            Line(talk, 22f, 25f, "COLONEL KESSLER", "Resonance is. The laboratory needs your hands, Professor. Now.");
            Line(talk, 29.5f, 33.5f, "PROF. LENZ", "(quietly) Page forty-two, Lucian. Reason cannot be chained.");
            Line(talk, 34.5f, 38.5f, "CLARA", "Lucian... what did he slip into your book?");

            EditorUtility.SetDirty(timeline);
            AssetDatabase.SaveAssets();
            return timeline;
        }

        private static void Show(PlayableDirector director, TimelineAsset timeline, string name, GameObject target,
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

        private static void Line(DialogueTrack track, float start, float end, string speaker, string line)
        {
            TimelineClip clip = track.CreateClip<DialogueClip>();
            clip.start = start;
            clip.duration = end - start;
            clip.displayName = speaker;
            var asset = (DialogueClip)clip.asset;
            asset.speaker = speaker;
            asset.line = line;
            EditorUtility.SetDirty(asset);
        }
    }
}
