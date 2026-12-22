// Edit-mode tool for ROADMAP 3.5 (VFX and feedback). Menu: AXIOM/Setup/21. Add VFX and Camera Shake (Academy).
//   1. "Pools/VfxPool": pre-placed one-shot effects (3 sound rings, 4 dust puffs, 4 spark bursts, 4 muzzle flashes) with a VfxPool and
//      a NoiseVfxPlayer that plays them from the shared NoiseChannel (resonator -> rings + dust, takedown and
//      landing -> dust, machinery -> sparks).
//      Pistol shots (ShotChannel, I4) come through a ShotVfxPlayer with 6 bullet tracers.
//   2. Volta traps (Pools/VoltaPool): each gets a VoltaArc (beam LineRenderer + blue spark burst) and an impulse.
//   3. Camera shake: a CinemachineImpulseListener on the follow camera; impulse sources on the player (hurt, via
//      PlayerHurtShake), the Volta traps (discharge) and the capacitor console (blast).
//   4. "AmbientVFX": crackling sparks on the two Tesla coils and warm motes over the Library's desk lamps.
// Run after steps 2, 7, 14 and 18 (step 15 runs it at the end). Saves Academy.unity. Safe to run again.
using Axiom.Core.Events;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.VFX;
using Axiom.World;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class VfxSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const string ResonatorDataPath = "Assets/_Project/Data/Gadgets/GadgetData_AcousticResonator.asset";

        [MenuItem("AXIOM/Setup/21. Add VFX and Camera Shake (Academy)")]
        public static void Run()
        {
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }
            var noise = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            var resonator = AssetDatabase.LoadAssetAtPath<GadgetData>(ResonatorDataPath);
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            GameObject cmCamera = EditorAssetUtils.FindOrCreateRoot("PlayerFollowCamera");
            if (noise == null || resonator == null || !player.TryGetComponent(out PlayerHealth health))
            {
                Debug.LogError("[AXIOM] NoiseChannel, resonator data or player health missing. Run steps 2 and 7 first.");
                return;
            }

            BuildPool(noise, resonator.effectRadius);
            DressVoltaTraps();
            AddCameraShake(player, health, cmCamera);
            BuildAmbient();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[AXIOM] VFX added: pooled rings, dust and sparks from noise, Volta arc, camera shake, coil sparks and motes.");
        }

        private static void BuildPool(NoiseEventChannel noise, float resonatorRadius)
        {
            Transform pools = EditorAssetUtils.FindOrCreateRoot("Pools").transform;
            Transform old = pools.Find("VfxPool");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            Transform root = EditorAssetUtils.FindOrCreateChild(pools, "VfxPool");

            var rings = new ParticleSystem[3];
            var dust = new ParticleSystem[4];
            var sparks = new ParticleSystem[4];
            var flashes = new ParticleSystem[4];
            for (int i = 0; i < rings.Length; i++) rings[i] = VfxAssets.SoundRing(root, $"SoundRing_{i}", resonatorRadius);
            for (int i = 0; i < dust.Length; i++) dust[i] = VfxAssets.DustPuff(root, $"Dust_{i}");
            for (int i = 0; i < sparks.Length; i++) sparks[i] = VfxAssets.SparkBurst(root, $"Sparks_{i}", VfxAssets.SparkHot, VfxAssets.SparkWarm);
            for (int i = 0; i < flashes.Length; i++) flashes[i] = VfxAssets.MuzzleFlash(root, $"MuzzleFlash_{i}");

            var pool = root.gameObject.AddComponent<VfxPool>();
            var poolSo = new SerializedObject(pool);
            SerializedProperty effects = poolSo.FindProperty("effects");
            effects.arraySize = 4;
            SetEntry(effects.GetArrayElementAtIndex(0), VfxKind.SoundRing, rings);
            SetEntry(effects.GetArrayElementAtIndex(1), VfxKind.Dust, dust);
            SetEntry(effects.GetArrayElementAtIndex(2), VfxKind.Sparks, sparks);
            SetEntry(effects.GetArrayElementAtIndex(3), VfxKind.MuzzleFlash, flashes);
            poolSo.ApplyModifiedPropertiesWithoutUndo();

            BuildTracers(root, pool);
            var player = root.gameObject.AddComponent<NoiseVfxPlayer>();
            EditorAssetUtils.Wire(player, ("noiseChannel", noise), ("pool", pool));
            var playerSo = new SerializedObject(player);
            SerializedProperty list = playerSo.FindProperty("effects");
            (NoiseType type, VfxKind kind, float reference, Vector2 range)[] map =
            {
                (NoiseType.Resonator, VfxKind.SoundRing, resonatorRadius, new Vector2(0.5f, 1.5f)),
                (NoiseType.Resonator, VfxKind.Dust, 0f, new Vector2(0.5f, 0.5f)),
                (NoiseType.Takedown, VfxKind.Dust, 0f, new Vector2(1f, 1f)),
                (NoiseType.Landing, VfxKind.Dust, 0f, new Vector2(0.6f, 0.6f)),
                (NoiseType.Machinery, VfxKind.Sparks, 6f, new Vector2(1f, 2.5f)),
            };
            list.arraySize = map.Length;
            for (int i = 0; i < map.Length; i++)
            {
                SerializedProperty e = list.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("type").enumValueIndex = (int)map[i].type;
                e.FindPropertyRelative("effect").enumValueIndex = (int)map[i].kind;
                e.FindPropertyRelative("referenceRadius").floatValue = map[i].reference;
                e.FindPropertyRelative("scaleRange").vector2Value = map[i].range;
            }
            playerSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void BuildTracers(Transform root, VfxPool pool)
        {
            var tracers = new Object[6];
            for (int i = 0; i < tracers.Length; i++)
            {
                var go = new GameObject($"Tracer_{i}");
                go.transform.SetParent(root, false);
                var line = go.AddComponent<LineRenderer>();
                line.sharedMaterial = VfxAssets.Beam;
                line.useWorldSpace = true;
                line.positionCount = 2;
                line.textureMode = LineTextureMode.Stretch;
                line.widthCurve = AnimationCurve.Linear(0f, 0.012f, 1f, 0.035f);
                line.colorGradient = Gradient(VfxAssets.SparkHot, VfxAssets.SparkWarm);
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                line.receiveShadows = false;
                var flash = new GameObject("Flash").AddComponent<Light>();
                flash.transform.SetParent(go.transform, false);
                flash.type = LightType.Point;
                flash.color = VfxAssets.SparkWarm;
                flash.intensity = 12f;
                flash.range = 5f;
                flash.shadows = LightShadows.None;
                flash.enabled = false;
                var tracer = go.AddComponent<BulletTracer>();
                EditorAssetUtils.Wire(tracer, ("line", line), ("flash", flash));
                go.SetActive(false);
                tracers[i] = tracer;
            }
            var player = root.gameObject.AddComponent<ShotVfxPlayer>();
            EditorAssetUtils.Wire(player, ("shotChannel", EditorAssetUtils.LoadOrCreate<ShotEventChannel>(GuardArmory.ShotChannelPath)), ("pool", pool));
            EditorAssetUtils.WireArray(player, "tracers", tracers);
        }

        private static void SetEntry(SerializedProperty entry, VfxKind kind, ParticleSystem[] systems)
        {
            entry.FindPropertyRelative("kind").enumValueIndex = (int)kind;
            SerializedProperty array = entry.FindPropertyRelative("systems");
            array.arraySize = systems.Length;
            for (int i = 0; i < systems.Length; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = systems[i];
        }

        private static void DressVoltaTraps()
        {
            Transform pool = EditorAssetUtils.FindOrCreateRoot("Pools").transform.Find("VoltaPool");
            if (pool == null)
            {
                Debug.LogWarning("[AXIOM] Pools/VoltaPool missing: run step 18 first. The Volta arc was skipped.");
                return;
            }
            foreach (VoltaTrap trap in pool.GetComponentsInChildren<VoltaTrap>(true))
            {
                Transform old = trap.transform.Find("Arc");
                if (old != null) Object.DestroyImmediate(old.gameObject);
                var arcGo = new GameObject("Arc");
                arcGo.transform.SetParent(trap.transform, false);
                var origin = new GameObject("ArcOrigin").transform;
                origin.SetParent(trap.transform, false);
                origin.SetParent(arcGo.transform, true);
                origin.localPosition = new Vector3(0f, 0.27f, 0f); // the brass knob on the glass bell

                var line = arcGo.AddComponent<LineRenderer>();
                line.sharedMaterial = VfxAssets.Beam;
                line.useWorldSpace = true;
                line.textureMode = LineTextureMode.Stretch;
                line.widthCurve = AnimationCurve.Linear(0f, 0.12f, 1f, 0.06f);
                line.colorGradient = Gradient(VfxAssets.VoltaWhite, LabLightsBuilder.TeslaBlue);
                line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                line.receiveShadows = false;
                ParticleSystem sparks = VfxAssets.SparkBurst(arcGo.transform, "StrikeSparks", VfxAssets.VoltaWhite, LabLightsBuilder.TeslaBlue, 24);

                var arc = arcGo.AddComponent<VoltaArc>();
                EditorAssetUtils.Wire(arc, ("line", line), ("sparks", sparks), ("origin", origin));
                CinemachineImpulseSource impulse = Impulse(trap.gameObject, CinemachineImpulseDefinition.ImpulseShapes.Bump,
                    0.3f, 18f, new Vector3(0f, -0.12f, 0f));
                EditorAssetUtils.Wire(trap, ("arc", arc), ("impulse", impulse));
            }
        }

        private static void AddCameraShake(GameObject player, PlayerHealth health, GameObject cmCamera)
        {
            EditorAssetUtils.GetOrAdd<CinemachineImpulseListener>(cmCamera);

            CinemachineImpulseSource hurt = Impulse(player, CinemachineImpulseDefinition.ImpulseShapes.Recoil, 0.25f, 0f,
                new Vector3(0.1f, -0.15f, 0f));
            var shake = EditorAssetUtils.GetOrAdd<PlayerHurtShake>(player);
            EditorAssetUtils.Wire(shake, ("health", health), ("impulse", hurt));

            var capacitor = Object.FindFirstObjectByType<CapacitorOverload>(FindObjectsInactive.Include);
            if (capacitor == null)
            {
                Debug.LogWarning("[AXIOM] Capacitor console not found: run step 14 first. Its blast shake was skipped.");
                return;
            }
            CinemachineImpulseSource blast = Impulse(capacitor.gameObject, CinemachineImpulseDefinition.ImpulseShapes.Explosion,
                1.2f, 45f, new Vector3(0f, -0.35f, 0f));
            EditorAssetUtils.Wire(capacitor, ("blastImpulse", blast));
        }

        // velocity = direction and size (m) of the kick at force 1: a few centimetres reads as a hit, more is nauseating.
        // dissipation 0 = the same strength everywhere (the player's own hurt); otherwise it fades out over that distance.
        private static CinemachineImpulseSource Impulse(GameObject go, CinemachineImpulseDefinition.ImpulseShapes shape,
            float duration, float dissipationDistance, Vector3 velocity)
        {
            var source = EditorAssetUtils.GetOrAdd<CinemachineImpulseSource>(go);
            source.ImpulseDefinition.ImpulseShape = shape;
            source.ImpulseDefinition.ImpulseDuration = duration;
            source.ImpulseDefinition.ImpulseType = dissipationDistance > 0f
                ? CinemachineImpulseDefinition.ImpulseTypes.Dissipating
                : CinemachineImpulseDefinition.ImpulseTypes.Uniform;
            if (dissipationDistance > 0f) source.ImpulseDefinition.DissipationDistance = dissipationDistance;
            source.DefaultVelocity = velocity;
            EditorUtility.SetDirty(source);
            return source;
        }

        private static void BuildAmbient()
        {
            GameObject old = GameObject.Find("AmbientVFX");
            if (old != null) Object.DestroyImmediate(old);
            Transform root = EditorAssetUtils.FindOrCreateRoot("AmbientVFX").transform;

            Vector3 top = new Vector3(0f, LabFurnitureBuilder.CoilHeight + 0.15f, 0f);
            VfxAssets.CoilCrackle(root, "CoilSparks_W").transform.position = LabFurnitureBuilder.CoilWest + top;
            VfxAssets.CoilCrackle(root, "CoilSparks_E").transform.position = LabFurnitureBuilder.CoilEast + top;

            foreach (Vector3 lamp in new[] { new Vector3(-7f, 0f, 62f), new Vector3(7f, 0f, 62f), new Vector3(-7f, 0f, 72f),
                         new Vector3(7f, 0f, 72f), new Vector3(0f, 0f, 72f) })
                VfxAssets.Motes(root, $"Motes_{lamp.x:0}_{lamp.z:0}", new Vector3(3f, 1.6f, 3f)).transform.position = lamp + Vector3.up * 1.7f;
        }

        private static Gradient Gradient(Color a, Color b)
        {
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(a, 0f), new GradientColorKey(b, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 1f) });
            return g;
        }
    }
}
