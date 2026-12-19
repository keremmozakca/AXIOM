// Edit-mode tool. Menu: AXIOM/Setup/15. Rebuild Academy Zones and Rewire.
// Adding a zone touches several earlier steps, so this runs them in order, each saving Academy.unity:
//   3  level geometry (Amphitheatre, Courtyard, Library, Laboratory) and NavMesh bake
//   4  guards (two per zone in the Courtyard and Library, three in the Laboratory)
//   5  checkpoints (one per zone), game state, HUD
//   9  lighting (lamps, light zones, the Laboratory's powered and emergency lamps)
//   13 music (the alert-level manager must know every guard)
//   14 objectives and gameplay objects (gates, notes, key, fuse box, panel door, capacitor), NavMesh re-bake
// Every step is safe to run again on its own too.
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class AcademyRebuildTool
    {
        [MenuItem("AXIOM/Setup/15. Rebuild Academy Zones and Rewire")]
        public static void Run()
        {
            AcademyGreyboxTool.Run();
            GuardSetupTool.Run();
            GameUiSetupTool.Run();
            LightingSetupTool.Run();
            MusicSetupTool.Run();
            ObjectiveSetupTool.Build(rebuildLevel: false);
            Debug.Log("[AXIOM] Academy zones rebuilt and rewired (steps 3, 4, 5, 9, 13, 14).");
        }
    }
}
