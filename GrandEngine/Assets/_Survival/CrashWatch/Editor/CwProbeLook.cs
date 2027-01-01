using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // LOOK-AT-1 (Coder 5): the outlined thing and the thing the key acts on are one. -cw31 -cw38 -cwLook -cwSeed 1, with look.aim_outline,1,
    // gear.storage_box,1 and craft.slice,1 in the -mySwitches file. -cwLookSheet: the pictures for the director. -cwLookCost: the frame time.
    // What a press did is read from the world (what is gone, what the box holds, how often a tree was struck), not from what the parts say.
    // FORCED and said in the lines: noon, calm, no machines, the pile, his place, what is in his hand.
    public static partial class CwProbe
    {
        static bool CwLook => Arg("-cwLook");
        static readonly List<(WillAct.Key on, UnityEngine.Object by, object what, List<WillAct.Thing> said)> lookDid = new List<(WillAct.Key, UnityEngine.Object, object, List<WillAct.Thing>)>();

        // one picture of what he sees now, small; the outline is drawn into it or not
        static Color32[] LookShot(int w, int h, string file = null)
        {
            var cam = Cam(); var old = cam.targetTexture; var rt = RenderTexture.GetTemporary(w, h, 24);
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            if (file != null) File.WriteAllBytes(file, tex.EncodeToPNG());
            var px = tex.GetPixels32(); UnityEngine.Object.Destroy(tex); return px;
        }
        // what F is for: the arbiter's winner, and beside it what the parts that still read the key say in this frame. Two are a fault
        static List<WillAct.Thing> Told()
        {
            var l = new List<WillAct.Thing>();
            if (FPick.Shown.What != null) l.Add(FPick.Shown);
            foreach (var t in WillAct.Said) if (t.On == WillAct.Key.Axe || !ReferenceEquals(t.What, FPick.Shown.What)) l.Add(t);
            return l;
        }
        static int LookDiff(Color32[] a, Color32[] b) { int n = 0; for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 24) n++; return n; }
        // pixels the outline changes: the same frame with it and without
        static int LookLine(out int noise)
        {
            var with = LookShot(1280, 720); WillAct.SwitchOn = false; var hold = FPick.Shown; FPick.Shown = default;
            var without = LookShot(1280, 720); var again = LookShot(1280, 720); FPick.Shown = hold; WillAct.SwitchOn = true;
            noise = LookDiff(without, again); return LookDiff(with, without);
        }

        /// <summary>The rule, on what was said, drawn and done. Empty: it holds</summary>
        static string LookFault(WillAct.Key on, List<WillAct.Thing> said, object drawn, List<object> did, HashSet<object> mayBeSilent)
        {
            var mine = said.FindAll(t => t.On == on);
            if (mine.Count > 1) return $"{mine.Count} parts say the same key";
            object s = mine.Count == 1 ? mine[0].What : null;
            if (did.Count > 1) return $"one press did {did.Count} things";
            if (s != null && drawn != null && !ReferenceEquals(drawn, s) && on == WillAct.Key.F) return "the outline is on another thing than was said";
            if (did.Count == 1 && s != null && !ReferenceEquals(did[0], s)) return "outlined one thing, acted on another";
            if (did.Count == 1 && s == null && !mayBeSilent.Contains(did[0])) return "acted on a thing with no outline";
            return "";
        }

        static IEnumerator LookRun()
        {
            var r = CrashWatchRig.I;
            Say($"=== LOOK-AT-1, seed {T.Seed}, the switch {(WillAct.SwitchOn ? "on" : "off")} ===");
            float tw = Time.realtimeSinceStartup;
            while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null;
            CrashWatchPatrol.ProbeHold = true;
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 12f)); O.Clock.Paused = true;
            O.Snow.SetWeatherNow(WeatherKind.Calm);
            Time.captureFramerate = 30; In5.Begin();
            LoopInventory inv = null; tw = Time.realtimeSinceStartup;
            while ((!inv || inv.Inv == null || !CraftSlice.I || !CraftSlice.I.Laid) && Time.realtimeSinceStartup - tw < 90f)
            {
                yield return null;
                if (!inv) inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>();
            }
            var cs = CraftSlice.I; var fire = UnityEngine.Object.FindAnyObjectByType<WoodFireRig>(); var axe = UnityEngine.Object.FindAnyObjectByType<WoodAxe>(); var items = UnityEngine.Object.FindAnyObjectByType<ItemsRig>();
            if (!WillAct.SwitchOn && Arg("-cwLookPlain")) yield return LookPlain(inv, fire); // JOINT-16 (the Lead 1 Jan): what he plays with the row off
            if (!WillAct.SwitchOn)
            {
                Check22(!AimOutline.I && WillAct.Said.Count == 0, "off: no outline exists and nothing is told");
                In5.End(); Time.captureFramerate = 0; yield break;
            }
            var S = StorageBoxes.I;
            Check22(inv && cs && fire && axe && items && S && AimOutline.I, "the pack, the finds, the fire, the axe, the items, the box and the outline are there");
            if (!inv || !cs || !fire || !axe || !items || !S || !AimOutline.I) { In5.End(); yield break; }
            Say($"  JOINT-16 (jm1: a stop after this line): time scale {Time.timeScale}, game time {Time.time:0.0} s, the cursor {(UnityEngine.Cursor.lockState)}, keys dead {CrashWatchRestart.KeysDead}");
            yield return ShovelGo(1f);
            Say($"  JOINT-16: the first second of game time went by");
            if (Arg("-cwLookCost")) { yield return LookCost(axe); In5.End(); Time.captureFramerate = 0; yield break; }
            if (Arg("-cwLookSheet")) { yield return LookSheet(fire, items, S, inv); In5.End(); Time.captureFramerate = 0; yield break; }
            WillAct.OnDid = (on, by, what) => lookDid.Add((on, by, what, Told()));

            // ---- the pile: in front of him from left to right a stick, scrap metal, the box with scrap at its foot, a stone, a stick ----
            var me = T.Player.transform; var home = me.position; float yaw = me.eulerAngles.y;
            Vector3 At(float deg, float m) { var q = home + Quaternion.Euler(0f, yaw + deg, 0f) * Vector3.forward * m; q.y = r.GroundY(q.x, q.z); return q; }
            var foot = At(0f, 1.7f); var box = S.Build(foot, yaw); int laid = 0;
            var ids = new HashSet<object>(); var names = new Dictionary<object, string>(); var spots = new (string name, float deg, float m, object now)[]
                { ("stick 1", -75f, 1.4f, null), ("scrap 1", -45f, 1.4f, null), ("scrap at the box", -20f, 1.15f, null), ("stone", 40f, 1.3f, null), ("stick 2", 70f, 1.4f, null) };
            bool There(object o) => o is WoodPiece w ? fire.W.Pieces.Contains(w) : o is ItemThing th ? th : o is int[] i && !cs.Pieces[i[0]].Gone;
            void Lay()
            {
                for (int k = 0; k < spots.Length; k++)
                {
                    if (spots[k].now != null && There(spots[k].now)) continue;
                    var q = At(spots[k].deg, spots[k].m); object o;
                    if (spots[k].name.StartsWith("stick")) { var p = fire.W.Make("stick", 0.1f, q, q + Vector3.right * 0.5f); fire.W.Pieces.Add(p); fire.PlaceAt(p, q, me.right); o = p; }
                    else if (spots[k].name.StartsWith("scrap")) o = new[] { cs.LayOne(0, q, 20f) };
                    else o = items.SetByHand("cobble", q, 0f, 900000 + laid++);
                    spots[k].now = o; names[o] = spots[k].name;
                }
            }
            string Name(object o) => o == null ? "nothing" : ReferenceEquals(o, box) ? "the box" : names.TryGetValue(o, out var n) ? n : o.ToString();
            Say("  FORCED: the box and five things laid round him; laid again as he takes them; metal in his hand");
            Say("  NOT YET SAYING what F will act on: the sleeper and its core, the hammer, the fire for a stick in his hand. Every other press with no outline is a red");
            const string M = CraftSlice.Metal; var outlined = new HashSet<string>(); int presses = 0, boxOutlined = 0, silent = 0, none = 0; var faults = new Dictionary<string, int>(); var first = new Dictionary<string, string>();
            string trace = ""; var axeLies = inv.Bundles.Count > 0 ? inv.Bundles[0] : null; if (axeLies != null) names[axeLies] = "his axe in the snow";
            for (int turn = 0; turn < 2; turn++)
            for (float deg = -100f; deg <= 100f; deg += 5f)
            {
                foreach (var s in inv.Inv.Slots) while (!s.Empty && (s.Id == M || s.Id == "stick" || s.Id == "cobble")) inv.TakeOne(s.Id);
                while (box.Inside.CountOf(M) > 0) S.TakeOne(M, box.At);
                Lay(); inv.Inv.Add(M, M); int slot = -1; for (int i = 0; i < inv.Inv.Size; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Id == M) slot = i;
                inv.Inv.Selected = slot; me.position = home; float d = deg;
                T.Camera.Yaw = yaw + d; T.Camera.Pitch = turn == 0 ? 28f : 12f; yield return ShovelGo(0.3f);
                // what is said and drawn, with the crosshair at rest
                var said = Told(); LookShot(320, 180);
                object drawn = AimOutline.I.DrawnFrame == Time.frameCount ? AimOutline.I.Drawn : null;
                if (said.Count == 0 && drawn != null) { Fault("an outline with nothing said"); }
                if (said.Count > 0 && drawn == null) { Fault("said, and no outline"); }
                var before = new List<object>(); foreach (var s in spots) before.Add(s.now); int inBox = box.Inside.CountOf(M); lookDid.Clear();
                yield return Tap5(Key.F); yield return ShovelGo(0.15f); presses++;
                var did = new List<object>(); if (box.Inside.CountOf(M) != inBox) did.Add(box); foreach (var o in before) if (!There(o)) did.Add(o is int[] && lookDid.Count == 1 && ReferenceEquals(lookDid[0].by, cs) ? lookDid[0].what : o); // a find is a number in a list: its object is the one the finds tell
                if (axeLies != null && !inv.Bundles.Contains(axeLies)) { did.Add(axeLies); axeLies = null; }
                trace += $" {deg:0}:{(said.Count == 0 ? "-" : Name(said[0].What))}"; if (deg == 100f) { Say($"  pitch {T.Camera.Pitch:0}, what is outlined at each angle:{trace}"); trace = ""; }
                string why = LookFault(WillAct.Key.F, said, drawn, did, ids);
                if (why == "" && lookDid.Count == 1 && !(lookDid[0].said.Count == 1 && ReferenceEquals(lookDid[0].said[0].What, lookDid[0].what))) why = "in the frame of the press another thing was said";
                if (why != "") Fault(why + ": outlined " + (said.Count > 0 ? Name(said[0].What) : "nothing") + ", it did " + string.Join(" and ", did.ConvertAll(Name)));
                if (said.Count == 1 && ReferenceEquals(said[0].What, box)) boxOutlined++; if (said.Count == 1) outlined.Add(Name(said[0].What));
                if (did.Count == 1 && said.Count == 0) silent++; if (did.Count == 0 && said.Count == 0) none++;
                void Fault(string f) { faults.TryGetValue(f, out int n); faults[f] = n + 1; if (n == 0) first[f] = $"{d:0} deg, pitch {T.Camera.Pitch:0}"; }
            }
            Say($"  {presses} presses of F over the pile: the box outlined {boxOutlined} times; outlined at all: {string.Join(", ", outlined)}; {silent} presses by parts that say nothing yet, {none} on nothing");
            foreach (var f in faults) Say($"  FAULT {f.Value} times, first at {first[f.Key]}: {f.Key}");
            Check22(boxOutlined > 5 && faults.Count == 0, $"F: the outlined thing is the thing it acts on, and one press does one thing ({faults.Count} kinds of fault)");
            // the crosshair right on each of them
            inv.Inv.Selected = -1; Lay();
            me.position = home; yield return ShovelLook(() => ((ItemThing)spots[3].now).transform.position);
            Check22(ReferenceEquals(FPick.What, spots[3].now), $"the box beside a stone, the crosshair right on the stone: F and the outline are for {Name(FPick.What)}");
            foreach (int k in new[] { 0, 4 })
            {
                var o = spots[k].now; me.position = home;
                yield return PackPress(spots[k].name + ", looked at", o, () => o is WoodPiece w ? w.Mid : ((ItemThing)o).transform.position, () => !There(o));
            }
            // the check itself: it must go red
            var two = new List<WillAct.Thing> { new WillAct.Thing(WillAct.Key.F, S, box, box.Root, default, default, 0f), new WillAct.Thing(WillAct.Key.F, inv, spots[0].now, box.Root, default, default, 0f) };
            Check22(LookFault(WillAct.Key.F, two, box, new List<object> { box }, ids) != "" && LookFault(WillAct.Key.F, two.GetRange(0, 1), box, new List<object> { spots[0].now }, ids) != "" && LookFault(WillAct.Key.F, two.GetRange(0, 1), box, new List<object> { box, spots[0].now }, ids) != "",
                "FORCED into the rule: two that say one key, a press on another thing, and a press that does two things are each a fault");

            // ---- the line itself ----
            inv.Inv.Selected = -1; yield return ShovelLook(() => box.At + Vector3.up * 0.35f);
            int line = LookLine(out int noise); Check22(S.Aimed == box && line > 150 + noise * 2, $"the box has a line round it: {line} pixels of 1280 x 720 change (without it two pictures differ by {noise})");
            ShovelStillAt("look-at-1", "box");
            var cam = Cam().transform; var wall = GameObject.CreatePrimitive(PrimitiveType.Cube); UnityEngine.Object.Destroy(wall.GetComponent<Collider>());
            var mid = Vector3.Lerp(cam.position, box.At + Vector3.up * 0.35f, 0.72f); wall.transform.SetPositionAndRotation(mid, Quaternion.LookRotation(box.At + Vector3.up * 0.35f - cam.position)); wall.transform.localScale = new Vector3(4f, 4f, 0.05f); yield return ShovelGo(0.1f);
            int hid = LookLine(out noise); Check22(S.Aimed == box && hid <= noise * 2 + 10, $"FORCED a wall between him and the box: no line through it ({hid} pixels, {noise} without)"); UnityEngine.Object.Destroy(wall);
            S.All.Remove(box); UnityEngine.Object.Destroy(box.Root.gameObject);
            yield return null; LookShot(320, 180); Check22(!Told().Exists(t => ReferenceEquals(t.What, box)) && !(AimOutline.I.DrawnFrame == Time.frameCount && ReferenceEquals(AimOutline.I.Drawn, box)), "the box taken away: no line round it on the very next frame");

            // ---- the axe ----
            WoodAxe.Standing tree = null; float near = 1e9f; foreach (var t in axe.Trees) { if (t.Falling || !t.Go || t.Burnt) continue; float m = Flat(t.At - home).magnitude; if (m < near && m > 4f) { near = m; tree = t; } }
            Check22(tree != null, "a standing tree for the axe"); if (tree == null) { In5.End(); yield break; }
            if (inv.Inv.CountOf("axe") == 0) inv.Inv.Add("axe", LoopCraft.NewAxe()); var lc = UnityEngine.Object.FindAnyObjectByType<LoopCraft>();
            // AIM-OUTLINE-2: with pack.pickups_to_pack on the axe lies in the PACK, where no key can take it in hand: laid on the first free bar place, as his window's move does
            { int ax = -1, free = -1; for (int i = 0; i < inv.Inv.Size; i++) { if (ax < 0 && inv.Inv.Slots[i].Id == "axe") ax = i; if (free < 0 && i < inv.Inv.BarSlots && inv.Inv.Slots[i].Empty) free = i; }
              if (ax >= inv.Inv.BarSlots && free >= 0) { var mv = GE.Survival.Inventory.Moves.Move(inv.Inv, ax, free, 1); Say($"  FORCED: the axe lay in the pack at place {ax + 1}: moved to bar place {free + 1} ({mv})"); } }
            for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") inv.Inv.Selected = i;
            var by = tree.At + Flat(home - tree.At).normalized * 1.3f; by.y = r.GroundY(by.x, by.z); float ty = Quaternion.LookRotation(Flat(tree.At - by)).eulerAngles.y;
            var logAt = by + Quaternion.Euler(0f, ty + 110f, 0f) * Vector3.forward * 1.3f; logAt.y = T.Player.Ground.SurfaceHeight(logAt.x, logAt.z) + 0.1f;
            var log = fire.W.MakeOf("log", 22f, 2f, 0.2f, logAt, logAt + Vector3.right * 2f); fire.W.Pieces.Add(log); fire.PlaceAt(log, logAt, Quaternion.Euler(0f, ty, 0f) * Vector3.forward);
            yield return ShovelGo(0.3f); Check22(lc && lc.AxeInHand, "the axe is in his hand");
            Say("  FORCED: an axe in his hand and its left button held by the gate, his place before a tree, a 2 m log laid beside it");
            // the strike comes before the axe tells its thing in the same frame: it is held against the frame before, the one he saw
            int Struck(object o) => o is WoodAxe.Standing t ? t.Swings : o is WoodPiece p && axe.Progress.TryGetValue(p.Id, out int n) ? n : 0;
            int swings = 0, onTree = 0, onLog = 0; faults.Clear(); first.Clear();
            foreach (float d in new[] { 110f, 0f, 100f, -15f, 120f, 20f, 110f, 0f })
            {
                if (tree.Falling || !fire.W.Pieces.Contains(log)) break;
                O.Move.Place(by, ty + d); T.Camera.Yaw = ty + d; T.Camera.Pitch = d > 40f ? 30f : 5f; yield return ShovelGo(0.5f);
                var said = Told(); int t0 = Struck(tree), l0 = Struck(log); int others = 0; foreach (var t in axe.Trees) if (t != tree) others += t.Swings;
                lookDid.Clear(); lc.GateChop = true; var prev = said; float until = Time.time + 4f; while (Time.time < until && lookDid.Count == 0) { prev = Told(); TightKeep(); In5.Tick(); yield return null; } lc.GateChop = false; yield return ShovelGo(1f);
                var did = new List<object>(); if (Struck(tree) != t0 || tree.Falling) did.Add(tree); if (Struck(log) != l0 || !fire.W.Pieces.Contains(log)) did.Add(log); int o2 = 0; foreach (var t in axe.Trees) if (t != tree) o2 += t.Swings; if (o2 != others) did.Add("another tree");
                string why = LookFault(WillAct.Key.Axe, said, null, did, new HashSet<object>()); swings += did.Count; if (did.Contains(tree)) onTree++; if (did.Contains(log)) onLog++;
                said.RemoveAll(t => t.On != WillAct.Key.Axe); Say($"  at {d:0} deg: said {(said.Count == 0 ? "nothing" : said[0].What == (object)tree ? "the tree" : said[0].What == (object)log ? "the log" : said[0].What.ToString())}, struck {(did.Count == 0 ? "nothing" : did[0] == (object)tree ? "the tree" : did[0] == (object)log ? "the log" : did[0].ToString())}");
                if (why == "" && lookDid.Count > 0 && !prev.Exists(t => t.On == WillAct.Key.Axe && ReferenceEquals(t.What, lookDid[0].what))) why = "in the frame before the strike another thing was said";
                if (why != "") { faults[why] = 1; Say($"  FAULT at {d:0} deg: {why}; said {string.Join(", ", said.ConvertAll(t => t.What.ToString()))}"); }
                if (d == 0f && onTree == 1 && onLog == 0) ShovelStillAt("look-at-1", "tree");
            }
            Check22(onTree > 0 && onLog > 0 && faults.Count == 0, $"the axe: {swings} strikes, {onTree} on the tree and {onLog} on the log, each on the outlined one");
            inv.Inv.Selected = -1; yield return ShovelGo(0.4f); Check22(!Told().Exists(t => t.On == WillAct.Key.Axe), "the axe out of his hand: nothing is said for it");

            // ---- the pack's other answers: a bundle he dropped, a log he can only drag, and then the dragged log (a refusal) ----
            O.Move.Place(home, yaw); T.Camera.Yaw = yaw; yield return ShovelGo(0.5f);
            foreach (var p in fire.W.Pieces.ToArray()) if (Flat(p.Mid - home).magnitude < 3f && p != log) fire.W.Pieces.Remove(p);
            if (spots[3].now is ItemThing st && st) UnityEngine.Object.Destroy(st.gameObject);
            for (int i = 0; i < cs.Pieces.Count; i++) if (!cs.Pieces[i].Gone && Flat(cs.Pieces[i].At - home).magnitude < 3f) cs.TakePiece(i);
            var pebble = items.SetByHand("cobble", At(30f, 1.3f), 0f, 920000); yield return ShovelGo(0.2f);
            yield return PackPress("a stone", pebble, () => pebble.transform.position, () => !pebble);
            yield return ShovelGo(0.2f); int had = inv.Bundles.Count; inv.DropThings(new List<object> { "cobble" }); var bun = inv.Bundles.Count > had ? inv.Bundles[had] : null;
            yield return PackPress("a dropped bundle", bun, () => bun.Go.position, () => !inv.Bundles.Contains(bun));
            var la = home + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 0.1f;  var side = Quaternion.Euler(0f, yaw + 20f, 0f) * Vector3.forward; la += side * 1.7f; la.y = T.Player.Ground.SurfaceHeight(la.x, la.z) + 0.1f;
            var big = fire.W.MakeOf("log", 24f, 2.4f, 0.2f, la - side * 1.2f, la + side * 1.2f); fire.W.Pieces.Add(big); fire.PlaceAt(big, la, side); yield return ShovelGo(0.3f);
            yield return PackPress("a log too heavy for the pack", big, () => big.Mid, () => fire.Dragged == big || fire.Live == big);
            Say($"  after that press: dragged {fire.Dragged == big}, in the hands {fire.Live == big}; can he take it: {fire.CanTake(big, out var bigWhy)} {bigWhy}; hands {fire.Hands.Count}, live {fire.Live?.Name}");
            if (fire.Dragged == big) yield return PackPress("the dragged log, F refuses it", big, () => big.Mid, () => fire.Dragged == big);
            yield return LookOthers(home, yaw, big);
            yield return LookPairs(home, yaw);
            WillAct.OnDid = null; In5.End(); Time.captureFramerate = 0;
        }
        // the crosshair on it, F tapped (or held for so long): told once, drawn, and acted on
        // JOINT-16 (the Lead 1 Jan, -cwLookPlain, look.aim_outline off): F on a lying stick takes it into the pack; F held on a frozen soldier
        // searches him. With what he reads and how full the pack is
        static IEnumerator LookPlain(LoopInventory inv, WoodFireRig fire)
        {
            var me = T.Player.transform; var home = me.position; float yaw = me.eulerAngles.y;
            Vector3 At(float deg, float m) { var q = home + Quaternion.Euler(0f, yaw + deg, 0f) * Vector3.forward * m; q.y = T.Player.Ground.SurfaceHeight(q.x, q.z); return q; }
            string Pack() { int free = 0; foreach (var s in inv.Inv.Slots) if (s.Empty) free++; return $"{free} of {inv.Inv.Slots.Length} places free, pack first {inv.Inv.PackFirst}"; }
            for (int k = 0; k < 2; k++)
            {
                var q = At(k == 0 ? 0f : 30f, 1.4f); var p = fire.W.Make("stick", 0.1f, q, q + me.right * 0.5f); fire.W.Pieces.Add(p); fire.PlaceAt(p, q, me.right);
                int n0 = inv.Inv.CountOf("stick"); string pk = Pack(); yield return ShovelGo(0.4f);
                yield return ShovelLook(() => p.Mid); yield return Tap5(Key.F); yield return ShovelGo(0.8f);
                bool gone = !fire.W.Pieces.Contains(p); int n1 = inv.Inv.CountOf("stick");
                Check22(gone && n1 == n0 + 1, $"OFF: F on a lying stick ({k + 1}) takes it into the pack: gone from the ground {gone}, sticks {n0} -> {n1}; he reads '{inv.LastSay}'; before: {pk}");
            }
            var fd = GE.Survival.Camp.FrozenDead.I; GE.Survival.Camp.FrozenDead.Body body = null; if (fd) foreach (var b in fd.Bodies) if (!b.Searched && b.Root) { body = b; break; }
            if (body == null) { Check22(false, "OFF: a frozen soldier: none unsearched"); yield break; }
            var to = At(0f, 1.3f); if (body.Root) body.Root.position += to - body.At; body.At = to; yield return ShovelGo(0.6f);
            float hold = fd.settings.frozen.searchHoldS; int s0 = fd.Searches;
            yield return ShovelLook(() => body.At + Vector3.up * 0.3f); In5.Hold(Key.F, true); yield return ShovelGo(hold + 0.6f); In5.Hold(Key.F, false); yield return ShovelGo(0.4f);
            Check22(body.Searched, $"OFF: F held {hold + 0.6f:0.0} s on a frozen soldier searches him: searched {body.Searched}, holds begun {body.Begun}, searches {s0} -> {fd.Searches}, shown {(body.Root && body.Root.gameObject.activeInHierarchy)}; he reads '{inv.LastSay}'");
        }

        static IEnumerator PackPress(string name, object thing, Func<Vector3> at, Func<bool> done, float holdS = 0f, UnityEngine.Object by = null)
        {
            if (thing == null && !by) { Check22(false, name + ": not made"); yield break; }
            yield return ShovelLook(at); var f = Told().FindAll(t => t.On == WillAct.Key.F); LookShot(320, 180);
            object what = thing ?? (f.Count > 0 && f[0].By == by ? f[0].What : null);
            bool drawn = what != null && AimOutline.I.DrawnFrame == Time.frameCount && ReferenceEquals(AimOutline.I.Drawn, what); lookDid.Clear();
            string lineOn = AimOutline.I.DrawnFrame == Time.frameCount && AimOutline.I.Drawn != null ? AimOutline.I.Drawn.GetType().Name : "nothing"; // AIM-OUTLINE-2: which thing the line is on, when it is not this one
            if (holdS > 0f) { In5.Hold(Key.F, true); yield return ShovelGo(holdS); In5.Hold(Key.F, false); } else yield return Tap5(Key.F);
            yield return ShovelGo(0.5f); var acts = lookDid.FindAll(d => d.on == WillAct.Key.F);
            string Who(UnityEngine.Object o) => o ? o.GetType().Name : "nobody";
            Check22(f.Count == 1 && ReferenceEquals(f[0].What, what) && drawn && acts.Count > 0 && acts.TrueForAll(a => ReferenceEquals(a.what, what)) && done(),
                $"{name}: outlined, and F acts on it (told by {(f.Count == 0 ? "nobody" : string.Join(" and ", f.ConvertAll(t => Who(t.By) + (t.What != null ? " (" + t.What.GetType().Name + ")" : ""))))}; drawn {drawn}{(drawn ? "" : ", the line is on " + lineOn)}; acted: {(acts.Count == 0 ? "nobody" : string.Join(" and ", acts.ConvertAll(a => Who(a.by) + (ReferenceEquals(a.what, what) ? "" : " on ANOTHER thing"))))}; the world shows it {done()})");
        }

        // the other owners' parts, one by one and then two at one press. FORCED: each is brought before him
        static IEnumerator LookOthers(Vector3 home, float yaw, WoodPiece dragged)
        {
            var fire = UnityEngine.Object.FindAnyObjectByType<WoodFireRig>(); var inv = UnityEngine.Object.FindAnyObjectByType<LoopInventory>(); var haul = UnityEngine.Object.FindAnyObjectByType<LoopHaul>();
            var cs = CraftSlice.I; var se = CrashWatchSearch.I; var pa = CrashWatchPatrol.I; var fd = GE.Survival.Camp.FrozenDead.I; float holdSpot = CrashWatchRig.I.S.searchHoldS, holdBody = fd ? fd.settings.frozen.searchHoldS : 1.5f;
            if (fire.Dragged != null) { yield return Tap5(Key.Q); yield return ShovelGo(0.5f); }
            fire.W.Pieces.Remove(dragged);
            foreach (var p in fire.W.Pieces.ToArray()) if (Flat(p.Mid - home).magnitude < 3f) fire.W.Pieces.Remove(p);
            CrashWatchSearch.Spot spot = null; foreach (var s in se.Spots) { if (s.Searched) continue; if (spot == null && s.Root) spot = s; else if (Flat(s.At - home).magnitude < 5f) s.Searched = true; }
            CrashWatchPatrol.Case box = null; foreach (var c in pa.Cases) { if (c.Empty) continue; if (box == null) box = c; else if (Flat(c.At - home).magnitude < 5f) c.At += Vector3.right * 200f; }
            GE.Survival.Camp.FrozenDead.Body body = null; if (fd) foreach (var b in fd.Bodies) if (!b.Searched && b.Root) { body = b; break; }
            Vector3 At(float deg, float m) { var q = home + Quaternion.Euler(0f, yaw + deg, 0f) * Vector3.forward * m; q.y = T.Player.Ground.SurfaceHeight(q.x, q.z); return q; }
            void Bring(Transform root, ref Vector3 at, Vector3 to) { var lift = to - at; if (root) root.position += lift; at = to; }
            var away = home + Vector3.up * -400f; O.Move.Place(home, yaw); yield return ShovelGo(0.5f);

            int n = cs.LayOne(0, At(0f, 1.3f), 20f); yield return PackPress("a lying piece of metal", null, () => cs.Pieces[n].At + Vector3.up * 0.05f, () => cs.Pieces[n].Gone, 0f, cs);
            var bush = LoopBushes.Put("berry_bush", At(0f, 1.3f), 0f, "look-at-1", 0f); yield return ShovelGo(0.3f);
            yield return PackPress("a berry bush", bush, () => bush.Top, () => !bush.Full); LoopBushes.TakeAway(bush);
            var sl = haul.MakeSledge(At(0f, 1.6f), yaw + 90f); yield return ShovelGo(0.5f);
            yield return PackPress("the sledge", sl, () => sl.At + Vector3.up * 0.25f, () => haul.Roped || haul.TheSledge.Load.Count > 0);
            Check22(haul.Roped, "the rope is in his hand"); int told = 0; for (int i = 0; i < 20; i++) { yield return ShovelGo(0.05f); if (Told().Exists(t => t.On == WillAct.Key.F)) told++; }
            Check22(told == 0, $"the rope in his hand: no line, by the Lead's word ({told} of 20 looks had one)"); haul.ClearSledge(); yield return ShovelGo(0.3f);

            if (spot != null) { Bring(spot.Root, ref spot.At, At(0f, 1.3f)); yield return ShovelGo(0.3f); int l0 = spot.Left.Count; yield return PackPress("a place to search, F held", spot, () => spot.At, () => spot.Searched || spot.Left.Count != l0 || spot.Got != "", holdSpot + 0.4f); Bring(spot.Root, ref spot.At, away); }
            else Check22(false, "a place to search: none left");
            if (body != null)
            {
                Bring(body.Root, ref body.At, At(0f, 1.3f)); yield return ShovelGo(0.3f);
                Say($"  JOINT-16: the soldier before the hold: shown {(body.Root && body.Root.gameObject.activeInHierarchy)}, {Vector3.Distance(body.At, T.Player.transform.position):0.00} m from him (reach {fd.settings.frozen.reachM}), searched {body.Searched}; bundles lying within 2 m of him: {string.Join("; ", UnityEngine.Object.FindAnyObjectByType<LoopInventory>().Bundles.FindAll(x => x.Go && Vector3.Distance(x.Go.position, T.Player.transform.position) < 2f).ConvertAll(x => $"{string.Join("+", x.Things)} {Vector3.Distance(x.Go.position, body.At):0.00} m from the soldier, drawn parts {x.Go.GetComponentsInChildren<Renderer>().Length}"))}");
                yield return PackPress("a frozen soldier, F held", body, () => body.At + Vector3.up * 0.3f, () => true, holdBody + 0.4f);
                // a tap: nobody but the soldier is told
                body.Searched = false; var q = At(8f, 1.3f); var stick = fire.W.Make("stick", 0.1f, q, q + Vector3.right * 0.5f); fire.W.Pieces.Add(stick); fire.PlaceAt(stick, q, Vector3.right); yield return ShovelGo(0.3f);
                yield return ShovelLook(() => stick.Mid); var f = Told().FindAll(t => t.On == WillAct.Key.F); lookDid.Clear(); yield return Tap5(Key.F); yield return ShovelGo(0.3f);
                bool took = !fire.W.Pieces.Contains(stick); string who = f.Count == 0 ? "nobody" : f[0].By.GetType().Name;
                Check22(f.Count == 1 && ReferenceEquals(f[0].What, took ? stick : body), $"TWO PARTS, a stick at a soldier's side, F tapped: told by {who}, the stick {(took ? "went into the pack (LoopInventory)" : "stays")}");
                fire.W.Pieces.Remove(stick); Bring(body.Root, ref body.At, away);
            }
            else Check22(false, "a frozen soldier: none in this world");
            if (box != null)
            {
                var root = box.Root; Bring(root, ref box.At, At(0f, 1.3f)); yield return ShovelGo(0.3f); int c0 = pa.CasesTaken, m0 = box.Left.Count, g0 = box.Mags; var full = box.Left.ConvertAll(x => x); void Fill() { box.Left.Clear(); box.Left.AddRange(full); box.Mags = g0; } // FORCED: filled again for each press
                yield return PackPress("an ammo case, F tapped", box, () => box.At + Vector3.up * 0.2f, () => pa.CasesTaken != c0 || box.Left.Count != m0 || box.Empty); Fill(); yield return ShovelGo(0.3f);
                if (spot != null)
                {
                    spot.Searched = false; Bring(spot.Root, ref spot.At, At(25f, 1.3f)); yield return ShovelGo(0.3f);
                    yield return PackPress("TWO PARTS, a place to search beside an ammo case, F held", spot, () => spot.At, () => true, holdSpot + 0.4f); Bring(spot.Root, ref spot.At, away);
                }
                int g = cs.LayOne(0, At(-25f, 1.3f), 20f); yield return ShovelGo(0.3f);
                Fill(); yield return ShovelGo(0.3f); yield return PackPress("TWO PARTS, metal beside an ammo case, F tapped", null, () => cs.Pieces[g].At + Vector3.up * 0.05f, () => cs.Pieces[g].Gone, 0f, cs);
            }
            else Check22(false, "an ammo case: none full");
        }
        static void ShovelStillAt(string dir, string name) { string was = shovelStills; shovelStills = dir; ShovelStill(name, 0f, 0f); shovelStills = was; }

        // the pictures for the director: three looks of three things, by day, in fog and at night by a fire
        static IEnumerator LookSheet(WoodFireRig fire, ItemsRig items, StorageBoxes S, LoopInventory inv)
        {
            var r = CrashWatchRig.I; var me = T.Player.transform; string dir = Path.GetFullPath("../reports/anim/look-at-1/"); Directory.CreateDirectory(dir);
            if (!TightFind(SnowLane, r.WakeAt, r.HullFireAt, new List<Vector3>())) { Check22(false, "a flat free place"); yield break; }
            Vector3 On(float x, float z) { var q = SnowLane.At(x, z); q.y = T.Player.Ground.SurfaceHeight(q.x, q.z); return q; }
            var stand = On(4.5f, 3f); var spot = On(4.5f, 5.7f); var fw = SnowLane.Rot * Vector3.forward; var wood = new List<WoodPiece>();
            WoodPiece Put(string kind, float cm, float len, Vector3 at, float deg) { var lie = Quaternion.Euler(0f, deg, 0f) * fw; var p = fire.W.MakeOf(kind, cm, len, 0.05f, at - lie * len * 0.5f, at + lie * len * 0.5f); fire.W.Pieces.Add(p); fire.PlaceAt(p, at, lie); return p; }
            for (int i = 0; i < 9; i++) wood.Add(Put(i < 4 ? "twig" : i < 7 ? "stick" : "log", i < 4 ? 1f : i < 7 ? 3f : 9f, i < 4 ? 0.5f : 0.7f, spot + Vector3.up * (0.04f + i * 0.02f), i * 50f));
            O.Move.Place(stand, SnowLane.Yaw); T.Camera.ResetClip(); yield return ShovelGo(1f);
            foreach (var p in wood) fire.W.Light(p, p.A, false); yield return ShovelGo(15f);
            int burn = 0; foreach (var p in wood) if (p.AnyHot) burn++; Check22(burn > 2, $"FORCED a fire on open snow: {burn} of {wood.Count} pieces hot");
            var stone = items.SetByHand("cobble", On(4.6f, 4.85f) + Vector3.up * 0.04f, 20f, 910000); WoodPiece stick = null;
            for (int i = 0; i < 6; i++) { var p = Put("stick", 3f, 0.6f, On(5.5f + 0.16f * i, 4.5f + 0.05f * (i % 3)), i * 23f - 50f); if (i == 2) stick = p; }
            var box = S.Build(On(3.1f, 4.7f), SnowLane.Yaw + 180f); var bush = LoopBushes.Put("berry_bush", On(4f, 4.4f), 30f, "look-at-1 sheet", 0f); yield return ShovelGo(1f); int own = 0, forced = 0;
            Check22(bush, "a bush stands"); if (!bush) yield break;
            Say("  FORCED: the box, six sticks and a stone laid by a burning fire; hour and weather set. Where the part does not tell this thing at that aim, this check says it, and the line below names it");
            foreach (var (when, hour, kind) in new[] { ("day", 12f, WeatherKind.Clear), ("fog", 12f, WeatherKind.Calm), ("night", 23f, WeatherKind.Calm) })
            {
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, hour)); O.Snow.SetWeatherNow(kind); O.Move.Place(stand, SnowLane.Yaw); yield return ShovelGo(3f);
                foreach (var what in new[] { "stick", "stone", "bush", "box" })
                {
                    Vector3 At() => what == "stick" ? stick.Mid : what == "stone" ? stone.transform.position : what == "bush" ? bush.Top : box.At + Vector3.up * 0.4f;
                    me.position = stand; yield return ShovelLook(At); var p0 = Cam().WorldToViewportPoint(At());
                    object it = what == "stick" ? stick : what == "stone" ? stone : what == "bush" ? bush : box; var mine = Told().FindAll(t => t.On == WillAct.Key.F && ReferenceEquals(t.What, it)); string told = FPick.What == null ? "nothing" : FPick.By.GetType().Name + " told " + FPick.What.GetType().Name;
                    if (mine.Count > 0) own++; else { forced++; Say($"  FORCED line on the {what}, {when}: {told}"); }
                    for (int look = 0; look <= 3; look++)
                    {
                        FPick.Shown = default; AimOutlineSettings.Live.look = Mathf.Max(1, look);
                        if (look > 0) { if (mine.Count > 0) FPick.Shown = mine[0]; else if (what == "stick") FPick.Shown = new WillAct.Thing(WillAct.Key.F, fire, stick, null, stick.A, stick.B, WoodFireRig.VisR(stick)); else FPick.Shown = new WillAct.Thing(WillAct.Key.F, fire, it, what == "stone" ? stone.transform : what == "bush" ? bush.transform : box.Root, default, default, 0f); }
                        LookShot(1920, 1080, dir + $"sheet_{when}_{what}_{look}.png");
                    }
                    Say($"  SHEET {when} {what} at {p0.x:0.000} {1f - p0.y:0.000}, {Vector3.Distance(Cam().transform.position, At()):0.0} m from the camera");
                }
            }
            AimOutlineSettings.Live.look = 1f; Check22(File.Exists(dir + "sheet_night_box_3.png"), $"48 pictures; the line was the part's own word for {own} of {own + forced}");
        }

        // the frame time: walking in the wood, by turns with the switch off, on with nothing aimed at, and on with a tree always outlined
        static IEnumerator LookCost(WoodAxe axe)
        {
            var far = Vector3.zero; int most = 0; foreach (var t in axe.Trees) { int n = 0; foreach (var o in axe.Trees) if (Flat(o.At - t.At).sqrMagnitude < 400f) n++; if (n > most) { most = n; far = t.At; } }
            if (most > 0) { var q = far + new Vector3(1.5f, 0f, 1.5f); q.y = CrashWatchRig.I.GroundY(q.x, q.z); O.Move.Place(q, 0f); }
            Time.captureFramerate = 0; yield return ShovelGo(6f);
            Say($"  walking (W held) in the thickest wood near: {axe.Trees.Count} trees he can fell are made, {most} within 20 m; each frame drawn at 1920 x 1080 and read back, so the time holds the drawing. No window");
            var rt = new RenderTexture(1920, 1080, 24); var one = new Texture2D(1, 1, TextureFormat.RGB24, false); var cam = Cam(); var clock = new System.Diagnostics.Stopwatch();
            var ms = new[] { new List<double>(), new List<double>(), new List<double>() }; var draw = new[] { new List<double>(), new List<double>(), new List<double>() }; int drawn = 0; In5.Hold(Key.W, true);
            for (int turn = 0; turn < 24; turn++)
            {
                int k = turn % 3; WillAct.SwitchOn = k > 0; T.Camera.Yaw = turn / 3 * 45f;
                for (int f = 0; f < 60; f++)
                {
                    TightKeep(); In5.Tick(); yield return null;
                    clock.Restart();
                    if (k == 2) { WoodAxe.Standing n = null; float b = 1e9f; foreach (var t in axe.Trees) { if (!t.Go) continue; float m = (t.At - cam.transform.position - cam.transform.forward * 3f).sqrMagnitude; if (m < b) { b = m; n = t; } } if (n != null) FPick.Shown = new WillAct.Thing(WillAct.Key.F, axe, n, n.Go, default, default, 0f); clock.Restart(); }
                    cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; cam.targetTexture = null;
                    double x = clock.Elapsed.TotalMilliseconds; if (f < 10) continue; draw[k].Add(x); ms[k].Add(Time.unscaledDeltaTime * 1000.0); if (AimOutline.I.DrawnFrame == Time.frameCount) drawn++;
                }
            }
            In5.Hold(Key.W, false); WillAct.SwitchOn = true; double Mid(List<double> l) { l.Sort(); return l[l.Count / 2]; } double Mean(List<double> l) { double s = 0; foreach (var x in l) s += x; return s / l.Count; }
            string[] what = { "switch off", "on, nothing aimed at", "on, FORCED a tree outlined in every frame" };
            for (int k = 0; k < 3; k++) Say($"  COST {what[k]}: the picture mean {Mean(draw[k]):0.00} ms, middle {Mid(draw[k]):0.00}; the whole frame mean {Mean(ms[k]):0.00} ms, middle {Mid(ms[k]):0.00}; {draw[k].Count} frames");
            Check22(drawn > 100, $"the outline was really drawn in {drawn} of the {draw[2].Count} forced frames"); UnityEngine.Object.Destroy(rt); UnityEngine.Object.Destroy(one);
        }
    }
}
