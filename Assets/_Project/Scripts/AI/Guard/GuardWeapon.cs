// GUARD WEAPON — what the guard has in his hands, so the player can read his mood from afar:
//   Patrol, Post, Listen, Commanded  -> Nothing: revolver in the holster, baton on the belt
//   Suspicious, Investigate, Search  -> Lowered: revolver drawn, pointing at the floor ahead (a lantern bearer keeps his lantern)
//   Chase                            -> Pistol: aims at the player
//   Attack                           -> Pistol or Baton; GuardAttackState chooses by distance (Hold)
//   Stunned, Unconscious             -> Nothing
// It listens to GuardBrain.StateChanged. Each weapon exists twice, on the belt and in the hand (both placed in the prefab);
// drawing one shows the copy in the hand and hides the one on the belt. The copy in the hand is a child of the hand bone, so
// it cannot slip. The Animator's "Weapon" number drives the weapon layers (WeaponLayerBuilder), the legs keep walking.
// This class only shows an attack: damage and hit chance are decided in GuardAttackState.
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.AI.Guard
{
    public class GuardWeapon : MonoBehaviour
    {
        public enum Held { Nothing = 0, Lowered = 1, Pistol = 2, Baton = 3 } // the numbers of the Animator's "Weapon"

        private static readonly int WeaponId = Animator.StringToHash("Weapon");
        private static readonly int ShootId = Animator.StringToHash("Shoot");
        private static readonly int SwingId = Animator.StringToHash("Swing");
        private static readonly int AimPitchId = Animator.StringToHash("AimPitch");

        [SerializeField] private GuardBrain brain;
        [SerializeField] private Animator animator;
        [SerializeField] private ShotEventChannel shotChannel;
        [Header("Models (placed in the prefab)")]
        [SerializeField] private GameObject pistolInHand;
        [SerializeField] private GameObject pistolInHolster;
        [SerializeField] private GameObject batonInHand;
        [SerializeField] private GameObject batonOnBelt;
        [Tooltip("The end of the barrel: shots start here.")]
        [SerializeField] private Transform muzzle;
        [Header("Handling")]
        [Tooltip("On: he only draws to chase, because his right hand holds the lantern.")]
        [SerializeField] private bool carriesLantern;
        [Tooltip("Seconds until a weapon that is put away disappears from the hand (the arm goes down first). Not used by a lantern bearer: he needs the hand at once.")]
        [SerializeField, Min(0f)] private float putAwayTime = 0.2f;
        [Tooltip("Height of the shoulder (m): the pistol is raised or lowered from here towards the player.")]
        [SerializeField, Min(0f)] private float shoulderHeight = 1.4f;
        [Header("Missed shots")]
        [Tooltip("What a bullet stops at.")]
        [SerializeField] private LayerMask surfaces;
        [Tooltip("A missed shot passes the player's chest at a distance (m) between these two.")]
        [SerializeField] private Vector2 missBy = new Vector2(0.4f, 0.9f);
        [SerializeField, Min(1f)] private float longestShot = 40f;

        public Held InHand { get; private set; }
        public Transform Muzzle => muzzle;

        private void Awake()
        {
            ShowModels();
            enabled = false;
            brain.StateChanged += OnStateChanged;
        }

        private void OnDestroy() => brain.StateChanged -= OnStateChanged;

        private void OnStateChanged(string state)
        {
            switch (state)
            {
                case "Suspicious": case "Investigate": case "Search":
                    Hold(carriesLantern ? Held.Nothing : Held.Lowered);
                    break;
                case "Chase":
                    Hold(Held.Pistol);
                    break;
                case "Attack": // the state picks pistol or baton itself
                    break;
                default:
                    Hold(Held.Nothing);
                    break;
            }
        }

        // Returns true when he had to change what is in his hand.
        public bool Hold(Held weapon)
        {
            if (weapon == InHand) return false;
            InHand = weapon;
            animator.SetInteger(WeaponId, (int)weapon);
            enabled = weapon == Held.Pistol; // Update only has work to do while he aims
            CancelInvoke(nameof(ShowModels));
            if (weapon == Held.Nothing && !carriesLantern) Invoke(nameof(ShowModels), putAwayTime);
            else ShowModels();
            return true;
        }

        private void ShowModels()
        {
            bool pistol = InHand == Held.Pistol || InHand == Held.Lowered;
            pistolInHand.SetActive(pistol);
            pistolInHolster.SetActive(!pistol);
            batonInHand.SetActive(InHand == Held.Baton);
            batonOnBelt.SetActive(InHand != Held.Baton);
        }

        // Raises or lowers the pistol to the height of the player's chest (stairs, galleries, a crouching player).
        private void Update()
        {
            Vector3 toChest = brain.Target.Chest - (transform.position + Vector3.up * shoulderHeight);
            float flat = new Vector2(toChest.x, toChest.z).magnitude;
            animator.SetFloat(AimPitchId, Mathf.Atan2(toChest.y, flat) * Mathf.Rad2Deg, 0.1f, Time.deltaTime);
        }

        public void Swing() => animator.SetTrigger(SwingId);

        // Shows one shot. A hit ends at the player's chest; a miss flies past it until something stops it.
        public void Fire(bool hit)
        {
            animator.SetTrigger(ShootId);
            Vector3 start = muzzle.position, chest = brain.Target.Chest;
            if (hit)
            {
                shotChannel.Raise(new ShotEvent(start, chest, (start - chest).normalized, false));
                return;
            }
            Vector3 aside = Vector3.Cross(Vector3.up, chest - start).normalized * (Random.value < 0.5f ? -1f : 1f);
            Vector3 past = chest + (aside + Vector3.up * Random.Range(-0.2f, 0.6f)).normalized * Random.Range(missBy.x, missBy.y);
            Vector3 direction = (past - start).normalized;
            bool struck = Physics.Raycast(start, direction, out RaycastHit wall, longestShot, surfaces, QueryTriggerInteraction.Ignore);
            shotChannel.Raise(struck
                ? new ShotEvent(start, wall.point, wall.normal, true)
                : new ShotEvent(start, start + direction * longestShot, -direction, false));
        }
    }
}
