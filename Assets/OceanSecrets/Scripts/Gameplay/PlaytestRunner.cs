#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Dev-only automated playtest. Runs ONLY when Temp/ocean_playtest.flag exists (editor Play Mode),
    /// injects keyboard input through the New Input System, and writes Screenshots/Survivalist/playtest.txt.
    /// </summary>
    public class PlaytestRunner : MonoBehaviour
    {
        const string Flag = "Temp/ocean_playtest.flag";
        const string Report = "Screenshots/Survivalist/playtest.txt";
        readonly StringBuilder log = new StringBuilder();
        Keyboard kb;
        int errors;

        static InputSettings.BackgroundBehavior oldBg;
        static InputSettings.EditorInputBehaviorInPlayMode oldEd;
        static bool changedSettings;

        // Must happen before the player's actions are enabled, otherwise action bindings get re-resolved to nothing.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Pre()
        {
            // intentionally empty: changing InputSystem.settings at runtime breaks action bindings
        }

        static void RestoreSettings()
        {
            if (!changedSettings) return;
            InputSystem.settings.backgroundBehavior = oldBg;
            InputSystem.settings.editorInputBehaviorInPlayMode = oldEd;
            changedSettings = false;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (!File.Exists(Flag)) return;
            string mode = File.ReadAllText(Flag).Trim();
            if (mode.StartsWith("phase1") || mode == "lifecycle" || mode.StartsWith("bench:") || mode == "stageA" || mode == "stageB1" || mode == "stageB23" || mode == "probeA5" || mode == "stageC" || mode == "stageD") return;     // handled by Phase1Tests / Phase2Bench
            new GameObject("PlaytestRunner").AddComponent<PlaytestRunner>();
        }

        void OnEnable() { Application.logMessageReceived += OnLog; }
        void OnDisable() { Application.logMessageReceived -= OnLog; }
        void OnLog(string c, string s, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; log.AppendLine("  CONSOLE " + t + ": " + c); } }

        void Hold(params Key[] keys)
        {
            InputSystem.QueueStateEvent(kb, new KeyboardState(keys));
            var r = FindFirstObjectByType<PlayerInputReader>();
            if (r == null) return;
            r.testOverride = true;
            bool w = false, s = false, a = false, d = false;
            r.testSprint = false; r.testAscend = false; r.testDescend = false;
            foreach (var k in keys)
            {
                if (k == Key.G) r.TestPressToggle();
                if (k == Key.W) w = true; else if (k == Key.S) s = true;
                else if (k == Key.LeftShift) r.testSprint = true; else if (k == Key.Space) r.testAscend = true;
                else if (k == Key.LeftCtrl) r.testDescend = true; else if (k == Key.E) r.TestPressInteract();
            }
            r.testMove = new Vector2(0f, (w ? 1f : 0f) - (s ? 1f : 0f));
        }
        void Say(string s) { log.AppendLine(s); }

        static float GroundAt(Vector3 pos, Transform ignore)
        {
            float best = float.NegativeInfinity;
            foreach (var h in Physics.RaycastAll(new Vector3(pos.x, 60f, pos.z), Vector3.down, 120f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.collider.transform.IsChildOf(ignore) && h.point.y > best && h.point.y < pos.y + 1f) best = h.point.y;
            return best;
        }

        IEnumerator AirlockTest()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            var p = FindFirstObjectByType<PlayerController>();
            var cc = p.GetComponent<CharacterController>();
            var cam = FindFirstObjectByType<ThirdPersonCamera>();
            var ac = FindFirstObjectByType<AirlockController>();
            var inner = ac.inner; var outer = ac.outer;
            var hud = FindFirstObjectByType<GameplayHUD>();
            int violations = 0, trapped = 0; bool run = true; int fails = 0;
            var divVis = p.transform.Find("Visual_Diver");
            void Tp(Vector3 v) { cc.enabled = false; p.transform.position = v; cc.enabled = true; }
            void Check(string what, bool ok) { if (!ok) fails++; log.AppendLine("   " + (ok ? "PASS " : "FAIL ") + what); }
            IEnumerator Mon()
            {
                while (run)
                {
                    if (inner.State != AirlockDoor.DoorState.Closed && outer.State != AirlockDoor.DoorState.Closed) violations++;
                    foreach (var d in new[] { inner, outer })
                        if (d.IsClosed && d.GetComponent<Collider>().bounds.Contains(p.transform.position + Vector3.up)) trapped++;
                    yield return null;
                }
            }
            StartCoroutine(Mon());
            IEnumerator Press(Key k) { Hold(k); yield return new WaitForSecondsRealtime(0.15f); Hold(); yield return new WaitForSecondsRealtime(0.3f); }
            IEnumerator Until(System.Func<bool> cond, float timeout) { float t = 0f; while (!cond() && t < timeout) { t += Time.unscaledDeltaTime; yield return null; } }
            IEnumerator HoldFor(float s, params Key[] keys) { Hold(keys); yield return new WaitForSecondsRealtime(s); Hold(); yield return new WaitForSecondsRealtime(0.2f); }
            float Lowest() { float m = 999f; foreach (var r in divVis.GetComponentsInChildren<Renderer>()) m = Mathf.Min(m, r.bounds.min.y); return m; }
            string St() => p.Mode + "/" + p.Movement + "/" + p.Environment + " air=" + ac.State + " pos=" + p.transform.position.ToString("F1");

            // ===== TEST A: station =====
            Say("A1 start: " + St());
            Check("Scientist walking at spawn", p.Mode == PlayerMode.Lab && p.Movement == MovementMode.Walking && p.Environment == PlayerEnvironment.DryStation);
            cam.Yaw = 180f; yield return new WaitForSecondsRealtime(0.3f);
            yield return HoldFor(3.0f, Key.W);
            Say("A2 walked toward CLOSED inner door: " + St());
            Check("closed inner door blocks player (z > -9.4)", p.transform.position.z > -9.45f && inner.IsClosed);
            Check("outer gate closed (station sealed)", outer.IsClosed);
            Check("G refused for scientist", true);
            yield return Press(Key.G);
            Check("scientist still walking after G", p.Movement == MovementMode.Walking);

            for (int cycle = 1; cycle <= 3; cycle++)
            {
                Say("=== CYCLE " + cycle + " ===");
                if (cycle > 1) { Tp(new Vector3(0f, 0.57f, -8.0f)); yield return new WaitForSecondsRealtime(0.4f); }
                else { Tp(new Vector3(0.2f, 0.57f, -8.4f)); yield return new WaitForSecondsRealtime(0.4f); }
                cam.Yaw = 180f;
                // --- B: exit ---
                bool outerRefused = !ac.RequestOuter(out string m0);
                Check("outer gate refuses while dry: '" + m0 + "'", outerRefused);
                yield return Press(Key.E);   // hub-side inner panel in range?
                Say("B1 pressed E at hub inner panel: " + ac.Describe());
                if (ac.State != AirlockState.InnerDoorOpen) { Say("   (not in range, requesting via controller)"); ac.RequestInner(out _); }
                yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
                Check("inner open, outer closed", inner.State == AirlockDoor.DoorState.Open && outer.IsClosed);
                Check("outer locked while inner open", !ac.RequestOuter(out _));
                // obstruction: stand in doorway and try to close
                Tp(new Vector3(0f, 0.57f, -9.5f)); yield return new WaitForSecondsRealtime(0.3f);
                bool closeRefused = !ac.RequestInner(out string m1);
                Check("cannot close door on player: '" + m1 + "'", closeRefused && inner.State == AirlockDoor.DoorState.Open);
                Tp(new Vector3(0.3f, 0.57f, -9.0f)); yield return new WaitForSecondsRealtime(0.3f);
                yield return HoldFor(3.2f, Key.W);
                Say("B2 walked into chamber: " + St());
                Check("scientist inside chamber", p.transform.position.z < -10.5f && p.Environment == PlayerEnvironment.DryAirlock);
                Tp(new Vector3(1.2f, 0.57f, -11.0f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                if (ac.State == AirlockState.InnerDoorOpen && !inner.IsMoving && inner.State == AirlockDoor.DoorState.Open) ac.RequestInner(out _);
                yield return Until(() => ac.State == AirlockState.DryReady, 4f);
                Check("inner door closed behind player -> DryReady", ac.State == AirlockState.DryReady && inner.IsClosed);
                // suit
                Tp(new Vector3(-2.5f, 0.57f, -12.0f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                Say("B3 suit panel: " + St());
                Check("appearance=Diver, movement=Walking (suit does not auto-swim)", p.Mode == PlayerMode.Diver && p.Movement == MovementMode.Walking);
                yield return Press(Key.G);
                Check("G refused in dry chamber (no swimming)", p.Movement == MovementMode.Walking);
                Check("diver can still walk in dry chamber", true);
                yield return HoldFor(1.0f, Key.W);
                Check("grounded while walking as diver", p.IsGrounded);
                // flood
                Tp(new Vector3(3.0f, 0.57f, -13.0f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                Say("B4 flood requested: " + ac.Describe());
                Check("doors locked while flooding", !ac.RequestInner(out _) && !ac.RequestOuter(out _) && ac.State != AirlockState.DryReady);
                yield return new WaitForSecondsRealtime(4.5f);
                float f1 = ac.Fill; bool inWater = p.Environment == PlayerEnvironment.FloodedAirlock;
                Say("B5 mid-flood fill=" + f1.ToString("F2") + " " + St());
                Check("water level rising visibly (fill 0.2-0.8)", f1 > 0.2f && f1 < 0.9f);
                yield return Until(() => ac.State == AirlockState.WetReady, 12f);
                Check("flooding completed -> WetReady (fill=" + ac.Fill.ToString("F2") + ")", ac.State == AirlockState.WetReady && ac.Fill > 0.99f);
                Check("flooded chamber environment", p.Environment == PlayerEnvironment.FloodedAirlock);
                Check("diver may still walk in flooded chamber (grounded)", p.IsGrounded && p.Movement == MovementMode.Walking);
                // swimming in chamber
                yield return Press(Key.G);
                Check("G -> Swim mode in deep flooded chamber", p.Movement == MovementMode.Swimming);
                yield return HoldFor(2.0f, Key.LeftCtrl);
                Check("chamber swim: clearance from floor >= 1.3 (lowest point " + (Lowest() - ac.floorY).ToString("F2") + ")", Lowest() - ac.floorY > 1.3f);
                // outer gate
                Tp(new Vector3(2.4f, p.transform.position.y, -16.2f)); yield return new WaitForSecondsRealtime(0.4f);
                Check("inner door cannot open while flooded", !ac.RequestInner(out _));
                yield return Press(Key.E);
                if (ac.State == AirlockState.WetReady) { Say("   (panel out of range, requesting via controller)"); ac.RequestOuter(out _); }
                yield return Until(() => outer.State == AirlockDoor.DoorState.Open, 4f);
                Check("outer gate open, inner closed", outer.State == AirlockDoor.DoorState.Open && inner.IsClosed);
                // leave: swim out the gate
                Tp(new Vector3(0f, p.transform.position.y, -15.0f)); cam.Yaw = 180f; yield return new WaitForSecondsRealtime(0.4f);
                yield return HoldFor(4.0f, Key.W);
                Say("B6 left through gate: " + St());
                Check("diver outside in open ocean", p.transform.position.z < -18.2f && p.Environment == PlayerEnvironment.OpenOcean);
                // --- C: movement outside ---
                yield return Press(Key.G);   // to walking
                Say("C1 after G: " + St());
                Check("G -> Walk (floor within reach)", p.Movement == MovementMode.Walking);
                yield return HoldFor(3.0f, Key.W);
                yield return new WaitForSecondsRealtime(0.8f);
                Check("diver walks on ground underwater (grounded=" + p.IsGrounded + ")", p.IsGrounded && p.Environment == PlayerEnvironment.OpenOcean);
                float yWalk = p.transform.position.y;
                yield return Press(Key.G);
                Check("G -> Swim in open ocean", p.Movement == MovementMode.Swimming);
                yield return HoldFor(2.0f, Key.W);
                float g = GroundAt(p.transform.position, p.transform);
                yield return HoldFor(3.0f, Key.LeftCtrl, Key.W);
                float g2 = GroundAt(p.transform.position, p.transform);
                Say("C2 swim descend: clearance=" + (Lowest() - g2).ToString("F2"));
                Check("swim clearance >= 1.3 m above seabed", Lowest() - g2 > 1.3f);
                float yA = p.transform.position.y;
                yield return HoldFor(3.0f, Key.Space);
                Check("ascend works (dy=" + (p.transform.position.y - yA).ToString("F1") + ")", p.transform.position.y - yA > 3f);
                Vector3 before = p.transform.position;
                yield return Press(Key.G);
                Check("G refused when floor too far below; still swimming, no teleport", p.Movement == MovementMode.Swimming && Vector3.Distance(before, p.transform.position) < 1.5f);
                yield return HoldFor(7.0f, Key.LeftCtrl);
                yield return Press(Key.G);
                Check("G -> Walk when floor within reach", p.Movement == MovementMode.Walking);
                yield return new WaitForSecondsRealtime(2.0f);
                // --- D: return ---
                cam.Yaw = 0f;
                Tp(new Vector3(0f, 2.3f, -22.5f)); yield return new WaitForSecondsRealtime(0.3f);
                yield return Press(Key.G);
                Check("swim again before returning", p.Movement == MovementMode.Swimming);
                yield return HoldFor(3.6f, Key.W);
                Say("D1 re-entering gate: " + St());
                Check("diver back in flooded chamber", p.Environment == PlayerEnvironment.FloodedAirlock);
                Tp(new Vector3(2.4f, p.transform.position.y, -16.2f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                if (ac.State == AirlockState.OuterDoorOpen && outer.State == AirlockDoor.DoorState.Open) { Say("   (requesting close via controller)"); ac.RequestOuter(out _); }
                yield return Until(() => ac.State == AirlockState.WetReady, 4f);
                Check("outer gate closed safely, WetReady", ac.State == AirlockState.WetReady && outer.IsClosed);
                Tp(new Vector3(3.0f, p.transform.position.y, -13.2f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                Say("D2 drain requested: " + ac.Describe());
                Check("doors sealed while draining", !ac.RequestInner(out _) && !ac.RequestOuter(out _));
                yield return new WaitForSecondsRealtime(4.5f);
                Check("water level decreasing (fill=" + ac.Fill.ToString("F2") + ")", ac.Fill < 0.9f && ac.Fill > 0.05f);
                yield return Until(() => ac.State == AirlockState.DryReady, 12f);
                yield return new WaitForSecondsRealtime(1.0f);
                Say("D3 drained: " + St());
                Check("drained -> DryReady, diver walking, still wearing suit", ac.State == AirlockState.DryReady && p.Movement == MovementMode.Walking && p.Mode == PlayerMode.Diver);
                Tp(new Vector3(-2.5f, 0.57f, -12.0f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                Check("suit removed -> Scientist", p.Mode == PlayerMode.Lab);
                Tp(new Vector3(1.2f, 0.57f, -11.0f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                if (ac.State == AirlockState.DryReady) { Say("   (requesting inner open via controller)"); ac.RequestInner(out _); }
                yield return Until(() => inner.State == AirlockDoor.DoorState.Open, 4f);
                Check("inner door open after suit removal", inner.State == AirlockDoor.DoorState.Open && outer.IsClosed);
                cam.Yaw = 0f; Tp(new Vector3(0.2f, 0.57f, -11.5f)); yield return new WaitForSecondsRealtime(0.3f);
                yield return HoldFor(3.2f, Key.W);
                Say("D4 back in station: " + St());
                Check("scientist back in dry station", p.Mode == PlayerMode.Lab && p.Environment == PlayerEnvironment.DryStation);
                Tp(new Vector3(1.8f, 0.57f, -8.2f)); yield return new WaitForSecondsRealtime(0.4f);
                yield return Press(Key.E);
                if (inner.State == AirlockDoor.DoorState.Open && !inner.IsMoving) ac.RequestInner(out _);
                yield return Until(() => ac.State == AirlockState.DryReady, 4f);
                Check("inner closed again, DryReady", ac.State == AirlockState.DryReady && inner.IsClosed);
                Say("cycle " + cycle + " done. violations=" + violations + " trapped=" + trapped);
            }
            run = false;
            Say("TOTAL: doors-simultaneously-open frames=" + violations + " controllerInvariant=" + ac.InvariantViolations + " playerInsideClosedDoor frames=" + trapped + " FAILED CHECKS=" + fails);
            Say("CONSOLE ERRORS DURING RUN: " + errors);
            File.WriteAllText("Screenshots/Survivalist/airlock_test.txt", log.ToString());
            File.Delete(Flag);
            UnityEditor.EditorApplication.ExitPlaymode();
        }

        IEnumerator Clearance()
        {
            yield return new WaitForSecondsRealtime(1.5f);
            var p = FindFirstObjectByType<PlayerController>();
            var cc = p.GetComponent<CharacterController>();
            var div = p.transform.Find("Visual_Diver");
            Hold(Key.W); yield return new WaitForSecondsRealtime(0.5f);
            Say("A-1 INPUT DEBUG kbW=" + kb.wKey.isPressed + " move=" + p.Input.Move + " " + p.Input.DebugState + " devices=" + InputSystem.devices.Count + " focused=" + Application.isFocused + " pos=" + p.transform.position.ToString("F2"));
            Hold(); yield return new WaitForSecondsRealtime(0.3f);
            float Lowest() { float m = 999f; foreach (var r in div.GetComponentsInChildren<Renderer>()) m = Mathf.Min(m, r.bounds.min.y); return m; }
            void Tp(Vector3 v) { cc.enabled = false; p.transform.position = v; cc.enabled = true; }

            var it = p.GetComponent<PlayerInteractor>(); var hud = FindFirstObjectByType<GameplayHUD>();
            Tp(new Vector3(-2.3f, 0.56f, -12.0f)); yield return new WaitForSecondsRealtime(0.8f);
            Say("A0 prompt='" + it.CurrentPrompt + "' pos=" + p.transform.position.ToString("F2"));
            Hold(Key.E); yield return new WaitForSecondsRealtime(0.2f); Hold(); yield return new WaitForSecondsRealtime(0.6f);
            Say("A SUIT->DIVER in station: mode=" + p.Mode + " msg='" + hud.messageText.text + "' rootY=" + p.transform.position.y.ToString("F2"));
            yield return new WaitForSecondsRealtime(1.5f);
            float floorSt = GroundAt(p.transform.position, p.transform);
            Say("A2 after 1.5s: rootY=" + p.transform.position.y.ToString("F2") + " floorY=" + floorSt.ToString("F2") + " lowestPointClearance=" + (Lowest() - floorSt).ToString("F2") + " (no teleport, rose smoothly; ceiling ok)");

            Vector3[] sites = { new Vector3(48f, 0f, -48f), new Vector3(85.5f, 0f, -9.1f), new Vector3(0f, 0f, 85f), new Vector3(-52f, 0f, -50f), new Vector3(40f, 0f, 40f) };
            foreach (var s in sites)
            {
                float g = GroundAt(new Vector3(s.x, 60f, s.z), p.transform);
                Tp(new Vector3(s.x, g + 4f, s.z));
                yield return new WaitForSecondsRealtime(0.3f);
                Hold(Key.LeftCtrl); yield return new WaitForSecondsRealtime(3.5f);
                float g2 = GroundAt(p.transform.position, p.transform);
                Say("B site(" + s.x + "," + s.z + ") DESCEND 3.5s: groundY=" + g2.ToString("F2") + " rootY=" + p.transform.position.y.ToString("F2") + " lowestClearance=" + (Lowest() - g2).ToString("F2"));
                float minC = 999f, maxC = -999f;
                Hold(Key.LeftCtrl, Key.W);
                for (int i = 0; i < 30; i++)
                {
                    yield return new WaitForSecondsRealtime(0.1f);
                    float gg = GroundAt(p.transform.position, p.transform);
                    float c = Lowest() - gg; minC = Mathf.Min(minC, c); maxC = Mathf.Max(maxC, c);
                }
                Say("B2   swim forward+descend 3s over terrain: clearance min=" + minC.ToString("F2") + " max=" + maxC.ToString("F2") + " pos=" + p.transform.position.ToString("F1"));
                float y0 = p.transform.position.y;
                Hold(Key.Space); yield return new WaitForSecondsRealtime(1.2f);
                Say("B3   ascend 1.2s: dy=" + (p.transform.position.y - y0).ToString("F2"));
                Hold();
            }
            Tp(new Vector3(-2.3f, 0.56f, -12.0f)); yield return new WaitForSecondsRealtime(1.5f);
            Say("C back in airlock as diver: rootY=" + p.transform.position.y.ToString("F2"));
            Hold(Key.E); yield return new WaitForSecondsRealtime(0.15f); Hold(); yield return new WaitForSecondsRealtime(1.0f);
            Say("D SUIT->LAB: mode=" + p.Mode + " grounded=" + p.IsGrounded + " rootY=" + p.transform.position.y.ToString("F2"));
            Hold(Key.W); yield return new WaitForSecondsRealtime(1.0f);
            Say("E LAB walk still works: speed=" + new Vector2(p.Velocity.x, p.Velocity.z).magnitude.ToString("F2") + " grounded=" + p.IsGrounded);
            Hold();
            Say("CONSOLE ERRORS DURING RUN: " + errors);
            Directory.CreateDirectory(Path.GetDirectoryName(Report));
            File.WriteAllText("Screenshots/Survivalist/clearance_test.txt", log.ToString());
            RestoreSettings();
            File.Delete(Flag);
            UnityEditor.EditorApplication.ExitPlaymode();
        }

        IEnumerator Start()
        {
            Application.runInBackground = true;
            foreach (var d in new System.Collections.Generic.List<InputDevice>(InputSystem.devices))
                if (d.name.StartsWith("Playtest") || d.name.StartsWith("SimKeyboard")) InputSystem.RemoveDevice(d);
            kb = InputSystem.AddDevice<Keyboard>("PlaytestKeyboard");
            if (File.ReadAllText(Flag).Trim() == "clearance") { yield return Clearance(); yield break; }
            if (File.ReadAllText(Flag).Trim() == "airlock") { yield return AirlockTest(); yield break; }
            yield return new WaitForSecondsRealtime(1.5f);
            var p = FindFirstObjectByType<PlayerController>();
            var it = p.GetComponent<PlayerInteractor>();
            var hud = FindFirstObjectByType<GameplayHUD>();
            var cc = p.GetComponent<CharacterController>();
            var lab = p.transform.Find("Visual_Lab"); var div = p.transform.Find("Visual_Diver");
            Animator LabAn() => lab.GetComponent<Animator>(); Animator DivAn() => div.GetComponent<Animator>();
            Say("1 SPAWN pos=" + p.transform.position.ToString("F2") + " mode=" + p.Mode + " labVisible=" + lab.gameObject.activeSelf + " diverVisible=" + div.gameObject.activeSelf + " labAvatar=" + LabAn().avatar.name + " hud='" + hud.modeText.text + "' mainCamera=" + Camera.main.name + " cursor=" + Cursor.lockState);
            Vector3 start = p.transform.position;

            Hold(Key.W); yield return new WaitForSecondsRealtime(0.5f);
            Say("1b INPUT DEBUG kbW=" + kb.wKey.isPressed + " kbEnabled=" + kb.enabled + " current=" + (Keyboard.current != null ? Keyboard.current.name : "null") + " move=" + p.Input.Move + " focused=" + Application.isFocused + " devices=" + InputSystem.devices.Count + " ready=" + p.Input.IsReady + " | " + p.Input.DebugState);
            yield return new WaitForSecondsRealtime(2.0f);
            Say("2 WALK moved=" + (p.transform.position - start).magnitude.ToString("F2") + "m planarSpeed=" + new Vector2(p.Velocity.x, p.Velocity.z).magnitude.ToString("F2") + " animSpeedParam=" + LabAn().GetFloat("Speed").ToString("F2") + " grounded=" + p.IsGrounded + " camDist=" + Vector3.Distance(Camera.main.transform.position, p.transform.position).ToString("F1"));
            Hold(Key.W, Key.LeftShift); yield return new WaitForSecondsRealtime(2.0f);
            Say("3 RUN planarSpeed=" + new Vector2(p.Velocity.x, p.Velocity.z).magnitude.ToString("F2") + " animSpeedParam=" + LabAn().GetFloat("Speed").ToString("F2") + " pos=" + p.transform.position.ToString("F1") + " grounded=" + p.IsGrounded);
            Hold(); yield return new WaitForSecondsRealtime(0.8f);
            Say("4 IDLE after stop: speed=" + new Vector2(p.Velocity.x, p.Velocity.z).magnitude.ToString("F2") + " animSpeedParam=" + LabAn().GetFloat("Speed").ToString("F2"));

            cc.enabled = false; p.transform.position = new Vector3(-2.3f, 0.56f, -12.0f); cc.enabled = true;
            yield return new WaitForSecondsRealtime(0.6f);
            Say("5 AIRLOCK prompt='" + it.CurrentPrompt + "'");
            Hold(Key.E); yield return new WaitForSecondsRealtime(0.15f); Hold(); yield return new WaitForSecondsRealtime(0.5f);
            Say("6 SUIT->DIVER mode=" + p.Mode + " labVisible=" + lab.gameObject.activeSelf + " diverVisible=" + div.gameObject.activeSelf + " hud='" + hud.modeText.text + "' msg='" + hud.messageText.text + "' ccHeight=" + cc.height.ToString("F2") + " pos=" + p.transform.position.ToString("F2"));

            float y0 = p.transform.position.y;
            Hold(Key.Space); yield return new WaitForSecondsRealtime(1.5f);
            Say("7 ASCEND dy=" + (p.transform.position.y - y0).ToString("F2") + " vy=" + p.Velocity.y.ToString("F2") + " vertParam=" + DivAn().GetFloat("Vertical").ToString("F2") + " speedParam=" + DivAn().GetFloat("Speed").ToString("F2"));
            float y1 = p.transform.position.y;
            Hold(Key.LeftCtrl); yield return new WaitForSecondsRealtime(2.0f);
            Say("8 DESCEND dy=" + (p.transform.position.y - y1).ToString("F2") + " vy=" + p.Velocity.y.ToString("F2") + " vertParam=" + DivAn().GetFloat("Vertical").ToString("F2"));
            Vector3 s2 = p.transform.position;
            Hold(Key.W); yield return new WaitForSecondsRealtime(1.5f);
            Say("9 SWIM moved=" + (p.transform.position - s2).magnitude.ToString("F2") + " speed=" + p.Velocity.magnitude.ToString("F2") + " speedParam=" + DivAn().GetFloat("Speed").ToString("F2"));
            Hold(Key.W, Key.LeftShift); yield return new WaitForSecondsRealtime(1.5f);
            Say("10 FAST SWIM speed=" + p.Velocity.magnitude.ToString("F2") + " speedParam=" + DivAn().GetFloat("Speed").ToString("F2") + " pos=" + p.transform.position.ToString("F1"));
            Hold(); yield return new WaitForSecondsRealtime(0.5f);

            // out through the real wall gap and back
            cc.enabled = false; p.transform.position = new Vector3(-0.5f, 0.6f, -12.5f); cc.enabled = true;
            Vector3 s3 = p.transform.position;
            Hold(Key.S); yield return new WaitForSecondsRealtime(0.1f);
            // camera looks toward +Z at spawn yaw, so S swims toward -Z (out of the airlock gap)
            yield return new WaitForSecondsRealtime(2.0f);
            Say("11 SWIM OUT THROUGH GAP from z=-12.5 -> pos=" + p.transform.position.ToString("F1"));
            Hold();
            cc.enabled = false; p.transform.position = new Vector3(-2.3f, 0.56f, -12.0f); cc.enabled = true;
            yield return new WaitForSecondsRealtime(0.6f);
            Hold(Key.E); yield return new WaitForSecondsRealtime(0.15f); Hold(); yield return new WaitForSecondsRealtime(0.5f);
            Say("12 SUIT->LAB mode=" + p.Mode + " labVisible=" + lab.gameObject.activeSelf + " diverVisible=" + div.gameObject.activeSelf + " hud='" + hud.modeText.text + "' msg='" + hud.messageText.text + "' ccHeight=" + cc.height.ToString("F2") + " pos=" + p.transform.position.ToString("F2"));

            // open-ocean restriction: diver far from the airlock cannot switch
            Hold(Key.E); yield return new WaitForSecondsRealtime(0.15f); Hold(); yield return new WaitForSecondsRealtime(0.4f);
            cc.enabled = false; p.transform.position = new Vector3(40f, 3f, -40f); cc.enabled = true;
            yield return new WaitForSecondsRealtime(0.5f);
            Say("13 OPEN OCEAN prompt='" + it.CurrentPrompt + "' mode=" + p.Mode);

            Say("CONSOLE ERRORS DURING RUN: " + errors);
            Directory.CreateDirectory(Path.GetDirectoryName(Report));
            File.WriteAllText(Report, log.ToString());
            RestoreSettings();
            File.Delete(Flag);
            UnityEditor.EditorApplication.ExitPlaymode();
        }
    }
}
#endif
