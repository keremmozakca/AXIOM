// SHOWCASE STAGE — what every scene of the showcase film needs: a freshly loaded level, a virtual gamepad that really plays
// (PlayCheck), people who are awake only when the scene wants them, ways to wait, and the senses drawn for the right camera.
// Waiting: Sec counts pictures (it also runs while the game is paused); Until and Quick follow the game's clock; Quick lets it run
// three times as fast, for everything that is not filmed. Editor-only.
using System;
using System.Linq;
using System.Reflection;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Autoplay;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Story;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Axiom.EditorTools
{
    public sealed class ShowcaseStage : IDisposable
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

        public readonly ShowcaseFilm Film = new ShowcaseFilm();
        public PlayCheck Check { get; private set; }
        public ShowcaseSenses Senses { get; private set; }
        public AutoplayWalker Walker { get; private set; }
        public CivilianBrain[] People { get; private set; }
        public ObjectiveManager Objectives { get; private set; }

        public AutoplayPad Pad => Check != null ? Check.Pad : menuPad; // the main menu has no player
        public Transform Player => Check.Player;
        public static Camera Eyes => Camera.main;

        private AutoplayPad menuPad;

        public ShowcaseStage() => Application.onBeforeRender += Draw;

        public void Dispose()
        {
            Application.onBeforeRender -= Draw;
            Leave();
            Film.Log.Detach();
            Film.Dispose();
        }

        private void Draw()
        {
            if (Senses == null || Eyes == null) return;
            Senses.Draw(Film.View != null ? Film.View(Film.Seconds).Eye : Eyes.transform.position);
        }

        private void Leave()
        {
            Film.Stop();
            Senses?.Dispose();
            Check?.Dispose();
            if (menuPad != null)
            {
                UnityEditor.EditorApplication.update -= menuPad.Send;
                menuPad.Dispose();
            }
            Senses = null;
            Check = null;
            menuPad = null;
            Time.timeScale = 1f;
        }

        // ---------- places ----------

        public async Awaitable MainMenu()
        {
            Leave();
            await SceneManager.LoadSceneAsync("MainMenu");
            menuPad = new AutoplayPad();
            UnityEditor.EditorApplication.update += menuPad.Send;
            await Sec(1.5f);
            Film.Log.Attach();
        }

        // A new game. films: false = straight to AXIOM with his mask and lens, everybody asleep.
        public async Awaitable Academy(bool films = false)
        {
            Leave();
            CheckpointManager.StartNewGame();
            await SceneManager.LoadSceneAsync("Academy");
            await Frames(3);
            Join();
            if (films) return;
            await Check.Begin();
            Check.Belt.SelectIndex(0);
            Wake();
        }

        // Also after the game itself has loaded the scene again (Last Checkpoint).
        public void Join()
        {
            Senses?.Dispose();
            Check?.Dispose();
            Check = new PlayCheck();
            Senses = new ShowcaseSenses();
            Walker = new AutoplayWalker(Check.Pad);
            People = Object.FindObjectsByType<CivilianBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            Film.Log.Attach();
        }

        // Only these guards are awake.
        public void Wake(params string[] names)
        {
            foreach (GuardBrain guard in Check.Guards) guard.enabled = names.Contains(guard.name);
        }

        public GuardBrain Guard(string name) => Check.Guards.First(g => g.name == name);

        public CivilianBrain Person(string name) => People.First(p => p.name == name);

        public void SkipTo(string objective)
        {
            while (Objectives.Current != null && !Objectives.Current.name.Contains(objective)) Objectives.Complete(Objectives.Current);
        }

        public async Awaitable Put(Vector3 place, float yaw, bool crouch = false)
        {
            Pad.Stop();
            DebugTeleportMenu.Teleport(place + Vector3.up * 0.05f, yaw);
            Walker.ResetProgress(place);
            await Check.Crouch(crouch);
            await Sec(0.7f);
        }

        // ---------- waiting ----------

        public static async Awaitable Frames(int count)
        {
            for (int i = 0; i < count; i++) await Awaitable.NextFrameAsync();
        }

        public static Awaitable Sec(float seconds) => Frames(Mathf.RoundToInt(seconds * ShowcaseFilm.Rate));

        public async Awaitable Sec(float seconds, Action each)
        {
            for (int i = Mathf.RoundToInt(seconds * ShowcaseFilm.Rate); i > 0; i--)
            {
                each();
                await Awaitable.NextFrameAsync();
            }
        }

        public async Awaitable<bool> Until(Func<bool> done, float longest) => await PlayCheck.Until(done, longest) < longest;

        public async Awaitable<bool> Quick(Func<bool> done, float longest)
        {
            Time.captureDeltaTime = 0.1f;
            bool found = await PlayCheck.Until(() => { Check.Heal(); return done(); }, longest) < longest;
            Time.captureDeltaTime = 1f / ShowcaseFilm.Rate;
            if (!found) Debug.Log("[SHOWCASE] waited in vain");
            return found;
        }

        // ---------- the gamepad ----------

        public async Awaitable Press(GamepadButton button, float after = 0.45f)
        {
            for (int i = 0; i < 60 && Pad.IsPressing; i++) await Frames(1);
            for (int i = 0; i < 60 && !Pad.IsPressing; i++) // the pad ignores a press that comes too soon after the last one
            {
                Pad.Tap(button);
                if (!Pad.IsPressing) await Frames(1);
            }
            await Sec(after);
        }

        // The pad lets the trigger go after 0.12 real seconds, but a picture may take longer than that: hold it for four pictures.
        public async Awaitable Fire()
        {
            System.Reflection.FieldInfo until = typeof(AutoplayPad).GetField("fireUntil", Private);
            until.SetValue(Pad, Time.realtimeSinceStartup + 60f);
            await Frames(4);
            until.SetValue(Pad, 0f);
        }

        public void Walk(Vector3 way, bool run = false) => Pad.Steer(way, run, Eyes.transform);

        public async Awaitable<bool> GoTo(Vector3 place, bool run = false, float longest = 15f, float near = 0.6f)
        {
            Walker.ResetProgress(Player.position);
            bool there = await Until(() => Walker.WalkTo(Player.position, place, run, Eyes.transform) < near, longest);
            Pad.Stop();
            return there;
        }

        // Walks to what the current objective wants and holds Interact, as a player would.
        public async Awaitable<bool> DoObjective(float longest = 12f)
        {
            ObjectiveData current = Objectives.Current;
            if (!new AutoplayGoals().TryFind(current, Player.position, out AutoplayGoals.Goal goal)) return false;
            if (longest > 0f) await GoTo(goal.Position, false, longest, 0.9f); // 0: he stands there already
            int progress = Objectives.Progress;
            bool done = await Until(() =>
            {
                Pad.Stop();
                if (Objectives.Current == current && Objectives.Progress == progress) Pad.Hold(GamepadButton.North);
                return Objectives.Current != current || Objectives.Progress != progress;
            }, 4f);
            if (!done) Debug.Log($"[SHOWCASE] {current.name} not done at {Player.position}, goal {goal.Name} {goal.Position}");
            return done;
        }

        // AXIOM stands in the way of somebody who walks straight on, and looks at him.
        public async Awaitable InTheWay(UnityEngine.AI.NavMeshAgent walker, float distance, float free)
        {
            await Quick(() => walker.velocity.magnitude > 0.5f && walker.remainingDistance > free &&
                Vector3.Angle(walker.transform.forward, walker.destination - walker.transform.position) < 8f, 60f);
            Transform body = walker.transform;
            DebugTeleportMenu.Teleport(body.position + body.forward * distance + Vector3.up * 0.05f, body.eulerAngles.y + 180f);
            await Frames(8);
        }

        // Only the right stick: he stands and looks around.
        public void Look(float x, float y)
        {
            typeof(AutoplayPad).GetField("rightStick", Private).SetValue(Pad, new Vector2(x, y));
            typeof(AutoplayPad).GetField("leftStick", Private).SetValue(Pad, Vector2.zero);
        }

        // Turns the camera towards a point with the right stick.
        public void LookAt(Vector3 point)
        {
            Vector3 to = Quaternion.Inverse(Eyes.transform.rotation) * (point - Eyes.transform.position);
            float yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, pitch = Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg;
            Look(Mathf.Clamp(yaw / 30f, -1f, 1f), Mathf.Clamp(pitch / 30f, -1f, 1f));
        }

        public static string Focus => EventSystem.current != null && EventSystem.current.currentSelectedGameObject != null ? EventSystem.current.currentSelectedGameObject.name : "";

        public async Awaitable FocusOn(string button, GamepadButton way = GamepadButton.DpadDown, float pause = 0.35f)
        {
            for (int i = 0; i < 16 && Focus != button; i++) await Press(way, pause);
            if (Focus != button) Debug.Log($"[SHOWCASE] {button} not reached (focus: {Focus})");
        }

        public bool SkipFilm()
        {
            var prologue = Object.FindFirstObjectByType<PrologueDirector>();
            if (!prologue.IsFilm) return true;
            Pad.Tap(GamepadButton.South);
            return false;
        }
    }
}
