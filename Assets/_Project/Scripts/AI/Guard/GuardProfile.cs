// Every tunable number of a Concordat guard, in one asset (Assets/_Project/Data/Guards).
// Vision, suspicion and hearing values are inherited from PerceptionProfile; this class adds movement,
// search, chase and combat values. Change a value in the Inspector — even in Play mode — and every guard
// using this profile reacts at once. Default values come from the GDD ("NPC yapay zekâsı" section).
using UnityEngine;

namespace Axiom.AI.Guard
{
    [CreateAssetMenu(fileName = "GuardProfile", menuName = "AXIOM/AI/Guard Profile")]
    public class GuardProfile : PerceptionProfile
    {
        [Header("Movement (m/s)")]
        [Min(0f)] public float walkSpeed = 1.6f;
        [Min(0f)] public float investigateSpeed = 1.3f;
        [Min(0f)] public float runSpeed = 4.5f;
        [Tooltip("Degrees per second when turning on the spot.")]
        [Min(0f)] public float turnSpeed = 240f;

        [Header("Vision bonus")]
        [Tooltip("Vision range multiplier gained for good after a search ends empty-handed (GDD: +20 %).")]
        [Min(1f)] public float visionBonusAfterSearch = 1.2f;

        [Header("Team")]
        [Tooltip("How many guards, the nearest first, go and look when several hear the same noise. The others look that way.")]
        [Min(1)] public int noiseResponders = 2;
        [Tooltip("How long (s) the others watch in the direction of the noise.")]
        [Min(0f)] public float listenSeconds = 4f;

        [Tooltip("Longest walk (m) to a radio call for a guard on patrol. Farther away he only looks that way: without this, " +
                 "guards who come call others in turn, until half the Academy is there.")]
        [Min(0f)] public float radioWalkDistance = 40f;
        [Tooltip("The same for a guard at a post: he does not leave it for a call farther away than this walk (m).")]
        [Min(0f)] public float postRadioWalkDistance = 15f;

        [Header("Investigate and Search")]
        [Min(0f)] public float investigateLookTime = 3f;
        [Min(0f)] public float searchRadius = 8f;
        [Min(1)] public int searchPointCount = 3;
        [Min(0f)] public float searchDuration = 15f;

        [Header("Chase")]
        [Tooltip("Seconds without seeing the player before Chase turns into Search.")]
        [Min(0f)] public float loseSightTime = 4f;
        [Tooltip("Radio range: guards closer than this to the caller come to investigate.")]
        [Min(0f)] public float radioRadius = 25f;

        [Header("Attack")]
        [Tooltip("Seconds a guard aims after the player is spotted before the first attack (time to react).")]
        [Min(0f)] public float aimTime = 0.8f;
        [Tooltip("Chase turns into Attack inside this distance. Attack only stops beyond Pistol Range, so the guard " +
                 "closes in instead of sniping from the edge of its range.")]
        [Min(0f)] public float engageRange = 8f;
        [Tooltip("Inside this distance he takes the baton instead of the pistol.")]
        [Min(0f)] public float batonRange = 2f;
        [Tooltip("A blow lands only if the player is still within this distance at the end of the swing.")]
        [Min(0f)] public float batonReach = 2.4f;
        [Tooltip("Seconds from the start of the swing to the blow. Matches the clip Sword_Attack, where the arm comes forward after 0.43 s.")]
        [Min(0f)] public float batonHitDelay = 0.46f;
        [Tooltip("Seconds to change between pistol and baton.")]
        [Min(0f)] public float weaponSwapTime = 0.35f;
        [Min(0f)] public float batonDamage = 20f;
        [Min(0f)] public float batonCooldown = 1.2f;
        [Min(0f)] public float pistolRange = 12f;
        [Min(0f)] public float pistolDamage = 10f;
        [Min(0f)] public float pistolCooldown = 1.5f;
        [Tooltip("Hit chance at baton range. It falls linearly to Pistol Accuracy At Max Range.")]
        [Range(0f, 1f)] public float pistolAccuracy = 0.7f;
        [Range(0f, 1f)] public float pistolAccuracyAtMaxRange = 0.3f;
        [Tooltip("Accuracy multiplier when the player moves faster than FastTargetSpeed (GDD: harder to hit).")]
        [Range(0f, 1f)] public float movingTargetAccuracy = 0.4f;
        [Min(0f)] public float fastTargetSpeed = 3.5f;
        [Min(0f)] public float gunshotNoiseRadius = 25f;
    }
}
