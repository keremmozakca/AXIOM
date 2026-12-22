// Lamps of the Laboratory wing (called by ZoneLightsBuilder, setup step 9). Three groups:
//   Powered   : fed by the wing's power, switched off as one by LabPowerGrid during a blackout. The two Tesla
//               coils' blue-purple glow (with LightFlicker), a work lamp over each bench, the gold lamp at the fuse
//               box (the way forward), the red lamp over the locked panel door, and the LightZones of all of
//               them, so in a blackout the player is in the dark everywhere.
//   Emergency : dim red lamps by the doors and corners, switched on only during a blackout (no LightZones).
//               Saved inactive in the scene (still in the Hierarchy, rule 1).
//   Always on : the gold lamp over the Clock Tower door (the HELIOS circuit, not the wing's).
// The capacitor's own glow belongs to the capacitor (LabGameplayBuilder), it dies when it is overloaded.
using Axiom.World;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LabLightsBuilder
    {
        public const string PoweredName = "Powered";
        public const string EmergencyName = "Emergency";
        internal static readonly Color TeslaBlue = new Color32(0x6F, 0xB7, 0xFF, 0xFF);
        internal static readonly Color TeslaViolet = new Color32(0x9B, 0x6B, 0xFF, 0xFF);

        public static void Build(Transform group, Material warmGlow, Material redGlow)
        {
            Material teslaGlow = TeslaGlow();
            Transform powered = EditorAssetUtils.FindOrCreateChild(group, PoweredName);
            Transform emergency = EditorAssetUtils.FindOrCreateChild(group, EmergencyName);
            Transform zones = EditorAssetUtils.FindOrCreateChild(powered, "LightZones");

            Coil(powered, zones, "CoilLight_W", LabFurnitureBuilder.CoilWest, TeslaBlue, teslaGlow);
            Coil(powered, zones, "CoilLight_E", LabFurnitureBuilder.CoilEast, TeslaViolet, teslaGlow);

            WorkLamp(powered, zones, "WorkLamp_SW", new Vector3(-4f, 0f, 101f), warmGlow);
            WorkLamp(powered, zones, "WorkLamp_S", new Vector3(3f, 0f, 101f), warmGlow);
            WorkLamp(powered, zones, "WorkLamp_Centre", new Vector3(4f, 0f, 113f), warmGlow);
            WorkLamp(powered, zones, "WorkLamp_NW", new Vector3(-4f, 0f, 117.6f), warmGlow);
            WorkLamp(powered, zones, "WorkLamp_NE", new Vector3(12f, 0f, 117.6f), warmGlow);

            ZoneLightsBuilder.Lamp(powered, "FuseBoxLamp", new Vector3(-7.4f, 2.8f, 110f), ZoneLightsBuilder.Gold, 8f, 5f,
                warmGlow, LightShadows.None);
            LightGameplayBuilder.Zone(zones, "Zone_FuseBox", new Vector3(-6.6f, 1.5f, 110f), new Vector3(3f, 3f, 3f));
            ZoneLightsBuilder.Lamp(powered, "PanelDoorLamp", new Vector3(4f, 3.4f, 118.9f), ZoneLightsBuilder.ConcordatRed,
                6f, 5f, redGlow, LightShadows.None);
            LightGameplayBuilder.Zone(zones, "Zone_PanelDoor", new Vector3(4f, 1.5f, 117.8f), new Vector3(3.5f, 3f, 2.5f));

            foreach (Vector3 p in new[]
                     {
                         new Vector3(-7.7f, 3.2f, 100f), new Vector3(-7.7f, 3.2f, 116f), new Vector3(15.7f, 3.2f, 100f),
                         new Vector3(15.7f, 3.2f, 116f), new Vector3(5.4f, 3.4f, 118.9f)
                     })
                ZoneLightsBuilder.Lamp(emergency, $"EmergencyLamp_{p.x:0}_{p.z:0}", p, ZoneLightsBuilder.ConcordatRed, 4f, 8f,
                    redGlow, LightShadows.None);
            emergency.gameObject.SetActive(false);

            ZoneLightsBuilder.Lamp(group, "ServiceDoorLamp", LabBuilder.ServiceDoor + new Vector3(-0.35f, 3.4f, 0f),
                ZoneLightsBuilder.Gold, 10f, 6f, warmGlow, LightShadows.None);
        }

        // Kept low (2.5) so Bloom shows blue, not white.
        internal static Material TeslaGlow() => ZoneLightsBuilder.LoadOrCreateGlow("M_Lamp_Tesla", TeslaBlue, 2.5f);

        // The glowing torus on top of the coil, a flickering light and a lit pool around it.
        private static void Coil(Transform powered, Transform zones, string name, Vector3 floor, Color color, Material glow)
        {
            Light light = ZoneLightsBuilder.Lamp(powered, name, floor + Vector3.up * (LabFurnitureBuilder.CoilHeight + 0.2f),
                color, 14f, 9f, glow, LightShadows.None);
            Transform torus = light.transform.Find("Bulb");
            torus.localScale = new Vector3(1.3f, 0.3f, 1.3f);
            torus.localPosition = Vector3.zero;
            EditorAssetUtils.Wire(EditorAssetUtils.GetOrAdd<LightFlicker>(light.gameObject), ("target", light));
            LightGameplayBuilder.Zone(zones, $"Zone_{name}", floor + Vector3.up * 1.5f, new Vector3(4f, 3f, 4f));
        }

        // A hanging gas lamp 2.4 m over a bench, and the bench's lit island.
        private static void WorkLamp(Transform powered, Transform zones, string name, Vector3 benchFloor, Material glow)
        {
            ZoneLightsBuilder.Lamp(powered, name, benchFloor + Vector3.up * 2.4f, ZoneLightsBuilder.Candle, 7f, 5f, glow,
                LightShadows.None);
            LightGameplayBuilder.Zone(zones, $"Zone_{name}", benchFloor + Vector3.up * 1.5f, new Vector3(4.5f, 3f, 3.2f));
        }
    }
}
