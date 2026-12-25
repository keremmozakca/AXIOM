// The people, things and lamps of the closing film, one group per place under "Closing/Sets" (all switched off; the Timeline
// switches a group on for its shots):
//   Radio : Clara stands at the desk of the dormitory and listens to a radio (PROP_TableRadio);
//   Soldiers : three pairs on the service walk, the Clock Tower behind them;
//   City  : a flag of the Concordat on a high pole in front of the roofs;
//   Tower : AXIOM on the Clock Tower's roof, his flag over him.
using System.Collections.Generic;
using UnityEngine;
using static Axiom.EditorTools.OpeningScript;

namespace Axiom.EditorTools
{
    public static class ClosingSetBuilder
    {
        private static readonly Color Warm = new Color(1f, 0.78f, 0.52f), Cold = new Color(0.62f, 0.76f, 1f);

        public static Dictionary<string, GameObject> Build(Transform film)
        {
            OpeningSetBuilder.EnsureController();
            Transform sets = new GameObject("Sets").transform;
            sets.SetParent(film, false);
            var made = new Dictionary<string, GameObject>();
            Transform Set(string name)
            {
                var set = new GameObject("Set_" + name);
                set.transform.SetParent(sets, false);
                made[name] = set;
                return set.transform;
            }

            Transform s = Set("Radio");
            PropKit.Place(s, "PROP_TableRadio", At(10.2f, 0.8f, -0.55f), 180f);
            OpeningSetBuilder.Actor(s, "Clara", CharacterModelKit.Girl, FacultyLooks.DressClara, At(8.9f, 0f, -1.75f), 52f, "Idle_FoldArms_Loop", 0.3f);
            OpeningSetBuilder.Lamp(s, At(10.05f, 1.02f, -0.95f), Warm, 0.06f, 1.2f); // the light of the dial
            OpeningSetBuilder.Lamp(s, At(9.5f, 1.8f, -2.3f), Cold, 1.3f, 2.4f);

            s = Set("City");
            Flag(s, "Concordat", At(61f, 8.6f, 52.5f), 8.6f, new Vector2(3.3f, 2.2f), 62f);
            OpeningSetBuilder.Lamp(s, At(58f, 16.8f, 48f), Cold, 14f, 9f);

            s = Set("Soldiers");
            for (int i = 0; i < 6; i++) // three pairs, in step; the first one carries a lantern
                OpeningSetBuilder.Actor(s, "Soldier_" + i, CharacterModelKit.Guard, OpeningSetBuilder.Armed(OfficerLooks.DressGreatcoat), At(21.4f + 0.95f * (i % 2), 0f, 79.5f - 1.7f * (i / 2)),
                    0f, "Walk_Loop", 0f, 1.3f, i == 0);
            OpeningSetBuilder.Lamp(s, At(24f, 3f, 87f), Cold, 9f, 8f);

            s = Set("Tower");
            OpeningSetBuilder.Actor(s, "Axiom", CharacterModelKit.Player, a => CostumeLooks.DressAxiom(a), At(37.3f, TowerBuilder.RoofHeight, 40.8f), 62f, "Idle_Loop", 0.2f);
            Flag(s, "Axiom", At(39.4f, TowerBuilder.RoofHeight, 44.3f), 7.2f, new Vector2(3f, 2f), 60f);
            OpeningSetBuilder.Lamp(s, At(37.2f, 18.2f, 40.6f), Warm, 9f, 6f);
            OpeningSetBuilder.Lamp(s, At(36.6f, 14.2f, 39.8f), Cold, 5f, 4.5f);

            foreach (GameObject set in made.Values) set.SetActive(false);
            return made;
        }

        // Without a stone step and a collider: it is only there for the film.
        private static void Flag(Transform set, string name, Vector3 foot, float poleHeight, Vector2 size, float yaw)
        {
            PropKit.Place(set, name == "Concordat" ? "PROP_Flagpole_Concordat" : "PROP_Flagpole_Academy", foot);
            FlagsBuilder.Cloth(set, name, foot + Vector3.up * (poleHeight - 0.3f), size, yaw);
            foreach (Renderer r in set.GetComponentsInChildren<Renderer>(true)) r.allowOcclusionWhenDynamic = false;
        }
    }
}
