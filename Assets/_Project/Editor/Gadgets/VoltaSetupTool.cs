// Edit-mode tool for the Volta trap. Menu: AXIOM/Setup/18. Add Volta Trap (Academy).
//   1. GadgetData_VoltaTrap (Data/Gadgets): 2 charges (room for 3), 1.5 m trigger radius, 7 s stun.
//   2. "Pools/VoltaPool": three disabled traps (no runtime Instantiate): PROP_VoltaTrap, a coil under a glass bell,
//      a flickering blue light, a flash light for the discharge, a trigger sphere and a kinematic Rigidbody.
//   3. Player: the trap goes into the GadgetBelt's second slot; a VoltaPlacer is added and wired, with its see-through
//      preview and the ring of its trigger (GadgetPreviewBuilder).
//   4. The guard Animator gets a "Recover" trigger and a KnockedOut -> Locomotion transition, added to the
//      existing controller (rebuilding it would reset hand-tuned blend values).
// Run "4. Place Guards" before it (guard prefab with GuardStunReceiver). Saves Academy.unity. Safe to run again.
using Axiom.Core.Events;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.World;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class VoltaSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string DataPath = "Assets/_Project/Data/Gadgets/GadgetData_VoltaTrap.asset";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const int PoolSize = 3;

        [MenuItem("AXIOM/Setup/18. Add Volta Trap (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (!player.TryGetComponent(out PlayerInputReader input) || !player.TryGetComponent(out GadgetBelt belt))
            {
                Debug.LogError("[AXIOM] Player input or gadget belt missing. Run setup steps 2 and 7 first.");
                return;
            }

            GadgetData data = LoadOrCreateData();
            var noise = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            VoltaTrap[] pool = BuildPool(data, noise);

            var beltSo = new SerializedObject(belt);
            SerializedProperty gadgets = beltSo.FindProperty("gadgets");
            if (gadgets.arraySize < 2) gadgets.arraySize = 2;
            gadgets.GetArrayElementAtIndex(1).objectReferenceValue = data;
            beltSo.ApplyModifiedPropertiesWithoutUndo();

            var placer = EditorAssetUtils.GetOrAdd<VoltaPlacer>(player);
            EditorAssetUtils.Wire(placer, ("data", data), ("belt", belt), ("input", input), ("preview", GadgetPreviewBuilder.Ghost(player.transform, "VoltaPreview", "PROP_VoltaTrap")),
                ("triggerRing", GadgetPreviewBuilder.Ring(player.transform, "VoltaRing", LabLightsBuilder.TeslaBlue, 0.04f)));
            EditorAssetUtils.WireArray(placer, "pool", pool);
            EditorAssetUtils.SetInt(placer, "groundLayers", LayerMask.GetMask("Environment"));

            PatchGuardAnimator();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Volta trap added: data, pool of 3, player placer, guard Recover transition.");
        }

        private static GadgetData LoadOrCreateData()
        {
            bool isNew = AssetDatabase.LoadAssetAtPath<GadgetData>(DataPath) == null;
            var data = EditorAssetUtils.LoadOrCreate<GadgetData>(DataPath);
            if (!isNew) return data;
            data.displayName = "Volta Trap";
            data.startCharges = 2;
            data.maxCharges = 3;
            data.effectRadius = 1.5f;
            data.effectDuration = 7f;
            data.lifetime = 0f;
            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return data;
        }

        private static VoltaTrap[] BuildPool(GadgetData data, NoiseEventChannel noise)
        {
            Transform pools = EditorAssetUtils.FindOrCreateRoot("Pools").transform;
            Transform old = pools.Find("VoltaPool");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform poolRoot = EditorAssetUtils.FindOrCreateChild(pools, "VoltaPool");
            var arm = SoundLibraryBuilder.Set("SS_VoltaArm", "World/metalLatch", 0.8f, 1.4f, 1.6f, 1f, 12f);
            var zap = SoundLibraryBuilder.Set("SS_VoltaZap", "Impacts/impactGlass_medium", 1f, 1.5f, 1.8f, 2f, 25f);

            var pool = new VoltaTrap[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                var go = new GameObject($"VoltaTrap_{i}");
                go.transform.SetParent(poolRoot, false);
                PropKit.Place(go.transform, "PROP_VoltaTrap", Vector3.zero);

                Light coil = AddLight(go.transform, "CoilLight", 2f, 2.5f);
                EditorAssetUtils.Wire(go.AddComponent<LightFlicker>(), ("target", coil));
                Light flash = AddLight(go.transform, "FlashLight", 40f, 7f);

                var sphere = go.AddComponent<SphereCollider>();
                sphere.isTrigger = true;
                sphere.center = new Vector3(0f, 0.6f, 0f);
                sphere.radius = data.effectRadius;
                var body = go.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;
                AudioSource source = AudioSetupTool.Configure3D(go.AddComponent<AudioSource>(), WorldPropsBuilder.SfxGroup());

                var trap = go.AddComponent<VoltaTrap>();
                EditorAssetUtils.Wire(trap, ("data", data), ("trigger", sphere), ("coilLight", coil), ("flashLight", flash),
                    ("noiseChannel", noise), ("audioSource", source), ("armSound", arm), ("zapSound", zap));
                EditorAssetUtils.SetInt(trap, "targetLayers", LayerMask.GetMask("NPC"));
                go.SetActive(false);
                pool[i] = trap;
            }
            return pool;
        }

        private static Light AddLight(Transform parent, string name, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            light.type = LightType.Point;
            light.color = LabLightsBuilder.TeslaBlue;
            light.intensity = intensity;
            light.range = range;
            light.shadows = LightShadows.None;
            return light;
        }

        private static void PatchGuardAnimator()
        {
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(CharacterAnimatorBuilder.GuardControllerPath);
            if (controller == null) return;
            bool hasParameter = false;
            foreach (AnimatorControllerParameter p in controller.parameters) hasParameter |= p.name == "Recover";
            if (!hasParameter) controller.AddParameter("Recover", AnimatorControllerParameterType.Trigger);

            AnimatorState knockedOut = null, locomotion = null;
            foreach (ChildAnimatorState child in controller.layers[0].stateMachine.states)
            {
                if (child.state.name == "KnockedOut") knockedOut = child.state;
                if (child.state.name == "Locomotion") locomotion = child.state;
            }
            if (knockedOut == null || locomotion == null) return;
            foreach (AnimatorStateTransition t in knockedOut.transitions)
                if (t.destinationState == locomotion) return; // already patched
            AnimatorStateTransition recover = knockedOut.AddTransition(locomotion);
            recover.hasExitTime = false;
            recover.duration = 0.4f;
            recover.AddCondition(AnimatorConditionMode.If, 0f, "Recover");
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
        }
    }
}
