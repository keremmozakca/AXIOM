// Builds the Laboratory wing's gameplay objects for setup step 14 (zone-local = world positions):
//   Power grid  : LabPowerGrid, wired to the Powered and Emergency lamp groups (LabLightsBuilder, step 9).
//   Fuse box    : on the west wall under a gold lamp. CUT POWER starts the 30 s blackout and sends the nearest
//                 lab guard to fix it; the first use completes "cut the power".
//   Panel door  : the capacitor hall door. Its keypad (PanelDoorLock) works only in a blackout; OPEN PANEL DOOR
//                 completes the objective and the door slides into the wall (quiet). A Volta trap fixed to the
//                 keypad opens it too, without the blackout.
//   Capacitor   : the HELIOS capacitor's live glow and light, and its console (CapacitorOverload) under a gold
//                 lamp. OVERLOAD CAPACITOR: 4 s later it blows (loud), which opens the Clock Tower door.
//   Tower door  : sinks into the ground (loud). Trigger: entering the tower threshold completes the zone.
using Axiom.AI.Guard;
using Axiom.Audio;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.World;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LabGameplayBuilder
    {
        public readonly struct Objectives
        {
            public readonly ObjectiveData CutPower, OpenPanel, Overload, EnterTower;

            public Objectives(ObjectiveData cutPower, ObjectiveData openPanel, ObjectiveData overload, ObjectiveData enterTower)
            {
                CutPower = cutPower;
                OpenPanel = openPanel;
                Overload = overload;
                EnterTower = enterTower;
            }
        }

        private static readonly Vector3 FuseBoxPosition = new Vector3(-7.85f, 0f, 110f);
        private static readonly Vector3 ConsolePosition = new Vector3(4f, 0f, 124.2f);

        public static void Build(Transform gameplay, ObjectiveManager manager, Objectives o, NoiseEventChannel noise)
        {
            LabPowerGrid grid = BuildGrid(gameplay);
            if (grid == null) return;
            BuildFuseBox(gameplay, grid, manager, o.CutPower);
            BuildPanelDoor(gameplay, grid, manager, o.OpenPanel, o.CutPower, noise);
            BuildCapacitor(gameplay, manager, o.Overload, noise);

            WorldPropsBuilder.BuildDoor(gameplay, "TowerDoor", LabBuilder.TowerDoor,
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.3f), "Concordat", new Vector3(0f, -3.5f, 0f), 3f, 16f, true),
                manager, o.Overload, noise);
            ObjectiveSetupTool.Trigger(gameplay, "ObjectiveTrigger_EnterTower", LabBuilder.TowerDoor + new Vector3(0f, 1.2f, 1.6f),
                new Vector3(3f, 2.4f, 1.2f), manager, o.EnterTower);
        }

        private static LabPowerGrid BuildGrid(Transform gameplay)
        {
            Transform lights = EditorAssetUtils.FindOrCreateRoot("Lighting").transform.Find("Zone4_Lab_Lights");
            Transform powered = lights != null ? lights.Find(LabLightsBuilder.PoweredName) : null;
            Transform emergency = lights != null ? lights.Find(LabLightsBuilder.EmergencyName) : null;
            if (powered == null || emergency == null)
            {
                Debug.LogError("[AXIOM] Lab lamps not found under Lighting/Zone4_Lab_Lights. Run '9. Build Lighting' first.");
                return null;
            }

            var root = new GameObject("LabPowerGrid");
            root.transform.SetParent(gameplay, false);
            root.transform.localPosition = FuseBoxPosition + Vector3.up * 1.4f; // its sounds come from the fuse box
            AudioSource source = AudioSetupTool.Configure3D(root.AddComponent<AudioSource>(), WorldPropsBuilder.SfxGroup());
            var grid = root.AddComponent<LabPowerGrid>();
            EditorAssetUtils.Wire(grid, ("poweredGroup", powered.gameObject), ("emergencyGroup", emergency.gameObject),
                ("audioSource", source),
                ("powerDownSound", SoundLibraryBuilder.Set("SS_PowerDown", "World/impactMetal_heavy", 1f, 0.55f, 0.65f, 3f, 35f)),
                ("powerUpSound", SoundLibraryBuilder.Set("SS_PowerUp", "World/metalLatch", 1f, 0.7f, 0.8f, 3f, 30f)));
            return grid;
        }

        // A steel box on the west wall, its front (local +Z) facing east into the lab, with a big switch handle.
        private static void BuildFuseBox(Transform gameplay, LabPowerGrid grid, ObjectiveManager manager, ObjectiveData cutPower)
        {
            var root = new GameObject("FuseBox");
            root.transform.SetParent(gameplay, false);
            root.transform.SetLocalPositionAndRotation(FuseBoxPosition, Quaternion.Euler(0f, 90f, 0f));
            PropKit.Dress(KitPlacer.Box(root.transform, "Housing", new Vector3(0f, 1.4f, 0f), new Vector3(0.8f, 1f, 0.3f), "Concordat"), "PROP_FuseBox");
            bool model = PropKit.Exists("PROP_FuseBox"); // the model has its own conduit and warning plate
            if (!model) KitPlacer.Box(root.transform, "Conduit", new Vector3(0f, 2.9f, 0f), new Vector3(0.12f, 2f, 0.12f), "Concordat");

            var pivot = new GameObject("HandlePivot").transform;
            pivot.SetParent(root.transform, false);
            pivot.localPosition = new Vector3(0.2f, 1.4f, 0.22f);
            KitPlacer.Prop(pivot, "Handle", new Vector3(0f, 0.18f, 0f), new Vector3(0.06f, 0.36f, 0.06f), "Concordat");
            KitPlacer.Prop(pivot, "Grip", new Vector3(0f, 0.36f, 0f), new Vector3(0.16f, 0.07f, 0.07f), "Wood");
            if (!model) KitPlacer.Prop(root.transform, "Label", new Vector3(-0.15f, 1.6f, 0.16f), new Vector3(0.3f, 0.2f, 0.02f), "Marble");

            var npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;
            var responders = new System.Collections.Generic.List<Object>();
            foreach (string name in new[] { GuardSetupTool.LabWestName, GuardSetupTool.LabEastName })
            {
                Transform guard = npcs.Find(name);
                if (guard != null) responders.Add(guard.GetComponent<GuardBrain>());
                else Debug.LogWarning($"[AXIOM] {name} not found: the fuse box will have no responder.");
            }

            var fuse = root.AddComponent<FuseBox>();
            EditorAssetUtils.Wire(fuse, ("grid", grid), ("objectives", manager), ("objective", cutPower),
                ("focusPoint", pivot), ("handle", pivot));
            EditorAssetUtils.WireArray(fuse, "responders", responders.ToArray());
            pivot.localRotation = Quaternion.Euler(-40f, 0f, 0f); // power on
        }

        private static void BuildPanelDoor(Transform gameplay, LabPowerGrid grid, ObjectiveManager manager,
            ObjectiveData openPanel, ObjectiveData cutPower, NoiseEventChannel noise)
        {
            GameObject door = WorldPropsBuilder.BuildDoor(gameplay, "PanelDoor", LabBuilder.PanelDoor,
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.2f), "Concordat", new Vector3(-2.5f, 0f, 0f), 1.2f, 6f, false),
                manager, openPanel, noise);
            // The keypad on the wall east of the door, lab side (south, -Z).
            GameObject keypad = KitPlacer.Prop(door.transform, "Keypad", new Vector3(1.6f, 1.3f, -0.32f),
                new Vector3(0.3f, 0.45f, 0.1f), "Board");
            var focus = new GameObject("KeypadFocus").transform;
            focus.SetParent(keypad.transform, false);
            focus.localPosition = new Vector3(0f, 0f, -0.2f);
            // A Volta trap fixed to the keypad (shown only after the Volta shortcut): it overloads the maglock.
            var volta = new GameObject("VoltaOnKeypad").transform;
            volta.SetParent(keypad.transform, false);
            volta.localPosition = new Vector3(0f, -0.05f, -0.09f);
            KitPlacer.Prop(volta, "Clamp", Vector3.zero, new Vector3(0.22f, 0.22f, 0.08f), "Concordat");
            ZoneLightsBuilder.Housing(volta, "Coil", new Vector3(0.1f, 0.1f, 0.06f), LabLightsBuilder.TeslaGlow()).localPosition =
                new Vector3(0f, 0f, -0.06f);
            var lockComponent = door.AddComponent<PanelDoorLock>();
            EditorAssetUtils.Wire(lockComponent, ("grid", grid), ("objectives", manager), ("objective", openPanel),
                ("focusPoint", focus), ("skippedByVolta", cutPower), ("voltaVisual", volta.gameObject));
        }

        private static void BuildCapacitor(Transform gameplay, ObjectiveManager manager, ObjectiveData overload,
            NoiseEventChannel noise)
        {
            Material teslaGlow = LabLightsBuilder.TeslaGlow();
            Material warmGlow = ZoneLightsBuilder.LoadOrCreateGlow("M_Lamp_Warm", ZoneLightsBuilder.Gold, 6f);
            Vector3 c = LabFurnitureBuilder.Capacitor;

            var live = new GameObject("Capacitor_LiveVisuals").transform;
            live.SetParent(gameplay, false);
            live.localPosition = c;
            foreach (float y in new[] { 1.5f, 2.7f, 3.9f, 5.1f })
                ZoneLightsBuilder.Housing(live, $"Band_{y:0.0}", new Vector3(2.35f, 0.22f, 2.35f), teslaGlow).localPosition =
                    new Vector3(0f, y, 0f);
            Light top = Light(live, "CapacitorLight", new Vector3(0f, 6.8f, 0f), LabLightsBuilder.TeslaBlue, 25f, 14f);
            Light(live, "CapacitorLight_Low", new Vector3(0f, 1.8f, -2f), LabLightsBuilder.TeslaViolet, 8f, 7f);

            var console = new GameObject("CapacitorConsole");
            console.transform.SetParent(gameplay, false);
            console.transform.localPosition = ConsolePosition;
            KitPlacer.Box(console.transform, "Desk", new Vector3(0f, 0.55f, 0f), new Vector3(1.4f, 1.1f, 0.6f), "Concordat");
            ZoneLightsBuilder.Housing(console.transform, "Screen", new Vector3(0.9f, 0.3f, 0.04f), teslaGlow).localPosition =
                new Vector3(0f, 0.85f, -0.31f);
            KitPlacer.Prop(console.transform, "Lever", new Vector3(0.45f, 1.25f, -0.1f), new Vector3(0.06f, 0.3f, 0.06f), "Wood");
            var focus = new GameObject("Focus").transform;
            focus.SetParent(console.transform, false);
            focus.localPosition = new Vector3(0f, 1.1f, -0.45f);

            // Gold = the way forward: the player is lit while working the console.
            ZoneLightsBuilder.Lamp(console.transform, "ConsoleLamp", ConsolePosition + new Vector3(0f, 2.6f, -0.8f),
                ZoneLightsBuilder.Gold, 8f, 5f, warmGlow, UnityEngine.LightShadows.None);
            LightGameplayBuilder.Zone(console.transform, "Zone_Console", ConsolePosition + new Vector3(0f, 1.5f, -1f),
                new Vector3(3f, 3f, 3f));

            AudioSource source = AudioSetupTool.Configure3D(console.AddComponent<AudioSource>(), WorldPropsBuilder.SfxGroup());
            var capacitor = console.AddComponent<CapacitorOverload>();
            EditorAssetUtils.Wire(capacitor, ("objectives", manager), ("objective", overload), ("focusPoint", focus),
                ("liveVisuals", live.gameObject), ("capacitorLight", top), ("noiseChannel", noise), ("audioSource", source),
                ("overloadSound", SoundLibraryBuilder.Set("SS_CapacitorOverload", "World/creak", 1f, 1.7f, 1.9f, 3f, 30f)),
                ("blastSound", SoundLibraryBuilder.Set("SS_CapacitorBlast", "World/impactMetal_heavy", 1f, 0.4f, 0.5f, 5f, 60f)));
        }

        private static Light Light(Transform parent, string name, Vector3 localPosition, Color color, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = localPosition;
            light.type = LightType.Point;
            light.lightmapBakeType = LightmapBakeType.Realtime;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }
    }
}
