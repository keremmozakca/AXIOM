// Lamps of the redesigned areas (REDESIGN_PLAN §4–5), called by ZoneLightsBuilder (setup step 9). Same light
// language as the rest: warm yellow islands with dark stretches between them (hiding places), gold where the way
// goes on. The lamp models are LampModels (R3). Each lamp pool the player can stand in gets a LightZone (lit = seen from twice as far).
//   Grand Corridor : wall lamps every 8 m on the south wall, three dim chandeliers, a gold lamp over the west door.
//   East corridor  : three wall lamps. Rooms: desk lamps, two chandeliers over the meeting table, two fires.
//   Theatre        : four iron torches on the stage and the rim (the bowl between them stays dark).
//   Courtyard east : a gold lamp over the Clock Tower door. Service Walk: four lamps along the outer wall.
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class MainBlockLightsBuilder
    {
        private static readonly Color Fire = new Color(1f, 0.45f, 0.16f), Radium = new Color(0.4f, 1f, 0.5f);

        public static void Build(Transform group, Transform zones, Material warmGlow)
        {
            Color candle = ZoneLightsBuilder.Candle, gold = ZoneLightsBuilder.Gold;
            foreach (float x in new[] { -24f, -16f, -8f, 0f, 8f, 17.7f, 25.2f }) // x 12.5..16.5 is the east corridor's mouth
            {
                LampModels.Wall(Lamp(group, $"CorridorLamp_{x:0}", new Vector3(x, 3.3f, 20.9f), candle, 10f, 7f, warmGlow), Vector3.back);
                LightGameplayBuilder.Zone(zones, $"Zone_Corridor_{x:0}", new Vector3(x, 1.5f, 22f), new Vector3(3.5f, 3f, 3f));
            }
            // Dim chandeliers under three vaults: they show the ceiling, the floor below stays dark (no LightZone).
            foreach (float x in new[] { -18f, 2f, 18f })
                LampModels.Chandelier(Lamp(group, $"CorridorChandelier_{x:0}", new Vector3(x, 4.4f, 23.5f), candle, 3f, 5f, warmGlow));
            LampModels.Wall(Lamp(group, "WestDoorLamp", MainBlockBuilder.WestDoor + new Vector3(0.6f, 3.4f, 0f), gold, 12f, 7f, warmGlow), Vector3.left);
            LightGameplayBuilder.Zone(zones, "Zone_WestDoor", MainBlockBuilder.WestDoor + new Vector3(1.5f, 1.5f, 0f), new Vector3(3f, 3f, 3.5f));

            foreach (float z in new[] { 14f, 2f, -9f })
            {
                LampModels.Wall(Lamp(group, $"EastCorridorLamp_{z:0}", new Vector3(16f, 3.2f, z), candle, 8f, 6f, warmGlow), Vector3.right);
                LightGameplayBuilder.Zone(zones, $"Zone_EastCorridor_{z:0}", new Vector3(14.5f, 1.5f, z), new Vector3(4f, 3f, 3f));
            }
            // Rooms (R3): a gas lamp over the dormitory beds, banker's lamps on the desks, chandeliers over the meeting
            // table, the fires and the faint green of Vale's radium samples.
            LampModels.Wall(Lamp(group, "DormLamp", new Vector3(11.6f, 2.5f, -7.4f), candle, 6f, 6f, warmGlow), Vector3.right);
            LampModels.Desk(Lamp(group, "DormDeskLamp", new Vector3(8.6f, 1.05f, -1.1f), candle, 3f, 4f, warmGlow));
            LampModels.Desk(Lamp(group, "LenzOfficeLamp", new Vector3(22.4f, 1.06f, 16.35f), gold, 6f, 5f, warmGlow));
            LampModels.Desk(Lamp(group, "ValeOfficeLamp", new Vector3(22.4f, 1.06f, 8.35f), candle, 6f, 5f, warmGlow));
            foreach (float x in new[] { 23f, 27f })
                LampModels.Chandelier(Lamp(group, $"MeetingChandelier_{x:0}", new Vector3(x, 3f, -4.25f), candle, 9f, 8f, warmGlow));
            Glow(Lamp(group, "LenzFire", new Vector3(25.2f, 0.5f, 16f), Fire, 5f, 5f, warmGlow));
            Glow(Lamp(group, "MeetingFire", new Vector3(28.6f, 0.5f, 3f), Fire, 5f, 5f, warmGlow));
            Glow(Lamp(group, "RadiumGlow", new Vector3(25.1f, 1.35f, 10.3f), Radium, 1.6f, 3.5f, warmGlow));
            LightGameplayBuilder.Zone(zones, "Zone_MeetingTable", new Vector3(23.5f, 1.5f, -4.25f), new Vector3(13.4f, 3f, 6.5f)); // from the door on

            Vector3 c = TheatreBuilder.Centre;
            foreach (Vector3 offset in new[] { new Vector3(-8f, TheatreBuilder.FloorY + 3.4f, -7f), new Vector3(-8f, TheatreBuilder.FloorY + 3.4f, 7f),
                         new Vector3(15f, 2.4f, -6f), new Vector3(15f, 2.4f, 6f) })
            {
                Vector3 p = c + offset;
                LampModels.Torch(Lamp(group, $"TheatreTorch_{offset.x:0}_{offset.z:0}", p, gold, 14f, 9f, warmGlow)); // on the 1 m stage / the rim
                LightGameplayBuilder.Zone(zones, $"Zone_Torch_{offset.x:0}_{offset.z:0}", p + new Vector3(0f, -1f, 0f), new Vector3(4f, 3f, 4f));
            }

            LampModels.Wall(Lamp(group, "TowerDoorLamp", TowerBuilder.Entrance + new Vector3(0f, 3.4f, -0.6f), gold, 12f, 7f, warmGlow), Vector3.forward);
            LightGameplayBuilder.Zone(zones, "Zone_TowerDoor", TowerBuilder.Entrance + new Vector3(0f, 1.5f, -1.8f), new Vector3(4f, 3f, 3f));
            foreach (float z in new[] { 64f, 84f, 104f, 124f })
            {
                LampModels.Street(Lamp(group, $"ServiceWalkLamp_{z:0}", new Vector3(ServiceWalkBuilder.EastEdge - 0.6f, 3.6f, z), candle, 12f, 8f, warmGlow));
                LightGameplayBuilder.Zone(zones, $"Zone_ServiceWalk_{z:0}", new Vector3(ServiceWalkBuilder.EastEdge - 3f, 1.5f, z), new Vector3(6f, 3f, 4f));
            }
        }

        private static Light Lamp(Transform group, string name, Vector3 position, Color color, float intensity, float range, Material glow) =>
            ZoneLightsBuilder.Lamp(group, name, position, color, intensity, range, glow, LightShadows.None);

        // A light without a lamp of its own (a fireplace, the radium samples): only the glow, no bulb.
        private static void Glow(Light lamp) => lamp.transform.Find("Bulb").gameObject.SetActive(false);
    }
}
