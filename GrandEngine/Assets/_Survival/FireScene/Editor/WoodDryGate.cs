using System.Collections.Generic;
using System.Collections;
using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // DRY-1 gate (leg 17, Survival_Fire2, real keys): the campfire is laid, lit and fed by keys; a 35% wet log is put down (Q) a step
    // back from it (1 m from its middle) and another 3 m off; both are watched drying, then thrown in (F, X) and timed to catch.
    // Then a blizzard (wind held low): a dry log laid in the open grows a snow cap and stays dry inside, one laid under the board gets
    // none; the capped log is picked up (the shake) and laid by the fire, and its water is watched. Stills from the player's camera:
    // wet, drying (steam), dry, capped, under the board. The wet log is the store's own log, wetted in the hands by the gate
    public static partial class WoodFireGate
    {
        static bool dryOnly;
        public static void RunDry() { dryOnly = true; snowOnly = true; Run(); } // about 30 min of game, fast
        // (D) the dry leg from the command line (windowed): exits 0 on PASS, 1 on FAIL (errors or a leg not reached)
        public static void RunDryAndQuit() { RunDry(); UnityEditor.EditorApplication.update += QuitWhenDone; }
        // a leg's goal not met by the model (the walk and the keys got there, the result did not): counts as not reached
        static void Miss(string s) { notReached++; Log("NOT REACHED: " + s); }
        static string W(WoodPiece p) => $"{p.Wet * 100f:0}% wet, snow {p.SnowKg:0.000} kg{(p.AnyHot ? ", ALIGHT" : "")}";
        static float Dist(Vector3 a, Vector3 b) => Vector2.Distance(Xz(a), Xz(b));
        // the walk with the far look (Far: a near look point makes the body circle it)
        static IEnumerator Go(Vector3 to, float within = 0.3f, float maxS = 20f)
        {
            int n = Mathf.CeilToInt(maxS * 30f); keys.Add(Key.W);
            for (int k = 0; k < n && Dist(Body.position, to) > within; k++) { AimStep(Far(to), 6f); yield return Ticks(1); }
            keys.Remove(Key.W); yield return Ticks(8);
            if (Dist(Body.position, to) > within + 0.3f) Log($"STUCK walking: {Dist(Body.position, to):0.0} m off");
        }
        // put the top piece in the hands down at `at` (Q): stand `back` m from it on the side of `from`, crosshair on the ground there
        static IEnumerator LayAt(WoodFireRig r, Vector3 at, Vector3 from, float back = 1.45f)
        {
            var d = Xz(from) - Xz(at); d = d.sqrMagnitude > 1e-4f ? d.normalized : Vector2.down;
            yield return Go(new Vector3(at.x + d.x * back, Body.position.y, at.z + d.y * back));
            at.y = O.Snow.Field.Data.SurfaceHeight(at.x, at.z); pitchSign = 1f; yield return AimAt(at, 1.5f);
            int h = r.Hands.Count; yield return Tap(Key.Q); if (r.Hands.Count == h) Log("STUCK Q laid nothing");
        }
        static IEnumerator TakeIt(WoodFireRig r, WoodPiece p, Vector3 from)
        {
            var d = Xz(from) - Xz(p.Mid); d = d.sqrMagnitude > 1e-4f ? d.normalized : Vector2.down;
            yield return Go(new Vector3(p.Mid.x + d.x * 1.8f, Body.position.y, p.Mid.z + d.y * 1.8f)); pitchSign = 1f; yield return AimAt(p.Mid, 1.5f);
            for (int k = 0; k < 4 && r.Aimed != p; k++) yield return AimAt(p.Mid + Vector3.up * 0.01f, 0.5f);
            int h = r.Hands.Count; yield return Tap(Key.F); if (r.Hands.Count == h) Log($"STUCK F did not take the {p.Kind} (aimed {(r.Aimed != null ? r.Aimed.Kind : "nothing")})");
        }
        static IEnumerator FeedLog(WoodFireRig r) { WoodPiece p = null; yield return Get(x => p = x); if (p != null) yield return ThrowIn(r); }
        static IEnumerator FeedOne(WoodFireRig r, string kind) { WoodPiece p = null; for (int k = 0; k < 3 && p == null; k++) yield return Fetch(kind, x => p = x); if (p != null) yield return ThrowIn(r); else if (kind != "log") yield return FeedLog(r); }
        // a log from the store (F), up to three tries (the crosshair can miss a log in the heap)
        static IEnumerator Get(System.Action<WoodPiece> got)
        {
            var r = R; WoodPiece p = null;
            for (int k = 0; k < 3 && p == null; k++)
            {
                var q = InStore(r, "log", "round"); if (q == null) { Log("STUCK no log or round left in the store"); break; }
                var from = k == 0 ? r.CampAt : q.Mid + Quaternion.Euler(0f, 120f * k, 0f) * (r.CampAt - q.Mid);
                yield return TakeIt(r, q, from); if (Top(r) == q) p = q;
            }
            got(p);
        }
        static IEnumerator Look(WoodFireRig r, WoodPiece p, string name, string note)
        {
            var d = Xz(Body.position) - Xz(p.Mid); if (d.magnitude > 2.4f || d.magnitude < 1.5f) { d = d.sqrMagnitude > 1e-4f ? d.normalized : Vector2.down; yield return Go(new Vector3(p.Mid.x + d.x * 1.8f, Body.position.y, p.Mid.z + d.y * 1.8f)); }
            pitchSign = 1f; yield return AimAt(p.Mid, 1.5f);
            var cam = Camera.main; if (cam != null) yield return AimAt(p.Mid - cam.transform.right * 0.55f + Vector3.up * 0.1f, 1f); // the log right of the crosshair, clear of the body
            r.DebugShown = false; yield return Still(name, note);
        }

        // the gate's second hand: a fresh dry log (12%) set straight on the fire when it falls under 15 kW, to hold a steady campfire for the 25 min leg (key feeding misses the heap too often, and the store has 8 logs)
        static int stoked; static readonly HashSet<WoodPiece> mine = new HashSet<WoodPiece>();
        static WoodPiece InStore(WoodFireRig r, params string[] kinds)
        {
            foreach (var k in kinds) { WoodPiece best = null; float bs = -1e9f; foreach (var p in r.W.Pieces) { if (p.Held || p.Kind != k || mine.Contains(p) || p.AnyHot || p.AllAsh || Vector3.Distance(p.Mid, r.StoreAt) > 2.2f) continue; if (p.Mid.y > bs) { bs = p.Mid.y; best = p; } } if (best != null) return best; }
            return null;
        }
        static float lastStoke = -1e9f;
        static void Stoke(WoodFireRig r, float wantKw = 15f)
        {
            var g = Biggest(r); if (g == null || g.Kw >= wantKw || r.SceneS - lastStoke < 90f) return; lastStoke = r.SceneS;
            var m = FireMid(r) + Vector3.up * 0.15f; var d = Quaternion.Euler(0f, 60f * stoked++, 0f) * Vector3.forward * 0.3f;
            r.W.Pieces.Add(r.W.Make(g.Kw < 6f ? "branch" : "log", 0.12f, m - d, m + d));
        }
        static IEnumerator Keep(WoodFireRig r, Vector3 look, float s) { float t1 = r.SceneS + s; while (r.SceneS < t1) { Stoke(r); yield return Hold(look, Mathf.Min(t1, r.SceneS + 10f), true, false); } }

        static IEnumerator DryLeg(WoodFireRig r)
        {
            Log($"DRY-1: dryAwayBoost {r.Fire.dryAwayBoost}, drying reach (15 kW) {WoodFire.DryReachM(r.Fire, 15f):0.0} m, snow cap {r.Fire.snowCapKgM2} kg/m2, shake {r.Fire.shakeShare:P0}, board at {r.BoardAt}");
            // 1: the campfire, by keys (fetch, the match on the lay, the wood thrown on), then fed up to a steady campfire
            LegStart("17.1 campfire by keys"); pitchSign = 1f; yield return Feed(r, "17_feed_", new float[0]);
            foreach (var kind in new[] { "branch", "branch" }) { yield return FeedOne(r, kind); yield return Hold(FireMid(r), r.SceneS + 30f, true, false); Log($"feeding up ({kind}): {Fires(r)}"); }
            var mid = FireMid(r); var g = Biggest(r); Log($"campfire: {Fires(r)}");
            if (g == null || !Flaming(r)) { Log("STUCK no campfire"); LegEnd(); yield break; }
            LegEnd(); LegStart("17.2 wet log dries a step back (35% -> 15% in 10 min)");
            var stand = StandOff(r, mid); var dir = (Xz(stand) - Xz(mid)).normalized; var d3 = new Vector3(dir.x, 0f, dir.y);
            // 2: two wet logs: one a step back (1 m from the middle), one 3 m off
            WoodPiece near = null, far = null; mine.Clear();
            yield return Get(x => near = x); yield return Get(x => far = x);
            if (near == null || far == null) { Log("STUCK no logs"); LegEnd(); yield break; }
            foreach (var p in new[] { near, far }) for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.Water = 0.35f * s.Kg; p.S[i] = s; }
            Log($"two store logs wetted in the hands to 35% (the gate's only hand on the model)");
            yield return LayAt(r, mid + d3 * 3f, mid + d3 * 4.2f); yield return LayAt(r, mid + d3 * 1f, mid + d3 * 2.2f);
            Log($"laid: near log {Dist(near.Mid, FireMid(r)):0.00} m from the fire's middle, far log {Dist(far.Mid, FireMid(r)):0.00} m; {Fires(r)}");
            yield return Look(r, near, "17_1_wet", "a 35% wet log a step back from the campfire");
            float t0 = r.SceneS, dryAt = -1f; bool steamShot = false; stoked = 0; lastStoke = -1e9f; mine.Add(near); mine.Add(far);
            while (r.SceneS - t0 < 600f)
            {
                yield return Keep(r, near.Mid, 30f);
                float kw = Biggest(r) != null ? Biggest(r).Kw : 0f;
                Log($"+{r.SceneS - t0:0} s: fire {kw:0.0} kW | near ({Dist(near.Mid, FireMid(r)):0.0} m): {W(near)}, steam {near.S[0].DryKgS * 1000f:0.00} g/s | far ({Dist(far.Mid, FireMid(r)):0.0} m): {W(far)}");
                if (!steamShot && near.S[0].DryKgS > 0f) { steamShot = true; yield return Look(r, near, "17_2_drying", $"drying: +{r.SceneS - t0:0} s, {near.Wet * 100f:0}% wet, steam {near.S[0].DryKgS * 1000f:0.00} g/s"); }
                if (dryAt < 0f && near.Wet <= 0.15f) { dryAt = r.SceneS - t0; Log($"NEAR LOG DRY (15%) after {dryAt / 60f:0.0} min"); }
                if (dryAt > 0f && r.SceneS - t0 >= Mathf.Max(dryAt, 300f)) break;
            }
            if (dryAt < 0f) Miss($"NEAR LOG NOT DRY in 10 min: {W(near)}");
            Log($"FAR LOG after {(r.SceneS - t0) / 60f:0.0} min at 3 m: {W(far)}");
            yield return Look(r, near, "17_3_dry", $"dry: {near.Wet * 100f:0}% after {(r.SceneS - t0) / 60f:0.0} min a step back");
            int left = 0; foreach (var p in r.W.Pieces) if (!p.Held && !mine.Contains(p) && Vector3.Distance(p.Mid, r.StoreAt) < 2.2f) left++;
            Log($"the gate stoked the fire {stoked} times in the leg; {left} pieces left in the store");
            LegEnd(); LegStart("17.3 both thrown in (land within 0.45 m), the dried log catches in 4 min");
            // 3: both thrown in; time to catch
            foreach (var (p, what) in new[] { (near, "dried log"), (far, "3 m log") })
            {
                float wIn = p.Wet, land = 9f;
                for (int k = 0; k < 3 && land > 0.45f; k++)
                {
                    yield return TakeIt(r, p, FireMid(r)); if (Top(r) != p) continue; yield return ThrowIn(r); yield return Ticks(20);
                    land = Dist(p.Mid, FireMid(r)); Log($"{what} landed {land:0.00} m from the fire's middle");
                }
                if (land > 0.45f) Miss($"{what} never landed in the fire (last {land:0.00} m off after 3 throws)");
                float tin = r.SceneS;
                while (!p.AnyBurning && r.SceneS - tin < 240f) yield return Hold(FireMid(r), r.SceneS + 1f, true, false);
                yield return Keep(r, FireMid(r), 20f);
                Log($"{what} thrown in at {wIn * 100f:0}% wet: {(p.AnyBurning ? $"caught after {r.SceneS - tin:0} s" : "not caught in 4 min")}; {Fires(r)}");
                if (what == "dried log" && !p.AnyBurning) Miss("the dried log did not catch in 4 min"); // the 3 m log's catch is a reading, not a goal
            }
            LegEnd(); LegStart("17.4 blizzard: the open log is capped, the board log is not");
            // 4: the blizzard (wind held at 2 m/s so the camp stays): a dry log in the open, one under the board
            O.Snow.SetWeatherNow(WeatherKind.Blizzard); Wind(2f); yield return Ticks(5);
            Log($"blizzard: snow {r.FallCmH:0.0} cm/h, wind {r.WindMs:0.0} m/s");
            WoodPiece open = null, roofed = null; yield return Get(x => open = x); if (open != null) mine.Add(open); yield return Get(x => roofed = x);
            if (open == null || roofed == null) { Log("STUCK no logs for the snow"); LegEnd(); yield break; }
            mine.Add(open); mine.Add(roofed);
            var away = (Xz(r.BoardAt) - Xz(r.CampAt)).normalized; var openAt = r.BoardAt + new Vector3(away.x, 0f, away.y) * 2f;
            yield return LayAt(r, r.BoardAt, r.BoardAt + new Vector3(-away.y, 0f, away.x) * 1.6f, 1.4f); // roofed is on top of the hands
            yield return LayAt(r, openAt, openAt + new Vector3(-away.y, 0f, away.x) * 1.4f);
            Log($"laid: open log {Dist(open.Mid, r.CampAt):0.0} m from the camp ({W(open)}), board log under the board {r.W.RoofedAt(roofed.S[0].At)} ({W(roofed)})");
            float s0 = r.SceneS;
            while (r.SceneS - s0 < 900f) { yield return Keep(r, open.Mid, 150f); Log($"+{(r.SceneS - s0) / 60f:0.0} min blizzard: open log {W(open)}, cover {open.S[0].Cover:0.00} | board log {W(roofed)}"); }
            yield return Look(r, open, "17_4_capped", $"a log in the open after {(r.SceneS - s0) / 60f:0} min of blizzard: {open.SnowKg:0.00} kg of snow on it, {open.Wet * 100f:0}% wet inside");
            yield return Look(r, roofed, "17_5_board", $"a log under the board: {roofed.SnowKg:0.00} kg of snow, {roofed.Wet * 100f:0}% wet");
            if (open.SnowKg < 0.02f) Miss($"the open log has no snow cap after 15 min of blizzard ({open.SnowKg:0.000} kg)");
            if (roofed.SnowKg >= 0.01f) Miss($"the log under the board got snow ({roofed.SnowKg:0.000} kg)");
            LegEnd(); LegStart("17.5 the capped log shaken when picked up, laid by the fire");
            // 5: the capped log picked up (the shake), laid by the fire
            float capKg = open.SnowKg; yield return TakeIt(r, open, r.CampAt); Log($"picked up: snow {capKg:0.00} -> {open.SnowKg:0.00} kg (shaken), {open.Wet * 100f:0}% wet");
            if (capKg > 0.02f && open.SnowKg >= capKg) Miss($"picking up did not shake the cap ({capKg:0.00} -> {open.SnowKg:0.00} kg)");
            Stoke(r); yield return Hold(FireMid(r), r.SceneS + 10f, true, false);
            Log($"the fire now: {Fires(r)}");
            mid = FireMid(r); if (Top(r) == open) yield return LayAt(r, mid + d3 * 1f, mid + d3 * 2.2f);
            float c0 = r.SceneS, peak = open.Wet;
            while (r.SceneS - c0 < 360f) { yield return Keep(r, open.Mid, 30f); peak = Mathf.Max(peak, open.Wet); Log($"+{r.SceneS - c0:0} s by the fire ({Dist(open.Mid, FireMid(r)):0.0} m): {W(open)}"); }
            Log($"CAPPED LOG by the fire: wet peak {peak * 100f:0}%, now {W(open)}");
            LegEnd();
            O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f);
        }
    }
}
