// Furniture of the Grand Corridor and the east corridor (REDESIGN_PLAN §4 and §6, phase R3), called by
// MainBlockBuilder. Everything stands along the walls, so the patrol lines in the middle stay free:
//   Grand Corridor : south wall (between the gas lamps) founders' portraits, benches, instrument cases, marble busts in
//                    the lamp light, a notice board; north wall radiators under the windows and a Concordat banner on
//                    each side of the barred gate; a carpet runner along the middle.
//   East corridor  : portraits, a bench, radiators, notice boards with the curfew decree, a banner on the end wall.
// Standing pieces are cover and block the guards' sight.
using UnityEngine;
using static Axiom.EditorTools.Furnish;

namespace Axiom.EditorTools
{
    public static class CorridorFurnitureBuilder
    {
        private const float PortraitHeight = 1.85f;
        private static readonly Vector3 Case = new Vector3(1.5f, 1.8f, 0.6f), Bench = new Vector3(2f, 0.9f, 0.5f),
            Bust = new Vector3(0.5f, 1.75f, 0.5f), Radiator = new Vector3(1f, 0.65f, 0.2f);

        public static void Build(Transform geo)
        {
            BuildGrandCorridor(Group(geo, "Furniture_GrandCorridor"));
            BuildEastCorridor(Group(geo, "Furniture_EastCorridor"));
        }

        private static void BuildGrandCorridor(Transform g)
        {
            Vector3 At(float x, float y) => new Vector3(x, y, 23.5f);
            float[] portraits = { -28f, -20f, -4.4f, 4.4f, 21.3f, 29f };
            for (int i = 0; i < portraits.Length; i++)
                PropKit.OnWall(g, $"PROP_Portrait_{i}", At(portraits[i], PortraitHeight), Vector3.back);
            foreach (float x in new[] { -28f, 4.4f, 29f }) AgainstWall(g, "PROP_Bench_Corridor", Bench, At(x, 0.8f), Vector3.back);
            foreach (float x in new[] { -21.8f, 23f }) AgainstWall(g, "PROP_DisplayCase", Case, At(x, 0.8f), Vector3.back);
            foreach (float x in new[] { -16f, -8f, 8f }) AgainstWall(g, "PROP_Bust_Plinth", Bust, At(x, 0.8f), Vector3.back);
            PropKit.OnWall(g, "PROP_NoticeBoard", At(-10.8f, 1.2f), Vector3.back);

            // North wall: window centres of the facade runs (step 3.78 m), the ray stays below the sills.
            foreach (float x in new[] { -26.6f, -19f, -11.5f, 11.5f, 19f, 26.6f })
                AgainstWall(g, "PROP_Radiator", Radiator, At(x, 0.6f), Vector3.forward);
            foreach (float x in new[] { -5.8f, 5.8f }) PropKit.OnWall(g, "PROP_Banner", At(x, 0.8f), Vector3.forward);

            for (float x = -28f; x <= 28f; x += 4f) Flat(g, "PROP_Carpet_Runner", new Vector3(x, 0f, 23.5f), 90f);
        }

        private static void BuildEastCorridor(Transform g)
        {
            Vector3 At(float z, float y) => new Vector3(14.5f, y, z);
            PropKit.OnWall(g, "PROP_Portrait_6", At(17f, PortraitHeight), Vector3.left);
            PropKit.OnWall(g, "PROP_Portrait_7", At(12f, PortraitHeight), Vector3.left);
            AgainstWall(g, "PROP_Bench_Corridor", Bench, At(12f, 0.8f), Vector3.left);
            AgainstWall(g, "PROP_Radiator", Radiator, At(7.5f, 0.8f), Vector3.left);
            PropKit.OnWall(g, "PROP_NoticeBoard", At(3f, 1.2f), Vector3.left);

            AgainstWall(g, "PROP_Bust_Plinth", Bust, At(12f, 0.8f), Vector3.right);
            PropKit.OnWall(g, "PROP_Portrait_5", At(4.2f, PortraitHeight), Vector3.right);
            AgainstWall(g, "PROP_DisplayCase", Case, At(-0.4f, 0.8f), Vector3.right);
            PropKit.OnWall(g, "PROP_NoticeBoard", At(-10.8f, 1.2f), Vector3.right);
            PropKit.OnWall(g, "PROP_Banner", At(-8f, 0.8f), Vector3.back);

            for (float z = -10f; z <= 18f; z += 4f) Flat(g, "PROP_Carpet_Runner", new Vector3(14.5f, 0f, z), 0f);
        }
    }
}
