using GE.Survival.Fire;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // BURN-2 (director 12-14, two screenshots): a bundle of short flaming logs, a long pole flaming along part of its length and
    // pointing away, loose hot (not flaming) sticks round it, one stick end about 1 m from him; he stands 2 m from the centre, the HUD
    // says feels like 23 (fire +31): no burn. Standing in the flames still burns at the full rate.
    public class BurnTouchTests
    {
        static WoodPiece Piece(string kind, float cm, Vector3 a, Vector3 b, int n, System.Func<int, SegState> state, float kwFlame, float kwEmber)
        {
            var p = new WoodPiece { Kind = kind, Cm = cm, Len = Vector3.Distance(a, b), A = a, B = b, S = new WoodSeg[n] };
            for (int i = 0; i < n; i++) { var s = state(i); p.S[i] = new WoodSeg { S = s, Kg = 0.3f, Kg0 = 0.5f, Heat = s == SegState.Cold ? 0f : 1f, Rate = 1f, Kw = s == SegState.Burning ? kwFlame : s == SegState.Ember ? kwEmber : 0f }; }
            p.Layout(); return p;
        }
        static List<WoodPiece> DirectorsFire()
        {
            var w = new List<WoodPiece>();
            // the bundle: 5 short logs 11 cm, 0.8 m, round the centre, all flaming (2 kW a segment)
            for (int k = 0; k < 5; k++) { float a = k * Mathf.PI * 2f / 5f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.4f; w.Add(Piece("log", 11f, -d, d + Vector3.up * 0.05f, 4, _ => SegState.Burning, 2f, 0.3f)); }
            // the long pole: 3.5 m from the centre out to +x (away from him), flaming on its first half, cold beyond
            w.Add(Piece("branch", 8f, new Vector3(0.2f, 0.05f, 0f), new Vector3(3.7f, 0.05f, 0f), 8, i => i < 4 ? SegState.Burning : SegState.Cold, 1.5f, 0.2f));
            // loose thin sticks, hot but not flaming (drawn red), one reaching to about 1 m from him (he stands at x = -2)
            w.Add(Piece("stick", 2f, new Vector3(-0.3f, 0.02f, 0.2f), new Vector3(-1.05f, 0.02f, 0.05f), 3, _ => SegState.Ember, 0.4f, 0.2f));
            w.Add(Piece("stick", 2f, new Vector3(0.1f, 0.02f, -0.5f), new Vector3(-0.6f, 0.02f, -1.2f), 3, _ => SegState.Ember, 0.4f, 0.2f));
            w.Add(Piece("stick", 2f, new Vector3(0.3f, 0.02f, 0.6f), new Vector3(0.2f, 0.02f, 1.5f), 3, _ => SegState.Ember, 0.4f, 0.2f));
            return w;
        }
        static NightSettings St() { var s = ScriptableObject.CreateInstance<NightSettings>(); return s; }

        [Test] public void TwoMetresFromTheDirectorsFireNeverBurns()
        {
            var st = St(); var w = DirectorsFire();
            // the old rule's circle: the hot wood's farthest reach from the centre (the pole's flaming half + the stick ends)
            float circle = 0f; foreach (var p in w) if (p.AnyHot) foreach (var s in p.S) if (s.S != SegState.Cold) circle = Mathf.Max(circle, new Vector2(s.At.x, s.At.z).magnitude + p.R);
            foreach (var at in new[] { new Vector3(-2f, 0f, 0f), new Vector3(0f, 0f, -2f), new Vector3(0f, 0f, 2f), new Vector3(-1.3f, 0f, 0.1f) })
            {
                bool touch = NightHealth.FlameAtFeet(w, at, st.fireBurnTouchM, st.fireBurnNearM, out float kw); float rate = NightHealth.Rate(st, touch, kw);
                Debug.Log($"BURN2 feet at {at}: touch {touch}, {kw:0.0} kW of flame within {st.fireBurnNearM} m -> {rate:0.0}/s (the old circle reached {circle:0.00} m)");
                Assert.IsFalse(touch, "no flame under the feet"); Assert.AreEqual(0f, rate, 1e-5f, "no burn");
            }
            Assert.LessOrEqual(FireRig.FeltCap(1000f, 35f), 35f, "the felt fire heat is capped (+35): a felt-heat threshold over it could never fire");
            Object.DestroyImmediate(st);
        }

        [Test] public void EmbersAndHotSticksUnderTheFeetBurnALittle()
        {
            var st = St(); var w = DirectorsFire();
            // standing right on the hot (ember) stick near him, at the end out by him (its middle lies within 0.3 m of a flaming log: a touch)
            Assert.AreEqual("stick", w[6].Kind);
            var onStick = Vector3.Lerp(w[6].A, w[6].B, 0.85f); onStick.y = 0f;
            bool touch = NightHealth.FlameAtFeet(w, onStick, st.fireBurnTouchM, st.fireBurnNearM, out float kw);
            bool ember = NightHealth.EmberAtFeet(w, onStick, st.fireBurnTouchM);
            Debug.Log($"BURN2 on an ember stick: flame touch {touch}, {kw:0.0} kW, ember touch {ember} -> {NightHealth.Rate(st, touch, kw, ember):0.0}/s");
            // EMBER-BURN (director 12-14, "ember hurt a little"): no flame, but the embers burn at the small rate (start 1/s)
            Assert.IsFalse(touch); Assert.IsTrue(ember); Assert.AreEqual(st.emberBurnHpPerS, NightHealth.Rate(st, touch, kw, ember), 1e-5f);
            Assert.AreEqual(1f, st.emberBurnHpPerS, 1e-5f, "the Lead's start value");
            // 1 m away from that ember stick (out past its end, away from the fire): nothing
            var dir = new Vector3(w[6].B.x - w[6].A.x, 0f, w[6].B.z - w[6].A.z).normalized; var away = new Vector3(w[6].B.x, 0f, w[6].B.z) + dir * 1f;
            bool emberFar = NightHealth.EmberAtFeet(w, away, st.fireBurnTouchM), flameFar = NightHealth.FlameAtFeet(w, away, st.fireBurnTouchM, st.fireBurnNearM, out float kwFar);
            Debug.Log($"BURN2 1 m past the ember stick's end: ember touch {emberFar}, flame touch {flameFar} -> {NightHealth.Rate(st, flameFar, kwFar, emberFar):0.0}/s");
            Assert.IsFalse(emberFar); Assert.AreEqual(0f, NightHealth.Rate(st, flameFar, kwFar, emberFar), 1e-5f);
            Object.DestroyImmediate(st);
        }

        [Test] public void StandingInTheFlamesBurnsAtTheFullRate()
        {
            var st = St(); var w = DirectorsFire();
            bool touch = NightHealth.FlameAtFeet(w, Vector3.zero, st.fireBurnTouchM, st.fireBurnNearM, out float kw); float rate = NightHealth.Rate(st, touch, kw);
            Debug.Log($"BURN2 in the bundle: touch {touch}, {kw:0.0} kW -> {rate:0.0}/s");
            Assert.IsTrue(touch); Assert.GreaterOrEqual(kw, st.fireBurnFullKw); Assert.AreEqual(st.fireBurnHpPerS, rate, 1e-4f);
            // beside the bundle, a hand's width off a flaming log: still in the flames
            bool edge = NightHealth.FlameAtFeet(w, new Vector3(0.75f, 0f, 0f) * 0.6f + new Vector3(0f, 0f, 0.25f), st.fireBurnTouchM, st.fireBurnNearM, out float kwE);
            Assert.IsTrue(edge); Assert.Greater(NightHealth.Rate(st, edge, kwE), 0f);
            // a lone flaming stick under the feet (under fireBurnMinKw): no harm, as before
            var lone = new List<WoodPiece> { Piece("stick", 2f, new Vector3(-0.4f, 0f, 0f), new Vector3(0.4f, 0f, 0f), 3, _ => SegState.Burning, 0.5f, 0.1f) };
            bool t1 = NightHealth.FlameAtFeet(lone, Vector3.zero, st.fireBurnTouchM, st.fireBurnNearM, out float k1);
            Assert.IsTrue(t1); Assert.AreEqual(0f, NightHealth.Rate(st, t1, k1), 1e-5f);
            Object.DestroyImmediate(st);
        }
    }
}
