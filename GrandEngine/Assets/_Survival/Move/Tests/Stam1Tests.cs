using GE.Survival.Core;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // STAM-1 gate (director 12-14): the real MoveSettings asset, walked by the rules step by step on firm ground (the walker's speed
    // as MoveBody sets it). Logs "STAM1" lines with the numbers for the report.
    public class Stam1Tests
    {
        const string AssetPath = "Assets/_Survival/Move/Settings/MoveSettings.asset";
        static MoveSettings S() { var s = AssetDatabase.LoadAssetAtPath<MoveSettings>(AssetPath); Assert.IsNotNull(s, AssetPath); return s; }

        struct Trip { public float Time, Spent, Rested, Lowest; public int Rests; public bool Refused, Done, EverEmpty; }

        // walk (or run) a way of this length; degAt(x) = the slope along it at x m. restWhenEmpty: emptied, stand until full again
        static Trip Go(MoveSettings s, System.Func<float, float> degAt, float length, bool run, float kg, bool restWhenEmpty, float limitS = 3600f)
        {
            var r = s.stamina; var p = s.player; float st = r.max, x = 0f, top = r.max, wait = 0f; bool ex = false, resting = false; const float dt = 0.02f;
            var trip = new Trip { Lowest = st };
            while (x < length && trip.Time < limitS)
            {
                trip.Time += dt;
                if (resting)
                {
                    trip.Rested += dt; st = MoveRules.StaminaStep(r, st, top, 0f, false, false, 0f, kg, false, false, dt, ref ex, ref wait);
                    if (st >= top - 0.01f) resting = false; continue;
                }
                MoveRules.Slope(s.slope, p, degAt(x), out float slopeSpeed, out float slopeEffort, out bool refused, out bool scramble);
                if (refused) { trip.Refused = true; return trip; }
                float share = MoveRules.Combine(s.windLoad, 1f, 1f, MoveRules.LoadShare(s.windLoad, kg));
                bool running = run && p.canSprint && !ex && !scramble && kg <= s.windLoad.noRunKg;
                float speed = (running ? p.sprintSpeed : p.walkSpeed) * share * slopeSpeed * (ex ? r.exhaustedSpeed : 1f);
                float before = st;
                st = MoveRules.StaminaStep(r, st, top, slopeEffort, true, running, speed * dt, kg, false, false, dt, ref ex, ref wait);
                if (st < before) trip.Spent += before - st;
                trip.Lowest = Mathf.Min(trip.Lowest, st); if (ex) trip.EverEmpty = true;
                x += speed * dt;
                if (ex && restWhenEmpty) { resting = true; trip.Rests++; }
                if (ex && run && !restWhenEmpty) break; // the run test: stop at empty
            }
            trip.Done = x >= length; return trip;
        }

        [Test] public void AFlatFirmWalkOf200mCostsNothing()
        {
            var t = Go(S(), _ => 0f, 200f, false, 0f, false);
            Debug.Log($"STAM1 flat 200 m walk: {t.Time:0} s, spent {t.Spent:0.0}");
            Assert.IsTrue(t.Done); Assert.AreEqual(0f, t.Spent, 1e-4f);
        }

        [Test] public void ARunFromFullEmptiesAtRunDrainPerS()
        {
            var s = S(); var t = Go(s, _ => 0f, 10000f, true, 0f, false); float want = s.stamina.max / s.stamina.runDrainPerS;
            Debug.Log($"STAM1 run to empty on flat firm ground: {t.Time:0.0} s (max / runDrainPerS = {want:0.0}), {t.Time * s.player.sprintSpeed:0} m at {s.player.sprintSpeed} m/s");
            Assert.IsTrue(t.EverEmpty); Assert.AreEqual(want, t.Time, want * 0.1f);
        }

        // STAM-2 (director 12-14): no refill for refillDelayS after any use; then the (halved) refill. From empty, standing and walking
        static float RefillFromEmpty(StaminaRules r, bool moving, bool nearFire, out float firstRefillAt)
        {
            float st = 0f, wait = r.refillDelayS, t = 0f; bool ex = true; const float dt = 0.02f; firstRefillAt = -1f;
            while (st < r.max - 0.01f && t < 600f) { t += dt; float b = st; st = MoveRules.StaminaStep(r, st, r.max, 0f, moving, false, moving ? 1.3f * dt : 0f, 0f, false, nearFire, dt, ref ex, ref wait); if (st > b && firstRefillAt < 0f) firstRefillAt = t; }
            return t;
        }
        [Test] public void TheRefillWaitsAfterUseThenRunsAtHalf()
        {
            var s = S(); var r = s.stamina; const float dt = 0.02f;
            Assert.AreEqual(2f, r.refillDelayS, 1e-4f); Assert.AreEqual(5f, r.refillRest, 1e-4f); Assert.AreEqual(2f, r.refillMoving, 1e-4f);
            // a run stops: nothing for 2 s, then the refill
            float st = 50f, wait = 0f; bool ex = false;
            st = MoveRules.StaminaStep(r, st, 100f, 1f, true, true, 5f * dt, 0f, false, false, dt, ref ex, ref wait); float afterRun = st;
            float t = 0f; while (t < r.refillDelayS - 0.05f) { st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, false, false, dt, ref ex, ref wait); t += dt; }
            Assert.AreEqual(afterRun, st, 1e-5f, "no refill in the 2 s after a run");
            for (int k = 0; k < 10; k++) st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, false, false, dt, ref ex, ref wait);
            Assert.Greater(st, afterRun, "the refill starts after the delay");
            // a swing (working while it lasts): the delay runs from its end; a fire does not skip it
            wait = 0f; st = 50f; for (int k = 0; k < 50; k++) st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, true, true, dt, ref ex, ref wait);
            t = 0f; while (t < r.refillDelayS - 0.05f) { st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, false, true, dt, ref ex, ref wait); t += dt; }
            Assert.AreEqual(50f, st, 1e-5f, "no refill in the 2 s after a swing, even at a fire");
            for (int k = 0; k < 10; k++) st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, false, true, dt, ref ex, ref wait);
            Assert.Greater(st, 50f, "then it refills");
            // a second use restarts the delay
            wait = 0f; st = 50f; MoveRules.StaminaStep(r, st, 100f, 1f, true, true, 5f * dt, 0f, false, false, dt, ref ex, ref wait);
            for (int k = 0; k < 50; k++) st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, false, false, dt, ref ex, ref wait); // 1 s rested
            st = MoveRules.StaminaStep(r, st, 100f, 1f, true, true, 5f * dt, 0f, false, false, dt, ref ex, ref wait); float second = st;
            t = 0f; while (t < r.refillDelayS - 0.05f) { st = MoveRules.StaminaStep(r, st, 100f, 0f, false, false, 0f, 0f, false, false, dt, ref ex, ref wait); t += dt; }
            Assert.AreEqual(second, st, 1e-5f, "a second run restarts the full delay");
            // MoveBody: a swing sets the delay too
            var go = new GameObject("stam2");
            try { var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.ResetStamina(); ((IStamina)b).Swing(1f); Assert.Less(b.Stamina, r.max); }
            finally { Object.DestroyImmediate(go); }
            float standS = RefillFromEmpty(r, false, false, out float s0), walkS = RefillFromEmpty(r, true, false, out float w0), fireS = RefillFromEmpty(r, false, true, out _);
            Debug.Log($"STAM2 refill from empty to full: standing {standS:0.0} s (first refill at {s0:0.00} s), walking {walkS:0.0} s (first at {w0:0.00} s), standing at a fire {fireS:0.0} s");
            Assert.AreEqual(r.refillDelayS + r.max / r.refillRest, standS, 0.1f); Assert.AreEqual(r.refillDelayS + r.max / r.refillMoving, walkS, 0.1f);
            Assert.AreEqual(r.refillDelayS, s0, 0.05f);
        }

        [Test] public void A30DegStretchOf15mIsPassableFromFull()
        {
            var t = Go(S(), _ => 30f, 15f, false, 0f, false);
            Debug.Log($"STAM1 30 deg x 15 m from full: {t.Time:0} s, spent {t.Spent:0.0}, lowest {t.Lowest:0}");
            Assert.IsTrue(t.Done); Assert.IsFalse(t.Refused); Assert.IsFalse(t.EverEmpty);
            Assert.AreEqual(0f, t.Spent, 1e-4f, "STAM-3: a climb costs no stamina, only speed");
        }

        // STAM-3 (director 12-14): walking in snow costs no stamina, it only slows. Knee-deep loose snow: the curve's effort is well over sustain
        [Test] public void AWalkInDeepSnowCostsNothing()
        {
            var s = S(); var r = s.stamina; bool ex = false; float wait = 0f;
            var g = MoveRules.Ground(s.ground, s.player, 0.45f, GroundKind.FrozenSoil);
            Assert.Greater(g.Effort, r.sustain, "deep snow is hard going");
            float st = 70f; for (int k = 0; k < 500; k++) st = MoveRules.StaminaStep(r, st, 100f, g.Effort, true, false, s.player.walkSpeed * g.Speed * 0.02f, 0f, false, false, 0.02f, ref ex, ref wait);
            Debug.Log($"STAM3 10 s walk in 45 cm loose snow: effort {g.Effort:0.00}, speed x{g.Speed:0.00}, stamina 70 -> {st:0.0}");
            Assert.Greater(st, 70f, "no cost, it refills while walking");
        }

        // a stand-in for the mountain-foot way (the terrain gate's way out: body 15-22 deg, step bits to 29 deg, nothing over 30 for long):
        // 600 m at 20 deg with a 12 m bit at 28 deg every 80 m
        [Test] public void TheMountainFootWayIsPassableWithRests()
        {
            float Deg(float x) => (x % 80f) > 60f && (x % 80f) < 72f ? 28f : 20f;
            var t = Go(S(), Deg, 600f, false, 0f, true);
            Debug.Log($"STAM1 mountain-foot stand-in (600 m, 20 deg, 28 deg bits): {t.Time / 60f:0.0} min, {t.Rests} rests ({t.Rested:0} s standing), spent {t.Spent:0}");
            Assert.IsTrue(t.Done); Assert.IsFalse(t.Refused); Assert.AreEqual(0, t.Rests, "STAM-3: walking forces no rests"); Assert.AreEqual(0f, t.Spent, 1e-4f); Assert.Less(t.Time, 1800f);
        }

        [Test] public void A15kgRoundCostsOnlyOverTheFreeLoad()
        {
            var s = S();
            var free = Go(s, _ => 0f, 100f, false, s.stamina.freeKg, false);
            var round = Go(s, _ => 0f, 100f, false, s.stamina.freeKg + 5f, false); // STAM-2 12-18: freeKg 10 -> 20, so 5 kg over it (was 15 kg flat)
            Debug.Log($"STAM1 100 m flat firm: carrying {s.stamina.freeKg} kg spent {free.Spent:0.0}; carrying {s.stamina.freeKg + 5f} kg spent {round.Spent:0.0} ({round.Time:0} s)");
            Assert.AreEqual(0f, free.Spent, 1e-4f); Assert.Greater(round.Spent, 10f, "noticeable");
        }

        [Test] public void RunningFromEmptyIsRefusedUntilBackOverRecoverAt()
        {
            var s = S(); var go = new GameObject("stam1");
            try
            {
                int n = 41; var d = new GroundData(Vector2.zero, n, n, 0.5f);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0f, GroundKind.FrozenSoil);
                go.transform.position = new Vector3(10f, 0f, 10f);
                go.AddComponent<CharacterController>(); var w = go.AddComponent<Walker>(); w.Ground = d;
                var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.Data = d; b.ResetStamina();
                bool Runs(out float top) { var st = new WalkStep(); b.Step(w, Vector3.forward, true, 0.02f, ref st); top = st.Target.magnitude; return st.Sprinting; }
                Assert.IsTrue(Runs(out _), "full: a run");
                b.Stamina = 0f; b.Exhausted = true;
                Assert.IsFalse(Runs(out float walkTop), "empty: no run"); Assert.AreEqual(s.player.walkSpeed * s.climb.walkSpeedMul, walkTop, 1e-3f, "empty: a normal walk (PLAY-1: x walkSpeedMul)");
                b.Stamina = s.stamina.recoverAt - 1f; Assert.IsFalse(Runs(out _), "under recoverAt: still no run");
                IStamina stam = b; Assert.AreEqual(s.stamina.exhaustedSwingTimeMul, stam.SwingTimeMul, 1e-5f, "exhausted: swings slower");
                b.Stamina = s.stamina.recoverAt + 1f; b.Exhausted = false; Assert.IsTrue(Runs(out _), "back over recoverAt: a run");
                Assert.AreEqual(1f, stam.SwingTimeMul, 1e-5f);
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test] public void SwingsSpendAndColdLowersTheTopAndAFireRefillsFaster()
        {
            var s = S(); var r = s.stamina; var go = new GameObject("stam1b");
            try
            {
                var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.ResetStamina(); IStamina i = b;
                int swings = 0; while (!b.Exhausted && swings < 500) { i.Swing(1.5f); swings++; }
                Debug.Log($"STAM1 swings from full to empty: {swings} (cost {r.swingCost} each)");
                Assert.AreEqual(Mathf.CeilToInt(r.max / r.swingCost), swings);
            }
            finally { Object.DestroyImmediate(go); }
            Assert.AreEqual(0.6f, MoveRules.TopShare(r, 0f), 1e-3f); Assert.AreEqual(1f, MoveRules.TopShare(r, 50f), 1e-3f); Assert.AreEqual(1f, MoveRules.TopShare(r, 100f), 1e-3f);
            float prev = 0f; for (float wm = 0f; wm <= 100f; wm += 1f) { float t = MoveRules.TopShare(r, wm); Assert.GreaterOrEqual(t, prev - 1e-4f, "the top never falls as warmth rises"); prev = t; }
            bool ex = false;
            float cold = MoveRules.StaminaStep(r, 50f, 100f, 0f, false, false, 0f, 0f, false, false, 1f, ref ex);
            float fire = MoveRules.StaminaStep(r, 50f, 100f, 0f, false, false, 0f, 0f, false, true, 1f, ref ex);
            Assert.AreEqual((cold - 50f) * r.fireRefillMul, fire - 50f, 1e-4f, "a fire refills x fireRefillMul");
            Assert.AreEqual(60f, MoveRules.StaminaStep(r, 90f, 60f, 0f, false, false, 0f, 0f, false, false, 1f, ref ex), 1e-4f, "never over the top");
            Assert.AreEqual(50f, MoveRules.StaminaStep(r, 50f, 100f, 0f, false, false, 0f, 0f, true, false, 1f, ref ex), 1e-4f, "no refill during a swing");
            Debug.Log($"STAM1 refill: standing {r.refillRest}/s, easy walking {r.refillMoving}/s, x{r.fireRefillMul} at a fire (felt heat {r.fireRefillFromC} C or more); top at warmth 0/25/50: {MoveRules.TopShare(r, 0f):0.00}/{MoveRules.TopShare(r, 25f):0.00}/{MoveRules.TopShare(r, 50f):0.00}");
        }
    }
}
