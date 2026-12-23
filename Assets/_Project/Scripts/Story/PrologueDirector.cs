// PROLOGUE DIRECTOR — the two Timelines at the start of a new game: first the opening film, then Lenz's last lecture.
// They play only while the first objective ("take Lenz's book") is current; from a later checkpoint nothing is played and the
// actors stay hidden. The film belongs to a new game: Continue and "Restart from checkpoint" at the first checkpoint start with
// the lecture.
//   While they play : the player's input, the HUD and the game's music are off; the Timelines' own cameras, people and texts
//                     tell the story.
//   Skip            : Enter / Space / A during the film goes on to the lecture (it teaches the controls), during the
//                     lecture to the game.
//   At the end      : input and HUD come back, the actors are gone and the lens lies on the book.
using Axiom.Audio;
using Axiom.Core;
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
        [Tooltip("The opening film, played first. It ends where the lecture's first camera stands.")]
        [SerializeField] private PlayableDirector opening;
        [Tooltip("The lecture and Kessler's raid.")]
        [SerializeField] private PlayableDirector director;
        [SerializeField] private ObjectiveManager objectives;
        [Tooltip("Tells a new game (film) from Continue and Restart from checkpoint (no film).")]
        [SerializeField] private CheckpointManager checkpoints;
        [Tooltip("Played only while this objective is current (the first one of the game).")]
        [SerializeField] private ObjectiveData firstObjective;
        [SerializeField] private PlayerInputReader playerInput;
        [Tooltip("The HUD, hidden while the scene plays.")]
        [SerializeField] private CanvasGroup hud;
        [Tooltip("Silent during the film, which has its own music.")]
        [SerializeField] private MusicLayerController music;
        [Tooltip("UI Submit (Enter, Space, gamepad A): skips the film, then the lecture.")]
        [SerializeField] private InputActionReference skip;
        [Tooltip("Shown while the scene plays: 'ENTER  SKIP'.")]
        [SerializeField] private GameObject skipHint;
        [Tooltip("People of the game who would walk through a picture of the film: away until it ends.")]
        [SerializeField] private GameObject[] awayDuringFilm;
        [Tooltip("The actors of the lecture, hidden when it is not played and when it ends.")]
        [SerializeField] private GameObject[] actors;
        [Tooltip("Shown when the lecture ends or is skipped (the lens on Lucian's book).")]
        [SerializeField] private GameObject[] showWhenDone;

        public bool IsPlaying { get; private set; }
        public bool IsFilm { get; private set; }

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
            foreach (GameObject item in showWhenDone) item.SetActive(false); // Lenz has not been here yet
            if (skipHint != null) skipHint.SetActive(true);
            director.stopped += OnStopped;
            skip.action.performed += OnSkip;
            skip.action.Enable();
            if (checkpoints.Current == null) StartFilm(); // no checkpoint restored: a new game
            else StartLecture();
        }

        private void StartFilm()
        {
            IsFilm = true;
            music.Silence(true);
            foreach (GameObject person in awayDuringFilm) person.SetActive(false);
            opening.stopped += OnFilmStopped;
            opening.Play();
            opening.Evaluate(); // the black is there from the first picture on
        }

        private void StartLecture()
        {
            director.Play();
            director.Evaluate();
        }

        private void OnDestroy()
        {
            opening.stopped -= OnFilmStopped;
            director.stopped -= OnStopped;
            skip.action.performed -= OnSkip;
        }

        private void OnSkip(InputAction.CallbackContext context)
        {
            if (!IsPlaying) return;
            if (IsFilm)
            {
                opening.Stop(); // OnFilmStopped starts the lecture
                return;
            }
            // Jump to the end: the activation tracks leave everything as the lecture ends (actors gone, book on the desk).
            director.time = director.duration;
            director.Evaluate();
            director.Stop();
        }

        // The film is over or skipped. The lecture's camera is switched on at once, so no picture falls between the two.
        private void OnFilmStopped(PlayableDirector stopped)
        {
            if (!IsFilm || !gameObject.scene.isLoaded) return; // the scene is being left: Unity stops the film then, too
            IsFilm = false;
            music.Silence(false);
            foreach (GameObject person in awayDuringFilm) person.SetActive(true);
            StartLecture();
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
