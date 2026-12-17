using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // Burn-time table (Lead 12-17), numbers only: no warmth store, no change to the fire or the warmth. Batch:
    // Unity -batchmode -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.BurnTimes  -> reports/loop/burn-times.md
    public static partial class LoopTools
    {
        public static void BurnTimes()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            Make(); EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(BurnRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static IEnumerator BurnRun()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || O == null || O.Clock == null) && Time.time - t < 60f) yield return null;
            if (W == null || !W.Ready) { fails.Add("the fire rig never got ready"); Done(); yield break; }
            yield return BurnTable();
            Done();
        }

        // The LoopC fire's own model (WoodFire with the scene's own WoodFireSettings) run off the clock, 0.1 s steps as the rig steps it,
        // with the scene's wind and snowfall by day (the area's warmest moment) and by night (its coldest). The pile sits on the live snow
        // at the camp (its shelter, its surface); its melt is kept in the test, not written to the scene. Each load is lit by the same
        // starter (6 dry sticks, a flame at one end), the load laid over it. Times from the flame; embers = no flame left anywhere;
        // cold ash = nothing hot (the loop's run-over). Revival: the same run again to that moment, one dry stick laid across, 120 s.
        sealed class TestSnow : IWoodSnow
        {
            readonly IWoodSnow live; readonly Vector2 c; float depth, r;
            public TestSnow(IWoodSnow l, Vector2 centre) { live = l; c = centre; }
            public float SurfaceAt(Vector2 xz) => (live != null ? live.SurfaceAt(xz) : 0f) - (Vector2.Distance(xz, c) < r ? depth : 0f);
            public float Melt(Vector2 xz, float radius, float m) { r = Mathf.Max(r, radius); float d = Mathf.Min(m, 1.5f - depth); depth += Mathf.Max(0f, d); return Mathf.PI * radius * radius * Mathf.Max(0f, d); }
            public float ShelterAt(Vector2 xz) => live != null ? live.ShelterAt(xz) : 0f;
        }
        struct BurnOut { public float PeakKw, PeakAtS, EmbersS, AshS; public bool Capped; }
        static WoodFire Pile(WoodFireSettings set, IWoodSnow liveSnow, Vector3 at, string load, int n, out WoodPiece starter, float wet0)
        {
            var w = new WoodFire(set) { Snow = new TestSnow(liveSnow, new Vector2(at.x, at.z)) };
            float y0 = w.Snow.SurfaceAt(new Vector2(at.x, at.z)); starter = null;
            for (int i = 0; i < 6; i++) // the starter: 6 dry sticks, crossed
            {
                var d = Quaternion.Euler(0f, i * 60f, 0f) * Vector3.forward; var mid = new Vector3(at.x, y0 + 0.02f + 0.02f * (i % 2), at.z);
                var p = w.MakeOf("stick", 2f, 0.7f, wet0 * 0.5f, mid - d * 0.35f, mid + d * 0.35f); w.Pieces.Add(p); if (i == 0) starter = p;
            }
            Spec(load, wet0, out float cm, out float len, out float wet, out string kind);
            for (int i = 0; i < n; i++)
            {
                int layer = i / 4; var d = Quaternion.Euler(0f, (layer % 2 == 0 ? 0f : 90f) + (i % 4) * 22f, 0f) * Vector3.forward; var off = Quaternion.Euler(0f, i * 137.5f, 0f) * Vector3.forward * (0.05f + 0.03f * (i % 4));
                var mid = new Vector3(at.x, y0 + 0.06f + layer * cm * 0.009f + cm * 0.005f, at.z) + off;
                var p = w.MakeOf(kind, cm, len, wet, mid - d * len * 0.5f, mid + d * len * 0.5f); w.Pieces.Add(p);
            }
            return w;
        }
        // WOOD-4 (12-12 list): the pieces as the loop makes them. stick = ground scatter's 2 cm x 0.7 m; round = a 1 m cut off the
        // big tree's stem (25 cm, ~25 kg); split log = a sixth of that round (the axe's split), 1 m; kindling lights (the starter)
        public const float RoundCm = 25f, RoundLenM = 1f;
        // TIER-0 (Lead 12-17): one whole thin tree as the axe's fall leaves it (fallenButtCm -> fallenTopCm, fallenH: one top pole of
        // that taper, its equal-weight thickness), lying across the starter fire, middle on the flame
        public static float ThinCm = 10f, ThinLenM = 4f;
        public static float SplitCm => 2f * 100f * Mathf.Sqrt(RoundCm * RoundCm / 40000f / 6f);
        static void Spec(string load, float wet0, out float cm, out float len, out float wet, out string kind)
        {
            switch (load)
            {
                case "stick": cm = 2f; len = 0.7f; wet = wet0 * 0.5f; kind = "stick"; break;
                case "split": cm = SplitCm; len = RoundLenM; wet = wet0; kind = "log"; break;
                case "thintree": cm = ThinCm; len = ThinLenM; wet = wet0; kind = "log"; break; // TIER-0: the felled thin tree, whole
                default: cm = RoundCm; len = RoundLenM; wet = wet0; kind = "round"; break;
            }
        }
        static bool Flame(WoodFire w) { foreach (var p in w.Pieces) foreach (var sg in p.S) if (sg.S == SegState.Burning) return true; return false; }
        static bool Hot(WoodFire w) { foreach (var p in w.Pieces) if (p.AnyHot) return true; return false; }
        static float Kw(WoodFire w) { float k = 0f; foreach (var g in w.Groups) if (!g.Held) k += g.Kw; return k; }
        public static string BurnTableMd = "";
        static IEnumerator BurnTable()
        {
            var rig = W; var o = O; var ns = N; var set = rig.W.Set; var snow = rig.W.Snow; var fire = ns.Camp; const float dt = WoodFireRig.StepS, capS = 6f * 3600f;
            var at = fire + Vector3.Cross(Vector3.up, ns.Upwind) * 6f; // beside the camp (the same ground and shelter), not on it
            // the weather by day (the warmest moment) and by night (the coldest), read off the scene's own clock
            var ds = o.DaySettings.clock; float warmT = 0f, best = -1f; for (float x = 0f; x < DayClock.DayS(ds); x += 10f) if (DayClock.Warmth(ds, x) > best) { best = DayClock.Warmth(ds, x); warmT = x; }
            float coldT = DayClock.CycleS(ds) - 30f; bool paused = o.Clock.Paused; float tNow = o.Clock.T;
            var wx = new (string name, float t, float wind, float fall, Vector2 toward, float air)[2];
            for (int k = 0; k < 2; k++)
            {
                o.Clock.Set(k == 0 ? warmT : coldT); o.Clock.Paused = true; for (int f = 0; f < 20; f++) yield return null;
                wx[k] = (k == 0 ? "day" : "night", k == 0 ? warmT : coldT, rig.WindMs, rig.FallCmH, rig.WindToward, o.Snow.AirC);
            }
            o.Clock.Set(tNow); o.Clock.Paused = paused;
            bool same = Mathf.Approximately(wx[0].wind, wx[1].wind) && Mathf.Approximately(wx[0].fall, wx[1].fall);
            var loads = new (string load, int n, string label)[] { ("stick", 4, "4 sticks"), ("stick", 8, "8 sticks"), ("stick", 16, "16 sticks"),
                ("split", 4, "4 split logs"), ("split", 8, "8 split logs"), ("round", 1, "1 round"), ("round", 2, "2 rounds"), ("round", 4, "4 rounds"), ("thintree", 1, "1 whole thin tree (TIER-0)"), ("none", 0, "the kindling starter alone") };
            float wet0 = rig.startWet;
            {
                var ls = L.settings; var cut = rig.GetComponent<WoodAxe>().Cut; float stemLen = WoodCut.StemLenM(cut, ls.fallenButtCm, ls.fallenTopCm, ls.fallenH);
                ThinLenM = ls.fallenH; ThinCm = WoodCut.EqCm(cut, WoodCut.FrustumKg(cut, ls.fallenButtCm, ls.fallenTopCm, ls.fallenH), ls.fallenH);
                Debug.Log($"TIER-0 burn row: a thin tree {ls.fallenButtCm:0}/{ls.fallenTopCm:0} cm x {ls.fallenH:0.0} m = one piece {ThinCm:0.0} cm eq, {WoodCut.FrustumKg(cut, ls.fallenButtCm, ls.fallenTopCm, ls.fallenH):0.0} kg (the axe's stem part {stemLen:0.00} m: {(stemLen >= 0.3f ? "it would fall as stem + top" : "it falls as one top pole")})");
            }
            // Lead 12-17 recheck: what goes in later is laid ON TOP of the pile at its hottest spot, as a player would
            Vector3 Hottest(WoodFire w) { Vector3 b = at; float bh = -1f; foreach (var p in w.Pieces) foreach (var sg in p.S) { float h = sg.S == SegState.Burning ? 2f : sg.S == SegState.Ember ? 1f + sg.Heat * 0.5f : -1f; if (h > bh) { bh = h; b = sg.At; } } return b; }
            float TopAt(WoodFire w, Vector3 c) { float y = w.Snow.SurfaceAt(new Vector2(c.x, c.z)); foreach (var p in w.Pieces) foreach (var sg in p.S) if (sg.S != SegState.Ash && Vector2.Distance(new Vector2(sg.At.x, sg.At.z), new Vector2(c.x, c.z)) < 0.3f) y = Mathf.Max(y, sg.At.y + p.Cm * 0.005f); return y; }
            List<WoodPiece> LayOn(WoodFire w, string load, int n)
            {
                var c = Hottest(w); var made = new List<WoodPiece>();
                for (int i = 0; i < n; i++)
                {
                    Spec(load, wet0, out float cm, out float len, out float wet, out string kind);
                    var d = Quaternion.Euler(0f, 30f + i * 57f, 0f) * Vector3.forward; var mid = new Vector3(c.x, TopAt(w, c) + cm * 0.005f, c.z);
                    var p = w.MakeOf(kind, cm, len, wet, mid - d * len * 0.5f, mid + d * len * 0.5f);
                    w.Pieces.Add(p); made.Add(p);
                }
                return made;
            }
            IEnumerator Burn(float windMs, float fall, Vector2 toward, string load, int n, float stopAt, float reviveAt, BurnOut[] res, bool[] revived, System.Func<WoodFire, float, float, bool, bool> feed = null)
            {
                var w = Pile(set, snow, at, load, n, out var st, wet0); w.Light(st, st.A, false); // a flame (not a match: a match lights only tinder up to tinderCm)
                var r = new BurnOut { EmbersS = -1f, AshS = -1f }; float t = 0f; int per = 0; bool flame = true, stickIn = false; WoodPiece stick = null; float stickT = 0f;
                while (t < capS && (stopAt < 0f || t < stopAt))
                {
                    w.Step(dt, toward, windMs, fall); t += dt;
                    float kw = Kw(w); if (kw > r.PeakKw) { r.PeakKw = kw; r.PeakAtS = t; }
                    if (feed != null && feed(w, t, kw, flame)) feed = null;
                    bool f = Flame(w); if (f) r.EmbersS = -1f; else if (flame) r.EmbersS = t; flame = f;
                    if (reviveAt > 0f && !stickIn && t >= reviveAt)
                    {
                        stickIn = true; stickT = t; stick = LayOn(w, "stick", 1)[0];
                    }
                    if (stickIn) { foreach (var sg in stick.S) if (sg.S == SegState.Burning) { revived[0] = true; break; } if (revived[0] || t - stickT > 120f) break; }
                    if (!Hot(w) && reviveAt < 0f) { r.AshS = t; break; }
                    if (++per >= 4000) { per = 0; yield return null; }
                }
                r.Capped = t >= capS; res[0] = r;
            }
            var sb = new System.Text.StringBuilder();
            sb.Append("# Burn times on the LoopC fire, the four pieces (Lead 12-17, WOOD-4)\n\n");
            sb.Append($"The camp fire's own model (WoodFire, the scene's WoodFireSettings), run off the clock in 0.1 s steps beside the camp (its snow, its shelter). Each load is lit by the same starter (6 dry sticks 2 cm x 0.7 m, a flame at one end) with the load laid over it; times are from the flame.\n\n");
            float Kg(float cm, float len) => Mathf.PI * cm * cm / 40000f * len * 500f;
            sb.Append($"- kindling = the starter: 6 dry sticks 2 cm x 0.7 m crossed (the scene lights its kindling the same way)\n- stick = 2 cm x 0.7 m, water {wet0 * 0.5f:0.00} ({Kg(2f, 0.7f):0.00} kg; ground scatter, a burnt tree's break)\n- split log = a sixth of a round, {SplitCm:0.0} cm x {RoundLenM:0.0} m, water {wet0:0.00} ({Kg(SplitCm, RoundLenM):0.0} kg)\n- round = a {RoundLenM:0.0} m cut off the big tree's stem, {RoundCm:0} cm, water {wet0:0.00} ({Kg(RoundCm, RoundLenM):0} kg)\n");
            sb.Append($"- whole thin tree (TIER-0) = the fallen thin dead tree as the axe's fall leaves it, {L.settings.fallenButtCm:0} -> {L.settings.fallenTopCm:0} cm x {ThinLenM:0.0} m: one piece {ThinCm:0.0} cm eq ({Kg(ThinCm, ThinLenM):0.0} kg), water {wet0:0.00}, lying across the starter, its middle on the flame\n");
            for (int k = 0; k < 2; k++) sb.Append($"- {wx[k].name} (clock {wx[k].t:0} s): wind {wx[k].wind:0.0} m/s, snowfall {wx[k].fall:0.0} cm/h, air {wx[k].air:0.0} C\n");
            sb.Append("\nThe fire model has no air temperature in it (the air works on him, not on the wood); only wind and snowfall reach the burn. " + (same ? "The start area's mild weather has the same wind and snowfall by day and by night, so the two columns are the same run.\n" : "\n"));
            sb.Append("\nRevives = one dry stick (2 cm x 0.7 m) laid on top of the pile at its hottest spot catches flame within 120 s: tested halfway through the embers, and 2 min before cold ash.\n\n");
            sb.Append("| load | when | peak kW (at min) | min until only embers | min until cold ash (run over) | stick revives, mid-embers | stick revives, 2 min before ash |\n|---|---|---|---|---|---|---|\n");
            var real = System.Diagnostics.Stopwatch.StartNew();
            for (int k = 0; k < 2; k++)
            {
                if (k == 1 && same) break;
                foreach (var L in loads)
                {
                    var res = new BurnOut[1]; var rv = new bool[1];
                    yield return Burn(wx[k].wind, wx[k].fall, wx[k].toward, L.load, L.n, -1f, -1f, res, rv); var r = res[0];
                    string mid = "-", late = "-";
                    if (r.AshS > 0f && r.EmbersS > 0f)
                    {
                        var rr = new BurnOut[1]; var a = new bool[1]; yield return Burn(wx[k].wind, wx[k].fall, wx[k].toward, L.load, L.n, -1f, (r.EmbersS + r.AshS) * 0.5f, rr, a); mid = a[0] ? "yes" : "no";
                        var b = new bool[1]; float lt = Mathf.Max(r.EmbersS, r.AshS - 120f); yield return Burn(wx[k].wind, wx[k].fall, wx[k].toward, L.load, L.n, -1f, lt, rr, b); late = b[0] ? "yes" : "no";
                    }
                    string when = same ? "day = night" : wx[k].name;
                    string ash = r.Capped ? $"> {capS / 60f:0} (still hot)" : $"{r.AshS / 60f:0.0}";
                    sb.Append($"| {L.label} | {when} | {r.PeakKw:0.0} ({r.PeakAtS / 60f:0.0}) | {(r.EmbersS > 0f ? (r.EmbersS / 60f).ToString("0.0") : "-")} | {ash} | {mid} | {late} |\n");
                    Debug.Log($"LOOPC burn {L.label} {when}: peak {r.PeakKw:0.0} kW at {r.PeakAtS / 60f:0.0} min, embers {r.EmbersS / 60f:0.0} min, ash {ash} min, revive {mid}/{late}");
                }
            }
            // Lead 12-17 recheck rows (day = night weather)
            sb.Append("\nFed in turns (times from the first flame; the second load laid on top at the hottest spot):\n\n| load | peak kW (at min) | min until only embers | min until cold ash | what caught |\n|---|---|---|---|---|\n");
            {
                var res = new BurnOut[1]; var rv = new bool[1]; float fedAt = -1f; List<WoodPiece> second = null;
                yield return Burn(wx[0].wind, wx[0].fall, wx[0].toward, "split", 4, -1f, -1f, res, rv, (w, t, kw, fl) => { if (fl || t < 10f) return false; second = LayOn(w, "split", 4); fedAt = t; return true; });
                var r = res[0]; bool caught = false; if (second != null) foreach (var p in second) foreach (var sg in p.S) if (sg.S != SegState.Cold) caught = true;
                string row = $"| 8 split logs: 4, then 4 more when only embers are left ({fedAt / 60f:0.0} min) | {r.PeakKw:0.0} ({r.PeakAtS / 60f:0.0}) | {(r.EmbersS > 0f ? (r.EmbersS / 60f).ToString("0.0") : "-")} | {(r.Capped ? "> cap" : (r.AshS / 60f).ToString("0.0"))} | the second 4 {(caught ? "caught" : "did not catch")} |\n";
                sb.Append(row); Debug.Log("LOOPC burn " + row);
            }
            {
                var res = new BurnOut[1]; var rv = new bool[1]; float fedAt = -1f, fedKw = 0f; List<WoodPiece> logs = null, bits = null;
                yield return Burn(wx[0].wind, wx[0].fall, wx[0].toward, "stick", 8, -1f, -1f, res, rv, (w, t, kw, fl) => { if (!fl || t < 30f || kw > 15f) return false; bits = LayOn(w, "split", 2); logs = LayOn(w, "round", 1); fedAt = t; fedKw = kw; return true; });
                var r = res[0]; bool logLit = false; float logLeft = 0f, log0 = 0f;
                if (logs != null) foreach (var sg in logs[0].S) { if (sg.Charred || sg.S != SegState.Cold) logLit = true; logLeft += sg.Kg; log0 += sg.Kg0; }
                string row = $"| 8 sticks going; at {fedKw:0.0} kW ({fedAt / 60f:0.0} min) 2 split logs + 1 round on top | {r.PeakKw:0.0} ({r.PeakAtS / 60f:0.0}) | {(r.EmbersS > 0f ? (r.EmbersS / 60f).ToString("0.0") : "-")} | {(r.Capped ? "> cap" : (r.AshS / 60f).ToString("0.0"))} | the round {(logLit ? "caught" : "did not catch")}: {100f * (1f - logLeft / Mathf.Max(1e-4f, log0)):0}% of it burnt |\n";
                sb.Append(row); Debug.Log("LOOPC burn " + row);
            }
            sb.Append($"\n(the table took {real.Elapsed.TotalSeconds:0} s of real time to run)\n");
            BurnTableMd = sb.ToString(); File.WriteAllText(Out + "burn-times.md", BurnTableMd);
            Check(BurnTableMd.Contains("16 sticks") && BurnTableMd.Contains("4 rounds"), "the burn-time table written: reports/loop/burn-times.md");
        }
    }
}
