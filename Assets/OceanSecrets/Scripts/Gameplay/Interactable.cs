using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace OceanSecrets.Gameplay
{
    /// <summary>
    /// Reusable base for anything the player can use with E (doors, consoles, collectibles, equipment).
    /// Eligibility (used for BOTH the prompt and the real interaction) = CanInteract + in range + IsAccessible + line of sight.
    /// </summary>
    public class Interactable : MonoBehaviour
    {
        public static readonly List<Interactable> Active = new List<Interactable>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Active.Clear(); }     // safe with "Enter Play Mode: reload domain" disabled

        [SerializeField] string prompt = "Interact";
        public float radius = 2.2f;
        public bool singleUse;
        public bool requireLineOfSight = true;
        public Transform interactionPoint;
        public UnityEvent<PlayerController> onInteract;

        bool used;
        static readonly RaycastHit[] losHits = new RaycastHit[24];

        public Vector3 Point => interactionPoint != null ? interactionPoint.position : transform.position;

        protected virtual void OnEnable() { if (!Active.Contains(this)) Active.Add(this); }
        protected virtual void OnDisable() { Active.Remove(this); }

        public virtual bool CanInteract(PlayerController player) => !(singleUse && used);
        /// <summary>Position/side rule (e.g. "player must be inside the chamber"). Default: no extra rule.</summary>
        public virtual bool IsAccessible(PlayerController player) => true;
        public virtual string GetPrompt(PlayerController player) => prompt;

        /// <summary>Single source of truth for prompt AND interaction.</summary>
        public bool IsEligible(PlayerController player, Vector3 origin)
        {
            if (!CanInteract(player)) return false;
            if (Vector3.Distance(origin, Point) > radius) return false;
            if (!IsAccessible(player)) return false;
            if (requireLineOfSight && !HasLineOfSight(origin, Point, player.transform)) return false;
            return true;
        }

        /// <summary>True when no solid (non-trigger) collider other than 'ignore' lies between origin and target.</summary>
        public static bool HasLineOfSight(Vector3 origin, Vector3 target, Transform ignore, float endTolerance = 0.12f)
        {
            Vector3 d = target - origin;
            float len = d.magnitude;
            if (len < 0.01f) return true;
            int n = Physics.RaycastNonAlloc(origin, d / len, losHits, len, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var h = losHits[i];
                if (ignore != null && h.collider.transform.IsChildOf(ignore)) continue;
                if (h.distance < len - endTolerance) return false;
            }
            return true;
        }

        public void Interact(PlayerController player)
        {
            if (!CanInteract(player) || !IsAccessible(player)) return;
            used = true;
            OnInteract(player);
            onInteract?.Invoke(player);
        }

        protected virtual void OnInteract(PlayerController player) { }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(Point, radius);
        }
    }
}
