// HUD ALARM EYE (top centre; GDD HUD table "alarm level"): shows how tense the whole Academy is.
//   Calm : the eye is shut and the card is pale.   Tense: it is half open, amber.   Alarm: it is wide open, red.
// Works only on AlertLevelManager.LevelChanged. A change makes the eye jump once (a short coroutine), so that it is noticed.
using System;
using System.Collections;
using Axiom.AI;
using Axiom.Core;
using UnityEngine;

namespace Axiom.UI
{
    public class AlertLevelView : MonoBehaviour
    {
        [Serializable]
        public struct Look
        {
            public Sprite eye;
            [Tooltip("Key in AXIOM_Texts.csv.")]
            public string textKey;
            public Color colour;
            [Range(0f, 1f)] public float opacity;
        }

        [SerializeField] private AlertLevelManager alertLevel;
        [SerializeField] private CanvasGroup group;
        [SerializeField] private UnityEngine.UI.Image eye;
        [SerializeField] private LocalizedText label;
        [Tooltip("One entry per AlertLevel: Calm, Tense, Alarm.")]
        [SerializeField] private Look[] looks = new Look[3];
        [SerializeField, Min(0f)] private float jumpSize = 0.35f;
        [SerializeField, Min(0.05f)] private float jumpSeconds = 0.4f;

        private void OnEnable()
        {
            alertLevel.LevelChanged += OnLevelChanged;
            Show(alertLevel.Level);
        }

        private void OnDisable() => alertLevel.LevelChanged -= OnLevelChanged;

        private void OnLevelChanged(AlertLevel level)
        {
            Show(level);
            StopAllCoroutines();
            StartCoroutine(Jump());
        }

        private void Show(AlertLevel level)
        {
            Look look = looks[(int)level];
            eye.sprite = look.eye;
            label.Show(look.textKey);
            label.Label.color = look.colour;
            group.alpha = look.opacity;
        }

        private IEnumerator Jump()
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / jumpSeconds)
            {
                eye.rectTransform.localScale = Vector3.one * (1f + jumpSize * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            eye.rectTransform.localScale = Vector3.one;
        }
    }
}
