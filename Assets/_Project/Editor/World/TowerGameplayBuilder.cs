// Builds the Clock Tower's gameplay objects for setup step 14 (positions local to the tower, which stands at
// TowerBuilder.Offset in the Courtyard):
//   Tower door     : a barred door in the south wall; it opens when the capacitor blows (the same objective that
//                    opens the Laboratory's service door). Inside it, a trigger completes "enter the tower".
//   HELIOS plans   : rolled blueprints on a table on the first gallery; TAKE HELIOS PLANS picks them up.
//   Radio console  : under the clock face on the clock gallery; BROADCAST MANIFESTO completes the broadcast.
//   General alarm  : starts on the broadcast. 60 s at Alarm, red lamps, the belfry bell, every guard sent to
//                    rally points in the tower (GeneralAlarm).
//   Escape point   : a trigger at the roof's north-east corner (a rope anchor under a gold flare). Reaching it
//                    completes the last objective, and GameStateManager switches to Victory.
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.World;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class TowerGameplayBuilder
    {
        public readonly struct Objectives
        {
            public readonly ObjectiveData OpensDoor, EnterTower, Plans, Broadcast, Escape;

            public Objectives(ObjectiveData opensDoor, ObjectiveData enterTower, ObjectiveData plans, ObjectiveData broadcast,
                ObjectiveData escape)
            {
                OpensDoor = opensDoor;
                EnterTower = enterTower;
                Plans = plans;
                Broadcast = broadcast;
                Escape = escape;
            }
        }

        public static void Build(Transform gameplay, ObjectiveManager manager, Objectives o, NoiseEventChannel noise)
        {
            float g1 = TowerBuilder.Gallery1, g2 = TowerBuilder.Gallery2, roof = TowerBuilder.RoofHeight;

            WorldPropsBuilder.BuildDoor(gameplay, "TowerDoor", TowerBuilder.EntranceLocal,
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.3f), "Concordat", new Vector3(0f, -3.5f, 0f), 3f, 16f, true),
                manager, o.OpensDoor, noise);
            ObjectiveSetupTool.Trigger(gameplay, "ObjectiveTrigger_EnterTower", TowerBuilder.EntranceLocal + new Vector3(0f, 1.2f, 1.6f),
                new Vector3(10f, 2.4f, 1.2f), manager, o.EnterTower);

            // Plans table (first gallery, north band).
            var plansRoot = new GameObject("HeliosPlans");
            plansRoot.transform.SetParent(gameplay, false);
            plansRoot.transform.localPosition = new Vector3(0.5f, g1, 147.8f);
            KitPlacer.Box(plansRoot.transform, "Table", new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 0.9f, 1f), "Wood");
            var plans = new GameObject("Plans").transform;
            plans.SetParent(plansRoot.transform, false);
            plans.localPosition = new Vector3(0f, 0.92f, -0.05f);
            KitPlacer.Prop(plans, "Sheet", Vector3.zero, new Vector3(0.9f, 0.02f, 0.6f), "Marble");
            KitPlacer.Prop(plans, "Roll", new Vector3(0.35f, 0.06f, 0.15f), new Vector3(0.6f, 0.1f, 0.1f), "Marble");
            var plansFocus = new GameObject("Focus").transform;
            plansFocus.SetParent(plansRoot.transform, false);
            plansFocus.localPosition = new Vector3(0f, 0.95f, -0.6f);
            var takePlans = plansRoot.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(takePlans, ("objectives", manager), ("objective", o.Plans), ("focusPoint", plansFocus),
                ("hideWhenUsed", plans.gameObject));
            WorldPropsBuilder.SetString(takePlans, "promptKey", "prompt.take_plans");

            // Radio console (clock gallery, under the clock face).
            var consoleRoot = new GameObject("RadioConsole");
            consoleRoot.transform.SetParent(gameplay, false);
            consoleRoot.transform.localPosition = new Vector3(4f, g2, 148.3f);
            PropKit.Dress(KitPlacer.Box(consoleRoot.transform, "Desk", new Vector3(0f, 0.6f, 0f), new Vector3(1.8f, 1.2f, 0.8f), "Concordat"),
                "PROP_RadioConsole", 180f);
            if (!PropKit.Exists("PROP_RadioConsole")) // the model has its own dials, tubes and microphone
            {
                KitPlacer.Prop(consoleRoot.transform, "Panel", new Vector3(0f, 0.85f, -0.41f), new Vector3(1.4f, 0.4f, 0.03f), "Board");
                foreach (float x in new[] { -0.45f, 0f, 0.45f })
                    KitPlacer.Prop(consoleRoot.transform, $"Dial_{x:0.00}", new Vector3(x, 0.88f, -0.44f), new Vector3(0.18f, 0.18f, 0.03f), "Marble");
                KitPlacer.Prop(consoleRoot.transform, "Microphone", new Vector3(0.3f, 1.35f, -0.15f), new Vector3(0.08f, 0.3f, 0.08f), "Concordat");
                KitPlacer.Prop(consoleRoot.transform, "Antenna", new Vector3(-0.7f, 2f, 0.2f), new Vector3(0.05f, 1.6f, 0.05f), "Concordat");
            }
            var consoleFocus = new GameObject("Focus").transform;
            consoleFocus.SetParent(consoleRoot.transform, false);
            consoleFocus.localPosition = new Vector3(0f, 1.2f, -0.6f);
            var broadcast = consoleRoot.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(broadcast, ("objectives", manager), ("objective", o.Broadcast), ("focusPoint", consoleFocus));
            WorldPropsBuilder.SetString(broadcast, "promptKey", "prompt.broadcast");

            BuildGeneralAlarm(gameplay, manager, o.Broadcast);

            // Escape point: a rope anchor on the parapet corner, and the trigger that ends the game.
            var escape = new GameObject("EscapePoint");
            escape.transform.SetParent(gameplay, false);
            escape.transform.localPosition = new Vector3(10.5f, roof, 147.8f);
            KitPlacer.Box(escape.transform, "Anchor", new Vector3(0.9f, 0.7f, 1f), new Vector3(0.3f, 1.4f, 0.3f), "Concordat");
            GameObject rope = KitPlacer.Prop(escape.transform, "Rope", new Vector3(3.5f, -2.5f, 4.2f), new Vector3(0.05f, 0.05f, 11f), "Wood");
            rope.transform.localRotation = Quaternion.Euler(22f, 40f, 0f);
            ObjectiveSetupTool.Trigger(gameplay, "ObjectiveTrigger_EscapeRoof", new Vector3(10.5f, roof + 1.2f, 147.8f),
                new Vector3(2.5f, 2.4f, 2.5f), manager, o.Escape);
        }

        private static void BuildGeneralAlarm(Transform gameplay, ObjectiveManager manager, ObjectiveData broadcast)
        {
            var alertLevel = Object.FindFirstObjectByType<AlertLevelManager>();
            Transform lights = EditorAssetUtils.FindOrCreateRoot("Lighting").transform.Find("Zone5_Tower_Lights/" + TowerLightsBuilder.AlarmName);
            Transform rally = EditorAssetUtils.FindOrCreateRoot("Level").transform.Find(TowerBuilder.RootName + "/Markers/AlarmRallyPoints");
            if (alertLevel == null || lights == null || rally == null)
            {
                Debug.LogError("[AXIOM] General alarm needs the AlertLevelManager (step 13), the tower alarm lamps (step 9) and the tower markers (step 3).");
                return;
            }

            var root = new GameObject("GeneralAlarm");
            root.transform.SetParent(gameplay, false);
            root.transform.localPosition = new Vector3(4f, TowerBuilder.RoofHeight + 2.9f, 141.5f); // the bell
            var source = AudioSetupTool.Configure3D(root.AddComponent<AudioSource>(), WorldPropsBuilder.SfxGroup());
            var alarm = root.AddComponent<GeneralAlarm>();

            var points = new Object[rally.childCount];
            for (int i = 0; i < points.Length; i++) points[i] = rally.GetChild(i);
            EditorAssetUtils.Wire(alarm, ("objectives", manager), ("triggerObjective", broadcast), ("alertLevel", alertLevel),
                ("alarmLights", lights.gameObject), ("bellSource", source),
                ("bellSound", SoundLibraryBuilder.Set("SS_AlarmBell", "Gadgets/impactBell_heavy", 1f, 0.45f, 0.5f, 10f, 140f)));
            EditorAssetUtils.WireArray(alarm, "guards",
                EditorAssetUtils.FindOrCreateRoot("NPCs").GetComponentsInChildren<GuardBrain>(true));
            EditorAssetUtils.WireArray(alarm, "civilians",
                EditorAssetUtils.FindOrCreateRoot("NPCs").GetComponentsInChildren<CivilianBrain>(true));
            EditorAssetUtils.WireArray(alarm, "rallyPoints", points);
        }
    }
}
