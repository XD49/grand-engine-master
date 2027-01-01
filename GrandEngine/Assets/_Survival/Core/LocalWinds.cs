using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Core
{
    // WIND ONE FORCE (the director 1 Jan: the wind is one force in the game). The world's own wind stays SnowRig.WindToward and Weather.WindMs; this is every wind that something in the world makes at a place.
    // WORLD STATE: no player and no camera in it. Whoever makes one adds its record, moves it each frame and takes it away when it stops; whoever needs the wind (the snow's look, a fire, the cold, the swarm) reads it here.

    /// <summary>Outward = a downwash: out from under the source along the ground, strongest at the rim</summary>
    public enum WindShape { Outward }

    public sealed class LocalWind
    {
        /// <summary>Lasting, one of its kind in the world ("searcher/1/2")</summary>
        public string Id = "";
        public WindShape Shape;
        /// <summary>The source, in the world</summary>
        public Vector3 At;
        /// <summary>From under the source to the ring where its wind is strongest, m</summary>
        public float RadiusM = 6f;
        /// <summary>Along the ground at that ring, m/s. The source lowers it itself with its height: nothing that reads it does that again</summary>
        public float Ms = 14f;
        /// <summary>The source over the ground, m (0 = not said)</summary>
        public float HeightM;
        /// <summary>The snow thrown up at the ring stands full while the source is this low, m, and is at its lowest from that height on, m. 0 = one radius and three</summary>
        public float FullWallM, LowWallM;
        /// <summary>1 = the source is low, the snow at its ring stands full; 0 = it is high; 1 as well when it does not say its height</summary>
        public float Low { get { if (HeightM <= 0f) return 1f; float a = FullWallM > 0f ? FullWallM : RadiusM, b = LowWallM > 0f ? LowWallM : 3f * RadiusM; return b <= a ? (HeightM <= a ? 1f : 0f) : 1f - Mathf.Clamp01((HeightM - a) / (b - a)); } }
        /// <summary>Its wind at a place in the open, m/s along the ground (world x and z). Nothing past three radii</summary>
        public Vector2 Over(Vector3 place)
        {
            var d = new Vector2(place.x - At.x, place.z - At.z); float r = d.magnitude, k = r / Mathf.Max(0.1f, RadiusM); if (k >= 3f || r <= 0.01f) return Vector2.zero;
            return d / r * (Ms * Mathf.SmoothStep(0f, 1f, (k - 0.2f) / 0.8f) * (1f - Mathf.SmoothStep(0f, 1f, (k - 1f) / 2f)));
        }
    }

    public static class LocalWinds
    {
        static readonly List<LocalWind> all = new List<LocalWind>();
        public static IReadOnlyList<LocalWind> All => all;
        /// <summary>One record for each Id: another one under the same Id takes its place</summary>
        public static void Add(LocalWind w) { if (w == null) return; if (!string.IsNullOrEmpty(w.Id)) all.RemoveAll(x => x != w && x.Id == w.Id); if (!all.Contains(w)) all.Add(w); }
        public static void Remove(LocalWind w) { all.Remove(w); }
        public static LocalWind Of(string id) { foreach (var w in all) if (w.Id == id) return w; return null; }
        /// <summary>All of them together at a place in the open, m/s along the ground. The world's own wind is not in it, nor what a wall keeps off</summary>
        public static Vector2 Over(Vector3 place) { var s = Vector2.zero; foreach (var w in all) s += w.Over(place); return s; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { all.Clear(); }
    }
}
