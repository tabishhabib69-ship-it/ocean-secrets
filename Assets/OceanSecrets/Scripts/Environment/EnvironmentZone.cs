using System;
using System.Collections.Generic;
using UnityEngine;

namespace OceanSecrets.Environment
{
    /// <summary>
    /// Environment state identifiers used by the visual system now and by the
    /// player / oxygen systems later.
    /// AboveWater   : camera/player is above the ocean surface.
    /// Underwater   : outside the station (or in the flooded vestibule). Swimming + oxygen use belong here.
    /// DryInterior  : inside the pressurised station. No swimming, no oxygen use.
    /// Airlock      : controlled transition chamber between DryInterior and Underwater.
    /// </summary>
    public enum EnvironmentState
    {
        AboveWater = 0,
        Underwater = 1,
        DryInterior = 2,
        Airlock = 3
    }

    /// <summary>
    /// Axis-aligned trigger volume that marks an area of the world as a given
    /// <see cref="EnvironmentState"/>. It keeps NO player state: the player environment is resolved by
    /// <c>OceanSecrets.Gameplay.WaterEnvironment</c> (which calls <see cref="Evaluate"/>), and the camera atmosphere by
    /// <c>UnderwaterAtmosphereController</c>. Works in edit mode (for visuals) through <see cref="Evaluate"/>.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(BoxCollider))]
    public class EnvironmentZone : MonoBehaviour
    {
        public EnvironmentState zoneState = EnvironmentState.DryInterior;
        public string zoneId = "Zone";
        [Tooltip("Higher priority wins where zones overlap.")]
        public int priority = 0;

        static readonly List<EnvironmentZone> s_All = new List<EnvironmentZone>();

        BoxCollider m_Box;

        public BoxCollider Box
        {
            get
            {
                if (m_Box == null) m_Box = GetComponent<BoxCollider>();
                return m_Box;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            s_All.Clear();
        }

        void Reset()
        {
            Box.isTrigger = true;
        }

        void OnEnable()
        {
            if (!s_All.Contains(this)) s_All.Add(this);
        }

        void OnDisable()
        {
            s_All.Remove(this);
        }

        /// <summary>True when the world position lies inside this zone's box.</summary>
        public bool Contains(Vector3 worldPos)
        {
            var b = Box;
            if (b == null || !b.enabled) return false;
            return b.bounds.Contains(worldPos);
        }

        /// <summary>
        /// Resolve the environment state at a world position (camera or player).
        /// Highest-priority overlapping zone wins; otherwise Underwater below the
        /// surface and AboveWater above it.
        /// </summary>
        public static EnvironmentState Evaluate(Vector3 worldPos, float waterLevel)
        {
            EnvironmentZone best = null;
            for (int i = 0; i < s_All.Count; i++)
            {
                var z = s_All[i];
                if (z == null || !z.Contains(worldPos)) continue;
                if (best == null || z.priority > best.priority) best = z;
            }
            if (best != null) return best.zoneState;
            return worldPos.y > waterLevel ? EnvironmentState.AboveWater : EnvironmentState.Underwater;
        }

        void OnDrawGizmos()
        {
            var b = Box;
            if (b == null) return;
            Color c;
            switch (zoneState)
            {
                case EnvironmentState.DryInterior: c = new Color(1f, 0.85f, 0.2f, 1f); break;
                case EnvironmentState.Airlock: c = new Color(0.2f, 1f, 0.4f, 1f); break;
                case EnvironmentState.AboveWater: c = new Color(1f, 1f, 1f, 1f); break;
                default: c = new Color(0.1f, 0.6f, 1f, 1f); break;
            }
            Gizmos.color = new Color(c.r, c.g, c.b, 0.9f);
            Gizmos.DrawWireCube(b.bounds.center, b.bounds.size);
        }
    }
}
