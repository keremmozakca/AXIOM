// Builds the Great Library's gameplay objects for setup step 14 (zone-local = world positions):
//   Lenz's notes (3) : sheets of paper on his desk in the hall and on lecterns in the west and north galleries,
//                      each under a gold lamp; READ NOTES picks the sheet up. All three name one objective
//                      with Count 3, so the HUD counts "(1/3)".
//   Archive key      : GuardKeyCarrier on the archivist guard, a small glowing key on his hip. It can be taken
//                      only from his unconscious body. Or (Mesmer, "Open the door") GuardDoorOrder sends him to
//                      unlock the archive himself; he stands at ArchiveDoor_StandPoint in the hall.
//   Archive door     : a wooden door under the north gallery; UNLOCK ARCHIVE (with the key) slides it into the
//                      wall, quietly.
//   Bolt release     : a lever at the back of the archive that opens the Laboratory wing door (loud, it sinks).
//   Trigger          : entering the Laboratory threshold completes the zone.
using Axiom.AI.Guard;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.World;
using UnityEditor;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class LibraryGameplayBuilder
    {
        private const string KeyMaterialPath = LightingSetupTool.LightingFolder + "/M_Lamp_Warm.mat";

        public readonly struct Objectives
        {
            public readonly ObjectiveData Notes, Key, Unlock, Bolt, EnterLab;

            public Objectives(ObjectiveData notes, ObjectiveData key, ObjectiveData unlock, ObjectiveData bolt, ObjectiveData enterLab)
            {
                Notes = notes;
                Key = key;
                Unlock = unlock;
                Bolt = bolt;
                EnterLab = enterLab;
            }
        }

        public static void Build(Transform gameplay, ObjectiveManager manager, Objectives o, NoiseEventChannel noise, Color gold)
        {
            float gallery = LibraryBuilder.GalleryHeight;
            Note(gameplay, "LenzNote_1_Desk", new Vector3(0f, 0.81f, 72f), manager, o.Notes,
                "HELIOS is not a lamp. It is a weapon. Mirrors focus sunlight, and a capacitor stores the energy. Without the capacitor, the mirrors are useless.");
            PropKit.Dress(KitPlacer.Box(gameplay, "Lectern_GalleryW", new Vector3(-15.4f, gallery + 0.55f, 74.75f), new Vector3(0.5f, 1.1f, 0.6f), "Wood"), "PROP_ReadingLectern", 90f);
            Note(gameplay, "LenzNote_2_GalleryW", new Vector3(-15.4f, gallery + 1.11f, 74.75f), manager, o.Notes,
                "The capacitor sits behind a magnetic lock. A magnetic lock needs power. No power, no lock.");
            PropKit.Dress(KitPlacer.Box(gameplay, "Lectern_GalleryN", new Vector3(8f, gallery + 0.55f, 84.1f), new Vector3(0.6f, 1.1f, 0.5f), "Wood"), "PROP_ReadingLectern", 180f);
            Note(gameplay, "LenzNote_3_GalleryN", new Vector3(8f, gallery + 1.11f, 84.1f), manager, o.Notes,
                "If the capacitor charges too fast, it overloads. Kessler's men call that a failure. I call it a chance.");

            GiveKey(gameplay, manager, o.Key, o.Unlock);

            GameObject archive = WorldPropsBuilder.BuildDoor(gameplay, "ArchiveDoor", new Vector3(-10f, 0f, 84.75f),
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.2f), "Wood", new Vector3(2.5f, 0f, 0f), 1.5f, 5f, false),
                manager, o.Unlock, noise);
            var handle = new GameObject("Handle").transform; // the hall side of the door
            handle.SetParent(archive.transform, false);
            handle.localPosition = new Vector3(0.9f, 1.1f, -0.25f);
            var unlock = archive.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(unlock, ("objectives", manager), ("objective", o.Unlock), ("focusPoint", handle));
            WorldPropsBuilder.SetString(unlock, "prompt", "UNLOCK ARCHIVE");

            WorldPropsBuilder.BuildLever(gameplay, "LabBoltRelease", new Vector3(14.4f, 0f, 96.1f), 180f, manager, o.Bolt,
                "RELEASE BOLT", gold);
            WorldPropsBuilder.BuildDoor(gameplay, "LabDoor", new Vector3(10f, 0f, 96.75f),
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.3f), "Concordat", new Vector3(0f, -3.5f, 0f), 3f, 14f, true),
                manager, o.Bolt, noise);

            ObjectiveSetupTool.Trigger(gameplay, "ObjectiveTrigger_EnterLab", new Vector3(10f, 1.2f, 98.6f),
                new Vector3(3f, 2.4f, 1.2f), manager, o.EnterLab);
        }

        private static void Note(Transform parent, string name, Vector3 position, ObjectiveManager manager, ObjectiveData notes,
            string text)
        {
            var root = new GameObject(name) { layer = LayerMask.NameToLayer("Interactable") };
            root.transform.SetParent(parent, false);
            root.transform.localPosition = position;
            GameObject paper = KitPlacer.Prop(root.transform, "Paper", Vector3.zero, new Vector3(0.32f, 0.015f, 0.24f), "Marble");
            paper.transform.localRotation = Quaternion.Euler(0f, 12f, 0f);
            var note = root.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(note, ("objectives", manager), ("objective", notes), ("hideWhenUsed", paper));
            WorldPropsBuilder.SetString(note, "prompt", "READ NOTE");
            var words = root.AddComponent<NoteText>();
            EditorAssetUtils.Wire(words, ("source", note), ("view", Object.FindFirstObjectByType<Axiom.UI.NoteView>()));
            WorldPropsBuilder.SetString(words, "title", "Professor Lenz's note");
            WorldPropsBuilder.SetString(words, "body", text);
        }

        private static void GiveKey(Transform gameplay, ObjectiveManager manager, ObjectiveData keyObjective, ObjectiveData unlockObjective)
        {
            Transform guard = EditorAssetUtils.FindOrCreateRoot("NPCs").transform.Find(GuardSetupTool.ArchivistName);
            if (guard == null)
            {
                Debug.LogError($"[AXIOM] {GuardSetupTool.ArchivistName} not found. Run '4. Place Guards' first.");
                return;
            }

            // The key hangs on the hip bone, so it falls with the body when he is knocked out.
            var animator = guard.GetComponentInChildren<Animator>();
            Transform hips = animator != null && animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.Hips) : null;
            Transform holder = hips != null ? hips : guard;
            Transform old = holder.Find("ArchiveKey");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            GameObject key = KitPlacer.Prop(holder, "ArchiveKey", Vector3.zero, new Vector3(0.05f, 0.16f, 0.03f), "Concordat");
            key.transform.SetPositionAndRotation(holder.position + guard.right * 0.22f - Vector3.up * 0.08f, guard.rotation);
            var glow = AssetDatabase.LoadAssetAtPath<Material>(KeyMaterialPath);
            if (glow != null) key.GetComponent<MeshRenderer>().sharedMaterial = glow;

            var carrier = EditorAssetUtils.GetOrAdd<GuardKeyCarrier>(guard.gameObject);
            EditorAssetUtils.Wire(carrier, ("brain", guard.GetComponent<GuardBrain>()), ("objectives", manager),
                ("objective", keyObjective), ("keyVisual", key));

            Transform stand = EditorAssetUtils.FindOrCreateChild(gameplay, "ArchiveDoor_StandPoint");
            stand.position = new Vector3(-10f, 0f, 83.6f); // hall side of the archive door
            var order = EditorAssetUtils.GetOrAdd<GuardDoorOrder>(guard.gameObject);
            EditorAssetUtils.Wire(order, ("objectives", manager), ("keyObjective", keyObjective),
                ("unlockObjective", unlockObjective), ("standPoint", stand));
        }
    }
}
