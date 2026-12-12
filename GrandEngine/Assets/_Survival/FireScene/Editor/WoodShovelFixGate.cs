using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // SHOVEL-FIX gate (leg 16): the two shovel fixes by real keys and the real mouse (no AimOverride), in Survival_Fire2 and in
    // Survival_One. The crosshair lands on the snow (a heap, loose snow); the walker climbs a 1-, 2- and 4-load heap from its
    // gentlest side; Fire2: a campfire and a pile smothered and dug out; One: a 16-load dome dug out; both: a bank thrown 2 m
    // upwind through 8 min of blizzard. "too far" = a load that took nothing because the crosshair was out of reach.
    public static partial class WoodFireGate
    {
        static bool fixOnly, fixOne;
        const string OnePath = "Assets/_Survival/Scenes/Survival_One.unity";
        public static void RunShovelFix() { snowOnly = true; fixOnly = true; fixOne = false; Run(); }   // Survival_Fire2, about 25 min
        public static void RunShovelFixOne() { snowOnly = true; fixOnly = true; fixOne = true; Run(); } // Survival_One, about 15 min
        // PRESS-PROBE (Lead 12-12): the walk on bare 0.3 m powder, then the walk onto the 2-load heap, traced every 10 cm; no rule changes
        static bool probe;
        public static void RunShovelProbe() { snowOnly = true; fixOnly = true; fixOne = false; probe = true; Run(); }
        public static void RunShovelProbeOne() { snowOnly = true; fixOnly = true; fixOne = true; probe = true; Run(); }
        // walk steering: the camera looks 25 m out along the line from the body to the goal, level (as Walk does). Looking at a point
        // close by sent the body past it (the camera sits over the shoulder), and it circled the goal at about 0.85 m
        static Vector3 Far(Vector3 to) { var d = (Xz(to) - Xz(Body.position)).normalized; return Body.position + new Vector3(d.x, 0f, d.y) * 25f + Vector3.up * 1.6f; }
        static Vector3 trLast; static int trStill;
        static void TraceStart() { trLast = Body.position; trStill = 0; }
        // one line each 10 cm walked (or each 1 s standing): the snow under the feet, the firm ground ahead, the walker's speed and contacts
        static void Trace(string what, Vector3 mid, float y0)
        {
            var b = Body.position; trStill++; if (Vector2.Distance(Xz(b), Xz(trLast)) < 0.1f && trStill < 30) return; trStill = 0; trLast = b;
            var w = Body.GetComponent<GE.Survival.Core.Walker>(); var d2 = (Xz(mid) - Xz(b)).normalized; var dir = new Vector3(d2.x, 0f, d2.y);
            float fh = Firm(b), fa = Firm(b + dir * 0.3f), sa = Surf(b + dir * 0.3f);
            Log($"{Tag} PROBE {what}: {Vector2.Distance(Xz(b), Xz(mid)):0.00} m from the middle | feet {b.y - y0:+0.00;-0.00} | snow surface {Surf(b) - y0:+0.00;-0.00}, firm {fh - y0:+0.00;-0.00} -> loose {Surf(b) - fh:0.00} m (walker reads loose {(w ? w.SnowHere : -1f):0.00}, packed {(w ? w.CrustHere : -1f):0.00}) | 0.3 m ahead: firm slope {Mathf.Atan2(fa - fh, 0.3f) * Mathf.Rad2Deg:0} deg, surface slope {Mathf.Atan2(sa - Surf(b), 0.3f) * Mathf.Rad2Deg:0} deg | speed {(w ? w.Speed : -1f):0.00} m/s, snow factor {(w ? w.SpeedFactor : -1f):0.00}, walked vel {(w ? w.FlatVelocity.magnitude : -1f):0.00}, hits {(w ? w.Controller.collisionFlags.ToString() : "?")}, rules {(w != null && w.Rules != null ? w.Rules.GetType().Name : "none")}");
        }
        // the base line: 3 m straight across the flat 0.3 m powder (no heap), the same keys
        static IEnumerator BareWalk(Vector3 from, Vector3 to)
        {
            yield return Walk(OnSnow(from), 0.3f, 20f); float y0 = Firm(Body.position) - 0.3f; TraceStart(); float t0 = Time.time, d0 = Vector2.Distance(Xz(Body.position), Xz(to));
            keys.Add(Key.W); for (int k = 0; k < 300 && Vector2.Distance(Xz(Body.position), Xz(to)) > 0.25f; k++) { AimStep(Far(to), 6f); yield return Ticks(1); Trace("bare powder", to, y0); }
            keys.Remove(Key.W); yield return Ticks(6);
            Log($"{Tag} PROBE bare powder: walked {d0 - Vector2.Distance(Xz(Body.position), Xz(to)):0.00} of {d0:0.00} m in {Time.time - t0:0.0} s");
        }
        static float Now => R ? R.SceneS : Time.time;
        static IEnumerator Pass(float s) { Time.captureDeltaTime = 0.2f; float till = Now + s; while (Now < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f; }
        static string Tag => fixOne ? "16 One" : "16 Fire2";
        static bool TooFar(float load, string how) => load < 0.005f && (how.Contains("OUT OF REACH") || how.Contains("too far"));
        static float Top(Vector3 c) { float t = -99f; for (float x = -0.6f; x <= 0.61f; x += 0.1f) for (float z = -0.6f; z <= 0.61f; z += 0.1f) t = Mathf.Max(t, Surf(c + new Vector3(x, 0f, z))); return t; }
        static float Firm(Vector3 p) { var d = O.Snow.Field.Data; d.Nearest(p.x, p.z, out int i, out int j); return d.FirmAt(i, j); }

        static IEnumerator FixLeg(WoodFireRig r)
        {
            var dig = O.Dig; O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); yield return Ticks(5); yield return CalibratePitch();
            if (r) { r.Setup(); yield return Ticks(10); Wind(0f); r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f); }
            yield return Tap(Key.Digit1); if (dig.Tool.ToString() != "Shovel") Log($"STUCK key 1: tool {dig.Tool}");
            var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
            Log($"{Tag}: thrownPacked {dig.Settings.shovel.thrownPacked:0.00}, pressUnder {dig.Settings.shovel.pressUnder}, keep {dig.Settings.shape.levelPackKeep:0.00} (live settings), wind {O.Snow.Weather.WindMs:0} m/s");

            // 1: one heap, loads thrown onto it one at a time; after 1, 2 and 4 loads: the crosshair on it, the walk onto it
            {
                var at = Body.position + fwd * 2.4f + (r ? side * 4f : Vector3.zero); ResetSnow(O.Snow.Field, at, 4f, 0.3f); yield return Ticks(3);
                at = OnSnow(at); var stand = OnSnow(at - fwd * (fixOne ? 2.4f : 2.0f));
                if (probe) yield return BareWalk(at - fwd * 1.5f + side * 2.5f, at + fwd * 1.5f + side * 2.5f);
                yield return Walk(stand, 0.3f, 20f); float flat = Surf(at); int n = 0;
                foreach (int want in new[] { 1, 2, 4 })
                {
                    while (n < want)
                    {
                        // One: a dig tool caps the camera's look down (camPitchCapDeg: the nearest aim about 1.6 m ahead), so scoop from 2.2 m
                        var from = stand - fwd * (fixOne ? 2.2f : 1.3f) + side * (((n % 3) - 1) * 0.6f) - fwd * ((n / 3) * 0.5f);
                        float l = 0f; string h = ""; yield return Load(from, at, (x, y) => { l = x; h = y; }); n++;
                        var pl = O.Dig.LastPlan; string land = pl != null && pl.SnowPiled > 0f ? $"landed {Vector2.Distance(pl.PileAt, Xz(at)):0.00} m from the heap's mark, pressed {pl.SnowPacked:0.00} m3 of powder" : "no throw";
                        Log($"{Tag} heap load {n}: {l:0.00} m3 ({h}); {land}; top {Top(at) - flat:0.00} m over the snow, firm top {Firm(at) - (flat - 0.3f):0.00} m over the ground");
                        if (Body.position.y > 0f && Vector2.Distance(Xz(Body.position), Xz(stand)) > 0.6f) yield return Walk(stand, 0.3f, 10f);
                    }
                    yield return Aim(OnSnow(at), 1.2f); Log($"{Tag} aim at the {n}-load heap: {CrossOn(OnSnow(at))}");
                    var loose = OnSnow(at + side * 1.6f); yield return Aim(loose, 1.2f); Log($"{Tag} aim at loose snow beside it: {CrossOn(loose)}");
                    if (n == 4) { yield return Aim(OnSnow(at), 1.0f); yield return Ticks(3); still = fixOne ? "16_one_aim_heap4" : "16_fire2_aim_heap4"; yield return Ticks(3); }
                    yield return HeapWalk(at, flat, $"{n}-load heap"); if (probe && want == 2) yield break; yield return Walk(stand, 0.3f, 20f);
                }
            }

            if (r)
            {   // 2: a campfire and a pile, loads thrown on till the flames are out (cap 14 / 16); 60 s; dug out by the real crosshair
                foreach (var kind in new[] { "campfire", "pile" })
                {
                    r.Setup(); yield return Ticks(10); Wind(0f); r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
                    fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); side = Vector3.Cross(Vector3.up, fwd);
                    var at = Body.position + fwd * 2.2f; ResetSnow(O.Snow.Field, at, 6f, 0.3f); yield return Ticks(3);
                    at.y = Surf(at); var mine = BuildFire(r, at, kind); yield return Pass(60f);
                    int loads = 0, outAt = -1, cap = kind == "pile" ? 16 : 14; float moved0 = dig.SnowMoved;
                    for (int k = 0; k < cap; k++)
                    {
                        var sc = at - fwd * 1.6f + side * (((k % 5) - 2) * 0.55f) - fwd * ((k / 5) * 0.5f) + side * 1.6f * ((k / 5) % 2 == 0 ? 1f : -1f);
                        float l = 0f; string h = ""; yield return Load(sc, at, (x, y) => { l = x; h = y; }); loads++;
                        int fl = Flames(mine); if (fl == 0 && outAt < 0) outAt = loads; if (fl > 0 && outAt > 0) outAt = -1;
                        Log($"{Tag} {kind} load {loads}: {l:0.00} m3 ({h}); {Dome(at, out _)}; {SnowOn(r, mine, at)} | flames {fl}");
                        if (outAt > 0 && loads >= outAt + 1 && kind == "campfire") break;
                    }
                    Log($"{Tag} {kind}: flames out after load {outAt} (-1 = never); {dig.SnowMoved - moved0:0.00} m3 moved in {loads} loads; {Dome(at, out _)}");
                    yield return Pass(60f); Log($"{Tag} {kind} +60 s: {SnowOn(r, mine, at)} | {(HotOf(mine, r) ? "alight under" : "out")} | flames {Flames(mine)}");
                    yield return DigOut(at, kind, () => Surf(at) - at.y < 0.05f, () => SnowOn(r, mine, at));
                    yield return Pass(60f); Log($"{Tag} {kind} dug out +60 s: {SnowOn(r, mine, at)} | {(HotOf(mine, r) ? (Flames(mine) > 0 ? "BURNING AGAIN" : "glowing again") : "out")}");
                }
            }
            else
            {   // 2 (One): a dome of 16 loads on a stake, then dug out by the real crosshair
                fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); side = Vector3.Cross(Vector3.up, fwd);
                var at = Body.position + fwd * 2.2f; ResetSnow(O.Snow.Field, at, 6f, 0.3f); yield return Ticks(3); at = OnSnow(at); float flat = at.y;
                for (int k = 0; k < 16; k++)
                {
                    var sc = at - fwd * 1.6f + side * (((k % 5) - 2) * 0.55f) - fwd * ((k / 5) * 0.5f) + side * 1.6f * ((k / 5) % 2 == 0 ? 1f : -1f);
                    float l = 0f; string h = ""; yield return Load(sc, at, (x, y) => { l = x; h = y; });
                    if (k % 4 == 3) Log($"{Tag} dome load {k + 1}: {l:0.00} m3 ({h}); top {Top(at) - flat:0.00} m over the snow");
                }
                Log($"{Tag} dome: {Top(at) - flat:0.00} m over the snow, firm top {Firm(at) - flat:+0.00;-0.00} m");
                yield return DigOut(at, "dome", () => Surf(at) - flat < 0.05f, () => $"dome {Top(at) - flat:0.00} m over the snow");
            }

            // 3: a bank thrown 2 m upwind (6 loads, 1.2 m wide band); 8 min of blizzard; the bank's crest before and after
            {
                var snow = O.Snow; snow.SetWeatherNow(WeatherKind.Blizzard); var to = snow.WindToward; snow.SetWeatherNow(WeatherKind.Calm); Wind(0f);
                var cross = new Vector3(to.y, 0f, -to.x); var t3 = new Vector3(to.x, 0f, to.y);
                List<WoodPiece> mine = null;
                if (r) { r.Setup(); yield return Ticks(10); Wind(0f); r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f); }
                var at = Body.position + cross * 3f + t3 * 3f; ResetSnow(snow.Field, at, 6f, 0.3f); yield return Ticks(3); at = OnSnow(at); float flat = at.y;
                if (r) mine = BuildFire(r, at, "campfire");
                var stand = OnSnow(at + cross * 2.2f - t3 * 1.0f); yield return Walk(stand, 0.4f, 45f); float sum = 0f;
                for (int k = 0; k < 6; k++)
                {
                    var from = at + cross * (3.4f + (k / 3) * 0.5f) - t3 * (((k % 3) - 1) * 0.6f + 1.0f); var tg = at - t3 * 2.0f + cross * (((k % 3) - 1) * 0.4f);
                    float l = 0f; string h = ""; yield return Load(from, tg, (x, y) => { l = x; h = y; }); sum += l;
                    if (TooFar(l, h)) Log($"{Tag} bank load {k + 1}: too far ({h})");
                }
                var crest = at - t3 * 2.0f; float c0 = Top(crest) - flat, f0 = Firm(crest) - (flat - 0.3f);
                Log($"{Tag} bank: 6 loads {sum:0.00} m3; crest 2 m upwind {c0:0.00} m over the snow (firm {f0:0.00} m over the ground){(r ? $"; shelter at the fire {r.W.Snow.ShelterAt(Xz(at)):0.00}" : "")}");
                yield return Walk(OnSnow(at + cross * 6f + t3 * 4f), 0.5f, 30f);
                snow.SetWeatherNow(WeatherKind.Blizzard); yield return Ticks(3); float t0s = Now; float outS = -1f;
                Log($"{Tag} blizzard: wind {snow.Weather.WindMs:0} m/s");
                while (Now - t0s < 480f)
                {
                    yield return Pass(30f);
                    if (r && outS < 0f && !HotOf(mine, r)) outS = Now - t0s;
                    if (((int)(Now - t0s)) % 120 < 30) Log($"{Tag} bank +{(Now - t0s) / 60f:0} min: crest {Top(crest) - flat:0.00} m (firm {Firm(crest) - (flat - 0.3f):0.00}); snow at the fire's spot {Surf(at) - flat:+0.00;-0.00} m{(r ? $"; {SnowOn(r, mine, at)}" : "")}");
                }
                Log($"{Tag} bank 8 min: crest {c0:0.00} -> {Top(crest) - flat:0.00} m over the first snow, firm {f0:0.00} -> {Firm(crest) - (flat - 0.3f):0.00} m{(r ? $"; fire {(outS < 0f ? "alight" : $"out at {outS / 60f:0.0} min")}" : "")}");
                Time.captureDeltaTime = 1f / 30f; yield return Aim(OnSnow(crest), 1.2f); still = fixOne ? "16_one_bank_8min" : "16_fire2_bank_8min"; yield return Ticks(3);
                snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); yield return Ticks(5);
            }
        }

        // walk at the heap from 3 m out on its gentlest side (of 8), straight over its middle
        static IEnumerator HeapWalk(Vector3 at, float flat, string what)
        {
            { var hi = at; float hy = Surf(at); for (float x = -2.5f; x <= 2.51f; x += 0.1f) for (float z = -2.5f; z <= 2.51f; z += 0.1f) { var q = at + new Vector3(x, 0f, z); float y = Surf(q); if (y > hy) { hy = y; hi = q; } }
              if (Vector2.Distance(Xz(hi), Xz(at)) > 0.2f) Log($"{Tag} the {what}'s top is {Vector2.Distance(Xz(hi), Xz(at)):0.00} m from its mark: walking at the top"); at = OnSnow(hi); }
            Vector3 best = Vector3.forward; float bestSlope = 99f, top = Top(at);
            for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)); float sl = (top - Surf(at + d * 0.7f)) / 0.7f; if (sl < bestSlope) { bestSlope = sl; best = d; } }
            yield return Walk(OnSnow(at + best * 3f), 0.3f, 20f);
            float y0 = Body.position.y, yMax = y0, near = 99f;
            float tw = Time.time; if (probe) TraceStart(); keys.Add(Key.W); for (int k = 0; k < 600; k++) { AimStep(Far(at), 6f); yield return Ticks(1); if (probe) Trace(what, at, y0); near = Mathf.Min(near, Vector2.Distance(Xz(Body.position), Xz(at))); yMax = Mathf.Max(yMax, Body.position.y); if (near < 0.25f) break; }
            keys.Remove(Key.W); yield return Ticks(6);
            float need = top - y0; bool on = near < 0.5f;
            if (what.StartsWith("4")) { var f = (Xz(at) - Xz(Body.position)); var ahead = f.sqrMagnitude > 0.01f ? new Vector3(f.x, 0f, f.y).normalized : Body.forward; var across = Vector3.Cross(Vector3.up, ahead); yield return Aim(Body.position + across * 3f - Vector3.up * 0.6f, 1f); yield return Ticks(3); still = fixOne ? "16_one_on_heap4" : "16_fire2_on_heap4"; yield return Ticks(6); } // side-on, looking down: the heap in profile under the feet
            Log($"{Tag} walk onto the {what} (gentlest side, slope {Mathf.Atan(bestSlope) * Mathf.Rad2Deg:0} deg): came within {near:0.00} m of its middle in {Time.time - tw:0.0} s (20 s budget), feet rose {yMax - y0:0.00} m of the {need:0.00} m to its top (firm top {Firm(at) - y0:+0.00;-0.00} m) -> {(on ? "CLIMBED IT" : "BLOCKED")}");
        }

        // dig a dome out with the real crosshair: walk to 1.5 m, scoop its middle, throw each load 2.4 m to the side
        static IEnumerator DigOut(Vector3 at, string what, System.Func<bool> clear, System.Func<string> state)
        {
            yield return Walk(at, 1.5f, 30f);
            // the walk can overshoot inside 1.4 m, where the capped look-down cannot reach the dome's middle: step back out
            if (Vector2.Distance(Xz(Body.position), Xz(at)) < 1.4f) { var back = Xz(Body.position) - Xz(at); back = back.sqrMagnitude > 1e-4f ? back.normalized : Vector2.right; yield return Walk(OnSnow(at + new Vector3(back.x, 0f, back.y) * 1.8f), 0.2f, 10f); }
            Log($"{Tag} {what} dig-out from {Vector2.Distance(Xz(Body.position), Xz(at)):0.0} m");
            int loads = 0, tooFar = 0; float sum = 0f;
            for (int k = 0; k < 24; k++)
            {
                var tg = at + Vector3.Cross(Vector3.up, (at - Body.position).normalized) * (((k % 3) - 1) * 0.25f) - (at - Body.position).normalized * 0.2f; tg.y = at.y;
                float l = 0f; string h = ""; yield return Load(tg, at + Vector3.Cross(Vector3.up, (at - Body.position).normalized) * 2.4f, (x, y) => { l = x; h = y; });
                loads++; sum += l; if (TooFar(l, h)) tooFar++;
                Log($"{Tag} {what} dig-out {loads}: {l:0.00} m3 ({h}); {state()}");
                if (clear() && l < 0.01f) break;
            }
            Log($"{Tag} {what}: dug out in {loads} loads, {sum:0.00} m3, too far {tooFar}; {state()}");
        }
    }
}
