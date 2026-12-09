using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R11 (fuel as the clock): the one fuel path for every coal-burning heat source (the field burner, R5, and the
    // home heat source). A Chest that takes coal only, so a belt can feed it; standing within its reach feeds it sack coal. While it
    // is on and has fuel it is ONE point in the shared heat field (Heat.Points, its own point name, its warm radius, its heat
    // number); empty, off or wrecked = the point leaves the field (cold, no heat number, no visits). Each kind gives its numbers.
    public abstract class Stove : Chest
    {
        public static readonly List<Stove> Stoves = new List<Stove>();
        public static float FeedS => Knobs.Get("ring1_burner_feed_s", 0.5f);

        public bool on = true;
        public float burnLeft;   // seconds left on the coal that is burning now
        public float heat;       // the heat number it gives off while lit (R6 reads it off Heat.Points)
        public bool burntOut;    // R14: it ran dry; new coal waits until someone holds E by it (Ring1Hold.Relight)
        float feedT;
        bool shownLit;           // what the heat field last heard

        public abstract string PointName { get; }
        public abstract float StoveWarmM { get; }
        public abstract float StoveBurnS { get; }
        public abstract int StoveCap { get; }
        public abstract float StoveReachM { get; }
        public virtual Vector3 HeatPos => Centre;
        // GATHER-1: what it burns. Coal stoves also take wood (Gather.On) at ring1_wood_fuel_k (0.4) of a coal's time; the campfire burns wood only
        public virtual OreType FuelItem => OreType.Coal;
        public virtual bool Burns(OreType t) => t == FuelItem || (t == OreType.Wood && Gather.On);
        public virtual float BurnSOf(OreType t) => t == FuelItem ? StoveBurnS : StoveBurnS * Gather.WoodK;
        protected virtual float FuelRate => Weather.FuelMult; // STORM-1: x1.5 in a storm (the campfire: x2)
        protected virtual bool StaysOut => Ring1.On; // R14: a ring 1 stove that ran dry waits for a hold-E relight (the campfire relights on new wood)
        void Light1() { var t = TakeAt(Coal - 1); burnLeft += BurnSOf(t); }

        public bool Lit => on && !wrecked && burnLeft > 0f;
        public override int RawState { get { int b = BaseState; return b > 0 ? b : on && !Lit ? 3 : 0; } } // job 2a: a stove that is out shows the no-fuel icon
        public int Coal => items.Count;
        public float FuelK => Mathf.Clamp01((Coal * StoveBurnS + burnLeft) / ((StoveCap + 1) * StoveBurnS)); // the needle

        // called by each kind's Make after it is registered: cap, list, the starting coal (lit at once when it has any)
        protected void Setup(int startCoal)
        {
            Limit = StoveCap;
            Stoves.Add(this);
            for (int i = 0; i < Mathf.Min(startCoal, StoveCap + 1); i++) items.Add(FuelItem);
            if (Coal > 0) { burnLeft = 0f; Light1(); }
            shownLit = Lit; SyncHeat(PointName);
        }
        // BASE-0: fill it with this many seconds of fuel (whole coals in the box, the rest on the one that burns); 0 = out
        public void SetFuelS(float s)
        {
            items.Clear(); float one = StoveBurnS; int n = Mathf.Clamp(Mathf.CeilToInt(s / one) - 1, 0, StoveCap);
            for (int i = 0; i < n; i++) items.Add(OreType.Coal);
            burnLeft = Mathf.Clamp(s - n * one, 0f, one); burntOut = burnLeft <= 0f && Ring1.On; shownLit = Lit; SyncHeat(PointName);
        }
        public float FuelS => Coal * StoveBurnS + Mathf.Max(0f, burnLeft);
        protected internal override void Removed() { base.Removed(); Stoves.Remove(this); SyncHeat(PointName); }
        public override void OnWreck() { SyncHeat(PointName); }
        public override bool CanTake(OreType t, Vector2Int from) => Burns(t) && base.CanTake(t, from);

        public override void Tick(float dt)
        {
            if (!wrecked && on)
            {
                if (burnLeft <= 0f && Coal > 0 && !burntOut) { burnLeft = 0f; Light1(); }
                if (burnLeft > 0f) { burnLeft -= dt * FuelRate; // STORM-1: x1.5 in a storm
                    if (burnLeft <= 0f && Coal > 0) Light1(); else if (burnLeft <= 0f && StaysOut) burntOut = true; }
            }
            if (shownLit != Lit) { shownLit = Lit; SyncHeat(PointName); Telemetry.Log(Lit ? "stove_lit" : "stove_out", "name", PointName); }
            if (!Lit) Sleep(); // off, wrecked or empty: cold, asleep until coal, a switch or a repair wakes it
        }

        // the points of one kind in the shared heat field: dropped and re-added whenever one of that kind is lit or goes out
        public static void SyncHeat(string name)
        {
            Heat.Points.RemoveAll(p => p.name == name);
            foreach (var s in Stoves)
                if (s.PointName == name && s.Lit && s.Alive) Heat.Points.Add(new Heat.Point { pos = s.HeatPos, r = s.StoveWarmM, heat = s.heat, name = name });
        }

        public static Stove NearestStove(Vector3 p)
        {
            Stove best = null; float bd = float.MaxValue;
            foreach (var s in Stoves)
            {
                var v = s.Centre - p; v.y = 0f; float d = v.sqrMagnitude;
                if (!s.wrecked && d <= s.StoveReachM * s.StoveReachM && d < bd) { bd = d; best = s; }
            }
            return best;
        }

        // standing by a stove feeds it coal from the sack (Sack.Step calls this)
        public static void StepSack(Engineer en, float dt)
        {
            var b = NearestStove(en.transform.position);
            if (b == null) return;
            var f = en.CountOf(b.FuelItem) > 0 ? b.FuelItem : OreType.Wood; // GATHER-1: its own fuel first, then wood
            if (!Ring1Take.Go(Ring1Take.What.Stove) || b.Coal >= b.Limit || !b.Burns(f) || en.CountOf(f) == 0) { b.feedT = 0f; return; } // TUNE-1: only after E
            b.feedT += dt;
            if (b.feedT < FeedS) return;
            b.feedT = 0f;
            en.RemoveAt(en.carry.LastIndexOf(f));
            b.Take(f, b.origin);
            Fed?.Invoke();
        }
        public static System.Action Fed; // the view: a sound

        // the fuel needle on a small dial (left = empty, right = full): one look for every stove
        public static Transform MakeNeedle(Transform parent, Vector3 at, float scale = 1f)
        {
            Prim.Box("Dial", parent, new Vector3(0.4f, 0.25f, 0.03f) * scale, at + new Vector3(0f, 0.1f, 0.02f) * scale, new Color(0.85f, 0.82f, 0.7f), false);
            var pivot = new GameObject("NeedlePivot").transform; pivot.SetParent(parent, false); pivot.localPosition = at;
            Prim.Box("Needle", pivot, new Vector3(0.025f, 0.18f, 0.02f) * scale, new Vector3(0f, 0.09f, 0f) * scale, new Color(0.8f, 0.1f, 0.05f), false);
            return pivot;
        }
        public static void DrawNeedle(Transform needle, float k) => needle.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(80f, -80f, k));
    }
}
