using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // FIRE-AWAY-WIND proof (the Lead 12-29): how long each wreck fire of the seed 1 start zone burns when he has left it, wind 2 m/s,
    // with fire.away_wind off and on; and, beside them, the same fire burning near him (the live model, which the wind always eats).
    // The fires are laid as CrashWatchRig.BuildSmallFire lays them (n branches crossed two by two over two thin bed pieces, all lit),
    // with the pieces and the planned flame hours of seed 1's start-zone log; the hull fire as 2 lit branches of its own thickness.
    // Stand-ins, named on the page: the pieces are stacked by hand (no physics rest), every fire stands in the open (no wall, drift or
    // roof: the hull fire's own roof would give it less wind than here). Each fire burns 60 s near him first (its heat shared out), then
    // leaves. "Burns" = until the last hot wood (flame or ember) is gone. Read only: nothing in the game changes.
    // Run: Unity -batchmode -nographics -executeMethod GE.Survival.FireScene.EditorTools.AwayWindMeasure.Run -awayOut FILE
    public static class AwayWindMeasure
    {
        const float Wind = 2f, Dt = 0.5f, SettleS = 60f;
        static readonly CultureInfo C = CultureInfo.InvariantCulture;
        // seed 1, e8887fb9b's start-zone log (CW layout): name, branches, planned flame end (24 h clock); the start is 20:00
        static readonly (string name, int n, float outHour)[] Seed1 =
        {
            ("F3", 7, 6f + 17f / 60f), ("F4", 7, 2f + 43f / 60f), ("F5", 6, 7f), ("F6", 6, 4f), ("F7", 6, 4f + 9f / 60f),
            ("F8", 5, 2f), ("F9", 6, 3f + 26f / 60f), ("F10", 6, 5f + 34f / 60f),
        };
        const float StartHour = 20f, HullFlameH = 9f, WreckCm = 1.8f, WreckLenM = 1.1f; const int HullLit = 2;

        public static void Run()
        {
            string to = SheetRows.Arg("-awayOut") ?? "away-wind.txt";
            var set = Sheet(out float nightS); float hourS = nightS / 12f;
            var sb = new StringBuilder();
            sb.AppendLine($"AWAY WIND MEASURE (fire.away_wind): seed 1 start zone fires, wind {Wind:0} m/s, numbers.csv as it stands; one game hour = {hourS:0.#} s");
            sb.AppendLine($"  fire.wind_eats {set.windEatPerMs} per m/s (the eat near him: 1 + that x wind = {1f + set.windEatPerMs * Wind:0.00} x the burn at {Wind:0} m/s)");
            sb.AppendLine("  fire   wood                        flames planned   burns away OFF   burns away ON   burns near him");
            var rows = new List<(string, string, float, double, double, double)>();
            foreach (var f in Seed1)
            {
                float planned = Mathf.Repeat(f.outHour - StartHour, 24f);
                var (off, on, live, cm) = Measure(set, nightS, f.n, Cm(set, nightS, planned, 1f), false);
                rows.Add((f.name, $"{f.n} branches of {cm:0.0} cm + 2 bed", planned, off, on, live));
            }
            {
                var (off, on, live, cm) = Measure(set, nightS, HullLit, HullCm(set, nightS), true);
                rows.Add(("hull", $"{HullLit} branches of {cm:0.0} cm x {WreckLenM} m", HullFlameH, off, on, live));
            }
            double sumOff = 0, sumOn = 0;
            foreach (var r in rows)
            {
                sb.AppendLine($"  {r.Item1,-5}  {r.Item2,-27} {r.Item3,5:0.0} h          {H(r.Item4, hourS),-16} {H(r.Item5, hourS),-15} {H(r.Item6, hourS)}");
                sumOff += r.Item4; sumOn += r.Item5;
            }
            sb.AppendLine($"  ON against OFF, all fires: {(sumOn / sumOff - 1.0) * 100.0:+0.0;-0.0} % (the target for the wreck fires' flames: 6 to 11 game hours, PLAY-FIX-6)");
            File.WriteAllText(to, sb.ToString());
            Debug.Log(sb.ToString()); Debug.Log($"AWAY WIND MEASURE written: {to}");
            WoodFireRig.AwayWind = false;
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        static string H(double s, float hourS) => s < 0 ? "-" : $"{s / hourS:0.00} h";

        // the wood fire's numbers from numbers.csv (the rows whose home is WoodFireSettings), and the night's length
        static WoodFireSettings Sheet(out float nightS)
        {
            var set = new WoodFireSettings(); var c = new GE.Survival.One.DayClockSettings();
            var f = Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv"); var val = new Dictionary<string, float>();
            if (File.Exists(f)) foreach (var l in File.ReadAllLines(f)) { var x = l.Split(','); if (x.Length > 1 && SheetRows.Num(x[1], out var v)) val[x[0].Trim()] = v; }
            foreach (var h in SheetRows.homes) if (h.On == typeof(WoodFireSettings) && h.Set != null && val.TryGetValue(h.Name, out var v)) h.Set(set, v);
            // the wind eat is written into the fire each frame by WindShelter from the camp's row fire.wind_eats (its wind on by default): read it the same way
            if (val.TryGetValue("fire.wind_eats", out var eat)) set.windEatPerMs = eat;
            if (val.TryGetValue("world.night_min", out var nm)) c.nightMin = nm;
            nightS = GE.Survival.One.DayClock.NightS(c); return set;
        }
        // CrashWatchRig.BuildSmallFire's thickness for a fire planned to flame playH game hours (smallBurnTrim 1)
        static float Cm(WoodFireSettings W, float nightS, float playH, float trim)
        {
            float playS = playH / 12f * nightS, flameShare = 1f - Mathf.Sqrt(Mathf.Clamp01(W.emberShare));
            float cm = Mathf.Pow(Mathf.Max(1f, playS * W.burnSpeed / Mathf.Max(0.1f, W.fuelLastsMul) / (flameShare * Mathf.Max(1f, W.lifeS)) * trim), 1f / Mathf.Max(0.5f, W.lifePow));
            return Mathf.Clamp(cm, 0.8f, 11f);
        }
        // CrashWatchRig.HullFireCm
        static float HullCm(WoodFireSettings W, float nightS)
        {
            float playS = HullFlameH / 12f * nightS, share = 1f - Mathf.Sqrt(Mathf.Clamp01(W.emberShare));
            return Mathf.Clamp(Mathf.Pow(Mathf.Max(1f, playS * W.burnSpeed / Mathf.Max(0.1f, W.fuelLastsMul) / (share * Mathf.Max(1f, W.lifeS))), 1f / Mathf.Max(0.5f, W.lifePow)), WreckCm, 11f);
        }

        static WoodPiece Put(WoodFire w, string kind, float cm, float len, float yaw, Vector3 at)
        {
            var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (len * 0.5f);
            var p = w.MakeOf(kind, cm, len, 0.1f, at - d, at + d); w.Pieces.Add(p); return p;
        }
        static WoodFire Lay(WoodFireSettings set, int n, float cm, bool hull)
        {
            var w = new WoodFire(set); var all = new List<WoodPiece>();
            if (hull)
            {
                float r = cm / 200f; // two branches side by side, splayed 12 degrees each way, on the floor
                for (int k = 0; k < n; k++) all.Add(Put(w, "branch", cm, WreckLenM, k % 2 == 0 ? -12f : 12f, new Vector3((k - (n - 1) * 0.5f) * 2f * r, r, 0f)));
            }
            else
            {
                float bed = Mathf.Min(2f, cm), rb = bed / 200f, rc = cm / 200f; string bk = bed < 1.5f ? "twig" : "stick";
                all.Add(Put(w, bk, bed, 0.7f, 45f, new Vector3(0f, rb, 0f))); all.Add(Put(w, bk, bed, 0.7f, 135f, new Vector3(0f, rb, 0f)));
                for (int k = 0; k < n; k++)
                {
                    float yaw = k < 4 ? (k % 2 == 0 ? 0f : 90f) : 45f + 90f * (k % 2) + 22f * (k / 2 - 2);
                    var off = k < 4 ? new Vector3((k % 2 - 0.5f) * 0.12f, 0f, (k / 2 - 0.5f) * 0.12f) : Vector3.zero;
                    off.y = 2f * rb + rc + (k / 2) * 2f * rc; // stacked by hand: each crossing pair one thickness above the last
                    all.Add(Put(w, cm >= 8f ? "log" : "branch", cm, cm >= 8f ? 0.45f : 0.7f, yaw, off));
                }
            }
            foreach (var p in all) { for (int i = 0; i < p.S.Length; i++) { var g = p.S[i]; g.Heat = 1f; g.Charred = true; g.S = SegState.Burning; p.S[i] = g; } p.Layout(); }
            return w;
        }

        // HULL-WATCH (the Lead 12-30): the open copy of the hull fire, near him, its flame end beside its last hot wood, at the open
        // wind and at the roofed hull's 0.5 m/s. Game hours from 20:00 (the 60 s settle counted in). Read only.
        // Run: Unity -batchmode -nographics -executeMethod GE.Survival.FireScene.EditorTools.AwayWindMeasure.HullFlames -awayOut FILE
        public static void HullFlames()
        {
            string to = SheetRows.Arg("-awayOut") ?? "hull-flames.txt";
            var set = Sheet(out float nightS); float hourS = nightS / 12f; var sb = new StringBuilder();
            float cm = HullCm(set, nightS);
            sb.AppendLine($"HULL COPY FLAMES: {HullLit} branches of {cm:0.0} cm x {WreckLenM} m, open floor, stacked by hand, no snow; one game hour = {hourS:0.#} s");
            foreach (float wind in new[] { Wind, 0.5f })
            {
                var w = Lay(set, HullLit, cm, true); double flameEnd = -1, allOut = -1; float kg0 = 0f; foreach (var p in w.Pieces) foreach (var s in p.S) kg0 += s.Kg;
                for (float t = 0f; t < nightS * 3f; t += Dt)
                {
                    w.Step(Dt, Vector2.right, wind); bool burn = false, hot = false; foreach (var p in w.Pieces) foreach (var s in p.S) { if (s.S == SegState.Burning) burn = true; if (s.S == SegState.Burning || s.S == SegState.Ember) hot = true; }
                    if (!burn && flameEnd < 0) { flameEnd = t + Dt; float kg = 0f; foreach (var p in w.Pieces) foreach (var s in p.S) kg += s.Kg; sb.AppendLine($"  wind {wind:0.0} m/s: flames end {flameEnd / hourS:0.00} h (clock {Face(flameEnd / hourS)}), wood left {kg / Mathf.Max(1e-6f, kg0) * 100f:0} % of {kg0:0.00} kg"); }
                    if (!hot) { allOut = t + Dt; break; }
                }
                sb.AppendLine($"  wind {wind:0.0} m/s: last hot wood gone {(allOut < 0 ? "never in 3 nights" : $"{allOut / hourS:0.00} h (clock {Face(allOut / hourS)})")}");
            }
            File.WriteAllText(to, sb.ToString()); Debug.Log(sb.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
        static string Face(double h) { double c = (StartHour + h) % 24.0; int hh = (int)c, mm = (int)((c - hh) * 60.0); return $"{hh:00}:{mm:00}"; }

        static bool Hot(WoodFire w) { foreach (var p in w.Pieces) foreach (var s in p.S) if (s.S == SegState.Burning || s.S == SegState.Ember) return true; return false; }

        // one fire: 60 s near him, then (a) away with the switch off, (b) on, both from that moment; (c) near him to the end. Seconds after the 60 s.
        static (double off, double on, double live, float cm) Measure(WoodFireSettings set, float nightS, int n, float cm, bool hull)
        {
            var w = Lay(set, n, cm, hull);
            for (float t = 0f; t < SettleS; t += Dt) w.Step(Dt, Vector2.right, Wind);
            var page = new WoodFireRig.FrozenPage { FrozenAt = 0.0 }; var centre = Vector3.zero; float kw = 0f;
            foreach (var p in w.Pieces) { page.Pieces.Add(new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Side = p.Side }); centre += p.Mid; foreach (var s in p.S) kw += s.Kw; }
            centre /= Mathf.Max(1, w.Pieces.Count);
            page.Fires.Add(new WoodFireRig.FrozenFire { At = centre, Kw = kw, WoodKg = 1f });
            foreach (var p in page.Pieces) p.Layout();
            var go = new GameObject("away wind measure"); go.SetActive(false); double off, on;
            try
            {
                var rig = go.AddComponent<WoodFireRig>(); typeof(WoodFireRig).GetProperty("W").SetValue(rig, w);
                WoodFireRig.AwayWind = false; page.WindMs = null; off = Death(rig, page, nightS);
                WoodFireRig.AwayWind = true; page.WindMs = new List<float>(); foreach (var p in w.Pieces) page.WindMs.Add(w.ShelteredWind(p, Wind)); on = Death(rig, page, nightS);
            }
            finally { WoodFireRig.AwayWind = false; Object.DestroyImmediate(go); }
            double live = -1; float end = nightS * 3f;
            for (float t = 0f; t < end; t += Dt) { w.Step(Dt, Vector2.right, Wind); if (!Hot(w)) { live = t + Dt; break; } }
            return (off, on, live, cm);
        }
        // the away fire's death: the first time its page has no hot wood (searched to 1 s; the hot set only shrinks while away)
        static double Death(WoodFireRig rig, WoodFireRig.FrozenPage f, float nightS)
        {
            double lo = 0, hi = 4.0 * nightS; if (rig.HotKgAt(f, hi) > 0f) return -1;
            while (hi - lo > 1.0) { double m = 0.5 * (lo + hi); if (rig.HotKgAt(f, m) > 0f) lo = m; else hi = m; }
            return hi;
        }
    }
}
