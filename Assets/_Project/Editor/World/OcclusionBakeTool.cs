// Edit-mode tool for ROADMAP Faz 4 (performance). Menu: AXIOM/Setup/26. Bake Occlusion Culling (Academy).
// Bakes Unity's occlusion data for the Academy, so the camera skips everything hidden behind walls (the Library
// and the Laboratory are not drawn while you stand in the Courtyard). Occluders and occludees are the static
// level pieces: the architecture kit prefabs and the KitPlacer boxes are marked Occluder / Occludee Static.
// Moving things (NPCs, the player, gadgets) are still hidden behind walls through dynamic occlusion.
// Lighting is NOT baked on purpose: the Laboratory blackout switches its lamps off and on during play, which
// baked light cannot do, and the frame time is already ~6 ms at 1080p (measured with Measure Frame Rate).
// Run after the level has been built (step 15 runs it at the end). Saves Academy.unity. Safe to run again.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class OcclusionBakeTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";

        private const string DataPath = "Assets/_Project/Scenes/Academy/OcclusionCullingData.asset";

        [MenuItem("AXIOM/Setup/26. Bake Occlusion Culling (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            // Walls are 0.5 m thick and doors 2.4 m wide: occluders smaller than 2 m are not worth testing,
            // gaps under 0.25 m (railings, arrow slits) must not let the camera see through.
            StaticOcclusionCulling.smallestOccluder = 2f;
            StaticOcclusionCulling.smallestHole = 0.25f;
            StaticOcclusionCulling.backfaceThreshold = 100f;

            double started = EditorApplication.timeSinceStartup;
            bool done = StaticOcclusionCulling.Compute();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log(done
                ? $"[AXIOM] Occlusion culling baked in {EditorApplication.timeSinceStartup - started:0} s ({new System.IO.FileInfo(DataPath).Length / 1024} KB)."
                : "[AXIOM] Occlusion bake failed. Open Window > Rendering > Occlusion Culling to see why.");
        }
    }
}
