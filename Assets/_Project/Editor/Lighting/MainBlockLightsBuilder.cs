// Lamps of the redesigned areas (REDESIGN_PLAN §4–5), called by ZoneLightsBuilder (setup step 9). Same light
// language as the rest: warm yellow islands with dark stretches between them (hiding places), gold where the way
// goes on. Each lamp pool the player can stand in gets a LightZone (lit = seen from twice as far).
//   Grand Corridor : wall lamps every 8 m on the south wall, a gold lamp over the west door.
//   East corridor  : three wall lamps; the dormitory, the two offices and the meeting room have desk/table lamps.
//   Theatre        : four torch lamps on posts, on the stage and the rim (the bowl between them stays dark).
//   Courtyard east : a gold lamp over the Clock Tower door. Service Walk: four lamps along the outer wall.
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class MainBlockLightsBuilder
    {
        public static void Build(Transform group, Transform zones, Material warmGlow)
        {
            Color candle = ZoneLightsBuilder.Candle, gold = ZoneLightsBuilder.Gold;
            for (int i = 0; i < 7; i++)
            {
                float x = -24f + 8f * i;
                Lamp(group, $"CorridorLamp_{x:0}", new Vector3(x, 3.4f, 20.75f), candle, 10f, 7f, warmGlow);
                LightGameplayBuilder.Zone(zones, $"Zone_Corridor_{x:0}", new Vector3(x, 1.5f, 22f), new Vector3(3.5f, 3f, 3f));
            }
            Lamp(group, "WestDoorLamp", MainBlockBuilder.WestDoor + new Vector3(0.6f, 3.4f, 0f), gold, 12f, 7f, warmGlow);
            LightGameplayBuilder.Zone(zones, "Zone_WestDoor", MainBlockBuilder.WestDoor + new Vector3(1.5f, 1.5f, 0f), new Vector3(3f, 3f, 3.5f));

            foreach (float z in new[] { 14f, 2f, -9f })
            {
                Lamp(group, $"EastCorridorLamp_{z:0}", new Vector3(16.3f, 3.2f, z), candle, 8f, 6f, warmGlow);
                LightGameplayBuilder.Zone(zones, $"Zone_EastCorridor_{z:0}", new Vector3(14.5f, 1.5f, z), new Vector3(4f, 3f, 3f));
            }
            Lamp(group, "DormLamp", new Vector3(10.5f, 2.6f, -7.5f), candle, 5f, 5f, warmGlow);
            Lamp(group, "LenzOfficeLamp", new Vector3(21.5f, 1.5f, 16f), gold, 6f, 5f, warmGlow);
            Lamp(group, "ValeOfficeLamp", new Vector3(21.5f, 1.5f, 8f), candle, 6f, 5f, warmGlow);
            Lamp(group, "MeetingLamp_W", new Vector3(21f, 3.4f, -4f), candle, 9f, 7f, warmGlow);
            Lamp(group, "MeetingLamp_E", new Vector3(28f, 3.4f, -4f), candle, 9f, 7f, warmGlow);
            LightGameplayBuilder.Zone(zones, "Zone_MeetingTable", new Vector3(24.5f, 1.5f, -4f), new Vector3(10f, 3f, 5f));

            Vector3 c = TheatreBuilder.Centre;
            foreach (Vector3 offset in new[] { new Vector3(-8f, TheatreBuilder.FloorY + 2.5f, -7f), new Vector3(-8f, TheatreBuilder.FloorY + 2.5f, 7f),
                         new Vector3(15f, 2.4f, -6f), new Vector3(15f, 2.4f, 6f) })
            {
                Vector3 p = c + offset;
                Post(Lamp(group, $"TheatreTorch_{offset.x:0}_{offset.z:0}", p, gold, 14f, 9f, warmGlow), p.y - (offset.x < 0f ? TheatreBuilder.FloorY : 0f));
                LightGameplayBuilder.Zone(zones, $"Zone_Torch_{offset.x:0}_{offset.z:0}", p + new Vector3(0f, -1f, 0f), new Vector3(4f, 3f, 4f));
            }

            Lamp(group, "TowerDoorLamp", TowerBuilder.Entrance + new Vector3(0f, 3.4f, -0.6f), gold, 12f, 7f, warmGlow);
            LightGameplayBuilder.Zone(zones, "Zone_TowerDoor", TowerBuilder.Entrance + new Vector3(0f, 1.5f, -1.8f), new Vector3(4f, 3f, 3f));
            foreach (float z in new[] { 64f, 84f, 104f, 124f })
            {
                Post(Lamp(group, $"ServiceWalkLamp_{z:0}", new Vector3(ServiceWalkBuilder.EastEdge - 0.6f, 3.6f, z), candle, 12f, 8f, warmGlow), 3.6f);
                LightGameplayBuilder.Zone(zones, $"Zone_ServiceWalk_{z:0}", new Vector3(ServiceWalkBuilder.EastEdge - 3f, 1.5f, z), new Vector3(6f, 3f, 4f));
            }
        }

        private static Light Lamp(Transform group, string name, Vector3 position, Color color, float intensity, float range, Material glow) =>
            ZoneLightsBuilder.Lamp(group, name, position, color, intensity, range, glow, LightShadows.None);

        // An outdoor lamp stands on a thin stone post from the ground up to the bulb (height = lamp's height above ground).
        private static void Post(Light lamp, float height)
        {
            Transform old = lamp.transform.Find("Post");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform post = KitPlacer.Box(lamp.transform, "Post", new Vector3(0f, -height / 2f, 0f), new Vector3(0.16f, height, 0.16f), "Stone").transform;
            Object.DestroyImmediate(post.GetComponent<Collider>());
        }
    }
}
