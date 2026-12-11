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

        // the snow-wall question (Lead 12-11): which ground the shelter rays read, which the Dig2 shovel writes
        public static void Grounds() { probe = true; Run(); }
        static bool probe;
        static IEnumerator Probe(FireRig r)
        {
            var one = r.One; var snow = one.Snow; var dig = one.Dig; var vg = one.Valley.Ground; var main = r.Fires[0]; var at = r.FirePos(main);
            var toward = snow.WindToward; var tw = new Vector3(toward.x, 0f, toward.y); var wall = at - tw * 1.3f;
            Log($"grounds: Dig2 OneGrid {dig.OneGrid}; dig.Fine.Data is valley.Ground {ReferenceEquals(dig.Fine.Data, vg)}; snow.Field.Data is valley.Ground {ReferenceEquals(snow.Field.Data, vg)}");
            float s0 = snow.FireShelterAt(at);
            float fineH = dig.Fine.SurfaceHeight(wall.x, wall.z), dataH = dig.Fine.Data.SurfaceHeight(wall.x, wall.z), valH = vg.SurfaceHeight(wall.x, wall.z);
            Log($"at the wall spot (1.3 m upwind): fine surface {fineH:0.00}, fine.Data {dataH:0.00}, valley.Ground {valH:0.00}; shelter {s0:0.00}");
            // the shovel's way: snow into the fine snow layer (what Dig2's throw writes)
            for (int k = -3; k <= 3; k++) { var q = wall + Vector3.Cross(Vector3.up, tw) * (k * 0.45f); var pts = new List<GE.Survival.Dig2.FieldPoint>(); dig.Fine.SnowField.Near(new Vector2(q.x, q.z), 0.7f, pts); foreach (var pt in pts) dig.Fine.SnowField.AddSnow(pt.Key, 0.9f * (1f - Vector2.Distance(dig.Fine.SnowField.Position(pt.Key), new Vector2(q.x, q.z)) / 0.7f)); }
            yield return null; yield return null;
            float s1 = snow.FireShelterAt(at);
            Log($"after 7 loads into the fine snow layer: fine surface {dig.Fine.SurfaceHeight(wall.x, wall.z):0.00}, valley.Ground {vg.SurfaceHeight(wall.x, wall.z):0.00}; shelter {s0:0.00} -> {s1:0.00}");
            End("done");
        }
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
            if (probe) { probe = false; yield return Probe(r); yield break; }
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

            // 3. rounds only on a steady fire through a night (Lead 12-11): logs only to get it going, then a round whenever it drops
            {
                var at = fireAt - side * 15f; var f = Light(r, at, at + tw, night); int logs0 = 0;
                for (float t = 0f; t < 600f && f.B.Kw < 12f; t += Dt) { if (UnlitKg(f.B) < 1f && f.B.Kw > 1.5f) { f.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet)); logs0++; } Night(r, night); r.Step(Dt); } // an established fire: 12 kW or more
                int rounds = 0, n = 0, steadyUp = 0; float kwSum = 0f, firstCatch = -1f, tt = 0f;
                Run(r, nightS, night, () =>
                {
                    tt += Dt; n++; kwSum += f.B.Kw; if (f.B.Size >= FireSize.Steady) steadyUp++;
                    if (firstCatch < 0f && RoundLit(f.B)) firstCatch = tt;
                    bool waiting = false; foreach (var p in f.B.Pieces) if (p.Cm >= 30f && !p.Lit) waiting = true;
                    if (!waiting && f.B.Kw < 13f) { f.B.Add(FuelPiece.Wood(15f, 40f, set.deadWet)); rounds++; } // the next round goes on while the fire is still well steady
                });
                Night(r, night); Stand(r, at - tw * 1.5f, at); yield return Frames(6); float up = snow.Now.FeltC;
                Stand(r, at + tw * 1.5f, at); yield return Frames(6); float lee = snow.Now.FeltC;
                Log($"rounds only on a steady fire ({logs0} logs to start it): {rounds} rounds in a {nightS / 60f:0} min night, the first caught after {firstCatch:0} s; " +
                    $"mean {kwSum / Mathf.Max(1, n):0.0} kW, {100f * steadyUp / Mathf.Max(1, n):0}% of the night at steady or above; feels like {up:0} C windward 1.5 m, {lee:0} C lee 1.5 m");
            }

            // 4. one round on a steady fire, then left alone: how long it holds the fire at steady or above, and how it ends
            {
                var at = fireAt - side * 30f; var f = Light(r, at, at + tw, night);
                int logs1 = 0; for (float t = 0f; t < 600f && f.B.Kw < 12f; t += Dt) { if (UnlitKg(f.B) < 1f && f.B.Kw > 1.5f) { f.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet)); logs1++; } Night(r, night); r.Step(Dt); }
                float kw0 = f.B.Kw; f.B.Add(FuelPiece.Wood(15f, 40f, set.deadWet));
                float t2 = 0f, caught = -1f, steadyEnd = -1f, toEmber = -1f, outAt = -1f, dead = -1f, leftKg = 0f;
                while (t2 < 3f * 3600f && dead < 0f)
                {
                    Night(r, night); r.Step(Dt); t2 += Dt;
                    if (caught < 0f && RoundLit(f.B)) caught = t2;
                    if (caught >= 0f && steadyEnd < 0f && f.B.Size < FireSize.Steady) steadyEnd = t2;
                    if (caught >= 0f && toEmber < 0f && f.B.Size < FireSize.Small) toEmber = t2;
                    if (caught >= 0f && outAt < 0f && !RoundLit(f.B)) { outAt = t2; leftKg = RoundKg(f.B); }
                    if (!f.B.Alive) dead = t2;
                    if ((int)t2 % 600 == 0) yield return null;
                }
                Log($"one round on a steady fire ({kw0:0.0} kW after {logs1} logs), left alone: caught after {caught:0} s; steady or above until {steadyEnd / 60f:0.0} real min; " +
                    $"embers {toEmber / 60f:0.0} min; the round went out at {outAt / 60f:0.0} min with {leftKg:0.0} kg left; dead at {dead / 60f:0.0} real min");
            }

            // 5. three logs on kindling, lit and left alone (the 19.6 min of the last measure)
            {
                var at = fireAt - side * 45f; var f = Light(r, at, at + tw, night);
                for (int k = 0; k < 3; k++) f.B.Add(FuelPiece.Wood(set.log.x, set.log.y, set.deadWet));
                float t3 = 0f, small = -1f, dead = -1f; float peak = 0f;
                while (t3 < 3f * 3600f && dead < 0f) { Night(r, night); r.Step(Dt); t3 += Dt; peak = Mathf.Max(peak, f.B.Kw); if (small < 0f && peak > 2.5f && f.B.Size < FireSize.Small) small = t3; if (!f.B.Alive) dead = t3; if ((int)t3 % 600 == 0) yield return null; }
                float left = f.B.WoodKg;
                Log($"three logs on kindling, left alone: peak {peak:0.0} kW, embers at {small / 60f:0.0} min, dead at {dead / 60f:0.0} real min, {left:0.0} kg charred wood left");
            }
            End("done");
        }
    }
}
