#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// DEV ONLY. Phase 1 regression tests. Started by Temp/ocean_playtest.flag containing:
    ///   "lifecycle"      - short test of input lifecycle/static state using REAL InputAction pipeline (virtual keyboard + mouse devices)
    ///   "phase1"         - full regression, all key/mouse input injected through virtual devices (InputActions)
    ///   "phase1hook"     - same regression but movement/keys through PlayerInputReader test hooks
    /// Results: Screenshots/Phase1/*.txt (PASS / FAIL / NOT TESTED lines).
    /// </summary>
    public class Phase1Tests : MonoBehaviour
    {
        const string Flag = "Temp/ocean_playtest.flag";
        const string Dir = "Screenshots/Phase1";
        readonly StringBuilder log = new StringBuilder();
        int fails, passes, errors;
        bool useDevice = true;
        Keyboard kb; Mouse mouse;
        PlayerController p; CharacterController cc; PlayerInputReader reader; ThirdPersonCamera cam; AirlockController ac; GameplayHUD hud; PlayerInteractor interactor;
        AirlockDoor inner, outer;
        // per-frame collectors (real input pipeline)
        int interactFrames, toggleFrames, escFrames; float maxLookX; Vector2 lastMove; bool lastSprint, lastAsc, lastDesc;
        int violations, trapped; bool run = true;
        int messageCount;

        static void RestoreSettings() { }   // input settings are NOT modified (doing so makes the Input System disable all action maps)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!File.Exists(Flag)) return;
            string mode = File.ReadAllText(Flag).Trim();
            if (mode == "lifecycle" || mode.StartsWith("phase1")) new GameObject("Phase1Tests").AddComponent<Phase1Tests>().mode = mode;
        }

        string mode;
        void OnEnable() { Application.logMessageReceived += OnLog; GameplayEvents.Message += OnMsg; }
        void OnDisable() { Application.logMessageReceived -= OnLog; GameplayEvents.Message -= OnMsg; }
        void OnMsg(string s) { messageCount++; }
        void OnLog(string c, string s, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; log.AppendLine("  CONSOLE " + t + ": " + c); } }

        void R(string id, bool ok, string desc) { if (ok) passes++; else fails++; log.AppendLine((ok ? "PASS " : "FAIL ") + id + " - " + desc); }
        void NT(string id, string why) { log.AppendLine("NOT TESTED " + id + " - " + why); }
        void Say(string s) { log.AppendLine("  " + s); }

        void Update()
        {
            if (reader == null) return;
            if (reader.InteractPressed) interactFrames++;
            if (reader.ToggleMovementPressed) toggleFrames++;
            if (reader.ReleaseCursorPressed) escFrames++;
            maxLookX = Mathf.Max(maxLookX, Mathf.Abs(reader.Look.x));
            lastMove = reader.Move; lastSprint = reader.Sprint; lastAsc = reader.Ascend; lastDesc = reader.Descend;
        }

        // ------------------------------------------------------------------ input helpers
        void Keys(params Key[] keys)
        {
            InputSystem.QueueStateEvent(kb, new KeyboardState(keys));
            if (useDevice) { reader.testOverride = false; return; }
            reader.testOverride = true; reader.testSprint = reader.testAscend = reader.testDescend = false;
            bool w = false, s = false;
            foreach (var k in keys)
            {
                if (k == Key.W) w = true; else if (k == Key.S) s = true;
                else if (k == Key.LeftShift) reader.testSprint = true; else if (k == Key.Space) reader.testAscend = true;
                else if (k == Key.LeftCtrl) reader.testDescend = true; else if (k == Key.E) reader.TestPressInteract(); else if (k == Key.G) reader.TestPressToggle();
            }
            reader.testMove = new Vector2(0f, (w ? 1f : 0f) - (s ? 1f : 0f));
        }
        IEnumerator Press(Key k) { Keys(k); yield return new WaitForSecondsRealtime(0.18f); Keys(); yield return new WaitForSecondsRealtime(0.3f); }
        IEnumerator HoldFor(float s, params Key[] keys) { Keys(keys); yield return new WaitForSecondsRealtime(s); Keys(); yield return new WaitForSecondsRealtime(0.2f); }
        IEnumerator Until(Func<bool> cond, float timeout) { float t = 0f; while (!cond() && t < timeout) { t += Time.unscaledDeltaTime; yield return null; } }
        void Tp(Vector3 v) { cc.enabled = false; p.transform.position = v; cc.enabled = true; }
        string St() => p.Mode + "/" + p.Movement + "/" + p.Environment + " air=" + ac.State + " pos=" + p.transform.position.ToString("F1");
        float Lowest(GameObject vis) { float m = 999f; foreach (var r in vis.GetComponentsInChildren<Renderer>()) m = Mathf.Min(m, r.bounds.min.y); return m; }
        static float GroundAt(Vector3 pos, Transform ignore)
        {
            float best = float.NegativeInfinity;
            foreach (var h in Physics.RaycastAll(new Vector3(pos.x, 60f, pos.z), Vector3.down, 120f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.collider.transform.IsChildOf(ignore) && h.point.y > best && h.point.y < pos.y + 1f) best = h.point.y;
            return best;
        }
        Vector3 Origin() => p.transform.position + Vector3.up * interactor.heightOffset;
        // Stage B1 split: original safety coverage is asserted on the baseline set; mission interactables are counted separately.
        static int BaselineInteractables() { int n = 0; foreach (var i in Interactable.Active) if (i is AirlockPanel || i is AirlockSuitStation || i is ConsoleInteractable) n++; return n; }
        static int MissionInteractables() { int n = 0; foreach (var i in Interactable.Active) if (i is ResearchTerminal || i is ResearchAnalyzer || i is CollectiblePickup || i is OxygenRefill || i is DiagnosticTerminal || i is FlashlightPickup || i is GeneratorRepair) n++; return n; }

        bool Setup()
        {
            p = FindFirstObjectByType<PlayerController>(); if (p == null) { log.AppendLine("FAIL setup - no PlayerController"); return false; }
            cc = p.GetComponent<CharacterController>(); reader = p.GetComponent<PlayerInputReader>(); interactor = p.GetComponent<PlayerInteractor>();
            cam = FindFirstObjectByType<ThirdPersonCamera>(); ac = FindFirstObjectByType<AirlockController>(); hud = FindFirstObjectByType<GameplayHUD>();
            inner = ac.inner; outer = ac.outer;
            foreach (var d in new List<InputDevice>(InputSystem.devices)) if (d.name.StartsWith("P1") || d.name.StartsWith("Playtest")) InputSystem.RemoveDevice(d);
            // Virtual devices flagged runInBackground so the Editor keeps delivering their events while the Unity window is not the active OS window
            InputSystem.RegisterLayout("{\"name\":\"P1BgKeyboard\",\"extend\":\"Keyboard\",\"runInBackground\":\"enabled\"}");
            InputSystem.RegisterLayout("{\"name\":\"P1BgMouse\",\"extend\":\"Mouse\",\"runInBackground\":\"enabled\"}");
            kb = (Keyboard)InputSystem.AddDevice("P1BgKeyboard"); mouse = (Mouse)InputSystem.AddDevice("P1BgMouse");
            return true;
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            yield return new WaitForSecondsRealtime(1.5f);
            if (!Setup()) { Finish("phase1_setup_failed"); yield break; }
            Directory.CreateDirectory(Dir);
            string tag = mode;
            int runNo = 1; string cf = "Temp/p1_run_" + mode + ".txt";
            if (File.Exists(cf)) int.TryParse(File.ReadAllText(cf), out runNo);
            File.WriteAllText(cf, (runNo + 1).ToString());
            log.AppendLine("inputSettings bg=" + InputSystem.settings.backgroundBehavior + " editorBehavior=" + InputSystem.settings.editorInputBehaviorInPlayMode + " focused=" + Application.isFocused);
            log.AppendLine("MODE " + mode + " run#" + runNo + "  domainReloadWasDisabled=" + UnityEditor.EditorSettings.enterPlayModeOptionsEnabled + " options=" + UnityEditor.EditorSettings.enterPlayModeOptions);
            if (mode == "lifecycle") { yield return Lifecycle(); Finish("lifecycle_run" + runNo); yield break; }
            useDevice = mode != "phase1hook";
            log.AppendLine("INPUT METHOD: " + (useDevice ? "virtual Keyboard/Mouse devices -> InputActions (real pipeline)" : "PlayerInputReader test hooks (NOT device input)"));
            StartCoroutine(Monitor());
            yield return Regression();
            run = false;
            Finish("regression_" + mode + "_run" + runNo);
        }

        void Finish(string name)
        {
            log.AppendLine("SUMMARY passes=" + passes + " fails=" + fails + " consoleErrors=" + errors + " doorsBothOpenFrames=" + violations + " playerInsideClosedDoorFrames=" + trapped + " staticInteractables=" + Interactable.Active.Count + " messageSubscribers=" + GameplayEvents.MessageSubscriberCount);
            Directory.CreateDirectory(Dir);
            File.WriteAllText(Dir + "/" + name + ".txt", log.ToString());
            RestoreSettings();
            File.Delete(Flag);
            UnityEditor.EditorApplication.ExitPlaymode();
        }

        IEnumerator Monitor()
        {
            while (run)
            {
                if (inner.State != AirlockDoor.DoorState.Closed && outer.State != AirlockDoor.DoorState.Closed) violations++;
                foreach (var d in new[] { inner, outer })
                    if (d.IsClosed && d.GetComponent<Collider>().bounds.Contains(p.transform.position + Vector3.up)) trapped++;
                yield return null;
            }
        }

        // ================================================================== LIFECYCLE (real InputAction pipeline)
        IEnumerator Lifecycle()
        {
            useDevice = true;
            int count = Interactable.Active.Count; var set = new HashSet<Interactable>(Interactable.Active);
            int baseCount = BaselineInteractables(), missionCount = MissionInteractables();
            R("L1 Interactable.Active: exactly the 7 baseline airlock/console interactables + 15 mission interactables (B1 terminal, analyzer, 5 samples; B2 6 oxygen refills; C diagnostics, flashlight; D 3 repair parts, generator), no duplicates", baseCount == 7 && missionCount == 19 && count == 26 && set.Count == count, "baseline=" + baseCount + " mission=" + missionCount + " total=" + count + " distinct=" + set.Count);
            R("L2 WaterEnvironment.Chamber == scene AirlockController", WaterEnvironment.Chamber == ac, "chamber=" + (WaterEnvironment.Chamber != null));
            R("L3 GameplayEvents has exactly one subscriber besides this test (HUD)", GameplayEvents.MessageSubscriberCount == 2, "subscribers=" + GameplayEvents.MessageSubscriberCount + " (HUD + this test)");
            R("L4 EnvironmentZone.Evaluate works (hub dry / open ocean wet)", OceanSecrets.Environment.EnvironmentZone.Evaluate(new Vector3(0, 1, -7.5f), 30f) == OceanSecrets.Environment.EnvironmentState.DryInterior && OceanSecrets.Environment.EnvironmentZone.Evaluate(new Vector3(0, 5, -40f), 30f) == OceanSecrets.Environment.EnvironmentState.Underwater, "zones registered");
            R("L5 Input map enabled with bindings (self-heal re-enables: " + reader.ReEnableCount + "x)", reader.MapEnabled && reader.DebugState.Contains("bindings=11"), reader.DebugState);
            R("L6 Reader uses a runtime clone (asset instance differs)", reader.IsReady, "ready=" + reader.IsReady);

            // --- real device -> InputAction checks (no test override) ---
            reader.testOverride = false;
            Keys(Key.W); yield return new WaitForSecondsRealtime(0.25f); R("I1 W -> Move.y=+1", lastMove.y > 0.99f, lastMove.ToString()); Keys();
            Keys(Key.S); yield return new WaitForSecondsRealtime(0.25f); R("I2 S -> Move.y=-1", lastMove.y < -0.99f, lastMove.ToString()); Keys();
            Keys(Key.A); yield return new WaitForSecondsRealtime(0.25f); R("I3 A -> Move.x=-1", lastMove.x < -0.99f, lastMove.ToString()); Keys();
            Keys(Key.D); yield return new WaitForSecondsRealtime(0.25f); R("I4 D -> Move.x=+1", lastMove.x > 0.99f, lastMove.ToString()); Keys();
            Keys(Key.UpArrow); yield return new WaitForSecondsRealtime(0.25f); R("I5 Up Arrow -> Move.y=+1", lastMove.y > 0.99f, lastMove.ToString()); Keys();
            Keys(Key.LeftArrow); yield return new WaitForSecondsRealtime(0.25f); R("I6 Left Arrow -> Move.x=-1", lastMove.x < -0.99f, lastMove.ToString()); Keys();
            Keys(Key.LeftShift); yield return new WaitForSecondsRealtime(0.25f); R("I7 Left Shift -> Sprint", lastSprint, "sprint=" + lastSprint); Keys();
            Keys(Key.Space); yield return new WaitForSecondsRealtime(0.25f); R("I8 Space -> Ascend", lastAsc, "ascend=" + lastAsc); Keys();
            Keys(Key.LeftCtrl); yield return new WaitForSecondsRealtime(0.25f); R("I9 Left Ctrl -> Descend", lastDesc, "descend=" + lastDesc); Keys();
            interactFrames = 0; Keys(Key.E); yield return new WaitForSecondsRealtime(0.3f); Keys(); yield return new WaitForSecondsRealtime(0.2f); R("I10 E -> exactly ONE InteractPressed frame per press", interactFrames == 1, "frames=" + interactFrames);
            toggleFrames = 0; Keys(Key.G); yield return new WaitForSecondsRealtime(0.3f); Keys(); yield return new WaitForSecondsRealtime(0.2f); R("I11 G -> exactly ONE ToggleMovementPressed frame per press", toggleFrames == 1, "frames=" + toggleFrames);
            escFrames = 0; Keys(Key.Escape); yield return new WaitForSecondsRealtime(0.3f); Keys(); yield return new WaitForSecondsRealtime(0.2f); R("I12 Esc -> ReleaseCursor pressed once", escFrames == 1, "frames=" + escFrames);
            // cursor lock / re-lock
            R("I13 Esc released the cursor", !cam.CursorLocked, "lockState=" + Cursor.lockState);
            InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left, true)); yield return new WaitForSecondsRealtime(0.15f);
            InputSystem.QueueStateEvent(mouse, new MouseState()); yield return new WaitForSecondsRealtime(0.25f);
            R("I14 Left mouse click re-locked the cursor", cam.CursorLocked, "lockState=" + Cursor.lockState);
            // mouse look through the action (delta)
            float yaw0 = cam.Yaw; maxLookX = 0f;
            for (int i = 0; i < 6; i++) { InputSystem.QueueStateEvent(mouse, new MouseState { delta = new Vector2(40f, 0f) }); yield return null; yield return null; }
            InputSystem.QueueStateEvent(mouse, new MouseState()); yield return new WaitForSecondsRealtime(0.2f);
            R("I15 Mouse delta -> Look action -> camera yaw changes", Mathf.Abs(Mathf.DeltaAngle(yaw0, cam.Yaw)) > 5f, "yaw " + yaw0.ToString("F1") + " -> " + cam.Yaw.ToString("F1") + " maxLookX=" + maxLookX.ToString("F1"));
            // device keys actually move the player
            Tp(new Vector3(0f, 0.57f, -7.2f)); cam.Yaw = 180f; yield return new WaitForSecondsRealtime(0.4f);
            Vector3 s0 = p.transform.position; yield return HoldFor(1.0f, Key.W);
            R("I16 Held W (device) moves the Scientist ~1.3 m/s", (p.transform.position - s0).magnitude > 0.9f && p.Environment == PlayerEnvironment.DryStation, "moved=" + (p.transform.position - s0).magnitude.ToString("F2"));
            // one E press = one message / one state change (no duplicate events)
            Tp(new Vector3(1.6f, 0.57f, -8.5f)); yield return new WaitForSecondsRealtime(0.5f);
            R("I17 Hub inner-door panel prompt shown", interactor.CurrentPrompt == "Press E - open inner door", "prompt='" + interactor.CurrentPrompt + "'");
            messageCount = 0; yield return Press(Key.E); yield return new WaitForSecondsRealtime(0.4f);
            R("I18 One E press -> exactly one HUD message and door opening", messageCount == 1 && ac.State == AirlockState.InnerDoorOpen, "messages=" + messageCount + " state=" + ac.State);
            yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
            messageCount = 0; yield return Press(Key.E); yield return Until(() => ac.State == AirlockState.DryReady, 4f);
            R("I19 Second E press closes the door -> DryReady, one message", messageCount == 1 && ac.State == AirlockState.DryReady, "messages=" + messageCount + " state=" + ac.State);
            log.AppendLine("  deviceInputPipeline: Keyboard keys W,A,S,D,arrows,Shift,Space,Ctrl,E,G,Esc and Mouse delta/click injected through virtual devices");
        }

        // ================================================================== FULL REGRESSION
        IEnumerator Regression()
        {
            var labVis = p.transform.Find("Visual_Lab"); var divVis = p.transform.Find("Visual_Diver");
            Animator LabAn() => labVis.GetComponent<Animator>(); Animator DivAn() => divVis.GetComponent<Animator>();
            string Dom(Animator a) { string best = ""; float bw = 0; foreach (var ci in a.GetCurrentAnimatorClipInfo(0)) if (ci.weight > bw) { bw = ci.weight; best = ci.clip.name; } return best + "(" + bw.ToString("F2") + ")"; }

            // ---------- A. PLAYER ----------
            log.AppendLine("== A. PLAYER");
            var gmSpawn = GameManager.Instance != null ? GameManager.Instance.playerSpawn : null;
            bool atSpawn = gmSpawn != null ? Vector3.Distance(new Vector3(p.transform.position.x, 0f, p.transform.position.z), new Vector3(gmSpawn.position.x, 0f, gmSpawn.position.z)) < 0.6f : Mathf.Abs(p.transform.position.z + 7.5f) < 0.6f;
            R("A1 Scientist spawns in the station (Stage B1: laboratory spawn marker)", p.Mode == PlayerMode.Lab && p.Movement == MovementMode.Walking && p.Environment == PlayerEnvironment.DryStation && atSpawn, St() + " spawn=" + (gmSpawn != null ? gmSpawn.name : "none"));
            Tp(new Vector3(0f, 0.57f, -7.5f)); yield return new WaitForSecondsRealtime(0.5f);   // original hub test start position for the remaining checks
            R("A2 Idle animation at rest", Dom(LabAn()).StartsWith("Scientist_Idle"), Dom(LabAn()));
            R("A3 Visual root unrotated relative to player", Quaternion.Angle(labVis.transform.localRotation, Quaternion.identity) < 0.5f, "localRot=" + labVis.transform.localEulerAngles);
            cam.Yaw = 180f; yield return new WaitForSecondsRealtime(0.4f);
            Vector3 a0 = p.transform.position; var speedSamples = new List<float>();
            Keys(Key.W); for (int i = 0; i < 50; i++) { yield return null; speedSamples.Add(LabAn().GetFloat("Speed")); } float walkAnim = LabAn().GetFloat("Speed"); string walkClip = Dom(LabAn()); float walkSpd = new Vector2(p.Velocity.x, p.Velocity.z).magnitude;
            R("A4 Walking: speed 1.3 m/s, grounded, Walk clip dominant", Mathf.Abs(walkSpd - 1.3f) < 0.15f && p.IsGrounded && walkClip.StartsWith("Scientist_Walk"), "speed=" + walkSpd.ToString("F2") + " clip=" + walkClip + " animParam=" + walkAnim.ToString("F2"));
            float maxJump = 0; for (int i = 1; i < speedSamples.Count; i++) maxJump = Mathf.Max(maxJump, Mathf.Abs(speedSamples[i] - speedSamples[i - 1]));
            R("A5 Idle->Walk blends smoothly (max per-frame animator Speed change < 0.12)", maxJump < 0.12f, "maxStep=" + maxJump.ToString("F3"));
            R("A6 Character faces the movement direction (-Z)", Vector3.Dot(p.transform.forward, Vector3.back) > 0.9f, "forward=" + p.transform.forward.ToString("F2"));
            R("A7 No floor clipping while walking (lowest renderer >= floor-0.08)", Lowest(labVis.gameObject) > 0.52f - 0.08f, "lowest=" + Lowest(labVis.gameObject).ToString("F2"));
            R("A8 Camera follows (distance 1.0-4.6 m, behind the player)", Vector3.Distance(Camera.main.transform.position, p.transform.position + Vector3.up * 1.65f) < 4.6f && Vector3.Dot(Camera.main.transform.position - p.transform.position, Vector3.back) < 0.2f, "dist=" + Vector3.Distance(Camera.main.transform.position, p.transform.position).ToString("F2") + " camPos=" + Camera.main.transform.position.ToString("F1"));
            Keys(Key.W, Key.LeftShift); yield return new WaitForSecondsRealtime(0.5f);
            float runSpd = new Vector2(p.Velocity.x, p.Velocity.z).magnitude; string runClip = Dom(LabAn()); yield return null;
            R("A9 Running: 3.4 m/s, Run clip dominant, animator Speed ~1", Mathf.Abs(runSpd - 3.4f) < 0.2f && LabAn().GetFloat("Speed") > 0.85f && runClip.StartsWith("Scientist_Run"), "speed=" + runSpd.ToString("F2") + " clip=" + runClip + " anim=" + LabAn().GetFloat("Speed").ToString("F2"));
            Keys(); yield return new WaitForSecondsRealtime(1.0f);
            R("A10 Stops and returns to Idle", new Vector2(p.Velocity.x, p.Velocity.z).magnitude < 0.05f && Dom(LabAn()).StartsWith("Scientist_Idle"), Dom(LabAn()));
            R("A11 Closed inner door blocks the Scientist", p.transform.position.z > -9.45f && inner.IsClosed, St());
            R("A12 Station gate closed (outer door closed, state DryReady)", outer.IsClosed && ac.State == AirlockState.DryReady, ac.Describe());
            R("A13 HUD text matches state", hud.modeText.text.Contains("SCIENTIST") && hud.modeText.text.Contains("WALK") && hud.envText.text.Contains("Dry Station") && hud.airlockText.text.Contains("DryReady"), hud.modeText.text + " | " + hud.envText.text + " | " + hud.airlockText.text);
            // camera vs walls
            log.AppendLine("== G. CAMERA");
            foreach (float yaw in new[] { 0f, 90f, 180f, 270f })
            {
                Tp(new Vector3(0f, 0.57f, -8.3f)); cam.Yaw = yaw; yield return new WaitForSecondsRealtime(0.9f);
                var cp = Camera.main.transform.position;
                bool inside = Physics.CheckSphere(cp, 0.2f, ~0, QueryTriggerInteraction.Ignore);
                // no wall/collider between the player's head and the camera (the hub is open towards the control room, so no fixed z-range)
                bool sameSide = !Physics.Linecast(p.transform.position + Vector3.up * 1.4f, cp, out var wallHit, ~0, QueryTriggerInteraction.Ignore) || wallHit.collider.transform.IsChildOf(p.transform);
                R("G1 Camera inside narrow hub corridor stays out of walls (yaw " + yaw + ")", !inside && sameSide, "cam=" + cp.ToString("F2") + " dist=" + cam.CurrentDistance.ToString("F2"));
            }
            // mouse rotation changes the movement heading
            if (useDevice) { Tp(new Vector3(0f, 0.57f, -7.4f)); cam.Yaw = 0f; yield return new WaitForSecondsRealtime(0.3f); }

            // ---------- E. INTERACTION ELIGIBILITY MATRIX (no interaction through walls) ----------
            log.AppendLine("== E. INTERACTIONS");
            var panels = new Dictionary<string, Interactable>();
            foreach (var i in Interactable.Active) panels[i.name] = i;
            (string name, Vector3 pos, string[] eligible)[] cases =
            {
                ("hub next to inner door",        new Vector3(1.6f, .57f, -8.5f),  new[]{"Panel_InnerDoor_Hub"}),
                ("chamber next to inner door",    new Vector3(2.4f, .57f, -10.8f), new[]{"Panel_InnerDoor_Chamber"}),
                ("chamber at suit panel",         new Vector3(-2.5f, .57f, -12f),  new[]{"AirlockSuitStation"}),
                ("chamber at flood panel",        new Vector3(3.0f, .57f, -13f),   new[]{"Panel_FloodDrain"}),
                ("chamber next to outer gate",    new Vector3(2.4f, .57f, -16.3f), new[]{"Panel_OuterGate_Chamber"}),
                ("ocean side of the gate",        new Vector3(2.4f, .57f, -18.7f), new[]{"Panel_OuterGate_Ocean"}),
                ("DivePrep room (suit panel behind wall)", new Vector3(-5.2f, .57f, -12f), new string[0]),
                ("Electrical room (flood panel behind wall)", new Vector3(4.9f, .57f, -13f), new string[0]),
                ("hub, far side of inner door wall from chamber panel", new Vector3(2.4f, .57f, -8.4f), new[]{"Panel_InnerDoor_Hub"}),
                ("control room console",          new Vector3(0f, .57f, 0.6f),     new[]{"TestInteraction_MainConsole"}),
            };
            foreach (var c in cases)
            {
                Tp(c.pos); yield return new WaitForSecondsRealtime(0.5f);
                var origin = Origin(); var got = new List<string>();
                foreach (var kv in panels) if (kv.Value.IsEligible(p, origin)) got.Add(kv.Key);
                bool ok = got.Count == c.eligible.Length; foreach (var e in c.eligible) if (!got.Contains(e)) ok = false;
                string prompt = interactor.CurrentPrompt;
                R("E1 eligibility at " + c.name, ok, "eligible=[" + string.Join(",", got.ToArray()) + "] expected=[" + string.Join(",", c.eligible) + "] prompt='" + prompt + "'");
                if (c.eligible.Length == 0) R("E2 no prompt shown at " + c.name, string.IsNullOrEmpty(prompt), "prompt='" + prompt + "'");
            }
            // behind-the-wall presses must do nothing
            Tp(new Vector3(-5.2f, .57f, -12f)); yield return new WaitForSecondsRealtime(0.4f); yield return Press(Key.E);
            R("E3 pressing E from DivePrep does NOT change the suit", p.Mode == PlayerMode.Lab, St());
            Tp(new Vector3(4.9f, .57f, -13f)); yield return new WaitForSecondsRealtime(0.4f); yield return Press(Key.E);
            R("E4 pressing E from the Electrical room does NOT start flooding", ac.State == AirlockState.DryReady && ac.Fill < 0.001f, ac.Describe());
            Tp(new Vector3(0f, .57f, 0.6f)); yield return new WaitForSecondsRealtime(0.4f); messageCount = 0; yield return Press(Key.E);
            R("E5 Console E interaction still works", messageCount >= 1 && ac != null, "messages=" + messageCount);
            yield return Press(Key.E);

            // ---------- D. DOOR SAFETY ----------
            log.AppendLine("== D. DOOR SAFETY");
            Tp(new Vector3(0.8f, .57f, -11.0f)); yield return new WaitForSecondsRealtime(0.4f);
            bool refused = !ac.RequestInner(out string m1);
            R("D1 Player in the opening arc blocks OPENING ('" + m1 + "')", refused && inner.IsClosed && ac.State == AirlockState.DryReady, "state=" + ac.State);
            Tp(new Vector3(1.6f, .57f, -8.5f)); yield return new WaitForSecondsRealtime(0.4f);
            yield return Press(Key.E);
            yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
            R("D2 Door opens when the path is clear", inner.State == AirlockDoor.DoorState.Open && outer.IsClosed, ac.Describe());
            Tp(new Vector3(0.8f, .57f, -11.0f)); yield return new WaitForSecondsRealtime(0.3f);
            bool refusedClose = !ac.RequestInner(out string m2);
            R("D3 Player in the swing area blocks CLOSING ('" + m2 + "')", refusedClose && inner.State == AirlockDoor.DoorState.Open, "inner=" + inner.State);
            Tp(new Vector3(0f, .57f, -9.5f)); yield return new WaitForSecondsRealtime(0.3f);
            bool refusedDoorway = !ac.RequestInner(out string m3);
            R("D4 Player in the doorway blocks closing ('" + m3 + "')", refusedDoorway && inner.State == AirlockDoor.DoorState.Open, "inner=" + inner.State);
            R("D5 Outer gate stays locked while inner is open", !ac.RequestOuter(out _) && outer.IsClosed, ac.Describe());
            R("D6 Flooding refused while a door is open", !ac.RequestFloodOrDrain(out string m4), "'" + m4 + "'");
            // close it again from the hub side, then test pause-on-entry while opening
            Tp(new Vector3(1.6f, .57f, -8.5f)); yield return new WaitForSecondsRealtime(0.4f); yield return Press(Key.E);
            yield return Until(() => ac.State == AirlockState.DryReady, 4f);
            R("D7 Door closes again, DryReady", ac.State == AirlockState.DryReady && inner.IsClosed, ac.Describe());
            yield return Press(Key.E);                     // start opening again
            yield return new WaitForSecondsRealtime(0.45f);
            float yaw1 = inner.transform.eulerAngles.y; Tp(new Vector3(1.2f, .57f, -11.6f)); yield return new WaitForSecondsRealtime(0.6f);
            float yaw2 = inner.transform.eulerAngles.y;
            R("D8 Door pauses when a player enters the sweep mid-opening (yaw " + yaw1.ToString("F1") + " -> " + yaw2.ToString("F1") + ")", inner.PausedBySweep && Mathf.Abs(Mathf.DeltaAngle(yaw1, yaw2)) < 1.0f && inner.State == AirlockDoor.DoorState.Opening, "paused=" + inner.PausedBySweep + " state=" + inner.State);
            Tp(new Vector3(1.6f, .57f, -8.5f)); yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
            R("D9 Door resumes and finishes opening when the sweep is clear", inner.State == AirlockDoor.DoorState.Open, "inner=" + inner.State);
            yield return Press(Key.E); yield return Until(() => ac.State == AirlockState.DryReady, 4f);
            for (int i = 0; i < 6; i++) { Keys(Key.E); yield return new WaitForSecondsRealtime(0.04f); Keys(); yield return new WaitForSecondsRealtime(0.04f); }
            yield return new WaitForSecondsRealtime(2.5f);
            R("D10b After E spam the airlock is in a legal state and doors never both open", (ac.State == AirlockState.DryReady || ac.State == AirlockState.InnerDoorOpen) && !(inner.State != AirlockDoor.DoorState.Closed && outer.State != AirlockDoor.DoorState.Closed), ac.Describe());
            if (ac.State == AirlockState.InnerDoorOpen) { yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 3f); yield return Press(Key.E); yield return Until(() => ac.State == AirlockState.DryReady, 4f); }
            // closed doors block passage (outside gate)
            Tp(new Vector3(0f, 0.6f, -21.5f)); cam.Yaw = 0f; yield return new WaitForSecondsRealtime(0.4f); yield return HoldFor(3.0f, Key.W);
            R("D11 Closed outer gate blocks passage from the ocean side (z < -17.6)", p.transform.position.z < -17.6f && outer.IsClosed, St());

            // ---------- 3 full cycles ----------
            for (int cycle = 1; cycle <= 3; cycle++)
            {
                log.AppendLine("== CYCLE " + cycle);
                Tp(new Vector3(1.6f, .57f, -8.5f)); cam.Yaw = 180f; yield return new WaitForSecondsRealtime(0.5f);
                yield return Press(Key.E); yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
                R("C" + cycle + ".1 inner door opened via hub panel (E)", inner.State == AirlockDoor.DoorState.Open && outer.IsClosed, ac.Describe());
                Tp(new Vector3(0.3f, .57f, -9.0f)); yield return new WaitForSecondsRealtime(0.3f); yield return HoldFor(3.2f, Key.W);
                R("C" + cycle + ".2 walked into the chamber", p.transform.position.z < -10.5f && p.Environment == PlayerEnvironment.DryAirlock, St());
                Tp(new Vector3(2.4f, .57f, -10.8f)); yield return new WaitForSecondsRealtime(0.5f); yield return Press(Key.E); yield return Until(() => ac.State == AirlockState.DryReady, 4f);
                R("C" + cycle + ".3 inner door closed from the chamber panel", ac.State == AirlockState.DryReady && inner.IsClosed, ac.Describe());
                Tp(new Vector3(-2.5f, .57f, -12f)); yield return new WaitForSecondsRealtime(0.5f);
                R("C" + cycle + ".4 suit prompt shown inside chamber", interactor.CurrentPrompt == "Press E - put on diving suit", "prompt='" + interactor.CurrentPrompt + "'");
                yield return Press(Key.E);
                R("C" + cycle + ".5 Diver appearance, Walk mode", p.Mode == PlayerMode.Diver && p.Movement == MovementMode.Walking && hud.modeText.text.Contains("DIVER") && hud.modeText.text.Contains("WALK"), St() + " | " + hud.modeText.text);
                yield return Press(Key.G); R("C" + cycle + ".6 G refused in the dry chamber (no swimming)", p.Movement == MovementMode.Walking, St());
                R("C" + cycle + ".7 Diver walk anim (Walk Locomotion, Swimming=false)", !DivAn().GetBool("Swimming"), "dom=" + Dom(DivAn()));
                Tp(new Vector3(3.0f, .57f, -13f)); yield return new WaitForSecondsRealtime(0.5f);
                float tFlood0 = Time.time; yield return Press(Key.E);
                R("C" + cycle + ".8 flooding sealed doors (both refused)", !ac.RequestInner(out _) && !ac.RequestOuter(out _) && (ac.State == AirlockState.Sealed || ac.State == AirlockState.Flooding), ac.Describe());
                yield return new WaitForSecondsRealtime(4.5f);
                float f1 = ac.Fill; Say("mid-flood fill=" + f1.ToString("F2") + " waterTop=" + ac.waterRenderer.bounds.max.y.ToString("F2") + " expectedLevel=" + ac.WaterLevel.ToString("F2") + " rendererOn=" + ac.waterRenderer.enabled + " env=" + p.Environment);
                R("C" + cycle + ".9 water visibly rising; renderer top == water level; inside chamber bounds", f1 > 0.2f && f1 < 0.9f && ac.waterRenderer.enabled && Mathf.Abs(ac.waterRenderer.bounds.max.y - ac.WaterLevel) < 0.06f && ChamberContains(ac.waterRenderer.bounds), "fill=" + f1.ToString("F2"));
                if (cycle == 1) yield return Shot("flooding_midway", new Vector3(-3.2f, 3.4f, -10.2f), new Vector3(1.5f, 1.2f, -15.5f));
                yield return Until(() => ac.State == AirlockState.WetReady, 12f);
                float floodSecs = Time.time - tFlood0;
                R("C" + cycle + ".10 flooding complete ~7.8 s incl. 0.8 s seal (measured " + floodSecs.ToString("F1") + " s)", ac.State == AirlockState.WetReady && ac.Fill > 0.999f && floodSecs > 7.0f && floodSecs < 9.5f, ac.Describe());
                R("C" + cycle + ".11 environment FloodedAirlock; lamp: outer green, inner red", p.Environment == PlayerEnvironment.FloodedAirlock && LampIs(outer, true) && LampIs(inner, false) && hud.envText.text.Contains("Flooded"), hud.envText.text);
                R("C" + cycle + ".12 Diver walks on the chamber floor while flooded", p.Movement == MovementMode.Walking && p.IsGrounded, St());
                // underwater tint state
                bool camUnder = Camera.main.transform.position.y < ac.WaterLevel && ac.Contains(Camera.main.transform.position);
                var tint = OceanSecrets.Environment.EnvironmentZone.Evaluate(Camera.main.transform.position, 30f);
                R("C" + cycle + ".13 chamber atmosphere zone = Underwater when camera is below the surface", camUnder ? tint == OceanSecrets.Environment.EnvironmentState.Underwater : true, "camY=" + Camera.main.transform.position.y.ToString("F2") + " zone=" + tint);
                if (cycle == 1) yield return Shot("flooded_chamber", new Vector3(-3.2f, 2.4f, -10.2f), new Vector3(1.5f, 1.2f, -15.5f));
                yield return Press(Key.G); R("C" + cycle + ".14 G -> Swim (deep flooded chamber)", p.Movement == MovementMode.Swimming && DivAn().GetBool("Swimming"), St());
                yield return HoldFor(2.0f, Key.LeftCtrl);
                R("C" + cycle + ".15 swim clearance in chamber >= 1.3 m (" + (Lowest(divVis.gameObject) - ac.floorY).ToString("F2") + ")", Lowest(divVis.gameObject) - ac.floorY > 1.3f, St());
                Tp(new Vector3(2.4f, p.transform.position.y, -16.3f)); yield return new WaitForSecondsRealtime(0.5f);
                R("C" + cycle + ".16 inner door cannot open while flooded", !ac.RequestInner(out _) && inner.IsClosed, ac.Describe());
                yield return Press(Key.E); yield return Until(() => outer.State == AirlockDoor.DoorState.Open, 4f);
                R("C" + cycle + ".17 outer gate opened via chamber panel, inner closed", outer.State == AirlockDoor.DoorState.Open && inner.IsClosed, ac.Describe());
                Tp(new Vector3(0f, p.transform.position.y, -15.0f)); cam.Yaw = 180f; cam.Pitch = 0f; yield return new WaitForSecondsRealtime(0.5f);   // level pitch: W swims along the camera forward
                yield return HoldFor(4.0f, Key.W);
                R("C" + cycle + ".18 diver left through the gate into open ocean", p.transform.position.z < -18.2f && p.Environment == PlayerEnvironment.OpenOcean, St());
                // C. movement outside
                yield return Press(Key.G); R("C" + cycle + ".19 G -> Walk when floor reachable", p.Movement == MovementMode.Walking, St());
                yield return HoldFor(2.5f, Key.W); yield return new WaitForSecondsRealtime(0.8f);
                R("C" + cycle + ".20 diver walks on the seabed (grounded)", p.IsGrounded && p.Environment == PlayerEnvironment.OpenOcean, St());
                yield return Press(Key.G); R("C" + cycle + ".21 G -> Swim in open ocean", p.Movement == MovementMode.Swimming, St());
                yield return HoldFor(2.0f, Key.W); yield return HoldFor(3.0f, Key.LeftCtrl, Key.W);
                float g2 = GroundAt(p.transform.position, p.transform);
                R("C" + cycle + ".22 seabed clearance ~1.5 m (" + (Lowest(divVis.gameObject) - g2).ToString("F2") + ")", Mathf.Abs(Lowest(divVis.gameObject) - g2 - 1.5f) < 0.25f, St());
                if (cycle == 1)
                {
                    foreach (float pitch in new[] { -70f, 70f })
                    {
                        cam.Pitch = pitch; yield return new WaitForSecondsRealtime(0.8f);
                        var cp = Camera.main.transform.position;
                        R("G2 Camera during swimming at pitch " + pitch + " is not inside geometry and stays above the seabed", !Physics.CheckSphere(cp, 0.2f, ~0, QueryTriggerInteraction.Ignore) && cp.y > GroundAt(cp, p.transform) - 0.05f, "cam=" + cp.ToString("F1") + " dist=" + cam.CurrentDistance.ToString("F2"));
                    }
                    cam.Pitch = 15f;
                    R("G3 Diver swim animation: Swimming=true, Swim clip dominant", DivAn().GetBool("Swimming") && (Dom(DivAn()).StartsWith("Diver_")), Dom(DivAn()));
                    R("G4 Swim model rotation: visual root unrotated, no floor clipping", Quaternion.Angle(divVis.transform.localRotation, Quaternion.identity) < 0.5f && Lowest(divVis.gameObject) > g2 - 0.1f, "localRot=" + divVis.transform.localEulerAngles + " lowest-g=" + (Lowest(divVis.gameObject) - g2).ToString("F2"));
                }
                float yA = p.transform.position.y; yield return HoldFor(3.0f, Key.Space);
                R("C" + cycle + ".23 ascend works (dy=" + (p.transform.position.y - yA).ToString("F1") + ")", p.transform.position.y - yA > 3f, St());
                Vector3 before = p.transform.position; yield return Press(Key.G);
                R("C" + cycle + ".24 G refused when floor too far below; still swimming; no teleport", p.Movement == MovementMode.Swimming && Vector3.Distance(before, p.transform.position) < 1.6f, "moved=" + Vector3.Distance(before, p.transform.position).ToString("F2"));
                yield return HoldFor(7.0f, Key.LeftCtrl); yield return Press(Key.G);
                R("C" + cycle + ".25 G -> Walk when floor close", p.Movement == MovementMode.Walking, St());
                yield return new WaitForSecondsRealtime(2.0f);
                // D. return
                cam.Yaw = 0f; Tp(new Vector3(0f, 2.3f, -22.5f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.G); R("C" + cycle + ".26 swim again before returning", p.Movement == MovementMode.Swimming, St());
                yield return HoldFor(3.6f, Key.W);
                R("C" + cycle + ".27 diver back inside the flooded chamber", p.Environment == PlayerEnvironment.FloodedAirlock, St());
                Tp(new Vector3(2.4f, p.transform.position.y, -16.3f)); yield return new WaitForSecondsRealtime(0.5f);
                yield return Press(Key.E); yield return Until(() => ac.State == AirlockState.WetReady, 4f);
                R("C" + cycle + ".28 outer gate closed safely -> WetReady", ac.State == AirlockState.WetReady && outer.IsClosed, ac.Describe());
                Tp(new Vector3(3.0f, p.transform.position.y, -13.2f)); yield return new WaitForSecondsRealtime(0.5f);
                float tDrain0 = Time.time; yield return Press(Key.E);
                R("C" + cycle + ".29 doors sealed while draining", !ac.RequestInner(out _) && !ac.RequestOuter(out _), ac.Describe());
                yield return new WaitForSecondsRealtime(4.5f);
                R("C" + cycle + ".30 water level falling (fill=" + ac.Fill.ToString("F2") + ")", ac.Fill < 0.9f && ac.Fill > 0.05f, ac.Describe());
                if (cycle == 1) yield return Shot("draining_midway", new Vector3(-3.2f, 3.4f, -10.2f), new Vector3(1.5f, 1.2f, -15.5f));
                yield return Until(() => ac.State == AirlockState.DryReady, 12f); float drainSecs = Time.time - tDrain0; yield return new WaitForSecondsRealtime(1.0f);
                R("C" + cycle + ".31 drained ~7.8 s (" + drainSecs.ToString("F1") + " s); diver auto-walks; keeps suit; renderer hidden", ac.State == AirlockState.DryReady && p.Movement == MovementMode.Walking && p.Mode == PlayerMode.Diver && !ac.waterRenderer.enabled && drainSecs > 7.0f && drainSecs < 9.5f, St());
                if (cycle == 1) yield return Shot("drained_dry", new Vector3(-3.2f, 3.4f, -10.2f), new Vector3(1.5f, 1.2f, -15.5f));
                R("C" + cycle + ".32 lamps: inner green, outer red when dry", LampIs(inner, true) && LampIs(outer, false), "innerGreen=" + LampIs(inner, true) + " outerGreen=" + LampIs(outer, true));
                Tp(new Vector3(-2.5f, .57f, -12f)); yield return new WaitForSecondsRealtime(0.5f); yield return Press(Key.E);
                R("C" + cycle + ".33 suit removed -> Scientist restored", p.Mode == PlayerMode.Lab && labVis.gameObject.activeSelf && !divVis.gameObject.activeSelf, St());
                Tp(new Vector3(2.4f, .57f, -10.8f)); yield return new WaitForSecondsRealtime(0.5f); yield return Press(Key.E); yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
                R("C" + cycle + ".34 inner door opened from the chamber side", inner.State == AirlockDoor.DoorState.Open && outer.IsClosed, ac.Describe());
                cam.Yaw = 0f; Tp(new Vector3(0.2f, .57f, -11.5f)); yield return new WaitForSecondsRealtime(0.3f); yield return HoldFor(3.2f, Key.W);
                R("C" + cycle + ".35 Scientist back in the dry station", p.Mode == PlayerMode.Lab && p.Environment == PlayerEnvironment.DryStation, St());
                Tp(new Vector3(1.6f, .57f, -8.5f)); yield return new WaitForSecondsRealtime(0.5f); yield return Press(Key.E); yield return Until(() => ac.State == AirlockState.DryReady, 4f);
                R("C" + cycle + ".36 inner door closed behind, DryReady", ac.State == AirlockState.DryReady && inner.IsClosed, ac.Describe());
            }
            log.AppendLine("== F. REPEATABILITY / STATIC STATE");
            R("F1 Interactable.Active unchanged after 3 cycles (7 baseline + 19 mission, no duplicates)", BaselineInteractables() == 7 && MissionInteractables() == 19 && new HashSet<Interactable>(Interactable.Active).Count == Interactable.Active.Count && Interactable.Active.Count == 26, "baseline=" + BaselineInteractables() + " mission=" + MissionInteractables() + " total=" + Interactable.Active.Count);
            R("F2 No invariant violations (doors never both open)", violations == 0 && ac.InvariantViolations == 0, "frames=" + violations + " controller=" + ac.InvariantViolations);
            R("F3 Player never inside a closed door", trapped == 0, "frames=" + trapped);
            R("F4 Zero console errors during the run", errors == 0, "errors=" + errors);
            NT("F5 Stop/restart Play Mode", "covered by running lifecycle/regression in separate Play sessions - see Phase1_Test_Results.md");
            NT("Visual quality (water look, tint, lamps, HUD layout)", "screenshots saved in Screenshots/Phase1 - needs human review");
        }

        bool LampIs(AirlockDoor d, bool green)
        {
            if (d.lamps == null || d.lamps.Length == 0) return false;
            foreach (var l in d.lamps) if (l.sharedMaterial != (green ? d.greenMaterial : d.redMaterial)) return false;
            return true;
        }

        bool ChamberContains(Bounds b)
        {
            var cb = new Bounds(ac.chamberCenter, ac.chamberSize + new Vector3(0.1f, 0.5f, 0.1f));
            return cb.Contains(b.min) && cb.Contains(b.max);
        }

        IEnumerator Shot(string name, Vector3 pos, Vector3 look)
        {
            yield return new WaitForEndOfFrame();
            var go = new GameObject("P1ShotCam"); var c = go.AddComponent<Camera>();
            c.fieldOfView = 75; c.nearClipPlane = 0.1f; c.farClipPlane = 200f; c.transform.position = pos; c.transform.LookAt(look);
            var rt = new RenderTexture(1280, 720, 24); c.targetTexture = rt; c.Render(); c.Render();
            RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null;
            File.WriteAllBytes(Dir + "/" + name + ".png", tex.EncodeToPNG());
            c.targetTexture = null; rt.Release(); Destroy(rt); Destroy(tex); Destroy(go);
            Say("screenshot " + name + ".png camY=" + pos.y + " waterLevel=" + ac.WaterLevel.ToString("F2") + " zoneState=" + OceanSecrets.Environment.EnvironmentZone.Evaluate(pos, 30f));
        }
    }
}
#endif
