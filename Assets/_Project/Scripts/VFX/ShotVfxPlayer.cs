// SHOT → VFX. Listens to the ShotEventChannel and draws every pistol shot: the flash at the muzzle, the bullet's streak and,
// when it hits the level, sparks thrown off the surface. Everything comes from the pool placed in the scene.
using Axiom.Core.Events;
using UnityEngine;

namespace Axiom.VFX
{
    public class ShotVfxPlayer : MonoBehaviour
    {
        [SerializeField] private ShotEventChannel shotChannel;
        [SerializeField] private VfxPool pool;
        [Tooltip("Pre-placed and disabled. Used in turn.")]
        [SerializeField] private BulletTracer[] tracers;
        [SerializeField, Min(0.1f)] private float sparkScale = 0.6f;

        private int next;

        private void OnEnable() => shotChannel.Raised += OnShot;

        private void OnDisable() => shotChannel.Raised -= OnShot;

        private void OnShot(ShotEvent shot)
        {
            pool.Play(VfxKind.MuzzleFlash, shot.Muzzle, Quaternion.LookRotation(shot.End - shot.Muzzle));
            tracers[next].Show(shot.Muzzle, shot.End);
            next = (next + 1) % tracers.Length;
            if (shot.HitSurface) pool.Play(VfxKind.Sparks, shot.End + shot.Normal * 0.03f, Quaternion.LookRotation(shot.Normal), sparkScale);
        }
    }
}
