using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GE.Survival.Core
{
    [Serializable]
    public sealed class SootSettings
    {
        [Tooltip("Soot covered by new snow in one game day of anything but a blizzard (1 = a full black mark gone). 0 = never fades")] public float fadeCalmDay = 0.33f;
        [Tooltip("The same in one game day of blizzard. 0 = never fades")] public float fadeBlizzardDay = 0.33f; // the Lead 12-30: the crash must still read after an ordinary week (a stand-in he tunes)
        [Tooltip("Snow this deep holds the soot: taking it away takes the soot with it, m")] public float deepM = 0.05f;
        [Tooltip("The darkest tone: how much of the snow's own white the blackest soot hides, 0..1 (0.93 read as an ink blot)")] public float dark = 0.86f;
        [Tooltip("How uneven full soot is: the palest flecks in the middle of a mark keep this much of the soot off, 0..1")] public float uneven = 0.45f;
        [Tooltip("How strong soot is on bare ground (charred earth), a share of its strength on snow, 0..1. 0 = bare ground keeps its own look")] public float onBare = 0.5f;
        [Tooltip("Full soot's colour: a cold grey-black, never pure black")] public Color colour = new Color(0.115f, 0.12f, 0.132f);
        [Tooltip("The fine cells give way to the coarse far ones between these distances from the camera, m")] public Vector2 farM = new Vector2(60f, 100f);
    }

    // SOOT-1 (the director, 12-29: "I want the dark patch from the wreck and the ash to be same effect on the snow. So it is not a new mesh but more of shader").
    // Soot lies on the snow as a number, no mesh: 0 clean, 1 fully black, up to 4 where it must last (what is over 1 looks the same and takes longer to be covered).
    // THE ONE CALL: SnowSoot.Add(place, radius in m, amount). It adds up: many small calls darken slowly. One call never brings a cell over 1, or over its own
    // amount when that is more (the crash's 4). It works anywhere on the land and at any time after the land is made; false = the switch is off or there is no land.
    // Its cells are 0.25 m, kept in 32 m tiles, only where there is soot. The snow's shader (GroundVertexLit) draws them near him; 4 m averages stand for them far off.
    // Behind snow.soot, off: nothing is kept, drawn or saved.
    public static class SnowSoot
    {
        public static bool On;
        public static SootSettings S = new SootSettings();
        public const float Cell = 0.25f, Most = 4f; public const int TileN = 128;      // 32 m
        const int Slots = 16, NearN = TileN * Slots;                                    // the near picture: 512 m, wrapped round
        const float FarCell = 4f; const int Block = 16, FarN = 512, PerTile = TileN / Block; // the far picture: 2 km
        const float One = 64f;                                                          // a byte's 64 = soot 1
        const string Key = "soot";

        sealed class Tile { public int X, Z; public readonly byte[] A = new byte[TileN * TileN]; public readonly byte[] Far = new byte[PerTile * PerTile]; public bool Dirty; }
        static readonly Dictionary<(int, int), Tile> tiles = new Dictionary<(int, int), Tile>(); static readonly List<(int, int)> gone = new List<(int, int)>();
        static GroundData data; static bool hooked, loading; static float faded; static System.Random rnd = new System.Random(5);
        static readonly HashSet<(int, int)> stale = new HashSet<(int, int)>(); static readonly (int, int)[] inSlot = new (int, int)[Slots * Slots]; static readonly bool[] slotFull = new bool[Slots * Slots];
        static Texture2D near, stage, far; static byte[] farA; static (int, int) mid; static Vector2Int farMid; static bool farDirty; static float farAt;
        static readonly int idOn = Shader.PropertyToID("_GE_Soot"), idWin = Shader.PropertyToID("_GE_SootWin"), idFarWin = Shader.PropertyToID("_GE_SootFarWin"), idCol = Shader.PropertyToID("_GE_SootCol"), idBare = Shader.PropertyToID("_GE_SootBare"), idNear = Shader.PropertyToID("_GE_SootNear"), idFar = Shader.PropertyToID("_GE_SootFar");
        public static int Tiles => tiles.Count; public static float LastMs { get; private set; } public static int LastSaveBytes { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { Unhook(); data = null; Clear(); DropPictures(); }

        // the land was made anew: clean snow
        public static void Begin(GroundData d) { Unhook(); data = d; Clear(); if (On) Hook(); }
        static void Clear() { tiles.Clear(); stale.Clear(); faded = 0f; loading = false; rnd = new System.Random(5); for (int i = 0; i < slotFull.Length; i++) if (slotFull[i]) stale.Add(inSlot[i]); farDirty = true; }
        static void Hook() { if (hooked || data == null) return; hooked = true; data.PageExported += PageOut; data.PageImported += PageIn; data.Reloading += Reload; data.SnowTaken += Taken; }
        static void Unhook() { if (!hooked) return; hooked = false; data.PageExported -= PageOut; data.PageImported -= PageIn; data.Reloading -= Reload; data.SnowTaken -= Taken; }

        static int G(float w) => Mathf.RoundToInt(w / Cell);
        static int Div(int g) => g >= 0 ? g / TileN : -((-g + TileN - 1) / TileN);
        static Tile At(int tx, int tz, bool make)
        {
            if (tiles.TryGetValue((tx, tz), out var t) || !make) return t;
            return tiles[(tx, tz)] = new Tile { X = tx, Z = tz };
        }

        /// <summary>Soot onto the snow round a place: full to half the radius, thinning out to nothing at it. amount: 1 = fully black; more (to 4) looks the same and lasts longer; small ones add up</summary>
        public static bool Add(Vector3 place, float radius, float amount)
        {
            if (!On || data == null || !(amount > 0f) || !(radius > 0f)) return false; Hook();
            radius = Mathf.Max(radius, Cell); float most = Mathf.Min(Most, Mathf.Max(1f, amount)) * One; amount = Mathf.Min(amount, Most) * One;
            int x0 = G(place.x - radius), x1 = G(place.x + radius), z0 = G(place.z - radius), z1 = G(place.z + radius);
            for (int tz = Div(z0); tz <= Div(z1); tz++) for (int tx = Div(x0); tx <= Div(x1); tx++)
            {
                Tile t = null;
                for (int gz = Mathf.Max(z0, tz * TileN); gz <= Mathf.Min(z1, tz * TileN + TileN - 1); gz++) for (int gx = Mathf.Max(x0, tx * TileN); gx <= Mathf.Min(x1, tx * TileN + TileN - 1); gx++)
                {
                    float dx = gx * Cell - place.x, dz = gz * Cell - place.z, k = Mathf.Sqrt(dx * dx + dz * dz) / radius; if (k >= 1f) continue;
                    float f = Mathf.Clamp01((1f - k) * 2f); f = f * f * (3f - 2f * f);
                    int add = Mathf.FloorToInt(amount * f + (float)rnd.NextDouble()); if (add <= 0) continue; // a part of a step falls as a whole step here and there, so small calls add up right
                    t ??= At(tx, tz, true); int n = (gz - tz * TileN) * TileN + gx - tx * TileN, was = t.A[n]; int now = Mathf.Max(was, Mathf.Min(255, Mathf.Min(Mathf.RoundToInt(most), was + add))); if (now != was) { t.A[n] = (byte)now; t.Dirty = true; }
                }
            }
            return true;
        }
        /// <summary>The soot at a place, 0 to 4 (gates, tests)</summary>
        public static float Read(float x, float z) { int gx = G(x), gz = G(z), tx = Div(gx), tz = Div(gz); var t = At(tx, tz, false); return t == null ? 0f : t.A[(gz - tz * TileN) * TileN + gx - tx * TileN] / One; }

        // snow taken at one snow point (dug, shovelled): its soot goes with it
        static void Taken(int i, int j, float m)
        {
            if (tiles.Count == 0 || m < 0.002f) return; float keep = 1f - Mathf.Clamp01(m / Mathf.Max(0.005f, S.deepM)); int cx = G(data.Origin.x + i * data.Cell), cz = G(data.Origin.y + j * data.Cell);
            for (int gz = cz - 1; gz <= cz + 1; gz++) for (int gx = cx - 1; gx <= cx + 1; gx++)
            {
                int tx = Div(gx), tz = Div(gz); var t = At(tx, tz, false); if (t == null) continue; int n = (gz - tz * TileN) * TileN + gx - tx * TileN; if (t.A[n] == 0) continue;
                t.A[n] = (byte)(t.A[n] * (gx == cx && gz == cz ? keep : (1f + keep) * 0.5f)); t.Dirty = true;
            }
        }

        // new snow covers it: `soot` = how much of it since the last call (a day's share times the row). Every tile there is, near him or not
        public static void Cover(float soot)
        {
            if (!On || !(soot > 0f)) return; faded += soot * One; int step = Mathf.FloorToInt(faded); if (step < 1) return; faded -= step; gone.Clear();
            foreach (var kv in tiles)
            {
                var a = kv.Value.A; bool any = false; for (int n = 0; n < a.Length; n++) if (a[n] != 0) { int v = a[n] - step; a[n] = v > 0 ? (byte)v : (byte)0; any |= v > 0; }
                kv.Value.Dirty = true; if (!any) gone.Add(kv.Key);
            }
            foreach (var k in gone) { tiles.Remove(k); stale.Add(k); farDirty = true; }
        }

        // ---- the save: everything in one lump on one ground page (the first the save reads), so soot far from him is never lost ----
        static bool put;
        static void PageOut(GroundData.Page p, int i0, int j0)
        {
            if (!data.SaveExport) { put = false; return; } if (i0 == 0 && j0 == 0) put = false; if (put || tiles.Count == 0) return; put = true;
            using var ms = new MemoryStream(); using (var w = new BinaryWriter(ms))
            {
                w.Write(1); w.Write(faded); w.Write(tiles.Count);
                foreach (var kv in tiles)
                {   // only the box of it that holds soot
                    var a = kv.Value.A; int x0 = TileN, x1 = -1, z0 = TileN, z1 = -1; for (int n = 0; n < a.Length; n++) if (a[n] != 0) { int x = n % TileN, z = n / TileN; x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); z0 = Mathf.Min(z0, z); z1 = Mathf.Max(z1, z); }
                    if (x1 < 0) { x0 = z0 = 0; } w.Write(kv.Key.Item1); w.Write(kv.Key.Item2); w.Write((byte)x0); w.Write((byte)z0); w.Write((byte)(x1 - x0 + 1)); w.Write((byte)(x1 < 0 ? 0 : z1 - z0 + 1)); if (x1 >= 0) for (int z = z0; z <= z1; z++) w.Write(a, z * TileN + x0, x1 - x0 + 1);
                }
            }
            var b = ms.ToArray(); var f = new float[1 + (b.Length + 2) / 3]; f[0] = b.Length; for (int k = 0; k < b.Length; k++) f[1 + k / 3] += b[k] * (k % 3 == 0 ? 1f : k % 3 == 1 ? 256f : 65536f); // three bytes a float: whole numbers it holds exactly
            LastSaveBytes = f.Length * 4; p.Extra ??= new Dictionary<string, float[]>(); p.Extra[Key] = f; p.Changed = true;
        }
        static void Reload() { Clear(); loading = true; }
        static void PageIn(GroundData.Page p, int i0, int j0)
        {
            if (p.Extra == null || !p.Extra.TryGetValue(Key, out var f)) return; p.Extra.Remove(Key); if (!loading) return; loading = false;
            var b = new byte[(int)f[0]]; for (int k = 0; k < b.Length; k++) b[k] = (byte)((int)f[1 + k / 3] >> (8 * (k % 3)));
            using var r = new BinaryReader(new MemoryStream(b)); if (r.ReadInt32() != 1) return; faded = r.ReadSingle(); int c = r.ReadInt32();
            for (int k = 0; k < c; k++) { var t = At(r.ReadInt32(), r.ReadInt32(), true); int x0 = r.ReadByte(), z0 = r.ReadByte(), w = r.ReadByte(), h = r.ReadByte(); for (int z = z0; z < z0 + h; z++) r.Read(t.A, z * TileN + x0, w); t.Dirty = true; }
        }

        // ---- the pictures the snow's shader reads ----
        // once a frame (OneRig): the ground as it is now, where the picture's middle is, the share of a game day since the last call and the weather
        public static void Tick(Vector3 focus, float days, bool blizzard)
        {
            if (!On) { if (near) { DropPictures(); Unhook(); Clear(); } return; }
            if (data == null) return; Hook(); long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            Cover(days * (blizzard ? S.fadeBlizzardDay : S.fadeCalmDay));
            Pictures(focus); LastMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000f / System.Diagnostics.Stopwatch.Frequency;
        }
        static int Wrap(int a) => ((a % Slots) + Slots) % Slots;
        static void Pictures(Vector3 focus)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            if (!near)
            {
                if (tiles.Count == 0) return; // nothing to draw yet
                near = new Texture2D(NearN, NearN, TextureFormat.R8, false, true) { name = "soot near", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear }; near.SetPixelData(new byte[NearN * NearN], 0); near.Apply(false, true);
                stage = new Texture2D(TileN, TileN, TextureFormat.R8, false, true) { name = "soot tile" }; far = new Texture2D(FarN, FarN, TextureFormat.R8, false, true) { name = "soot far", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; farA = new byte[FarN * FarN];
                Array.Clear(slotFull, 0, slotFull.Length); stale.Clear(); foreach (var t in tiles.Values) t.Dirty = true; mid = (int.MinValue, 0); farDirty = true; farAt = -9f;
            }
            var m = (Div(G(focus.x)), Div(G(focus.z)));
            foreach (var t in tiles.Values) if (t.Dirty) { t.Dirty = false; stale.Add((t.X, t.Z)); Coarse(t); farDirty = true; }
            if (m != mid) { mid = m; for (int z = -Slots / 2; z < Slots / 2; z++) for (int x = -Slots / 2; x < Slots / 2; x++) { var k = (m.Item1 + x, m.Item2 + z); int s = Wrap(k.Item2) * Slots + Wrap(k.Item1); if (inSlot[s] != k && slotFull[s] || tiles.ContainsKey(k) && !(slotFull[s] && inSlot[s] == k)) stale.Add(k); } }
            foreach (var k in stale)
            {
                if (k.Item1 < m.Item1 - Slots / 2 || k.Item1 >= m.Item1 + Slots / 2 || k.Item2 < m.Item2 - Slots / 2 || k.Item2 >= m.Item2 + Slots / 2) continue; int sx = Wrap(k.Item1), sz = Wrap(k.Item2); bool has = tiles.TryGetValue(k, out var t);
                stage.SetPixelData(has ? t.A : clean, 0); stage.Apply(false, false); Graphics.CopyTexture(stage, 0, 0, 0, 0, TileN, TileN, near, 0, 0, sx * TileN, sz * TileN); inSlot[sz * Slots + sx] = k; slotFull[sz * Slots + sx] = has;
            }
            stale.Clear();
            var fm = new Vector2Int(Mathf.RoundToInt(focus.x / 256f) * 64, Mathf.RoundToInt(focus.z / 256f) * 64);
            if (fm != farMid || farDirty && Time.unscaledTime - farAt > 0.5f)
            {
                farMid = fm; farDirty = false; farAt = Time.unscaledTime; Array.Clear(farA, 0, farA.Length); int bx = fm.x - FarN / 2, bz = fm.y - FarN / 2;
                foreach (var t in tiles.Values) for (int z = 0; z < PerTile; z++) for (int x = 0; x < PerTile; x++) { int fx = t.X * PerTile + x - bx, fz = t.Z * PerTile + z - bz; if (fx > 0 && fz > 0 && fx < FarN - 1 && fz < FarN - 1) farA[fz * FarN + fx] = t.Far[z * PerTile + x]; }
                far.SetPixelData(farA, 0); far.Apply(false, false);
            }
            // a cell's value sits at its own place (its number times 0.25 m); the picture reads it at its texel's middle
            float half = (Slots / 2 - 1) * TileN * Cell, midX = m.Item1 * TileN * Cell, midZ = m.Item2 * TileN * Cell, u = 1f / (NearN * Cell);
            Shader.SetGlobalTexture(idNear, near); Shader.SetGlobalTexture(idFar, far); Shader.SetGlobalVector(idWin, new Vector4(midX, midZ, half, u)); // the near picture is trusted this far from its middle
            Shader.SetGlobalVector(idFarWin, new Vector4((farMid.x - FarN / 2) * FarCell - Cell * 0.5f, (farMid.y - FarN / 2) * FarCell - Cell * 0.5f, 1f / (FarN * FarCell), Mathf.Clamp01(S.uneven)));
            Shader.SetGlobalFloat(idBare, Mathf.Clamp01(S.onBare)); var c = S.colour.linear; Shader.SetGlobalVector(idCol, new Vector4(c.r, c.g, c.b, Mathf.Clamp01(S.dark))); Shader.SetGlobalVector(idOn, new Vector4(tiles.Count > 0 ? 1f : 0f, 255f / One, S.farM.x, Mathf.Max(S.farM.x + 1f, S.farM.y)));
        }
        static readonly byte[] clean = new byte[TileN * TileN];
        static void Coarse(Tile t)
        {
            for (int z = 0; z < PerTile; z++) for (int x = 0; x < PerTile; x++) { int sum = 0; for (int j = 0; j < Block; j++) { int n = (z * Block + j) * TileN + x * Block; for (int i = 0; i < Block; i++) sum += Mathf.Min((int)One, t.A[n + i]); } t.Far[z * PerTile + x] = (byte)Mathf.RoundToInt(sum * 255f / (One * Block * Block)); }
        }
        static void DropPictures()
        {
            Shader.SetGlobalVector(idOn, Vector4.zero); foreach (var x in new[] { near, stage, far }) if (x) { if (Application.isPlaying) UnityEngine.Object.Destroy(x); else UnityEngine.Object.DestroyImmediate(x); } near = stage = far = null;
        }
    }
}
