using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // FIRE-STATUS-1: the fire's words "Lasts the night" / "Will not last the night", in Survival_Playground with the world's rigs.
    //   wood at dusk says no; a second feeding says yes behind good walls; a gap opened says no again; the count against the real burn.
    // Set by the gate, not by the player: the clock, the wind, the logs laid on the fire, the walls (boxes in the game's own wind list,
    // as a built wall piece puts them there; not built pieces).
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireStatusGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        // FIRE-WORDS-1 (Lead 12-26, measure only): near the edge, how often do the words he SEES turn while he looks at the fire for five minutes?
        // Same scene and fire; three looks of 300 game s. A dawn is set so that the fire just lasts; and the counts are played again against every other dawn.
        //   -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireFlickerGate   (WINDOWED)
        static bool flickOnly;
        public static void FireFlickerGate() { flickOnly = true; FireStatusGate(); }
        public static void FireStatusGate() { GE.Survival.FireScene.WoodFireRig.RoofOn = GE.Survival.FireScene.WoodFireRig.FireWordsOn = true; GateGo(Switched(FireStatusRun()), PlaygroundTools.ScenePath, () => { GateInput.StopToTurn = true; var keep = System.IO.File.ReadAllBytes(PlaygroundTools.ScenePath); afterGate = () => System.IO.File.WriteAllBytes(PlaygroundTools.ScenePath, keep); PlaygroundTools.MakeScene(); }); } // TRUNK-MERGE-1: this gate measures ROOF-1 and the fire words, so it turns both switches on for its run
        static IEnumerator Switched(IEnumerator run) { try { while (run.MoveNext()) yield return run.Current; } finally { GE.Survival.FireScene.WoodFireRig.RoofOn = GE.Survival.FireScene.WoodFireRig.FireWordsOn = false; } }

        // a "Lasts the night" is right only if the real flames went on at least to dawn (a "Will not last" is the safe side and never fails here)
        static bool YesHolds(bool saidYes, float realFlamesLeftS, float dawnInS) => !saidYes || realFlamesLeftS >= dawnInS;

        // what a count goes by at one moment, kept so a jump in the counted end can be laid at one input's door (the Lead 12-26)
        sealed class CountIn
        {
            public float At, Wind, End; public Vector2 To; public List<WoodPiece> P;
            static WoodPiece Copy(WoodPiece p) => new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Fixed = p.Fixed, Alone = p.Alone };
            public static CountIn Now(WoodFireRig rig, WoodGroup g) { var sim = rig.LastStart(g, rig.LastWindAt(g), 7200f); var c = new CountIn { At = Time.time, Wind = sim.StepWind, To = sim.WindToward, P = sim.F != null ? sim.F.Pieces.Select(Copy).ToList() : new List<WoodPiece>() }; c.End = Run(rig, g, c.P, c.Wind, c.To); return c; }
            static float Run(WoodFireRig rig, WoodGroup g, IEnumerable<WoodPiece> ps, float wind, Vector2 to) { var sim = rig.LastStart(g, wind, 7200f); if (sim.F == null || sim.Done) return 0f; sim.F.Pieces.Clear(); sim.F.Pieces.AddRange(ps.Select(Copy)); sim.StepWind = wind; sim.WindToward = to; sim.F.Step(1e-4f, to, wind); rig.LastRun(sim, float.MaxValue); return sim.SureT; }
            static WoodPiece Lay(WoodPiece p, WoodPiece at) { var c = Copy(p); if (at != null) { c.A = at.A; c.B = at.B; } return c; }
            string Say() => $"{P.Count} pieces, {P.Sum(p => p.S.Sum(s => s.Kg)):0.00} kg, wind {Wind:0.00}: " + string.Join(" ", P.OrderBy(p => p.Id).Select(p => $"#{p.Id} {p.Kind} {string.Concat(p.S.Select(s => s.S == SegState.Burning ? "F" : s.S == SegState.Ember ? "e" : s.S == SegState.Ash ? "." : "c"))} {p.S.Sum(s => s.Kg):0.00} kg heat {p.S.Max(s => s.Heat):0.00} wet {p.S.Max(s => s.Wet):0.00}"));
            // the count now, with one input at a time as it was a second ago
            public static string Blame(WoodFireRig rig, WoodGroup g, CountIn a, CountIn b)
            {
                WoodPiece In(CountIn c, int id) => c.P.FirstOrDefault(p => p.Id == id); float moved = 0f; foreach (var p in b.P) { var q = In(a, p.Id); if (q != null) moved = Mathf.Max(moved, Mathf.Max((p.A - q.A).magnitude, (p.B - q.B).magnitude)); }
                float R(IEnumerable<WoodPiece> ps, float w, Vector2 to) => Run(rig, g, ps, w, to);
                return $"ends {a.End:0} -> {b.End:0} s. Now, but with the wind of a second ago {R(b.P, a.Wind, a.To):0}; without the pieces that came in ({string.Join(",", b.P.Where(p => In(a, p.Id) == null).Select(p => "#" + p.Id))}) {R(b.P.Where(p => In(a, p.Id) != null), b.Wind, b.To):0}; with those that left ({string.Join(",", a.P.Where(p => In(b, p.Id) == null).Select(p => "#" + p.Id))}) {R(b.P.Concat(a.P.Where(p => In(b, p.Id) == null)), b.Wind, b.To):0}; lying as they lay (most moved {moved * 100f:0.0} cm) {R(b.P.Select(p => Lay(p, In(a, p.Id))), b.Wind, b.To):0}; burnt as they were, lying as now {R(a.P.Select(p => Lay(p, In(b, p.Id))), a.Wind, a.To):0} | WAS {a.Say()} | IS {b.Say()}";
            }
        }

        // Line 6's cause: the same wood burnt again beside the real burn, each time with one more thing the count leaves out
        sealed class Why6
        {
            sealed class Shade : IWoodSnow { public IWoodSnow Of; public bool High; public float SurfaceAt(Vector2 p) => High ? Of.SurfaceAt(p) : -1e6f; public float Melt(Vector2 p, float r, float m) => 0f; public float ShelterAt(Vector2 p) => Of.ShelterAt(p); }
            struct Row { public float T, Wind; public Vector2 To; public string Who; public Dictionary<int, (Vector3 a, Vector3 b)> At; public float Kg, Kw; public int Flaming; }
            readonly WoodFireRig rig; readonly GE.Survival.Snow.SnowRig sn; readonly float t0, wind; readonly List<Row> rows = new List<Row>(); readonly HashSet<int> ids; readonly Vector3 at; readonly WoodFire[] f = new WoodFire[6];
            static readonly string[] names = { "as the count did it before 12-26", "+ each piece's own shelter", "+ the wind as it blew", "+ the wood moved as it moved", "+ moved, in steps of 1/30 s", "+ moved, and the real snow's height (read only)" };
            public Why6(WoodFireRig rig, GE.Survival.Snow.SnowRig sn, WoodGroup g, float wind)
            {
                this.rig = rig; this.sn = sn; this.wind = wind; at = g.At; t0 = Time.time; for (int i = 0; i < f.Length; i++) { f[i] = rig.LastStart(g, wind, 7200f).F; f[i].Snow = i >= 1 ? new Shade { Of = rig.W.Snow, High = i == 5 } : null; } ids = new HashSet<int>(f[0].Pieces.Select(p => p.Id));
            }
            static float Kg(IEnumerable<WoodPiece> ps) => ps.Sum(p => p.S.Sum(s => s.Kg));
            public void Look()
            {
                float t = Time.time - t0; if (rows.Count > 0 && t - rows[rows.Count - 1].T < 0.45f) return; var mine = rig.W.Pieces.Where(p => ids.Contains(p.Id)).ToList();
                rows.Add(new Row { T = t, Wind = rig.WindMs, To = rig.WindToward, At = mine.ToDictionary(p => p.Id, p => (p.A, p.B)), Kg = Kg(mine), Kw = rig.W.Groups.Where(q => !q.Held).Sum(q => q.Kw), Flaming = mine.Count(p => p.AnyBurning), Who = string.Join(",", rig.W.Pieces.Where(p => !p.Held && p.AnyBurning && (ids.Contains(p.Id) || (p.Mid - at).magnitude < 4f)).Select(p => (ids.Contains(p.Id) ? "" : "OTHER ") + $"{p.Kind}#{p.Id}")) });
            }
            public void Tell(float goneS)
            {
                if (rows.Count < 2) return; float outReal = 0f; foreach (var r in rows) { if (r.Flaming > 0) outReal = r.T; if (r.T - outReal >= goneS) break; }
                var line = new List<string>(); foreach (float m in new[] { 0f, 1f, 2f, 4f, 6f, 8f, 10f, 12f, 14f, 16f }) { var r = rows.LastOrDefault(x => x.T <= m * 60f); line.Add($"{m:0} min {r.Kg:0.00} kg {r.Kw:0.0} kW {r.Who}"); }
                Debug.Log($"LOOPC FIRE-STATUS WHY6 the real burn: out after {outReal / 60f:0.0} min; {string.Join(" | ", line)}");
                {   // how the real pieces moved: each one's middle, from the middle of them all at the start, and its height
                    var first = rows[0].At; var c = Vector3.zero; foreach (var v in first.Values) c += (v.a + v.b) * 0.5f / first.Count; line.Clear();
                    foreach (float m in new[] { 0f, 4f, 8f, 12f, 16f }) { var r = rows.LastOrDefault(x => x.T <= m * 60f); if (r.At == null) r = rows[0]; line.Add($"{m:0} min: " + string.Join(", ", r.At.OrderBy(x => x.Key).Select(x => { var d = (x.Value.a + x.Value.b) * 0.5f - c; return $"#{x.Key} {new Vector2(d.x, d.z).magnitude:0.00}/{d.y:+0.00;-0.00}"; }))); }
                    Debug.Log($"LOOPC FIRE-STATUS WHY6 MOVED (out from the middle / up, m) {string.Join(" | ", line)}");
                }
                for (int i = 0; i < f.Length; i++)
                {
                    int k = 0, n = 0; float now = 0f, flame = 0f, end = rows[rows.Count - 1].T; line.Clear();
                    while (now < 7200f && now - flame < goneS)
                    {
                        while (k + 1 < rows.Count && rows[k + 1].T <= now) k++; var r = rows[k]; if (i >= 3) foreach (var p in f[i].Pieces) if (r.At.TryGetValue(p.Id, out var ab)) { p.A = ab.a; p.B = ab.b; }
                        if (n % (i == 4 ? 3600 : 1200) == 0) line.Add($"{now / 60f:0} min {Kg(f[i].Pieces):0.00} kg {f[i].Groups.Sum(q => q.Kw):0.0} kW {string.Join(",", f[i].Pieces.Where(p => p.AnyBurning).Select(p => "#" + p.Id))}");
                        bool blew = i >= 2; float w = blew ? r.Wind : i > 0 ? rows[0].Wind : wind, st = i == 4 ? 1f / 30f : 0.1f; f[i].Step(st, blew ? r.To : rows[0].To, w); n++; now = n * st; if (f[i].Pieces.Any(p => p.AnyBurning)) flame = now;
                    }
                    Debug.Log($"LOOPC FIRE-STATUS WHY6 {names[i]}: out after {flame / 60f:0.0} min; {string.Join(" | ", line)}");
                }
            }
        }

        static IEnumerator FireStatusRun()
        {
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) == null || !pw.Started || pw.Relaid < 3
                || (host = Object.FindAnyObjectByType<PlaygroundHost>()) == null || !host.Ready) && Time.time - t < 120f) yield return null;
            if (pw == null || !pw.Started || host == null) { Check(false, "the playground with the world's rigs did not come up"); Done(); yield break; }
            var rig = W; var o = O; var ls = L.settings; var pl = o.Valley.Player.transform; var g = o.Valley.Ground; var sn = o.Snow; var clock = o.Clock; var cam = o.Valley.Camera;
            Time.captureFramerate = 30;
            GE.Survival.Core.OldHud.ShowTests = true; // the fire's words show, and are counted, only behind F12 since 12-25
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            GE.Survival.Core.CursorGate.Driven = Application.isBatchMode; // JOINT-17 (the Lead 1 Jan): no window in batch, the mouse counts as his, as HudModes; without it WalkTo's turns never reach the view and W is never pressed (he stood still)
            Vector3 On(Vector3 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.z), p.z);
            float night = DayClock.NightS(clock.S), day = DayClock.DayS(clock.S);
            var S = rig.Last;
            Debug.Log($"LOOPC FIRE-STATUS settings: day {day / 60f:0} min, night {night / 60f:0} min; wind eats x(1 + {rig.Fire.windEatPerMs:0.00} per m/s); wood lasts x{rig.Fire.fuelLastsMul:0.0}; burn speed x{rig.Fire.burnSpeed:0.0}; close {S.lookM} m, looking {S.lookDeg} deg, out when no flame for {S.flameGoneS} s, yes from {S.yesPastS} s past dawn, a count takes at most {S.countMs} ms of a frame");

            // The Playground holds the day at noon and has no wind rule. The gate lets the clock go and adds the camp's own wind rule
            // (Camp/WindShelter, as CampRig adds it in the world: the wind eats the wood, the wood reads the walls).
            pw.Held = false;
            var wsT = System.Type.GetType("GE.Survival.Camp.WindShelter, GE.Survival.Camp"); var campSet = UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Survival/Camp/Settings/CampSettings.asset");
            if (wsT == null || !campSet) { Check(false, "the camp's wind rule (Camp/WindShelter) or its settings were not found"); Done(); yield break; }
            var ws = rig.GetComponent(wsT) ?? rig.gameObject.AddComponent(wsT); wsT.GetField("settings").SetValue(ws, campSet);
            // as in Survival_Loop: wood lasts as the camp sets it (CampRig; the Playground burns it x1) and sticks are not joined
            float lasts0 = rig.Fire.fuelLastsMul; rig.Fire.fuelLastsMul = (float)campSet.GetType().GetField("fuelLastsMul").GetValue(campSet); var joiner = rig.GetComponent<LoopWood>(); if (joiner) joiner.settings.stickBundles = false;
            Check(rig.W.Set.fuelLastsMul > 1.5f && (!joiner || !joiner.settings.stickBundles), $"as in the game: wood lasts x{rig.W.Set.fuelLastsMul:0.0} (the Playground's own x{lasts0:0.0}), sticks are not joined");
            const float windWant = 6f; // the night's wind in the world (NightSettings.nightWindMs)
            // the wind held by the gate: a weather kind the night scene does not drive keeps the wind it is given
            void HoldWind(float ms)
            {
                var ns = rig.GetComponent<GE.Survival.FireScene.NightScene>(); var kind = GE.Survival.Snow.WeatherKind.Calm;
                if (ns && (ns.settings.mild.kind == kind || ns.settings.duskKind == kind || ns.settings.nightKind == kind)) kind = GE.Survival.Snow.WeatherKind.Clear;
                sn.SetWeatherNow(kind); sn.Weather.WindAdd = ms - sn.Settings.weather.Get(kind).windMs; sn.Weather.FallSet = 0f; rig.LastWindReset();
            }
            yield return Seconds(1.5f);
            var up = new Vector3(-sn.WindToward.x, 0f, -sn.WindToward.y).normalized; var across = Vector3.Cross(Vector3.up, up);

            // the fire: the yard's kindling pile, lit by a match (real keys), then two logs laid on it by the gate
            var lay = pw.KindlingPile; lay.y = g.SurfaceHeight(lay.x, lay.z);
            var tinder = rig.W.Pieces.Where(p => p.Kind == "twig" && !p.Held && Flat(p.Mid - lay).magnitude < 1.5f).OrderBy(p => Flat(p.Mid - lay).magnitude).ToList();
            var stand = On(lay - up * 0.2f + across * 2.4f);
            string Where(string when) { var cc = pl.GetComponent<CharacterController>(); var rb = pl.GetComponent<Rigidbody>(); var to = stand - pl.position; to.y = 0f; string hit = Physics.Raycast(pl.position + Vector3.up * 0.9f, to.normalized, out var hh, Mathf.Max(0.1f, to.magnitude)) ? $"{hh.collider.name} at {hh.distance:0.0} m" : "nothing"; return $"LOOPC FIRE-STATUS WHERE {when} (the Lead 1 Jan, check only): he at {pl.position}, ground there {g.SurfaceHeight(pl.position.x, pl.position.z):0.00}, parent {(pl.parent ? pl.parent.name : "none")}, active {pl.gameObject.activeInHierarchy}; the camp {rig.CampAt}; the kindling {lay}; the stand {stand}, {to.magnitude:0.0} m from him; controller {(cc ? $"on {cc.enabled}, grounded {cc.isGrounded}, velocity {cc.velocity}" : "none")}; body {(rb ? $"kinematic {rb.isKinematic}, velocity {rb.linearVelocity}" : "none")}; time x{Time.timeScale}, frame {Time.frameCount}, paused {UnityEditor.EditorApplication.isPaused}; between him and the stand: {hit}"; }
            Debug.Log(Where("at the start"));
            yield return Walk(stand, 0.35f, 90f);
            Debug.Log(Where("after the first walk"));
            bool lit = false; int tries = 0;
            for (; tries < 6 && !lit && tinder.Count > 0; tries++)
            {
                var tw = tinder[tries % tinder.Count]; var at = Vector3.Lerp(tw.A, tw.B, tries < tinder.Count ? 0.5f : 0.3f);
                yield return Walk(Stop(at, 1.3f), 0.3f, 30f);
                yield return Aim(at, 0.5f); yield return Seconds(0.4f); yield return Aim(at, 0.5f); yield return Frames(3);
                yield return GateInput.Tap(Key.C); float t1 = Time.time;
                while (Time.time - t1 < 4f && !lit) { lit = rig.W.Pieces.Any(p => p.AnyHot && Flat(p.Mid - lay).magnitude < 1.5f); yield return null; }
            }
            Check(lit, $"0: the kindling pile lit with a match ({tries} tries), by day, open wind {sn.Weather.WindMs:0.0} m/s");
            if (!lit) { Done(); yield break; }
            var logs = new List<WoodPiece>();
            void Feed(int n, string why, int sticks = 0, float cm = 0f)
            {
                for (int i = 0; i < sticks; i++)
                {
                    var at = lay + across * ((i % 3 - 1) * 0.1f) + Vector3.up * (0.12f + 0.03f * (i / 3)); var dir = (up * (i % 2 == 0 ? 1f : -1f) + across * ((i % 3 - 1) * 0.5f)).normalized;
                    var p = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, rig.startWet, at - dir * (ls.stickLenM * 0.5f), at + dir * (ls.stickLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir);
                }
                if (cm <= 0f) cm = ls.logMinCm + 2f;
                for (int i = 0; i < n; i++)
                {
                    var at = lay + across * (i == 0 ? -0.12f : 0.12f) + Vector3.up * 0.25f; var dir = (up + across * (i == 0 ? 0.25f : -0.25f)).normalized;
                    var p = rig.W.MakeOf(WoodFire.KindOf(cm), cm, ls.logLenM, rig.startWet, at - dir * (ls.logLenM * 0.5f), at + dir * (ls.logLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); logs.Add(p);
                }
                Debug.Log($"LOOPC FIRE-STATUS fed by the gate ({why}): {(sticks > 0 ? $"{sticks} sticks of {ls.stickCm:0.0} cm and " : "")}{n} logs of {cm:0} cm, {ls.logLenM:0.0} m, laid on the fire");
            }
            WoodGroup Fire() { WoodGroup b = null; foreach (var q in rig.W.Groups) if (!q.Held && Flat(q.At - lay).magnitude < 2f && (b == null || q.Kw > b.Kw)) b = q; return b; }
            int Hot(IEnumerable<WoodPiece> ps) => ps.Count(p => p.AnyHot);
            // two counts done since now: the second began after whatever the gate just changed
            IEnumerator Counted() { int c = rig.LastCounts; float t = Time.time; while ((rig.LastCounts < c + 2 || rig.LastBusy) && Time.time - t < 30f) yield return null; }
            IEnumerator LookAtFire() { var f = Fire(); var at = f != null ? f.At + Vector3.up * 0.15f : lay + Vector3.up * 0.2f; yield return Aim(at, 0.35f); yield return Frames(4); }
            IEnumerator Burn(float gameS, float scale)
            {
                int steps0 = rig.maxStepsPerFrame; rig.maxStepsPerFrame = Mathf.Max(steps0, Mathf.CeilToInt(scale / 30f / WoodFireRig.StepS) + 1);
                // the fire runs on game time, the clock on real time: the gate moves the clock by the same game seconds
                bool ran = !clock.Paused; clock.Paused = true; float c0 = Time.time; Time.timeScale = scale; while (Time.time - c0 < gameS) { Warm(); yield return null; } Time.timeScale = 1f; rig.maxStepsPerFrame = steps0;
                if (ran) { clock.Jump(Time.time - c0); clock.Paused = false; } yield return Frames(3);
            }
            // the count with no cap, for the gate's own lines: at this wind at the fire, min
            float Full(float windAtFire) { var f = Fire(); return f != null ? rig.LastFor(f, windAtFire, 7200f) / 60f : 0f; }
            string Fulls() => $"the count with no cap: {Full(rig.LastWindAt(Fire())):0.0} min at the wind at the fire now ({rig.LastWindAt(Fire()):0.0} m/s); {Full(0f):0.0} min in no wind, {Full(windWant):0.0} min in the open wind of {windWant:0} m/s";
            // FIRE-WORDS-COARSE-1 (the Lead 1 Jan): every gate fire counted fine and coarse; red if the coarse count is ever longer, its word differs, or its kW is more than 5 % off at a whole minute
            string coarseRed = ""; int coarseN = 0; float coarseWorst = 0f;
            void CoarseCmp(string at, WoodGroup f)
            {
                if (f == null) return; float w = rig.LastWindAt(f), hz = rig.LastDawnInS(); var a = rig.LastWholeCurve(f, w, hz, false); var b = rig.LastWholeCurve(f, w, hz, true); if (a.F == null || b.F == null) return; coarseN++;
                var sa = WoodFireRig.LastJudge(a, WoodFireRig.LastState.No, S.yesPastS); var sb = WoodFireRig.LastJudge(b, WoodFireRig.LastState.No, S.yesPastS);
                float wa = a.Wide != null ? a.Wide.T : -1f, wb = b.Wide != null ? b.Wide.T : -1f; int n = Mathf.Min(a.Curve.Count, b.Curve.Count), worstAt = -1; float worst = 0f;
                for (int k = 0; k < n; k++) { float d = Mathf.Abs(b.Curve[k] - a.Curve[k]) / Mathf.Max(a.Curve[k], S.outKw); if (d > worst) { worst = d; worstAt = k; } }
                coarseWorst = Mathf.Max(coarseWorst, worst); string bad = "";
                if (b.T > a.T) bad += $" the coarse count is {b.T - a.T:0.0} s LONGER;"; if (wb > wa && wa >= 0f) bad += $" its second count (wood apart) is {wb - wa:0.0} s LONGER;"; if (sa != sb) bad += $" the word differs ({sa} / {sb});"; if (worst > 0.05f) bad += $" kW {worst * 100f:0.0} % off at minute {worstAt};";
                if (bad != "") coarseRed += (coarseRed == "" ? "" : " | ") + at + ":" + bad;
                Debug.Log($"LOOPC FIRE-STATUS COARSE {at}: fine {a.T / 60f:0.00} min ({a.Steps} steps, {a.Ms:0} ms), coarse {b.T / 60f:0.00} min ({b.Steps} steps, {b.Ms:0} ms), {b.T - a.T:+0.0;-0.0;0} s; second count {(wa >= 0f ? $"{wa / 60f:0.00} / {wb / 60f:0.00} min" : "none")}; word {sa} / {sb}; kW at {n} whole minutes, worst {worst * 100f:0.0} % (minute {worstAt}); dawn in {hz / 60f:0.0} min, wind at the fire {w:0.0} m/s, fire {f.Kw:0.0} kW{(bad == "" ? "" : "; RED:" + bad)}");
            }
            // JOINT-17 (the Lead 1 Jan): a word claim reads the night's own length: the count with no cap against dawn, with a 35% margin (the gate's own, step 6).
            // Inside the margin a word is logged, not judged, and counted; over a third of them there and the gate says too little (UNPROVEN). `must`: the case itself has to be clear
            int wordN = 0, wordOff = 0;
            void Word(string said, string what, float holdS, float dawnS, string must = null)
            {
                wordN++; string want = holdS >= dawnS * 1.35f ? S.yes : holdS * 1.35f <= dawnS ? S.no : null; string nums = $"the count with no cap {holdS / 60f:0.0} min, dawn in {dawnS / 60f:0.0} min, margin 35%";
                if (must != null) Check(want == must, $"{what}: the case is clearly '{must}' ({nums})");
                if (want == null) { wordOff++; Debug.Log($"LOOPC FIRE-STATUS INSIDE THE MARGIN, logged, not judged: {what}: '{said}' ({nums})"); }
                else Check(said == want, $"{what}: '{said}'; by the night's own length it must be '{want}' ({nums})");
            }
            float HoldS() => Full(rig.LastWindAt(Fire())) * 60f;
            string Line() => $"holds {rig.LastLeftS / 60f:0.0} min, dawn in {rig.LastToDawnS / 60f:0.0} min, wind at the fire {rig.LastWindAtFire:0.0} m/s (shelter {(Fire() != null ? rig.LastShelterAt(Fire().At) : 0f):0.00}), fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW";

            // the judge of 7, tried first: a false yes must fail, also by one second, and at a fire that is out
            Check(!YesHolds(true, 599f, 600f) && !YesHolds(true, 0f, 1f) && YesHolds(true, 600f, 600f) && YesHolds(false, 0f, 600f), "0: the judge of 7: a yes with flames for 599 s and dawn in 600 s fails, a yes at a fire that is out fails, a yes with 600 s passes, a no passes");

            // ===== 1. he does not look: no words; he looks from close by: words; from far: none =====
            // the first feeding in the calm before dusk, as a player lays a fire: sticks on the kindling, two logs on the sticks
            Feed(2, "the first feeding, before dusk", 6);
            float tc = Time.time; while (Time.time - tc < 150f && Hot(logs) < 2) { Warm(); yield return null; }
            if (Fire() == null) { Check(false, $"1: the fire went out before the logs caught ({Time.time - tc:0} s)"); Done(); yield break; }
            clock.Set(day); yield return Frames(3); HoldWind(windWant); // dusk: the night begins, with the night's wind
            clock.Set(day); clock.Paused = true; yield return Seconds(1.2f); // the count is asked AT dusk
            Check(Hot(logs) >= 1 && Mathf.Abs(sn.Weather.WindMs - windWant) < 0.3f && rig.Fire.windEatPerMs > 0f, $"1: dusk ({clock.Face}), the logs caught after {Time.time - tc:0} s (burning or embers: {Hot(logs)} of 2); open wind {sn.Weather.WindMs:0.0} m/s (held by the gate at {windWant:0}), blowing toward ({sn.WindToward.x:0.0}, {sn.WindToward.y:0.0}); the wind eats the wood x(1 + {rig.Fire.windEatPerMs:0.00} per m/s)");
            yield return Walk(stand, 0.35f, 60f);
            yield return Aim(On(stand + across * 6f) + Vector3.up * 1.2f, 0.6f); yield return Frames(6);
            Check(rig.LastWords == "", $"1: he stands {Flat(pl.position - lay).magnitude:0.0} m from the fire and looks away: no words ('{rig.LastWords}')");
            yield return LookAtFire(); yield return Counted();
            string atDusk = rig.LastWords; float duskLeft = rig.LastLeftS;
            Word(atDusk, $"1: two logs at dusk, in the open, he looks at the fire ({Line()}; {Fulls()})", HoldS(), rig.LastDawnInS());
            Shot("firestatus_1_wood_at_dusk", null, null, "FIRE-STATUS-1: two logs at dusk in the open; the words under the crosshair");
            var far = On(lay + across * (S.lookM + 4f)); yield return Walk(far, 0.4f, 60f); yield return LookAtFire();
            Check(rig.LastWords == "", $"1: from {Flat(pl.position - lay).magnitude:0.0} m, looking at it: no words ('{rig.LastWords}'; close is {S.lookM} m)");
            yield return Walk(stand, 0.35f, 60f); yield return LookAtFire();

            if (flickOnly)
            {
                flickOnly = false; float cycS = DayClock.CycleS(clock.S);
                IEnumerator Five(string what)
                {
                    yield return LookAtFire(); var f0 = Fire(); if (f0 == null) { Debug.Log($"LOOPC FLICK {what}: no fire, not measured"); yield break; }
                    float Sure() { var f = Fire(); if (f == null) return 0f; var sim = rig.LastWhole(f, rig.LastWindAt(f), 7200f); return sim.SureT; }
                    float d0 = Mathf.Min(Sure(), cycS * 0.95f), c0 = Time.time, asked = -9f, aimed = c0, wLo = 99f, wHi = 0f, kw0 = f0.Kw; bool ran = !clock.Paused; clock.Paused = true; clock.Set(cycS - S.dawnEarlyS - d0); yield return null; c0 = Time.time;
                    var x = new List<(float t, float end, bool embers)>(); var turns = new List<string>(); CountIn was = null; int blamed = 0; float hush = -1f; string hushWhy = ""; string shown = rig.LastWords; float since = 0f, shortest = 1e9f; int silent = 0, n0 = rig.LastCounts;
                    while (Time.time - c0 < Mathf.Min(300f, d0 - 1f)) // not over the dawn: then the next dawn counts
                    {
                        float t = Time.time - c0; Warm(); clock.Jump(Time.deltaTime); float wi = sn.Weather.WindMs; wLo = Mathf.Min(wLo, wi); wHi = Mathf.Max(wHi, wi);
                        if (Time.time - aimed > 20f) { aimed = Time.time; yield return LookAtFire(); t = Time.time - c0; }
                        if (t - asked >= 1f) { asked = t; var f = Fire(); var now = f != null ? CountIn.Now(rig, f) : null; x.Add((t, t + (now != null ? now.End : 0f), f != null && WoodFireRig.LastEmbers(f, S)));
                            if (now != null && was != null && Mathf.Abs(now.End + 1f - was.End) > 20f && blamed++ < 12) Debug.Log($"LOOPC FLICK {what}: JUMP at {t:0} s: {CountIn.Blame(rig, f, was, now)}"); was = now; }
                        string w = rig.LastWords; if (w == "" && hush < 0f) { hush = t; var lk = rig.LastLookedAt(); var f = Fire(); float off = f != null ? WoodFireRig.LastLookOff(f, cam.transform.position, cam.transform.forward) : -1f; hushWhy = $"the game sees {(lk == null ? "no fire he looks at" : $"a fire of {lk.Kw:0.0} kW, {lk.Pieces} pieces, {(f != null ? Flat(lk.At - f.At).magnitude : -1f):0.00} m from the gate's")}; the gate's fire {(f != null ? $"{f.Kw:0.0} kW, {f.Burning} burning, {f.Pieces} pieces, {off:0.0} deg off the crosshair, {Flat(f.At - pl.position).magnitude:0.0} m off" : "none")}; {rig.W.Groups.Count(q => !q.Held && q.Kw > 0f)} fires; last words '{shown}'; old words dropped so far {rig.LastDropped}; {Time.time - aimed:0.0} s after the last aim"; }
                        if (w != "" && hush >= 0f) { Debug.Log($"LOOPC FLICK {what}: SILENT from {hush:0.0} s for {t - hush:0.0} s: {hushWhy}; then '{w}' because '{rig.LastWhy}'"); hush = -1f; } if (w == "") silent++;
                        else if (w != shown) { if (shown != "") { turns.Add($"{t:0.0} s '{w}'"); if (turns.Count > 1) shortest = Mathf.Min(shortest, t - since); since = t; } shown = w; }
                        yield return null;
                    }
                    if (hush >= 0f) Debug.Log($"LOOPC FLICK {what}: SILENT from {hush:0.0} s to the end: {hushWhy}"); if (ran) clock.Paused = false; var fe = Fire(); if (x.Count < 3) { Debug.Log($"LOOPC FLICK {what}: the count said {d0:0} s: too short to look at"); yield break; }
                    Debug.Log($"LOOPC FLICK {what}: SHOWN with dawn {d0 / 60f:0.0} min off at the start (the fire's own count then): the words turned {turns.Count} times in {Time.time - c0:0} s, the shortest stood {(turns.Count > 1 ? shortest.ToString("0.0") : "-")} s, {silent} frames without words, {rig.LastCounts - n0} counts; fire {kw0:0.0} -> {(fe != null ? fe.Kw : 0f):0.0} kW, wind {wLo:0.0} to {wHi:0.0} m/s: {string.Join(", ", turns.Take(40))}");
                    // the same counts against every dawn from 60 s before the soonest end counted to 60 s after the latest: the game's own rule (yes only yesPastS past dawn, no as soon as it falls short)
                    int most = 0, two = 0, four = 0, all = 0; float worstD = 0f, quick = 1e9f, lo = x.Min(q => q.end), hi = x.Max(q => q.end), jump = 0f; for (int i = 1; i < x.Count; i++) jump = Mathf.Max(jump, Mathf.Abs(x[i].end - x[i - 1].end));
                    for (float d = lo - 60f; d <= hi + 60f; d += 5f)
                    {
                        bool yes = x[0].end >= d + S.yesPastS; int k = 0; float at = 0f, q = 1e9f; all++;
                        for (int i = 1; i < x.Count; i++) { bool now = x[i].end >= d + (yes ? 0f : S.yesPastS); if (now != yes) { yes = now; if (k > 0) q = Mathf.Min(q, x[i].t - at); at = x[i].t; k++; } }
                        if (k >= 2) { two++; quick = Mathf.Min(quick, q); } if (k >= 4) four++; if (k > most) { most = k; worstD = d; }
                    }
                    var so = x.Select(q => q.end).OrderBy(q => q).ToList(); int em = 0; for (int i = 1; i < x.Count; i++) if (x[i].embers != x[i - 1].embers) em++;
                    Debug.Log($"LOOPC FLICK {what}: ALL DAWNS: the fire's end as counted each second lies between {lo:0} and {hi:0} s (middle {so[so.Count / 2]:0}), the largest jump from one second to the next {jump:0} s; the worst dawn ({worstD:0} s) turns the words {most} times; dawns with 2 or more turns: {two * 5} s wide, 4 or more: {four * 5} s wide; the quickest back and forth {(quick < 1e8f ? quick.ToString("0") : "-")} s; to or from embers {em} times");
                    Debug.Log($"LOOPC FLICK {what}: ENDS {string.Join(" ", x.Where((q, i) => i % 5 == 0).Select(q => q.end.ToString("0")))}");
                }
                yield return Five("1, two logs in a held wind of 6 m/s");
                { var ns = rig.GetComponent<GE.Survival.FireScene.NightScene>(); sn.Weather.WindAdd = 0f; if (ns) sn.SetWeatherNow(ns.settings.nightKind); rig.LastWindReset(); }
                Feed(2, "flicker 2", 4); { float tFed = Time.time; while (Time.time - tFed < 90f) { Warm(); yield return null; } } yield return Five("2, fed again, the night's own wind");
                { float b = 0f; while (b < 2400f && Fire() != null && Fire().Kw > 1.2f) { yield return Burn(10f, 8f); b += 10f; } Debug.Log($"LOOPC FLICK burnt down for {b:0} s"); } yield return Five("3, burnt down to about 1 kW, the night's own wind");
                Check(true, "the flicker was measured, nothing is judged here"); Done(); yield break;
            }

            // ===== 2. good walls: the count takes less wind =====
            var walls = new List<Collider>();
            void Wall(Vector3 mid, Vector3 facing, float len)
            {
                var w = GameObject.CreatePrimitive(PrimitiveType.Cube); w.name = "gate wall (FIRE-STATUS-1)"; w.transform.SetPositionAndRotation(On(mid) + Vector3.up * 1.1f, Quaternion.LookRotation(facing)); w.transform.localScale = new Vector3(len, 2.4f, 0.15f);
                var c = w.GetComponent<Collider>(); walls.Add(c); sn.ExtraWalls.Add(c); sn.ExtraShare[c] = 1f;
            }
            if (Fire() == null) { Check(false, "2: the fire is out at dusk: nothing to wall in"); Done(); yield break; }
            float openWind = rig.LastWindAt(Fire());
            Wall(lay + up * 1.6f, up, 3.6f); Wall(lay + up * 0.2f - across * 1.8f, across, 3.2f); Physics.SyncTransforms(); // upwind, and the side he does not stand on
            yield return Seconds(2.6f); yield return LookAtFire(); yield return Counted();
            float wallWind = rig.LastWindAt(Fire()), wallLeft = rig.LastLeftS; string behind = rig.LastWords;
            Check(wallWind < openWind * 0.5f && rig.LastWhy != "", $"2: two walls set upwind: the wind at the fire {openWind:0.0} -> {wallWind:0.0} m/s; it counted again ('{rig.LastWhy}'); two logs at dusk now hold {wallLeft / 60f:0.0} min (in the open {duskLeft / 60f:0.0}); the words '{behind}'");

            Word(behind, $"2: two logs at dusk behind good walls (the night is {night / 60f:0} min; {Fulls()})", HoldS(), rig.LastDawnInS(), S.yes); // the Lead 1 Jan: the walls' case must read "will last"

            // ===== 3. the night runs; the second feeding behind good walls: yes =====
            clock.Paused = false;
            // the night runs in half minutes; each one: the real fire, and what the count says it still holds (no cap). He feeds again when the count says 1.5 min are left
            float burnt = 0f, full0 = rig.LastFor(Fire(), rig.LastWindAt(Fire()), 7200f);
            Debug.Log($"LOOPC FIRE-STATUS trace:  0.0 min after dusk: fire {Fire().Kw,5:0.0} kW, {rig.W.Pieces.Count(p => p.AnyHot)} pieces hot; the count: holds {full0 / 60f:0.0} min more");
            while (burnt < night)
            {
                yield return Burn(30f, 8f); burnt += 30f; var f = Fire(); float full = f != null ? rig.LastFor(f, rig.LastWindAt(f), 7200f) : 0f;
                Debug.Log($"LOOPC FIRE-STATUS trace: {burnt / 60f,4:0.0} min after dusk: fire {(f != null ? f.Kw : 0f),5:0.0} kW, {rig.W.Pieces.Count(p => p.AnyHot)} pieces hot, logs hot {Hot(logs)}; the count: holds {full / 60f:0.0} min more (from dusk {(burnt + full) / 60f:0.0}; at dusk it said {full0 / 60f:0.0})");
                if (f == null || full <= 90f || burnt >= 90f) break; // he feeds again while the first wood burns down
            }
            yield return LookAtFire(); yield return Counted();
            CoarseCmp("3, before the second feeding", Fire());
            string before2 = rig.LastWords; float before2Left = rig.LastLeftS, before2Dawn = rig.LastToDawnS; int counts0 = rig.LastCounts;
            int logs2 = int.TryParse(System.Environment.GetEnvironmentVariable("FS_LOGS2"), out int l2) ? l2 : 2;
            float cm2 = float.TryParse(System.Environment.GetEnvironmentVariable("FS_CM2"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float c2) ? c2 : 0f;
            float cold0 = rig.LastFor(Fire(), rig.LastWindAt(Fire()), 7200f), coldAt = Time.time, dawnFeed = rig.LastDawnInS(); Feed(logs2, "the second feeding", 0, cm2);
            // JOINT-17 (Lead 1 Jan): the count that STARTED (or waits to start) for the new wood, and, logged apart, when its words stand
            int fedF = Time.frameCount, fedC = rig.LastCounts, fedWordsF = -1; float fedT = Time.time, fedRegS = -1f, fedWordsS = -1f; string fedReg = "", fedSeen = "";
            void FedWatch(string where) { var pw = rig.LastPendingWhy; if (fedReg == "" && pw.Contains("fuel")) { fedReg = pw; fedRegS = Time.time - fedT; } if (fedWordsS < 0f && rig.LastCounts > fedC && rig.LastWhy.StartsWith("fuel")) { fedWordsS = Time.time - fedT; fedWordsF = Time.frameCount - fedF; fedSeen = where; } }
            float tf = Time.time; while (Time.time - tf < 10f && fedReg == "") { FedWatch("at once"); yield return null; }
            tc = Time.time; bool toldYes = false; string cold2 = ""; float next2 = 0f; var drew = new System.Text.StringBuilder(); while (Time.time - tc < 60f && Hot(logs.Skip(2)) < logs2) { FedWatch("while the new logs caught"); if (Hot(logs.Skip(2)) == 0) { cold2 = rig.LastWords; if (cold2 == S.yes) toldYes = true; if (Time.time >= next2 && Fire() != null) { next2 = Time.time + 3f; drew.Append($" {Time.time - coldAt:0}+{rig.LastFor(Fire(), rig.LastWindAt(Fire()), 7200f):0}"); } } yield return null; }
            Word(toldYes ? S.yes : cold2, "3 (Lead 12-26): while the new logs were cold, the words are those of the hot wood alone", cold0, dawnFeed);
            Debug.Log($"LOOPC FIRE-STATUS FED2 DREW the hot wood alone, just before the feeding: {cold0:0} s; while the new logs were cold, seconds since + the count then:{drew} (a sum that falls: the count was too long by that much)");
            Debug.Log($"LOOPC FIRE-STATUS FED2 {Time.time - tc:0} s after: {Hot(logs.Skip(2))} of {logs2} new logs hot; it said '{S.yes}' while both were cold: {toldYes}; fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW; {string.Join(", ", logs.Skip(2).Select(p => $"#{p.Id} heat {p.S.Max(s => s.Heat):0.00}, flame in reach {p.S.Any(s => s.CanCatch)}, touching {p.S.Any(s => s.HotTouch != 0)}, {Flat(p.Mid - lay).magnitude:0.00} m out"))}");
            yield return Burn(45f, 8f); // the new logs burn in before the count is read (while they catch, the count moves fast)
            clock.Paused = true; yield return LookAtFire();
            { var f = Fire(); float w = rig.LastWindAt(f); var a = rig.LastWhole(f, w, 3600f, 0.1f); var b = rig.LastWhole(f, w, 3600f, 0.5f); var c = rig.LastWhole(f, w, 3600f, 1f);
              Debug.Log($"LOOPC FIRE-STATUS the count's step: 0.1 s (the fire's own) last flame {a.FlameS:0} s, heat {a.HeatS:0} s, {a.Ms:0} ms; 0.5 s: {b.FlameS:0} s, {b.HeatS:0} s, {b.Ms:0} ms; 1 s: {c.FlameS:0} s, {c.HeatS:0} s, {c.Ms:0} ms"); }
            // the hour for the gap check: the dawn must fall between what this wood holds behind the walls and what it holds in the open wind.
            // Where the night's own hour does not, the gate sets the clock (and says so)
            float cyc = GE.Survival.One.DayClock.CycleS(clock.S), lw = Full(rig.LastWindAt(Fire())) * 60f, lo = Full(windWant) * 60f, dawnNow = rig.LastDawnInS(); string hour = $"the night's own hour: dawn in {dawnNow / 60f:0.0} min";
            if (!(lo < dawnNow * 0.85f && dawnNow * 1.15f < lw))
            {
                float want = Mathf.Min(Mathf.Sqrt(Mathf.Max(1f, lw) * Mathf.Max(1f, lo)), cyc - 60f); clock.Set(Mathf.Repeat(cyc - want, cyc));
                hour = $"THE GATE SET THE CLOCK: dawn in {rig.LastDawnInS() / 60f:0.0} min (the night's own hour had it {dawnNow / 60f:0.0} min away; this wood holds {lw / 60f:0.0} min behind the walls, {lo / 60f:0.0} in the open wind)";
            }
            Debug.Log($"LOOPC FIRE-STATUS {hour}");
            Check(lw > lo, $"3: behind the walls the fed fire flames longer in the count than in the open wind (no cap: {lo / 60f:0.0} -> {lw / 60f:0.0} min)");
            float fw0 = rig.LastFor(Fire(), 0f, 3600f); var tonight0 = rig.TonightWindMs; rig.TonightWindMs = () => 0f; float a0 = rig.LastFor(Fire(), rig.LastWindAt(Fire()), 3600f); rig.TonightWindMs = tonight0;
            Check(Mathf.Abs(fw0 - a0) < 0.5f, $"3 (Systems 5a, full walls): the count takes only the wind at the fire: no wind at the fire gives {fw0:0} s whatever the open wind ({a0:0} s)");
            yield return Counted();
            string fed2 = rig.LastWords; float fed2Left = rig.LastLeftS, fed2Dawn = rig.LastToDawnS;
            FedWatch("after the 45 s burn (x8) and two counts");
            Check(fedReg != "", $"3: the logs laid on: the change is taken at once: '{fedReg}' after {fedRegS:0.0} s ('started' = a count for it is under way, 'queued' = it starts when the count under way is done); counts {counts0} -> {rig.LastCounts}");
            Debug.Log($"LOOPC FIRE-STATUS 3, the new words stand (logged, not judged): {(fedWordsS < 0f ? "no count for the new wood done yet" : $"after {fedWordsF} frames, at 60 fps {fedWordsF / 60f:0.0} s in his game ({fedWordsS:0.0} game s here; seen {fedSeen})")}; the last count {rig.LastSimSteps} steps, {rig.LastSimFrames} frames, {rig.LastSimMs:0} ms");
            Word(before2, $"3: {burnt / 60f:0.0} min into the night, before the second feeding (holds {before2Left / 60f:0.0} min, dawn in {before2Dawn / 60f:0.0})", cold0, before2Dawn);
            Word(fed2, $"3: two more logs on, behind good walls ({Line()}; {Fulls()})", HoldS(), rig.LastDawnInS());
            Shot("firestatus_2_fed_again_walls", null, null, "FIRE-STATUS-1: fed a second time behind walls");
            CoarseCmp("3, fed again behind good walls", Fire());

            var gap = walls[0]; // the upwind wall: 6 takes it away, and 4, which now comes after 7

            // ===== 4b. he looks away and back, five times: its words are there in the frame he looks (Lead 12-26); a fire he never looked at: how long it is silent =====
            {
                int silent = 0; string was = rig.LastWords, back = ""; rig.LastGapReset();
                for (int i = 0; i < 5; i++)
                {
                    yield return Aim(On(stand + across * 6f) + Vector3.up * 1.2f, 0.4f); yield return Seconds(1.5f); if (rig.LastFire != null) { silent = 99; break; }
                    var f = Fire(); float t9 = Time.time; var look = Aim(f.At + Vector3.up * 0.15f, 0.35f); while (Time.time - t9 < 3f) { if (!look.MoveNext()) break; if (rig.LastFire != null && rig.LastWords == "") silent++; yield return look.Current; } back = rig.LastWords; yield return Counted();
                }
                Check(silent == 0 && back != "", $"4b: he looked away and back 5 times: frames with the fire looked at and no words: {silent} ('{was}' -> '{back}')");
                Time.captureFramerate = 0; float worst = 0f; int n = 0;
                for (int i = 0; i < 10; i++) { yield return Frames(20); rig.LastForget(); rig.LastGapReset(); float t8 = Time.unscaledTime; while (rig.LastGaps == 0 && Time.unscaledTime - t8 < 5f) yield return null; if (rig.LastGaps > 0) n++; worst = Mathf.Max(worst, rig.LastGaps > 0 ? rig.LastGapS : 5f); }
                Debug.Log($"LOOPC FIRE-STATUS 4b, the worst case, made by the gate: he already looks at it and the game forgets it, {n} times, real time: silent for at most {worst:0.000} s (the count: {rig.LastSimMs:0} ms over {rig.LastSimFrames} frames)");
                // as it is in play: a fire the game has no answer for, and he walks up to it from outside the early count's reach (real keys, real time)
                float walkWorst = 0f, from = 0f; int ups = 0; string first = "";
                for (int i = 0; i < 3; i++)
                {
                    yield return Walk(On(stand + across * (S.lookM + S.earlyM + 1.5f)), 0.6f, 60f); from = Flat(pl.position - Fire().At).magnitude; rig.LastForget(); rig.LastGapReset(); int e0 = rig.LastEarly;
                    var up4 = Walk(Stop(Fire().At, 1.8f), 0.4f, 60f); while (up4.MoveNext()) yield return up4.Current; yield return LookAtFire(); yield return Frames(30);
                    if (rig.LastFire != null && rig.LastWords != "" && rig.LastEarly > e0) ups++; first = rig.LastWords;
                    int wf = 30; float wt = Time.unscaledTime; while (rig.LastWords == "" && rig.LastFire != null && wf < 6000) { wf++; yield return null; } walkWorst = Mathf.Max(walkWorst, rig.LastGapMaxS); // JOINT-17 (Lead 1 Jan): how long the plate is blank
                    Debug.Log($"LOOPC FIRE-STATUS 4b walk {i + 1}, the plate blank after he looks: {(rig.LastWords == "" ? "still blank after" : "words after")} {wf} frames ({wf - 30} of them after the 30 above, {Time.unscaledTime - wt:0.0} s real time here); the blank, by the game's own clock: {rig.LastGapMaxS:0.00} s; the count: {rig.LastSimFrames} frames, {rig.LastSimSteps} steps, {rig.LastSimMs:0} ms; at 60 fps the count is {rig.LastSimFrames / 60f:0.0} s in his game (corrected 1 Jan: was the gate's own {wf} frames / 60)");
                    Debug.Log($"LOOPC FIRE-STATUS 4b walk {i + 1}: from {from:0.0} m to {Flat(pl.position - Fire().At).magnitude:0.0} m; looked at by the game: {rig.LastFire != null}; words '{rig.LastWords}'; early counts {e0} -> {rig.LastEarly}; fire {Fire().Kw:0.0} kW"); // JOINT-17: what the plate shows
                }
                Time.captureFramerate = 30; Check(ups == 3 && from > S.lookM + S.earlyM && walkWorst < 0.5f, $"4b: he walks up to a fire he never looked at, 3 times, from {from:0.0} m, real time: silent for at most {walkWorst:0.000} s (limit 0.5), then '{first}'; counted before he looked {ups} of 3 times");
                yield return Walk(stand, 0.35f, 60f); yield return LookAtFire(); yield return Counted();
            }

            // ===== 5. tonight's wind: the one input. Behind good walls a storm changes little; the count must take the number given =====
            float sh5 = rig.LastShelterAt(Fire().At);
            // the Lead 1 Jan (fw-f): the shelter read before the count wobbles by about 1 % (the walls' rays); the claim compares with the shelter the count itself took, read on the frame its last count began (the ray cache keeps it 2 s)
            IEnumerator CountedSh() { int c = rig.LastCounts; float t = Time.time; bool was = rig.LastBusy; while ((rig.LastCounts < c + 2 || rig.LastBusy) && Time.time - t < 30f) { yield return null; if (rig.LastBusy && !was && Fire() != null) sh5 = rig.LastShelterAt(Fire().At); was = rig.LastBusy; } }
            rig.TonightWindMs = () => 15f; yield return CountedSh();
            string storm = rig.LastWords; float stormWind = rig.LastWindAtFire;
            rig.TonightWindMs = null; yield return Counted();
            Check(Mathf.Abs(stormWind - 15f * (1f - sh5)) < 0.05f && Mathf.Abs(rig.LastWindAtFire - windWant * (1f - sh5)) < 0.3f, $"5: tonight's wind given as 15 m/s: the count took {stormWind:0.00} m/s at the fire (15 x the {(1f - sh5) * 100f:0.0}% the walls let in when it began), '{storm}'; given back: {rig.LastWindAtFire:0.00} m/s (the wind now, {windWant:0} m/s), '{rig.LastWords}'");
            var open15 = rig.LastWhole(Fire(), 15f, 7200f); var open6 = rig.LastWhole(Fire(), windWant, 7200f);
            Check(open15.FlameS < open6.FlameS, $"5: the same fire with no walls: flames {open6.FlameS / 60f:0.0} min at {windWant:0} m/s, {open15.FlameS / 60f:0.0} min at 15 m/s");

            // ===== 6. the count against the real burn, in the wind: the gap opened again and left open =====
            sn.ExtraWalls.Remove(gap); sn.ExtraShare.Remove(gap); gap.gameObject.SetActive(false); Physics.SyncTransforms(); yield return Seconds(2.6f); yield return LookAtFire(); yield return Counted();
            float windOpen6 = rig.LastWindAt(Fire()), c1 = 0f, h1 = 0f; var sim6 = rig.LastWhole(Fire(), windOpen6, 7200f); float said = sim6.SureT; string words6 = rig.LastWords; float dawn6 = rig.LastToDawnS;
            var why6 = new Why6(rig, sn, Fire(), windOpen6); Application.onBeforeRender += why6.Look; // what the real burn has that the count has not (its answer is printed below)
            float early7 = S.earlyM; S.earlyM = 0f; // 6 and 7: nothing counts while he looks away, so 7 proves the rule that drops old words
            // 7 begins here: dawn put 2 min away, so this fire says yes; then he looks away while it burns down (the clock put back first)
            float hour7 = clock.T; clock.Set(Mathf.Repeat(GE.Survival.One.DayClock.CycleS(clock.S) - 120f, GE.Survival.One.DayClock.CycleS(clock.S))); yield return Counted(); string yes7 = rig.LastWords; float kw7 = Fire() != null ? Fire().Kw : 0f;
            yield return Aim(On(stand + across * 6f) + Vector3.up * 1.2f, 0.4f); yield return Frames(6); bool away7 = rig.LastFire == null; int drop7 = rig.LastDropped; clock.Set(hour7); clock.Paused = false;
            float at7 = 0f, dawn7 = 0f; float seen = 0f, c1b = 0f; bool out6 = false; int looked7 = 0, wrong7 = 0; string first7 = null; float now7 = 0f; int burning7 = 0; bool done7 = false;
            IEnumerator Again7(float s) { float t7 = Time.time; var look7 = LookAtFire(); while (Time.time - t7 < s) { bool more = look7.MoveNext(); if (rig.LastFire != null) { looked7++; if (rig.LastWords == S.yes) wrong7++; if (first7 == null && rig.LastWords != "") first7 = rig.LastWords; } yield return more ? look7.Current : null; } }
            bool Flame() => rig.W.Pieces.Any(p => !p.Held && p.AnyBurning && Flat(p.Mid - lay).magnitude < 3f);
            while (seen < said * 2.5f + 120f) { float s0 = Time.time; yield return Burn(5f, 8f);
                // 7: once it has fallen by half and still flames, he looks again (its time is counted in the burn), then away
                if (!done7 && Fire() != null && Fire().Burning > 0 && Fire().Kw < kw7 * 0.5f) { done7 = true; at7 = seen + Time.time - s0; dawn7 = rig.LastDawnInS(); now7 = Fire().Kw; burning7 = Fire().Burning; yield return Again7(3f); yield return Aim(On(stand + across * 6f) + Vector3.up * 1.2f, 0.4f); }
                seen += Time.time - s0; if (Flame()) { c1b = seen; if (!out6) c1 = seen; } if (seen - c1 >= S.flameGoneS) out6 = true; /* out by the count's own rule: no flame for flameGoneS; a flame that comes back later is told apart */ { var f = Fire(); if (f != null && f.Kw >= S.outKw) h1 = seen; } if (seen - c1b >= S.flameGoneS && seen - h1 >= S.flameGoneS) break; }
            Debug.Log($"LOOPC FIRE-STATUS by heat (the glow counts): the count said {sim6.HeatS / 60f:0.0} min, the fire's heat fell under {S.outKw} kW after {h1 / 60f:0.0} min ({(sim6.HeatS > 0f ? Mathf.Abs(h1 - sim6.HeatS) / sim6.HeatS * 100f : 100f):0}% off)");
            Application.onBeforeRender -= why6.Look; why6.Tell(S.flameGoneS);
            // Lead 12-26: too LONG kills him: red over 10%. Too short (logs roll apart, no count can know how) is only told up to 35% (a stand-in, fitted to five burns), red over it.
            // The share is of the time it really burned
            float off = c1 > 0f ? Mathf.Abs(c1 - said) / c1 : 1f; bool long6 = said > c1, truth = c1 >= dawn6;
            Check(off <= (long6 ? 0.10f : 0.35f), $"6: the gap open, wind at the fire {windOpen6:0.0} m/s: the count (no cap) said the fire holds {said / 60f:0.0} min ({sim6.T / 60f:0.0} x {sim6.Sure:0.00}); left alone it was out (no flame for {S.flameGoneS:0} s) after {c1 / 60f:0.0} min, the very last flicker at {c1b / 60f:0.0} min ({off * 100f:0}% too {(long6 ? "LONG, limit 10%" : "short, limit 35%")}); the last count took {rig.LastSimMs:0} ms over {rig.LastSimFrames} frames ({rig.LastSimSteps} steps)");
            // a "Will not last" at a fire that just lasts is told, not red, while the count is within the 35%; a "Lasts" at a fire that does not is red
            if (words6 != S.yes && truth && !long6 && off <= 0.35f) Debug.Log($"LOOPC FIRE-STATUS SAFE SIDE 6: '{words6}' at a fire that lasted (dawn {dawn6 / 60f:0.0} min away, out after {c1 / 60f:0.0} min)");
            else Check((words6 == S.yes) == truth, $"6: the words were '{words6}' with dawn {dawn6 / 60f:0.0} min away; the fire {(truth ? "was still burning at dawn" : "was out before dawn")} ({c1 / 60f:0.0} min)");
            clock.Paused = true;
            // ===== 7. it burnt down while he was away: it must not say "Lasts the night" (Lead 12-26) =====
            {
                int part7 = looked7, wrongA = wrong7, dropped7 = rig.LastDropped - drop7; string firstPart7 = first7; first7 = null; yield return Again7(3f); S.earlyM = early7; float end7 = Fire() != null ? Fire().Kw : 0f;
                // OLD-CHECKS-1: at half its heat a fire of x3 wood can still last, so the words are judged by the real burn (its flames went on for left7 s after he looked)
                float left7 = Mathf.Max(0f, c1 - at7); int wrongB = wrong7 - wrongA; bool okA = YesHolds(wrongA > 0, left7, dawn7), okB = YesHolds(wrongB > 0, 0f, Mathf.Max(1f, rig.LastDawnInS()));
                Check(yes7 == S.yes && away7 && done7 && part7 > 0 && okA && okB && dropped7 > 0, $"7: it said '{yes7}' at {kw7:0.0} kW (the gate put dawn 2 min away for this), he looked away (no fire looked at: {away7}); at {now7:0.0} kW, {burning7} flaming, he looks again, {part7} frames, the old words dropped {dropped7} times, the first words '{firstPart7}', '{S.yes}' in {wrongA} frames, dawn {dawn7 / 60f:0.0} min away; the real fire flamed {left7 / 60f:0.0} min more, so a yes was {(YesHolds(true, left7, dawn7) ? "true" : "FALSE")}; and at the end, burnt out, {end7:0.00} kW, {looked7 - part7} frames, '{first7}', '{S.yes}' in {wrongB} frames");
            }
            yield return LookAtFire(); yield return Seconds(1f);
            CoarseCmp("7, the end of the first fire", Fire());
            Debug.Log($"LOOPC FIRE-STATUS at the end: clock {clock.Face}, the words '{rig.LastWords}', fire {(Fire() != null ? Fire().Kw : 0f):0.0} kW");
            // ===== 4. a gap opened: no again; closed: yes again =====
            // (OLD-CHECKS-1: wood lasts x3 now, so four logs in 6 m/s outlast the longest night there is. This check stands last, on a fire of its own, and the gate
            // blows harder for it alone, so its wind touches no other check's fire)
            {
                if (!gap.gameObject.activeSelf) { gap.gameObject.SetActive(true); sn.ExtraWalls.Add(gap); sn.ExtraShare[gap] = 1f; Physics.SyncTransforms(); } yield return Seconds(2.6f);
                int old4 = logs.Count; IEnumerable<WoodPiece> New4() => logs.Skip(old4);
                for (int i = 0; i < 6; i++)
                {
                    if (i == 2) { // JOINT-17 (the Lead 1 Jan): the case that must read "will not last": two sticks alone; the clock and the wind untouched, judged against the night's own dawn
                        var two = rig.W.Pieces.Skip(rig.W.Pieces.Count - 2).ToList(); tc = Time.time; while (Time.time - tc < 30f && Hot(two) < 2) { Warm(); yield return null; }
                        yield return LookAtFire(); yield return Counted(); float sh = HoldS(), sd = rig.LastDawnInS(); string line2 = $"short: two sticks alone ({Hot(two)} of 2 hot), the night's own hour ({Line()})";
                        if (sh * 1.35f <= sd) Word(rig.LastWords, line2, sh, sd, S.no);
                        else { Debug.Log($"LOOPC FIRE-STATUS {line2}: NOT MEASURED, two sticks are not clearly short tonight (holds {sh / 60f:0.0} min, dawn in {sd / 60f:0.0} min): '{rig.LastWords}'"); unproven += (unproven == "" ? "" : "; ") + "the short fire was not clearly short tonight"; }
                    }
                    var at = lay + across * ((i % 3 - 1) * 0.1f) + Vector3.up * (0.12f + 0.03f * (i / 3)); var dir = (up * (i % 2 == 0 ? 1f : -1f) + across * ((i % 3 - 1) * 0.5f)).normalized;
                    var p = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0.1f, at - dir * (ls.stickLenM * 0.5f), at + dir * (ls.stickLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); rig.W.Light(p, at, false);
                }
                Feed(2, "a fire of its own for 4, on six sticks lit by the gate"); tc = Time.time; while (Time.time - tc < 150f && Hot(New4()) < 2) { Warm(); yield return null; }
                Feed(2, "4, two more"); tc = Time.time; while (Time.time - tc < 90f && Hot(New4()) < 4) { Warm(); yield return null; }
                yield return Burn(45f, 8f); clock.Paused = true; yield return LookAtFire();
                if (Fire() == null || Hot(New4()) < 2) { Check(false, $"4: the fire of its own did not catch ({Hot(New4())} of 4 logs hot): not measured"); goto after4; }
                float gapMs = windWant, hold4 = Full(rig.LastWindAt(Fire())) * 60f; while (gapMs < 30f && Full(gapMs * 0.9f) * 60f > (cyc - 60f) * 0.8f) gapMs += 3f; // 0.9: what the open gap lets through, at the least
                float open4 = Full(gapMs * 0.9f) * 60f, want4 = Mathf.Min(Mathf.Sqrt(Mathf.Max(1f, hold4) * Mathf.Max(1f, open4)), cyc - 60f); clock.Set(Mathf.Repeat(cyc - want4, cyc));
                Debug.Log($"LOOPC FIRE-STATUS 4, a fire of its own ({Hot(New4())} of 4 logs hot): THE GATE BLOWS {gapMs:0} m/s and SET THE CLOCK, dawn in {rig.LastDawnInS() / 60f:0.0} min (this wood holds {hold4 / 60f:0.0} min behind the walls, {Full(windWant):0.0} in the open at {windWant:0} m/s, {open4 / 60f:0.0} through the gap at {gapMs:0} m/s)");
                HoldWind(gapMs); yield return Seconds(2.6f); yield return LookAtFire(); yield return Counted();
                string had4 = rig.LastWords; float had4Left = rig.LastLeftS, had4Wind = rig.LastWindAtFire;
                Check(had4 == S.yes, $"4: before the wall goes: '{had4}' ({Line()})"); CoarseCmp($"4, the fire of its own, the gate blows {gapMs:0} m/s", Fire());
                sn.ExtraWalls.Remove(gap); sn.ExtraShare.Remove(gap); gap.gameObject.SetActive(false); Physics.SyncTransforms();
                float tg = Time.time; string gapWords = had4; while (Time.time - tg < 20f && gapWords == had4) { gapWords = rig.LastWords; yield return null; }
                float gapS = Time.time - tg, gapLeft = rig.LastLeftS, gapWind = rig.LastWindAtFire; string gapWhy = rig.LastWhy;
                string gap20 = gapWords; float tg2 = Time.time; while (Time.time - tg2 < 120f && gapWords == had4) { gapWords = rig.LastWords; yield return null; } // JOINT-17: logged, not judged
                Debug.Log($"LOOPC FIRE-STATUS 4, wall away, the words turn: {(gapWords == had4 ? "not within" : "after")} {gapS + Time.time - tg2:0.0} s to '{gapWords}' ('{rig.LastWhy}', the count took {rig.LastWindAtFire:0.0} m/s; a count is {rig.LastSimFrames} frames, at 60 fps {rig.LastSimFrames / 60f:0.0} s in his game)");
                Check(gap20 == S.no, $"4: the upwind wall taken away: '{gap20}' after {gapS:0.0} s ('{gapWhy}'; wind at the fire {had4Wind:0.0} -> {gapWind:0.0} m/s; holds {had4Left / 60f:0.0} -> {gapLeft / 60f:0.0} min, dawn in {rig.LastToDawnS / 60f:0.0}; {Fulls()})");
                Shot("firestatus_3_gap_opened", null, null, "FIRE-STATUS-1: the upwind wall gone");
                gap.gameObject.SetActive(true); sn.ExtraWalls.Add(gap); sn.ExtraShare[gap] = 1f; Physics.SyncTransforms();
                tg = Time.time; string closed = gapWords; while (Time.time - tg < 20f && closed == gapWords) { closed = rig.LastWords; yield return null; }
                float closedS = Time.time - tg; string closed2 = closed; float tg3 = Time.time; while (Time.time - tg3 < 120f && closed2 == gapWords) { closed2 = rig.LastWords; yield return null; } // JOINT-17: logged, not judged
                Debug.Log($"LOOPC FIRE-STATUS 4, wall back, the words turn: {(closed2 == gapWords ? "not within" : "after")} {closedS + Time.time - tg3:0.0} s to '{closed2}' ('{rig.LastWhy}', the count took {rig.LastWindAtFire:0.0} m/s; a count is {rig.LastSimFrames} frames, at 60 fps {rig.LastSimFrames / 60f:0.0} s in his game)");
                if (gapWords != S.no) { Debug.Log($"LOOPC FIRE-STATUS 4, the wall set again: NOT MEASURED, the words never turned to '{S.no}' with the wall away ('{gapWords}')"); unproven += (unproven == "" ? "" : "; ") + "4: the wall set again not measured"; } // JOINT-17: a 'lasts' that never went away proves nothing
                else Check(closed == S.yes, $"4: the wall set again: '{closed}' after {Time.time - tg:0.0} s ('{rig.LastWhy}'; wind at the fire now {rig.LastWindAt(Fire()):0.0} m/s, the last count took {rig.LastWindAtFire:0.0}; holds {rig.LastLeftS / 60f:0.0} min, dawn in {rig.LastToDawnS / 60f:0.0}; counts {rig.LastCounts})");
                HoldWind(windWant); yield return Seconds(2.6f);
                after4: ;
            }
            // ===== FIRE-WORDS-HOLD-1 (the Lead 1 Jan): fire.words_hold. Off = today; on: a quiet camp costs 0 or 1 count (the safety recounts named apart), wood, wall and wind
            // each recount, wood pulled out never leaves a standing "lasts". Off first, on after, on the fire of 4 behind its walls, the clock running =====
            if (Fire() == null) { Debug.Log("LOOPC FIRE-STATUS HOLD: NOT MEASURED, the fire of 4 is out"); unproven += (unproven == "" ? "" : "; ") + "the held words were not measured (no fire)"; }
            else
            {
                bool holdWas = WoodFireRig.FireWordsHoldOn, coarseWas = WoodFireRig.FireWordsCoarseOn; WoodFireRig.FireWordsCoarseOn = false; CoarseCmp("HOLD, the fire of 4 behind its walls", Fire()); Time.captureFramerate = 30; clock.Paused = false; HoldWind(windWant); yield return Seconds(2.6f);
                int qc = 0, qe = 0, qn = 0, qBusy = 0, qSafe = 0; float qMs = 0f, wlS = 0f, offLateS = 0f; string qWords = "", qWhy = "";
                // the Lead 1 Jan, logged not judged, the same for off / hold / hold + coarse: how long the plate is blank when he walks up to a fire the game forgot,
                // and how late the words are after the upwind wall goes (until a count begun after it is done; a count under way at that moment is named)
                IEnumerator Arrive(string tg)
                {
                    yield return Walk(On(stand + across * (S.lookM + S.earlyM + 1.5f)), 0.6f, 60f); rig.LastForget(); rig.LastGapReset(); int e0 = rig.LastEarly;
                    var up5 = Walk(Stop(Fire().At, 1.8f), 0.4f, 60f); while (up5.MoveNext()) yield return up5.Current; yield return LookAtFire();
                    int fr = 0; while (rig.LastWords == "" && fr < 8000) { fr++; Warm(); yield return null; }
                    Debug.Log($"LOOPC FIRE-STATUS ARRIVE{tg}: the plate blank after he looks for {fr} more frames (at 60 fps {fr / 60f:0.0} s; the blank by the game's clock {rig.LastGapMaxS:0.0} s, since the game saw him look), then '{rig.LastWords}'; early counts {e0} -> {rig.LastEarly}; the last count {rig.LastSimSteps} steps, {rig.LastSimFrames} frames, {rig.LastSimMs:0} ms (at 60 fps {rig.LastSimFrames / 60f:0.0} s)");
                    yield return Walk(stand, 0.35f, 60f);
                }
                IEnumerator WallLate(string tg)
                {
                    yield return LookAtFire(); bool busy0 = rig.LastBusy; int c0 = rig.LastCounts, need = busy0 && !WoodFireRig.FireWordsHoldOn ? 2 : 1, fr = 0; string w0 = rig.LastWords; float tW = Time.time;
                    sn.ExtraWalls.Remove(gap); sn.ExtraShare.Remove(gap); gap.gameObject.SetActive(false); Physics.SyncTransforms();
                    while (rig.LastCounts < c0 + need && fr < 8000) { fr++; Warm(); yield return null; }
                    wlS = Time.time - tW;
                    Debug.Log($"LOOPC FIRE-STATUS WALL LATE{tg}: the upwind wall gone; the words of a count begun after it stand after {fr} frames (at 60 fps {fr / 60f:0.0} s); a count was under way then: {busy0}; '{w0}' -> '{rig.LastWords}' ('{rig.LastWhy}'; {Line()})");
                    gap.gameObject.SetActive(true); sn.ExtraWalls.Add(gap); sn.ExtraShare[gap] = 1f; Physics.SyncTransforms(); float tw = Time.time; while (rig.LastBusy && Time.time - tw < 240f) { Warm(); yield return null; }
                }
                IEnumerator Quiet(float s, bool look) // s game seconds; looking at the fire, or at the sky near it (the early count)
                {
                    if (look) yield return LookAtFire(); else yield return Aim(pl.position + Vector3.up * 30f + up * 2f, 0.4f); yield return Frames(4);
                    rig.LastEarlyReset(); int c = rig.LastCounts, e = rig.LastEarly, sf = rig.LastHeldSafety, n = 0, busy = 0; float ms = 0f, t = Time.time; string whys = "";
                    while (Time.time - t < s) { int b = rig.LastCounts; Warm(); yield return null; n++; if (rig.LastBusy) busy++; if (rig.LastCounts != b) { ms += rig.LastSimMs; if (!whys.Contains(rig.LastWhy)) whys += (whys == "" ? "" : ", ") + rig.LastWhy; } }
                    qc = rig.LastCounts - c; qe = rig.LastEarly - e; qn = n; qBusy = busy; qMs = (ms + rig.LastEarlySumMs) / Mathf.Max(1, n); qWords = rig.LastWords; qWhy = whys; qSafe = rig.LastHeldSafety - sf;
                }
                WoodFireRig.FireWordsHoldOn = false;
                yield return Quiet(30f, true); int offC = qc, offBusy = qBusy, offN = qn; float offMs = qMs; string offW = qWords, offWhy = qWhy;
                yield return Quiet(30f, false); int offE = qe; float offEMs = qMs;
                Debug.Log($"LOOPC FIRE-STATUS HOLD off (today): 30 s looking at it: {offC} counts ({offWhy}), a count under way in {offBusy} of {offN} frames, {offMs:0.000} ms a frame on the mean; 30 s looking away near it: {offE} early counts, {offEMs:0.000} ms a frame; the words '{offW}' ({Line()})");
                yield return Arrive(" OFF"); yield return WallLate(" OFF"); offLateS = wlS;
                // the Lead 1 Jan: the fourth pass, the coarse count alone (the hold off), live: the plate, ms a frame, the blank on arrival, the lateness after a wall (logged)
                WoodFireRig.FireWordsCoarseOn = true; yield return LookAtFire(); { int first = rig.LastCounts; float t0c = Time.time; while (rig.LastCounts < first + 2 && Time.time - t0c < 240f) { Warm(); yield return null; } } // a count begun after the switch
                yield return Quiet(30f, true); int ocC = qc, ocBusy = qBusy, ocN = qn; float ocMs = qMs; string ocW = qWords, ocWhy = qWhy;
                yield return Quiet(30f, false); int ocE = qe; float ocEMs = qMs;
                Debug.Log($"LOOPC FIRE-STATUS HOLD off + COARSE: 30 s looking at it: {ocC} counts ({ocWhy}), a count under way in {ocBusy} of {ocN} frames, {ocMs:0.000} ms a frame on the mean; 30 s looking away near it: {ocE} early counts, {ocEMs:0.000} ms a frame; the words '{ocW}' (off: '{offW}') ({Line()})");
                yield return Arrive(" OFF + COARSE"); yield return WallLate(" OFF + COARSE");
                WoodFireRig.FireWordsCoarseOn = false;
                for (int pass = 0; pass < 2; pass++) // the Lead 1 Jan: the holding alone, then the holding with the coarse count (fire.words_coarse)
                {
                    WoodFireRig.FireWordsCoarseOn = pass == 1; string tg = pass == 0 ? "" : " + COARSE"; float passT = Time.time; if (pass == 1) CoarseCmp("HOLD + COARSE, the fire of 4 after the first pass", Fire());
                    WoodFireRig.FireWordsHoldOn = true;
                    yield return LookAtFire(); int first = rig.LastCounts; float tOn = Time.time; while ((rig.LastCounts == first || rig.LastBusy) && Time.time - tOn < 240f) { Warm(); yield return null; } // the one count the switch needs (no held count yet)
                    yield return Quiet(30f, true); int onC = qc, onBusy = qBusy, onN = qn, onSafe = qSafe; float onMs = qMs; string onW = qWords, onWhy = qWhy;
                    yield return Quiet(30f, false); int onE = qe, onSafeE = qSafe; float onEMs = qMs;
                    Debug.Log($"LOOPC FIRE-STATUS HOLD on{tg}: 30 s looking at it: {onC} counts ({(onWhy == "" ? "none" : onWhy)}), a count under way in {onBusy} of {onN} frames, {onMs:0.000} ms a frame on the mean; 30 s looking away near it: {onE} early counts, {onEMs:0.000} ms a frame; safety recounts {onSafe + onSafeE} (every {S.holdAgainS:0} s); the words '{onW}'; a held 'lasts' fell {rig.LastHeldFalls} times so far");
                    Check(onC + onE - onSafe - onSafeE <= 1, $"HOLD{tg}: 60 s in a quiet camp with fire.words_hold on: {onC + onE} counts, of them {onSafe + onSafeE} safety recounts; at most 1 besides ({(onWhy == "" ? "no reason" : onWhy)}); off it was {offC + offE}");
                    if (pass == 0) Check(onW == offW, $"HOLD: the same words on as off: '{onW}' / '{offW}'");
                    else Debug.Log($"LOOPC FIRE-STATUS HOLD{tg}: the words '{onW}' (the fire was changed by the first pass, so its words are judged by the fine count against the coarse one above, not against off's '{offW}')");
                    yield return Arrive(tg == "" ? " HOLD" : " HOLD + COARSE"); yield return WallLate(tg == "" ? " HOLD" : " HOLD + COARSE");
                    // each real change recounts; a shown "lasts" falls at once where the change can only shorten it
                    // the Lead 1 Jan (fw-e): the old claim "a shown 'lasts' does not stand two frames after" counted from the gate's act; the game sees a wall or the wind
                    // later (the wall's shelter ray is kept 2 s per cell; the wind is the mean of 60 s). Now: (1) it falls within two frames after the game's own wind at the fire
                    // has crossed the step; (2) a wall taken away: counted from the act, the old 'lasts' stands no longer than 3.0 s of the game's clock; (3) never longer than with
                    // the hold off in this run (WALL LATE OFF). A read counts only after a rig tick since the act. The recount of laid wood: the count began after it and holds it
                    IEnumerator Change(string what, System.Action act, string want, bool shortens, bool wall = false, WoodPiece laid = null)
                    {
                        yield return LookAtFire(); int c = rig.LastCounts, f0 = rig.LastHeldFalls; string w0 = rig.LastWords; var fa = Fire(); float wA = fa != null ? rig.LastWindAt(fa) : 0f;
                        float tA = Time.time, fdt = Time.captureDeltaTime > 0f ? Time.captureDeltaTime : Time.deltaTime; int tickA = rig.LastTickFrame; act(); int crossF = -1, fallF = -1; float crossS = -1f, standS = -1f, wNow = wA;
                        while (Time.time - tA < 240f)
                        {
                            Warm(); yield return null; var fn = Fire(); if (fn != null) wNow = rig.LastWindAt(fn);
                            if (crossF < 0 && fn != null && Mathf.Abs(wNow - wA) >= S.windStepMs) { crossF = Time.frameCount; crossS = Time.time - tA; }
                            if (fallF < 0 && rig.LastHeldFalls > f0) fallF = rig.LastFallFrame;
                            if (standS < 0f && rig.LastTickFrame > tickA && rig.LastWords != S.yes) standS = Time.time - tA;
                            if (rig.LastCounts > c && !rig.LastBusy) break;
                        }
                        string nums = $"'{w0}' -> '{rig.LastWords}'; the game's wind at the fire {wA:0.00} -> {wNow:0.00} m/s, crossed the step {(crossS < 0f ? "never" : $"{crossS:0.00} s after the act")}; the first fall {(fallF < 0 ? "none" : $"{fallF - crossF} frames ({(fallF - crossF) * fdt:0.00} s) after the crossing")}; the old word gone {(standS < 0f ? "never" : $"{standS:0.00} s after the act")}";
                        if (laid != null) Check(rig.LastCounts > c && rig.LastTakenMadeAt >= tA && rig.LastTakenHolds(laid.Id), $"HOLD{tg}: {what}: counted again: the count began {rig.LastTakenMadeAt - tA:+0.00;-0.00} s after the wood and holds it {rig.LastTakenHolds(laid.Id)} (its name '{rig.LastWhy}'; {rig.LastCounts - c} counts): '{w0}' -> '{rig.LastWords}' ({Line()})");
                        else Check(rig.LastCounts > c && rig.LastWhy.StartsWith(want), $"HOLD{tg}: {what}: counted again ('{rig.LastWhy}', {rig.LastCounts - c} counts): '{w0}' -> '{rig.LastWords}' ({Line()})");
                        Debug.Log($"LOOPC FIRE-STATUS HOLD{tg} WHEN: {what}: {nums}");
                        if (!shortens) yield break;
                        if (w0 != S.yes) { Debug.Log($"LOOPC FIRE-STATUS HOLD{tg}: {what}: no '{S.yes}' shown before, the fall not measured ({nums})"); yield break; }
                        // the Lead 1 Jan (fw-f): was "within two frames"; the count samples the wind once a second (LastWindSample), so the held count can see the step up to 1 s after the gate's read does (fw-f: 30 frames, 1.00 s)
                        Check(crossF >= 0 && fallF >= 0 && (fallF - crossF) * fdt <= 1f + 2f * fdt + 1e-3f, $"HOLD{tg}: {what}: the count samples the wind once a second: the shown '{S.yes}' falls at most 1 s + 2 frames after the game's own wind at the fire crossed the step, and never later than OFF (below) ({nums})");
                        if (wall) Check(standS >= 0f && standS <= 3.0f, $"HOLD{tg}: {what}: counted from the act, the old '{S.yes}' stands no longer than 3.0 s of the game's clock (2 s of the ray's memory and a margin) ({nums})");
                        Check(standS >= 0f && standS <= offLateS, $"HOLD{tg}: {what}: the old '{S.yes}' stands no longer than with the hold off in this run ({offLateS:0.00} s, WALL LATE OFF) ({nums})");
                    }
                    var stick = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0.1f, lay + up * 0.3f + Vector3.up * 0.2f, lay - up * 0.3f + Vector3.up * 0.2f);
                    yield return Change("a lit stick laid on", () => { rig.W.Pieces.Add(stick); rig.PlaceAt(stick, lay + Vector3.up * 0.2f, up); rig.W.Light(stick, lay + Vector3.up * 0.2f, false); }, "fuel", false, laid: stick);
                    yield return Change("the upwind wall taken away", () => { sn.ExtraWalls.Remove(gap); sn.ExtraShare.Remove(gap); gap.gameObject.SetActive(false); Physics.SyncTransforms(); }, "the wind", true, wall: true);
                    yield return Change("the wind up by 4 m/s", () => HoldWind(windWant + 4f), "the wind", true);
                    yield return Change("the wind back", () => HoldWind(windWant), "the wind", false);
                    yield return Change("the wall set again", () => { gap.gameObject.SetActive(true); sn.ExtraWalls.Add(gap); sn.ExtraShare[gap] = 1f; Physics.SyncTransforms(); }, "the wind", false);
                    var pull = logs.Where(p => p.AnyHot && !p.Held).OrderByDescending(p => p.Cm).FirstOrDefault();
                    if (pull == null) { Debug.Log("LOOPC FIRE-STATUS HOLD: wood pulled out: NOT MEASURED, no hot log"); unproven += (unproven == "" ? "" : "; ") + "wood pulled out not measured"; }
                    else
                    {
                        yield return LookAtFire(); float t6 = Time.time; while (rig.LastBusy && Time.time - t6 < 240f) { Warm(); yield return null; } // its words settled first
                        string w0 = rig.LastWords; int cP = rig.LastCounts, tickP = rig.LastTickFrame, early = 0; var away = On(lay + across * 4.5f) + Vector3.up * 0.1f; rig.PlaceAt(pull, away, across);
                        int bad = 0; float t7 = Time.time; while (rig.LastCounts == cP && Time.time - t7 < 240f) { yield return null; if (rig.LastWords == S.yes && rig.LastCounts == cP) { if (rig.LastTickFrame > tickP) bad++; else early++; } } /* the Lead 1 Jan (fw-f): the bound the code gives is one tick (the pulled log leaves the held count's ids: LastHeld falls at once); fw-f's one read was the new count's own answer, read on the frame it was done */ // the Lead 1 Jan: a read counts only after a rig tick has come since the pull // until a count made after the pull is done
                        if (w0 != S.yes) { Debug.Log($"LOOPC FIRE-STATUS HOLD: wood pulled out: NOT MEASURED, it did not say '{S.yes}' before ('{w0}')"); unproven += (unproven == "" ? "" : "; ") + "wood pulled out not measured (no 'lasts' before)"; }
                        else Check(bad == 0 && rig.LastCounts > cP, $"HOLD{tg}: a burning log pulled 4.5 m out of it: no '{S.yes}' from the old count stands past the rig's first tick (the bound the code gives: the log leaves the held count) ('{w0}' before; {bad} reads after a rig tick showed it before a count made after the pull was done ({early} reads before the rig's first tick since the pull, not counted) ({rig.LastCounts - cP} done, {Time.time - t7:0.0} s); then '{rig.LastWords}', '{rig.LastWhy}'; {Line()})");
                    }
                    Debug.Log($"LOOPC FIRE-STATUS HOLD{tg}: this pass took {Time.time - passT:0} game s; a held 'lasts' fell {rig.LastHeldFalls} times so far; {(Fire() != null ? $"fire {Fire().Kw:0.0} kW" : "the fire is out")}");
                    if (Fire() == null) break;
                }
                WoodFireRig.FireWordsCoarseOn = coarseWas;
                WoodFireRig.FireWordsHoldOn = holdWas; clock.Paused = true;
            }
            // ===== the cost of counting a near fire before he looks, with 30 more fires lit round him by the gate (Lead 12-26: with 28 to 31). A number, no check =====
            {
                var c0 = pl.position; for (int i = 0; i < 30; i++) { var at = On(c0 + across * ((i % 6 - 2.5f) * 1.7f) + up * ((i / 6 - 2f) * 1.7f)) + Vector3.up * 0.1f; for (int k = 0; k < 2; k++) { var dir = (k == 0 ? up : across); var p = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0.1f, at - dir * (ls.stickLenM * 0.5f), at + dir * (ls.stickLenM * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at + Vector3.up * (0.03f * k), dir); rig.W.Light(p, at, false); } }
                yield return Aim(c0 + Vector3.up * 30f + up * 8f, 0.4f); yield return Seconds(2f); int fires = rig.W.Groups.Count(q => !q.Held && q.Kw > 0f);
                Time.captureFramerate = 0; yield return Frames(20); rig.LastEarlyReset(); int e1 = rig.LastEarly, fr = 0; float t10 = Time.unscaledTime; while (Time.unscaledTime - t10 < 20f) { fr++; yield return null; } float spent = Time.unscaledTime - t10; Time.captureFramerate = 30;
                Debug.Log($"LOOPC FIRE-STATUS near fires: {fires} fires burning ({rig.W.Groups.Count(q => !q.Held && q.Kw > 0f)} at the end), no fire looked at: {rig.LastFire == null}; {spent:0} s real time, {fr} frames, {rig.LastEarly - e1} counts done before he looks (the nearest fire within {S.lookM + S.earlyM:0.0} m, again after {S.earlyAgainS:0} s): at most {rig.LastEarlyMaxMs:0.00} ms in a frame (the frame that makes the copy {rig.LastEarlyMakeMaxMs:0.00}), {rig.LastEarlySumMs / fr:0.000} ms on the mean; {rig.LastEarlyBusy} frames with a count under way; in the others, only looking for the nearest, at most {rig.LastEarlyIdleMaxMs:0.000} ms; the longest single step {rig.LastEarlyStepMaxMs:0.00} ms ({rig.LastEarlyStepWhy})");
            }
            foreach (var q in rig.W.Groups.Where(q => !q.Held && q.Kw > 0f).ToList()) CoarseCmp($"near fire at {Flat(q.At - pl.position).magnitude:0.0} m", q);
            Check(coarseN > 0 && coarseRed == "", $"COARSE (fire.words_coarse): {coarseN} gate fires counted fine and coarse: never longer, the same word, kW within 5 % at each whole minute (worst {coarseWorst * 100f:0.0} %){(coarseRed == "" ? "" : ": " + coarseRed)}");
            Debug.Log($"LOOPC FIRE-STATUS word claims: {wordN}, inside the margin (logged, not judged): {wordOff}");
            if (wordOff * 3 > wordN) unproven += (unproven == "" ? "" : "; ") + $"{wordOff} of {wordN} fire words fell inside the margin: the check says too little";
            foreach (var c in walls) { sn.ExtraWalls.Remove(c); sn.ExtraShare.Remove(c); }
            GE.Survival.Core.CursorGate.Driven = false;
            Done();
        }
    }
}
