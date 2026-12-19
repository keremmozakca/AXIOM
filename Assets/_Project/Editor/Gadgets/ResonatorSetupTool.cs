// Edit-mode tool. Menu: AXIOM/Setup/7. Add Acoustic Resonator (Academy).
//   1. GadgetData asset, materials and the AcousticResonator prefab.
//   2. "Pools/ResonatorPool": disabled prefab instances waiting to be thrown (no runtime Instantiate).
//   3. Player: GadgetBelt, ResonatorThrower, ThrowPoint, the throw arc (LineRenderer) and the Aim/UseGadget inputs.
//   4. "Pickups": one resonator charge on each PickupSpot_Resonator marker in the Courtyard.
//   5. HUD: the gadget panel (bottom right), if missing.
// Saves Academy.unity. Safe to run again.
using Axiom.Core.Events;
using Axiom.Gadgets;
using Axiom.Player;
using Axiom.UI;
using Axiom.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Axiom.EditorTools
{
    public static class ResonatorSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string DataPath = "Assets/_Project/Data/Gadgets/GadgetData_AcousticResonator.asset";
        private const string NoiseChannelPath = "Assets/_Project/Data/Events/NoiseChannel.asset";
        private const string ArcMaterialPath = "Assets/_Project/Art/Materials/M_ThrowArc.mat";
        private const int PoolSize = 4;

        [MenuItem("AXIOM/Setup/7. Add Acoustic Resonator (Academy)")]
        public static void Run()
        {
            if (!UiKit.EnsureTmpEssentials()) return;
            var scene = EditorSceneManager.GetActiveScene();
            if (scene.path != AcademyScenePath)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);
            }

            var noiseChannel = AssetDatabase.LoadAssetAtPath<NoiseEventChannel>(NoiseChannelPath);
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            if (noiseChannel == null || !player.TryGetComponent(out PlayerInputReader input))
            {
                Debug.LogError("[AXIOM] Missing NoiseChannel or player. Run setup steps 2 and 4 first.");
                return;
            }

            var data = EditorAssetUtils.LoadOrCreate<GadgetData>(DataPath);
            Material brass = EditorAssetUtils.LoadOrCreateLitMaterial(ResonatorPrefabBuilder.MaterialPath, UiKit.Brass);
            brass.SetFloat("_Metallic", 0.8f);
            brass.SetFloat("_Smoothness", 0.6f);
            GameObject prefab = ResonatorPrefabBuilder.Build(data, noiseChannel, brass);

            AcousticResonator[] pool = BuildPool(prefab);
            GadgetBelt belt = SetUpPlayer(player, input, data, pool);
            BuildPickups(data, brass);
            BuildHudPanel(belt, data);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Acoustic Resonator added: pool, player thrower, pickups and HUD panel.");
        }

        private static AcousticResonator[] BuildPool(GameObject prefab)
        {
            Transform pools = EditorAssetUtils.FindOrCreateRoot("Pools").transform;
            Transform poolRoot = EditorAssetUtils.FindOrCreateChild(pools, "ResonatorPool");
            for (int i = poolRoot.childCount - 1; i >= 0; i--) Object.DestroyImmediate(poolRoot.GetChild(i).gameObject);

            var pool = new AcousticResonator[PoolSize];
            for (int i = 0; i < PoolSize; i++)
            {
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, poolRoot);
                instance.name = $"Resonator_{i}";
                instance.SetActive(false); // waits here until it is thrown
                pool[i] = instance.GetComponent<AcousticResonator>();
            }
            return pool;
        }

        private static GadgetBelt SetUpPlayer(GameObject player, PlayerInputReader input, GadgetData data, AcousticResonator[] pool)
        {
            EditorAssetUtils.Wire(input, ("aim", PlayerSetupTool.ActionRef("Aim")),
                ("useGadget", PlayerSetupTool.ActionRef("UseGadget")));

            var belt = EditorAssetUtils.GetOrAdd<GadgetBelt>(player);
            var beltSo = new SerializedObject(belt);
            SerializedProperty gadgets = beltSo.FindProperty("gadgets");
            if (gadgets.arraySize < 1) gadgets.arraySize = 1; // keeps the Volta trap (step 18) in slot 2
            gadgets.GetArrayElementAtIndex(0).objectReferenceValue = data;
            beltSo.ApplyModifiedPropertiesWithoutUndo();

            Transform throwPoint = EditorAssetUtils.FindOrCreateChild(player.transform, "ThrowPoint");
            throwPoint.localPosition = new Vector3(0.3f, 1.45f, 0.35f);
            ThrowTrajectory trajectory = BuildArc(player.transform);

            var thrower = EditorAssetUtils.GetOrAdd<ResonatorThrower>(player);
            EditorAssetUtils.Wire(thrower, ("data", data), ("belt", belt), ("input", input),
                ("aimCamera", EditorAssetUtils.FindOrCreateRoot("Main Camera").transform), ("throwPoint", throwPoint),
                ("trajectory", trajectory), ("playerCollider", player.GetComponent<CharacterController>()));
            var throwerSo = new SerializedObject(thrower);
            SerializedProperty poolProperty = throwerSo.FindProperty("pool");
            poolProperty.arraySize = pool.Length;
            for (int i = 0; i < pool.Length; i++) poolProperty.GetArrayElementAtIndex(i).objectReferenceValue = pool[i];
            throwerSo.ApplyModifiedPropertiesWithoutUndo();
            return belt;
        }

        // The gold arc and a flat landing ring. World-space line, no shadows.
        private static ThrowTrajectory BuildArc(Transform player)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(ArcMaterialPath);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                material.SetColor("_BaseColor", UiKit.Gold);
                AssetDatabase.CreateAsset(material, ArcMaterialPath);
            }

            Transform arc = EditorAssetUtils.FindOrCreateChild(player, "ThrowArc");
            var line = EditorAssetUtils.GetOrAdd<LineRenderer>(arc.gameObject);
            line.useWorldSpace = true;
            line.widthMultiplier = 0.03f;
            line.numCapVertices = 2;
            line.sharedMaterial = material;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.positionCount = 0; // nothing to draw until the player aims

            Transform marker = arc.Find("LandingMarker");
            if (marker == null)
            {
                GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                disc.name = "LandingMarker";
                Object.DestroyImmediate(disc.GetComponent<Collider>());
                marker = disc.transform;
                marker.SetParent(arc, false);
            }
            marker.localScale = new Vector3(0.35f, 0.005f, 0.35f);
            marker.GetComponent<MeshRenderer>().sharedMaterial = material;
            marker.gameObject.SetActive(false);

            var trajectory = EditorAssetUtils.GetOrAdd<ThrowTrajectory>(arc.gameObject);
            EditorAssetUtils.Wire(trajectory, ("line", line), ("landingMarker", marker));
            EditorAssetUtils.SetInt(trajectory, "collisionMask",
                ~LayerMask.GetMask("Player", "Throwable", "Ignore Raycast", "UI"));
            return trajectory;
        }

        private static void BuildPickups(GadgetData data, Material material)
        {
            Transform markers = EditorAssetUtils.FindOrCreateRoot("Level").transform.Find("Zone2_Courtyard/Markers");
            Transform root = EditorAssetUtils.FindOrCreateRoot("Pickups").transform;
            for (int i = 0; i < 2; i++)
            {
                Transform spot = markers.Find($"PickupSpot_Resonator_{i}");
                string name = $"Pickup_Resonator_{i}";
                Transform old = root.Find(name);
                if (old != null) Object.DestroyImmediate(old.gameObject);

                var pickupGo = new GameObject(name) { layer = LayerMask.NameToLayer("Interactable") };
                pickupGo.transform.SetParent(root, false);
                pickupGo.transform.position = spot.position;
                var model = new GameObject("Model") { layer = pickupGo.layer };
                model.transform.SetParent(pickupGo.transform, false);
                model.transform.localPosition = new Vector3(0f, 0.5f, 0f);
                ResonatorPrefabBuilder.BuildModel(model.transform, material);

                var trigger = pickupGo.AddComponent<SphereCollider>();
                trigger.isTrigger = true;
                trigger.radius = 0.8f;
                trigger.center = new Vector3(0f, 0.6f, 0f);
                var pickup = pickupGo.AddComponent<Pickup>();
                EditorAssetUtils.Wire(pickup, ("gadget", data));
            }
        }

        private static void BuildHudPanel(GadgetBelt belt, GadgetData data)
        {
            Transform hud = EditorAssetUtils.FindOrCreateRoot("UI").transform.Find("HUD_Canvas");
            if (hud == null)
            {
                Debug.LogWarning("[AXIOM] No UI/HUD_Canvas. Run setup step 5, then this step again.");
                return;
            }
            Transform old = hud.Find("GadgetPanel");
            if (old != null) Object.DestroyImmediate(old.gameObject);

            var corner = new Vector2(1f, 0f);
            UnityEngine.UI.Image frame = UiKit.Image(hud, "GadgetPanel", UiKit.Brass);
            UiKit.Place(frame.rectTransform, corner, corner, new Vector2(-48f, 48f), new Vector2(460f, 64f));
            UnityEngine.UI.Image box = UiKit.Image(frame.transform, "Box", UiKit.Ink);
            UiKit.Stretch(box.rectTransform, 4f);

            var nameLabel = UiKit.Text(box.transform, "Name", data.displayName.ToUpperInvariant(), 22f, UiKit.Paper,
                TMPro.TextAlignmentOptions.Left, TMPro.FontStyles.Bold);
            UiKit.Stretch(nameLabel.rectTransform);
            nameLabel.rectTransform.offsetMin = new Vector2(18f, 0f);
            nameLabel.rectTransform.offsetMax = new Vector2(-130f, 0f); // leave the right side to the charges
            var chargesLabel = UiKit.Text(box.transform, "Charges", "3 / 3", 34f, UiKit.Paper,
                TMPro.TextAlignmentOptions.Right, TMPro.FontStyles.Bold);
            UiKit.Stretch(chargesLabel.rectTransform);
            chargesLabel.rectTransform.offsetMax = new Vector2(-18f, 0f);

            var view = frame.gameObject.AddComponent<GadgetChargesView>();
            EditorAssetUtils.Wire(view, ("belt", belt), ("gadget", data), ("nameLabel", nameLabel), ("chargesLabel", chargesLabel));
        }
    }
}
