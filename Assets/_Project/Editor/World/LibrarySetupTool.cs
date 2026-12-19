// Edit-mode tool. Menu: AXIOM/Setup/15. Build Library (Zone 3) and Rewire Academy.
// Adding a zone touches several earlier steps, so this runs them in order, each saving Academy.unity:
//   3  level geometry (Amphitheatre, Courtyard, Library) and NavMesh bake
//   4  guards (the Library's hall guard and the archivist join the Courtyard pair)
//   5  checkpoints (the Library checkpoint joins the list), game state, HUD
//   9  lighting (desk lamp islands, note lamps, light zones)
//   13 music (the alert-level manager must know the new guards)
//   14 objectives and gameplay objects (notes, key, doors, bolt lever), NavMesh re-bake
// Every step is safe to run again on its own too.
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LibrarySetupTool
    {
        [MenuItem("AXIOM/Setup/15. Build Library (Zone 3) and Rewire Academy")]
        public static void Run()
        {
            AcademyGreyboxTool.Run();
            GuardSetupTool.Run();
            GameUiSetupTool.Run();
            LightingSetupTool.Run();
            MusicSetupTool.Run();
            ObjectiveSetupTool.Build(rebuildLevel: false);
            Debug.Log("[AXIOM] Library built and the Academy rewired (steps 3, 4, 5, 9, 13, 14).");
        }
    }
}
