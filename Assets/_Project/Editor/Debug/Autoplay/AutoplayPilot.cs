// AUTOPLAY PILOT — plays the game from where it is to the victory screen through the virtual gamepad (Editor only).
// Every frame: skip the prologue, handle Game Over (Restart from checkpoint), else walk to the current objective's goal and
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
using UnityEngine.SceneManagement;

namespace Axiom.EditorTools.Autoplay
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
        private readonly AutoplayCheckpointCheck checkpointCheck; // null = a normal run
        private int menuStep;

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
        private ObjectiveData lastObjective;
        private readonly Dictionary<ObjectiveData, int> deaths = new Dictionary<ObjectiveData, int>(); // kept over reloads
        private bool deathCounted;
        private float nextStanceTap;
        private float deathScreenSince;

        public AutoplayPilot(AutoplayPad pad, AutoplayLog log, bool rush, AutoplayCheckpointCheck checkpointCheck = null)
        {
            this.checkpointCheck = checkpointCheck;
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
                PressMainMenu(); // or the scene is still loading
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
            else if (prologue != null && prologue.IsPlaying) { pad.Stop(); if (Time.timeSinceLevelLoad > 3f) pad.Tap(GamepadButton.South); }
            else if (game.State == GameState.Playing) Play();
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
            goals = new AutoplayGoals();
            log.Listen(guards);
            deathCounted = false;
            filmReported = closingReported = false;
            walker.ResetProgress(health.transform.position);
            return true;
        }

        // Start has the focus when the main menu opens; Continue is the button below it. After Start the difficulty page has the
        // focus on the level chosen last.
        private void PressMainMenu()
        {
            if (SceneManager.GetActiveScene().name != "MainMenu") return;
            pad.Stop(); // a stick still held from the game would move the focus
            if (Time.timeSinceLevelLoad < 1f) menuStep = 0;
            checkpointCheck?.OnMenuOpened();
            bool wantsContinue = checkpointCheck != null && checkpointCheck.WantsContinue;
            if (menuStep == 0 && Time.timeSinceLevelLoad > 2f)
            {
                menuStep = 1;
                log.Write($"main menu: {(wantsContinue ? "Continue" : "Start")}");
                if (wantsContinue) pad.Tap(GamepadButton.DpadDown);
            }
            else if (menuStep == 1 && Time.timeSinceLevelLoad > 3f)
            {
                menuStep = 2;
                pad.Tap(GamepadButton.South);
            }
            else if (menuStep == 2 && !wantsContinue && Time.timeSinceLevelLoad > 4f)
            {
                menuStep = 3;
                pad.Tap(GamepadButton.South);
            }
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
            if (goal.Takedown != null && takedown.HasTarget || goal.Interactable != null && interactor.Focused == goal.Interactable)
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
            if (goal.Takedown != null && !stalker.TryGetPoint(position, goal.Takedown.GetComponent<GuardBrain>(), chased, guards, out destination))
            {
                pad.Stop(); // he is looking this way: keep still until he turns
                SetCrouch(true);
                walker.ResetProgress(position);
                return;
            }
            bool sneak = !rush && !chased && (goal.Takedown != null || AnyGuard(position, SneakRange, fighting: false));
            SetCrouch(sneak);
            walker.WalkTo(position, destination, rush || chased, Camera.main != null ? Camera.main.transform : null);
        }

        // The objective text names the lens for the archivist: the last charge is his as long as he has the key.
        private bool KeepLastCharge()
        {
            foreach (GuardBrain guard in guards)
                if (!guard.IsUnconscious && guard.TryGetComponent(out GuardKeyCarrier _)) return lens.Target.Body != guard.transform;
            return false;
        }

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
