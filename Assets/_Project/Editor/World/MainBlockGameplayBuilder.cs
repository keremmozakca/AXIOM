// Builds the main block's gameplay objects for setup step 14 (REDESIGN_PLAN §8.1–8.2; zone-local = world):
//   Wardrobe   : in Lucian's dormitory room; PUT ON THE MASK completes the mask objective, and the player's
//                PlayerCostumeSwitch (wired here to that objective) swaps the academy uniform for AXIOM's costume.
//   West door  : the main block's west door (ZoneGate); it opens once the mask is on, out to the open-air theatre.
//                MaskMoment on the wardrobe: a close-up camera in the room (looks at the player's head), the ∴ flare
//                on the mask's mark and the music's Tense hold.
//   Trigger    : just outside the west door, completes "leave the main block".
//   Room entries: RoomEntryAlert boxes behind the doors of the meeting room and Prof. Vale's office.
//   Meeting    : an OverheardConversation box across the east corridor at the meeting room door (§9.4): walking to
//                the dormitory, the player hears the officer and the two professors. Its dialogue box is the
//                prologue's (step 23 wires it again when it rebuilds that box).
using System.Linq;
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.AI.Guard;
using Axiom.Audio;
using Axiom.Core.Events;
using Axiom.Core.Objectives;
using Axiom.Player;
using Axiom.Story;
using Unity.Cinemachine;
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
            GameObject wardrobe = BuildWardrobe(gameplay, manager, mask);
            BuildMeetingTalk(gameplay);
            BuildRoomEntries(gameplay);

            WorldPropsBuilder.BuildDoor(gameplay, "WestDoor", MainBlockBuilder.WestDoor,
                new WorldPropsBuilder.DoorSpec(new Vector3(2.4f, 3.3f, 0.2f), "Wood", new Vector3(2.5f, 0f, 0f), 1.5f, 5f, false),
                manager, mask, noise, 90f);
            ObjectiveSetupTool.Trigger(gameplay, "ObjectiveTrigger_LeaveMainBlock", MainBlockBuilder.WestDoor + new Vector3(-2.2f, 1.2f, 0f),
                new Vector3(1.2f, 2.4f, 3.5f), manager, leave);

            var costume = Object.FindFirstObjectByType<PlayerCostumeSwitch>(FindObjectsInactive.Include);
            if (costume == null)
            {
                Debug.LogWarning("[AXIOM] No PlayerCostumeSwitch on the player: run step 20 (Dress AXIOM).");
                return;
            }
            EditorAssetUtils.Wire(costume, ("objectives", manager), ("maskObjective", mask));
            BuildMaskMoment(wardrobe, costume);
        }

        private static void BuildMaskMoment(GameObject wardrobe, PlayerCostumeSwitch costume)
        {
            Transform player = costume.transform;
            Transform head = player.Find("CameraTarget");
            var cam = new GameObject("Cam_MaskMoment");
            cam.transform.SetParent(wardrobe.transform.parent, false);
            // Against the wall beside the wardrobe, a little into the room: the player faces the wardrobe, so this
            // sees his face and mask from the side-front while he dresses (behind him would show only the cape).
            cam.transform.position = wardrobe.transform.TransformPoint(new Vector3(1.5f, 1.6f, 0.35f));
            var cinemachine = cam.AddComponent<CinemachineCamera>();
            cinemachine.Priority = 100;
            cinemachine.LookAt = head;
            LensSettings lens = cinemachine.Lens;
            lens.FieldOfView = 40f;
            lens.NearClipPlane = 0.1f;
            cinemachine.Lens = lens;
            cam.AddComponent<CinemachineHardLookAt>();
            if (head != null) cam.transform.LookAt(head.position);
            // A soft warm fill on the face, on only while the close-up camera is (the room is dark on this side).
            var fill = new GameObject("FillLight").AddComponent<Light>();
            fill.transform.SetParent(cam.transform, false);
            fill.transform.localPosition = new Vector3(0.3f, 0.4f, 0.2f);
            fill.type = LightType.Point;
            fill.color = ZoneLightsBuilder.Candle;
            fill.intensity = 2.5f;
            fill.range = 3.5f;
            fill.shadows = LightShadows.None;
            cam.SetActive(false);

            Renderer mark = null;
            foreach (var r in player.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                if (r.sharedMesh != null && r.sharedMesh.name.Contains("MaskMark")) mark = r;
            if (mark == null) Debug.LogWarning("[AXIOM] No AXIOM mask mark on the player: the ∴ flare is skipped.");
            var moment = wardrobe.AddComponent<MaskMoment>();
            EditorAssetUtils.Wire(moment, ("costume", costume),
                ("input", player.GetComponent<PlayerInputReader>()), ("closeUpCamera", cam), ("maskMark", mark),
                ("music", Object.FindFirstObjectByType<MusicLayerController>(FindObjectsInactive.Include)));
            Transform cloak = wardrobe.transform.Find("Body/" + CloakName);
            if (cloak != null) EditorAssetUtils.Wire(moment, ("hideWhenMasked", cloak.gameObject));
        }

        // Whoever comes upright through these doors is noticed by the people inside (RoomEntryAlert). The boxes lie inside the
        // room, 0.6 m behind the west wall, and point east into it.
        private static void BuildRoomEntries(Transform gameplay)
        {
            Transform npcs = EditorAssetUtils.FindOrCreateRoot("NPCs").transform;
            RoomEntry(gameplay, npcs, "RoomEntry_Meeting", MainBlockBuilder.MeetingDoor,
                new[] { GuardSetupTool.MeetingOfficerName }, new[] { "Prof_Hale", "Prof_Marsh" });
            RoomEntry(gameplay, npcs, "RoomEntry_ValeOffice", MainBlockBuilder.ValeOfficeDoor, new string[0], new[] { "Prof_Vale" });
        }

        private static void RoomEntry(Transform gameplay, Transform npcs, string name, Vector3 door, string[] guards, string[] civilians)
        {
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("Ignore Raycast") };
            go.transform.SetParent(gameplay, false);
            go.transform.SetPositionAndRotation(door + new Vector3(1.1f, 1.2f, 0f), Quaternion.Euler(0f, 90f, 0f));
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(3f, 2.4f, 1f);
            var player = Object.FindFirstObjectByType<PlayerCostumeSwitch>(FindObjectsInactive.Include);
            if (player == null) return; // Build warns about it
            var alert = go.AddComponent<RoomEntryAlert>();
            EditorAssetUtils.Wire(alert, ("costume", player), ("stance", player.GetComponent<PlayerStance>()));
            EditorAssetUtils.WireArray(alert, "guards", guards.Select(n => (Object)npcs.Find(n).GetComponent<GuardBrain>()).ToArray());
            EditorAssetUtils.WireArray(alert, "civilians",
                civilians.Select(n => (Object)npcs.Find("Civilians/" + n).GetComponent<CivilianBrain>()).ToArray());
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
            (string speakerKey, string lineKey, float seconds)[] script =
            {
                ("speaker.officer", "meeting.week", 4.5f),
                ("speaker.hale", "meeting.burn", 4f),
                ("speaker.officer", "meeting.hold", 4f),
                ("speaker.marsh", "meeting.optics", 4f),
            };
            lines.arraySize = script.Length;
            for (int i = 0; i < script.Length; i++)
            {
                SerializedProperty line = lines.GetArrayElementAtIndex(i);
                line.FindPropertyRelative("speakerKey").stringValue = script[i].speakerKey;
                line.FindPropertyRelative("lineKey").stringValue = script[i].lineKey;
                line.FindPropertyRelative("seconds").floatValue = script[i].seconds;
            }
            so.FindProperty("view").objectReferenceValue = 
                Object.FindObjectsByType<DialogueBoxView>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(v => v.name == "DialogueBox");
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // A tall wardrobe against the room's west wall, facing the door; AXIOM's cloak and mask hang inside (hidden once worn, MaskMoment).
        private const string CloakName = "HangingCloak";
        private static readonly Vector3 MaskOnCloak = new Vector3(-0.26f, 1.36f, 0.17f);

        private static GameObject BuildWardrobe(Transform gameplay, ObjectiveManager manager, ObjectiveData mask)
        {
            Transform spot = EditorAssetUtils.FindOrCreateRoot("Level").transform.Find(MainBlockBuilder.RootName + "/Markers/WardrobeSpot");
            var root = new GameObject("Wardrobe") { layer = LayerMask.NameToLayer("Interactable") };
            root.transform.SetParent(gameplay, false);
            root.transform.SetPositionAndRotation(spot != null ? spot.position : new Vector3(4.9f, 0f, -3f),
                spot != null ? spot.rotation : Quaternion.Euler(0f, 90f, 0f));
            // 1.1 m wide along the wall, 0.6 m deep; the focus point must stay outside the box (the interactor's line of sight).
            GameObject body = KitPlacer.Box(root.transform, "Body", new Vector3(0f, 1f, 0f), new Vector3(1.1f, 2f, 0.6f), "Wood");
            if (PropKit.Place(body.transform, "PROP_Wardrobe", Vector3.down) != null) PropKit.Hide(body);
            GameObject cloak = PropKit.Place(body.transform, "PROP_WardrobeCloak", Vector3.down);
            if (cloak != null)
            {
                cloak.name = CloakName;
                MaskProp.Place(cloak.transform, root.transform.TransformPoint(MaskOnCloak), root.transform.rotation * Quaternion.Euler(-6f, 0f, 0f));
            }
            var focus = new GameObject("Focus").transform;
            focus.SetParent(root.transform, false);
            focus.localPosition = new Vector3(0f, 1.2f, 0.45f); // in front of the doors (+Z of the root faces the room)
            var use = root.AddComponent<ObjectiveInteractable>();
            EditorAssetUtils.Wire(use, ("objectives", manager), ("objective", mask), ("focusPoint", focus));
            WorldPropsBuilder.SetString(use, "promptKey", "prompt.mask");
            return root;
        }
    }
}
