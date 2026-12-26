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
    // Eight small fires at once: two crossed sticks lit by the gate, then fed with 1, 2 or 4 sticks, or a thin log and two sticks; each twice.
    // The count (no cap) against the seen flame-out, in a light wind and in the night's wind, in the open. Every second of every fire goes to a
    // file (env FS_TRACE): pieces, mass, what flames, and the count's own inputs and answer. Game speed 1, as he plays.
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FireStickGate -logFile <log>   (WINDOWED)
    public static partial class LoopTools
    {
        public static void FireStickGate() => GateGo(FireStickRun(), PlaygroundTools.ScenePath, () => { GateInput.StopToTurn = true; PlaygroundTools.MakeScene(); });

        sealed class Small
        {
            public string Name; public int Sticks, Logs; public Vector3 At; public readonly List<WoodPiece> Wood = new List<WoodPiece>(), Fed = new List<WoodPiece>();
            public float FedAt = -1f, HotAt = -1f, SaidAt = -1f, Said, Raw, LastFlame = -1f, OutAt = -1f; public Why6 Why; public int LeftOut;
        }

        static IEnumerator FireStickRun()
        {
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null;
            while ((W == null || !W.Ready || K == null || I == null || I.Inv == null || L == null || (pw = Object.FindAnyObjectByType<PlaygroundWorld>()) == null || !pw.Started || pw.Relaid < 3
                || (host = Object.FindAnyObjectByType<PlaygroundHost>()) == null || !host.Ready) && Time.time - t < 120f) yield return null;
            if (pw == null || !pw.Started || host == null) { Check(false, "the playground with the world's rigs did not come up"); Done(); yield break; }
            var rig = W; var ls = L.settings; var pl = O.Valley.Player.transform; var g = O.Valley.Ground; var sn = O.Snow; var S = rig.Last; Time.captureFramerate = 30;
            yield return Seconds(2f); GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var wsT = System.Type.GetType("GE.Survival.Camp.WindShelter, GE.Survival.Camp"); var campSet = UnityEditor.AssetDatabase.LoadAssetAtPath<ScriptableObject>("Assets/_Survival/Camp/Settings/CampSettings.asset");
            if (wsT == null || !campSet) { Check(false, "the camp's wind rule (Camp/WindShelter) or its settings were not found"); Done(); yield break; }
            var ws = rig.GetComponent(wsT) ?? rig.gameObject.AddComponent(wsT); wsT.GetField("settings").SetValue(ws, campSet);
            void HoldWind(float ms)
            {
                var ns = rig.GetComponent<GE.Survival.FireScene.NightScene>(); var kind = GE.Survival.Snow.WeatherKind.Calm;
                if (ns && (ns.settings.mild.kind == kind || ns.settings.duskKind == kind || ns.settings.nightKind == kind)) kind = GE.Survival.Snow.WeatherKind.Clear;
                sn.SetWeatherNow(kind); sn.Weather.WindAdd = ms - sn.Settings.weather.Get(kind).windMs; sn.Weather.FallSet = 0f; rig.LastWindReset();
            }
            string trace = System.Environment.GetEnvironmentVariable("FS_TRACE"); if (string.IsNullOrEmpty(trace)) trace = "Temp/firestick_trace.txt"; File.WriteAllText(trace, "wind fire | s since fed | pieces near, hot, flaming segments | kg near, kg hot | kW | group: pieces, radius | snow over the wood (most) | count: pieces, wind, says it ends at (s since fed, no share)\n");
            var cases = new (string n, int sticks, int logs)[] { ("1 stick", 1, 0), ("2 sticks", 2, 0), ("4 sticks", 4, 0), ("a log and 2 sticks", 2, 1) }; var c0 = pl.position; int longs = 0, all = 0;
            foreach (float wind in new[] { 1f, 6f })
            {
                HoldWind(wind); yield return Seconds(2f); var up = new Vector3(-sn.WindToward.x, 0f, -sn.WindToward.y).normalized; var across = Vector3.Cross(Vector3.up, up); var fires = new List<Small>();
                WoodPiece Lay(string kind, float cm, float len, Vector3 at, Vector3 dir) { var p = rig.W.MakeOf(kind, cm, len, rig.startWet, at - dir * (len * 0.5f), at + dir * (len * 0.5f)); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); return p; }
                for (int i = 0; i < 8; i++)
                {   // two rows of four, 3 m apart, on his far side for the second wind so nothing burnt lies there
                    var c = cases[i % 4]; var at = c0 + across * ((i % 4 - 1.5f) * 3f) + up * ((i < 4 ? 3f : 6f) * (wind < 3f ? 1f : -1f)); at.y = g.SurfaceHeight(at.x, at.z); var f = new Small { Name = $"{c.n} ({(i < 4 ? "a" : "b")})", Sticks = c.sticks, Logs = c.logs, At = at };
                    f.Wood.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * 0.05f, up)); f.Wood.Add(Lay("stick", ls.stickCm, ls.stickLenM, at + Vector3.up * 0.09f, across)); foreach (var p in f.Wood) rig.W.Light(p, at, false); fires.Add(f);
                }
                yield return Seconds(20f);
                foreach (var f in fires)
                {
                    f.FedAt = Time.time; float h = 0.14f; for (int k = 0; k < f.Logs; k++) { f.Fed.Add(Lay(WoodFire.KindOf(10f), 10f, ls.logLenM, f.At + Vector3.up * h, (up + across * 0.3f).normalized)); h += 0.1f; }
                    for (int k = 0; k < f.Sticks; k++) f.Fed.Add(Lay("stick", ls.stickCm, ls.stickLenM, f.At + Vector3.up * (h + 0.03f * k) + across * ((k % 3 - 1) * 0.06f), Quaternion.AngleAxis(35f + 65f * k, Vector3.up) * up)); f.Wood.AddRange(f.Fed);
                }
                WoodGroup Of(Small f) { WoodGroup b = null; foreach (var q in rig.W.Groups) if (!q.Held && Flat(q.At - f.At).magnitude < 1.4f && (b == null || q.Kw > b.Kw)) b = q; return b; }
                float start = Time.time, next = 0f; var sb = new System.Text.StringBuilder(); System.Action look = () => { foreach (var f in fires) f.Why?.Look(); }; Application.onBeforeRender += look.Invoke;
                while (Time.time - start < 1500f && fires.Any(f => f.OutAt < 0f))
                {
                    Warm(); foreach (var f in fires) { if (f.OutAt >= 0f) continue; if (f.Wood.Any(p => p.AnyBurning)) f.LastFlame = Time.time; if (Time.time - f.LastFlame >= S.flameGoneS && Time.time - f.FedAt >= S.emberWaitS) { f.OutAt = f.LastFlame; } }
                    if (Time.time >= next)
                    {
                        next = Time.time + 1f;
                        foreach (var f in fires)
                        {
                            if (f.OutAt >= 0f) continue; var gr = Of(f); float s = Time.time - f.FedAt; var sim = gr != null ? rig.LastWhole(gr, rig.LastWindAt(gr), 7200f) : null; int n0 = 0; if (gr != null) n0 = rig.LastStart(gr, 0f, 1f).F.Pieces.Count;
                            if (f.HotAt < 0f && f.Fed.All(p => p.AnyHot)) f.HotAt = Time.time;
                            // the count is read once the fed wood is hot and has had 5 s, or 60 s after the feeding if some of it never caught
                            if (f.SaidAt < 0f && sim != null && (f.HotAt > 0f && Time.time - f.HotAt >= 5f || s >= 60f)) { f.SaidAt = Time.time; f.Said = sim.SureT; f.Raw = sim.T; f.LeftOut = f.Fed.Count(p => !p.AnyHot); f.Why = new Why6(rig, sn, gr, rig.LastWindAt(gr)); }
                            float Kg(IEnumerable<WoodPiece> ps) => ps.Sum(p => p.S.Sum(x => x.Kg)); float cover = 0f; foreach (var p in f.Wood) foreach (var x in p.S) if (x.S != SegState.Ash) cover = Mathf.Max(cover, x.Cover);
                            sb.Append($"{wind:0} {f.Name} | {s:0} | {f.Wood.Count(p => !p.AllAsh)} {f.Wood.Count(p => p.AnyHot)} {f.Wood.Sum(p => p.S.Count(x => x.S == SegState.Burning))} | {Kg(f.Wood):0.000} {Kg(f.Wood.Where(p => p.AnyHot)):0.000} | {(gr != null ? gr.Kw : 0f):0.00} | {(gr != null ? gr.Pieces : 0)} {(gr != null ? gr.Radius : 0f):0.00} | {cover:0.00} | {n0} {(gr != null ? rig.LastWindAt(gr) : 0f):0.0} {(sim != null ? s + sim.T : 0f):0}\n");
                        }
                        File.AppendAllText(trace, sb.ToString()); sb.Clear();
                    }
                    yield return null;
                }
                Application.onBeforeRender -= look.Invoke;
                foreach (var f in fires)
                {
                    all++; if (f.SaidAt < 0f || f.OutAt < 0f) { Check(false, $"wind {wind:0}, {f.Name}: no measure (counted: {f.SaidAt > 0f}, out: {f.OutAt > 0f}; the last flame {f.LastFlame - f.FedAt:0} s after the feeding)"); continue; }
                    float real = f.OutAt - f.SaidAt, off = Mathf.Abs(f.Said - real) / Mathf.Max(1f, real); bool lng = f.Said > real; if (lng && off > 0.10f) longs++;
                    Check(off <= (lng ? 0.10f : 0.35f), $"wind {wind:0}, {f.Name}: {f.SaidAt - f.FedAt:0} s after the feeding ({f.LeftOut} of {f.Fed.Count} fed pieces still cold) the count said {f.Said:0} s ({f.Raw:0} x {S.sureShare:0.00}); the last flame came {real:0} s later: {off * 100f:0}% too {(lng ? "LONG (limit 10%)" : "short (limit 35%)")}");
                    Debug.Log($"LOOPC FIRE-STICK WHY of wind {wind:0}, {f.Name}:"); f.Why.Tell(S.flameGoneS);
                }
            }
            Debug.Log($"LOOPC FIRE-STICK {all} small fires, {longs} counted over 10% too long");
            Done();
        }
    }
}
