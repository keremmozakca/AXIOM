// SHOWCASE LOG — what the panel beside the picture shows, one JSON line per picture: the gamepad (sticks, triggers, buttons), the
// alert level, AXIOM (speed, crouched, light, health), the watched guard with the five factors of his sight (VisionSensor: G A I H D),
// the watched civilian, the volume of the three music layers and the events since the last picture. It only reads the game.
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Audio;
using Axiom.Core;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public sealed class ShowcaseLog
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static readonly (string name, string control)[] Buttons =
        {
            ("A", "buttonSouth"), ("B", "buttonEast"), ("X", "buttonWest"), ("Y", "buttonNorth"), ("LB", "leftShoulder"), ("RB", "rightShoulder"),
            ("L3", "leftStickPress"), ("R3", "rightStickPress"), ("MENU", "start"), ("VIEW", "select"),
            ("UP", "dpad/up"), ("DOWN", "dpad/down"), ("LEFT", "dpad/left"), ("RIGHT", "dpad/right"),
        };

        public GuardBrain Guard;
        public CivilianBrain Civilian;
        public string Key = "";   // the keyboard key that is pressed just now
        public string Extra = ""; // more JSON for the panel, e.g. ,"angle":110

        private readonly List<string> events = new List<string>();
        private StealthTarget target;
        private PlayerHealth health;
        private AlertLevelManager alert;
        private AudioSource[] layers;

        // After a scene has been loaded: listen to its people and channels.
        public void Attach()
        {
            Guard = null;
            Civilian = null;
            Extra = "";
            target = Object.FindFirstObjectByType<StealthTarget>();
            health = Object.FindFirstObjectByType<PlayerHealth>();
            alert = Object.FindFirstObjectByType<AlertLevelManager>();
            var music = Object.FindFirstObjectByType<MusicLayerController>();
            layers = music == null ? null : (AudioSource[])typeof(MusicLayerController).GetField("layers", Private).GetValue(music);
            foreach (GuardBrain guard in Object.FindObjectsByType<GuardBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                guard.StateChanged += state => Say($"{Short(guard.name)}: {state}");
            foreach (CivilianBrain person in Object.FindObjectsByType<CivilianBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                person.StateChanged += state => { if (state is not ("Routine" or "Calm")) Say($"{Short(person.name)}: {state}"); };
            if (alert != null) alert.LevelChanged += level => Say($"AlertLevelManager.LevelChanged: {level}");
            var objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            if (objectives != null) objectives.ObjectiveChanged += data => Say($"ObjectiveChanged: {(data != null ? data.name : "-")}");
            var game = Object.FindFirstObjectByType<GameStateManager>();
            if (game != null) game.StateChanged += state => Say($"GameState: {state}");
            Channel<NoiseEventChannel>("NoiseChannel").Raised -= OnNoise;
            Channel<NoiseEventChannel>("NoiseChannel").Raised += OnNoise;
            Channel<GuardAlertChannel>("GuardAlertChannel").Raised -= OnAlert;
            Channel<GuardAlertChannel>("GuardAlertChannel").Raised += OnAlert;
        }

        public void Detach()
        {
            Channel<NoiseEventChannel>("NoiseChannel").Raised -= OnNoise;
            Channel<GuardAlertChannel>("GuardAlertChannel").Raised -= OnAlert;
        }

        public static T Channel<T>(string name) where T : ScriptableObject => AssetDatabase.LoadAssetAtPath<T>($"Assets/_Project/Data/Events/{name}.asset");

        public void Say(string text) => events.Add(text);

        public void Clear() => events.Clear();

        private void OnNoise(NoiseEvent noise) => Say($"NoiseChannel: {noise.Type}, {noise.Radius:0} m");

        private void OnAlert(GuardAlert call) => Say($"GuardAlertChannel: radio call, {call.Radius:0} m");

        private static string Short(string name) => name.Replace("Guard_", "").Replace("Student_Library_", "Student ").Replace('_', ' ');

        public string Line(int picture)
        {
            var line = new StringBuilder("{");
            line.Append($"\"f\":{picture},\"t\":{N(Time.time)},\"scale\":{N(Time.timeScale)},\"key\":\"{Key}\"{Extra}");
            Gamepad pad = Gamepad.current;
            if (pad != null)
            {
                Vector2 l = pad.leftStick.ReadValue(), r = pad.rightStick.ReadValue();
                line.Append($",\"pad\":[{N(l.x)},{N(l.y)},{N(r.x)},{N(r.y)},{N(pad.leftTrigger.ReadValue())},{N(pad.rightTrigger.ReadValue())}],\"btn\":[");
                bool first = true;
                foreach ((string name, string control) in Buttons)
                {
                    if (!(pad.TryGetChildControl(control) is UnityEngine.InputSystem.Controls.ButtonControl button) || !button.isPressed) continue;
                    line.Append(first ? "" : ",").Append('"').Append(name).Append('"');
                    first = false;
                }
                line.Append(']');
            }
            if (alert != null) line.Append($",\"alert\":{(int)alert.Level}");
            if (target != null) line.Append($",\"speed\":{N(target.Speed)},\"crouch\":{(target.IsCrouching ? 1 : 0)},\"light\":{N(target.LightLevel)},\"hp\":{N(health.Current / health.Max)}");
            if (Guard != null) line.Append(",\"g\":").Append(Sight(Guard));
            if (Civilian != null)
                line.Append($",\"c\":{{\"n\":\"{Short(Civilian.name)}\",\"s\":\"{Civilian.CurrentStateName}\",\"u\":{N(Civilian.GetComponent<SuspicionMeter>().Value)}}}");
            if (layers != null) line.Append($",\"music\":[{string.Join(",", System.Array.ConvertAll(layers, l => N(l == null ? 0f : l.volume)))}]");
            if (events.Count > 0) line.Append(",\"ev\":[\"").Append(string.Join("\",\"", events)).Append("\"]");
            events.Clear();
            return line.Append('}').ToString();
        }

        // The factors are private in the game; they are read here the way VisionSensor.Sense uses them.
        private string Sight(GuardBrain guard)
        {
            VisionSensor vision = guard.Vision;
            float distance = Vector3.Distance(vision.transform.position, target.Position), angle = SightAngle(guard.transform, target.Position);
            float range = vision.CurrentRange, far = Mathf.Clamp01(distance / range);
            bool near = distance <= guard.Profile.nearRange && angle <= guard.Profile.nearAngle;
            float g = (float)Call(vision, "SeenFraction"), a = near ? 1f : (float)Call(vision, "AngleFactor", angle, distance);
            float i = near ? 1f : Mathf.Lerp(guard.Profile.darkFactor, 1f, target.LightLevel), h = (float)Call(vision, "MotionFactor");
            return $"{{\"n\":\"{Short(guard.name)}\",\"s\":\"{guard.CurrentStateName}\",\"u\":{N(guard.Suspicion.Value)},\"v\":{N(vision.Visibility)},\"d\":{N(distance)}," +
                $"\"G\":{N(g)},\"A\":{N(a)},\"I\":{N(i)},\"H\":{N(h)},\"D\":{N(1f - far * far)}}}";
        }

        public static float SightAngle(Transform body, Vector3 point)
        {
            Vector3 to = point - body.position;
            to.y = 0f;
            return Vector3.Angle(body.forward, to);
        }

        private static object Call(object on, string method, params object[] with) => on.GetType().GetMethod(method, Private).Invoke(on, with);

        private static string N(float value) => value.ToString("0.###", CultureInfo.InvariantCulture);
    }
}
