// Edit-mode tool. Menu: AXIOM/Setup/15. Rebuild Academy Zones and Rewire.
// Adding a zone touches several earlier steps, so this runs them in order, each saving Academy.unity:
//   3  level geometry (Amphitheatre, Courtyard, Library, Laboratory, Clock Tower) and NavMesh bake
//   27 landscape round the hilltop: forest and city (scenery only)
//   4  guards (Courtyard 2, Library 2, Laboratory 3, Clock Tower 2)
//   17 civilians (6 students in the Amphitheatre, 3 students and a janitor in the Library)
//   5  checkpoints (one per zone), game state, HUD
//   9  lighting (lamps, light zones, the Laboratory's powered and emergency lamps)
//   13 music (the alert-level manager must know every guard)
//   14 objectives and gameplay objects (gates, notes, key, fuse box, panel door, capacitor, plans, radio,
//      general alarm, escape), NavMesh re-bake
//   16 victory screen and run stats (after 14, which wires the victory to the last objective)
//   7  resonator (prefab, pool, thrower, throw arc and hearing ring)
//   18 Volta trap (pool, placer and preview, guard Recover transition)
//   19 gadget selection (keys 1-3, wheel, D-pad, HUD gadget wheel)
//   22 Mesmer Lens (gadget slot 3, Q / RB, a command receiver on every guard; after 14, which makes the door order)
//   28 using gadgets (spares in the level, throw and place animation, HUD hints, slow motion; after 7, 18, 19 and 22)
//   31 hiding bodies (the player's drag, its prompt and hint, the canvas sheets; after 14, which rebuilds the prompt)
//   29 difficulty (NPC profiles, belt, traps and hints read the chosen level; after 14, 18, 28 and 31, which rebuild them)
//   23 prologue (Timeline, Lenz, Kessler, dialogue, chalk controls; after 14 and 22: the book and the lens)
//   24 ambient sound (zone beds, coil / capacitor hum under the lab's powered and live objects, clock tick)
//   25 voices (the guards' barks; the story's lines and Kessler's loudspeaker, which need the boxes and actors of 23)
//   30 texts (language settings, check that every label has its key)
//   26 occlusion culling bake (last, once the geometry is final)
//   21 VFX and camera shake (pooled effects, Volta arc, impulses; after 14 and 18, which rebuild what it dresses)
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
            LandscapeSetupTool.Run();
            GuardSetupTool.Run();
            CivilianSetupTool.Run();
            GameUiSetupTool.Run();
            LightingSetupTool.Run();
            MusicSetupTool.Run();
            ObjectiveSetupTool.Build(rebuildLevel: false);
            VictoryScreenBuilder.Run();
            ResonatorSetupTool.Run();
            VoltaSetupTool.Run();
            GadgetSelectionSetupTool.Run();
            VfxSetupTool.Run();
            MesmerSetupTool.Run();
            GadgetUseSetupTool.Run();
            BodyHidingSetupTool.Run();
            DifficultySetupTool.Run();
            PrologueSetupTool.Run();
            ClosingSetupTool.Run();
            AmbienceSetupTool.Run();
            VoiceSetupTool.Run();
            LocalizationSetupTool.Run();
            OcclusionBakeTool.Run(); // last: the geometry is final now
            Debug.Log("[AXIOM] Academy zones rebuilt and rewired (steps 3, 27, 4, 17, 5, 9, 13, 14, 16, 7, 18, 19, 21, 22, 28, 31, 29, 23, 32, 24, 25, 30, 26).");
        }
    }
}
