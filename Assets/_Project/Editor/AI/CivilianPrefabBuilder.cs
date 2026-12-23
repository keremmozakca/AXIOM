// Builds a civilian prefab (Prefabs/Characters/Civilian_<Look>.prefab) in edit mode: a NavMeshAgent with a
// capsule collider, the animated body in the look's colour (or a placeholder capsule before the art is set
// up), an Eye point, the same perception components as a guard (VisionSensor, SuspicionMeter, HearingSensor),
// a send-only AlertBroadcaster (civilians report on the radio, they do not receive calls), a StuckDetector,
// the CivilianBrain and the "!" alert mark. Scene references (player, route, safe points, guards, camera) are
// set on each scene instance by CivilianSetupTool.
using Axiom.AI;
using Axiom.AI.Civilian;
using Axiom.Core.Events;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class CivilianPrefabBuilder
    {
        private const float Height = 1.75f;
        private const float Radius = 0.3f;
        private const float EyeHeight = 1.55f;

        // Saved as Prefabs/Characters/<prefabName>.prefab; `dress` puts the clothes on (CostumeLooks, FacultyLooks).
        public static GameObject Build(string prefabName, CharacterModelKit.CharacterLook look, System.Action<Animator> dress,
            CivilianProfile profile, NoiseEventChannel noiseChannel, GuardAlertChannel alertChannel)
        {
            int npcLayer = LayerMask.NameToLayer("NPC");
            var root = new GameObject(prefabName) { layer = npcLayer };
            try
            {
                Animator animator = CharacterModelKit.AddModel(root.transform, look, npcLayer);
                if (animator == null) AddPlaceholderBody(root.transform, look, npcLayer);
                else dress(animator);
                Transform eye = new GameObject("Eye").transform;
                eye.SetParent(root.transform, false);
                eye.localPosition = new Vector3(0f, EyeHeight, 0.1f);

                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, Height * 0.5f, 0f);
                capsule.height = Height;
                capsule.radius = Radius;

                var agent = root.AddComponent<NavMeshAgent>();
                agent.radius = Radius;
                agent.height = Height;
                agent.speed = profile.walkSpeed;
                agent.acceleration = 12f;
                agent.angularSpeed = profile.turnSpeed;
                agent.stoppingDistance = 0.3f;
                agent.avoidancePriority = 70; // guards (50) push civilians aside, not the other way round

                var suspicion = root.AddComponent<SuspicionMeter>();
                var vision = root.AddComponent<VisionSensor>();
                var hearing = root.AddComponent<HearingSensor>();
                var radio = root.AddComponent<AlertBroadcaster>();
                var stuck = root.AddComponent<StuckDetector>();
                var brain = root.AddComponent<CivilianBrain>();
                EditorAssetUtils.Wire(suspicion, ("profile", profile));
                EditorAssetUtils.Wire(vision, ("profile", profile), ("eye", eye));
                EditorAssetUtils.SetInt(vision, "occlusionMask", LayerMask.GetMask("Environment", "VisionBlocker"));
                EditorAssetUtils.Wire(hearing, ("profile", profile), ("noiseChannel", noiseChannel));
                EditorAssetUtils.Wire(radio, ("alertChannel", alertChannel));
                var radioSettings = new SerializedObject(radio);
                radioSettings.FindProperty("receivesAlerts").boolValue = false;
                radioSettings.ApplyModifiedPropertiesWithoutUndo();
                EditorAssetUtils.Wire(stuck, ("agent", agent));
                EditorAssetUtils.Wire(brain, ("profile", profile), ("agent", agent), ("vision", vision), ("hearing", hearing),
                    ("suspicion", suspicion), ("radio", radio), ("stuckDetector", stuck), ("animator", animator));

                EditorAssetUtils.Wire(root.AddComponent<CivilianCommandReceiver>(), ("brain", brain), ("vision", vision), ("suspicion", suspicion));

                if (animator != null)
                {
                    EditorAssetUtils.Wire(root.AddComponent<NavAgentAnimator>(), ("agent", agent), ("animator", animator));
                    var pose = root.AddComponent<NpcPose>(); // talking / sitting, set per instance
                    EditorAssetUtils.Wire(pose, ("animator", animator));
                    EditorAssetUtils.Wire(brain, ("pose", pose));
                }

                BuildAlertMark(root.transform, brain, npcLayer);
                string path = $"Assets/_Project/Prefabs/Characters/{prefabName}.prefab";
                return PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        private static void BuildAlertMark(Transform root, CivilianBrain brain, int layer)
        {
            var go = new GameObject("AlertMark") { layer = layer };
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3(0f, Height + 0.45f, 0f);
            var text = go.AddComponent<TextMeshPro>();
            text.font = TMP_Settings.defaultFontAsset;
            text.text = "!";
            text.fontSize = 6f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.rectTransform.sizeDelta = new Vector2(1f, 1f);
            EditorAssetUtils.Wire(go.AddComponent<CivilianAlertMark>(), ("brain", brain), ("mark", text));
        }

        private static void AddPlaceholderBody(Transform parent, CharacterModelKit.CharacterLook look, int layer)
        {
            Material material = EditorAssetUtils.LoadOrCreateLitMaterial(look.MaterialPath, look.BodyColor);
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "PlaceholderBody";
            body.layer = layer;
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(parent, false);
            body.transform.localPosition = new Vector3(0f, Height * 0.5f, 0f);
            body.transform.localScale = new Vector3(Radius * 2f, Height * 0.5f, Radius * 2f);
            body.GetComponent<MeshRenderer>().sharedMaterial = material;
        }
    }
}
