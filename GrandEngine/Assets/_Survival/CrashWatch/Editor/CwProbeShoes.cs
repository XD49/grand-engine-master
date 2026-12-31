using System;
using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.Rig;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FOREST-ITEMS-A 1 (Coder 5): the snowshoes by the game's own bench and keys. -cw31 -cw38 -cwShoes -cwSeed 1, with gear.snowshoes,1 and craft.slice,1 in the -mySwitches file. With gear.snowshoes at 0 it only checks that nothing of them exists.
    // FORCED and said in the lines: day, calm, no machines, the sticks and cloth, his place at the bench, two lanes of loose snow of one depth on flat ground.
    public static partial class CwProbe
    {
        static bool CwShoes => Arg("-cwShoes");
        static void ShoeStill(string name, Vector3 at, Vector3 to)
        {
            const string dir = "../reports/anim/snowshoes-1/"; Directory.CreateDirectory(dir); var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; if (at != to) cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(to - at));
            var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); cam.transform.SetPositionAndRotation(p0, r0); string f = Path.GetFullPath(dir + $"seed{T.Seed}_{name}.png"); File.WriteAllBytes(f, tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex); Say("  still " + f);
        }
        static IEnumerator ShoesRun()
        {
            var r = CrashWatchRig.I; bool want = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("gear.snowshoes", out var row) && row > 0.5f; var S = SnowshoesSettings.Live;
            Say($"=== SNOWSHOES-1, seed {T.Seed}, the switch's row {(want ? "on" : "off")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin();
            IEnumerator Go(float s) { float until = Time.time + s; while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; } }
            LoopInventory inv = null; { float tw = Time.realtimeSinceStartup; while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid) && Time.realtimeSinceStartup - tw < 90f) { yield return null; if (!inv) inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); } }
            var body = T.Player.GetComponent<MoveBody>(); var cs = CraftSlice.I; Check22(inv && cs && body && body.Pack != null, "the pack, the bench's list and his body with its trail are there"); if (!inv || !cs || !body || body.Pack == null) { In5.End(); yield break; }
            void Give(string id, int n) { for (int i = 0; i < n; i++) inv.Inv.Add(id, id); } int Has(string id) => inv.Inv.CountOf(id); yield return Go(1f);
            if (!want)
            {
                Give("stick", 6); Give(CraftSlice.Cloth, 4); yield return Go(0.3f); int st = Has("stick"); Check22(cs.Rows == 2 && !cs.Make(3) && Has("stick") == st, $"off: with sticks and cloth in his pack the bench shows its two recipes and makes no snowshoes ({cs.Rows} rows)");
                int made = 0; foreach (var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name.StartsWith("Snowshoe")) made++;
                Check22(!Snowshoes.I && made == 0 && body.GearKPa == 0f && body.TrackMul == 1f && body.SinkShare == 1f, $"off: no snowshoes exist ({made} things), he sinks as today (share {body.SinkShare:0.00})"); In5.End(); yield break;
            }
            Check22(Snowshoes.I && !Snowshoes.I.Worn && !Snowshoes.I.Left.gameObject.activeSelf && body.GearKPa == 0f && body.SinkShare == 1f, "on: he has none at the start and sinks as today"); if (!Snowshoes.I) { In5.End(); yield break; }

            // ---- two lanes of the same loose snow (CwProbeSnowWalk) ----
            if (!SnowLanes(body)) { Check22(false, "a flat free place for the lanes"); In5.End(); yield break; } yield return Go(1f); float low = 9f, high = -9f;
            Action<int> Look(string how) => n =>
            {
                if (Snowshoes.I.Worn) foreach (var sh in new[] { Snowshoes.I.Left, Snowshoes.I.Right }) { float up = sh.position.y - T.Player.SupportHeight(sh.position.x, sh.position.z); low = Mathf.Min(low, up); high = Mathf.Max(high, up); }
                if (n != 60) return; var me = T.Player.transform; ShoeStill($"{how}_play", me.position, me.position); ShoeStill($"{how}_side", me.position + me.right * 2.6f + Vector3.up * 1.1f, me.position + Vector3.up * 0.5f); ShoeStill($"{how}_behind", me.position - me.forward * 2f + Vector3.up * 1.6f, me.position + Vector3.up * 0.2f);
            };
            yield return SnowWalkLane(body, 1.5f, "boots, first pass", Look("boots")); float vB = walkSpeed, sB = walkSunk, lB = walkLeft, wB = walkWide; yield return SnowWalkLane(body, 1.5f, "boots, own trail", null); float vB2 = walkSpeed;

            // ---- at the bench ----
            if (!cs.BenchBuilt) { Give(CraftSlice.BenchPays, CraftSlice.BenchCosts); for (int a = 0; a < 12 && !cs.BenchBuilt; a++) { var at = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; at.y = r.GroundY(at.x, at.z); O.Move.Place(at, a * 30f + 180f); yield return Go(0.4f); inv.ByHand(1); yield return Go(0.4f); } yield return Go(1f); }
            Check22(cs.BenchBuilt, "FORCED metal and a place beside its spot: the bench stands"); while (Has("stick") > 0) inv.TakeOne("stick"); cs.OpenList(); yield return Go(0.4f); Check22(cs.ListOpen && cs.Rows == 3 && cs.Further(0)?.Name == "Snowshoes", $"the bench's list shows the snowshoes as its third recipe ({cs.Rows} rows)");
            yield return Click5(cs.MakeAtRow(2)); yield return Go(0.3f); Check22(!Snowshoes.I.Worn && cs.LastSaid.Contains("still needs"), $"MAKE without sticks is refused: '{cs.LastSaid}'");
            Give("stick", (int)S.costStick + 1); Give(CraftSlice.Cloth, (int)S.costCloth); yield return Go(0.4f); int s0 = Has("stick"), c0 = cs.Have(CraftSlice.Cloth); { var lc = cs.ListCanvas; var cam = Cam(); lc.renderMode = RenderMode.ScreenSpaceCamera; lc.worldCamera = cam; lc.planeDistance = 0.4f; Canvas.ForceUpdateCanvases(); ShoeStill("bench_list", Vector3.zero, Vector3.zero); lc.renderMode = RenderMode.ScreenSpaceOverlay; lc.worldCamera = null; Canvas.ForceUpdateCanvases(); }
            yield return Click5(cs.MakeAtRow(2)); yield return Go(0.3f); Check22(Snowshoes.I.Worn && Snowshoes.I.Left.gameObject.activeInHierarchy && Has("stick") == s0 - (int)S.costStick && cs.Have(CraftSlice.Cloth) == c0 - (int)S.costCloth, $"a click on MAKE: they are on his feet; it took {S.costStick:0} sticks and {S.costCloth:0} cloth ('{cs.LastSaid}')");
            int s1 = Has("stick"); Give("stick", (int)S.costStick); Give(CraftSlice.Cloth, (int)S.costCloth); s1 = Has("stick"); yield return Click5(cs.MakeAtRow(2)); yield return Go(0.3f); Check22(Has("stick") == s1, $"no second pair while he wears one: '{cs.LastSaid}'"); cs.CloseList(); yield return Go(0.3f);

            // ---- the other lane, in them ----
            yield return SnowWalkLane(body, 6.5f, "snowshoes, first pass", Look("snowshoes")); Check22(walkSunk < sB * 0.6f && walkSpeed > vB * 1.2f, $"in {SnowDeep * 100f:0} cm of loose snow he stands {walkSunk * 100f:0} cm under it against {sB * 100f:0} in boots, and walks {walkSpeed:0.00} m/s against {vB:0.00}");
            Check22(walkLeft > lB && walkLeft < SnowDeep && walkWide > wB - 0.02f, $"one pass packs less of the snow, over a trail no narrower: {walkLeft * 100f:0} cm loose left against {lB * 100f:0}, {walkWide * 100f:0} cm wide against {wB * 100f:0}");
            Check22(low > -0.08f && (low < 0.06f || !PlayerRig.KneeReach), $"the shoes come down on the snow he stands on: {low * 100f:0} cm from it at the lowest, {high * 100f:0} at the highest (anim.knee_reach {(PlayerRig.KneeReach ? "on" : "off: his feet ride on the snow's top, as in boots today")})");
            yield return SnowWalkLane(body, 1.5f, "snowshoes, on the boots' trail", null, 1.8f); Check22(walkSpeed >= vB2 * 0.97f, $"on the trail he packed in boots he is no slower in them: {walkSpeed:0.00} against {vB2:0.00} m/s");
            Snowshoes.I.TakeOff(); yield return Go(0.3f); Check22(body.GearKPa == 0f && body.TrackMul == 1f && body.SinkShare == 1f && !Snowshoes.I.Left.gameObject.activeSelf, "taken off, he sinks as in boots again");
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
