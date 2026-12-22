// PROLOGUE DIRECTOR — GDD: "the prologue is the only short scene made with Timeline". At the start of a new game
// (the first objective, "take Lenz's book", is current) it plays the prologue Timeline: the player's input and the
// HUD are switched off, the Timeline's own cameras, actors and dialogue boxes tell the scene. When it ends (or the
// player skips it with Enter / Space / A), input and HUD come back, the actors are gone and the lens lies on the book. Loaded from a later checkpoint, the first
// objective is no longer current, so the scene is not played and its actors stay hidden.
using Axiom.Core.Objectives;
using Axiom.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Axiom.Story
{
    [DefaultExecutionOrder(200)] // after ObjectiveManager (100) has restored the objectives of a checkpoint
    public class PrologueDirector : MonoBehaviour
    {
        [SerializeField] private PlayableDirector director;
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("Played only while this objective is current (the first one of the game).")]
        [SerializeField] private ObjectiveData firstObjective;
        [SerializeField] private PlayerInputReader playerInput;
        [Tooltip("The HUD, hidden while the scene plays.")]
        [SerializeField] private CanvasGroup hud;
        [Tooltip("UI Submit (Enter, Space, gamepad A): skips the scene.")]
        [SerializeField] private InputActionReference skip;
        [Tooltip("Shown while the scene plays: 'ENTER  SKIP'.")]
        [SerializeField] private GameObject skipHint;
        [Tooltip("The actors of the scene, hidden when it is not played and when it ends.")]
        [SerializeField] private GameObject[] actors;
        [Tooltip("Shown when the scene ends or is skipped (the lens on Lucian's book).")]
        [SerializeField] private GameObject[] showWhenDone;

        public bool IsPlaying { get; private set; }

        private void Start()
        {
            if (!objectives.IsCurrent(firstObjective))
            {
                foreach (GameObject actor in actors) actor.SetActive(false);
                if (skipHint != null) skipHint.SetActive(false);
                return;
            }
            IsPlaying = true;
            playerInput.SetCutscene(true);
            hud.alpha = 0f;
            if (skipHint != null) skipHint.SetActive(true);
            director.stopped += OnStopped;
            skip.action.performed += OnSkip;
            skip.action.Enable();
            director.Play();
        }

        private void OnDestroy()
        {
            director.stopped -= OnStopped;
            skip.action.performed -= OnSkip;
        }

        // Jump to the end: the activation tracks leave everything as the scene ends (actors gone, book on the desk).
        private void OnSkip(InputAction.CallbackContext context)
        {
            if (!IsPlaying) return;
            director.time = director.duration;
            director.Evaluate();
            director.Stop();
        }

        private void OnStopped(PlayableDirector stopped)
        {
            // The scene is being left during the prologue (restart, main menu): Unity also stops the director then.
            if (!IsPlaying || !gameObject.scene.isLoaded) return;
            IsPlaying = false;
            skip.action.performed -= OnSkip;
            playerInput.SetCutscene(false);
            hud.alpha = 1f;
            if (skipHint != null) skipHint.SetActive(false);
            foreach (GameObject actor in actors) actor.SetActive(false); // they have left through the door
            foreach (GameObject item in showWhenDone) item.SetActive(true);
        }
    }
}
