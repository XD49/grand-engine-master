using System.Collections;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Craft;
using GE.Survival.Fire;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // CRAFT-WEIGHT-1: crafting by weight in the playground, on real hauling, by real keys and clicks where the line says so.
    // What the gate lays itself is said in its line ("laid by the gate"). Stills go to GE_CRAFT_SHOTS (outside the commit).
    //   Unity -batchmode -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.CraftYardGate -logFile <log>
    public static partial class LoopTools
    {
        public static void CraftYardGate() => GateGo(CraftYardRun(), PlaygroundTools.ScenePath, () =>
        {
            GateInput.StopToTurn = true;
            System.Environment.SetEnvironmentVariable(HaulYard.OffKey, "on"); System.Environment.SetEnvironmentVariable(CraftYard.Key, "on");
            PlaygroundTools.MakeScene();
        });
        // the player's own view with the list and the sign on it (overlays are not drawn into a texture, so they hang before the camera for the still)
        static void CyShot(CraftYard y, string name)
        {
            string dir = System.Environment.GetEnvironmentVariable("GE_CRAFT_SHOTS"); if (string.IsNullOrEmpty(dir) || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            Directory.CreateDirectory(dir); var cam = O.Valley.Camera.Cam; const int Wd = 1600, Ht = 900; var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt;
            var cs = new[] { y.ListCanvas, y.SignCanvas }; foreach (var c in cs) if (c) { c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 0.4f; }
            Canvas.ForceUpdateCanvases(); cam.Render(); RenderTexture.active = rt; var t = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); t.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            foreach (var c in cs) if (c) { c.renderMode = RenderMode.ScreenSpaceOverlay; c.worldCamera = null; } Canvas.ForceUpdateCanvases();
            File.WriteAllBytes(Path.Combine(dir, name + ".png"), t.EncodeToPNG()); Object.DestroyImmediate(t); Debug.Log($"LOOPC still {name}");
        }
        static int CyRow(CraftYard y, string starts) { for (int i = 0; i < y.RowCount; i++) if (y.RowText(i).StartsWith(starts)) return i; return -1; }
        static string CyRows(CraftYard y) { string s = ""; for (int i = 0; i < y.RowCount; i++) s += (i > 0 ? " ; " : "") + y.RowText(i); return s; }
        static IEnumerator CyClick(CraftYard y, string starts) { yield return Frames(2); int i = CyRow(y, starts); if (i < 0) { Check(false, $"no row '{starts}' in the list: {CyRows(y)}"); yield break; } yield return GateInput.ClickOn(y.ButtonRt(i), null); yield return Frames(3); }
        static IEnumerator CyHand(CraftYard y)
        {
            yield return GateInput.Tap(Key.Tab); yield return Frames(4); var rt = I.ByHandRect(1); if (!rt) { Check(false, "the pack has no BENCH row to click"); yield break; }
            yield return GateInput.ClickOn(rt, null); yield return Frames(4);
        }
        static IEnumerator CyOpen(CraftYard y, Transform what, Vector3 side)
        {
            if (y.Open != CraftYard.ListOf.None) { yield return GateInput.Tap(Key.F); yield return Frames(4); }
            yield return Walk(what.TransformPoint(side), 0.3f, 90f); yield return Aim(what.position + Vector3.up * 0.8f, 1f); yield return Frames(4);
            if (!y.Aimed) { Check(false, $"the crosshair is not on {what.name} from {O.Valley.Player.transform.position}"); yield break; }
            yield return GateInput.Click(); yield return Frames(4);
        }

        // can he walk and look? Who holds his input is written down, so a stuck run names its cause and stops here
        static bool cyFree;
        static IEnumerator CyFree(CraftYard y, LoopHaul h, string when)
        {
            var pl = O.Valley.Player; var cam = O.Valley.Camera; var p0 = pl.transform.position; float yaw0 = cam.Yaw;
            GateInput.MoveDelta(new Vector2(300f, 0f)); yield return Frames(4); float turned = Mathf.Abs(Mathf.DeltaAngle(yaw0, cam.Yaw));
            GateInput.Hold(Key.S, true); yield return Seconds(1.2f); string kb = $"{Keyboard.current?.name} S {Keyboard.current?.sKey.isPressed}"; var mv = pl.Move; GateInput.Hold(Key.S, false); yield return Frames(3);
            float went = Flat(pl.transform.position - p0).magnitude; cyFree = turned > 1f && went > 0.3f; string ins = "";
            foreach (var wi in Object.FindObjectsByType<WalkerInput>(FindObjectsInactive.Include, FindObjectsSortMode.None)) ins += $"[{wi.name} on {wi.enabled} active {wi.isActiveAndEnabled} its player {(wi.Walker == pl ? "same" : "OTHER")} its camera {(wi.Cam == cam ? "same" : "OTHER")}]";
            Check(cyFree, $"{when}: he can look ({turned:0.0} deg) and walk ({went:0.00} m)");
            Debug.Log($"LOOPC who holds him: inputs {ins}; keys {kb}; walker move {mv}, enabled {pl.enabled}, held {pl.Held}, controller {pl.Controller.enabled}; pack shown {I.PackShown}, list {y.Open}; cursor {Cursor.lockState}, driven {CursorGate.Driven}; log in hands {(h.LogInHands != null)}, roped {h.Roped}, driving {(O.Move && O.Move.Current != null ? (!O.Move.Current.Done).ToString() : "none")}; time scale {Time.timeScale}, near him: {string.Join(", ", System.Linq.Enumerable.Select(Physics.OverlapSphere(pl.transform.position + Vector3.up, 0.9f, ~0, QueryTriggerInteraction.Ignore), c => c.name))}");
        }

        static IEnumerator CraftYardRun()
        {
            float t = Time.time; PlaygroundWorld pw = null; PlaygroundHost host = null; CraftYard y = null; HaulYard hy = null;
            while (Time.time - t < 120f)
            {
                pw = Object.FindAnyObjectByType<PlaygroundWorld>(); host = Object.FindAnyObjectByType<PlaygroundHost>(); y = Object.FindAnyObjectByType<CraftYard>(); hy = Object.FindAnyObjectByType<HaulYard>();
                if (W != null && W.Ready && I != null && I.Inv != null && pw && pw.Started && host && host.Ready && y && y.Laid && hy && hy.Laid && Time.time - t > 6f) break; yield return null;
            }
            if (!y || !y.Laid) { Check(false, "the craft yard did not come up"); Done(); yield break; }
            HwPumpOn(); var rig = W; var o = O; var h = rig.GetComponent<LoopHaul>(); Time.captureFramerate = 30; yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return Seconds(0.5f);
            float R = y.Book.Reach; var home = y.ScrapAt;
            Check(h.On && y.enabled && !y.Bench && !y.Saw && y.Book.BenchLevel == 1, "0: craft and weight are on, nothing is built, the bench level is 1");
            Check(HaulStock.KgNear("metal", home, R) > 35f && HaulStock.CountNear("cloth", y.FindsAt, 3f) == 5 && HaulStock.CountNear("coat", y.FindsAt, 3f) == 1, $"0: laid by the yard: {HaulStock.KgNear("metal", home, R):0.0} kg scrap, {HaulStock.CountNear("cloth", y.FindsAt, 3f)} cloth, {HaulStock.CountNear("coat", y.FindsAt, 3f)} coat");
            Check(I.Inv.CountOf("axe") == 0, "0: he starts without the axe: it is the first thing he makes");

            // ===== 1. by hand: Tab, the BENCH row, the list; the axe; the bench refused at 29 kg and made at 30 =====
            yield return Walk(home + new Vector3(1.5f, 0f, -2.6f), 0.4f, 120f);
            var me = o.Valley.Player.transform.position; HaulStock.Put("log", 14f, me + new Vector3(-2f, 0.3f, -1.5f)); HaulStock.Put("log", 15f, me + new Vector3(-2f, 0.3f, -2.2f)); HaulStock.PutItem("stick", 1, me + new Vector3(1.2f, 0f, -1f)); yield return Seconds(1f);
            yield return CyHand(y); Check(y.Open == CraftYard.ListOf.Hand, $"1: Tab, a click on BENCH: the by-hand list is open ({y.Open}): {CyRows(y)}");
            int b = CyRow(y, "BENCH"); Check(b >= 0 && y.RowText(b).Contains("[NOT YET]") && y.RowText(b).Contains("29 / 30 kg logs"), $"1: 29 kg of logs (laid by the gate): {(b >= 0 ? y.RowText(b) : "no row")}");
            yield return CyClick(y, "BENCH"); Check(!y.Bench && Mathf.Abs(HaulStock.KgNear("log", me, R) - 29f) < 0.05f, "1: a click on it builds nothing and takes nothing");
            yield return CyClick(y, "AXE"); Check(I.Inv.CountOf("axe") == 1, $"1: the axe is made by a click from a stick and rock: {I.Inv.CountOf("axe")} in the pack; the line says '{rig.SayNow}'");
            HaulStock.Put("log", 1f, me + new Vector3(-1.5f, 0.3f, -1f)); yield return Seconds(0.5f); float metal0 = HaulStock.KgNear("metal", me, R);
            yield return CyClick(y, "BENCH"); Check(y.Bench && HaulStock.KgNear("log", me, R) < 0.05f, $"1: 30 kg: a click builds the bench at {(y.Bench ? y.BenchAt.ToString() : "nowhere")}, logs left {HaulStock.KgNear("log", me, R):0.0} kg, scrap {metal0:0.0} -> {HaulStock.KgNear("metal", me, R):0.0} kg");
            if (!y.Bench) { Done(); yield break; }
            yield return CyFree(y, h, "after the bench is built"); if (!cyFree) { Done(); yield break; }

            // ===== 2. unlock: the cloth is brought home in the pack =====
            yield return CyOpen(y, y.Bench, new Vector3(0f, 0f, -1.7f)); Check(y.Open == CraftYard.ListOf.Bench && CyRow(y, "WARM CLOTHES") < 0, $"2: a click on the bench opens its list; warm clothes are not in it: {CyRows(y)}");
            yield return GateInput.Tap(Key.F); Check(y.Open == CraftYard.ListOf.None, "2: F closes the list"); int signs = y.Signs;
            for (int k = 0; k < 8 && I.Inv.CountOf("cloth") + I.Inv.CountOf("coat") < 6; k++)
            {   // whatever still lies there, one after the other, F on each
                Vector3 at = default; float best = 99f; foreach (var th in Object.FindObjectsByType<GE.Survival.Items.ItemThing>(FindObjectsSortMode.None)) if ((th.Id == "cloth" || th.Id == "coat") && (th.transform.position - o.Valley.Player.transform.position).magnitude < best) { best = (th.transform.position - o.Valley.Player.transform.position).magnitude; at = th.transform.position; }
                if (best > 90f) break; yield return Walk(Stop(at, 1.2f), 0.3f, 90f); yield return Aim(at, 1f); yield return Frames(3); yield return GateInput.Tap(Key.F); yield return Frames(6);
            }
            Check(I.Inv.CountOf("cloth") == 5 && I.Inv.CountOf("coat") == 1 && y.Signs == signs, $"2: picked up with F at the finds: {I.Inv.CountOf("cloth")} cloth, {I.Inv.CountOf("coat")} coat; no sign yet out there");
            yield return Walk(y.Bench.TransformPoint(new Vector3(0f, 0f, -2.4f)), 0.4f, 120f); yield return Aim(y.BenchAt + Vector3.up * 0.9f, 1f); yield return Seconds(1.2f);
            Check(y.Signs == signs + 1 && y.LastSign.Contains("Warm clothes"), $"2: home with the cloth: the sign '{y.LastSign}' ({y.Signs - signs})"); CyShot(y, "2_unlock_sign");
            yield return CyOpen(y, y.Bench, new Vector3(0f, 0f, -1.7f)); int c = CyRow(y, "WARM CLOTHES"); Check(c >= 0 && y.RowText(c).Contains("5 / 4 cloth"), $"2: the row: {(c >= 0 ? y.RowText(c) : "missing")}");
            yield return CyClick(y, "WARM CLOTHES"); Check(HaulStock.CountNear("clothes", y.BenchOut, 1f) == 1 && I.Inv.CountOf("cloth") == 1 && I.Inv.CountOf("coat") == 0, $"2: made by a click: the clothes lie at the bench's output point, {I.Inv.CountOf("cloth")} cloth left in the pack");
            yield return GateInput.Tap(Key.F); yield return Walk(Stop(y.BenchOut, 1.2f), 0.3f, 60f); yield return Aim(y.BenchOut + Vector3.up * 0.1f, 1f); yield return Frames(3); yield return GateInput.Tap(Key.F); yield return Frames(6);
            Check(I.Inv.CountOf("clothes") == 1, "2: F picks them up");

            // ===== 3. the sawing place, planks, level 2. The logs come on the sledge =====
            yield return Walk(home + new Vector3(7f, 0f, 3f), 0.5f, 120f); me = o.Valley.Player.transform.position; HaulStock.Put("log", 20f, me + new Vector3(2f, 0.3f, 0f)); HaulStock.Put("metal", 5f, me + new Vector3(1f, 0.3f, 1.5f)); yield return Seconds(1f);
            yield return CyHand(y); yield return CyClick(y, "SAWING PLACE"); Check(y.Saw, $"3: 20 kg logs + 5 kg scrap (laid by the gate) and the axe: the sawing place stands; '{rig.SayNow}'"); if (!y.Saw) { Done(); yield break; }
            var sledge = h.TheSledge; Check(sledge != null, "3: there is a sledge in the yard");
            if (sledge != null) { sledge.At = y.SawPlace.InAt + (y.SawPlace.InAt - y.SawPlace.OutAt).normalized * 1.3f; sledge.At.y = o.Valley.Ground.SurfaceHeight(sledge.At.x, sledge.At.z); if (sledge.Root) sledge.Root.position = sledge.At; for (int k = 0; k < 4; k++) { var p = HaulStock.Make(rig, "log", 13f, sledge.At + Vector3.up * 0.4f); yield return null; h.LoadPiece(p, out _); } }
            yield return Frames(5); float share = CraftNumbers.Get("craftw.sawing.share"), before = HaulStock.KgNear("log", y.SawPlace.InAt, 2f), plank = 0f; Check(before > 51f, $"3: {before:0.0} kg of logs on the sledge count at the saw's input point (sledge and logs set there by the gate)");
            for (int k = 0; k < 2; k++)
            {
                float l0 = HaulStock.KgNear("log", y.SawPlace.InAt, 2f), p0 = HaulStock.KgNear("plank", y.SawPlace.OutAt, 1.5f); yield return CyOpen(y, y.Saw, new Vector3(0f, 0f, -1.6f)); if (k == 0) CyShot(y, "3_sawing_place"); yield return CyClick(y, "SAW PLANKS");
                float took = l0 - HaulStock.KgNear("log", y.SawPlace.InAt, 2f); yield return Seconds(took * CraftNumbers.Get("craftw.sawing.s_per_kg") + 1f); float got = HaulStock.KgNear("plank", y.SawPlace.OutAt, 1.5f) - p0; plank += got;
                Check(took > 19.9f && Mathf.Abs(got - took * share) < 0.1f, $"3: sawing: {took:0.0} kg of logs taken off the sledge, {got:0.0} kg of planks at the output point (x {share})");
            }
            yield return GateInput.Tap(Key.F); if (y.Open != CraftYard.ListOf.None) y.CloseList();
            float moved = HaulStock.TakeKg("plank", plank - 0.01f, y.SawPlace.OutAt, 1.5f); signs = y.Signs; HaulStock.Put("plank", moved, y.BenchAt + y.Bench.TransformDirection(new Vector3(-1.8f, 0f, -1.2f)) + Vector3.up * 0.3f);
            if (sledge != null) { sledge.At = y.Bench.TransformPoint(new Vector3(-2.6f, 0f, 0.4f)); sledge.At.y = o.Valley.Ground.SurfaceHeight(sledge.At.x, sledge.At.z); if (sledge.Root) sledge.Root.position = sledge.At; }
            yield return CyOpen(y, y.Bench, new Vector3(0.2f, 0f, -1.7f)); yield return Seconds(1f); int l2 = CyRow(y, "BENCH, LEVEL 2"); Check(l2 >= 0 && y.Signs > signs, $"3: {moved:0.0} kg of planks at the bench (carried by the gate): '{y.LastSign}'; {(l2 >= 0 ? y.RowText(l2) : "no row")}");
            if (moved < 40f) { HaulStock.Put("plank", 40.2f - moved, y.BenchAt + y.Bench.TransformDirection(new Vector3(-1.8f, 0f, -0.6f)) + Vector3.up * 0.3f); yield return Seconds(0.6f); } CyShot(y, "1_bench_sledge_menu");
            yield return CyClick(y, "BENCH, LEVEL 2"); Check(y.Book.BenchLevel == 2, $"3: 40 kg of planks: the bench is level {y.Book.BenchLevel}; '{y.LastSign}'"); yield return GateInput.Tap(Key.F);

            // ===== 4. scrap into plate: a burning fire, then the bench =====
            var f = y.Bench.TransformPoint(new Vector3(4.5f, 0f, -3f)); f.y = o.Valley.Ground.SurfaceHeight(f.x, f.z);
            for (int k = 0; k < 4; k++) { var p = HwPut("stick", 4f, 0.8f, f + new Vector3(0f, 0f, 0.12f * k)); for (int s = 0; s < p.S.Length; s++) { p.S[s].Heat = 1f; p.S[s].S = SegState.Burning; } }
            HaulStock.Put("metal", 6f, f + new Vector3(1.1f, 0.3f, 0f)); HaulStock.Put("metal", 5f, f + new Vector3(-1.1f, 0.3f, 0f)); float tb = Time.time; while (Time.time - tb < 8f && y.Heating < 0f) yield return null;
            Check(y.Heating >= 0f, $"4: 11 kg of scrap by a burning fire (both laid by the gate): it heats by itself ({y.Heating:0.00})");
            yield return Walk(f + new Vector3(0f, 0f, -3f), 0.4f, 60f); tb = Time.time; while (Time.time - tb < 60f && HaulStock.KgNear("glow_scrap", f, 2f) < 1f) yield return null; float glow = HaulStock.KgNear("glow_scrap", f, 2f);
            Check(glow > 9.9f, $"4: after {Time.time - tb:0} s more it is {glow:0.0} kg of glowing scrap; '{rig.SayNow}'");
            float g = HaulStock.TakeKg("glow_scrap", glow - 0.01f, f, 2f); if (g > 0f) HaulStock.Put("glow_scrap", g, y.Bench.TransformPoint(new Vector3(1.2f, 0.3f, -1.3f)));
            yield return CyOpen(y, y.Bench, new Vector3(0.2f, 0f, -1.7f)); yield return Seconds(0.6f); float plate0 = HaulStock.KgNear("plate", y.BenchOut, 1.5f); CyShot(y, "4_plate_step"); yield return CyClick(y, "HAMMER PLATE"); yield return Seconds(g * CraftNumbers.Get("craftw.hammering.s_per_kg") + 1f);
            float pl8 = HaulStock.KgNear("plate", y.BenchOut, 1.5f) - plate0; Check(Mathf.Abs(pl8 - g * CraftNumbers.Get("craftw.hammering.share")) < 0.1f, $"4: hammered at the bench: {g:0.0} kg glowing scrap gives {pl8:0.0} kg of plate at the output point");
            yield return GateInput.Tap(Key.F); yield return Aim(y.BenchOut + Vector3.up * 0.1f, 1f); yield return Seconds(0.4f); CyShot(y, "4b_plate_made"); yield return CyOpen(y, y.Bench, new Vector3(0.2f, 0f, -1.7f)); // the plate is seen with the list closed

            // ===== 5. ammo from plate, as a box =====
            HaulStock.PutItem("powder", 1, y.Bench.TransformPoint(new Vector3(-1f, 0f, -1.5f))); yield return Seconds(1.2f); yield return CyClick(y, "RIFLE AMMO");
            Check(HaulStock.CountNear("ammo_box", y.BenchOut, 1f) == 1 && Mathf.Abs(HaulStock.KgNear("plate", y.BenchAt, R) - (pl8 - 2f)) < 0.1f, $"5: a powder tin (laid by the gate): ammo appears and is made: one box at the output point, {HaulStock.KgNear("plate", y.BenchAt, R):0.0} kg of plate left");
            Check(!CyRows(y).Contains("no row"), $"5: the bench's list at the end: {CyRows(y)}"); yield return GateInput.Tap(Key.F);
            Done();
        }
    }
}
