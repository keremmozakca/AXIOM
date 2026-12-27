// AUTOPLAY PILOT — plays the game from where it is to the victory screen through the virtual gamepad.
// Used by the menu's demo (DemoPlayer) and by the Editor's tests (AXIOM/Debug/Autoplay).
// Every frame: watch or skip the opening film and the lecture, handle Game Over (Restart from checkpoint), else walk to the current objective's goal and
// use it. No teleports and no skipped objectives, so a finished run proves that the game can be finished.
//   Sneak : crouches near guards who are awake, sprints away while chased, uses the Mesmer Lens on a guard who sees him
//           (and on the archivist, who then opens the archive), and waits for a guard's back before a takedown.
//   Rush  : sprints everywhere, to see how the guards react.
// After MercyDeaths deaths at one objective the player's health is topped up, so the rest of the route is still tested;
// the log says so ("MERCY"): that spot was not passed fairly.
using System.Collections.Generic;
using System.Reflection;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.Story;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

namespace Axiom.Autoplay
{
    public sealed class AutoplayPilot
    {
        private const int MercyDeaths = 3;
        private const float SneakRange = 11f;
        private const float GiveUpSeconds = 25f;

        private readonly AutoplayPad pad;
        private readonly AutoplayWalker walker;
        private readonly AutoplayLog log;
        private readonly AutoplayStalker stalker;
        private readonly bool rush;
        private readonly bool watchFilms; // false = skip the opening film and the lecture (the closing film is always watched)
        private readonly AutoplayCheckpointCheck checkpointCheck; // null = a normal run
        private readonly AutoplayMainMenu mainMenu;

        private AutoplayGoals goals;
        private GameStateManager game;
        private ObjectiveManager objectives;
        private PrologueDirector prologue;
        private bool filmReported, closingReported;
        private PlayerHealth health;
        private PlayerStance stance;
        private PlayerInteractor interactor;
        private PlayerTakedown takedown;
        private MesmerLens lens;
        private GadgetBelt belt;
        private float nextMesmer;
        private CheckpointManager checkpoints;
        private GuardBrain[] guards;
        private GuardBrain keyGuard; // the archivist
        private Transform camera;
        private ObjectiveData lastObjective;
        private readonly Dictionary<ObjectiveData, int> deaths = new Dictionary<ObjectiveData, int>(); // kept over reloads
        private bool deathCounted;
        private float nextStanceTap;
        private float deathScreenSince;

        public AutoplayPilot(AutoplayPad pad, AutoplayLog log, bool rush, bool watchFilms = false, AutoplayCheckpointCheck checkpointCheck = null)
        {
            this.checkpointCheck = checkpointCheck;
            this.watchFilms = watchFilms;
            mainMenu = new AutoplayMainMenu(pad, log, checkpointCheck);
            this.pad = pad;
            this.log = log;
            this.rush = rush;
            walker = new AutoplayWalker(pad);
            stalker = new AutoplayStalker(log);
        }

        public bool IsDone { get; private set; }

        private int DeathsHere => objectives.Current != null && deaths.TryGetValue(objectives.Current, out int count) ? count : 0;

        public void Tick()
        {
            if (game == null && !FindScene())
            {
                mainMenu.Tick(); // or the scene is still loading
                return;
            }
            log.Watch(health);
            if (!filmReported && Time.timeSinceLevelLoad > 1f)
            {
                filmReported = true; // a new game has the film; Continue and "Restart from checkpoint" must not
                log.Write($"scene loaded at {objectives.Current?.name}: opening film {(prologue != null && prologue.IsFilm ? "plays" : "does not play")}");
            }
            if (checkpointCheck != null && game.State == GameState.Playing && !health.IsDead) checkpointCheck.Tick(checkpoints, health);

            if (game.State == GameState.Victory) Finish("VICTORY");
            else if (game.State == GameState.Closing) WatchClosingFilm();
            else if (health.IsDead || game.State == GameState.GameOver) HandleDeath();
            else if (prologue != null && prologue.IsPlaying) WatchPrologue();
            else if (game.State == GameState.Playing) Play();
            else pad.Stop(); // paused by the person who watches: a held stick would move the focus of the menu
        }

        private void WatchPrologue()
        {
            pad.Stop();
            if (!watchFilms && Time.timeSinceLevelLoad > 3f) pad.Tap(GamepadButton.South);
        }

        // To its end: whoever watches the run wants to see it, and the victory must come by itself.
        private void WatchClosingFilm()
        {
            pad.Stop();
            if (closingReported) return;
            closingReported = true;
            log.Write("closing film plays");
        }

        private bool FindScene()
        {
            game = Object.FindFirstObjectByType<GameStateManager>();
            if (game == null) return false;
            objectives = Object.FindFirstObjectByType<ObjectiveManager>();
            prologue = Object.FindFirstObjectByType<PrologueDirector>();
            health = Object.FindFirstObjectByType<PlayerHealth>();
            stance = health.GetComponent<PlayerStance>();
            interactor = health.GetComponent<PlayerInteractor>();
            takedown = health.GetComponent<PlayerTakedown>();
            lens = health.GetComponent<MesmerLens>();
            belt = health.GetComponent<GadgetBelt>();
            checkpoints = Object.FindFirstObjectByType<CheckpointManager>();
            guards = Object.FindObjectsByType<GuardBrain>(FindObjectsSortMode.None);
            keyGuard = System.Array.Find(guards, guard => guard.TryGetComponent(out GuardKeyCarrier _));
            camera = Camera.main.transform;
            goals = new AutoplayGoals();
            log.Listen(guards);
            deathCounted = false;
            filmReported = closingReported = false;
            walker.ResetProgress(health.transform.position);
            return true;
        }

        private void Play()
        {
            Vector3 position = health.transform.position;
            if (objectives.Current != lastObjective)
            {
                lastObjective = objectives.Current;
                walker.ResetProgress(position);
                log.Objective(lastObjective);
            }
            if (DeathsHere >= MercyDeaths) TopUpHealth();

            if (!goals.TryFind(objectives.Current, position, out AutoplayGoals.Goal goal))
            {
                pad.Stop(); // a gate is opening, the capacitor is charging, the lights are coming back
                walker.ResetProgress(position);
                return;
            }
            if (walker.BlockedSeconds > GiveUpSeconds)
            {
                log.Write($"BLOCKED: cannot get to {goal.Name} from {position:F1} (complete path: {walker.PathComplete})");
                Finish("GAVE UP");
                return;
            }
            Approach(position, goal);
        }

        private void Approach(Vector3 position, AutoplayGoals.Goal goal)
        {
            if (goal.Guard != null && takedown.HasTarget || goal.Interactable != null && interactor.Focused == goal.Interactable)
            {
                pad.Stop();
                pad.Hold(GamepadButton.North);
                walker.ResetProgress(position);
                return;
            }
            bool chased = AnyGuard(position, float.PositiveInfinity, fighting: true);
            if (!rush && !chased && Time.time >= nextMesmer && lens.IsReady && MesmerCharges() > (KeepLastCharge() ? 1 : 0))
            {
                nextMesmer = Time.time + 1f;
                log.Write($"Mesmer: {lens.PendingOrder} on {lens.Target.Body.name}");
                pad.Tap(GamepadButton.RightShoulder);
            }

            Vector3 destination = goal.Position;
            if (checkpointCheck != null && checkpointCheck.NeedsDetour(objectives.Current, out Vector3 detour)) destination = detour;
            if (goal.Guard != null && !stalker.TryGetPoint(position, goal.Guard, chased, guards, out destination))
            {
                pad.Stop(); // he is looking this way: keep still until he turns
                SetCrouch(true);
                walker.ResetProgress(position);
                return;
            }
            bool sneak = !rush && !chased && (goal.Guard != null || AnyGuard(position, SneakRange, fighting: false));
            SetCrouch(sneak);
            walker.WalkTo(position, destination, rush || chased, camera);
        }

        // The objective text names the lens for the archivist: the last charge is his as long as he has the key.
        private bool KeepLastCharge() => keyGuard != null && !keyGuard.IsUnconscious && lens.Target.Body != keyGuard.transform;

        private int MesmerCharges() => belt.Gadgets.Count > 2 ? belt.GetCharges(belt.Gadgets[2]) : 0; // slot 3

        private bool AnyGuard(Vector3 position, float range, bool fighting)
        {
            foreach (GuardBrain guard in guards)
            {
                if (guard.IsUnconscious || guard.IsInCombat != fighting) continue;
                Vector3 offset = guard.transform.position - position;
                if (Mathf.Abs(offset.y) < 3f && offset.magnitude < range) return true;
            }
            return false;
        }

        private void SetCrouch(bool wanted)
        {
            if (stance.IsCrouching == wanted || Time.time < nextStanceTap) return;
            nextStanceTap = Time.time + 0.6f;
            pad.Tap(GamepadButton.East);
        }

        private void HandleDeath()
        {
            pad.Stop();
            if (!deathCounted)
            {
                deathCounted = true;
                deaths[objectives.Current] = DeathsHere + 1;
                deathScreenSince = Time.realtimeSinceStartup;
                log.Death(health.transform.position, DeathsHere);
                if (DeathsHere == MercyDeaths) log.Write("MERCY: health is topped up from here on, only the route is tested");
            }
            if (game.State != GameState.GameOver) return;
            float waited = Time.realtimeSinceStartup - deathScreenSince;
            if (waited > 3f && waited < 8f) pad.Tap(GamepadButton.South); // the focused button: Restart from checkpoint
            else if (waited >= 8f)
            {
                log.Write("The Game Over button did not react to the gamepad: restarted through code");
                deathScreenSince = Time.realtimeSinceStartup;
                game.RestartFromCheckpoint();
            }
        }

        // PlayerHealth has no healing method on purpose; a test tool may reach in.
        private void TopUpHealth()
        {
            if (health.Current > 60f) return;
            typeof(PlayerHealth).GetProperty(nameof(PlayerHealth.Current), BindingFlags.Instance | BindingFlags.Public)
                ?.SetValue(health, health.Max);
        }

        private void Finish(string result)
        {
            pad.Stop();
            IsDone = true;
            log.Summary(result);
        }
    }
}
