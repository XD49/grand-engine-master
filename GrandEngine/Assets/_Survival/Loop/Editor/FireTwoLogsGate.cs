using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // FIRE-WORDS-1 (Lead 12-26): two 20 cm logs burnt alone to the end, close together, apart, and laid as the fire-status gate lays them. In two of the
    // five burns at the game's wood life the count of such a fire flipped between "over 130 min" and about 8 min; no run had burnt two logs to the end.
    // Four fires at once in a calm, then four at 6 m/s. Each sample: the gap between the two logs, the fire's power, the count (no share, no margin). When
    // a count jumps, the same fire is counted again with the wood back where it lay a sample before: is it the wood that moved, or something else?
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireTwoLogsGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void FireTwoLogsGate() => GateGo(FireTwoLogsRun(), PlaygroundTools.ScenePath, () => { GateInput.StopToTurn = true; PlaygroundTools.MakeScene(); });

        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool QueryThreadCycleTime(System.IntPtr thread, out ulong cycles);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern System.IntPtr GetCurrentThread();

        sealed class Two
        {
            public string Name; public Vector3 At; public WoodPiece A, B; public float HotAt = -1f, LastFlame = -1f, OutAt = -1f, SticksOut = -1f; public bool Four; public float FedAt = -1f;
            public readonly List<(float at, float said, float gap, float kw)> Each = new List<(float, float, float, float)>(); public Dictionary<int, (Vector3 a, Vector3 b)> Was; public int Logs = 2; public string Lay = ""; public Again Why; public string Say = ""; public float SaidS, SaidAt; public readonly List<WoodPiece> All = new List<WoodPiece>(); public List<Vector3> Rest; public List<Vector3> Was2; public float At2; public readonly List<string> Moves = new List<string>(); public readonly List<(float at, float gap, float far)> Roll = new List<(float, float, float)>(); public readonly List<float[]> Wide = new List<float[]>();
        }

        static IEnumerator FireTwoLogsRun()
        {
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) == null || !pw.Started || pw.Relaid < 3
                || (host = Object.FindAnyObjectByType<PlaygroundHost>()) == null || !host.Ready) && Time.time - t < 120f) yield return null;
            if (pw == null || !pw.Started || host == null) { Check(false, "the playground with the world's rigs did not come up"); Done(); yield break; }
            var rig = W; var ls = L.settings; var g = O.Valley.Ground; var sn = O.Snow; var S = rig.Last; var c0 = O.Valley.Player.transform.position; Time.captureFramerate = 30;
            yield return Seconds(2f); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var wsT = System.Type.GetType("GE.Survival.Camp.WindShelter, GE.Survival.Camp"); var campSet = UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Survival/Camp/Settings/CampSettings.asset");
            if (wsT == null || !campSet) { Check(false, "the camp's wind rule (Camp/WindShelter) or its settings were not found"); Done(); yield break; }
            var ws = rig.GetComponent(wsT) ?? rig.gameObject.AddComponent(wsT); wsT.GetField("settings").SetValue(ws, campSet);
            rig.Fire.fuelLastsMul = (float)campSet.GetType().GetField("fuelLastsMul").GetValue(campSet); var lw = rig.GetComponent<LoopWood>(); if (lw) lw.settings.stickBundles = false;
            void HoldWind(float ms)
            {
                var ns = rig.GetComponent<GE.Survival.FireScene.NightScene>(); var kind = GE.Survival.Snow.WeatherKind.Calm;
                if (ns && (ns.settings.mild.kind == kind || ns.settings.duskKind == kind || ns.settings.nightKind == kind)) kind = GE.Survival.Snow.WeatherKind.Clear;
                sn.SetWeatherNow(kind); sn.Weather.WindAdd = ms - sn.Settings.weather.Get(kind).windMs; sn.Weather.FallSet = 0f; rig.LastWindReset();
            }
            WoodPiece Lay(string kind, float cm, float len, Vector3 at, Vector3 dir) { var p = rig.W.MakeOf(kind, cm, len, rig.startWet, at - dir * (len * 0.5f), at + dir * (len * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); return p; }
            List<WoodPiece> Lies(Vector3 at) => rig.W.Pieces.Where(p => !p.Held && !p.Carried && Flat(p.Mid - at).magnitude < 1.6f).ToList();
            WoodGroup Of(Two f) { WoodGroup b = null; foreach (var q in rig.W.Groups) if (!q.Held && Flat(q.At - f.At).magnitude < 1.6f && (b == null || q.Kw > b.Kw)) b = q; return b; }
            float Gap(Two f) { WoodFire.Closest(f.A.A, f.A.B, f.B.A, f.B.B, out var p, out var q); return Vector3.Distance(p, q) - f.A.R - f.B.R; }
            float Count(Two f, WoodGroup q, Dictionary<int, (Vector3 a, Vector3 b)> back) { var sim = rig.LastStart(q, rig.LastWindAt(q), 12000f); if (back != null) foreach (var p in sim.F.Pieces) if (back.TryGetValue(p.Id, out var e)) { p.A = e.a; p.B = e.b; } rig.LastRun(sim, float.MaxValue); return sim.T; }
            // the count with every hot piece set this much further from the fire's middle, half the gap each: does the answer hold if the wood lies a little further apart?
            float CountWide(WoodGroup q, float gap) { var sim = rig.LastStart(q, rig.LastWindAt(q), 12000f); WoodFireRig.LastSpread(sim, gap); rig.LastRun(sim, float.MaxValue); return sim.T; }
            bool few = System.Environment.GetEnvironmentVariable("TWO_GAPS") == "two"; var wides = few ? new[] { 0f, 0.3f } : new[] { 0f, 0.08f, 0.12f, 0.2f, 0.3f }; // TWO_GAPS=two: only the two counts the game makes, half as often: twelve fires of four logs with all five ran past the gate's hour (12-27)
            float cm = ls.logMinCm + 2f; Check(rig.Fire.fuelLastsMul > 1.5f, $"as in the game: wood lasts x{rig.Fire.fuelLastsMul:0.0}; two logs of {cm:0} cm, {ls.logLenM:0.0} m, on six sticks of {ls.stickCm:0.0} cm");
            // the third round (the Checker 12-26): the four-log fire behind walls counted over 130 min in all five burns and none burnt it to its end. TWO_ONLY=four: that round only
            // TWO_ONLY=wide: twelve new fires a round (two logs at 0, 3 and 6 m/s, four logs at 0 and 6), an hour each, three of each way the player can lay them (Lead 12-26):
            // side by side as the armful is laid on a fire (WoodFireHold.FeedAll: layers crossing, 5 cm between), as the gate lays them, crossed one on the other, dropped from the hand.
            // Which safety gap keeps "lasts" true, and how far do the logs roll by themselves?
            string only = System.Environment.GetEnvironmentVariable("TWO_ONLY"); bool fourOnly = only == "four", wide = only == "wide"; var rounds = wide ? new[] { 0f, 3f, 6f, 0f, 6f } : new[] { 0f, 6f, 0f }; float most = wide ? 2400f : 12000f; string part = System.Environment.GetEnvironmentVariable("TWO_PART"); /* one round (0 to 4) or "step" alone: all in one run is longer than the gate's hour */ int.TryParse(System.Environment.GetEnvironmentVariable("TWO_TURN"), out int turned); /* the whole laying turned by so many degrees: other fires than the ones before */ var rnd = new System.Random(1226 + turned); int wrong = 0, jumps = 0, byMove = 0;
            for (int round = 0; round < rounds.Length; round++)
            {
                if (fourOnly && round < 2 || !string.IsNullOrEmpty(part) && part != round.ToString()) continue; HoldWind(rounds[round]); yield return Seconds(2f); string where = $"wind {rounds[round]:0}"; var up = new Vector3(-sn.WindToward.x, 0f, -sn.WindToward.y).normalized; if (up.sqrMagnitude < 0.5f) up = Vector3.forward; if (wide) up = Quaternion.Euler(0f, turned, 0f) * up; var across = Vector3.Cross(Vector3.up, up);
                var fires = new List<Two>(); var names = new[] { "close (3 cm)", "apart (40 cm)", "as the gate lays them, 1", "as the gate lays them, 2" }; if (!wide && round == 2) names = new[] { "four logs, 1", "four logs, 2", "four logs, 3", "two logs beside them" };
                for (int i = 0; i < (wide ? 12 : 4); i++)
                {
                    var at = wide ? c0 + across * ((i % 4 - 1.5f) * 4f + (round > 2 ? 2f : 0f)) + up * ((round % 3 == 0 ? 4f : round % 3 == 1 ? -12f : 16f) + i / 4 * 4f) : c0 + across * ((i - 1.5f) * 4f) + up * (round == 0 ? 5f : round == 1 ? -5f : 11f); at.y = g.SurfaceHeight(at.x, at.z); var f = new Two { Name = wide ? $"{where}, {(round > 2 ? 4 : 2)} logs {new[] { "side by side", "as the gate lays them", "crossed", "dropped" }[i % 4]}, {i / 4 + 1}" : $"{where}, {names[i]}", At = at, Four = !wide && round == 2 && i < 3, Logs = wide && round > 2 ? 4 : 2, Lay = wide ? new[] { "side by side", "as the gate lays them", "crossed", "dropped" }[i % 4] : "" };
                    var sticks = new List<WoodPiece>(); for (int k = 0; k < 6; k++) sticks.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + up * (-0.35f + 0.14f * k) + Vector3.up * 0.04f, across));
                    bool gate = i > 1 || round == 2 || wide; float half = cm / 200f + (i == 0 ? 0.015f : i == 1 ? 0.2f : 0f); if (gate) half = 0.12f; float turn = gate ? 0.25f : 0f, h = gate ? 0.25f : 0.04f + cm / 200f + ls.stickCm / 100f;
                    if (wide)
                    {
                        float gapM = ArmfulSettings.Live.feedGapM, rr = cm / 200f; float Rnd(float m) => m * (2f * (float)rnd.NextDouble() - 1f);
                        for (int k = 0; k < f.Logs; k++)
                        {
                            int lay = k / 2; float side = k % 2 == 0 ? -1f : 1f; Vector3 dir = up, mid = at;
                            if (i % 4 == 0) { dir = lay == 0 ? up : across; mid += Vector3.Cross(Vector3.up, dir) * (side * (rr + gapM * 0.5f)); }
                            else if (i % 4 == 1) { mid += across * (side * 0.12f); dir = (up - across * (side * 0.25f)).normalized; }
                            else if (i % 4 == 2) dir = k % 2 == 0 ? up : across;
                            else { mid += across * Rnd(0.15f) + up * Rnd(0.15f); dir = (up + across * Rnd(1.5f)).normalized; }
                            var p = Lay(WoodFire.KindOf(cm), cm, ls.logLenM, mid, dir); f.All.Add(p);
                            if (i % 4 == 3) { p.A += Vector3.up * 0.45f; p.B += Vector3.up * 0.45f; p.Layout(); rig.Bodies.Put(p, true); yield return Seconds(1f); } // let go at the hands' height
                        }
                        f.A = f.All[0]; f.B = f.All[1];
                    }
                    else {
                    f.A = Lay(WoodFire.KindOf(cm), cm, ls.logLenM, at - across * half + Vector3.up * h, (up + across * turn).normalized); f.B = Lay(WoodFire.KindOf(cm), cm, ls.logLenM, at + across * half + Vector3.up * h, (up - across * turn).normalized);
                    }
                    foreach (var p in sticks) for (int s = 0; s < p.S.Length; s++) rig.W.Light(p, p.S[s].At, false); fires.Add(f);
                }
                int steps0 = rig.maxStepsPerFrame; const float scale = 6f; rig.maxStepsPerFrame = Mathf.Max(steps0, Mathf.CeilToInt(scale / 30f / WoodFireRig.StepS) + 1); float start = Time.time, next = 0f, told = 0f;
                yield return Seconds(1f); Time.timeScale = scale;
                while (Time.time - start < most && fires.Any(f => f.OutAt < 0f))
                {
                    Warm(); float now = Time.time - start; bool sample = now >= next; if (sample) next = now + (now < 180f ? 3f : now < 900f ? 15f : 60f) * (few && now < 900f ? 2f : 1f);
                    foreach (var f in fires)
                    {
                        if (f.OutAt >= 0f) continue; var here = Lies(f.At); if (here.Any(p => p.AnyBurning)) f.LastFlame = now; if (f.HotAt < 0f && f.A.AnyHot && f.B.AnyHot) f.HotAt = now;
                        if (f.Four && f.FedAt < 0f && f.HotAt >= 0f && now - f.HotAt >= 90f) { f.FedAt = now; for (int k = 0; k < 2; k++) Lay(WoodFire.KindOf(cm), cm, ls.logLenM, f.At + across * (k == 0 ? -0.12f : 0.12f) + Vector3.up * 0.45f, (up + across * (k == 0 ? 0.25f : -0.25f)).normalized); Debug.Log($"LOOPC TWO {f.Name}: two more logs laid on at {now:0} s"); }
                        if (f.SticksOut < 0f && f.HotAt >= 0f && !here.Any(p => p.Kind == "stick" && p.AnyBurning)) { f.SticksOut = now; Debug.Log($"LOOPC TWO {f.Name}: the sticks are out at {now:0} s, the logs {Gap(f) * 100f:0.0} cm apart"); }
                        if (f.HotAt < 0f && now > 240f || now - Mathf.Max(0f, f.LastFlame) >= S.flameGoneS) { f.OutAt = Mathf.Max(0f, f.LastFlame); if (f.Why != null && Mathf.Abs(f.SaidS - (f.OutAt - f.SaidAt)) > Mathf.Max(15f, 0.1f * (f.OutAt - f.SaidAt))) f.Say = f.Why.Tell(S.flameGoneS); f.Why = null; continue; }
                        if (wide)
                        {   // where the logs came to rest (4 s after the last was laid), and how far each has gone since
                            f.Why?.Look(); if (f.Why != null && now - f.SaidAt > 900f) { f.Why = null; }
                            if (f.Rest == null && now >= 4f) f.Rest = f.All.Select(p => p.Mid).ToList();
                            if (f.Was2 == null) { if (now >= 4f) { f.Was2 = f.All.Select(p => p.Mid).ToList(); f.At2 = now; } }
                            else if (now - f.At2 >= 1f)
                            {   // each second a log went over 2 cm: how far, how much of it sideways (a roll goes sideways), how far it fell, and the sticks left
                                for (int k = 0; k < f.All.Count; k++) { var d = f.All[k].Mid - f.Was2[k]; float fl = Flat(d).magnitude; if (fl > 0.02f) { var ax = Flat(f.All[k].B - f.All[k].A).normalized; f.Moves.Add($"{now:0} s log {k + 1} {fl * 100f:0} cm ({Mathf.Sqrt(Mathf.Max(0f, fl * fl - Mathf.Pow(Vector3.Dot(Flat(d), ax), 2f))) * 100f:0} sideways) fell {-d.y * 100f:0.0}"); } f.Was2[k] = f.All[k].Mid; } f.At2 = now;
                            }
                            if (f.Rest != null && sample) f.Roll.Add((now, f.All.Max(a => f.All.Where(z => z != a).Min(z => { WoodFire.Closest(a.A, a.B, z.A, z.B, out var x, out var y); return Vector3.Distance(x, y) - a.R - z.R; })), f.All.Select((p, k) => Flat(p.Mid - f.Rest[k]).magnitude).Max()));
                        }
                        if (!sample || f.HotAt < 0f) continue; var q = Of(f); if (q == null) continue; if (wide && (now > 1200f && (int)(now / 60f) % 5 != 0)) continue; float c = Count(f, q, null); if (wide && f.SaidS == 0f) { f.Why = new Again(rig, q, rig.LastWindAt(q)); f.SaidS = c; f.SaidAt = now; } if (wide || !string.IsNullOrEmpty(part)) f.Wide.Add(wides.Select((w, k) => k == 0 ? c : CountWide(q, w)).Prepend(now).Append(rig.LastStart(q, rig.LastWindAt(q), 1f).Loose ? 1f : 0f).ToArray()); /* last: would the game ask the second count now (sticks still burn at two logs) */ float gap = Gap(f); string why = "";
                        if (f.Each.Count > 0) { var e = f.Each[f.Each.Count - 1]; float end = now + c, was = e.at + e.said; if (Mathf.Abs(end - was) > Mathf.Max(20f, 0.15f * Mathf.Max(c, e.said))) { jumps++; float b = now + Count(f, q, f.Was); bool move = Mathf.Abs(b - was) < Mathf.Abs(b - end); if (move) byMove++; why = $" JUMP: the end told moved from {was:0} to {end:0} s; with the wood where it lay before {b:0} s: {(move ? "the wood moved" : "not the wood's move")}"; } }
                        f.Each.Add((now, c, gap, q.Kw)); f.Was = here.ToDictionary(p => p.Id, p => (p.A, p.B)); if (why != "" || now < 180f || now >= told) Debug.Log($"LOOPC TWO {f.Name}: {now:0} s, {q.Kw:0.0} kW, {here.Count(p => p.AnyBurning)} flaming, gap {gap * 100f:0.0} cm, the count {c:0} s{why}");
                    }
                    if (sample && now >= told) told = now + 300f; yield return null;
                }
                Time.timeScale = 1f; rig.maxStepsPerFrame = steps0;
                if (wide)
                {   // still in flames at the end: it lasts at least that long, and a count past the end is not judged
                    foreach (var f in fires) { bool lives = f.OutAt < 0f; float real = lives ? most : f.OutAt; if (f.HotAt < 0f || f.Wide.Count == 0) { Debug.Log($"LOOPC TWO WIDE {f.Name}: no measure (logs caught: {f.HotAt >= 0f})"); continue; }
                        Debug.Log($"LOOPC TWO WIDE {f.Name}: {(lives ? "still in flames after" : "out after")} {real / 60f:0.0} min, {f.Wide.Count} counts; gap of the first two logs {f.Each.Min(e => e.gap) * 100f:0.0} to {f.Each.Max(e => e.gap) * 100f:0.0} cm; " + string.Join("; ", wides.Select((w, k) => $"{w * 100f:0} cm: too long {(lives ? 0 : f.Wide.Count(x => x[0] < real && x[k + 1] * 0.87f > real - x[0] + 15f))}, the worst {(lives ? 0f : f.Wide.Where(x => x[0] < real).Select(x => x[k + 1] * 0.87f - (real - x[0])).DefaultIfEmpty(0f).Max()):0} s, first {f.Wide[0][k + 1] / 60f:0.0} min")));
                        if (f.Roll.Count > 0) { var until = f.SticksOut > 0f ? f.SticksOut : real; var early = f.Roll.Where(x => x.at <= until).ToList(); if (early.Count > 0) Debug.Log($"LOOPC TWO ROLL {f.Name}|{f.Lay}|{f.Logs} logs|wind {rounds[round]:0}|at rest {early[0].gap * 100f:0.0} cm|widest while the sticks burnt {early.Max(x => x.gap) * 100f:0.0}|when the sticks were out {early[early.Count - 1].gap * 100f:0.0}|widest later {f.Roll.Where(x => x.at >= until).Select(x => x.gap).DefaultIfEmpty(0f).Max() * 100f:0.0}|a log moved while the sticks burnt {early[early.Count - 1].far * 100f:0} cm, most {early.Max(x => x.far) * 100f:0}|later most {f.Roll.Max(x => x.far) * 100f:0}|sticks out {until:0} s|{(lives ? "still in flames after" : "out after")} {real / 60f:0.0} min"); }
                        float sl = 0f; for (int k = 0; k < 8; k++) { var v = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 0.5f; sl = Mathf.Max(sl, Mathf.Abs(g.SurfaceHeight(f.At.x + v.x, f.At.z + v.z) - g.SurfaceHeight(f.At.x - v.x, f.At.z - v.z))); }
                        Debug.Log($"LOOPC TWO MOVES {f.Name}|points {Mathf.Repeat(Mathf.Atan2(f.All[0].B.x - f.All[0].A.x, f.All[0].B.z - f.All[0].A.z) * Mathf.Rad2Deg, 45f):0.0} deg off an eighth turn|the ground falls {sl * 100f:0.0} cm in a metre|{f.Moves.Count} moves: {string.Join("; ", f.Moves.Take(40))}");
                        if (f.Say != "") Debug.Log($"LOOPC TWO WHY {f.Name}: counted at {f.SaidAt:0} s, said {f.SaidS:0} s; {f.Say}");
                        Debug.Log($"LOOPC TWO EACH {f.Name}|{(lives ? "lives" : "out")}|{real:0}|" + string.Join(" ", f.Wide.Select(x => string.Join(",", x.Select(y => y.ToString("0")))))); }
                    foreach (var f in fires) foreach (var p in Lies(f.At)) rig.W.Pieces.Remove(p); yield return Seconds(1f); continue;
                }
                foreach (var f in fires)
                {
                    if (f.Wide.Count > 0) Debug.Log($"LOOPC TWO EACH {f.Name}|{(f.OutAt < 0f ? "lives" : "out")}|{(f.OutAt < 0f ? most : f.OutAt):0}|" + string.Join(" ", f.Wide.Select(x => string.Join(",", x.Select(y => y.ToString("0"))))));
                    if (f.OutAt < 0f || f.HotAt < 0f || f.Each.Count == 0) { Check(false, $"{f.Name}: no measure (logs caught: {f.HotAt >= 0f}, out: {f.OutAt >= 0f})"); continue; }
                    if (f.Four) f.Each.RemoveAll(e => e.at < f.FedAt + 60f); if (f.Each.Count == 0) { Check(false, $"{f.Name}: out before the new logs caught"); continue; } // judged from 60 s after the feeding: wood laid on later is not the count's fault
                    int bad = f.Each.Count(e => e.at < f.OutAt && e.said > (f.OutAt - e.at) * 1.1f && e.said > f.OutAt - e.at + 15f); if (bad > 0) wrong++; var w = f.Each.Where(e => e.at < f.OutAt).OrderByDescending(e => e.at + e.said).First(); var fst = f.Each[0]; var lst = f.Each.Last(e => e.at < f.OutAt || e.at == fst.at);
                    Check(bad == 0, $"{f.Name}: out after {f.OutAt / 60f:0.0} min; the logs caught at {f.HotAt:0} s, the sticks out at {f.SticksOut:0} s; gap {fst.gap * 100f:0.0} -> {lst.gap * 100f:0.0} cm (least {f.Each.Min(e => e.gap) * 100f:0.0}, most {f.Each.Max(e => e.gap) * 100f:0.0}); {bad} of {f.Each.Count} counts over 10% and 15 s too long, the worst at {w.at:0} s: said {w.said / 60f:0.0} min, real {(f.OutAt - w.at) / 60f:0.0}; the first count {fst.said / 60f:0.0}, real {(f.OutAt - fst.at) / 60f:0.0}; the last count too long at {(bad > 0 ? f.Each.Last(e => e.at < f.OutAt && e.said > (f.OutAt - e.at) * 1.1f && e.said > f.OutAt - e.at + 15f).at : 0f):0} s");
                }
            }
            // the slow step (8.6 ms in one of five burns, no memory collected in it): 30 small fires close round him as in the fire-status gate, the count's own steps timed one by one,
            // by the clock and by the processor's cycles this thread really had. Few cycles in a slow step: the computer did something else then. Many: the step is slow itself, and which part of it
            if (string.IsNullOrEmpty(part) || part == "step")
            {
                HoldWind(6f); yield return Seconds(2f); for (int i = 0; i < 30; i++) { var at = c0 + new Vector3((i % 6 - 2.5f) * 1.7f, 0f, (i / 6 - 2f) * 1.7f + 18f); at.y = g.SurfaceHeight(at.x, at.z); for (int k = 0; k < 2; k++) { var p = Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * (0.05f + 0.03f * k), k == 0 ? Vector3.right : Vector3.forward); rig.W.Light(p, at, false); } }
                { var at = c0 + new Vector3(8f, 0f, 18f); at.y = g.SurfaceHeight(at.x, at.z); for (int k = 0; k < 40; k++) { var p = Lay("stick", ls.stickCm, ls.stickLenM, at + new Vector3((k % 5 - 2) * 0.12f, 0.05f + 0.03f * (k / 5), 0f), k / 5 % 2 == 0 ? Vector3.forward : Vector3.right); rig.W.Light(p, at, false); } } // and one big one
                yield return Seconds(2f); Time.captureFramerate = 0; var all = new List<(double ms, ulong cyc, string what)>(); var ab = new[] { new List<double>(), new List<double>() }; var bytes = new long[2]; double per = 1000.0 / System.Diagnostics.Stopwatch.Frequency; float end = Time.realtimeSinceStartup + 90f; int counts = 0, big = 0;
                while (Time.realtimeSinceStartup < end)
                {
                    var q = rig.W.Groups.Where(x => !x.Held && x.Kw > 0f).OrderByDescending(x => x.Pieces).ElementAtOrDefault(counts % 8); counts++; if (q == null) break; var sim = rig.LastStart(q, rig.LastWindAt(q), 600f); bool old = counts / 8 % 2 == 1; sim.F.OldPass = old; big = Mathf.Max(big, sim.F.Pieces.Count); double spent = 0.0;
                    for (int n = 0; n < 200 && spent < 8.0; n++) { long by = System.GC.GetAllocatedBytesForCurrentThread(); QueryThreadCycleTime(GetCurrentThread(), out ulong a); long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); sim.F.Step(1f, sim.WindToward, sim.StepWind, sim.Fall); double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * per; QueryThreadCycleTime(GetCurrentThread(), out ulong b); spent += ms; ab[old ? 1 : 0].Add(ms); bytes[old ? 1 : 0] += System.GC.GetAllocatedBytesForCurrentThread() - by; var pm = sim.F.PartMs; all.Add((ms, b - a, $"{(old ? "all pairs" : "grid")}, step {n}, {sim.F.Pieces.Count} pieces, {sim.F.LiveSegs} hot parts, parts of the step {pm[0]:0.00} {pm[1]:0.00} {pm[2]:0.00} {pm[3]:0.00} ms, collections {sim.F.StepGcs}")); }
                    yield return null;
                }
                Time.captureFramerate = 30; for (int k = 0; k < 2; k++) if (ab[k].Count > 0) { ab[k].Sort(); Debug.Log($"LOOPC TWO STEP {(k == 0 ? "the grid pass (as now)" : "all pairs (OldPass, no sort)")}: {ab[k].Count} steps, middle {ab[k][ab[k].Count / 2]:0.000} ms, the longest {ab[k][ab[k].Count - 1]:0.00} ms, over 1 ms {ab[k].Count(x => x > 1.0)}, memory asked {(double)bytes[k] / ab[k].Count:0} bytes a step"); }
                if (all.Count > 0) { var o = all.OrderBy(x => x.ms).ToList(); var mid = o[o.Count / 2]; Debug.Log($"LOOPC TWO STEP {all.Count} steps of {counts} counts, up to {big} pieces: middle {mid.ms:0.000} ms ({mid.cyc / 1e6:0.00} M cycles), 1 in 1000 over {o[(int)(o.Count * 0.999f)].ms:0.00} ms; over 1 ms: {all.Count(x => x.ms > 1.0)}, over 2.5 ms: {all.Count(x => x.ms > 2.5)}"); foreach (var x in o.AsEnumerable().Reverse().Take(15)) Debug.Log($"LOOPC TWO SLOW {x.ms:0.00} ms, {x.cyc / 1e6:0.00} M cycles ({x.cyc / 1e6 / x.ms:0.00} M a ms; the middle step {mid.cyc / 1e6 / mid.ms:0.00}): {x.what}"); }
            }
            Debug.Log($"LOOPC TWO {wrong} fires counted too long at some time; {jumps} jumps of the count, {byMove} by the wood's move");
            Done();
        }
    }
}
