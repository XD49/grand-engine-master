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
    [Serializable]
    public sealed class FireSootSettings
    {
        public float perMin = 0.1f;
        public float fullKg = 12f;
        public float ringX = 1.5f;
        public float ashM = 0.4f;
        public float stick = 0.3f;
        public float stickM = 0.15f;
    }

    static class FireSootRows
    {
        static void Rows()
        {
            SheetRows.Where<FireSootSettings>(() => new[] { FireSoot.S });
            SheetRows.H<FireSootSettings>("fire.soot_per_min", s => s.perMin, (s, v) => s.perMin = v);
            SheetRows.H<FireSootSettings>("fire.soot_full_kg", s => s.fullKg, (s, v) => s.fullKg = v);
            SheetRows.H<FireSootSettings>("fire.soot_ring_x", s => s.ringX, (s, v) => s.ringX = v);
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
            public float R;
        }

        readonly FireSootSettings set;
        // place, radius, amount (1 = the full look)
        readonly Action<Vector2, float, float> add;
        readonly Dictionary<FirePits.Pit, Fire> fires = new Dictionary<FirePits.Pit, Fire>();
        readonly List<Spot> spots = new List<Spot>();
        readonly HashSet<int> alone = new HashSet<int>();

        public FireSootCount(FireSootSettings set, Action<Vector2, float, float> add)
        {
            this.set = set;
            this.add = add;
        }

        // what has burnt until now is not told (the start, and a load: the soot it left is in the save)
        public void From(WoodFire w)
        {
            fires.Clear();
            spots.Clear();
            foreach (var p in w.Pits.Pits) fires[p] = new Fire { DoneS = p.BurnS };
        }

        public void Look(WoodFire w)
        {
            foreach (var pit in w.Pits.Pits)
            {
                if (!fires.TryGetValue(pit, out var f)) fires[pit] = f = new Fire();
                if (!pit.Live) continue;
                bool lone = false;
                float r = 0f;
                foreach (var g in w.Groups)
                {
                    if (g.Held || g.Kw <= 0f || (Flat(g.At) - pit.At).magnitude > pit.R + 0.5f) continue;
                    var stick = g.Pieces == 1 ? Lone(w, g) : null;
                    if (stick == null) r = Mathf.Max(r, g.Radius);
                    else
                    {
                        lone = true;
                        if (alone.Add(stick.Id)) add(Flat(stick.Mid), set.stickM, set.stick);
                    }
                }
                if (r > 0f) f.R = r;
                else if (lone)
                {
                    f.DoneS = pit.BurnS;
                    continue;
                }
                float amount = (pit.BurnS - f.DoneS) / 60f * set.perMin;
                if (f.R <= 0f || amount < Least) continue;
                f.DoneS = pit.BurnS;
                add(pit.At, f.R * set.ringX, amount);
            }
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
                add(at, r * set.ringX, (float)(s / 60.0) * set.perMin);
            }
        }

        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
    }

    // Behind snow.soot, off: nothing of this exists in the scene and nobody listens to the fire.
    public sealed class FireSoot : MonoBehaviour
    {
        const float LookEveryS = 2f;

        public static readonly FireSootSettings S = new FireSootSettings();
        public static FireSoot I { get; private set; }
        // the soot layer's own call, SnowSoot.Add(place, radius, amount): Coder 4's file, not here yet. This and On are the two lines to join
        public static Action<Vector2, float, float> Layer;
        static bool on;
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                if (Application.isPlaying) Match();
            }
        }

        FireSootCount count;
        WoodFireRig rig;
        OneRig one;
        WoodFire fire;
        GroundData data;
        float nextLook;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Match()
        {
            if (on && !I) DontDestroyOnLoad(new GameObject("Fire soot", typeof(FireSoot)));
            if (!on && I) Destroy(I.gameObject);
        }

        void Awake()
        {
            I = this;
            count = new FireSootCount(S, (at, r, amount) => Layer?.Invoke(at, r, amount));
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
