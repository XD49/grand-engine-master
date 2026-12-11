using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Haul;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // WOOD-BUDGET (Lead 12-11, measure only): the Deadtree stand's wood against the fire's need, from the scene's own settings
    // and the burn rules. GE.Survival.FireScene.EditorTools.WoodBudget.Run(). Lines start WOODB.
    //  1. the stand as built: dry kg by kind (thin pole, thick, snag) and today's far tree, with distances from the fire;
    //  2. a fire held at Steady: a fresh Burn (stones, as the scene's), lit from twigs + logs, then fed one piece whenever it
    //     drops under Steady (pole rounds, or split logs), for one real hour on the scene's burn clock; per weather (calm,
    //     snowfall, blizzard; the preset's wind + the scene's risen wind), in the fire's own lee and in the open wind.
    //     The burn rules have no air temperature and no light: day and night need the same wood.
    public static class WoodBudget
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0;
        static FireRig R => Object.FindAnyObjectByType<FireRig>();

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("WOODB: stop Play first"); return; }
            running = true; EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Take()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Log(string s) => Debug.Log("WOODB " + s);
        static void Done()
        {
            running = false; EditorApplication.update -= Step; Debug.Log("WOODB done");
            if (Application.isBatchMode) EditorApplication.Exit(0); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Log("timeout"); Done(); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else { jobs.Pop(); if (jobs.Count == 0) Done(); } }
            catch (System.Exception e) { Log("exception: " + e); Done(); }
        }

        static IEnumerator Take()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!R || !R.Ready || R.Trees.Count == 0) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (!r || !r.Ready) { Log("Survival_Fire not ready"); yield break; }
            for (int k = 0; k < 30; k++) yield return null;
            var set = r.Settings; var ts = new TrunkSettings(); var fire = r.FirePos(r.Fires[0]); var fXZ = new Vector2(fire.x, fire.z);
            float wet = set.deadWet, kgM3 = ts.dryKgM3;

            // ---- 1. the stand ----
            float[] dry = new float[3]; int[] n = new int[3]; float poleR = 0f;
            for (int k = 1; k < r.Trees.Count; k++)
            {
                var t = r.Trees[k]; int kind = t.Snag ? 2 : t.Thin ? 0 : 1; float d = Vector2.Distance(new Vector2(t.At.x, t.At.z), fXZ);
                float kg = Trunk.Mass(t.Len, t.Dia * 0.5f, kgM3, 0f); dry[kind] += kg; n[kind]++; if (kind == 0) poleR += t.Dia * 0.5f;
                int rounds = Mathf.CeilToInt(t.Len / ts.cutM - 1e-3f);
                Log($"tree {k} {(kind == 0 ? "pole" : kind == 1 ? "thick" : "snag")} {t.Dia * 100f:0} cm x {t.Len:0.0} m at {d:0.0} m: {kg:0.0} kg dry ({kg * (1f + wet):0.0} kg as it lies), fell {t.Blows} blows, {rounds} rounds x {TrunkRules.BlowsToCut(ts, t.Dia * 0.5f)} blow(s)");
            }
            var far = r.Trees[0]; float farKg = Trunk.Mass(far.Len, far.Dia * 0.5f, kgM3, 0f);
            float total = dry[0] + dry[1] + dry[2];
            Log($"STAND {n[0]} poles {dry[0]:0} kg dry, {n[1]} thick {dry[1]:0} kg, {n[2]} snags {dry[2]:0} kg = {total:0} kg dry ({total * (1f + wet):0} kg with its water); today's far tree {far.Dia * 100f:0} cm x {far.Len:0.0} m at {Vector2.Distance(new Vector2(far.At.x, far.At.z), fXZ):0} m = {farKg:0} kg dry");
            Log($"STAND share: poles {dry[0] / total * 100f:0}%, thick {dry[1] / total * 100f:0}%, snags {dry[2] / total * 100f:0}%");

            // ---- 2. the fire's need ----
            var b0 = r.B; var ws = r.One.Snow.Settings.weather; float rise = set.windRiseToMs;
            float lee = r.Fires[0].Shelter; // the fire's own shelter for the scene's wind direction, as the scene reads it
            Log($"burn clock x{b0.Clock:0.0} (DayS {b0.DayS:0} s), Steady {b0.steadyKw} kW..{b0.bigKw} kW; snow TimeScale {r.One.Snow.TimeScale}; the fire's lee shelter {lee:0.00}; the scene's wind rise +{rise} m/s on the preset");
            float pr = n[0] > 0 ? poleR / n[0] : 0.05f; float poleRoundDry = Trunk.Mass(ts.cutM, pr, kgM3, 0f);
            var kinds = new (string name, WeatherPreset p)[] { ("calm", ws.calm), ("snowfall", ws.snowfall), ("blizzard", ws.blizzard) };
            foreach (var (name, p) in kinds)
                foreach (bool open in new[] { false, true })
                {
                    float wind = p.windMs + rise, fall = p.fallCmPerHour / 3600f; var w = new FireWeather(wind, open ? 0f : lee, fall);
                    string a = Hold(b0, set, w, poleRoundDry, pr * 200f, wet, "pole rounds"), c = Hold(b0, set, w, set.log.x, set.log.y, wet, "split logs");
                    Log($"NEED {name} {(open ? "open" : "lee")} (wind {wind:0} m/s, shelter {(open ? 0f : lee):0.00}, fall {p.fallCmPerHour} cm/h): {a} | {c}");
                    yield return null;
                }
            // the same with the preset's wind only (before the scene's rise, the first 6 min)
            foreach (var (name, p) in kinds)
            {
                var w = new FireWeather(p.windMs, lee, p.fallCmPerHour / 3600f);
                Log($"NEED {name} lee, preset wind only ({p.windMs} m/s): {Hold(b0, set, w, poleRoundDry, pr * 200f, wet, "pole rounds")}");
            }
            yield return null;
        }

        // a fire held at Steady for an hour of play (dt = game s = real s at TimeScale 1): fed one piece whenever it is under Steady
        // (then 5 s, about an armful toss, before the next); returns dry kg fed per real minute, the share of the hour at Steady or above
        static string Hold(BurnSettings s, FireSceneSettings set, FireWeather w, float kg, float cm, float wet, string what)
        {
            var b = new Burn(Vector2.zero, true); int m = 1;
            for (int k = 0; k < 6; k++) b.Add(FuelPiece.Wood(set.twig.x, set.twig.y, wet));
            for (int k = 0; k < set.liveLogs; k++) b.Add(FuelPiece.Wood(set.log.x, set.log.y, wet));
            var lit = b.Strike(s, ref m, new FireWeather(0f)); for (int k = 0; k < 60; k++) b.Step(s, 1f, new FireWeather(0f));
            float t = 0f, first = -1f, fedKg = 0f, steadyS = 0f, kwSum = 0f, wait = 0f; int pieces = 0;
            const float Hour = 3600f;
            while (t < Hour + 300f)
            {
                if (wait <= 0f && b.Size < FireSize.Steady) { b.Add(FuelPiece.Wood(kg, cm, wet)); if (first >= 0f) { fedKg += kg; pieces++; } wait = 5f; }
                b.Step(s, 1f, w); t += 1f; wait -= 1f;
                if (first < 0f && b.Size >= FireSize.Steady) first = t;
                if (first >= 0f && t - first <= Hour) { if (b.Size >= FireSize.Steady) steadyS += 1f; kwSum += b.Kw; }
                if (first >= 0f && t - first >= Hour) break;
                if (first < 0f && t > 900f) break; // never got to Steady
            }
            if (first < 0f) return $"{what}: NEVER Steady in 15 min (lit {lit}, {b.Kw:0.0} kW, {b.Size})";
            float span = Mathf.Min(Hour, t - first);
            return $"{what} ({kg:0.00} kg, {cm:0} cm): {fedKg / (span / 60f):0.00} kg dry / real min ({pieces} pieces in {span / 60f:0} min), Steady+ {steadyS / span * 100f:0}% of it, mean {kwSum / span:0.0} kW";
        }
    }
}
