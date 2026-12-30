using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEngine;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.FireSootRows))]

namespace GE.Survival.FireScene
{
    // SOOT-1, the fire's writer: a fire darkens the snow round it. It keeps no marks and draws nothing: it only calls the soot layer.
    // Two sources: every minute a fire burns (FirePits.BurnS near him, the frozen page's own times while he was away),
    // and the wood that has burnt right through (AshOut).
    // A burning stick that lies alone (a dropped torch) leaves one small mark and nothing more.
    // Soot shows on snow only, and a fire melts its own hole: so a fire's soot follows the edge of its hole (the pit's R). It is full at the
    // edge and thins out over edgeM beyond it, ragged, a little further downwind. As the hole grows the ring goes out with it: the snow just
    // past the new edge is brought up to the fire's full tone. What lies inside the hole is on bare ground.
    [Serializable]
    public sealed class FireSootSettings
    {
        public float perMin = 0.1f;
        // the darkest a ring gets, however long its fire burns (1 = the full look; 4 = as much as the layer holds)
        public float most = 4f;
        public float fullKg = 12f;
        public float edgeM = 0.8f;
        public float ragged = 0.35f;
        public float downwind = 0.3f;
        public float ashM = 0.4f;
        public float stick = 1.5f;
        public float stickM = 0.5f;
    }

    static class FireSootRows
    {
        static void Rows()
        {
            SheetRows.Where<FireSootSettings>(() => new[] { FireSoot.S });
            SheetRows.H<FireSootSettings>("fire.soot_per_min", s => s.perMin, (s, v) => s.perMin = v);
            SheetRows.H<FireSootSettings>("fire.soot_most", s => s.most, (s, v) => s.most = v);
            SheetRows.H<FireSootSettings>("fire.soot_full_kg", s => s.fullKg, (s, v) => s.fullKg = v);
            SheetRows.H<FireSootSettings>("fire.soot_edge_m", s => s.edgeM, (s, v) => s.edgeM = v);
            SheetRows.H<FireSootSettings>("fire.soot_ragged", s => s.ragged, (s, v) => s.ragged = v);
            SheetRows.H<FireSootSettings>("fire.soot_downwind", s => s.downwind, (s, v) => s.downwind = v);
            SheetRows.H<FireSootSettings>("fire.soot_ash_m", s => s.ashM, (s, v) => s.ashM = v);
            SheetRows.H<FireSootSettings>("fire.soot_stick", s => s.stick, (s, v) => s.stick = v);
            SheetRows.H<FireSootSettings>("fire.soot_stick_m", s => s.stickM, (s, v) => s.stickM = v);
        }
    }

    // the counting, no scene in it (tested alone): the fire goes in, marks come out
    public sealed class FireSootCount
    {
        // small amounts wait until they are worth a mark, so the layer need not hold hundredths
        const float Least = 0.05f;
        const float JoinM = 1f;

        sealed class Spot
        {
            public Vector2 At;
            public float Kg;
        }
        sealed class Fire
        {
            public float DoneS;
            // its tone so far (1 = the full look), and the tone and the hole at the last painting
            public float Tone;
            public float Painted;
            public float PaintedR;
            // more than one stick has burnt here
            public bool Real;
            public float StickR;
            // what each cell of the soot layer has had from it
            public readonly Dictionary<(int, int), float> Told = new Dictionary<(int, int), float>();
        }

        readonly FireSootSettings set;
        // place, radius, amount (1 = the full look)
        readonly Action<Vector2, float, float> add;
        // the soot that lies at a cell now; not given: what was told
        readonly Func<Vector2, float> lies;
        readonly Dictionary<FirePits.Pit, Fire> fires = new Dictionary<FirePits.Pit, Fire>();
        readonly List<Spot> spots = new List<Spot>();
        // where the wind blows to, its length 0 to 1 = calm to full lean
        public Vector2 Wind;
        // the sticks that have lain burning alone
        readonly HashSet<int> alone = new HashSet<int>();
        // the sticks that have burnt in his hand and lie nowhere yet, and where each was at the last look
        readonly Dictionary<int, Vector3> torches = new Dictionary<int, Vector3>();

        public FireSootCount(FireSootSettings set, Action<Vector2, float, float> add, Func<Vector2, float> lies = null)
        {
            this.set = set;
            this.add = add;
            this.lies = lies;
        }

        // what has burnt until now is not told (the start, and a load: the soot it left is in the save)
        public void From(WoodFire w)
        {
            fires.Clear();
            spots.Clear();
            torches.Clear();
            foreach (var p in w.Pits.Pits)
            {
                var f = fires[p] = new Fire { DoneS = p.BurnS, Tone = p.BurnS / 60f * set.perMin };
                Paint(f, p.At, p.R, false);
            }
        }

        public void Look(WoodFire w)
        {
            foreach (var pit in w.Pits.Pits)
            {
                if (!fires.TryGetValue(pit, out var f)) fires[pit] = f = new Fire();
                WoodPiece lone = null;
                foreach (var g in w.Groups)
                {
                    if (!pit.Live || g.Held || g.Kw <= 0f || (Flat(g.At) - pit.At).magnitude > pit.R + 0.5f) continue;
                    var stick = g.Pieces == 1 ? Lone(w, g) : null;
                    if (stick == null) f.Real = true;
                    else lone = stick;
                }
                float burnt = pit.BurnS - f.DoneS;
                if (!f.Real)
                {
                    if (lone == null) continue;
                    f.DoneS = pit.BurnS;
                    // once; and again where its hole has grown out to the mark. A mark is full to half its radius: that much lies past the hole
                    if (!alone.Add(lone.Id) && pit.R < 0.7f * f.StickR) continue;
                    f.StickR = Mathf.Max(set.stickM, 2f * pit.R);
                    add(pit.At, f.StickR, set.stick);
                    continue;
                }
                f.DoneS = pit.BurnS;
                f.Tone += burnt / 60f * set.perMin;
                if (f.Tone - f.Painted >= Least || pit.R - f.PaintedR >= 0.5f * SnowSoot.Cell && f.Painted > 0f) Paint(f, pit.At, pit.R, true);
            }
            foreach (var p in w.Pieces) Stub(w, p);
        }

        // A torch burnt down to the hand and let go is dead wood: no flame of it ever lies on the snow to be seen above.
        // It leaves the same mark as one put down alight, once, where its charred end lies
        void Stub(WoodFire w, WoodPiece p)
        {
            if (p.Kind != "stick") return;
            if (p.Held)
            {
                if (Hot(p) || torches.ContainsKey(p.Id)) torches[p.Id] = p.Mid;
                return;
            }
            if (!torches.TryGetValue(p.Id, out var was)) return;
            torches[p.Id] = p.Mid;
            // on his back, in the air, or still alight: later
            if (p.Carried || (p.Mid - was).magnitude > 0.02f || Hot(p)) return;
            torches.Remove(p.Id);
            float kg = 0f;
            float kg0 = 0f;
            var at = Vector2.zero;
            foreach (var g in p.S)
            {
                kg += g.Kg;
                kg0 += g.Kg0;
                at += Flat(g.At) * g.Kg;
            }
            // most of it is still there: a stick the wind blew out, not a torch at its end
            if (kg <= 0f || kg > 0.5f * kg0 || alone.Contains(p.Id)) return;
            at /= kg;
            // laid in a fire it is that fire's wood
            foreach (var g in w.Groups) if (!g.Held && g.Kw > 0f && (Flat(g.At) - at).magnitude < g.Radius + 0.5f) return;
            add(at, set.stickM, set.stick);
        }

        // the only burning piece there, if it is a stick
        static WoodPiece Lone(WoodFire w, WoodGroup g)
        {
            WoodPiece best = null;
            float bd = 1f;
            foreach (var p in w.Pieces)
            {
                if (p.Held || p.Kind != "stick" || !Hot(p)) continue;
                float d = (Flat(p.Mid) - Flat(g.At)).magnitude;
                if (d >= bd) continue;
                bd = d;
                best = p;
            }
            return best;
        }

        static bool Hot(WoodPiece p)
        {
            foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember) return true;
            return false;
        }

        // a part burnt right through
        public void Burnt(WoodPiece p, in WoodSeg g)
        {
            if (p.Held || p.Carried || alone.Contains(p.Id)) return;
            var at = Flat(g.At);
            float kg = 0.98f * g.Kg0;
            if (!(kg > 0f)) return;
            // in a fire it is that fire's tone, told at the next look
            var its = Of(at, out _);
            if (its != null)
            {
                its.Tone += kg / Mathf.Max(0.01f, set.fullKg);
                return;
            }
            Spot s = null;
            float bd = JoinM;
            foreach (var q in spots)
            {
                float d = (q.At - at).magnitude;
                if (d > bd) continue;
                bd = d;
                s = q;
            }
            if (s == null)
            {
                s = new Spot { At = at };
                spots.Add(s);
            }
            s.At = (s.At * s.Kg + at * kg) / (s.Kg + kg);
            s.Kg += kg;
            float amount = s.Kg / Mathf.Max(0.01f, set.fullKg);
            if (amount < Least) return;
            spots.Remove(s);
            add(s.At, set.ashM, amount);
        }

        // brings every cell round a fire up to the fire's tone at that place. quiet (tell false): only noted as told
        void Paint(Fire f, Vector2 mid, float hole, bool tell)
        {
            float grew = f.Tone - f.Painted;
            float full = Mathf.Min(f.Tone, set.most);
            f.Painted = f.Tone;
            f.PaintedR = hole;
            if (f.Tone <= 0f) return;
            const float Cell = SnowSoot.Cell;
            float most = hole + set.edgeM * (1f + set.ragged) * (1f + set.downwind);
            int x0 = Mathf.CeilToInt((mid.x - most) / Cell);
            int x1 = Mathf.FloorToInt((mid.x + most) / Cell);
            int z0 = Mathf.CeilToInt((mid.y - most) / Cell);
            int z1 = Mathf.FloorToInt((mid.y + most) / Cell);
            for (int z = z0; z <= z1; z++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    var at = new Vector2(x * Cell, z * Cell);
                    float share = Share(at - mid, hole, mid);
                    float want = full * share;
                    f.Told.TryGetValue((x, z), out float had);
                    float more = want - had;
                    if (tell && lies != null)
                    {
                        // what new snow has hidden comes back at the fire's own pace, and no other soot there takes it over its darkest
                        more = Mathf.Min(want - lies(at), Mathf.Max(more, grew * share));
                    }
                    // the layer's own step is 1/64
                    if (more < 1f / 64f) continue;
                    f.Told[(x, z)] = want;
                    // a mark one cell wide at the cell's own place: that cell alone, by just this much
                    if (tell) add(at, Cell, more);
                }
            }
        }

        // how much of a fire's tone falls at a place: all of it to a little past the hole's edge, then thinning out to nothing
        float Share(Vector2 off, float hole, Vector2 mid)
        {
            float d = off.magnitude;
            if (d <= hole) return 1f;
            // frayed by the place's own noise, about 1 m and 0.4 m wide: many small tongues round the whole ring. Waves round the hole
            // (three, five and nine of them) made corners of it once the ring was wide: it read as a slanted square
            var at = mid + off;
            float waves = 1.2f * (Noise(at * 0.9f) - 0.5f) + 0.8f * (Noise(at * 2.2f + new Vector2(9.3f, 4.7f)) - 0.5f);
            float wide = set.edgeM * (1f + set.ragged * waves) * (1f + set.downwind * Vector2.Dot(off / d, Wind));
            if (wide <= 0f) return 0f;
            float k = Mathf.Clamp01(((d - hole) / wide - 0.25f) / 0.75f);
            return 1f - k * k * (3f - 2f * k);
        }

        // smooth noise, 0 to 1, one lump a metre
        static float Noise(Vector2 p)
        {
            int x = Mathf.FloorToInt(p.x);
            int y = Mathf.FloorToInt(p.y);
            float u = p.x - x;
            float v = p.y - y;
            u = u * u * (3f - 2f * u);
            v = v * v * (3f - 2f * v);
            return Mathf.Lerp(Mathf.Lerp(Lot(x, y), Lot(x + 1, y), u), Mathf.Lerp(Lot(x, y + 1), Lot(x + 1, y + 1), u), v);
        }

        static float Lot(int x, int y)
        {
            unchecked
            {
                uint h = (uint)x * 374761393u + (uint)y * 668265263u;
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        // the fire whose hole this place lies in or beside
        Fire Of(Vector2 at, out FirePits.Pit pit)
        {
            pit = null;
            Fire best = null;
            float bd = float.MaxValue;
            foreach (var kv in fires)
            {
                float d = (kv.Key.At - at).magnitude;
                if (d > kv.Key.R + 0.5f || d >= bd) continue;
                bd = d;
                pit = kv.Key;
                best = kv.Value;
            }
            return best;
        }

        // a page is back: its fires burnt on without a pit until they died or until now
        public void Back(WoodFireRig.FrozenPage page, Vector3 corner, double now)
        {
            foreach (var f in page.Fires)
            {
                double s = Math.Min(now, f.DiesAt) - page.FrozenAt;
                if (s <= 0.0) continue;
                var at = Flat(f.At + corner);
                float r = 0f;
                int n = 0;
                bool sticks = true;
                foreach (var p in page.Pieces)
                {
                    float far = 0f;
                    foreach (var g in p.S)
                    {
                        float d = (Flat(g.At) - at).magnitude;
                        if (g.S == SegState.Cold && !g.Charred || d > 1.5f) continue;
                        far = Mathf.Max(far, d + p.R);
                    }
                    if (far <= 0f) continue;
                    r = Mathf.Max(r, far);
                    n++;
                    if (p.Kind != "stick") sticks = false;
                }
                if (n == 0 || n == 1 && sticks) continue;
                var its = Of(at, out var pit);
                if (its == null) its = new Fire();
                its.Real = true;
                its.Tone += (float)(s / 60.0) * set.perMin;
                if (pit != null) Paint(its, pit.At, pit.R, true);
                else Paint(its, at, r, true);
            }
        }

        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
    }

    // Behind snow.soot (SnowSoot.On, read as Play starts), off: nothing of this exists in the scene and nobody listens to the fire.
    public sealed class FireSoot : MonoBehaviour
    {
        const float LookEveryS = 2f;
        // the smoke lies down as far as it will at this wind (stand-in)
        const float FullLeanMs = 4f;

        public static readonly FireSootSettings S = new FireSootSettings();
        public static FireSoot I { get; private set; }

        FireSootCount count;
        WoodFireRig rig;
        OneRig one;
        WoodFire fire;
        GroundData data;
        float nextLook;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void Match()
        {
            if (SnowSoot.On && !I) DontDestroyOnLoad(new GameObject("Fire soot", typeof(FireSoot)));
            if (!SnowSoot.On && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            count = new FireSootCount(S, (at, r, amount) => SnowSoot.Add(new Vector3(at.x, 0f, at.y), r, amount), at => SnowSoot.Read(at.x, at.y));
            AshOut.Hook = OnBurnt;
        }

        void OnDestroy()
        {
            AshOut.Hook = null;
            if (rig) rig.PageBack -= OnBack;
            if (data != null) data.Reloading -= OnLoad;
            if (I == this) I = null;
        }

        void Update()
        {
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!rig)
            {
                rig = FindAnyObjectByType<WoodFireRig>();
                if (rig) rig.PageBack += OnBack;
            }
            var g = one && one.Valley != null ? one.Valley.Ground : null;
            if (g != data)
            {
                if (data != null) data.Reloading -= OnLoad;
                data = g;
                if (data != null) data.Reloading += OnLoad;
            }
            if (!rig || rig.W == null || data == null) return;
            if (rig.W != fire)
            {
                fire = rig.W;
                count.From(fire);
            }
            if (Time.time < nextLook) return;
            nextLook = Time.time + LookEveryS;
            count.Wind = rig.WindToward * Mathf.Clamp01(rig.WindMs / FullLeanMs);
            count.Look(fire);
        }

        // a forecast burns a copy of the fire (WoodFireLast): only the rig's own fire leaves soot
        void OnBurnt(WoodFire w, WoodPiece p, WoodSeg g)
        {
            if (rig && rig.W == w) count.Burnt(p, g);
        }

        void OnBack(WoodFireRig.FrozenPage page, Vector3 corner)
        {
            if (data != null) count.Back(page, corner, data.PlayTime);
        }

        void OnLoad()
        {
            if (fire != null) count.From(fire);
        }
    }
}
