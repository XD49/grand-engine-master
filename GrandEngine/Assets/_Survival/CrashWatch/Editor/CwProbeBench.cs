using System.Collections;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // BENCH-ALWAYS-1: the bench gets a place on every seed. Run with -cw31 -cw38 -cwBenchSpot -cwRebuild -cwSeed N and a switch file with crash.bench_always and craft.slice on.
    // FORCED: choices 2 and 3 are made to answer on a seed whose first choice is good, so they are proven without waiting for a seed that needs them.
    public static partial class CwProbe
    {
        static bool CwBenchSpot => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwBenchSpot") >= 0;
        static IEnumerator BenchSpotRun()
        {
            var r = CrashWatchRig.I; var S = r.S; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); In5.Begin();
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { cb.Warmth = 100f; cb.Health = 100f; In5.Tick(); yield return null; } }
            Say($"=== BENCH-ALWAYS-1, seed {T.Seed}, switch {(CrashWatchRig.BenchAlways ? "on" : "off")}. FORCED: kept warm and alive ==="); { float t = Time.time; while (!r.HullNightLaid && Time.time - t < 90f) yield return Wait(0.5f); } yield return Wait(3f);
            Say("  as the game picked it: " + r.BenchSpotNote);
            if (!CrashWatchRig.BenchAlways) { Say($"  SPOT {(r.BenchSpotSet ? $"({r.BenchSpotAt.x:0.000}, {r.BenchSpotAt.y:0.000}, {r.BenchSpotAt.z:0.000}) turned {r.BenchSpotYaw:0.00}" : "none")}"); Check22(r.BenchChoice == 0, "switch off: no second or third choice was asked"); In5.End(); yield break; }
            Check22(r.BenchSpotSet, "this seed has a bench spot"); var home = r.HullBodyAt; Vector3 at1 = r.BenchSpotAt; float yaw1 = r.BenchSpotYaw;
            for (int c = 2; c <= 3; c++)
            {
                bool got = r.BenchPickAgain(c); Check22(got && r.BenchChoice >= c, $"choice {c} asked: {r.BenchSpotNote}"); if (!got) continue; if (r.BenchChoice != c) Say($"  NOTE choice {c} had none here, {r.BenchChoice} answered");
                var q = r.BenchSpotAt; float fire = Flat(q - r.HullFireAt).magnitude; for (int i = 0; i < r.FirePoints.Count && i < r.FireWood.Count; i++) if (r.FireWood[i].Count > 0) fire = Mathf.Min(fire, Flat(q - r.FirePoints[i]).magnitude);
                Check22(fire >= 1.79f, $"choice {c}: the nearest fire is {fire:0.0} m off"); Check22(r.T.Ground.WaterDepth(q.x, q.z) <= 0.02f, $"choice {c}: not on water"); Check22(r.BenchLevel(q, r.BenchSpotYaw), $"choice {c}: level under its four corners");
                var box = new Vector3(CraftSlice.BenchLongM * 0.5f, 0.3f, CraftSlice.BenchDeepM * 0.5f); int hit = 0; string by = ""; foreach (var col in Physics.OverlapBox(q + Vector3.up * 0.7f, box, Quaternion.Euler(0f, r.BenchSpotYaw, 0f), ~0, QueryTriggerInteraction.Ignore)) { if (T.Player && col.transform.IsChildOf(T.Player.transform)) continue; hit++; by = col.name; }
                Check22(hit == 0, $"choice {c}: {hit} solids stand where the bench goes {by}");
            }
            // the last choice is the one he builds on here: metal in, the bench stands, he can stand at it
            var cs = CraftSlice.I; Check22(CraftSlice.On && cs, "craft.slice is on too");
            if (cs)
            {
                Say($"  FORCED: {S.craftBenchMetal} scrap metal put in his pack"); for (int k = 0; k < S.craftBenchMetal; k++) inv.Inv.Add(CraftSlice.Metal, CraftSlice.Metal); var q = r.BenchSpotAt;
                var stand = q + Quaternion.Euler(0f, r.BenchSpotYaw, 0f) * Vector3.forward * 1.2f; stand.y = r.GroundY(stand.x, stand.z); O.Move.Place(stand, r.BenchSpotYaw + 180f); yield return Wait(1.5f);
                Check22(cs.BuildBench() && cs.BenchBuilt, $"he builds the bench on it: '{cs.LastSaid}'"); yield return Wait(1f); Check22(cs.BenchSolid && Flat(cs.BenchSolid.bounds.center - q).magnitude < 0.3f, "the bench stands on the reserved spot");
                var me = T.Player.transform.position; Check22(Flat(me - q).magnitude < 2.5f && Mathf.Abs(me.y - q.y) < 1f, $"he stands {Flat(me - q).magnitude:0.0} m from it");
            }
            bool first = r.BenchPickAgain(1); Say($"  picked again as the game does: choice {r.BenchChoice}, {(first ? Flat(r.BenchSpotAt - at1).magnitude : -1f):0.00} m from the first answer"); In5.End();
        }
    }
}
