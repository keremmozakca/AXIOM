// CLOSING DIRECTOR — the film after the escape: the city, the flags in the wind and AXIOM's manifesto out of a radio.
// GameStateManager goes to the state Closing when the last objective is done. Then:
//   the Timeline starts and closes the black over the game; behind it (curtainSeconds) the player, the guards, the civilians and
//   the alarm are switched off, so nobody shoots or shouts during the film;
//   Enter / Space / A skips it, but not in the first skipAfter seconds: the player may still have the jump key under his thumb;
//   when the film ends or is skipped, the state goes on to Victory (the newspaper), with the quiet music of the game.
// Pause works as in the opening film: the Timeline runs on the game's clock, which stands still then.
using Axiom.Audio;
using Axiom.Core;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Axiom.Story
{
    public class ClosingDirector : MonoBehaviour
    {
        [SerializeField] private PlayableDirector film;
        [SerializeField] private GameStateManager gameState;
        [Tooltip("The HUD, hidden for good: after the film comes the newspaper.")]
        [SerializeField] private CanvasGroup hud;
        [SerializeField] private MusicLayerController music;
        [Tooltip("UI Submit (Enter, Space, gamepad A).")]
        [SerializeField] private InputActionReference skip;
        [Tooltip("'ENTER  SKIP', shown as soon as the film can be skipped.")]
        [SerializeField] private GameObject skipHint;
        [Tooltip("Seconds until the black has closed over the game.")]
        [SerializeField, Min(0f)] private float curtainSeconds = 0.7f;
        [Tooltip("Seconds in which the skip key does nothing yet.")]
        [SerializeField, Min(0f)] private float skipAfter = 2f;
        [Tooltip("Switched off behind the black: player, guards, civilians, alarm.")]
        [SerializeField] private GameObject[] awayDuringFilm;

        public bool IsPlaying { get; private set; }

        private bool curtainClosed, skipped;

        private void OnEnable()
        {
            gameState.StateChanged += OnStateChanged;
            skip.action.performed += OnSkip;
            film.stopped += OnFilmStopped;
        }

        private void OnDisable()
        {
            gameState.StateChanged -= OnStateChanged;
            skip.action.performed -= OnSkip;
            film.stopped -= OnFilmStopped;
        }

        // Also comes when the film goes on after a pause: then it is playing already.
        private void OnStateChanged(GameState state)
        {
            if (state != GameState.Closing || IsPlaying) return;
            IsPlaying = true;
            music.Silence(true);
            skip.action.Enable();
            film.Play();
        }

        private void Update()
        {
            if (!IsPlaying) return;
            if (!curtainClosed && film.time >= curtainSeconds) CloseCurtain();
            if (!skipHint.activeSelf && film.time >= skipAfter) skipHint.SetActive(true);
        }

        // Later than the menus: otherwise the same key press would push a button of the newspaper, too.
        private void LateUpdate()
        {
            if (skipped && IsPlaying) film.Stop(); // OnFilmStopped goes on
        }

        private void CloseCurtain()
        {
            curtainClosed = true;
            hud.alpha = 0f;
            foreach (GameObject item in awayDuringFilm) item.SetActive(false);
        }

        private void OnSkip(InputAction.CallbackContext context)
        {
            if (IsPlaying && gameState.State == GameState.Closing && film.time >= skipAfter) skipped = true;
        }

        private void OnFilmStopped(PlayableDirector stopped)
        {
            if (!IsPlaying || !gameObject.scene.isLoaded) return; // the scene is being left: Unity stops the film then, too
            IsPlaying = false;
            skipHint.SetActive(false);
            music.EndCalmly();
            gameState.FinishClosing();
        }
    }
}
