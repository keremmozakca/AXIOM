// Furniture and machines of the Laboratory wing (called by LabBuilder; positions are zone-local = world).
//   Workbenches (0.9 m: crouch cover) with apparatus on top, tall machine cabinets along the side walls (full
//   cover), crates in front of the entrance (so a player arriving at the checkpoint is not in plain view), the
//   two Tesla coils' bases and windings (their glowing tops and lights are lamps: LabLightsBuilder), and the
//   HELIOS capacitor's platform, core, insulators and cables (its live glow: LabGameplayBuilder).
// Solid pieces are static boxes with colliders and not walkable; apparatus on the benches are visual props.
using UnityEngine;
using static Axiom.EditorTools.KitPlacer;

namespace Axiom.EditorTools
{
    public static class LabFurnitureBuilder
    {
        public static readonly Vector3 CoilWest = new Vector3(-1f, 0f, 110.5f);
        public static readonly Vector3 CoilEast = new Vector3(9f, 0f, 110.5f);
        public static readonly Vector3 Capacitor = new Vector3(4f, 0f, 127.5f);
        public const float CoilHeight = 3.6f;

        public static void Build(Transform geo)
        {
            Transform group = GreyboxKit.Group(geo, "Furniture");
            Bench(group, "Bench_SW", new Vector3(-4f, 0f, 101f), new Vector3(3.2f, 0.9f, 1.2f));
            Bench(group, "Bench_S", new Vector3(3f, 0f, 101f), new Vector3(3.2f, 0.9f, 1.2f));
            Bench(group, "Bench_Centre", new Vector3(4f, 0f, 113f), new Vector3(3.2f, 0.9f, 1.2f));
            Bench(group, "Bench_NW", new Vector3(-4f, 0f, 117.6f), new Vector3(3.2f, 0.9f, 1f));
            Bench(group, "Bench_NE", new Vector3(12f, 0f, 117.6f), new Vector3(3.2f, 0.9f, 1f));
            Bench(group, "Bench_Capacitor", new Vector3(11.2f, 0f, 122f), new Vector3(1.2f, 0.9f, 3f));

            foreach (float z in new[] { 104f, 116f }) Cabinet(group, $"Cabinet_W_{z:0}", new Vector3(-7.5f, 0f, z), 1f);
            foreach (float z in new[] { 104f, 108f, 112f }) Cabinet(group, $"Cabinet_E_{z:0}", new Vector3(15.5f, 0f, z), -1f);

            Crates(Box(group, "Crates_Entrance", new Vector3(10f, 0.6f, 102.5f), new Vector3(2.6f, 1.2f, 1f), "Wood"), 1f, -0.65f, 0.65f);
            Crates(Box(group, "Crate_Entrance_Top", new Vector3(10.6f, 1.5f, 102.5f), new Vector3(0.8f, 0.6f, 0.8f), "Wood"), 0.55f, 0f);
            Crates(Box(group, "Crate_Capacitor_A", new Vector3(-2.8f, 0.6f, 124.5f), new Vector3(1.2f, 1.2f, 1.2f), "Wood"), 1f, 0f);
            Crates(Box(group, "Crate_Capacitor_B", new Vector3(-2.8f, 0.4f, 126.1f), new Vector3(0.8f, 0.8f, 0.8f), "Wood"), 0.66f, 0f);

            Coil(group, "TeslaCoil_W", CoilWest);
            Coil(group, "TeslaCoil_E", CoilEast);
            CapacitorBody(group);
        }

        // Replaces a crate box with crate models (1.2 m cubes scaled evenly by `scale`), one at each local X offset.
        private static void Crates(GameObject box, float scale, params float[] xs)
        {
            if (!PropKit.Exists("PROP_Crate")) return;
            float half = box.GetComponent<BoxCollider>().size.y * 0.5f;
            PropKit.Hide(box);
            for (int i = 0; i < xs.Length; i++)
            {
                GameObject crate = PropKit.Place(box.transform, "PROP_Crate", new Vector3(xs[i], -half, 0f), i * 7f - 4f);
                crate.transform.localScale = Vector3.one * scale;
            }
        }

        private static void Bench(Transform group, string name, Vector3 floor, Vector3 size)
        {
            GameObject bench = Box(group, name, floor + Vector3.up * size.y * 0.5f, size, "Wood");
            if (PropKit.Dress(bench, "PROP_Workbench", size.x >= size.z ? 0f : 90f) != null) return; // the model has its own apparatus
            Transform t = bench.transform;
            float top = size.y * 0.5f;
            bool alongX = size.x >= size.z;
            Vector3 step = alongX ? new Vector3(size.x * 0.3f, 0f, 0f) : new Vector3(0f, 0f, size.z * 0.3f);
            Prop(t, "Jar_A", -step + Vector3.up * (top + 0.2f), new Vector3(0.22f, 0.4f, 0.22f), "Marble");
            Prop(t, "Jar_B", -step * 0.6f + Vector3.up * (top + 0.14f), new Vector3(0.16f, 0.28f, 0.16f), "Marble");
            Prop(t, "Instrument", Vector3.up * (top + 0.15f), new Vector3(0.6f, 0.3f, 0.4f), "Concordat");
            Prop(t, "Dial", Vector3.up * (top + 0.32f), new Vector3(0.3f, 0.04f, 0.3f), "Board");
            Prop(t, "Coil_Small", step + Vector3.up * (top + 0.25f), new Vector3(0.2f, 0.5f, 0.2f), "Wood");
            Prop(t, "Papers", step * 0.5f + Vector3.up * (top + 0.01f), new Vector3(0.35f, 0.02f, 0.26f), "Marble");
        }

        // facing = +1: the front looks east (+X), -1: west.
        private static void Cabinet(Transform group, string name, Vector3 floor, float facing)
        {
            GameObject cabinet = Box(group, name, floor + Vector3.up * 1.3f, new Vector3(1f, 2.6f, 1.2f), "Concordat");
            if (PropKit.Dress(cabinet, "PROP_MachineCabinet", facing > 0 ? 90f : -90f) != null) return;
            Transform t = cabinet.transform;
            Prop(t, "Panel", new Vector3(0.51f * facing, 0.4f, 0f), new Vector3(0.04f, 0.7f, 0.9f), "Board");
            Prop(t, "Gauge_A", new Vector3(0.53f * facing, 0.55f, -0.22f), new Vector3(0.04f, 0.2f, 0.2f), "Marble");
            Prop(t, "Gauge_B", new Vector3(0.53f * facing, 0.55f, 0.22f), new Vector3(0.04f, 0.2f, 0.2f), "Marble");
            Prop(t, "Pipe", new Vector3(0f, 1.8f, 0f), new Vector3(0.18f, 1f, 0.18f), "Concordat");
        }

        // Base, a wound column and three brass rings; the glowing top torus is a lamp (switched off in a blackout).
        private static void Coil(Transform group, string name, Vector3 floor)
        {
            Transform coil = GreyboxKit.Group(group, name);
            bool model = PropKit.Dress(Box(coil, "Base", floor + new Vector3(0f, 0.3f, 0f), new Vector3(1.6f, 0.6f, 1.6f), "Concordat"), "PROP_TeslaCoil") != null;
            GameObject winding = Box(coil, "Winding", floor + new Vector3(0f, 0.6f + (CoilHeight - 0.6f) * 0.5f, 0f),
                new Vector3(0.6f, CoilHeight - 0.6f, 0.6f), "Wood");
            var rings = new System.Collections.Generic.List<GameObject> { winding };
            foreach (float y in new[] { 1.3f, 2.1f, 2.9f })
                rings.Add(Box(coil, $"Ring_{y:0.0}", floor + new Vector3(0f, y, 0f), new Vector3(1.1f, 0.1f, 1.1f), "Concordat"));
            if (model) foreach (GameObject part in rings) PropKit.Hide(part); // the coil model shows them; colliders stay
        }

        private static void CapacitorBody(Transform group)
        {
            Transform cap = GreyboxKit.Group(group, "HELIOS_Capacitor");
            Vector3 c = Capacitor;
            bool model = PropKit.Dress(Box(cap, "Platform", c + new Vector3(0f, 0.2f, 0f), new Vector3(5f, 0.4f, 5f), "Concordat"), "PROP_Capacitor") != null;
            var parts = new System.Collections.Generic.List<GameObject>
            {
                Box(cap, "Core", c + new Vector3(0f, 3f, 0f), new Vector3(2.2f, 5.2f, 2.2f), "Concordat"),
                Box(cap, "Cap", c + new Vector3(0f, 5.9f, 0f), new Vector3(1.4f, 0.6f, 1.4f), "Wood"),
            };
            foreach (float dx in new[] { -2.1f, 2.1f })
            foreach (float dz in new[] { -2.1f, 2.1f })
                parts.Add(Box(cap, $"Insulator_{dx:0}_{dz:0}", c + new Vector3(dx, 1.2f, dz), new Vector3(0.3f, 1.6f, 0.3f), "Marble"));
            if (model) foreach (GameObject part in parts) PropKit.Hide(part); // the capacitor model shows them
            // Cables from the top of the core to the side walls (they feed the tower's mirror array).
            Box(cap, "Cable_W", new Vector3(0f, 6.2f, c.z), new Vector3(8f, 0.15f, 0.15f), "Board");
            Box(cap, "Cable_E", new Vector3(8f, 6.2f, c.z), new Vector3(8f, 0.15f, 0.15f), "Board");
            Box(cap, "Cable_N", new Vector3(c.x, 6.2f, 130.4f), new Vector3(0.15f, 0.15f, 5.4f), "Board");
        }
    }
}
