using System.Collections;
using System.IO;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.Hud;
using GE.Survival.Playground;
using GE.Survival.Playground.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // HAUL-WEIGHT-1, for the eye: felling, the loaded sledge, pulling and dragging uphill, the readout; white day, and one night set.
    // Played with keys; _play is the game's own camera with the HUD over it, _side a free camera. Needs the graphics card
    // (-batchmode WITHOUT -nographics); it opens no window. GE_HAUL_OUT = the folder the pictures go to.
    public static partial class LoopTools
    {
        public static void HaulStills() => GateGo(HaulStillsRun(), PlaygroundTools.ScenePath, () =>
        {
            System.Environment.SetEnvironmentVariable(HaulYard.OffKey, "on");
            PlaygroundTools.MakeScene();
        });

        static string hsTo;
        static Texture2D HsRead(RenderTexture rt)
        {
            RenderTexture.active = rt;
            var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            t.Apply();
            RenderTexture.active = null;
            return t;
        }
        // the game's camera, and the HUD laid over it (drawn on black and on white, so its own clearness is kept)
        static IEnumerator HsPlay(string name)
        {
            var cam = O.Valley.Camera.Cam;
            var hud = Object.FindAnyObjectByType<GameHud>();
            var ui = new GameObject("haul stills hud").AddComponent<Camera>();
            ui.enabled = false;
            ui.cullingMask = 1 << 5;
            ui.nearClipPlane = 0.1f;
            ui.fieldOfView = cam.fieldOfView;
            ui.clearFlags = CameraClearFlags.SolidColor;
            // WorldHud hands this camera to the HUD every frame
            LoopInventory.StillMode = true;
            LoopInventory.StillCam = ui;
            yield return Frames(4);
            var rt = RenderTexture.GetTemporary(1920, 1080, 24);
            var was = cam.targetTexture;
            int mask = cam.cullingMask;
            cam.cullingMask &= ~(1 << 5);
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = was;
            cam.cullingMask = mask;
            var world = HsRead(rt);
            var px = world.GetPixels();
            var on = new Color[2][];
            ui.targetTexture = rt;
            Canvas.ForceUpdateCanvases();
            for (int k = 0; k < 2; k++)
            {
                ui.backgroundColor = k == 0 ? Color.black : Color.white;
                ui.Render();
                var t = HsRead(rt);
                on[k] = t.GetPixels();
                Object.DestroyImmediate(t);
            }
            int drawn = 0;
            for (int i = 0; i < px.Length; i++)
            {
                var b = on[0][i];
                var w = on[1][i];
                float a = Mathf.Clamp01(1f - (w.r - b.r + w.g - b.g + w.b - b.b) / 3f);
                if (a < 0.002f) continue;
                drawn++;
                px[i] = new Color(b.r + px[i].r * (1f - a), b.g + px[i].g * (1f - a), b.b + px[i].b * (1f - a));
            }
            world.SetPixels(px);
            world.Apply();
            File.WriteAllBytes(Path.Combine(hsTo, name + "_play.png"), world.EncodeToPNG());
            Object.DestroyImmediate(world);
            ui.targetTexture = null;
            RenderTexture.ReleaseTemporary(rt);
            LoopInventory.StillMode = false;
            LoopInventory.StillCam = null;
            Object.DestroyImmediate(ui.gameObject);
            Debug.Log($"LOOPC still {name}_play: the HUD covers {drawn} px, its words '{hud.State.FireWords}', the screen {Screen.width} x {Screen.height}");
        }
        static void HsSide(string name, Vector3 look, Vector3 off)
        {
            var follow = O.Valley.Camera;
            var tr = follow.Cam.transform;
            var p = tr.position;
            var r = tr.rotation;
            var eye = look + off;
            eye.y = Mathf.Max(eye.y, O.Valley.Ground.SurfaceHeight(eye.x, eye.z) + 0.7f);
            DsPicture(Path.Combine(hsTo, name + "_side.png"), eye, look);
            tr.SetPositionAndRotation(p, r);
        }
        static IEnumerator HsLoad(LoopHaul h)
        {
            for (int i = 0; i < 9; i++)
            {
                var kind = i < 4 ? "trunk" : i < 7 ? "rock" : "ore";
                var p = kind == "trunk" ? HwPut(kind, 14f, 1f, h.TheSledge.At + Vector3.right * 1.3f) : HwPut(kind, kind == "rock" ? 24.5f : 20f, kind == "rock" ? 0.3f : 0.24f, h.TheSledge.At + Vector3.right * 1.3f);
                yield return null;
                if (!h.LoadPiece(p, out var no)) Debug.Log($"LOOPC stills: a {kind} was refused: {no}");
            }
        }
        // on a lane of the course: the rope in his hand, on the way up
        static IEnumerator HsUp(LoopHaul h, string lane, string name)
        {
            var p = HgLane(lane);
            p.From.z = 1f;
            var pl = O.Valley.Player;
            h.ClearSledge();
            O.Move.Place(p.From + Vector3.up * O.Valley.Ground.SurfaceHeight(p.From.x, p.From.z), 0f);
            yield return Seconds(1.5f);
            var back = p.From - p.Dir * 2.4f;
            back.y = O.Valley.Ground.SurfaceHeight(back.x, back.z);
            h.MakeSledge(back, 0f);
            yield return HsLoad(h);
            yield return HwAtSledge(h, true);
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            Check(h.Roped, $"{name}: the rope in his hand, {h.LoadKg:0} kg");
            var far = p.From + p.Dir * 20f;
            far.y = O.Valley.Ground.SurfaceHeight(far.x, far.z) + 1.4f;
            yield return GateInput.LookAt(O.Valley.Camera, far, 2f);
            GateInput.Hold(Key.W, true);
            yield return Seconds(4f);
            var watch = HandStart(h, null);
            yield return Seconds(4f);
            HandEnd(watch, name);
            if (HsScanning) yield return HsScan(h, name);
            else yield return HsPlay(name);
            var mid = (pl.transform.position + h.TheSledge.At) * 0.5f + Vector3.up * 0.7f;
            HsSide(name, mid, new Vector3(-4.6f, 0.9f, 0.6f));
            if (!HsScanning) yield return HsTry(h, name);
            if (!HsScanning) yield return HsCam(h, name, h.TheSledge.At + Vector3.up * 0.3f);
            GateInput.Hold(Key.W, false);
            yield return Seconds(0.5f);
            yield return GateInput.Tap(Key.Q);
            yield return Seconds(0.5f);
        }
        // what the wood's batch holds of the load, for when the sledge looks empty
        static void HsProbe(LoopHaul h, string when)
        {
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            object Of(object o, string n) => o.GetType().GetField(n, F)?.GetValue(o);
            var draw = (GE.Survival.FireScene.WoodDraw)W.DrawKey;
            var slots = (System.Collections.Generic.List<int>)Of(h, "loadSlots");
            var kinds = (sbyte[])Of(draw, "kindOf");
            var o2w = (float[])Of(draw, "o2w");
            var said = "";
            for (int i = 0; i < slots.Count; i++)
            {
                int s = slots[i];
                said += $" [{h.TheSledge.Load[i].Kind} slot {s} kind {kinds[s]} at {o2w[s * 12 + 9]:0.00} {o2w[s * 12 + 10]:0.00} {o2w[s * 12 + 11]:0.00}]";
            }
            Debug.Log($"LOOPC probe {when}: on {h.On}, can draw {W.CanDrawData}, same batch {Of(h, "drawnBy") == W.DrawKey}, changed {Of(h, "loadChanged")}, load {h.TheSledge.Load.Count}, shown {draw.Instances} of {draw.Slots}, gpu {Of(draw, "gpuCap")}, sledge at {h.TheSledge.At};{said}");
        }
        static IEnumerator HsSledge(LoopHaul h, Vector3 at, string name)
        {
            h.ClearSledge();
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
            O.Move.Place(at + Vector3.back * 3f, 0f);
            yield return Seconds(1f);
            h.MakeSledge(at, 0f);
            yield return HsLoad(h);
            yield return HwAtSledge(h, false);
            // the lines go by the real clock, the gate runs faster: an old one is waited out
            while (W.SayNow != "") yield return null;
            HsProbe(h, name);
            yield return HsPlay(name);
            HsSide(name, h.TheSledge.At + Vector3.up * 0.5f, new Vector3(-2.6f, 1.1f, 2.4f));
        }
        static IEnumerator HaulStillsRun()
        {
            HaulYard yard = null;
            PlaygroundWorld pw = null;
            float t0s = Time.time;
            while (Time.time - t0s < 120f)
            {
                pw = Object.FindAnyObjectByType<PlaygroundWorld>();
                yard = Object.FindAnyObjectByType<HaulYard>();
                if (W != null && W.Ready && I != null && I.Inv != null && pw && pw.Started && pw.Relaid >= 3 && yard && yard.Laid && Time.time - t0s > 6f) break;
                yield return null;
            }
            hsTo = System.Environment.GetEnvironmentVariable("GE_HAUL_OUT");
            Check(yard && yard.Laid && !string.IsNullOrEmpty(hsTo), $"haul stills: the yard is up, the folder is named ({hsTo})");
            if (!yard || !yard.Laid || string.IsNullOrEmpty(hsTo))
            {
                Done();
                yield break;
            }
            Directory.CreateDirectory(hsTo);
            HwPumpOn();
            Time.captureFramerate = 30;
            Object.FindAnyObjectByType<PlaygroundHost>().ShowReadout = false;
            DsLight(pw, false);
            yield return Seconds(60f);
            GateInput.Begin();
            yield return Frames(2);
            yield return GateInput.Click();
            yield return Seconds(0.5f);
            var h = W.GetComponent<LoopHaul>();
            var axe = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>();
            var pl = O.Valley.Player;

            bool haulOnly = System.Environment.GetEnvironmentVariable("GE_HAUL_ONLY") is "up" or "scan";
            var spot = W.CampAt + new Vector3(8f, 0f, -9f);
            if (haulOnly)
            {
                I.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999));
                yield return Frames(3);
                I.Inv.Selected = System.Array.FindIndex(I.Inv.Slots, s => s.Id == "axe");
                yield return Seconds(1f);
                goto hauling;
            }
            if (System.Environment.GetEnvironmentVariable("GE_HAUL_ONLY") == "sledge")
            {
                yield return HsSledge(h, W.CampAt + new Vector3(8f, 0f, -9f), "3_sledge");
                Time.captureFramerate = 0;
                Done();
                yield break;
            }

            // ===== 1. felling: at the cut, and the tree on its way down =====
            var tree = yard.ThinTree;
            yield return Walk(tree.At + new Vector3(0f, 0f, -1.1f), 0.25f, 90f);
            yield return Aim(tree.At + Vector3.up * 1.1f, 1f);
            I.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999));
            yield return Frames(3);
            I.Inv.Selected = System.Array.FindIndex(I.Inv.Slots, s => s.Id == "axe");
            yield return Seconds(1f);
            GateInput.Mouse(true);
            yield return Seconds(1.6f);
            yield return HsPlay("1_felling");
            HsSide("1_felling", tree.At + new Vector3(0f, 1.2f, -0.5f), new Vector3(3.6f, 0.5f, -0.8f));
            float until = Time.time + 240f;
            while (!tree.Falling && axe.Trees.Contains(tree) && Time.time < until) yield return null;
            GateInput.Mouse(false);
            yield return Seconds(1.1f);
            yield return HsPlay("2_tree_falls");
            HsSide("2_tree_falls", tree.At + new Vector3(0f, 1.6f, 0f), new Vector3(7f, 1f, -4f));
            while (axe.Trees.Contains(tree) && Time.time < until) yield return null;
            yield return Seconds(2f);

            // ===== 2. the loaded sledge and the readout, he looks at it =====
            yield return HsSledge(h, spot, "3_sledge");

            hauling:
            // ===== 3. pulling uphill, 10 and 20 degrees; dragging a stem up 10 =====
            yield return HsUp(h, "10 packed", "4_pull_up_10");
            yield return HsUp(h, "20 packed", "5_pull_up_20");
            var lane = HgLane("10 packed");
            lane.From.z = 1f;
            h.ClearSledge();
            var mid = lane.From - lane.Dir * 2.2f;
            mid.y = O.Valley.Ground.SurfaceHeight(mid.x, mid.z) + 0.2f;
            var stem = W.W.MakeOf("trunk", 26f, 3.2f, 0f, mid - lane.Dir * 1.6f, mid + lane.Dir * 1.6f);
            W.W.Pieces.Add(stem);
            W.PlaceAt(stem, mid, lane.Dir);
            var by = lane.From + new Vector3(0.9f, 0f, -0.8f);
            by.y = O.Valley.Ground.SurfaceHeight(by.x, by.z);
            O.Move.Place(by, 0f);
            yield return Seconds(2f);
            yield return Aim(stem.Mid + (stem.B.z > stem.A.z ? stem.B - stem.Mid : stem.A - stem.Mid) * 0.85f);
            yield return Frames(3);
            yield return GateInput.Tap(Key.F);
            yield return Frames(4);
            Check(W.Dragged == stem, "drag still: the stem in his hand");
            var up = lane.From + lane.Dir * 20f;
            up.y = O.Valley.Ground.SurfaceHeight(up.x, up.z) + 1.4f;
            yield return GateInput.LookAt(O.Valley.Camera, up, 2f);
            GateInput.Hold(Key.W, true);
            yield return Seconds(3f);
            var held = HandStart(h, stem);
            yield return Seconds(4f);
            HandEnd(held, "6_drag_up_10");
            if (HsScanning) yield return HsScan(h, "6_drag_up_10");
            else yield return HsPlay("6_drag_up_10");
            HsSide("6_drag_up_10", (pl.transform.position + stem.Mid) * 0.5f + Vector3.up * 0.7f, new Vector3(-4.6f, 0.9f, 0.6f));
            if (!HsScanning) yield return HsTry(h, "6_drag_up_10");
            if (!HsScanning) yield return HsCam(h, "6_drag_up_10", stem.Mid);
            GateInput.Hold(Key.W, false);
            yield return Seconds(0.5f);
            yield return GateInput.Tap(Key.Q);

            if (haulOnly)
            {
                Time.captureFramerate = 0;
                Done();
                yield break;
            }

            // ===== 4. at night, by a fire =====
            DsLight(pw, true);
            yield return DsFire(spot + new Vector3(-3.2f, 0f, 1.5f));
            yield return HsSledge(h, spot, "7_night_sledge");
            Time.captureFramerate = 0;
            Done();
        }
    }
}
