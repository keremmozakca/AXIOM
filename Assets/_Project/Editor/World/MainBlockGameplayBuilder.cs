// Builds the main block's gameplay objects for setup step 14 (REDESIGN_PLAN §8.1–8.2; zone-local = world):
//   Wardrobe   : in Lucian's dormitory room; PUT ON THE MASK completes the mask objective, and the player's
//                PlayerCostumeSwitch (wired here to that objective) swaps the academy uniform for AXIOM's costume.
//   West door  : the main block's west door (ZoneGate); it opens once the mask is on, out to the open-air theatre.
//   Trigger    : just outside the west door, completes "leave the main block".
//   Meeting    : an OverheardConversation box across the east corridor at the meeting room door (§9.4): walking to
//                the dormitory, the player hears the officer and the two professors. Its dialogue box is the
//                prologue's (step 23 wires it again when it rebuilds that box).
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.Story;
using UnityEditor;
using Axiom.World;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class MainBlockGameplayBuilder
    {
        public static void Build(Transform gameplay, ObjectiveManager manager, ObjectiveData mask, ObjectiveData leave,
            NoiseEventChannel noise)
        {
            BuildWardrobe(gameplay, manager, mask);
            BuildMeetingTalk(gameplay);

            WorldPropsBuilder.BuildDoor(gameplay, "WestDoor", MainBlockBuilder.WestDoor,
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.2f), "Wood", new Vector3(2.5f, 0f, 0f), 1.5f, 5f, false),
                manager, mask, noise, 90f);
            ObjectiveSetupTool.Trigger(gameplay, "ObjectiveTrigger_LeaveMainBlock", MainBlockBuilder.WestDoor + new Vector3(-2.2f, 1.2f, 0f),
                new Vector3(1.2f, 2.4f, 3.5f), manager, leave);

            var costume = Object.FindFirstObjectByType<PlayerCostumeSwitch>(FindObjectsInactive.Include);
            if (costume != null) EditorAssetUtils.Wire(costume, ("objectives", manager), ("maskObjective", mask));
            else Debug.LogWarning("[AXIOM] No PlayerCostumeSwitch on the player: run step 20 (Dress AXIOM).");
        }

        private static void BuildMeetingTalk(Transform gameplay)
        {
            var box = new GameObject("MeetingRoom_Conversation") { layer = LayerMask.NameToLayer("Ignore Raycast") };
            box.transform.SetParent(gameplay, false);
            box.transform.position = MainBlockBuilder.MeetingDoor + new Vector3(-1.5f, 1.2f, 0f);
            var trigger = box.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(4.5f, 2.4f, 4f);
            var talk = box.AddComponent<OverheardConversation>();
            var so = new SerializedObject(talk);
            SerializedProperty lines = so.FindProperty("lines");
            (string speaker, string text, float seconds)[] script =
            {
                ("OFFICER", "The Concordat does not ask twice. HELIOS will be ready in a week.", 4.5f),
                ("PROF. HALE", "The capacitor cannot hold that much charge. It will burn.", 4f),
                ("OFFICER", "Then make it hold, Professor. Or we find someone who can.", 4f),
                ("PROF. MARSH", "Without Lenz, nobody here understands the optics.", 4f),
            };
            lines.arraySize = script.Length;
            for (int i = 0; i < script.Length; i++)
            {
                SerializedProperty line = lines.GetArrayElementAtIndex(i);
                line.FindPropertyRelative("speaker").stringValue = script[i].speaker;
                line.FindPropertyRelative("text").stringValue = script[i].text;
                line.FindPropertyRelative("seconds").floatValue = script[i].seconds;
            }
            so.FindProperty("view").objectReferenceValue = Object.FindFirstObjectByType<DialogueBoxView>(FindObjectsInactive.Include);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // A tall wardrobe against the room's west wall, facing the door; AXIOM's cloak hangs inside (R3 model).
        private static void BuildWardrobe(Transform gameplay, ObjectiveManager manager, ObjectiveData mask)
        {
            Transform spot = EditorAssetUtils.FindOrCreateRoot("Level").transform.Find(MainBlockBuilder.RootName + "/Markers/WardrobeSpot");
            var root = new GameObject("Wardrobe") { layer = LayerMask.NameToLayer("Interactable") };
            root.transform.SetParent(gameplay, false);
            root.transform.SetPositionAndRotation(spot != null ? spot.position : new Vector3(4.9f, 0f, -3f),
                spot != null ? spot.rotation : Quaternion.Euler(0f, 90f, 0f));
            // 1.1 m wide along the wall, 0.6 m deep; the focus point must stay outside the box (the interactor's line of sight).
            KitPlacer.Box(root.transform, "Body", new Vector3(0f, 1f, 0f), new Vector3(1.1f, 2f, 0.6f), "Wood");
            var focus = new GameObject("Focus").transform;
            focus.SetParent(root.transform, false);
            focus.localPosition = new Vector3(0f, 1.2f, 0.45f); // in front of the doors (+Z of the root faces the room)
            var use = root.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(use, ("objectives", manager), ("objective", mask), ("focusPoint", focus));
            WorldPropsBuilder.SetString(use, "prompt", "PUT ON THE MASK");
        }
    }
}
