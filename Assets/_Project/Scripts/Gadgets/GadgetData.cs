// Every tunable value of one gadget, in one asset (Assets/_Project/Data/Gadgets).
// The same class serves all gadgets; each one reads the fields it needs. For the Acoustic Resonator:
// Effect Radius = noise radius (12 m), Effect Duration = ringing time (2 s), plus the throw values.
// Default values come from the GDD ("Bilim aletleri" table).
using UnityEngine;

namespace Axiom.Gadgets
{
    [CreateAssetMenu(fileName = "GadgetData", menuName = "AXIOM/Gadgets/Gadget Data")]
    public class GadgetData : ScriptableObject
    {
        [Tooltip("Its texts in AXIOM_Texts.csv: <key>.name (HUD panel), <key>.short (gadget wheel) and <key>.hint (how to use it).")]
        public string textKey = "gadget.resonator";
        [Tooltip("Its picture in the gadget wheel.")]
        public Sprite icon;

        [Header("Charges")]
        [Min(0)] public int startCharges = 3;
        [Min(1)] public int maxCharges = 3;

        [Header("Effect")]
        [Tooltip("Resonator: radius of the noise event in metres.")]
        [Min(0f)] public float effectRadius = 12f;
        [Tooltip("Resonator: how long it rings (light and sound) after the first impact, in seconds.")]
        [Min(0f)] public float effectDuration = 2f;

        [Header("Throw (throwable gadgets only)")]
        [Min(0f)] public float throwSpeed = 15f;
        [Tooltip("Degrees the throw is tilted up from where the camera looks, so the arc is a lob.")]
        [Range(0f, 45f)] public float throwUpAngle = 20f;
        [Tooltip("Seconds a thrown gadget lies on the floor before it goes back to the pool.")]
        [Min(0f)] public float lifetime = 8f;

        public string NameKey => textKey + ".name";
        public string ShortNameKey => textKey + ".short";
        public string HintKey => textKey + ".hint";
    }
}
