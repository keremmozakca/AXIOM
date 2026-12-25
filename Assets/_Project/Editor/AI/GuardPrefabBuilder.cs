// Builds the Concordat guard prefab (Prefabs/Characters/Guard_Concordat.prefab) in edit mode:
// a NavMeshAgent with a capsule collider, the animated body (or, before the art is set up, a placeholder
// capsule with a red visor that shows where it looks) driven by NavAgentAnimator,
// an Eye point for the vision raycasts, the world-space suspicion indicator, the takedown target, the body that can be dragged away and the body
// detector, footstep sounds (once the sound sets exist), and all AI components wired to the shared assets.
// Scene-specific references (the player, the patrol route) are set on each scene instance by GuardSetupTool.
using Axiom.AI;
using Axiom.AI.Guard;
using Axiom.Core.Events;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Axiom.EditorTools
{
    public static class GuardPrefabBuilder
    {
        // The looks of R5 (REDESIGN_PLAN §7, OfficerLooks). Same AI, same body, different clothes; the lantern bearers also
        // carry a light. Each look is its own prefab: Guard_Concordat (Helmet), Guard_Concordat_Greatcoat, ...
        public enum Look { Helmet, Greatcoat, Officer, Lantern }

        private static string PrefabPath(Look look) =>
            $"Assets/_Project/Prefabs/Characters/Guard_Concordat{(look == Look.Helmet ? "" : "_" + look)}.prefab";

        private const string BodyMaterialPath = "Assets/_Project/Art/Materials/M_Placeholder_Guard.mat";
        private const string VisorMaterialPath = "Assets/_Project/Art/Materials/M_Placeholder_GuardVisor.mat";

        private const float Height = 1.8f;
        private const float Radius = 0.35f;
        private const float EyeHeight = 1.65f;

        public static GameObject Build(Look look, GuardProfile profile, NoiseEventChannel noiseChannel, GuardAlertChannel alertChannel)
        {
            int npcLayer = LayerMask.NameToLayer("NPC");
            var root = new GameObject("Guard_Concordat") { layer = npcLayer };
            try
            {
                // The animated body once "8. Build Animated Characters" has set up the art, otherwise a capsule.
                Animator animator = CharacterModelKit.AddModel(root.transform, CharacterModelKit.Guard, npcLayer);
                if (animator == null) AddPlaceholderBody(root.transform, npcLayer);
                else if (look == Look.Helmet) CostumeLooks.DressGuard(animator); // tunic, helmet, boots, belt, armband
                else if (look == Look.Officer) OfficerLooks.DressOfficer(animator);
                else OfficerLooks.DressGreatcoat(animator);
                Transform eye = new GameObject("Eye").transform;
                eye.SetParent(root.transform, false);
                eye.localPosition = new Vector3(0f, EyeHeight, 0.12f);

                var capsule = root.AddComponent<CapsuleCollider>();
                capsule.center = new Vector3(0f, Height * 0.5f, 0f);
                capsule.height = Height;
                capsule.radius = Radius;

                var agent = root.AddComponent<NavMeshAgent>();
                agent.radius = Radius;
                agent.height = Height;
                agent.baseOffset = 0f;
                agent.speed = profile.walkSpeed;
                agent.acceleration = 12f;
                agent.angularSpeed = profile.turnSpeed;
                agent.stoppingDistance = 0.3f;
                agent.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;

                var suspicion = root.AddComponent<SuspicionMeter>();
                var vision = root.AddComponent<VisionSensor>();
                var hearing = root.AddComponent<HearingSensor>();
                var radio = root.AddComponent<AlertBroadcaster>();
                var stuck = root.AddComponent<StuckDetector>();
                var brain = root.AddComponent<GuardBrain>();

                EditorAssetUtils.Wire(suspicion, ("profile", profile));
                EditorAssetUtils.Wire(vision, ("profile", profile), ("eye", eye));
                EditorAssetUtils.SetInt(vision, "occlusionMask", LayerMask.GetMask("Environment", "VisionBlocker"));
                EditorAssetUtils.Wire(hearing, ("profile", profile), ("noiseChannel", noiseChannel));
                EditorAssetUtils.Wire(radio, ("alertChannel", alertChannel));
                EditorAssetUtils.Wire(stuck, ("agent", agent));
                EditorAssetUtils.Wire(brain,
                    ("profile", profile), ("agent", agent), ("vision", vision), ("hearing", hearing),
                    ("suspicion", suspicion), ("radio", radio), ("stuckDetector", stuck), ("noiseChannel", noiseChannel));

                var takedown = root.AddComponent<GuardTakedownTarget>();
                EditorAssetUtils.Wire(takedown, ("brain", brain), ("bodyCollider", capsule), ("animator", animator));
                var stun = root.AddComponent<GuardStunReceiver>();
                EditorAssetUtils.Wire(stun, ("brain", brain), ("animator", animator), ("sparks", BuildStunSparks(root.transform, npcLayer)));
                var bodyDetector = root.AddComponent<GuardBodyDetector>();
                EditorAssetUtils.Wire(bodyDetector, ("brain", brain), ("vision", vision));
                EditorAssetUtils.Wire(root.AddComponent<GuardSleeperCheck>(), ("brain", brain), ("vision", vision));

                Behaviour footsteps = null;
                // Footstep sounds once "11. Add Sound Effects" has created the sound sets.
                var steps = AssetDatabase.LoadAssetAtPath<Axiom.Audio.SoundSet>(SoundLibraryBuilder.GuardFootstepPath);
                if (steps != null)
                {
                    var feet = new GameObject("FootstepAudio") { layer = npcLayer };
                    feet.transform.SetParent(root.transform, false);
                    feet.transform.localPosition = new Vector3(0f, 0.1f, 0f);
                    var mixer = AssetDatabase.LoadAssetAtPath<UnityEngine.Audio.AudioMixer>(AudioMixerBuilder.MixerPath);
                    AudioSource source = AudioSetupTool.Configure3D(feet.AddComponent<AudioSource>(),
                        mixer != null ? AudioMixerBuilder.Group(mixer, "SFX") : null);
                    footsteps = root.AddComponent<Axiom.Audio.NpcFootsteps>();
                    EditorAssetUtils.Wire(footsteps, ("agent", agent), ("source", source), ("steps", steps));
                }

                if (animator != null)
                {
                    var navAnimator = root.AddComponent<NavAgentAnimator>();
                    EditorAssetUtils.Wire(navAnimator, ("agent", agent), ("animator", animator));
                    EditorAssetUtils.Wire(root.AddComponent<GuardBody>(), ("brain", brain), ("target", takedown), ("animator", animator),
                        ("footsteps", footsteps)); // knocked out: can be dragged away
                }

                EditorAssetUtils.Wire(root.AddComponent<GuardStateLabel>(), ("brain", brain));
                if (animator != null)
                    EditorAssetUtils.Wire(root.AddComponent<GuardIdlePose>(), ("brain", brain), ("animator", animator));

                if (animator != null) GuardArmory.Arm(animator, brain, look == Look.Lantern);
                if (look == Look.Lantern && animator != null) OfficerLooks.GiveLantern(animator, brain, profile);
                SuspicionIndicatorBuilder.Build(root.transform, suspicion, brain);
                return PrefabUtility.SaveAsPrefabAsset(root, PrefabPath(look));
            }
            finally
            {
                Object.DestroyImmediate(root);
            }
        }

        // Flickering blue light around a stunned guard (shown by GuardStunReceiver).
        private static GameObject BuildStunSparks(Transform parent, int layer)
        {
            var go = new GameObject("StunSparks") { layer = layer };
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = LabLightsBuilder.TeslaBlue;
            light.intensity = 5f;
            light.range = 3f;
            light.shadows = LightShadows.None;
            var flicker = go.AddComponent<Axiom.World.LightFlicker>();
            EditorAssetUtils.Wire(flicker, ("target", light));
            EditorAssetUtils.SetFloat(flicker, "speed", 30f);
            go.SetActive(false);
            return go;
        }

        // Fallback look before the animated body is set up: a navy capsule and a red visor facing forward.
        private static void AddPlaceholderBody(Transform parent, int layer)
        {
            Material bodyMaterial = EditorAssetUtils.LoadOrCreateLitMaterial(BodyMaterialPath, new Color32(0x2F, 0x3D, 0x5C, 0xFF));
            Material visorMaterial = EditorAssetUtils.LoadOrCreateLitMaterial(VisorMaterialPath, new Color32(0xFF, 0x3B, 0x2F, 0xFF));

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "PlaceholderBody";
            body.layer = layer;
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(parent, false);
            body.transform.localPosition = new Vector3(0f, Height * 0.5f, 0f);
            body.transform.localScale = new Vector3(Radius * 2f, Height * 0.5f, Radius * 2f);
            body.GetComponent<MeshRenderer>().sharedMaterial = bodyMaterial;

            GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "Visor";
            visor.layer = layer;
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.transform.SetParent(parent, false);
            visor.transform.localPosition = new Vector3(0f, EyeHeight, 0.3f);
            visor.transform.localScale = new Vector3(0.45f, 0.12f, 0.12f);
            visor.GetComponent<MeshRenderer>().sharedMaterial = visorMaterial;
        }
    }
}
