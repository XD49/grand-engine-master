using System.Collections.Generic;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.FireShadowSheetRows))]

namespace GE.Survival.FireScene
{
    /// <summary>The numbers of the rule below; each is a row of numbers.csv</summary>
    public sealed class FireShadowRules
    {
        // the director's switch (my-switches.csv): off = the two nearest lamps, as before
        public static bool On;
        // a fire of less than this never casts: a burning stick gives 1 to 3 kW, the hull fire 11, a crash fire 20 to 32
        public float minKw = 5f;
        // only fires this near him count, metres
        public float areaM = 30f;
        // the night look sets a fire's lamp by its kW, flames or coals, so the brightest is the one with the most kW;
        // another fire takes a place when it gives this share more
        public float margin = 0.25f;
        // a shadow fades out, or in, over this long, seconds
        public float fadeS = 0.8f;
        public static FireShadowRules Live { get; private set; } = new FireShadowRules();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Live = new FireShadowRules();
    }

    // FIRE-SHADOW-RANK-1 (the director, 12-29: "top 2 brightest fire get shadow at all times in a certain area"): of the real fires round him
    // the two brightest cast. A fire keeps its place until another is clearly brighter; then its shadow fades out, and the other's in, so
    // there are never more than two. A place belongs to a fire by where it burns: which view draws which fire changes as fires join and part.
    public sealed class FireShadowPick
    {
        // a fire's middle moves a little as its wood burns; further than this in one frame it is another fire
        const float SameFireM = 1f;
        // the edges of the area and of the size are softer going out than coming in, so a fire on the edge does not come and go
        const float StayShare = 1.15f;

        sealed class Place
        {
            public bool Used;
            public bool Leaving;
            public Vector3 At;
            public float Strength;
            public FireView View;
        }
        readonly Place[] places = { new Place(), new Place() };
        readonly List<FireView> real = new List<FireView>();
        public int Casting { get; private set; }
        static FireShadowPick live;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => live = null;

        /// <summary>Does the fire that burns here hold a place? Asked by where it burns: the view that draws it may be another one than a frame ago</summary>
        public static bool HasPlaceAt(Vector3 at)
        {
            if (live == null) return false;
            foreach (var p in live.places)
            {
                if (p.Used && (p.At - at).sqrMagnitude < SameFireM * SameFireM) return true;
            }
            return false;
        }

        /// <summary>Every frame: which lamps cast, and how strongly</summary>
        public void Step(Vector3 player, Vector3 chest, float ownLampM, float nearPlane, float dt)
        {
            var s = FireShadowRules.Live;
            live = this;
            Match();
            foreach (var p in places)
            {
                if (p.Used && !p.Leaving && !May(p.View, player, chest, ownLampM, s, StayShare)) p.Leaving = true;
            }
            real.Clear();
            foreach (var v in FireView.All)
            {
                if (May(v, player, chest, ownLampM, s, 1f) && !HasPlace(v)) real.Add(v);
            }
            real.Sort((a, b) => b.KwShown.CompareTo(a.KwShown));
            GiveWay(s);
            foreach (var p in places)
            {
                if (p.Used || real.Count == 0) continue;
                p.Used = true;
                p.Leaving = false;
                p.Strength = 0f;
                p.View = real[0];
                p.At = real[0].transform.position;
                real.RemoveAt(0);
            }
            Fade(dt / Mathf.Max(0.01f, s.fadeS));
            Show(nearPlane);
        }

        /// <summary>No lamp casts and every place is free</summary>
        public void Clear()
        {
            if (live == this) live = null;
            foreach (var p in places)
            {
                p.Used = false;
                p.View = null;
            }
            foreach (var v in FireView.All)
            {
                if (!v) continue;
                if (v.Lamp) v.Lamp.shadows = LightShadows.None;
            }
            Casting = 0;
        }

        // each place finds its fire again: the nearest burning view to where it burned a frame ago
        void Match()
        {
            foreach (var p in places)
            {
                if (!p.Used) continue;
                FireView best = null;
                float near = SameFireM * SameFireM;
                foreach (var v in FireView.All)
                {
                    if (!v || !v.isActiveAndEnabled) continue;
                    if (v == places[0].View && p != places[0] && places[0].Used) continue;
                    float d = (v.transform.position - p.At).sqrMagnitude;
                    if (d >= near) continue;
                    near = d;
                    best = v;
                }
                p.View = best;
                if (best) p.At = best.transform.position;
                else p.Used = false;
            }
        }
        bool HasPlace(FireView v)
        {
            foreach (var p in places)
            {
                if (p.Used && p.View == v) return true;
            }
            return false;
        }
        static bool May(FireView v, Vector3 player, Vector3 chest, float ownLampM, FireShadowRules s, float stay)
        {
            if (!v || !v.isActiveAndEnabled || !v.Lamp) return false;
            // the burning stick in his own hand swings with the view, and so would the shadows
            if (v.Held && (v.Lamp.transform.position - chest).magnitude < ownLampM) return false;
            return v.KwShown * stay >= s.minKw && (v.transform.position - player).magnitude <= s.areaM * stay;
        }
        // the dimmer of the two goes when a fire without a place is clearly brighter; one at a time
        void GiveWay(FireShadowRules s)
        {
            if (real.Count == 0) return;
            Place dim = null;
            foreach (var p in places)
            {
                if (!p.Used || p.Leaving) return;
                if (dim == null || p.View.KwShown < dim.View.KwShown) dim = p;
            }
            if (real[0].KwShown > dim.View.KwShown * (1f + s.margin)) dim.Leaving = true;
        }
        void Fade(float step)
        {
            foreach (var p in places)
            {
                if (!p.Used) continue;
                p.Strength = Mathf.MoveTowards(p.Strength, p.Leaving ? 0f : 1f, step);
                if (p.Leaving && p.Strength <= 0f) p.Used = false;
            }
        }
        void Show(float nearPlane)
        {
            Casting = 0;
            foreach (var v in FireView.All)
            {
                if (!v || !v.Lamp) continue;
                float strength = 0f;
                foreach (var p in places)
                {
                    if (p.Used && p.View == v) strength = p.Strength;
                }
                var l = v.Lamp;
                l.shadows = strength > 0f ? LightShadows.Soft : LightShadows.None;
                if (strength <= 0f) continue;
                l.shadowStrength = strength;
                l.shadowNearPlane = nearPlane;
                l.shadowBias = 0.05f;
                l.shadowNormalBias = 0.4f;
                Casting++;
            }
        }
    }

    static class FireShadowSheetRows
    {
        static void Rows()
        {
            Where<FireShadowRules>(RulesLive);
            H<FireShadowRules>("fire.shadow_min_kw", s => s.minKw, (s, v) => s.minKw = v);
            H<FireShadowRules>("fire.shadow_area_m", s => s.areaM, (s, v) => s.areaM = v);
            H<FireShadowRules>("fire.shadow_margin", s => s.margin, (s, v) => s.margin = v);
            H<FireShadowRules>("fire.shadow_fade_s", s => s.fadeS, (s, v) => s.fadeS = v);
            // FIRE-SHADOW-RANK-1, off: the two nearest lamps cast, as before
            SwStatic("fire.shadow_brightest", () => FireShadowRules.On, v => FireShadowRules.On = v);
        }
        static IEnumerable<FireShadowRules> RulesLive()
        {
            yield return FireShadowRules.Live;
        }
    }
}
