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
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); cam.transform.SetPositionAndRotation(p0, r0); string f = Path.GetFullPath(dir + $"seed{T.Seed}_{name}.png"); File.WriteAllBytes(f, tex.EncodeToPNG()); Object.DestroyImmediate(tex); Say("  still " + f);
        }
        static IEnumerator ShoesRun()
        {
            var r = CrashWatchRig.I; bool want = CrashWatchSheet.I && CrashWatchSheet.I.Mine.TryGetValue("gear.snowshoes", out var row) && row > 0.5f; var S = SnowshoesSettings.Live;
            Say($"=== SNOWSHOES-1, seed {T.Seed}, the switch's row {(want ? "on" : "off")} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(WeatherKind.Calm); Time.captureFramerate = 30; In5.Begin();
            IEnumerator Go(float s) { float until = Time.time + s; while (Time.time < until) { TightKeep(); In5.Tick(); yield return null; } }
            LoopInventory inv = null; { float tw = Time.realtimeSinceStartup; while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid) && Time.realtimeSinceStartup - tw < 90f) { yield return null; if (!inv) inv = Object.FindAnyObjectByType<LoopInventory>(); } }
            var body = T.Player.GetComponent<MoveBody>(); var cs = CraftSlice.I; Check22(inv && cs && body && body.Pack != null, "the pack, the bench's list and his body with its trail are there"); if (!inv || !cs || !body || body.Pack == null) { In5.End(); yield break; }
            void Give(string id, int n) { for (int i = 0; i < n; i++) inv.Inv.Add(id, id); } int Has(string id) => inv.Inv.CountOf(id); yield return Go(1f);
            if (!want)
            {
                Give("stick", 6); Give(CraftSlice.Cloth, 4); yield return Go(0.3f); int st = Has("stick"); Check22(cs.Rows == 2 && !cs.Make(3) && Has("stick") == st, $"off: with sticks and cloth in his pack the bench shows its two recipes and makes no snowshoes ({cs.Rows} rows)");
                int made = 0; foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name.StartsWith("Snowshoe")) made++;
                Check22(!Snowshoes.I && made == 0 && body.GearKPa == 0f && body.TrackMul == 1f && body.SinkShare == 1f, $"off: no snowshoes exist ({made} things), he sinks as today (share {body.SinkShare:0.00})"); In5.End(); yield break;
            }
            Check22(Snowshoes.I && !Snowshoes.I.Worn && !Snowshoes.I.Left.gameObject.activeSelf && body.GearKPa == 0f && body.SinkShare == 1f, "on: he has none at the start and sinks as today"); if (!Snowshoes.I) { In5.End(); yield break; }

            // ---- two lanes of the same loose snow ----
            var rm = new TightRoom { Name = "the snowshoes' ground", File = "shoes", Nx = 9, Nz = 10 }; if (!TightFind(rm, r.WakeAt, r.HullFireAt, new System.Collections.Generic.List<Vector3>())) { Check22(false, "a flat free place for the lanes"); In5.End(); yield break; }
            const float Deep = 0.6f; var g = body.Pack.Ground; int n0 = 0;
            { g.NearestPoint(rm.At(4.5f, 5f).x, rm.At(4.5f, 5f).z, out int ci, out int cj); int reach = Mathf.CeilToInt(8f / g.PointCell); for (int j = cj - reach; j <= cj + reach; j++) for (int i = ci - reach; i <= ci + reach; i++) { var q = g.PointPosition(i, j); if (!g.Contains(q.x, q.y) || (q - new Vector2(rm.At(4.5f, 5f).x, rm.At(4.5f, 5f).z)).magnitude > 7f) continue; var e = g.PointEdit(i, j); e.Snow += Deep - g.PointLoose(i, j); g.SetPointEdit(i, j, e); n0++; } }
            yield return Go(1f); Say($"  FORCED: noon, calm, no machines; {n0} ground points round him set to {Deep * 100f:0} cm of loose snow, the ground's spread there {rm.Spread * 100f:0} cm");
            float speed = 0f, sunk = 0f, left = 0f, wide = 0f, foot = 0f;
            IEnumerator Walk(float x, string how, bool still)
            {
                T.Player.Teleport(rm.At(x, 1f) + Vector3.up * 0.8f, rm.Yaw); T.Camera.Yaw = rm.Yaw; T.Camera.Pitch = 12f; T.Camera.ResetClip(); body.ResetStamina(); yield return Go(1.5f);
                In5.Hold(Key.W, true); yield return Go(1.5f); var a = T.Player.transform.position; float t0 = Time.time, sum = 0f, low = 9f; int n = 0;
                while (Time.time - t0 < 5f) { TightKeep(); In5.Tick(); yield return null; sum += T.Player.SunkDepth; n++; if (Snowshoes.I.Worn) { foreach (var sh in new[] { Snowshoes.I.Left, Snowshoes.I.Right }) low = Mathf.Min(low, sh.position.y - T.Player.SupportHeight(sh.position.x, sh.position.z)); } if (still && n == 60) { var me = T.Player.transform; ShoeStill($"{how}_play", me.position, me.position); ShoeStill($"{how}_side", me.position + me.right * 2.6f + Vector3.up * 1.1f, me.position + Vector3.up * 0.5f); ShoeStill($"{how}_behind", me.position - me.forward * 2f + Vector3.up * 1.6f, me.position + Vector3.up * 0.2f); } }
                var b = T.Player.transform.position; In5.Hold(Key.W, false); b.y = a.y; speed = (b - a).magnitude / (Time.time - t0); sunk = sum / Mathf.Max(1, n); foot = low; yield return Go(0.6f);
                var mid = (a + b) * 0.5f; left = body.Pack.LooseDepth(mid.x, mid.z); var side = rm.Rot * Vector3.right; wide = 0f; for (float d = -1.5f; d <= 1.5f; d += 0.05f) { var q = mid + side * d; if (g.LooseDepth(q.x, q.z) < Deep * 0.93f) wide += 0.05f; }
                Say($"  {how}: {speed:0.00} m/s, sunk {sunk * 100f:0} cm, share {body.SinkShare:0.00}, effort {body.Effort:0.0}; the trail after one pass has {left * 100f:0} cm loose snow left, {wide * 100f:0} cm wide");
            }
            yield return Walk(1.5f, "boots", true); float vB = speed, sB = sunk, lB = left, wB = wide; yield return Walk(1.5f, "boots_own_trail", false); float vB2 = speed;

            // ---- at the bench ----
            if (!cs.BenchBuilt) { Give(CraftSlice.Metal, r.S.craftBenchMetal); for (int a = 0; a < 12 && !cs.BenchBuilt; a++) { var at = cs.BenchAt + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * 2.2f; at.y = r.GroundY(at.x, at.z); O.Move.Place(at, a * 30f + 180f); yield return Go(0.4f); inv.ByHand(1); yield return Go(0.4f); } yield return Go(1f); }
            Check22(cs.BenchBuilt, "FORCED metal and a place beside its spot: the bench stands"); while (Has("stick") > 0) inv.TakeOne("stick"); cs.OpenList(); yield return Go(0.4f); Check22(cs.ListOpen && cs.Rows == 3 && cs.Further(0)?.Name == "Snowshoes", $"the bench's list shows the snowshoes as its third recipe ({cs.Rows} rows)");
            yield return Click5(cs.MakeAtRow(2)); yield return Go(0.3f); Check22(!Snowshoes.I.Worn && cs.LastSaid.Contains("still needs"), $"MAKE without sticks is refused: '{cs.LastSaid}'");
            Give("stick", (int)S.costStick + 1); Give(CraftSlice.Cloth, (int)S.costCloth); yield return Go(0.4f); int s0 = Has("stick"), c0 = cs.Have(CraftSlice.Cloth); { var lc = cs.ListCanvas; var cam = Cam(); lc.renderMode = RenderMode.ScreenSpaceCamera; lc.worldCamera = cam; lc.planeDistance = 0.4f; Canvas.ForceUpdateCanvases(); ShoeStill("bench_list", Vector3.zero, Vector3.zero); lc.renderMode = RenderMode.ScreenSpaceOverlay; lc.worldCamera = null; Canvas.ForceUpdateCanvases(); }
            yield return Click5(cs.MakeAtRow(2)); yield return Go(0.3f); Check22(Snowshoes.I.Worn && Snowshoes.I.Left.gameObject.activeInHierarchy && Has("stick") == s0 - (int)S.costStick && cs.Have(CraftSlice.Cloth) == c0 - (int)S.costCloth, $"a click on MAKE: they are on his feet; it took {S.costStick:0} sticks and {S.costCloth:0} cloth ('{cs.LastSaid}')");
            int s1 = Has("stick"); Give("stick", (int)S.costStick); Give(CraftSlice.Cloth, (int)S.costCloth); s1 = Has("stick"); yield return Click5(cs.MakeAtRow(2)); yield return Go(0.3f); Check22(Has("stick") == s1, $"no second pair while he wears one: '{cs.LastSaid}'"); cs.CloseList(); yield return Go(0.3f);

            // ---- the other lane, in them ----
            yield return Walk(6.5f, "snowshoes", true); Check22(sunk < sB * 0.6f && speed > vB * 1.2f, $"in {Deep * 100f:0} cm of loose snow: sunk {sunk * 100f:0} cm against {sB * 100f:0} in boots, {speed:0.00} m/s against {vB:0.00}");
            Check22(left > lB && left < Deep && wide > wB, $"one pass packs less of the snow over a wider trail: {left * 100f:0} cm loose left against {lB * 100f:0}, {wide * 100f:0} cm wide against {wB * 100f:0}"); Check22(foot > -0.08f, $"the shoes stay on the snow they stand on: the lowest was {foot * 100f:0} cm from it");
            yield return Walk(1.5f, "snowshoes_on_boot_trail", false); Check22(speed >= vB2 * 0.97f, $"on the trail he packed in boots he is no slower in them: {speed:0.00} against {vB2:0.00} m/s");
            Snowshoes.I.TakeOff(); yield return Go(0.3f); Check22(body.GearKPa == 0f && body.TrackMul == 1f && body.SinkShare == 1f && !Snowshoes.I.Left.gameObject.activeSelf, "taken off, he sinks as in boots again");
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
