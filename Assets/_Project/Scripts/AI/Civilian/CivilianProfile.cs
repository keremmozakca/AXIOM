// Every tunable number of a civilian (student or janitor), in one asset (Assets/_Project/Data/Civilians).
// Vision, suspicion and hearing come from PerceptionProfile (the same sensors as the guards); this class adds
// movement and the reaction values of the GDD's civilian table (freeze 1 s, cower within reach, calm 10 s).
using UnityEngine;

namespace Axiom.AI.Civilian
{
    [CreateAssetMenu(fileName = "CivilianProfile", menuName = "AXIOM/AI/Civilian Profile")]
    public class CivilianProfile : PerceptionProfile
    {
        [Header("Movement (m/s, deg/s)")]
        [Min(0f)] public float walkSpeed = 1.3f;
        [Min(0f)] public float runSpeed = 4f;
        [Min(0f)] public float turnSpeed = 300f;

        [Header("Reactions")]
        [Tooltip("Notice: seconds the civilian freezes before it decides what to do.")]
        [Min(0f)] public float noticeTime = 1f;
        [Tooltip("AXIOM closer than this when the freeze ends = cower instead of running.")]
        [Min(0f)] public float cowerDistance = 4f;
        [Tooltip("Cower ends (and the civilian flees) once AXIOM is further away than this.")]
        [Min(0f)] public float cowerReleaseDistance = 6f;
        [Tooltip("Calm: seconds to wait before going back to the routine.")]
        [Min(0f)] public float calmTime = 10f;

        [Header("Reporting")]
        [Tooltip("A conscious guard within this distance is worth running to; otherwise the civilian flees.")]
        [Min(0f)] public float reportGuardRange = 30f;
        [Tooltip("How close to the guard the civilian must get to report.")]
        [Min(0.5f)] public float reportDistance = 2.5f;
        [Tooltip("Radius of the report on the radio channel (only the guard next to the civilian hears it).")]
        [Min(0f)] public float reportRadioRadius = 6f;
        [Tooltip("Gives up reporting (and flees) after this many seconds.")]
        [Min(1f)] public float reportTimeout = 20f;
    }
}
