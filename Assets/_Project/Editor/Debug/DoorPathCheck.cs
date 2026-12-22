// DOOR PATH CHECK — finds doors that open but still cannot be walked through on the NavMesh.
// Menu: AXIOM/Debug/Check Paths Through Doors (Play mode). The checks after a NavMesh bake never cross a door, because
// closed doors carve the NavMesh. This one switches every door's NavMeshObstacle off, waits a moment for the NavMesh to
// fill the gaps, and then looks for a short walk from 1.2 m in front of each door to 1.2 m behind it.
// Stop Play afterwards: the doors stay "open" for the NPCs. Editor-only.
using Axiom.AI;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class DoorPathCheck
    {
        private const float WaitSeconds = 1.5f, MaxWalk = 5f;

        private static float checkAt;

        [MenuItem("AXIOM/Debug/Check Paths Through Doors")]
        private static void Run()
        {
            foreach (NavMeshObstacle obstacle in Obstacles()) obstacle.enabled = false;
            checkAt = Time.realtimeSinceStartup + WaitSeconds;
            EditorApplication.update += Check;
        }

        private static NavMeshObstacle[] Obstacles() =>
            Object.FindObjectsByType<NavMeshObstacle>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        private static void Check()
        {
            if (Time.realtimeSinceStartup < checkAt) return;
            EditorApplication.update -= Check;
            var path = new NavMeshPath();
            foreach (NavMeshObstacle obstacle in Obstacles())
            {
                Transform door = obstacle.transform;
                Vector3 floor = new Vector3(door.position.x, door.parent.position.y, door.position.z);
                string name = door.parent.name;
                bool onMesh = NavMesh.SamplePosition(floor + door.forward * 1.2f, out NavMeshHit a, 0.8f, NavMesh.AllAreas) &
                              NavMesh.SamplePosition(floor - door.forward * 1.2f, out NavMeshHit b, 0.8f, NavMesh.AllAreas);
                float walk = 0f;
                bool ok = onMesh && NavPaths.TryWalkingDistance(a.position, b.position, path, out walk) && walk < MaxWalk;
                string line = $"[DOORS] {name}: {(ok ? "ok" : !onMesh ? "no floor on one side" : $"NOT WALKABLE (shortest way {walk:0.0} m, {path.status})")}";
                if (ok) Debug.Log(line);
                else Debug.LogWarning(line + "; around it: " + Around(floor));
            }
        }

        // What stands in the doorway or right beside it, with its collider size.
        private static string Around(Vector3 floor)
        {
            string found = "";
            foreach (Collider c in Physics.OverlapBox(floor + Vector3.up, new Vector3(1.6f, 0.8f, 1.6f)))
                found += $"{c.transform.parent?.name}/{c.name} {c.bounds.center:F1} {c.bounds.size:F1}; ";
            return found;
        }

        [MenuItem("AXIOM/Debug/Check Paths Through Doors", true)]
        private static bool OnlyInPlayMode() => Application.isPlaying;
    }
}
