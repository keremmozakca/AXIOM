// Lamps of the Clock Tower (called by ZoneLightsBuilder, setup step 9).
//   GDD: "the backlit clock face pulls the player upwards; in the alarm, red".
//   Clock face : a big glowing gold dial on the north wall above the clock gallery, with dark hands, and a
//                strong gold light in front of it that lights the atrium from above (seen from the door).
//   Gold       : the entrance (checkpoint), the HELIOS plans table, the radio console, the roof escape flare;
//                each with a LightZone (using them means standing in light).
//   Alarm      : pulsing red lamps all over the tower, switched on only by GeneralAlarm (saved inactive).
using Axiom.World;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class TowerLightsBuilder
    {
        public const string AlarmName = "Alarm";
        private static readonly Color AlarmRed = new Color32(0xFF, 0x3B, 0x2F, 0xFF);

        // The lamps are placed at tower-local positions with the group at the origin, then the whole group is moved
        // to the tower's spot in the Courtyard (TowerBuilder.Offset), so the positions below never change.
        public static void Build(Transform group, Material warmGlow, Material redGlow)
        {
            group.localPosition = Vector3.zero;
            BuildLamps(group, warmGlow, redGlow);
            group.localPosition = TowerBuilder.Offset;
        }

        private static void BuildLamps(Transform group, Material warmGlow, Material redGlow)
        {
            Transform zones = EditorAssetUtils.FindOrCreateChild(group, "LightZones");
            float g1 = TowerBuilder.Gallery1, g2 = TowerBuilder.Gallery2, roof = TowerBuilder.RoofHeight;

            BuildClockFace(group, warmGlow);
            ZoneLightsBuilder.Lamp(group, "ClockLight", new Vector3(4f, 10f, 146.5f), ZoneLightsBuilder.Gold, 16f, 16f, warmGlow,
                LightShadows.None).transform.Find("Bulb").gameObject.SetActive(false);

            ZoneLightsBuilder.Lamp(group, "EntranceLamp", new Vector3(4f, 3.4f, 133.9f), ZoneLightsBuilder.Candle, 8f, 6f, warmGlow, LightShadows.None);
            LightGameplayBuilder.Zone(zones, "Zone_TowerEntrance", new Vector3(4f, 1.5f, 135.3f), new Vector3(4f, 3f, 3f));
            ZoneLightsBuilder.Lamp(group, "PlansLamp", new Vector3(0.5f, g1 + 1.7f, 148.6f), ZoneLightsBuilder.Gold, 8f, 5f, warmGlow, LightShadows.None);
            LightGameplayBuilder.Zone(zones, "Zone_Plans", new Vector3(0.5f, g1 + 1.5f, 147.4f), new Vector3(3f, 3f, 3f));
            LightGameplayBuilder.Zone(zones, "Zone_Console", new Vector3(4f, g2 + 1.5f, 147.2f), new Vector3(3.5f, 3f, 3f));
            ZoneLightsBuilder.Lamp(group, "EscapeFlare", new Vector3(11.3f, roof + 1.6f, 148.8f), ZoneLightsBuilder.Gold, 14f, 8f, warmGlow, LightShadows.None);
            LightGameplayBuilder.Zone(zones, "Zone_Escape", new Vector3(10.5f, roof + 1.5f, 147.8f), new Vector3(3f, 3f, 3f));

            Transform alarm = EditorAssetUtils.FindOrCreateChild(group, AlarmName);
            foreach (Vector3 p in new[]
                     {
                         new Vector3(-3.6f, 3f, 140f), new Vector3(11.6f, 3f, 138f), new Vector3(4f, 3.4f, 149.2f),
                         new Vector3(-3.6f, g1 + 3f, 147f), new Vector3(11.6f, g1 + 3f, 147f), new Vector3(9f, g2 + 3f, 149.2f),
                         new Vector3(4f, roof + 2.9f, 140.6f)
                     })
            {
                Light lamp = ZoneLightsBuilder.Lamp(alarm, $"AlarmLamp_{p.x:0}_{p.y:0}_{p.z:0}", p, AlarmRed, 10f, 10f, redGlow, LightShadows.None);
                var flicker = EditorAssetUtils.GetOrAdd<LightFlicker>(lamp.gameObject);
                EditorAssetUtils.Wire(flicker, ("target", lamp));
                EditorAssetUtils.SetFloat(flicker, "speed", 2.5f);
            }
            alarm.gameObject.SetActive(false);
        }

        // A square dial (3.6 m) in a dark frame, with an hour hand at ten and a minute hand at two.
        private static void BuildClockFace(Transform group, Material warmGlow)
        {
            Transform clock = EditorAssetUtils.FindOrCreateChild(group, "ClockFace");
            clock.SetPositionAndRotation(new Vector3(4f, 10f, 149.42f), Quaternion.identity);
            ZoneLightsBuilder.Housing(clock, "Dial", new Vector3(3.6f, 3.6f, 0.06f), warmGlow).localPosition = Vector3.zero;
            Hand(clock, "Frame", Vector3.zero, new Vector3(4f, 4f, 0.04f), 0f, 0.05f);
            Hand(clock, "HourHand", new Vector3(-0.35f, 0.2f, 0f), new Vector3(0.14f, 1f, 0.04f), 60f, -0.06f);
            Hand(clock, "MinuteHand", new Vector3(0.45f, 0.26f, 0f), new Vector3(0.1f, 1.3f, 0.04f), -60f, -0.07f);
            Hand(clock, "Hub", Vector3.zero, new Vector3(0.25f, 0.25f, 0.04f), 0f, -0.08f);
        }

        private static void Hand(Transform clock, string name, Vector3 local, Vector3 size, float angle, float z)
        {
            Transform old = clock.Find(name);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            GameObject hand = KitPlacer.Prop(clock, name, new Vector3(local.x, local.y, z), size, "Board");
            hand.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
