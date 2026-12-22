// The redesign's architecture on the main block (REDESIGN_PLAN §3, phase R2), called by MainBlockBuilder:
//   Facade (Courtyard side, z 26.5): the two lower storeys are tall brick lancet windows (Wall_TallWindow_4x8, built
//     by MainBlockBuilder); here a buttress at every second module joint with a pinnacle on top, the moulded
//     cornice and a stone balustrade along the roof line, pinnacles on the corners, and the central tower: a brick
//     block over the gate (x -4..4) with the rose window and the copper spire (top ~34 m).
//   East and west ends: a pediment over each.
//   Interiors: groin vaults under the Grand Corridor and east corridor ceilings, oak wainscot on their plain walls.
// Modules face -Z as modelled (buttress and cornice stand out towards -Z), so the Courtyard side uses yaw 180.
using UnityEngine;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class MainBlockOrnaments
    {
        private const float West = -32.25f, East = 32.25f, Facade = MainBlockBuilder.Facade, Roof = 12f;
        private const float TowerHalf = 4f, TowerDepth = 8.5f, TowerTop = 20f;

        public static void BuildFacade(Transform geo)
        {
            Transform group = GreyboxKit.Group(geo, "Ornaments");
            // Buttresses at every second joint of the window runs on both sides of the gate (runs from the corners to x +-2).
            foreach (float sign in new[] { -1f, 1f })
            {
                float from = sign < 0 ? West : 2f, to = sign < 0 ? -2f : East;
                int count = ModuleCount(to - from);
                float step = (to - from) / count;
                for (int k = 2; k < count; k += 2)
                {
                    float x = from + step * k;
                    Module(group, "Buttress_8m", new Vector3(x, 0f, Facade + 0.25f), 180f, null, $"Buttress_{x:0}");
                    Module(group, "Pinnacle_3m", new Vector3(x, 8.2f, Facade + 0.7f), 0f, null, $"Buttress_Pinnacle_{x:0}");
                }
            }
            WallRun(group, "Cornice_N", new Vector3(West, Roof - 0.6f, Facade + 0.25f), new Vector3(East, Roof - 0.6f, Facade + 0.25f),
                All("Cornice_4m"), 180f);
            WallRun(group, "Balustrade_N_W", new Vector3(West, Roof + 0.4f, Facade + 0.1f), new Vector3(-TowerHalf, Roof + 0.4f, Facade + 0.1f), All("Balustrade_4m"));
            WallRun(group, "Balustrade_N_E", new Vector3(TowerHalf, Roof + 0.4f, Facade + 0.1f), new Vector3(East, Roof + 0.4f, Facade + 0.1f), All("Balustrade_4m"));
            foreach (float x in new[] { West, East })
                Module(group, "Pinnacle_3m", new Vector3(x, Roof + 0.4f, Facade), 0f, null, $"Corner_Pinnacle_{x:0}");

            // Central tower over the gate: brick walls on four sides from the roof line to 20 m, rose window, spire.
            float back = Facade - TowerDepth;
            for (int c = 0; c < 2; c++)
            {
                float y = Roof + 4f * c;
                WallRun(group, $"Tower_N_{c}", new Vector3(-TowerHalf, y, Facade), new Vector3(TowerHalf, y, Facade), All("Wall_Brick_4m"));
                WallRun(group, $"Tower_S_{c}", new Vector3(-TowerHalf, y, back), new Vector3(TowerHalf, y, back), All("Wall_Brick_4m"));
                WallRun(group, $"Tower_W_{c}", new Vector3(-TowerHalf, y, back), new Vector3(-TowerHalf, y, Facade), All("Wall_Brick_4m"));
                WallRun(group, $"Tower_E_{c}", new Vector3(TowerHalf, y, back), new Vector3(TowerHalf, y, Facade), All("Wall_Brick_4m"));
            }
            foreach (float x in new[] { -TowerHalf, TowerHalf })
            foreach (float z in new[] { back, Facade })
            {
                Module(group, "Pillar_4m", new Vector3(x, Roof, z), 0f, null, $"Tower_Pier_{x:0}_{z:0}_0");
                Module(group, "Pillar_4m", new Vector3(x, Roof + 4f, z), 0f, null, $"Tower_Pier_{x:0}_{z:0}_1");
                Module(group, "Pinnacle_3m", new Vector3(x, TowerTop, z), 0f, null, $"Tower_Pinnacle_{x:0}_{z:0}");
            }
            Module(group, "RoseWindow_6m", new Vector3(0f, Roof + 1f, Facade + 0.45f), 180f, null, "RoseWindow_N");
            Module(group, "Spire_Central", new Vector3(0f, TowerTop, Facade - TowerDepth * 0.5f), 22.5f, null, "Spire_Central");

            // Pediments over the east and west ends (the theatre sees the west one).
            Module(group, "Pediment_8m", new Vector3(West - 0.3f, Roof + 0.4f, 7f), 90f, null, "Pediment_W");
            Module(group, "Pediment_8m", new Vector3(East + 0.3f, Roof + 0.4f, 7f), -90f, null, "Pediment_E");
        }

        // Groin vaults just under the flat ceilings (springing 1.5 m lower) and wainscot on the plain corridor walls.
        public static void BuildInteriors(Transform geo, float ceiling)
        {
            Transform group = GreyboxKit.Group(geo, "Interiors");
            float spring = ceiling - 0.15f - 1.5f;
            for (float x = -30f; x <= 30f; x += 4f)
                Module(group, "Vault_Ceiling_4x4", new Vector3(x, spring, 23.5f), 0f, new Vector3(1f, 1f, 1.5f), $"Vault_GC_{x:0}");
            for (float z = -10f; z <= 18f; z += 4f)
                Module(group, "Vault_Ceiling_4x4", new Vector3(14.5f, spring, z), 90f, new Vector3(1f, 1f, 1.1f), $"Vault_EC_{z:0}"); // the module's X runs along the corridor
        }

        // A plain corridor wall run with oak panelling (both faces), in place of a plaster wall run.
        public static System.Func<int, int, string> Wainscot => All("Wainscot_Wall_4m");
    }
}
