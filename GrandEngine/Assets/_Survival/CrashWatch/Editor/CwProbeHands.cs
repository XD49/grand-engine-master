using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // FINGERS65-1 (Coder 5): the five-finger hand on the rifle, the axe, the shovel and the injector, in the crash world. Not a pass or fail run: numbers and stills.
    // -cw31 -cw38 -cwHands -cwSeed 1 -cwHandsOut <folder> [-cwHandsRows <hand_grips.csv>], started through MixPlayTools.F65Any (F65=old is today's body).
    // Without rows the hands are as the game puts them; wrists.json tells where each wrist is on the thing (tools/anim/fingers65/grip_fit.py reads it).
    // FORCED and said in the lines: noon, calm, no machines, the flat place, the things given, the buttons, a stand-in injector (the game has no model of it).
    public static partial class CwProbe
    {
        static bool CwHands => Arg("-cwHands");

        static string Num(float f) => f.ToString("0.#####", CultureInfo.InvariantCulture);
        static string V3(Vector3 v) => $"[{Num(v.x)},{Num(v.y)},{Num(v.z)}]";
        static string Q4(Quaternion q) => $"[{Num(q.x)},{Num(q.y)},{Num(q.z)},{Num(q.w)}]";

        static IEnumerator HandsRun()
        {
            string dir = ArgAfter("-cwHandsOut"), rows = Arg("-cwHandsRows") ? ArgAfter("-cwHandsRows") : null; Directory.CreateDirectory(dir);
            Say($"=== HANDS, seed {T.Seed}, rows {rows ?? "none"} ===");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; }
            CrashWatchPatrol.ProbeHold = true; O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true; O.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); Time.captureFramerate = 60; In5.Begin(); yield return SnowGo(2f);
            var who = Players.Local; var mix = who ? who.GetComponentInChildren<MixBody>() : null; var pat = CrashWatchPatrol.I; var r = CrashWatchRig.I; var room = new TightRoom { Name = "the flat place", File = "hands", Nx = 9, Nz = 14 };
            bool ok = mix && mix.Anim && pat && TightFind(room, r.WakeAt, r.HullFireAt, new List<Vector3>()); Check22(ok, "his body and a flat free place"); if (!ok) { In5.End(); yield break; }
            Transform B(HumanBodyBones b) => mix.Anim.GetBoneTransform(b); bool five = B(HumanBodyBones.LeftRingProximal); Say($"  the body has {(five ? "five fingers" : "the grey mitten")}");
            HandGrips g = null;
            if (five)
            {   // today's wrist places: the hand's frame as the two-finger hand gives it
                void Put(string n, Vector3 v) => typeof(MixBody).GetField(n, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(mix, v);
                var was = UnityEngine.Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Survival/Anim/Mix/Mannequin_v03.prefab")).GetComponent<Animator>(); var hl = was.GetBoneTransform(HumanBodyBones.LeftHand); var hr = was.GetBoneTransform(HumanBodyBones.RightHand);
                Put("knuckleL", hl.InverseTransformPoint(was.GetBoneTransform(HumanBodyBones.LeftIndexProximal).position)); Put("fingerL", Vector3.up); Put("palmL", Vector3.forward); Put("foldL", hl.InverseTransformPoint(was.GetBoneTransform(HumanBodyBones.LeftIndexIntermediate).position));
                Put("knuckleR", hr.InverseTransformPoint(was.GetBoneTransform(HumanBodyBones.RightIndexProximal).position)); Put("fingerR", Vector3.up); Put("palmR", Vector3.forward); UnityEngine.Object.Destroy(was.gameObject);
                if (rows != null) { g = mix.gameObject.AddComponent<HandGrips>(); g.Load(rows); Check22(g.Bind(mix.Anim, UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Survival/Anim/Mix/_Fingers65/body65.prefab")), "the rows are bound to five fingers on each hand"); Check22(g.Rows > 0, $"the table gave {g.Rows} rows"); }
            }
            void Hold(string left, string right, Transform tl, Transform tr) { if (!g) return; g.Left.Item = left; g.Right.Item = right; g.Left.Thing = tl; g.Right.Thing = tr; }

            var told = new List<string>(); var boxes = new Dictionary<string, string>();
            void Tell(string item, string pose, Transform thing)
            {
                string Twist(HumanBodyBones b) => g == null || !g.Ready ? "" : ",\"twist\":" + Num(HandGrips.TwistOf(b == HumanBodyBones.LeftHand ? g.Left : g.Right));
                string Wrist(HumanBodyBones b) { var h = B(b); return $"{{\"p\":{V3(Quaternion.Inverse(thing.rotation) * (h.position - thing.position))},\"q\":{Q4(Quaternion.Inverse(thing.rotation) * h.rotation)},\"bend\":{Num(Vector3.Angle(h.position - h.parent.position, h.up))}{Twist(b)}}}"; }
                if (!boxes.ContainsKey(item)) boxes[item] = "[" + string.Join(",", thing.GetComponentsInChildren<MeshRenderer>().Where(m => m.enabled && m.gameObject.activeInHierarchy && !m.name.StartsWith("Quad")).Select(m => { var t = m.transform; var q = Quaternion.Inverse(thing.rotation); return $"[\"{m.name}\",{V3(q * (t.position - thing.position))},{V3(t.lossyScale)},{Q4(q * t.rotation)}]"; })) + "]";
                told.Add($"{{\"item\":\"{item}\",\"pose\":\"{pose}\",\"left\":{Wrist(HumanBodyBones.LeftHand)},\"right\":{Wrist(HumanBodyBones.RightHand)}}}");
            }
            // the game's lens, close by: from = a way in the body's own axes
            void Near(string name, Vector3 at, Vector3 from, float dist)
            {
                var cam = Cam(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; float n0 = cam.nearClipPlane, v0 = cam.fieldOfView; cam.nearClipPlane = 0.05f; cam.fieldOfView = 40f;
                var p = at + mix.transform.rotation * from.normalized * dist; cam.transform.SetPositionAndRotation(p, Quaternion.LookRotation(at - p)); LookShot(1280, 720, Path.Combine(dir, name + ".png")); cam.transform.SetPositionAndRotation(p0, r0); cam.nearClipPlane = n0; cam.fieldOfView = v0;
            }
            Vector3 Palm(bool l) => Vector3.Lerp(B(l ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand).position, B(l ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal).position, 0.9f);
            void Hands(string n, bool two = true) { if (two) { Near(n + "_L1", Palm(true), new Vector3(-1f, 0.25f, 0.7f), 0.7f); Near(n + "_L2", Palm(true), new Vector3(0.9f, 0.35f, 0.9f), 0.7f); } Near(n + "_R1", Palm(false), new Vector3(1f, 0.15f, 0.5f), 0.7f); Near(n + "_R2", Palm(false), new Vector3(-0.8f, 0.3f, 0.9f), 0.7f); Near(n + "_body", mix.transform.position + Vector3.up * 1.15f, new Vector3(0.5f, 0.15f, 1f), 2.6f); }
            IEnumerator Stand() { T.Player.Teleport(room.At(4f, 7f) + Vector3.up * 0.3f, room.Yaw); T.Camera.Yaw = room.Yaw; T.Camera.Pitch = 8f; T.Camera.ResetClip(); yield return SnowGo(2f); }
            var inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); void Take(string id) { inv.Inv.Selected = Array.FindIndex(inv.Inv.Slots, s => s.Id == id); }
            void Give(string id, object what) { if (inv.Inv.CountOf(id) == 0) inv.Inv.Add(id, what); int at = Array.FindIndex(inv.Inv.Slots, s => s.Id == id); if (at >= inv.Inv.BarSlots) { int to = Array.FindIndex(inv.Inv.Slots, s => string.IsNullOrEmpty(s.Id)); var k = inv.Inv.Slots[to]; inv.Inv.Slots[to] = inv.Inv.Slots[at]; inv.Inv.Slots[at] = k; } }
            Say("  FORCED: noon, calm, no machines, set down on a flat place, 60 frames a second, the things given to him");

            // ---- the axe ----
            var grip = UnityEngine.Object.FindAnyObjectByType<LoopGrip>(); var sw = UnityEngine.Object.FindAnyObjectByType<LoopSwing>(); var lc = UnityEngine.Object.FindAnyObjectByType<LoopCraft>();
            Transform Dig(string n) => typeof(Dig2Rig).GetField(n, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(O.Dig) as Transform;
            yield return Stand(); Give("axe", LoopCraft.NewAxe()); Take("axe"); yield return SnowGo(0.2f); var pick = Dig("pick"); Hold("", "axe", null, pick); yield return SnowGo(0.5f);
            Check22(lc.AxeInHand && pick && pick.gameObject.activeInHierarchy, $"the axe in his hand (palm to handle {grip.PalmCm:0.0} cm)"); Tell("axe", "rest", pick); Hands("axe_rest", false);
            var wood = UnityEngine.Object.FindAnyObjectByType<WoodAxe>(); WoodAxe.Standing tree = null; float near = 1e9f; foreach (var t in wood.Trees) { if (t.Falling || !t.Go || t.Burnt) continue; float m = (t.At - mix.transform.position).magnitude; if (m < near) { near = m; tree = t; } }
            foreach (bool side in new[] { true, false })
            {
                string nm = side ? "axe_side" : "axe_over"; Vector3 by; float yaw;
                if (side) { var w = mix.transform.position - tree.At; w.y = 0f; by = tree.At + w.normalized * 1.3f; yaw = Quaternion.LookRotation(-w).eulerAngles.y; by.y = r.GroundY(by.x, by.z); }
                else { by = room.At(4f, 7f); yaw = room.Yaw; var at = by + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 1.3f; var ax = Quaternion.Euler(0f, yaw, 0f) * Vector3.right; at.y = T.Player.Ground.SurfaceHeight(at.x, at.z) + 0.1f; var fire = UnityEngine.Object.FindAnyObjectByType<WoodFireRig>(); var lg = fire.W.MakeOf("log", 22f, 2f, 0.2f, at - ax, at + ax); fire.W.Pieces.Add(lg); fire.PlaceAt(lg, at, ax); }
                T.Player.Teleport(by + Vector3.up * 0.1f, yaw); T.Camera.Yaw = yaw; T.Camera.Pitch = side ? 5f : 32f; T.Camera.ResetClip(); Hold("axe_two", "axe_two", pick, pick); yield return SnowGo(1.5f);
                lc.GateChop = true; float until = Time.time + 6f, last = -1f; int n = 0; bool top = false, hit = false;
                while (Time.time < until && n < 2)
                {
                    TightKeep(); In5.Tick(); yield return null; float t = sw.SwingT; if (t < 0f) continue; if (t < last) { n++; } last = t; if (n != 1) continue; // the second blow: the first has the quick draw
                    Tell(nm, $"{t / Mathf.Max(0.01f, sw.SwingUp + sw.SwingStrike + sw.SwingBack):0.000}", pick);
                    if (!top && t >= sw.SwingUp * 0.85f) { top = true; Hands(nm + "_top"); } if (!hit && t >= sw.SwingUp + sw.SwingStrike) { hit = true; Hands(nm + "_hit"); }
                }
                lc.GateChop = false; yield return SnowGo(1.2f); Check22(top && hit, $"{nm}: a blow's top and hit drawn (the clip's swing {sw.ClipSwing})");
            }

            // ---- the shovel ----
            yield return Stand(); Give("shovel", "shovel"); Take("shovel"); yield return SnowGo(0.3f); var shovel = Dig("shovel"); Hold("shovel", "shovel", shovel, shovel); yield return SnowGo(0.7f);
            if (ShovelTool.InHand && shovel) { Tell("shovel", "rest", shovel); Hands("shovel_rest"); T.Camera.Pitch = 35f; ShovelTool.GateHold = true; for (int i = 0; i < 60; i++) { In5.Tick(); TightKeep(); yield return null; if (i % 6 == 0) Tell("shovel", $"{i}", shovel); if (i == 24) Hands("shovel_scoop"); } ShovelTool.GateHold = false; yield return SnowGo(1f); }
            Check22(ShovelTool.InHand, $"the shovel in his hands (further hand {grip.ShovelHandCm:0.0} cm from the handle)");

            // ---- the rifle, then the injector beside it ----
            inv.Inv.Selected = -1; Hold("", "", null, null); T.Player.Teleport(pat.RifleAt + Vector3.up * 0.1f, 0f); yield return SnowGo(0.6f); Check22(pat.TakeRifle(), "FORCED: set down at the lying rifle, the game's own TakeRifle"); yield return SnowGo(1f);
            if (WearRule.ByHand && inv.Worn?.Gear != null) { int at = Array.FindIndex(inv.Inv.Slots, s => s.Id == "rifle"); if (at >= 0) inv.Worn.Gear.Act(at, out _); } yield return SnowGo(1.5f);
            yield return Stand(); var gun = UnityEngine.Object.FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>(); var held = gun.Held; Hold("rifle", "rifle", held, held); yield return SnowGo(1f);
            Check22(!mix.RifleStowed && held, "the rifle is in his hands"); Tell("rifle", "ready", held); Hands("rifle_ready");
            GE.Survival.Loop.GunPlay.LoopGun.GateAim = true; yield return SnowGo(1.2f); Tell("rifle", "aim", held); Hands("rifle_aim"); GE.Survival.Loop.GunPlay.LoopGun.GateAim = false; yield return SnowGo(0.8f);
            In5.Hold(UnityEngine.InputSystem.Key.W, true); In5.Hold(UnityEngine.InputSystem.Key.LeftShift, true); yield return SnowGo(0.9f); Tell("rifle", "run", held); Hands("rifle_run"); In5.Hold(UnityEngine.InputSystem.Key.LeftShift, false); In5.Hold(UnityEngine.InputSystem.Key.W, false); yield return SnowGo(1f);
            var tube = new GameObject("injector stand-in").transform; tube.SetParent(mix.ActHand, false);
            void Part(string n, PrimitiveType k, Vector3 at, Vector3 size, Color c) { var q = GameObject.CreatePrimitive(k); q.name = n; UnityEngine.Object.Destroy(q.GetComponent<Collider>()); q.transform.SetParent(tube, false); q.transform.localPosition = at; q.transform.localScale = size; q.GetComponent<Renderer>().material.color = c; }
            Part("barrel", PrimitiveType.Cube, Vector3.zero, new Vector3(0.028f, 0.028f, 0.13f), new Color(0.75f, 0.72f, 0.62f)); Part("needle", PrimitiveType.Cube, new Vector3(0f, 0f, 0.085f), new Vector3(0.006f, 0.006f, 0.04f), Color.grey);
            Check22(mix.Act(ArmAct.Inject), "the injector movement starts"); Hold("injector", "rifle", tube, held); bool jab = false; float tu = Time.time + 4f;
            while (Time.time < tu && mix.Acting == ArmAct.Inject) { In5.Tick(); TightKeep(); yield return null; if (!jab && mix.ActU >= mix.Settings.act.jabAt) { jab = true; Tell("injector", "jab", tube); Near("injector_jab_L1", Palm(true), new Vector3(-0.3f, 0.2f, 1f), 0.7f); Near("injector_jab_L2", Palm(true), new Vector3(-1f, 0.3f, 0.5f), 0.7f); Near("injector_jab_body", mix.transform.position + Vector3.up * 1.15f, new Vector3(-0.3f, 0.15f, 1f), 2.2f); } }
            Hold("rifle", "rifle", held, held); tube.gameObject.SetActive(false); yield return SnowGo(1f); Hands("rifle_after"); Check22(jab, "the jab was drawn");

            File.WriteAllText(Path.Combine(dir, "wrists.json"), "{\"boxes\":{" + string.Join(",", boxes.Select(b => $"\"{b.Key}\":{b.Value}")) + "},\n\"poses\":[" + string.Join(",\n", told) + "]}"); Say($"  {told.Count} wrist poses written");
            In5.End(); Time.captureFramerate = 0;
        }
    }
}
