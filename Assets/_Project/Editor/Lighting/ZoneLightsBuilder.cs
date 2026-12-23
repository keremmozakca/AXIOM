// Places the zone lights that speak the GDD's light language:
//   warm gold  = the way forward (the Amphitheatre exit, the Courtyard checkpoint, the locked Library gate),
//   cool blue  = hiding (left to the moonlight; the arcades get no lamps on purpose),
//   red        = the Concordat and danger (lamps on the sandbags, the sweeping searchlight).
// Each lamp is a realtime Point/Spot Light (only the searchlight casts shadows: a point light's shadow
// costs six shadow maps) with a small glowing housing (no collider, casts no shadow),
// so Bloom has something bright to catch. Positions are world positions that match the grey-box builders.
using Axiom.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Axiom.EditorTools
{
    public static class ZoneLightsBuilder
    {
        internal static readonly Color Gold = new Color32(0xFF, 0xB8, 0x5C, 0xFF);
        internal static readonly Color Candle = new Color32(0xFF, 0xC9, 0x83, 0xFF);
        internal static readonly Color ConcordatRed = new Color32(0xD0, 0x2A, 0x20, 0xFF);
        private static readonly Color SearchlightColor = new Color32(0xFF, 0xC0, 0x80, 0xFF);

        private static Material warmGlow;
        private static Material redGlow;
        private static Material searchlightGlow;

        public static void Build(Transform root)
        {
            warmGlow = LoadOrCreateGlow("M_Lamp_Warm", Gold, 6f);
            redGlow = LoadOrCreateGlow("M_Lamp_Red", ConcordatRed, 1.8f);
            searchlightGlow = LoadOrCreateGlow("M_Lamp_Searchlight", SearchlightColor, 12f);

            BuildAmphitheatre(EditorAssetUtils.FindOrCreateChild(root, "Zone1_Amphitheatre_Lights"));
            BuildCourtyard(EditorAssetUtils.FindOrCreateChild(root, "Zone2_Courtyard_Lights"));
            BuildLibrary(EditorAssetUtils.FindOrCreateChild(root, "Zone3_Library_Lights"));
            LabLightsBuilder.Build(EditorAssetUtils.FindOrCreateChild(root, "Zone4_Lab_Lights"), warmGlow, redGlow);
            TowerLightsBuilder.Build(EditorAssetUtils.FindOrCreateChild(root, "Zone5_Tower_Lights"), warmGlow, redGlow);
            // Lamps of the old route (before REDESIGN_PLAN) that would now hang in the wrong place.
            foreach (string stale in new[] { "Zone2_Courtyard_Lights/DoorLamp_S", "Zone4_Lab_Lights/TowerDoorLamp", "LightZones/Zone_CourtyardDoor" })
            {
                Transform old = root.Find(stale);
                if (old != null) Object.DestroyImmediate(old.gameObject);
            }
            Transform mainBlock = root.Find("Zone1b_MainBlock_Lights");
            if (mainBlock != null) Object.DestroyImmediate(mainBlock.gameObject); // nothing refers to these lamps: always fresh
            mainBlock = EditorAssetUtils.FindOrCreateChild(root, "Zone1b_MainBlock_Lights");
            MainBlockLightsBuilder.Build(mainBlock, EditorAssetUtils.FindOrCreateChild(mainBlock, "LightZones"), warmGlow);
        }

        // Indoor, under a roof: three hanging lamps over the seats, two wall lamps by the stage, a spot on the
        // blackboard (the lesson) and a gold lamp over the north door, the only exit. Moonlight still falls through the west windows.
        private static void BuildAmphitheatre(Transform group)
        {
            LampModels.Chandelier(Lamp(group, "HangingLamp_W", new Vector3(-6f, 4.6f, 8f), Candle, 30f, 14f, warmGlow, LightShadows.None));
            LampModels.Chandelier(Lamp(group, "HangingLamp_E", new Vector3(6f, 4.6f, 8f), Candle, 30f, 14f, warmGlow, LightShadows.None));
            LampModels.Chandelier(Lamp(group, "HangingLamp_Back", new Vector3(0f, 4.6f, 15f), Candle, 24f, 12f, warmGlow, LightShadows.None));
            LampModels.Wall(Lamp(group, "ExitLamp_N", new Vector3(0f, 3.4f, 19.6f), Gold, 15f, 8f, warmGlow, LightShadows.None), Vector3.forward);
            // Wall lamps either side of the blackboard light the faces of the tiers and desks (they face the stage).
            LampModels.Wall(Lamp(group, "StageLamp_W", new Vector3(-8f, 1.6f, 0.6f), Candle, 22f, 16f, warmGlow, LightShadows.None), Vector3.back);
            LampModels.Wall(Lamp(group, "StageLamp_E", new Vector3(8f, 1.6f, 0.6f), Candle, 22f, 16f, warmGlow, LightShadows.None), Vector3.back);

            Light board = Spot(group, "BlackboardSpot", new Vector3(0f, 5.5f, 6f), new Vector3(0f, 0.5f, 0.1f),
                Candle, 60f, 14f, 70f, LightShadows.None);
            board.innerSpotAngle = 40f;
        }

        private static void BuildCourtyard(Transform group)
        {
            // Gold: the west gate you came through (checkpoint) and the Library gate you must reach.
            LampModels.Wall(Lamp(group, "WestGateLamp", CourtyardBuilder.WestGate + new Vector3(1.5f, 3.2f, 2f), Gold, 20f, 10f, warmGlow, LightShadows.None), Vector3.left); // on the gate's pier
            LampModels.Wall(Lamp(group, "GateLamp_W", new Vector3(-2.8f, 3.6f, 55.6f), Gold, 25f, 12f, warmGlow, LightShadows.None), Vector3.forward);
            LampModels.Wall(Lamp(group, "GateLamp_E", new Vector3(2.8f, 3.6f, 55.6f), Gold, 25f, 12f, warmGlow, LightShadows.None), Vector3.forward);

            // Red: the Concordat's sandbag post in front of the gate.
            Lamp(group, "SandbagLamp_W", new Vector3(-5f, 1.15f, 51.5f), ConcordatRed, 8f, 6f, redGlow, LightShadows.None);
            Lamp(group, "SandbagLamp_E", new Vector3(5f, 1.15f, 51.5f), ConcordatRed, 8f, 6f, redGlow, LightShadows.None);

            // The Concordat lights its flag at night; the Academy's gets what is left. The lamp stands on the ground between the poles.
            Spot(group, "FlagLight", FlagsBuilder.Concordat + new Vector3(-0.2f, 0.4f, -2.8f),
                FlagsBuilder.Concordat + new Vector3(2.3f, 6.6f, -1.8f), Candle, 70f, 13f, 75f, LightShadows.None);

            BuildSearchlight(group);
        }

        // GDD: light islands from desk lamps, darkness between the shelves. Each reading desk has a low candle
        // lamp (its LightZone is in LightGameplayBuilder); gold marks Lenz's notes (his desk and two lecterns on the
        // galleries) and the Laboratory door at the back of the archive; red marks the Concordat-locked archive door.
        // Two dim chandeliers keep the hall readable without lighting the floor enough to count as "lit".
        private static void BuildLibrary(Transform group)
        {
            Lamp(group, "EntranceLamp", new Vector3(0f, 4.5f, 60f), Candle, 14f, 9f, warmGlow, LightShadows.None);
            foreach (float z in new[] { 62f, 72f })
            foreach (float x in new[] { -7f, 7f })
                LampModels.Desk(Lamp(group, $"DeskLamp_{x:0}_{z:0}", new Vector3(x, 1.05f, z), Candle, 5f, 4.5f, warmGlow, LightShadows.None));
            LampModels.Desk(Lamp(group, "NoteLamp_LenzDesk", new Vector3(0f, 1.05f, 72f), Gold, 6f, 4.5f, warmGlow, LightShadows.None));
            float gallery = LibraryBuilder.GalleryHeight;
            Lamp(group, "NoteLamp_GalleryW", new Vector3(-15.2f, gallery + 1.8f, 74.75f), Gold, 6f, 4.5f, warmGlow, LightShadows.None);
            Lamp(group, "NoteLamp_GalleryN", new Vector3(8f, gallery + 1.8f, 84f), Gold, 6f, 4.5f, warmGlow, LightShadows.None);
            LampModels.Chandelier(Lamp(group, "Chandelier_S", new Vector3(0f, 9f, 66f), Candle, 5f, 12f, warmGlow, LightShadows.None));
            LampModels.Chandelier(Lamp(group, "Chandelier_N", new Vector3(0f, 9f, 76f), Candle, 5f, 12f, warmGlow, LightShadows.None));
            Lamp(group, "ArchiveDoorLamp", new Vector3(-10f, 3.4f, 84.2f), ConcordatRed, 6f, 5f, redGlow, LightShadows.None);
            LampModels.Wall(Lamp(group, "LabDoorLamp", new Vector3(10f, 3.4f, 96.2f), Gold, 10f, 6f, warmGlow, LightShadows.None), Vector3.forward);
        }

        // Pivot on the searchlight housing (marker "SearchlightMount", facing 135° into the yard). The pivot
        // turns (SearchlightSweep); the lens and the Spot Light ride on it.
        private static void BuildSearchlight(Transform group)
        {
            Transform pivot = EditorAssetUtils.FindOrCreateChild(group, "Searchlight");
            pivot.SetPositionAndRotation(new Vector3(-12f, 4.1f, 52f), Quaternion.Euler(18f, 135f, 0f));
            EditorAssetUtils.GetOrAdd<SearchlightSweep>(pivot.gameObject);

            Transform lens = Housing(pivot, "Lens", new Vector3(0.6f, 0.6f, 0.15f), searchlightGlow);
            lens.localPosition = new Vector3(0f, 0f, 0.45f);
            lens.localRotation = Quaternion.identity;
            if (PropKit.Exists("PROP_SearchlightDrum")) // the drum model turns with the pivot; the glowing lens sits in its front ring
            {
                Transform oldDrum = pivot.Find("PROP_SearchlightDrum");
                if (oldDrum != null) Object.DestroyImmediate(oldDrum.gameObject);
                PropKit.Place(pivot, "PROP_SearchlightDrum", Vector3.zero);
                lens.localScale = new Vector3(0.56f, 0.56f, 0.03f);
                lens.localPosition = new Vector3(0f, 0f, 0.52f);
            }

            Transform beam = EditorAssetUtils.FindOrCreateChild(pivot, "Beam");
            beam.localPosition = new Vector3(0f, 0f, 0.6f);
            beam.localRotation = Quaternion.identity;
            Light light = EditorAssetUtils.GetOrAdd<Light>(beam.gameObject);
            Configure(light, LightType.Spot, SearchlightColor, 2500f, 40f, LightShadows.Soft);
            light.spotAngle = 26f;
            light.innerSpotAngle = 16f;
        }

        internal static Light Lamp(Transform group, string name, Vector3 position, Color color, float intensity,
            float range, Material glow, LightShadows shadows)
        {
            Transform lamp = EditorAssetUtils.FindOrCreateChild(group, name);
            lamp.SetPositionAndRotation(position, Quaternion.identity);
            Housing(lamp, "Bulb", new Vector3(0.22f, 0.3f, 0.22f), glow).localPosition = new Vector3(0f, 0.2f, 0f);
            Light light = EditorAssetUtils.GetOrAdd<Light>(lamp.gameObject);
            Configure(light, LightType.Point, color, intensity, range, shadows);
            return light;
        }

        private static Light Spot(Transform group, string name, Vector3 position, Vector3 target, Color color,
            float intensity, float range, float angle, LightShadows shadows)
        {
            Transform spot = EditorAssetUtils.FindOrCreateChild(group, name);
            spot.SetPositionAndRotation(position, Quaternion.LookRotation(target - position));
            Light light = EditorAssetUtils.GetOrAdd<Light>(spot.gameObject);
            Configure(light, LightType.Spot, color, intensity, range, shadows);
            light.spotAngle = angle;
            return light;
        }

        private static void Configure(Light light, LightType type, Color color, float intensity, float range, LightShadows shadows)
        {
            light.type = type;
            light.lightmapBakeType = LightmapBakeType.Realtime;
            light.color = color;
            light.useColorTemperature = false;
            light.intensity = intensity;
            light.range = range;
            light.shadows = shadows;
        }

        // A small glowing box without a collider. It casts no shadow, otherwise it would block its own light.
        internal static Transform Housing(Transform parent, string name, Vector3 size, Material glow)
        {
            Transform housing = parent.Find(name);
            if (housing == null)
            {
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(cube.GetComponent<Collider>());
                cube.name = name;
                housing = cube.transform;
                housing.SetParent(parent, false);
            }
            housing.localScale = size;
            var renderer = housing.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = glow;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            return housing;
        }

        internal static Material LoadOrCreateGlow(string name, Color color, float hdrIntensity)
        {
            string path = $"{LightingSetupTool.LightingFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color * 0.5f);
            material.SetColor("_EmissionColor", color * hdrIntensity);
            material.EnableKeyword("_EMISSION");
            // URP turns _EMISSION off again on import unless the GI flags mark the material as emissive
            // (the Inspector's Emission toggle sets Baked too).
            material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.BakedEmissive;
            EditorUtility.SetDirty(material);
            return material;
        }
    }
}
