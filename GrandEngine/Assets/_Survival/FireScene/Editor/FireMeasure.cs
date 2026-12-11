using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // director 12-11 (burn clock): the fuel numbers measured in Survival_Fire on the scene's own clock, night cold and wind.
    // Run: FireMeasure.Run(); every line logs as "FIREM ...", the end as "FIREM done".
    // One rig step = one real second of play; the day clock turns burnClock game seconds in it.
    public static class FireMeasure
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0;
        const float Dt = 2f;

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.Log("FIREM stop Play first"); return; }
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            running = true; jobs.Clear(); jobs.Push(Go()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { End("timeout"); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { End("exception: " + e); }
        }
        static void End(string why) { running = false; EditorApplication.update -= Step; Debug.Log("FIREM " + why); EditorApplication.isPlaying = false; }
        static void Log(string s) => Debug.Log("FIREM " + s);
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static FireRig R => Object.FindAnyObjectByType<FireRig>();

        static void Stand(FireRig r, Vector3 at, Vector3 face)
        {
            var g = r.One.Valley.Ground; var d = face - at; d.y = 0f;
            r.One.Move.Place(new Vector3(at.x, g.SurfaceHeight(at.x, at.z), at.z), Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        }
        // the scene's night with its normal (starting) wind: the rig's wind rise is held at its start
        static void Night(FireRig r, float night) { r.SceneS = 0f; r.One.Clock.Set(night); }
        static void Run(FireRig r, float s, float night, System.Action each = null)
        {
            for (float t = 0f; t < s; t += Dt) { Night(r, night); r.Step(Dt); each?.Invoke(); }
        }
        static float UnlitKg(Burn b) { float k = 0f; foreach (var p in b.Pieces) if (!p.Lit) k += p.Kg; return k; }
        static float RoundKg(Burn b) { foreach (var p in b.Pieces) if (p.Cm >= 30f) return p.Kg; return 0f; }
        static bool RoundLit(Burn b) { foreach (var p in b.Pieces) if (p.Cm >= 30f) return p.Lit; return false; }

        // a new fire place at a spot, lit the way a player lights one: three twigs, two branches, a match
        static FireRig.WorldFire Light(FireRig r, Vector3 at, Vector3 face, float night)
        {
            var set = r.Settings; Stand(r, at, face); var f = r.NewFirePlace(false);
            foreach (var p in new[] { set.twig, set.twig, set.twig, set.branch, set.branch }) f.B.Add(FuelPiece.Wood(p.x, p.y, set.deadWet));
            int m = 9; f.B.Strike(r.B, ref m, new FireWeather(0f));
            return f;
        }

        static IEnumerator Go()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while ((R == null || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (r == null || !r.Ready) { End("the scene never got ready"); yield break; }
            var one = r.One; var snow = one.Snow; var b = r.B; var set = r.Settings;
            snow.TimeScale = 1f; yield return Frames(5);
            var ds = one.DaySettings.clock; float night = DayClock.DayS(ds) + 4f * 60f, nightS = DayClock.CycleS(ds) - DayClock.DayS(ds);
            Night(r, night); yield return Frames(6);
            var main = r.Fires[0]; var fireAt = r.FirePos(main);
            var toward = snow.WindToward; var tw = new Vector3(toward.x, 0f, toward.y); var side = Vector3.Cross(Vector3.up, tw);
            Log($"clock x{b.Clock:0.0} (day {DayClock.CycleS(ds) / 60f:0} real min, night {nightS / 60f:0} real min); night wind {snow.Weather.WindMs:0.0} m/s; " +
                $"air {snow.Now.AirC:0} C, feels like {snow.Now.FeltC:0} C away from any fire; a log {set.log.x} kg / {set.log.y} cm, a branch {set.branch.x} kg, a round 15 kg / 40 cm");

            // the tree: fell it, weigh what it gives (dry kg)
            Stand(r, fireAt + side * 0f + (r.TreeAt - fireAt).normalized * ((r.TreeAt - fireAt).magnitude - 1.6f), r.TreeAt);
            for (int k = 0; k < set.chopsToFell; k++) r.Chop();
            float treeDry = 0f; foreach (var l in r.Wood) treeDry += l.P.Kg; var tr = r.TrunkNow;
            float trunkDry = tr && tr.Has ? tr.T.Kg / (1f + set.deadWet) : 0f; treeDry += trunkDry;
            Log($"one whole tree: {treeDry:0} kg dry ({trunkDry:0} kg trunk = {trunkDry / 15f:0} rounds, the rest branches and twigs)");

            // 1. three fires held small / steady / big through one night, fed one piece at a time as a player would
            var spots = new[] { fireAt + side * 15f, fireAt + side * 30f, fireAt + side * 45f };
            var names = new[] { "small", "steady", "big" };
            var lows = new[] { b.smallKw, b.steadyKw, b.bigKw };
            var feeds = new[] { set.branch, set.log, set.log };
            var perNight = new float[3];
            for (int k = 0; k < 3; k++)
            {
                var f = Light(r, spots[k], spots[k] + tw, night); var feed = feeds[k]; float lo = lows[k] * 1.25f; float fed = 0f; bool counting = false;
                // keep one piece waiting: a new one goes on when the fire drops toward the bottom of its size
                System.Action keep = () => { if (f.B.Kw < lo && UnlitKg(f.B) < feed.x * 0.5f) { f.B.Add(FuelPiece.Wood(feed.x, feed.y, set.deadWet)); if (counting) fed += feed.x; } };
                Run(r, 120f, night, keep); // two real minutes to come up
                int inSize = 0, n = 0; float kwSum = 0f; counting = true;
                Run(r, nightS, night, () => { keep(); n++; kwSum += f.B.Kw; if (f.B.Size == (FireSize)(k + 2)) inSize++; });
                perNight[k] = fed;
                // feels like beside it at the night's cold: 1.5 m on the windward side (the cold side) and on the lee side
                Night(r, night); Stand(r, spots[k] - tw * 1.5f, spots[k]); yield return Frames(6); float up = snow.Now.FeltC;
                Stand(r, spots[k] + tw * 1.5f, spots[k]); yield return Frames(6); float lee = snow.Now.FeltC;
                Log($"{names[k]} fire held through a {nightS / 60f:0} min night: {fed:0.0} kg ({fed / feed.x:0} x {feed.x} kg), mean {kwSum / Mathf.Max(1, n):0.0} kW, " +
                    $"{100f * inSize / Mathf.Max(1, n):0}% of the night at {names[k]}; feels like {up:0} C windward 1.5 m, {lee:0} C lee 1.5 m; " +
                    $"= {fed * DayClock.CycleS(ds) / nightS:0} kg a game day; a whole tree = {treeDry / Mathf.Max(0.01f, fed * DayClock.CycleS(ds) / nightS):0.0} game days");
                // 2. a round on this fire, as it is now (held at its size): does it catch?
                f.B.Add(FuelPiece.Wood(15f, 40f, set.deadWet)); float caughtAt = -1f, t = 0f;
                Run(r, 300f, night, () => { keep(); t += Dt; if (caughtAt < 0f && RoundLit(f.B)) caughtAt = t; });
                Log($"a round on the {names[k]} fire: " + (caughtAt >= 0f ? $"caught after {caughtAt:0} s" : "has not caught in 5 real min") + $" ({f.B.Size} {f.B.Kw:0.0} kW)");
                if (k < 2) { var keepF = f; keepF.B.Pieces.RemoveAll(p => p.Cm >= 30f); }
            }

            // 3. the round's life: on the big fire it caught; now leave that fire alone and time it
            {
                var f = r.Fires[r.Fires.Count - 1]; float t = 0f, roundGone = -1f, toSteady = -1f, toSmall = -1f, toEmber = -1f, toDead = -1f;
                float round0 = RoundKg(f.B); var trace = new List<string>();
                while (t < 3f * 3600f && toDead < 0f)
                {
                    Night(r, night); r.Step(Dt); t += Dt;
                    if (roundGone < 0f && RoundKg(f.B) <= 0.01f) roundGone = t;
                    if (toSteady < 0f && f.B.Size < FireSize.Big) toSteady = t;
                    if (toSmall < 0f && f.B.Size < FireSize.Steady) toSmall = t;
                    if (toEmber < 0f && f.B.Size < FireSize.Small) toEmber = t;
                    if (toDead < 0f && !f.B.Alive) toDead = t;
                    if (Mathf.Repeat(t, 300f) < Dt) trace.Add($"{t / 60f:0}m {f.B.Kw:0.0}kW round {RoundKg(f.B):0.0}kg");
                    if ((int)t % 600 == 0) yield return null;
                }
                string M(float s) => s < 0f ? "not in 3 h" : $"{s / 60f:0.0} real min";
                Log($"the big fire with a round ({round0:0.0} kg left in it when the feeding stopped), left alone: below big {M(toSteady)}, below steady {M(toSmall)}, " +
                    $"embers {M(toEmber)}, dead {M(toDead)}; the round gone {M(roundGone)}");
                Log("trace: " + string.Join("; ", trace));
            }

            // 4. a round on its own once it is going: one round on a fresh big fire of three logs, nothing more
            {
                var at = fireAt + side * 60f; var f = Light(r, at, at + tw, night);
                for (int k = 0; k < 3; k++) f.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet));
                float t = 0f; while (t < 600f && f.B.Size < FireSize.Big) { Night(r, night); r.Step(Dt); t += Dt; }
                f.B.Add(FuelPiece.Wood(15f, 40f, set.deadWet)); float caught = -1f, gone = -1f, dead = -1f, ember = -1f; t = 0f;
                float bigS = 0f, steadyS = 0f, smallS = 0f;
                while (t < 3f * 3600f && dead < 0f)
                {
                    Night(r, night); r.Step(Dt); t += Dt;
                    if (caught < 0f && RoundLit(f.B)) caught = t;
                    if (caught >= 0f && gone < 0f && RoundKg(f.B) <= 0.01f) gone = t;
                    if (f.B.Size == FireSize.Big) bigS += Dt; else if (f.B.Size == FireSize.Steady) steadyS += Dt; else if (f.B.Size == FireSize.Small) smallS += Dt;
                    if (ember < 0f && caught >= 0f && f.B.Size < FireSize.Small) ember = t;
                    if (!f.B.Alive) dead = t;
                    if ((int)t % 600 == 0) yield return null;
                }
                Log($"three logs + one round, lit and left alone: round caught at {caught:0} s, round gone after {gone / 60f:0.0} real min; " +
                    $"big {bigS / 60f:0.0} min, steady {steadyS / 60f:0.0} min, small {smallS / 60f:0.0} min; embers at {ember / 60f:0.0} min, dead at {dead / 60f:0.0} real min");
            }
            End("done");
        }
    }
}
