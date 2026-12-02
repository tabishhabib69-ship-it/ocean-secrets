using UnityEngine;
using UnityEngine.InputSystem;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Reads the "Gameplay" and "System" action maps (New Input System only) and exposes simple properties.
    /// Each reader owns a private runtime copy of the asset (built from JSON), enables it in OnEnable,
    /// disables it in OnDisable and destroys it in OnDestroy, so no state is shared between players or Play sessions.
    /// "Gameplay" (movement, camera, interact, map, flashlight) can be switched off for pause/modal UI via SetGameplayEnabled;
    /// "System" (Pause = Esc) always stays enabled so the game can always be resumed.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class PlayerInputReader : MonoBehaviour
    {
        public InputActionAsset actions;

        InputActionAsset runtimeActions;
        InputActionMap map, systemMap;
        InputAction move, look, sprint, interact, ascend, descend, release, toggleMovement, mapAction, flashlight, pause;
        bool gameplayWanted = true;

        void Awake() { Bind(); }

        void OnEnable()
        {
            Bind();
            if (gameplayWanted) map?.Enable();
            systemMap?.Enable();
        }

        void OnDisable() { map?.Disable(); systemMap?.Disable(); }

        /// <summary>Times a map had to be re-enabled after the Input System reset/disabled it behind our back.</summary>
        public int ReEnableCount { get; private set; }

        /// <summary>Gameplay input on/off (pause, terminals, map screen). Intentional - the self-heal respects it.</summary>
        public void SetGameplayEnabled(bool on)
        {
            gameplayWanted = on;
            if (map == null) return;
            if (on) map.Enable(); else map.Disable();
        }
        public bool GameplayEnabled => gameplayWanted && map != null && map.enabled;

        // Self-heal: the Input System disables and re-resolves ALL action maps when global input settings change or devices are reset
        // (observed in the Editor). A disabled map would silently freeze the player, so re-enable it as soon as that happens.
        void Update()
        {
            if (map != null && gameplayWanted && !map.enabled)
            {
                map.Enable();
                if (ReEnableCount++ == 0) Debug.LogWarning("PlayerInputReader: action map was disabled externally (Input System reset) - re-enabled.", this);
            }
            if (systemMap != null && !systemMap.enabled) systemMap.Enable();
        }

        void OnDestroy()
        {
            map?.Disable(); systemMap?.Disable();
            map = systemMap = null;
            move = look = sprint = interact = ascend = descend = release = toggleMovement = mapAction = flashlight = pause = null;
            if (runtimeActions != null) { runtimeActions.Disable(); Destroy(runtimeActions); runtimeActions = null; }
        }

        void Bind()
        {
            if (map != null) return;
            if (actions == null) { Debug.LogError("PlayerInputReader: 'actions' (OceanSecrets_Gameplay.inputactions) is not assigned.", this); return; }
            // private runtime copy: independent of the shared asset's enabled/disposed state
            runtimeActions = InputActionAsset.FromJson(actions.ToJson());
            runtimeActions.name = actions.name + " (runtime)";
            map = runtimeActions.FindActionMap("Gameplay", true);
            move = map.FindAction("Move", true);
            look = map.FindAction("Look", true);
            sprint = map.FindAction("Sprint", true);
            interact = map.FindAction("Interact", true);
            ascend = map.FindAction("Ascend", true);
            descend = map.FindAction("Descend", true);
            release = map.FindAction("ReleaseCursor", true);
            toggleMovement = map.FindAction("ToggleMovement", false);   // G key: Walk / Swim (diver only)
            mapAction = map.FindAction("Map", false);                   // M key: full map (legacy location)
            flashlight = map.FindAction("Flashlight", false);           // F key: flashlight (Stage C)
            systemMap = runtimeActions.FindActionMap("System", false);
            pause = systemMap != null ? systemMap.FindAction("Pause", false) : null;   // Esc
            if (mapAction == null && systemMap != null) mapAction = systemMap.FindAction("Map", false);   // M lives in System so it can also close the map modal
        }

        public bool IsReady => map != null;
        public bool MapEnabled => map != null && map.enabled;
        public bool SystemMapEnabled => systemMap != null && systemMap.enabled;
        public bool HasPauseAction => pause != null;
        public bool HasMapAction => mapAction != null;
        public bool HasFlashlightAction => flashlight != null;
        public string DebugState => map == null ? "no map" : ("mapEnabled=" + map.enabled + " moveEnabled=" + move.enabled + " moveControls=" + move.controls.Count + " active=" + (move.activeControl != null ? move.activeControl.path : "none") + " bindings=" + move.bindings.Count);

        // Dev/test hook: lets automated tests drive the controller without a physical device.
        [HideInInspector] public bool testOverride;
        [HideInInspector] public Vector2 testMove;
        [HideInInspector] public bool testSprint, testAscend, testDescend;
        bool testInteract;
        int testInteractFrame;
        bool testToggle;
        int testToggleFrame;
        int testPauseFrame = -1, testMapFrame = -1, testFlashFrame = -1;
        public void TestPressInteract() { testInteract = true; testInteractFrame = Time.frameCount; }
        public void TestPressToggle() { testToggle = true; testToggleFrame = Time.frameCount; }
        /// <summary>Test hooks for system/UI keys: the press is reported during the next frame only.</summary>
        public void TestPressPause() { testPauseFrame = Time.frameCount + 1; }
        public void TestPressMap() { testMapFrame = Time.frameCount + 1; }
        public void TestPressFlashlight() { testFlashFrame = Time.frameCount + 1; }
        void LateUpdate()
        {
            if (testInteract && Time.frameCount > testInteractFrame) testInteract = false;
            if (testToggle && Time.frameCount > testToggleFrame) testToggle = false;
        }
        public bool ToggleMovementPressed => (testToggle && Time.frameCount > testToggleFrame) || (toggleMovement != null && toggleMovement.WasPressedThisFrame());

        public Vector2 Move => testOverride ? testMove : (move != null ? Vector2.ClampMagnitude(move.ReadValue<Vector2>(), 1f) : Vector2.zero);
        public bool Sprint => testOverride ? testSprint : (sprint != null && sprint.IsPressed());
        public bool Ascend => testOverride ? testAscend : (ascend != null && ascend.IsPressed());
        public bool Descend => testOverride ? testDescend : (descend != null && descend.IsPressed());
        public bool InteractPressed => (testInteract && Time.frameCount > testInteractFrame) || (interact != null && interact.WasPressedThisFrame());
        public bool ReleaseCursorPressed => release != null && release.WasPressedThisFrame();
        public bool PausePressed => Time.frameCount == testPauseFrame || (pause != null && pause.WasPressedThisFrame());
        public bool MapPressed => Time.frameCount == testMapFrame || (mapAction != null && mapAction.WasPressedThisFrame());
        public bool FlashlightPressed => Time.frameCount == testFlashFrame || (flashlight != null && flashlight.WasPressedThisFrame());

        /// <summary>Look delta in "mouse pixels" (gamepad stick is converted to a comparable value).</summary>
        public Vector2 Look
        {
            get
            {
                if (look == null) return Vector2.zero;
                var v = look.ReadValue<Vector2>();
                if (look.activeControl != null && look.activeControl.device is Gamepad) v *= 600f * Time.deltaTime;
                return v;
            }
        }
    }
}
