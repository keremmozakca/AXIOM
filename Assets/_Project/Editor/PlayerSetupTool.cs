// Edit-mode tool that places the player, the Cinemachine 3 shoulder camera, the cursor lock and a light
// into Academy.unity, wires every serialized reference and saves the scene.
// Nothing is spawned at runtime: after running it, everything is visible in the Hierarchy.
// Safe to run more than once: objects that already exist (found by name) are reused and re-wired.
using System.Linq;
using Axiom.Core;
using Axiom.Player;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Axiom.EditorTools
{
    public static class PlayerSetupTool
    {
        private const string AcademyScenePath = "Assets/_Project/Scenes/Academy.unity";
        private const string InputActionsPath = "Assets/_Project/Data/Input/InputSystem_Actions.inputactions";
        private const string MovementSettingsPath = "Assets/_Project/Data/Player/PlayerMovementSettings.asset";
        private const string LookSettingsPath = "Assets/_Project/Data/Player/CameraLookSettings.asset";
        private const string PlayerMaterialPath = "Assets/_Project/Art/Materials/M_Placeholder_Player.mat";

        [MenuItem("AXIOM/Setup/2. Build Player and Camera (Academy)")]
        public static void Run()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene(AcademyScenePath, OpenSceneMode.Single);

            var movement = EditorAssetUtils.LoadOrCreate<PlayerMovementSettings>(MovementSettingsPath);
            var look = EditorAssetUtils.LoadOrCreate<CameraLookSettings>(LookSettingsPath);
            Material playerMaterial = EditorAssetUtils.LoadOrCreateLitMaterial(PlayerMaterialPath, new Color32(0xB0, 0x8D, 0x57, 0xFF));

            GreyboxTestAreaBuilder.Build();
            EnsureLight();
            var systems = EditorAssetUtils.FindOrCreateRoot("Systems");
            EditorAssetUtils.GetOrAdd<CursorLockController>(systems);

            Camera mainCamera = EnsureMainCamera();
            GameObject player = BuildPlayer(movement, look, playerMaterial, mainCamera.transform, out Transform cameraTarget);
            BuildFollowCamera(cameraTarget);
            // Once "8. Build Animated Characters" has set up the art, the capsule is replaced by the real body.
            if (CharacterModelKit.IsAvailable(CharacterModelKit.Player)) CharacterSetupTool.ApplyPlayerBody(player);

            Selection.activeGameObject = player;
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[AXIOM] Player and camera built in Academy.unity.");
        }

        // Entry point for: Unity -batchmode -quit -executeMethod Axiom.EditorTools.PlayerSetupTool.RunFromCommandLine
        public static void RunFromCommandLine() => Run();

        private static GameObject BuildPlayer(PlayerMovementSettings movement, CameraLookSettings look,
            Material material, Transform cameraTransform, out Transform cameraTarget)
        {
            GameObject player = EditorAssetUtils.FindOrCreateRoot("Player");
            player.tag = "Player";
            player.layer = LayerMask.NameToLayer("Player");
            // Position is left alone: the greybox tool puts the player on the level's PlayerSpawn marker.

            var controller = EditorAssetUtils.GetOrAdd<CharacterController>(player);
            controller.height = movement.standingHeight;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, movement.standingHeight * 0.5f, 0f);
            controller.skinWidth = 0.05f;
            controller.minMoveDistance = 0f;
            controller.slopeLimit = movement.slopeLimit;
            controller.stepOffset = movement.stepOffset;

            Transform body = EnsurePlaceholderBody(player.transform, material);
            cameraTarget = EditorAssetUtils.FindOrCreateChild(player.transform, "CameraTarget");
            cameraTarget.localPosition = new Vector3(0f, movement.standingCameraHeight, 0f);
            cameraTarget.localRotation = Quaternion.identity;

            var reader = EditorAssetUtils.GetOrAdd<PlayerInputReader>(player);
            var stance = EditorAssetUtils.GetOrAdd<PlayerStance>(player);
            var motor = EditorAssetUtils.GetOrAdd<PlayerMotor>(player);
            var cameraLook = EditorAssetUtils.GetOrAdd<PlayerCameraLook>(player);

            EditorAssetUtils.Wire(reader, ("move", ActionRef("Move")), ("look", ActionRef("Look")),
                ("sprint", ActionRef("Sprint")), ("jump", ActionRef("Jump")), ("crouch", ActionRef("Crouch")),
                ("aim", ActionRef("Aim")), ("useGadget", ActionRef("UseGadget")), ("interact", ActionRef("Interact")));

            int ceilingMask = ~LayerMask.GetMask("Player", "NPC", "Throwable", "Unconscious");
            EditorAssetUtils.Wire(stance, ("settings", movement), ("input", reader), ("controller", controller),
                ("cameraTarget", cameraTarget), ("placeholderBody", body));
            EditorAssetUtils.SetInt(stance, "ceilingMask", ceilingMask);

            EditorAssetUtils.Wire(motor, ("settings", movement), ("input", reader), ("stance", stance),
                ("controller", controller), ("cameraTransform", cameraTransform));
            EditorAssetUtils.Wire(cameraLook, ("settings", look), ("input", reader), ("cameraTarget", cameraTarget));
            return player;
        }

        // A capsule mesh with no collider: the CharacterController is the only collider of the player.
        private static Transform EnsurePlaceholderBody(Transform player, Material material)
        {
            Transform existing = player.Find("PlaceholderBody");
            if (existing != null) return existing;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "PlaceholderBody";
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.layer = LayerMask.NameToLayer("Player");
            body.transform.SetParent(player, false);
            body.transform.localPosition = new Vector3(0f, 0.9f, 0f);
            body.transform.localScale = new Vector3(0.6f, 0.9f, 0.6f);
            body.GetComponent<MeshRenderer>().sharedMaterial = material;

            // A small "visor" so the facing direction is readable before the real character model exists.
            GameObject visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "FacingMarker";
            Object.DestroyImmediate(visor.GetComponent<Collider>());
            visor.layer = body.layer;
            visor.transform.SetParent(body.transform, false);
            visor.transform.localPosition = new Vector3(0f, 0.6f, 0.45f);
            visor.transform.localScale = new Vector3(0.7f, 0.15f, 0.2f);
            return body.transform;
        }

        private static Camera EnsureMainCamera()
        {
            GameObject cameraGo = EditorAssetUtils.FindOrCreateRoot("Main Camera");
            cameraGo.tag = "MainCamera";
            var camera = EditorAssetUtils.GetOrAdd<Camera>(cameraGo);
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 300f;
            EditorAssetUtils.GetOrAdd<AudioListener>(cameraGo);
            EditorAssetUtils.GetOrAdd<CinemachineBrain>(cameraGo);
            cameraGo.transform.SetPositionAndRotation(new Vector3(0.6f, 1.9f, -3.2f), Quaternion.identity);
            return camera;
        }

        // Over-the-shoulder camera. Third Person Follow copies CameraTarget's rotation (set by PlayerCameraLook)
        // and its built-in obstacle avoidance pulls the camera in front of walls instead of clipping through them.
        private static void BuildFollowCamera(Transform cameraTarget)
        {
            GameObject cmGo = EditorAssetUtils.FindOrCreateRoot("PlayerFollowCamera");
            var cmCamera = EditorAssetUtils.GetOrAdd<CinemachineCamera>(cmGo);
            cmCamera.Follow = cameraTarget;
            LensSettings lens = cmCamera.Lens;
            lens.FieldOfView = 55f;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 300f;
            cmCamera.Lens = lens;

            var follow = EditorAssetUtils.GetOrAdd<CinemachineThirdPersonFollow>(cmGo);
            follow.ShoulderOffset = new Vector3(0.55f, 0.1f, 0f);
            follow.VerticalArmLength = 0.25f;
            follow.CameraSide = 1f; // right shoulder
            follow.CameraDistance = 3.2f;
            follow.Damping = new Vector3(0.1f, 0.3f, 0.3f);

            var avoid = follow.AvoidObstacles;
            avoid.Enabled = true;
            avoid.CollisionFilter = LayerMask.GetMask("Default", "Environment");
            avoid.IgnoreTag = "Player";
            avoid.CameraRadius = 0.2f;
            avoid.DampingIntoCollision = 0f;
            avoid.DampingFromCollision = 0.4f;
            follow.AvoidObstacles = avoid;

            EditorUtility.SetDirty(cmCamera);
            EditorUtility.SetDirty(follow);
        }

        private static void EnsureLight()
        {
            GameObject lightGo = EditorAssetUtils.FindOrCreateRoot("Directional Light");
            var light = EditorAssetUtils.GetOrAdd<Light>(lightGo);
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        // The importer stores one InputActionReference sub-asset per action inside the .inputactions file.
        public static InputActionReference ActionRef(string actionName)
        {
            InputActionReference reference = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath)
                .OfType<InputActionReference>()
                .FirstOrDefault(r => r.action != null && r.action.name == actionName && r.action.actionMap.name == "Player");
            if (reference == null) Debug.LogError($"[AXIOM] Input action Player/{actionName} not found in {InputActionsPath}.");
            return reference;
        }
    }
}
