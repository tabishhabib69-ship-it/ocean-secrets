using OceanSecrets.Environment;
using UnityEngine;

namespace OceanSecrets.Gameplay
{
    /// <summary>Where the player currently is (independent from appearance and movement mode).</summary>
    public enum PlayerEnvironment { DryStation, DryAirlock, FloodedAirlock, OpenOcean }

    /// <summary>
    /// Authoritative environment query: "is there water here, where is its surface, which environment is this?".
    /// (EnvironmentZone only supplies the static zone volumes used by Evaluate; it keeps no player state.)
    /// </summary>
    public static class WaterEnvironment
    {
        public static AirlockController Chamber;
        public static float OceanSurfaceY = 30f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Chamber = null; OceanSurfaceY = 30f; }   // safe with "Enter Play Mode: reload domain" disabled

        /// <summary>Returns true when water exists at p (p should be roughly chest height).</summary>
        public static bool TryGetSurface(Vector3 p, out float surfaceY, out PlayerEnvironment env)
        {
            surfaceY = float.NegativeInfinity;
            if (Chamber != null && Chamber.Contains(p))
            {
                bool wet = Chamber.WaterLevel > Chamber.floorY + 0.05f;
                env = wet ? PlayerEnvironment.FloodedAirlock : PlayerEnvironment.DryAirlock;
                if (wet) surfaceY = Chamber.WaterLevel;
                return wet;
            }
            var state = EnvironmentZone.Evaluate(p, OceanSurfaceY);
            if (state == EnvironmentState.DryInterior || state == EnvironmentState.Airlock)
            {
                env = PlayerEnvironment.DryStation;
                return false;
            }
            env = PlayerEnvironment.OpenOcean;
            if (p.y < OceanSurfaceY) { surfaceY = OceanSurfaceY; return true; }
            return false;
        }
    }
}
