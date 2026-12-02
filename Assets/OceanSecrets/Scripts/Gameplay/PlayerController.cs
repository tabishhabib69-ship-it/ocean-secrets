using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>Character APPEARANCE. (Lab = Scientist.) Independent from movement mode and environment.</summary>
    public enum PlayerMode { Lab, Diver }

    /// <summary>MOVEMENT mode. Walking = ground movement with gravity, Swimming = 3D movement in water (Diver only).</summary>
    public enum MovementMode { Walking, Swimming }

    /// <summary>
    /// One persistent logical player. Three independent concepts:
    /// appearance (Scientist/Diver visuals), movement (Walking/Swimming) and environment (see WaterEnvironment).
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Visuals (existing animated prefabs)")]
        public GameObject labVisual;
        public GameObject diverVisual;
        public PlayerMode startMode = PlayerMode.Lab;
        public Transform cameraTransform;

        [Header("Walking")]
        public float walkSpeed = 1.3f;
        public float runSpeed = 3.4f;
        public float labAcceleration = 14f;
        public float labDeceleration = 18f;
        public float turnSpeed = 540f;
        public float gravity = -20f;

        [Header("Swimming")]
        public float swimSpeed = 2.0f;
        public float fastSwimSpeed = 3.6f;
        public float swimAcceleration = 6f;
        public float swimDeceleration = 3.5f;
        public float swimTurnSpeed = 300f;
        [Tooltip("Water must be at least this deep (surface above the player's feet) to START swimming.")]
        public float minSwimDepth = 1.8f;
        [Tooltip("Swimming stops automatically when the water gets shallower than this.")]
        public float keepSwimDepth = 0.8f;
        [Tooltip("Swimming -> walking is only allowed when a floor is within this distance below the player.")]
        public float maxWalkDrop = 2.2f;
        public float swimSurfaceMargin = 0.7f;

        [Header("Seabed clearance (swimming only)")]
        public bool seabedClearanceEnabled = true;
        [Tooltip("Minimum distance from the diver's lowest point (body/fins/tank) to the ground below.")]
        public float seabedClearance = 1.5f;
        [Tooltip("Height of the diver's lowest point (fin tips in the upright tread-water pose) above the player root.")]
        public float diverLowestOffset = -0.05f;
        public float diverHeadroom = 1.7f;
        public float clearanceRiseSpeed = 2.5f;
        public float clearanceRiseGain = 4f;
        public float clearanceLookAhead = 0.7f;
        public float groundProbeRadius = 0.6f;

        [Header("Capsules")]
        public float labHeight = 1.9f;
        public float labRadius = 0.3f;
        public float labCenterY = 0.95f;
        public float diverHeight = 0.8f;
        public float diverRadius = 0.36f;
        public float diverCenterY = 0.99f;

        [Header("Camera")]
        public float labCameraPivot = 1.65f;
        public float diverCameraPivot = 1.0f;

        [Header("Animator")]
        public float animatorDamp = 0.12f;

        public PlayerMode Mode { get; private set; }                 // appearance
        public MovementMode Movement { get; private set; }
        public PlayerEnvironment Environment { get; private set; }
        public bool IsGrounded { get; private set; }
        public Vector3 Velocity => velocity;
        public PlayerInputReader Input { get; private set; }
        public float WaterSurfaceY { get; private set; } = float.NegativeInfinity;
        public float CameraPivotHeight => Movement == MovementMode.Swimming ? diverCameraPivot : labCameraPivot;
        public event Action<PlayerMode> ModeChanged;
        public event Action<MovementMode> MovementChanged;

        CharacterController cc;
        Animator animator;
        readonly HashSet<string> animParams = new HashSet<string>();
        Vector3 velocity;
        readonly RaycastHit[] probeHits = new RaycastHit[16];
        float verticalVelocity;
        bool initialised;

        void Awake()
        {
            cc = GetComponent<CharacterController>();
            Input = GetComponent<PlayerInputReader>();
            cc.stepOffset = 0.35f;
            cc.slopeLimit = 50f;
            cc.skinWidth = 0.05f;
            ApplyAppearance(startMode);
            ApplyMovement(MovementMode.Walking);
            initialised = true;
        }

        void Start()
        {
            ModeChanged?.Invoke(Mode);
            MovementChanged?.Invoke(Movement);
        }

        void Update()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

            bool hasWater = WaterEnvironment.TryGetSurface(transform.position + Vector3.up, out float surface, out PlayerEnvironment env);
            Environment = env;
            WaterSurfaceY = hasWater ? surface : float.NegativeInfinity;

            // water gone / too shallow -> back to walking (never swim in the dry station)
            if (Movement == MovementMode.Swimming && (!hasWater || surface - transform.position.y < keepSwimDepth))
            {
                ApplyMovement(MovementMode.Walking);
                GameplayEvents.ShowMessage("No longer in deep water - walking.");
            }
            if (Input.ToggleMovementPressed) ToggleMovement(hasWater, surface);

            if (Movement == MovementMode.Walking) UpdateWalk(Time.deltaTime); else UpdateSwim(Time.deltaTime);
        }

        // ------------------------------------------------------------ Walking
        void UpdateWalk(float dt)
        {
            Vector2 move = Input.Move;
            Vector3 fwd = Vector3.forward, right = Vector3.right;
            if (cameraTransform != null)
            {
                fwd = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
                right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            }
            Vector3 wish = fwd * move.y + right * move.x;
            float mag = Mathf.Min(1f, wish.magnitude);
            float target = mag > 0.01f ? (Input.Sprint ? runSpeed : walkSpeed) * mag : 0f;
            Vector3 planar = new Vector3(velocity.x, 0f, velocity.z);
            Vector3 targetVel = mag > 0.01f ? wish.normalized * target : Vector3.zero;
            float rate = targetVel.sqrMagnitude > planar.sqrMagnitude ? labAcceleration : labDeceleration;
            planar = Vector3.MoveTowards(planar, targetVel, rate * dt);

            if (IsGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity += gravity * dt;

            velocity = new Vector3(planar.x, verticalVelocity, planar.z);
            cc.Move(velocity * dt);
            IsGrounded = cc.isGrounded;
            if (IsGrounded && verticalVelocity < 0f) verticalVelocity = -2f;

            if (mag > 0.1f)
            {
                Quaternion want = Quaternion.LookRotation(wish.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, want, turnSpeed * dt);
            }

            float speed = planar.magnitude;
            float blend = speed <= walkSpeed
                ? 0.5f * Mathf.Clamp01(speed / Mathf.Max(0.01f, walkSpeed))
                : 0.5f + 0.5f * Mathf.Clamp01((speed - walkSpeed) / Mathf.Max(0.01f, runSpeed - walkSpeed));
            SetAnim("Speed", blend, dt);
        }

        // ------------------------------------------------------------ Swimming
        void UpdateSwim(float dt)
        {
            Vector2 move = Input.Move;
            Vector3 fwd = Vector3.forward, right = Vector3.right;
            if (cameraTransform != null)
            {
                fwd = cameraTransform.forward;
                right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            }
            float vert = (Input.Ascend ? 1f : 0f) - (Input.Descend ? 1f : 0f);
            Vector3 wish = fwd * move.y + right * move.x + Vector3.up * vert;
            if (wish.sqrMagnitude > 1f) wish.Normalize();
            float top = Input.Sprint ? fastSwimSpeed : swimSpeed;
            Vector3 targetVel = wish * top;
            float rate = wish.sqrMagnitude > 0.0001f ? swimAcceleration : swimDeceleration;
            velocity = Vector3.MoveTowards(velocity, targetVel, rate * dt);

            // stay below the water surface (ocean or chamber water)
            float maxY = WaterSurfaceY - swimSurfaceMargin;
            if (transform.position.y > maxY && velocity.y > 0f) velocity.y = 0f;

            float correction = ApplySeabedClearance(dt);
            cc.Move((velocity + Vector3.up * correction) * dt);
            IsGrounded = false;
            verticalVelocity = 0f;

            Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
            if (flat.magnitude > 0.25f)
            {
                Quaternion want = Quaternion.LookRotation(flat.normalized, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, want, swimTurnSpeed * dt);
            }

            float speed = velocity.magnitude;
            float blend = speed <= swimSpeed
                ? 0.5f * Mathf.Clamp01(speed / Mathf.Max(0.01f, swimSpeed))
                : 0.5f + 0.5f * Mathf.Clamp01((speed - swimSpeed) / Mathf.Max(0.01f, fastSwimSpeed - swimSpeed));
            float v = Mathf.Clamp(velocity.y / Mathf.Max(0.01f, swimSpeed), -1f, 1f);
            if (Mathf.Abs(v) > 0.2f) blend = Mathf.Max(blend, 0.5f);
            SetAnim(HasParam("SwimSpeed") ? "SwimSpeed" : "Speed", blend, dt);
            SetAnim("Vertical", v, dt);
        }

        // Keeps the diver's lowest point at least seabedClearance above whatever is below (terrain, station floor).
        // Swimming mode only. Smooth: rises at a limited speed and simply stops descent at the limit.
        float ApplySeabedClearance(float dt)
        {
            if (!seabedClearanceEnabled) return 0f;
            float floorY;
            if (!TryGetFloorBelow(out floorY)) return 0f;
            float y = transform.position.y;
            float minY = floorY + seabedClearance - diverLowestOffset;
            // never push the diver up into a ceiling (chamber, caves)
            if (Physics.Raycast(transform.position + Vector3.up, Vector3.up, out RaycastHit ceil, 4f, ~0, QueryTriggerInteraction.Ignore) && !ceil.collider.transform.IsChildOf(transform))
                minY = Mathf.Min(minY, ceil.point.y - diverHeadroom);
            float rise = y < minY ? Mathf.Min((minY - y) * clearanceRiseGain, clearanceRiseSpeed) : 0f;
            float allowedDrop = Mathf.Max(0f, y - minY);
            if (velocity.y * dt < -allowedDrop) velocity.y = -allowedDrop / Mathf.Max(dt, 0.0001f);
            return rise;
        }

        bool TryGetFloorBelow(out float floorY)
        {
            floorY = float.NegativeInfinity;
            Vector3 flat = new Vector3(velocity.x, 0f, velocity.z);
            Vector3 a = transform.position + Vector3.up * 1.2f;
            Vector3 b = a + flat * clearanceLookAhead;
            bool found = false;
            foreach (var origin in new[] { a, b })
            {
                int n = Physics.SphereCastNonAlloc(origin, groundProbeRadius, Vector3.down, probeHits, 60f, ~0, QueryTriggerInteraction.Ignore);
                float best = float.MaxValue, y = 0f;
                for (int i = 0; i < n; i++)
                {
                    var h = probeHits[i];
                    if (h.collider.transform.IsChildOf(transform) || h.distance <= 0f) continue;
                    if (h.distance < best) { best = h.distance; y = h.point.y; }
                }
                if (best < float.MaxValue) { floorY = Mathf.Max(floorY, y); found = true; }
            }
            return found;
        }

        // ------------------------------------------------------------ Movement mode (G key)
        void ToggleMovement(bool hasWater, float surface)
        {
            if (Mode != PlayerMode.Diver) { GameplayEvents.ShowMessage("Only the diver can swim."); return; }
            if (Movement == MovementMode.Walking)
            {
                if (!hasWater || surface - transform.position.y < minSwimDepth) { GameplayEvents.ShowMessage("Water is too shallow to swim."); return; }
                ApplyMovement(MovementMode.Swimming);
                GameplayEvents.ShowMessage("Swim mode.");
            }
            else
            {
                if (!HasFloorWithin(maxWalkDrop)) { GameplayEvents.ShowMessage("Floor is too far below - keep swimming."); return; }
                ApplyMovement(MovementMode.Walking);
                GameplayEvents.ShowMessage("Walk mode.");
            }
        }

        bool HasFloorWithin(float dist)
        {
            int n = Physics.RaycastNonAlloc(transform.position + Vector3.up * 0.5f, Vector3.down, probeHits, 0.5f + dist, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!probeHits[i].collider.transform.IsChildOf(transform)) return true;
            return false;
        }

        // ------------------------------------------------------------ Appearance
        public bool TrySetAppearance(PlayerMode mode, out string reason)
        {
            reason = null;
            if (mode == Mode) return true;
            if (mode == PlayerMode.Lab && Movement == MovementMode.Swimming) { reason = "Switch to walk mode first."; return false; }
            ApplyAppearance(mode);
            return true;
        }

        void ApplyAppearance(PlayerMode mode)
        {
            Mode = mode;
            bool lab = mode == PlayerMode.Lab;
            if (labVisual != null) labVisual.SetActive(lab);
            if (diverVisual != null) diverVisual.SetActive(!lab);
            var vis = lab ? labVisual : diverVisual;
            animator = vis != null ? vis.GetComponent<Animator>() : null;
            animParams.Clear();
            if (animator != null)
            {
                animator.applyRootMotion = false;           // the CharacterController owns movement
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                foreach (var p in animator.parameters) animParams.Add(p.name);
                if (HasParam("Swimming")) animator.SetBool("Swimming", Movement == MovementMode.Swimming);
            }
            if (initialised) ModeChanged?.Invoke(mode);
        }

        /// <summary>Respawn helper (oxygen recovery): switches to walking safely. No effect when already walking.</summary>
        public void ForceWalkingForRespawn()
        {
            if (Movement != MovementMode.Walking) ApplyMovement(MovementMode.Walking);
            verticalVelocity = 0f;
        }

        void ApplyMovement(MovementMode m)
        {
            Movement = m;
            bool walk = m == MovementMode.Walking;
            cc.enabled = false;
            cc.height = walk ? labHeight : diverHeight;
            cc.radius = walk ? labRadius : diverRadius;
            cc.center = new Vector3(0f, walk ? labCenterY : diverCenterY, 0f);
            cc.enabled = true;
            velocity = Vector3.zero;
            verticalVelocity = 0f;
            if (animator != null && HasParam("Swimming")) animator.SetBool("Swimming", !walk);
            if (initialised) MovementChanged?.Invoke(m);
        }

        bool HasParam(string n) => animParams.Contains(n);

        void SetAnim(string param, float value, float dt)
        {
            if (animator != null && HasParam(param)) animator.SetFloat(param, value, animatorDamp, dt);
        }
    }
}
