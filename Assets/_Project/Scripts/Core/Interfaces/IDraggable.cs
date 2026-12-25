// A body the player can take under the arms and drag away (a knocked-out guard: GuardBody).
// The player's PlayerBodyDrag calls Grab once, Follow every frame while he pulls, and in the end Drop or HideIn.
using Axiom.World;
using UnityEngine;

namespace Axiom.Core
{
    public interface IDraggable
    {
        Vector3 GripPoint { get; }      // on the floor under his shoulders
        Vector3 FeetPoint { get; }
        Transform LeftArm { get; }      // where the player's hands take hold
        Transform RightArm { get; }

        void Grab();
        // Shoulders to `grip`, lifted `lift` metres off the floor; the feet trail behind. Returns how far (m) the shoulders
        // stayed away from the grip, because his legs caught on a wall.
        float Follow(Vector3 grip, float lift);
        void Drop();
        void HideIn(HidingPlace place);
    }
}
