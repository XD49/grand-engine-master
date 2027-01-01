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

    // WIND BY PLACE (the Lead 1 Jan, switch wind.by_place, OFF = the world's one wind everywhere, as before): the world's night wind is less at some places (the starting zone).
    // A property of the PLACE: no player in it. The night climbs there to the place's own strength in the same time as the world's climbs to its own, so nothing is capped and the gusts stay.
    // NOT in it: LocalWinds (the searcher's downwash), which the cold does not read.
    public sealed class CalmPlace
    {
        /// <summary>Lasting, one of its kind in the world ("start")</summary>
        public string Id = "";
        /// <summary>Its middle, in the world</summary>
        public Vector3 At;
        /// <summary>The place's night wind holds within FullM of the middle, flat; over EdgeM more it rises to the world's, m</summary>
        public float FullM = 400f, EdgeM = 200f;
        /// <summary>The night's wind there, m/s in the open (never over the world's own)</summary>
        public float NightMs = 2f;
        /// <summary>1 = in it, 0 = out of it</summary>
        public float Share(Vector3 place) { float x = place.x - At.x, z = place.z - At.z; return 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((Mathf.Sqrt(x * x + z * z) - FullM) / Mathf.Max(1f, EdgeM))); }
    }

    /// <summary>The night's weather ahead at a PLACE (no player in it). Asked only with wind.by_place on. It only reads: asked again in the same frame it answers the same</summary>
    public interface ITonightAtPlace
    {
        /// <summary>The wind in the open at the place, m/s, and the snow, cm/h, so many seconds from now. False: not known ahead</summary>
        bool AheadAt(Vector3 place, float inS, out float windMs, out float fallCmH);
        /// <summary>The place's full night wind, m/s. WATCH THIS beside the wind now: by day it can change (a calm place comes, goes or gets another strength) while the wind now stays as it is</summary>
        float NightMsAt(Vector3 place);
    }

    public static class PlaceWind
    {
        /// <summary>The switch wind.by_place (my-switches.csv), off by default</summary>
        public static bool On;
        static readonly List<CalmPlace> all = new List<CalmPlace>();
        public static IReadOnlyList<CalmPlace> All => all;
        /// <summary>One record for each Id: another one under the same Id takes its place</summary>
        public static void Add(CalmPlace c) { if (c == null) return; if (!string.IsNullOrEmpty(c.Id)) all.RemoveAll(x => x != c && x.Id == c.Id); if (!all.Contains(c)) all.Add(c); }
        public static void Remove(CalmPlace c) { all.Remove(c); }
        public static CalmPlace Of(string id) { foreach (var c in all) if (c.Id == id) return c; return null; }

        static float climb, worldNightMs; static int saidAt = -10;
        /// <summary>The scene that makes the night's wind says each frame how far it has climbed (0..1) and the world's night wind, m/s. Not said for two frames = no night wind blows</summary>
        public static void Night(float climb01, float worldMs) { climb = Mathf.Clamp01(climb01); worldNightMs = worldMs; saidAt = Time.frameCount; }
        /// <summary>How far the night's wind has climbed now, 0..1</summary>
        public static float Climb => Time.frameCount - saidAt > 2 ? 0f : climb;
        /// <summary>The night wind of a place, m/s, where the world's is worldNight</summary>
        public static float NightAt(Vector3 place, float worldNight) { float ms = worldNight; foreach (var c in all) ms = Mathf.Min(ms, Mathf.Lerp(worldNight, Mathf.Min(worldNight, c.NightMs), c.Share(place))); return ms; }
        /// <summary>The wind at a place in the open now, m/s, where the world's own wind now is worldMs</summary>
        public static float At(Vector3 place, float worldMs) => At(place, worldMs, Climb, worldNightMs);
        /// <summary>The same with the night's wind climbed this far (0..1) to this world's night wind, m/s</summary>
        public static float At(Vector3 place, float worldMs, float climb01, float worldNight) => !On || climb01 <= 0f || all.Count == 0 ? worldMs : Mathf.Max(0f, worldMs + climb01 * (NightAt(place, worldNight) - worldNight));
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { On = false; all.Clear(); climb = worldNightMs = 0f; saidAt = -10; }
    }
}
