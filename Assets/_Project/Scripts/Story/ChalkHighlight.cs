// CHALK HIGHLIGHT — the line of the blackboard that Lenz is talking about lights up: a ring and strokes of warm chalk that
// lie on top of the drawing. The prologue Timeline switches this object on when he comes to that line and off after it
// (activation tracks "Chalk ..."); while it is on, the script fades the chalk in, lets it breathe, and fades it out in time.
using UnityEngine;

namespace Axiom.Story
{
    [RequireComponent(typeof(Renderer))]
    public class ChalkHighlight : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer chalk;
        [Tooltip("How long the Timeline keeps it on; the chalk is gone by then.")]
        [SerializeField, Min(0.1f)] private float seconds = 5f;
        [SerializeField, Min(0.01f)] private float fadeSeconds = 0.7f;
        [Tooltip("The brightness moves between this and 1.")]
        [SerializeField, Range(0f, 1f)] private float lowest = 0.6f;
        [SerializeField, Min(0f)] private float breathsPerSecond = 0.45f;

        private MaterialPropertyBlock block; // changes this object only, not the material that all three share
        private float start;

        private void OnEnable()
        {
            block ??= new MaterialPropertyBlock();
            start = Time.time;
            Show(0f);
        }

        private void Update()
        {
            float t = Time.time - start;
            float fade = Mathf.Clamp01(Mathf.Min(t, seconds - t) / fadeSeconds);
            float breath = Mathf.Lerp(1f, lowest, 0.5f - 0.5f * Mathf.Cos(t * breathsPerSecond * 2f * Mathf.PI));
            Show(fade * breath);
        }

        private void Show(float strength)
        {
            block.SetColor(BaseColor, new Color(1f, 1f, 1f, strength));
            chalk.SetPropertyBlock(block);
        }
    }
}
