// AUTOPLAY GOALS — answers "where must the player go for the current objective?" for the automatic player.
// Every object that completes an objective has a serialized field called "objective" (triggers, notes, levers, the
// fuse box, the panel door, the capacitor, the key on the archivist), so the goals are read from the scene itself and
// stay right when objectives are added or moved. Of several usable goals (three notes) the shortest walk wins.
// Two special cases: the archivist must be knocked out first, and a closed panel door sends us back to the fuse box.
using System.Collections.Generic;
using System.Reflection;
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Core;
using Axiom.Core.Objectives;
using Axiom.World;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.Autoplay
{
    public sealed class AutoplayGoals
    {
        public struct Goal
        {
            public string Name;
            public Vector3 Position;
            public IInteractable Interactable;   // hold Interact here (null = just walk into it)
            public GuardBrain Guard;             // sneak up on this guard first
        }

        private readonly List<(MonoBehaviour owner, ObjectiveData objective, Component helper)> owners = new();
        private readonly FuseBox fuse = Object.FindFirstObjectByType<FuseBox>();
        private readonly NavMeshPath path = new NavMeshPath();

        public AutoplayGoals()
        {
            foreach (MonoBehaviour owner in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (owner == null || owner is not (IInteractable or ObjectiveTrigger)) continue;
                FieldInfo field = owner.GetType().GetField("objective", BindingFlags.Instance | BindingFlags.NonPublic);
                if (field?.GetValue(owner) is not ObjectiveData objective) continue;
                Component helper = owner is ObjectiveTrigger ? owner.GetComponent<BoxCollider>() // looked up once, not every frame
                    : owner is GuardKeyCarrier ? owner.GetComponent<GuardBrain>() : null;
                owners.Add((owner, objective, helper));
            }
        }

        public bool TryFind(ObjectiveData current, Vector3 from, out Goal goal)
        {
            goal = default;
            float best = float.PositiveInfinity;
            foreach ((MonoBehaviour owner, ObjectiveData objective, Component helper) in owners)
            {
                if (objective != current || owner == null || !owner.gameObject.activeInHierarchy) continue;
                if (!Describe(owner, helper, out Goal candidate)) continue;
                float walk = Walk(from, candidate.Position);
                if (goal.Name != null && walk >= best) continue;
                best = walk;
                goal = candidate;
            }
            return goal.Name != null;
        }

        private bool Describe(MonoBehaviour owner, Component helper, out Goal goal)
        {
            goal = new Goal { Name = owner.name, Position = owner.transform.position };
            switch (owner)
            {
                case ObjectiveTrigger:
                    Bounds box = ((BoxCollider)helper).bounds;
                    goal.Position = new Vector3(box.center.x, box.min.y, box.center.z);
                    return true;
                case GuardKeyCarrier carrier when !carrier.CanInteract:
                    goal.Guard = (GuardBrain)helper;
                    return goal.Guard != null;
                case PanelDoorLock panel when !panel.CanInteract:
                    if (fuse == null || !fuse.CanInteract) return false;
                    goal = new Goal { Name = fuse.name, Position = fuse.Position, Interactable = fuse };
                    return true;
                case IInteractable usable when usable.CanInteract:
                    goal.Position = usable.Position;
                    goal.Interactable = usable;
                    return true;
                default:
                    return false;
            }
        }

        private float Walk(Vector3 from, Vector3 to)
        {
            if (!NavMesh.SamplePosition(from, out NavMeshHit a, 2f, NavMesh.AllAreas)) return float.PositiveInfinity;
            if (!AutoplayWalker.TryFloorUnder(to, out NavMeshHit b)) return float.PositiveInfinity;
            return NavPaths.TryWalkingDistance(a.position, b.position, path, out float distance) ? distance : float.PositiveInfinity;
        }
    }
}
