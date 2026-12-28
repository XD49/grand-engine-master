using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // FIRE-WORDS-1 (Lead 12-26): small fires. The night walk had a stick fire counted 60% too long, and FireStatusGate burns only big logs.
    // Eight small fires at once, fed with 1, 2 or 4 sticks, or a thin log and two sticks. Four are fresh (two crossed sticks, fed after 20 s), four
    // are old as the walk's was (four sticks burnt until no flame is left, then fed on the embers; the Checker 12-26). Three rounds, in the open:
    // 1 m/s, 6 m/s, and 6 m/s with the snowfall weather's snow (the count's copy has no falling snow and no snow round it).
    // The count (no cap) against the seen flame-out; and the most it was too long in any later second. Then the same wood burnt again (Again),
    // with one difference between the copy and the real fire put back at a time. Every second of every fire goes to a
    // file (env FS_TRACE): pieces, mass, what flames, and the count's own inputs and answer. Game speed 1, as he plays.
    // The wood of a fire is what LIES there now, not the pieces laid: more than three loose sticks in a burning fire are joined into new pieces
    // (LoopWood.JoinBundles), and the old ones, out of the fire's list, stay "in flames" for ever (run 1, 12-26: 21 of 24 fires without a measure).
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireStickGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void FireStickGate() { GE.Survival.FireScene.WoodFireRig.RoofOn = GE.Survival.FireScene.WoodFireRig.FireWordsOn = true; GateGo(StickSwitched(FireStickRun()), PlaygroundTools.ScenePath, () => { GateInput.StopToTurn = true; PlaygroundTools.MakeScene(); }); } // TRUNK-MERGE-1: this gate measures ROOF-1 and the fire words, so it turns both switches on for its run
        static IEnumerator StickSwitched(IEnumerator run) { try { while (run.MoveNext()) yield return run.Current; } finally { GE.Survival.FireScene.WoodFireRig.RoofOn = GE.Survival.FireScene.WoodFireRig.FireWordsOn = false; } }

        sealed class Small
        {
            public string Name; public int Sticks, Logs; public Vector3 At; public readonly List<WoodPiece> Wood = new List<WoodPiece>(), Fed = new List<WoodPiece>();
            public bool Old; public float NoFlameAt = -1f; public readonly List<(float at, float said, float kw)> Each = new List<(float, float, float)>(); public float FedAt = -1f, HotAt = -1f, SaidAt = -1f, Said, Raw, LastFlame = -1f, OutAt = -1f; public Again Why, Why2; public int LeftOut, Joins; public float JoinedAt = -1f, JoinSayAt; public Dictionary<int, WoodPiece> Was = new Dictionary<int, WoodPiece>(); public int LostTold;
        }

        // the same wood burnt again from the moment of the count, with what the copy leaves out put back
        sealed class Again
        {
            sealed class Seen : IWoodSnow
            {
                public IWoodSnow Of; public List<(Vector2 xz, float y)> S; public bool High, Lee;
                public float SurfaceAt(Vector2 p) { if (!High || S == null || S.Count == 0) return -1e6f; float b = 1e9f, y = -1e6f; foreach (var s in S) { float d = (s.xz - p).sqrMagnitude; if (d < b) { b = d; y = s.y; } } return y; }
                public float Melt(Vector2 p, float r, float m) => 0f; public float ShelterAt(Vector2 p) => Lee ? Of.ShelterAt(p) : 0f;
            }
            struct Row { public float T, Wind, Fall; public Vector2 To; public Dictionary<int, (Vector3 a, Vector3 b)> At; public List<(Vector2, float)> Snow; public string Who; public HashSet<int> Gone; public List<WoodPiece> New; public bool Own; }
            readonly WoodFireRig rig; readonly float t0, wind; readonly List<Row> rows = new List<Row>(); readonly List<WoodFire> f = new List<WoodFire>(); readonly HashSet<int> ids, others; readonly float fall0; HashSet<int> last; readonly LoopWood lw; public int Joins; readonly Vector3 at;
            // before the mends, fall, snow round it, own shelter, wind as it blew, moved, joined. Each 'only +' is on top of the count as it is now: the snow that fell at its start, and this fire's own flames (the Checker 12-26)
            static readonly (string n, bool before, bool fall, bool high, bool lee, bool blew, bool moved, bool joined)[] ways = { ("as the count does it now", false, false, false, false, false, false, false), ("as it did before the mends (no falling snow, a neighbour's flames too)", true, false, false, false, false, false, false), ("only + the falling snow as it fell", false, true, false, false, false, false, false), ("only + the snow round it, at its real height", false, false, true, false, false, false, false),
                ("only + each piece's own shelter", false, false, false, true, false, false, false), ("only + the wind as it blew", false, false, false, false, true, false, false), ("only + the wood moved as it moved", false, false, false, false, false, true, false), ("the snow round it AND the wood moved (it sinks into the snow)", false, false, true, false, false, true, false), ("only + the sticks joined as they were", false, false, false, false, false, false, true), ("all of them", false, true, true, true, true, true, true) };
            public Again(WoodFireRig rig, WoodGroup g, float wind)
            { this.rig = rig; this.wind = wind; at = g.At; t0 = Time.time; foreach (var w in ways) { var sim = rig.LastStart(g, wind, 7200f); f.Add(sim.F); fall0 = sim.Fall; if (sim.Others != null) others = sim.Others; } others = others != null ? new HashSet<int>(others) : new HashSet<int>(); ids = new HashSet<int>(f[0].Pieces.Select(p => p.Id)); lw = rig.GetComponent<LoopWood>(); Look(); }
            public void Look()
            {
                float t = Time.time - t0; if (rows.Count > 0 && t - rows[rows.Count - 1].T < 0.15f) return;
                // a join of sticks since the last look: the new piece as it came out, and the pieces that went into it (the Checker 12-26)
                var here = rig.W.Pieces.Where(p => !p.Held && Flat(p.Mid - at).magnitude < 1.4f).ToList(); HashSet<int> gone = null; List<WoodPiece> made = null;
                if (last != null) { var fresh = here.Where(p => !last.Contains(p.Id) && lw && lw.BundleN.ContainsKey(p.Id)).ToList(); if (fresh.Count > 0) { Joins++; gone = new HashSet<int>(last); gone.ExceptWith(here.Select(p => p.Id)); made = fresh.Select(PieceCopy).ToList(); if (gone.Overlaps(others)) foreach (var p in fresh) others.Add(p.Id); foreach (var p in fresh) ids.Add(p.Id); } }
                last = new HashSet<int>(here.Select(p => p.Id)); var mine = rig.W.Pieces.Where(p => ids.Contains(p.Id)).ToList(); var snow = new List<(Vector2, float)>();
                foreach (var p in mine) foreach (var s in p.S) { var xz = new Vector2(s.At.x, s.At.z); snow.Add((xz, rig.W.Snow.SurfaceAt(xz))); }
                string Seg(WoodPiece p) => string.Concat(p.S.Select(s => s.S == SegState.Burning ? "F" : s.S == SegState.Ember ? "e" : s.S == SegState.Ash ? "." : "c"));
                rows.Add(new Row { Own = rig.W.Pieces.Any(p => !p.Held && p.AnyBurning && !others.Contains(p.Id) && Flat(p.Mid - at).magnitude < 1.4f), Gone = gone, New = made, T = t, Wind = rig.WindMs, To = rig.WindToward, Fall = rig.FallCmH, At = mine.ToDictionary(p => p.Id, p => (p.A, p.B)), Snow = snow, Who = string.Join(" ", mine.Select(p => $"#{p.Id}:{Seg(p)}")) + string.Concat(rig.W.Pieces.Where(p => !p.Held && p.AnyHot && !ids.Contains(p.Id) && Flat(p.Mid - at).magnitude < 1.4f).Select(p => $" +#{p.Id}:{Seg(p)}")) });
            }
            public string Tell(float goneS)
            {
                float real = 0f; foreach (var r in rows) { if (r.Own) real = r.T; if (r.T - real >= goneS) break; } var o = new System.Text.StringBuilder($"really out after {real:0} s, {Joins} joins of sticks since the count, {others.Count} pieces of a neighbour fire in the copy");
                for (int i = 0; i < f.Count; i++)
                {
                    var w = ways[i]; int k = 0, n = 0; float now = 0f, flame = 0f; f[i].Snow = w.high || w.lee || w.fall ? new Seen { Of = rig.W.Snow, High = w.high, Lee = w.lee } : null;
                    while (now < 7200f && now - flame < goneS)
                    {
                        while (k + 1 < rows.Count && rows[k + 1].T <= now) { k++; if (w.joined && rows[k].New != null) { var z = rows[k]; f[i].Pieces.RemoveAll(p => z.Gone.Contains(p.Id)); foreach (var p in z.New) f[i].Pieces.Add(PieceCopy(p)); } } var r = rows[k]; if (w.moved) foreach (var p in f[i].Pieces) if (r.At.TryGetValue(p.Id, out var ab)) { p.A = ab.a; p.B = ab.b; }
                        if (f[i].Snow is Seen s) s.S = r.Snow; f[i].Step(0.1f, w.blew ? r.To : rows[0].To, (w.blew ? r.Wind : rows[0].Wind) * (w.lee ? 1f : wind / Mathf.Max(0.01f, rows[0].Wind)), w.before ? 0f : w.fall ? r.Fall : f[i].Snow != null ? rows[0].Fall : fall0); n++; now = n * 0.1f; if (f[i].Pieces.Any(p => p.AnyBurning && (w.before || !others.Contains(p.Id)))) flame = now;
                    }
                    o.Append($"; {w.n} {flame:0}");
                }
                o.Append(". The real parts (F flame, e ember, . ash, c cold): "); string was = ""; int told = 0; foreach (var r in rows) if (r.Who != was && told++ < 40) { was = r.Who; o.Append($"{r.T:0.0} s {r.Who} | "); }
                return o.ToString();
            }
        }

        // a piece in short: each part F flame, e ember, . ash, c cold; its heat; what is left of its wood; the snow over it; buried; quenched; wet
        static string PieceSay(WoodPiece p) => $"#{p.Id} {p.Kind} [{string.Join(" ", p.S.Select(s => $"{(s.S == SegState.Burning ? "F" : s.S == SegState.Ember ? "e" : s.S == SegState.Ash ? "." : "c")} heat {s.Heat:0.00} left {(s.Kg0 > 0f ? s.Kg / s.Kg0 : 0f):0.00} from others {s.QOther:0.00} cover {s.Cover:0.00}{(s.Buried ? " BURIED" : "")} quench {s.Quench:0.00} wet {s.Wet:0.00}"))}]";
        static WoodPiece PieceCopy(WoodPiece p) => new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id };
        // the Lead 12-26: every join of loose sticks in a burning fire (pieces before and after, then the flames for 5 s), and every piece whose last flame went out between two frames, with why
        static void Watch(Small f, LoopWood lw, string who, WoodGroup g)
        {
            float now = Time.time; var joined = f.Wood.Where(p => !f.Was.ContainsKey(p.Id) && lw && lw.BundleN.ContainsKey(p.Id)).ToList();
            if (f.Was.Count > 0 && joined.Count > 0)
            {
                f.Joins++; f.JoinedAt = now; f.JoinSayAt = now; var gone = f.Was.Values.Where(q => f.Wood.All(p => p.Id != q.Id)).ToList();
                Debug.Log($"LOOPC FIRE-STICK JOIN {who}, {(f.FedAt < 0f ? "before the feeding" : $"{now - f.FedAt:0.0} s after the feeding")}: {gone.Count} pieces became {joined.Count}; flaming pieces {f.Was.Values.Count(p => p.AnyBurning)} before, {f.Wood.Count(p => p.AnyBurning)} after. BEFORE: {string.Join(" ", gone.Select(PieceSay))} AFTER: {string.Join(" ", joined.Select(PieceSay))}");
            }
            else foreach (var p in f.Wood) if (f.FedAt > 0f && f.LostTold < 12 && !p.AnyBurning && f.Was.TryGetValue(p.Id, out var q) && q.AnyBurning)
            { f.LostTold++; Debug.Log($"LOOPC FIRE-STICK LOST {who}, {now - f.FedAt:0.0} s after the feeding: a piece's last flame went out. BEFORE: {PieceSay(q)} NOW: {PieceSay(p)}"); }
            if (f.JoinedAt >= 0f && now - f.JoinedAt <= 5.05f && now >= f.JoinSayAt) { f.JoinSayAt = now + 1f; Debug.Log($"LOOPC FIRE-STICK JOIN+{now - f.JoinedAt:0.0} s {who}: {f.Wood.Count(p => p.AnyBurning)} pieces, {f.Wood.Sum(p => p.S.Count(s => s.S == SegState.Burning))} parts in flames, {(g != null ? g.Kw : 0f):0.00} kW"); }
            f.Was.Clear(); foreach (var p in f.Wood) f.Was[p.Id] = PieceCopy(p);
        }

        static IEnumerator FireStickRun()
        {
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) == null || !pw.Started || pw.Relaid < 3
                || (host = Object.FindAnyObjectByType<PlaygroundHost>()) == null || !host.Ready) && Time.time - t < 120f) yield return null;
            if (pw == null || !pw.Started || host == null) { Check(false, "the playground with the world's rigs did not come up"); Done(); yield break; }
            var rig = W; var ls = L.settings; var pl = O.Valley.Player.transform; var g = O.Valley.Ground; var sn = O.Snow; var S = rig.Last; var lw = rig.GetComponent<LoopWood>(); Check(lw, "the sticks' joining (LoopWood) is on this fire rig"); Time.captureFramerate = 30;
            yield return Seconds(2f); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var wsT = System.Type.GetType("GE.Survival.Camp.WindShelter, GE.Survival.Camp"); var campSet = UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Survival/Camp/Settings/CampSettings.asset");
            if (wsT == null || !campSet) { Check(false, "the camp's wind rule (Camp/WindShelter) or its settings were not found"); Done(); yield break; }
            var ws = rig.GetComponent(wsT) ?? rig.gameObject.AddComponent(wsT); wsT.GetField("settings").SetValue(ws, campSet);
            // the camp also makes wood last longer (CampRig sets it in the game; the Playground has no camp and burns it x1): the game's own number, so a stick here lasts as long as his
            float lasts0 = rig.Fire.fuelLastsMul; rig.Fire.fuelLastsMul = (float)campSet.GetType().GetField("fuelLastsMul").GetValue(campSet); Debug.Log($"LOOPC FIRE-STICK settings: wood lasts x{rig.Fire.fuelLastsMul:0.0} (the Playground's own: x{lasts0:0.0}), burn speed x{rig.Fire.burnSpeed:0.0}, wind eats x(1 + {(ws as MonoBehaviour ? rig.Fire.windEatPerMs : 0f):0.00} per m/s) so far"); Check(rig.W.Set.fuelLastsMul > 1.5f, $"wood lasts as in the game, x{rig.W.Set.fuelLastsMul:0.0}");
            float snowCmH = sn.Settings.weather.Get(GE.Survival.Snow.WeatherKind.Snowfall).fallCmPerHour;
            void HoldWind(float ms, bool snow)
            {
                var ns = rig.GetComponent<GE.Survival.FireScene.NightScene>(); var kind = GE.Survival.Snow.WeatherKind.Calm;
                if (ns && (ns.settings.mild.kind == kind || ns.settings.duskKind == kind || ns.settings.nightKind == kind)) kind = GE.Survival.Snow.WeatherKind.Clear; float cmH = snow ? snowCmH : 0f;
                sn.SetWeatherNow(kind); sn.Weather.WindAdd = ms - sn.Settings.weather.Get(kind).windMs; sn.Settings.weather.Get(kind).fallCmPerHour = cmH; rig.LastWindReset(); // in the preset, in memory (put back at the end): NightScene drops FallSet every frame for a weather it does not drive
            }
            var keepFall = new[] { GE.Survival.Snow.WeatherKind.Calm, GE.Survival.Snow.WeatherKind.Clear }.Select(k => (k, sn.Settings.weather.Get(k).fallCmPerHour)).ToArray();
            List<WoodPiece> Lies(Vector3 at) => rig.W.Pieces.Where(p => !p.Held && !p.Carried && Flat(p.Mid - at).magnitude < 1.4f).ToList();
            string trace = System.Environment.GetEnvironmentVariable("FS_TRACE"); if (string.IsNullOrEmpty(trace)) trace = "Temp/firestick_trace.txt"; File.WriteAllText(trace, "wind fire | s since fed | pieces near, hot, flaming segments | kg near, kg hot | kW | group: pieces, radius | snow over the wood (most), falling cm/h, parts under a roof | count: pieces, wind, says it ends at (s since fed, no share)\n");
            var cases = new (string n, int sticks, int logs)[] { ("1 stick", 1, 0), ("2 sticks", 2, 0), ("4 sticks", 4, 0), ("a log and 2 sticks", 2, 1) }; var c0 = pl.position; int longs = 0, lateLongs = 0, all = 0;
            // sticks are joined only where the wood rules are on (LoopRig.buildPlayRules): this Playground, not Survival_Loop, the world he plays and the walk's. Three rounds without, a fourth with
            var rounds = new (float wind, bool snow, bool join)[] { (1f, false, false), (6f, false, false), (6f, true, false), (1f, false, true) }; bool keepJoin = lw && lw.settings.stickBundles;
            for (int round = 0; round < rounds.Length; round++)
            {
                var (wind, snow, join) = rounds[round]; if (lw) lw.settings.stickBundles = join; HoldWind(wind, snow); yield return Seconds(2f); string where = $"wind {wind:0}{(snow ? " and snow" : "")}{(join ? ", sticks joined" : "")}"; Debug.Log($"LOOPC FIRE-STICK round {round + 1}: wind {rig.WindMs:0.0} m/s, snow {rig.FallCmH:0.0} cm/h"); Check(!snow || rig.FallCmH > 0.5f, $"round {round + 1}: the snow asked for falls ({rig.FallCmH:0.0} cm/h)"); var up = new Vector3(-sn.WindToward.x, 0f, -sn.WindToward.y).normalized; var across = Vector3.Cross(Vector3.up, up); var fires = new List<Small>();
                WoodPiece Lay(string kind, float cm, float len, Vector3 at, Vector3 dir) { var p = rig.W.MakeOf(kind, cm, len, rig.startWet, at - dir * (len * 0.5f), at + dir * (len * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); return p; }
                for (int i = 0; i < 8; i++)
                {   // two rows of four, 3 m apart, each round on ground nothing has burnt on
                    var c = cases[i % 4]; var at = c0 + across * ((i % 4 - 1.5f) * 3f) + up * ((i < 4 ? 3f : 6f) * (round == 0 || round == 3 ? 1f : -1f) - (round == 2 ? 6f : round == 3 ? -6f : 0f)); at.y = g.SurfaceHeight(at.x, at.z); var f = new Small { Name = $"{c.n} {(i < 4 ? "on a fresh fire" : "on an old fire")}", Old = i >= 4, Sticks = c.sticks, Logs = c.logs, At = at }; int there = Lies(at).Count; if (there > 0) Debug.Log($"LOOPC FIRE-STICK {where}, {f.Name}: {there} pieces lay there already");
                    f.Wood.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * 0.05f, up)); f.Wood.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * 0.09f, across)); if (f.Old) { f.Wood.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * 0.13f, (up + across).normalized)); f.Wood.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * 0.17f, (up - across).normalized)); }
                    foreach (var p in f.Wood) rig.W.Light(p, at, false); fires.Add(f);
                }
                yield return Seconds(20f);
                void Feed(Small f)
                {
                    f.FedAt = Time.time; float h = 0.14f; for (int k = 0; k < f.Logs; k++) { f.Fed.Add(Lay(WoodFire.KindOf(10f), 10f, ls.logLenM, f.At + Vector3.up * h, (up + across * 0.3f).normalized)); h += 0.1f; }
                    for (int k = 0; k < f.Sticks; k++) f.Fed.Add(Lay("stick", ls.stickCm, ls.stickLenM, f.At + Vector3.up * (h + 0.03f * k) + across * ((k % 3 - 1) * 0.06f), Quaternion.AngleAxis(35f + 65f * k, Vector3.up) * up));
                    var q = Of(f); Debug.Log($"LOOPC FIRE-STICK {where}, {f.Name}: fed on {(q != null ? q.Kw : 0f):0.0} kW, {f.Wood.Count(p => p.AnyBurning)} pieces in flames, {f.Wood.Count} pieces before the feeding"); f.Wood.Clear(); f.Wood.AddRange(Lies(f.At));
                }
                WoodGroup Of(Small f) { WoodGroup b = null; foreach (var q in rig.W.Groups) if (!q.Held && Flat(q.At - f.At).magnitude < 1.4f && (b == null || q.Kw > b.Kw)) b = q; return b; }
                float start = Time.time, next = 0f; var sb = new System.Text.StringBuilder(); System.Action look = () => { foreach (var f in fires) { f.Why?.Look(); f.Why2?.Look(); } }; Application.onBeforeRender += look.Invoke;
                while (Time.time - start < 4500f && fires.Any(f => f.OutAt < 0f))
                {
                    Warm(); foreach (var f in fires) { if (f.OutAt >= 0f) continue; f.Wood.Clear(); f.Wood.AddRange(Lies(f.At)); Watch(f, lw, $"{where}, {f.Name}", Of(f)); if (f.FedAt < 0f) { bool any = f.Wood.Any(p => p.AnyBurning); if (any) f.NoFlameAt = -1f; else if (f.NoFlameAt < 0f) f.NoFlameAt = Time.time; if (!f.Old || !any && Time.time - f.NoFlameAt >= 2f) Feed(f); else continue; } if (f.Wood.Any(p => p.AnyBurning)) f.LastFlame = Time.time; if (Time.time - f.LastFlame >= S.flameGoneS && Time.time - f.FedAt >= S.emberWaitS) { f.OutAt = Mathf.Max(f.LastFlame, f.FedAt); } }
                    if (Time.time >= next)
                    {
                        next = Time.time + 1f;
                        foreach (var f in fires)
                        {
                            if (f.OutAt >= 0f || f.FedAt < 0f) continue; var gr = Of(f); float s = Time.time - f.FedAt; var sim = gr != null ? rig.LastWhole(gr, rig.LastWindAt(gr), 7200f) : null; int n0 = 0; if (gr != null) n0 = rig.LastStart(gr, 0f, 1f).F.Pieces.Count;
                            if (f.HotAt < 0f && f.Wood.All(p => p.AnyHot || p.AllAsh)) f.HotAt = Time.time;
                            // the count is read once the fed wood is hot and has had 5 s, or 60 s after the feeding if some of it never caught
                            if (f.SaidAt < 0f && sim != null && (f.HotAt > 0f && Time.time - f.HotAt >= 5f || s >= 60f)) { f.SaidAt = Time.time; f.Said = sim.SureT; f.Raw = sim.T; f.LeftOut = f.Wood.Count(p => !p.AnyHot && !p.AllAsh); f.Why = new Again(rig, gr, rig.LastWindAt(gr)); }
                            if (sim != null && f.SaidAt > 0f && f.Wood.Any(p => p.AnyBurning)) { f.Each.Add((Time.time, sim.SureT, gr.Kw)); if (f.Why2 == null && Time.time - f.SaidAt >= 60f) f.Why2 = new Again(rig, gr, rig.LastWindAt(gr)); }
                            float Kg(IEnumerable<WoodPiece> ps) => ps.Sum(p => p.S.Sum(x => x.Kg)); float cover = 0f; foreach (var p in f.Wood) foreach (var x in p.S) if (x.S != SegState.Ash) cover = Mathf.Max(cover, x.Cover);
                            sb.Append($"{where} {f.Name} | {s:0} | {f.Wood.Count(p => !p.AllAsh)} {f.Wood.Count(p => p.AnyHot)} {f.Wood.Sum(p => p.S.Count(x => x.S == SegState.Burning))} | {Kg(f.Wood):0.000} {Kg(f.Wood.Where(p => p.AnyHot)):0.000} | {(gr != null ? gr.Kw : 0f):0.00} | {(gr != null ? gr.Pieces : 0)} {(gr != null ? gr.Radius : 0f):0.00} | {cover:0.00} {rig.FallCmH:0.0} {f.Wood.Sum(p => p.S.Count(x => x.Roofed))} | {n0} {(gr != null ? rig.LastWindAt(gr) : 0f):0.0} {(sim != null ? s + sim.T : 0f):0}\n");
                        }
                        File.AppendAllText(trace, sb.ToString()); sb.Clear();
                    }
                    yield return null;
                }
                Application.onBeforeRender -= look.Invoke;
                foreach (var f in fires)
                {
                    all++; if (!join) Check(f.Joins == 0, $"{where}, {f.Name}: no sticks joined, as in the world he plays ({f.Joins} joins)"); else if (f.Old && f.Sticks == 4) Check(f.Joins > 0, $"{where}, {f.Name}: the case that must join its sticks did ({f.Joins} joins)");
                    if (f.OutAt > 0f && f.LastFlame < f.FedAt) 
                    {   // it never flamed again: a count that promised flames is the worst kind of too long
                        bool lied = f.SaidAt > 0f && f.Said > 5f; if (lied) longs++; Check(!lied, $"{where}, {f.Name}: the fed wood never flamed; {(f.SaidAt > 0f ? $"{f.SaidAt - f.FedAt:0} s after the feeding the count said {f.Said:0} s (limit 5)" : "it was not counted")}"); if (f.Why != null) Debug.Log($"LOOPC FIRE-STICK WHY of {where}, {f.Name}, never flamed: {f.Why.Tell(S.flameGoneS)}"); continue;
                    }
                     if (f.SaidAt < 0f || f.OutAt < 0f) { Check(false, $"{where}, {f.Name}: no measure (counted: {f.SaidAt > 0f}, out: {f.OutAt > 0f}; the last flame {f.LastFlame - f.FedAt:0} s after the feeding)"); continue; }
                    float real = f.OutAt - f.SaidAt, off = Mathf.Abs(f.Said - real) / Mathf.Max(1f, real); bool lng = f.Said > real; if (lng && off > 0.10f) longs++;
                    Check(off <= (lng ? 0.10f : 0.35f), $"{where}, {f.Name}: {f.SaidAt - f.FedAt:0} s after the feeding ({f.LeftOut} pieces still cold) the count said {f.Said:0} s ({f.Raw:0} x {S.sureShare:0.00}); the last flame came {real:0} s later: {off * 100f:0}% too {(lng ? "LONG (limit 10%)" : "short (limit 35%)")}");
                    if (f.Each.Count > 0) { var w = f.Each.OrderByDescending(e => e.at + e.said).First(); Debug.Log($"LOOPC FIRE-STICK LATER of {where}, {f.Name}: the worst later count came {w.at - f.SaidAt:0} s after the first, at {w.kw:0.0} kW: said {w.said:0} s, real {f.OutAt - w.at:0} s");
                        // every later count is judged too (the Checker 12-26): the words go by each of them. Red: over 10% and over 10 s too long (10 s: a stand-in, near the end a share of nothing is nothing)
                        int bad = f.Each.Count(e => e.said > (f.OutAt - e.at) * 1.10f && e.said > f.OutAt - e.at + 10f); if (bad > 0) lateLongs++; Check(bad == 0, $"{where}, {f.Name}: {bad} of {f.Each.Count} later counts over 10% and over 10 s too long"); }
                    Debug.Log($"LOOPC FIRE-STICK WHY of {where}, {f.Name}, from the first count: {f.Why.Tell(S.flameGoneS)}"); if (f.Why2 != null) Debug.Log($"LOOPC FIRE-STICK WHY of {where}, {f.Name}, from 60 s later: {f.Why2.Tell(S.flameGoneS)}");
                }
            }
            if (lw) lw.settings.stickBundles = keepJoin;
            foreach (var (k, fall) in keepFall) sn.Settings.weather.Get(k).fallCmPerHour = fall;
            Debug.Log($"LOOPC FIRE-STICK {all} small fires, {longs} counted over 10% too long at the first count, {lateLongs} at a later one");
            Done();
        }
    }
}
