using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.FireScene.EditorTools
{
    // FIRE step 7, gate leg 14: the Dig2 shovel at the wood fire, by real keys and real mouse aim (no new rules: thrown snow is snow on the
    // one grid; the step 4 cover rule smothers, digging it off lets the embers breathe; a bank or a ring changes the drift like any dig).
    // 14a: a campfire, the 20-piece pile and embers smothered with loads thrown at the crosshair; the dome measured after 1, 2, 4 loads and
    //      at 1 m, the walker walked at it; dug out again with the real crosshair (no aim override); 60 s after each.
    // 14c: three campfires in a blizzard (15 m/s, 8 cm/h), 8 min: open, a bank thrown 1 m upwind, a ring dug round it at 0.9 m.
    public static partial class WoodFireGate
    {
        static bool shovelOnly;
        public static void RunShovel() { snowOnly = true; shovelOnly = true; Run(); } // leg 14 alone: the shovel at the fire (about 10 min)
        static bool bankOnly;
        public static void RunBankAndQuit() { bankOnly = true; RunShovelAndQuit(); } // 14c alone (bank and ring), then quit
        // (D) leg 14 from the command line (windowed): exits 0 on PASS, 1 on FAIL (errors or a leg not reached)
        public static void RunShovelAndQuit() { RunShovel(); UnityEditor.EditorApplication.update += QuitWhenDone; }

        static int Flames(List<WoodPiece> ps) { int n = 0; foreach (var p in ps) foreach (var s in p.S) if (s.S == SegState.Burning) n++; return n; }
        static float Surf(Vector3 p) => O.Snow.Field.Data.SurfaceHeight(p.x, p.z);
        static Vector3 OnSnow(Vector3 p) { p.y = Surf(p); return p; }
        // the dome over a fire: its top over the snow round it (a 2.5 m ring) and over the ground under the fire
        static string Dome(Vector3 at, out float overSnow)
        {
            float top = 0f; for (float x = -0.6f; x <= 0.61f; x += 0.15f) for (float z = -0.6f; z <= 0.61f; z += 0.15f) top = Mathf.Max(top, Surf(at + new Vector3(x, 0f, z)));
            float ring = 0f; for (int k = 0; k < 12; k++) { float a = k * Mathf.PI / 6f; ring += Surf(at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 2.5f); } ring /= 12f;
            float ground = Surf(at) - O.Snow.Field.DepthAt(at.x, at.z);
            overSnow = top - ring; return $"dome top {top - ring:0.00} m over the snow round it, {top - ground:0.00} m over the ground";
        }
        // the pitch sign of the mouse, measured (the gate's guess flips on a tall mound)
        static IEnumerator CalibratePitch()
        {
            var s = O.Valley.Camera.Settings; float f0 = O.Valley.Camera.Cam.transform.forward.y;
            look += new Vector2(0f, 6f / Mathf.Max(1e-4f, s.mouseSens)); yield return Ticks(4);
            float f1 = O.Valley.Camera.Cam.transform.forward.y; pitchSign = f1 > f0 ? 1f : -1f;
            look += new Vector2(0f, -6f / Mathf.Max(1e-4f, s.mouseSens)); yield return Ticks(4);
            Log($"mouse: +y looks {(pitchSign > 0f ? "up" : "down")} (pitch sign {pitchSign:+0;-0})");
        }
        // aim with the real mouse until the crosshair is on p (or time runs out); no flipping
        static IEnumerator Aim(Vector3 p, float secs = 1.5f) { int n = Mathf.CeilToInt(secs * 30f); for (int k = 0; k < n; k++) { if (AimStep(p)) { yield return Ticks(2); yield break; } yield return Ticks(1); } }
        // one shovel load by real keys and the real crosshair: aim at the snow, press and hold (the load grows), turn to the target, release
        static IEnumerator Load(Vector3 from, Vector3 to, System.Action<float, string> done)
        {
            var dig = O.Dig; from = OnSnow(from); to = OnSnow(to);
            yield return Aim(from, fixOnly ? 2f : 1f); string aim = CrossOn(from);
            lmb = true; for (int q = 0; q < 30; q++) { AimStep(OnSnow(from)); yield return Ticks(1); }
            float load = dig.Load; string st = dig.Status;
            for (int q = 0; q < 30; q++) { AimStep(OnSnow(to)); yield return Ticks(1); }
            if (fixOnly) { int ok = 0; for (int q = 0; q < 60 && ok < 3; q++) { ok = AimStep(OnSnow(to)) ? ok + 1 : 0; yield return Ticks(1); } } // leg 16: release only once the crosshair is on the target
            lmb = false; for (int q = 0; q < 20; q++) { AimStep(OnSnow(to)); yield return Ticks(1); } yield return Ticks(10);
            done(load, $"{aim}{(st.Length > 0 ? $", said '{st}'" : "")}");
        }
        // where the game's crosshair is (Dig2's own ray): on the snow surface, under it (through the snow), or nothing
        static string CrossOn(Vector3 want)
        {
            var dig = O.Dig; if (!dig.HasAim) return "crosshair: NOTHING (sky)";
            var a = dig.AimPoint; float s = Surf(a), off = Vector2.Distance(Xz(a), Xz(want));
            var d = O.Snow.Field.Data; d.Nearest(a.x, a.z, out int ci, out int cj); float firm = d.FirmAt(ci, cj);
            string where = a.y >= s - 0.08f ? "on the snow" : $"{s - a.y:0.00} m UNDER the snow surface ({(Mathf.Abs(a.y - firm) < 0.12f ? "on the firm layer" : $"firm {firm - a.y:+0.00;-0.00} m")})";
            return $"crosshair {where}, {off:0.00} m from the aim point{(dig.AimInReach ? "" : ", OUT OF REACH")}";
        }

        static IEnumerator ShovelLeg(WoodFireRig r)
        {
            var dig = O.Dig; Wind(0f); O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); yield return Ticks(5); yield return CalibratePitch();
            foreach (var kind in bankOnly ? new string[0] : new[] { "campfire", "pile", "embers" })
            {
                r.Setup(); yield return Ticks(10); Wind(0f);
                r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
                var fwd = Body.forward; fwd.y = 0f; fwd.Normalize(); var side = Vector3.Cross(Vector3.up, fwd);
                var at = Body.position + fwd * 2.2f; ResetSnow(O.Snow.Field, at, 6f, 0.3f); yield return Ticks(3);
                at.y = Surf(at); var mine = BuildFire(r, at, kind); var stand = Body.position;
                Time.captureDeltaTime = 0.2f; float till = r.SceneS + (kind == "embers" ? 20f : 60f); while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
                LegStart($"14a {kind} smothered by thrown loads"); Log($"14a {kind}: before: {SnowOn(r, mine, at)} | {Fires(r)}");
                yield return Tap(Key.Digit1); if (dig.Tool.ToString() != "Shovel") Log($"STUCK key 1: tool {dig.Tool}");
                int loads = 0, flamesOut = -1; float moved0 = dig.SnowMoved; int cap = kind == "pile" ? 16 : kind == "campfire" ? 14 : 4;
                for (int k = 0; k < cap; k++)
                {
                    // fresh snow behind and to the sides of the stand (never the dome), thrown onto the fire's middle
                    var sc = at - fwd * 1.6f + side * (((k % 5) - 2) * 0.55f) - fwd * ((k / 5) * 0.5f) + side * 1.6f * ((k / 5) % 2 == 0 ? 1f : -1f);
                    float load = 0f; string how = ""; yield return Load(sc, at, (l, h) => { load = l; how = h; }); loads++;
                    int fl = Flames(mine); if (fl == 0 && flamesOut < 0) flamesOut = loads; if (fl > 0 && flamesOut > 0) { Log($"14a {kind}: flames came back after load {loads}"); flamesOut = -1; }
                    string dome = Dome(at, out float over);
                    Log($"14a {kind} load {loads}: {load:0.00} m3 ({how}); {dome}; {SnowOn(r, mine, at)} | flames {fl} | {Fires(r)}");
                    if (kind == "campfire" && (loads == 1 || loads == 2 || loads == 4)) yield return WalkAtDome(r, at, fwd, side, $"after {loads} load{(loads > 1 ? "s" : "")}");
                    if (kind == "campfire" && loads > 4 && Surf(at) - (at.y - 0.3f) >= 1.0f) { Log($"14a campfire: dome 1 m over the fire's ground after {loads} loads"); yield return WalkAtDome(r, at, fwd, side, "at 1 m"); break; }
                    if (kind == "embers" && flamesOut > 0 && loads >= 3) break;
                }
                Log($"14a {kind}: flames out after load {flamesOut}; {dig.SnowMoved - moved0:0.00} m3 moved in {loads} loads");
                if (flamesOut < 0) Miss($"14a {kind}: flames not out after {loads} loads");
                if (dig.SnowMoved - moved0 < 0.01f) Miss($"14a {kind}: no snow thrown");
                Time.captureDeltaTime = 0.2f; till = r.SceneS + 60f; while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
                Log($"14a {kind} +60 s: {SnowOn(r, mine, at)} | {(HotOf(mine, r) ? "alight (glowing under)" : "out")} | flames {Flames(mine)}");
                yield return SideStill(r, at, fwd, side, $"14a_{kind}_smothered", $"{kind} after {loads} loads + 60 s");
                // dig it out with the REAL crosshair (no aim override): back at the stand, 2.2 m off; scoop the dome, throw it aside
                LegEnd(); LegStart($"14a {kind} dug out with the real crosshair");
                yield return WalkRound(at, 2.2f, 30f); Log($"14a {kind} dig-out from {Vector2.Distance(Xz(Body.position), Xz(at)):0.0} m"); int outLoads = 0;
                for (int k = 0; k < 12; k++)
                {
                    var tg = at + side * ((k % 3) - 1) * 0.25f - fwd * 0.2f;
                    float load = 0f; string how = ""; yield return Load(tg, at + Vector3.Cross(Vector3.up, (at - Body.position).normalized) * 2.4f, (l, h) => { load = l; how = h; });
                    Log($"14a {kind} dig-out {k + 1}: {load:0.00} m3 off ({how}); {SnowOn(r, mine, at)}; wood spread {Moved(mine, at):0.00} m");
                    if (load > 0.01f) outLoads = k + 1;
                    if (Surf(at) - at.y < 0.05f && load < 0.01f) break;
                }
                Time.captureDeltaTime = 0.2f; till = r.SceneS + 60f; while (r.SceneS < till) yield return Ticks(1); Time.captureDeltaTime = 1f / 30f;
                Log($"14a {kind}: dug out in {outLoads} loads; +60 s: {SnowOn(r, mine, at)} | {(HotOf(mine, r) ? (Flames(mine) > 0 ? "BURNING AGAIN" : "glowing again") : "out")} | {Fires(r)}");
                if (outLoads == 0) Miss($"14a {kind}: the dig-out moved no snow"); else if (Surf(at) - at.y >= 0.05f) Miss($"14a {kind}: still {(Surf(at) - at.y) * 100f:0} cm of snow over the fire after the dig-out");
                LegEnd();
                yield return SideStill(r, at, fwd, side, $"14a_{kind}_dugout", $"{kind} dug out + 60 s");
            }
            LegStart("14c bank and ring built by keys"); yield return BankAndRing(r); LegEnd();
            O.Snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); r.Setup(); yield return Ticks(5);
        }
        static float Moved(List<WoodPiece> ps, Vector3 at) { float m = 0f; foreach (var p in ps) m = Mathf.Max(m, Vector2.Distance(Xz(p.Mid), Xz(at))); return m; }

        // the player mover's own reading this frame (MoveBody, read by name: the gate does not reference the Move assembly)
        static string MoverState()
        {
            var mb = Body.GetComponent("MoveBody"); if (!mb) return "no MoveBody";
            var t = mb.GetType(); string F(string n) { var f = t.GetField(n); return f == null ? "?" : f.GetValue(mb) is float v ? v.ToString("0.00") : f.GetValue(mb).ToString(); }
            return $"mover: slope {F("SlopeDeg")} deg, refused {F("Refused")}, scramble {F("Scramble")}, fall line {F("FallDeg")} deg, sliding {F("Sliding")}, loose {F("Loose")} m, speed share {F("SpeedShare")}, sink share {F("SinkShare")}";
        }
        // walk; held up: log what stops it, side-step 2.5 m (left, then right) round it and go on; STUCK only if still short
        static IEnumerator WalkRound(Vector3 to, float within, float maxS)
        {
            for (int t = 0; t < 3; t++)
            {
                yield return Walk(to, within, maxS / 3f, false);
                if (Vector2.Distance(Xz(Body.position), Xz(to)) <= within + 0.15f) yield break;
                Log($"held up {Vector2.Distance(Xz(Body.position), Xz(to)):0.0} m short at {Body.position}: {Blocker(to)}");
                var d = (Xz(to) - Xz(Body.position)).normalized; var sd = new Vector3(-d.y, 0f, d.x) * (t == 0 ? 2.5f : -5f);
                yield return Walk(Body.position + sd, 0.4f, 6f, false);
            }
            yield return Walk(to, within, 10f);
        }
        // what the player's capsule meets going on toward p: the collider's name, its surface angle and height; the snow's own slope there
        static string Blocker(Vector3 p)
        {
            var cc = Body.GetComponent<CharacterController>(); var c = Body.position + cc.center; float h = Mathf.Max(0f, cc.height * 0.5f - cc.radius);
            var dir = Xz(p) - Xz(Body.position); var d3 = new Vector3(dir.x, 0f, dir.y).normalized;
            string snowSlope = $"snow slope ahead {Mathf.Atan2(Surf(Body.position + d3 * 0.6f) - Surf(Body.position + d3 * 0.2f), 0.4f) * Mathf.Rad2Deg:0} deg";
            string limits = $"controller slope {cc.slopeLimit:0} deg, step {cc.stepOffset:0.00} m, radius {cc.radius:0.00} m";
            var hits = Physics.CapsuleCastAll(c - Vector3.up * h, c + Vector3.up * h, cc.radius * 0.95f, d3, 0.6f, ~0, QueryTriggerInteraction.Ignore);
            var sb = new System.Text.StringBuilder();
            foreach (var x in hits) { if (x.collider.transform.IsChildOf(Body)) continue; sb.Append($"{x.collider.name} ({x.collider.GetType().Name}) at {x.distance:0.00} m, face {Vector3.Angle(x.normal, Vector3.up):0} deg, {x.point.y - Body.position.y:0.00} m over the feet; "); }
            return (sb.Length > 0 ? sb.ToString() : "no collider within 0.6 m; ") + snowSlope + "; " + limits + "; " + MoverState();
        }
        // con 4: walk straight at the dome's middle from 3 m: does the walker climb onto it or stop at its foot?
        static IEnumerator WalkAtDome(WoodFireRig r, Vector3 at, Vector3 fwd, Vector3 side, string when)
        {
            var back = Body.position; var start = OnSnow(at - side * 3f); yield return Walk(start, 0.3f);
            float y0 = Body.position.y, top = Surf(at), best = 99f, yMax = y0;
            keys.Add(Key.W); for (int k = 0; k < 150; k++) { AimStep(new Vector3(at.x, Body.position.y + 0.2f, at.z), 6f); yield return Ticks(1); best = Mathf.Min(best, Vector2.Distance(Xz(Body.position), Xz(at))); yMax = Mathf.Max(yMax, Body.position.y); if (best < 0.25f) break; }
            Log($"14b what stops it ({when}, W still held): {Blocker(at)}");
            keys.Remove(Key.W); yield return Ticks(6);
            Log($"14b walk at the dome ({when}): came within {best:0.00} m of its middle, feet rose {yMax - y0:0.00} m of the {top - y0:0.00} m to its top -> {(best < 0.5f ? "STEPPED ONTO IT" : "BLOCKED at its foot")}");
            yield return WalkRound(back, 0.3f, 30f);
        }
        // a side still for the director: 3 m off, 1.2 m over the highest snow between, readout, HUD, body and falling snow hidden
        static IEnumerator SideStill(WoodFireRig r, Vector3 at, Vector3 fwd, Vector3 side, string name, string note)
        {
            var s = new Site { Name = name, At = at, Mine = new List<WoodPiece>() }; foreach (var p in r.W.Pieces) if (!p.Held && Vector2.Distance(Xz(p.Mid), Xz(at)) < 1f) s.Mine.Add(p);
            Log($"still {name}: {note}");
            yield return DirectorShots(r, new List<Site> { s }, new[] { at }, side, fwd, "");
        }

        // 14c: three campfires on levelled ground across the wind, 12 m apart: open, a bank (thrown snow 1 m upwind), a ring (dug round at 0.9 m);
        // built in calm by real keys, then 8 min of blizzard; stills at 8 min
        static IEnumerator BankAndRing(WoodFireRig r)
        {
            var snow = O.Snow; r.Setup(); yield return Ticks(10); snow.SetWeatherNow(WeatherKind.Calm); Wind(0f); yield return Ticks(3);
            ResetSnow(snow.Field, r.CampAt, 9f, 0.3f); yield return Ticks(3); // 14a's domes, dug heaps and throws cleared off the way out
            snow.SetWeatherNow(WeatherKind.Blizzard); var to = snow.WindToward; snow.SetWeatherNow(WeatherKind.Calm); Wind(0f);
            var cross = new Vector3(to.y, 0f, -to.x); var t3 = new Vector3(to.x, 0f, to.y); var camp = r.CampAt;
            Vector3 At(float c, float d) { var q = camp + cross * c + t3 * d; q.y = snow.Field.Data.SurfaceHeight(q.x, q.z); return q; }
            foreach (var c in new[] { -10f, -22f, -34f }) Level(snow.Field.Data, At(c, 0f), cross, t3, true);
            var sites = new List<Site> { new Site { Name = "14c_open", At = At(-34f, 0f) }, new Site { Name = "14c_bank", At = At(-22f, 0f) }, new Site { Name = "14c_ring", At = At(-10f, 0f) } };
            r.W.Pieces.RemoveAll(p => !p.Held && Vector2.Distance(Xz(p.Mid), Xz(r.CampAt)) < 1.3f);
            foreach (var s in sites) { ResetSnow(snow.Field, s.At, 5f, 0.3f); s.At.y = Surf(s.At); s.Mine = BuildFire(r, s.At, "campfire"); }
            yield return Tap(Key.Digit1);
            // the bank: stand 2.2 m to the side of the fire; 6 loads from fresh snow on the far side, thrown 1 m upwind (a 1.2 m wide band)
            { var s = sites[1]; yield return WalkRound(OnSnow(s.At + cross * 2.2f), 0.4f, 45f); float sum = 0f;
              for (int k = 0; k < 6; k++) { var from = s.At + cross * (3.4f + (k / 3) * 0.5f) + t3 * (((k % 3) - 1) * 0.6f); var tg = s.At - t3 * 1.0f + cross * (((k % 3) - 1) * 0.4f); float l = 0f; yield return Load(from, tg, (x, h) => l = x); sum += l; }
              if (sum < 0.05f) Miss($"14c bank: only {sum:0.00} m3 thrown");
              Log($"14c bank: 6 loads, {sum:0.00} m3; top 1 m upwind {Surf(s.At - t3) - s.At.y:0.00} m over the fire's snow; shelter at the fire {r.W.Snow.ShelterAt(Xz(s.At)):0.00}"); }
            // the ring: stand 2.2 m off; 8 scoops at 0.9 m round the fire, each thrown 2.5 m out on the far side of the stand
            { var s = sites[2]; var stand = OnSnow(s.At + cross * 2.2f); yield return WalkRound(stand, 0.4f, 45f); float sum = 0f;
              for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; var from = s.At + (cross * Mathf.Cos(a) + t3 * Mathf.Sin(a)) * 0.9f; var tg = stand + cross * 1.2f + t3 * ((k % 3) - 1) * 0.8f; float l = 0f; yield return Load(from, tg, (x, h) => l = x); sum += l; }
              float ringDepth = 0f; for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; ringDepth += snow.Field.DepthAt(s.At.x + Mathf.Cos(a) * 0.9f * cross.x + Mathf.Sin(a) * 0.9f * t3.x, s.At.z + Mathf.Cos(a) * 0.9f * cross.z + Mathf.Sin(a) * 0.9f * t3.z); }
              if (sum < 0.05f) Miss($"14c ring: only {sum:0.00} m3 dug");
              Log($"14c ring: 8 loads, {sum:0.00} m3; snow left in the ring {ringDepth / 8f * 100f:0} cm (was 30)"); }
            yield return WalkRound(OnSnow(At(-22f, 0f) + cross * 6f - t3 * 4f), 0.5f, 45f);
            foreach (var s in sites) s.W0 = WaterShare(s.Mine);
            snow.SetWeatherNow(WeatherKind.Blizzard); yield return Ticks(3); float t0s = r.SceneS;
            Log($"14c blizzard: wind {r.WindMs:0} m/s, snow {r.FallCmH:0} cm/h; shelter open {r.W.Snow.ShelterAt(Xz(sites[0].At)):0.00}, bank {r.W.Snow.ShelterAt(Xz(sites[1].At)):0.00}, ring {r.W.Snow.ShelterAt(Xz(sites[2].At)):0.00}");
            float next = 120f;
            while (r.SceneS - t0s < DirectorAtS)
            {
                yield return Hold(Body.position + Body.forward * 3f, r.SceneS + 5f, true, false);
                foreach (var s in sites) if (s.OutS < 0f && !HotOf(s.Mine, r)) s.OutS = r.SceneS - t0s;
                if (r.SceneS - t0s >= next) { next += 120f; foreach (var s in sites) Log($"14c {s.Name} +{(r.SceneS - t0s) / 60f:0} min: {SnowOn(r, s.Mine, s.At)} | {(HotOf(s.Mine, r) ? "alight" : "out")}"); }
            }
            foreach (var s in sites) Log($"14c {s.Name} 8 min: {(s.OutS < 0f ? "alight" : $"out at {s.OutS / 60f:0.0} min")}; {SnowOn(r, s.Mine, s.At)}; wet {s.W0:P0} -> {WaterShare(s.Mine):P0}");
            yield return DirectorShots(r, sites, new[] { sites[0].At, sites[1].At, sites[2].At }, cross, t3);
        }
    }
}
