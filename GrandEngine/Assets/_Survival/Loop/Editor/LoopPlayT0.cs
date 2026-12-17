using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // TIER-0 (Lead 12-17, director confirmed) in Survival_Loop, through the real input path only (GateInput: W + the mouse to walk,
    // the mouse to look, F / Tab / B / the digits / the left button / a click on the pack's BY HAND line):
    //   wake by the fire with no axe; Tab opens the pack, B does nothing; the fallen thin tree dragged to the fire by one end, pushed
    //   in, it burns; stones + sticks taken; the axe made (1 stick + 1 stone); one thin tree punched down (it lies whole), another
    //   felled with the axe; one cut by length; the axe struck until it breaks (the bar going down), a new one made at full; 0 errors.
    // SET UP by the gate: nothing (the scene as it starts). WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlayT0
    public static partial class LoopTools
    {
        public static void PlayT0()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            var st = System.Type.GetType(SceneTools);
            if (st == null) { Debug.LogError("LOOPC T0: LoopSceneTools not found (survival/oneworld's LoopScene/Editor)"); EditorApplication.Exit(1); return; }
            st.GetMethod("Make", BindingFlags.Public | BindingFlags.Static).Invoke(null, null);
            var path = (string)(st.GetField("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null) ?? st.GetProperty("ScenePath", BindingFlags.Public | BindingFlags.Static | BindingFlags.NonPublic)?.GetValue(null));
            EditorSceneManager.OpenScene(path);
            jobs.Clear(); jobs.Push(PlayT0Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        // F on one end of a lying piece: stand beyond that end (on its line, `back` m out), aim just inside it, F; other angles if the
        // crosshair names something else
        static bool tookEnd;
        static IEnumerator TakeEnd(WoodPiece p, bool endA, float back = 0.8f)
        {
            tookEnd = false; var rig = W;
            foreach (float ang in new[] { 0f, 30f, -30f, 60f, -60f })
            {
                Vector3 end = endA ? p.A : p.B, other = endA ? p.B : p.A; var out1 = Flat(end - other).normalized;
                var at = end + Quaternion.Euler(0f, ang, 0f) * out1 * back; at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z);
                yield return Walk(at, 0.25f, 90f); yield return Aim(end - out1 * 0.2f, 0.5f); yield return Frames(3);
                if (rig.Aimed != p) { Debug.Log($"LOOPC T0 take end [{ang:0}]: aimed {(rig.Aimed != null ? rig.Aimed.Name + " #" + rig.Aimed.Id : "nothing")}"); continue; }
                yield return GateInput.Tap(Key.F); yield return Frames(4);
                if (rig.Dragged == p) { tookEnd = true; yield break; }
                if (rig.Dragged != null) yield return GateInput.Tap(Key.F); else if (rig.Hands.Count > 0) yield return GateInput.Tap(Key.Q);
                yield return Frames(4);
            }
        }
        static bool Burning(WoodPiece p) { foreach (var sg in p.S) if (sg.S == SegState.Burning) return true; return false; }
        static string Segs(WoodPiece p) { var sb = new System.Text.StringBuilder(); foreach (var g in p.S) sb.Append(g.S.ToString()[0]); return sb.ToString(); }
        // F on a land thing (a cobble) or a lying stick, as a player: walk up, look at it, F
        static IEnumerator TakeThing(Vector3 at) { yield return Walk(Stop(at, 0.9f), 0.3f, 150f); yield return Look(at); yield return GateInput.Tap(Key.F); yield return Frames(3); }
        // the pack's BY HAND axe line, clicked (Tab opens, Tab closes, a click locks the cursor again)
        static IEnumerator MakeAxeByHand()
        {
            var inv = I; yield return GateInput.Tap(Key.Tab); yield return Frames(3);
            var r = inv.ByHandRect(0); if (r) yield return GateInput.ClickOn(r, null); yield return Frames(4);
            yield return GateInput.Tap(Key.Tab); yield return Frames(3); yield return GateInput.Click(); yield return Frames(3);
        }
        static int AxePlace() { var inv = I; for (int i = 0; i < inv.Inv.Size; i++) if (inv.Inv.Slots[i].Id == "axe") return i; return -1; }

        static int OverheadSince(LoopSwing sw, int c0) { int n = 0; for (int i = c0; i < sw.Contacts.Count; i++) if (sw.Contacts[i].Axe && !sw.Contacts[i].Side) n++; return n; }
        static IEnumerator PlayT0Run()
        {
            float t = Time.time; while ((W == null || !W.Ready || N == null || K == null || I == null || I.Inv == null || L == null || H == null) && Time.time - t < 120f) yield return null;
            var loop = L; var k = K; var inv = I; var rig = W; var ns = N; var o = O; var h = H; var ls = loop.settings; var axe = rig.GetComponent<WoodAxe>();
            var fire = ns.Camp; var pl = o.Valley.Player.transform; var g = o.Valley.Ground; var sw = rig.GetComponent<LoopSwing>(); var fb = rig.GetComponent<LoopFeedback>();
            Time.captureFramerate = 30;
            yield return Seconds(2f);
            GateInput.Begin(); yield return null; yield return null;
            yield return GateInput.Click(); yield return null;
            Check(CursorGate.Locked, $"a left click locks the cursor (lockState {Cursor.lockState}, focused {Application.isFocused})");
            Debug.Log($"LOOPC T0 numbers: fistAxeTimeX {ls.fistAxeTimeX}, fistMaxButtCm {ls.fistMaxButtCm}, swingS {ls.swingS}, fistQuickDrawS {ls.fistQuickDrawS}, axeQuickDrawS {ls.axeQuickDrawS}, quickEverySwing {ls.quickEverySwing}, axe swing {loop.AxeSwingS:0.00} s, axe {ls.axeSticks} stick + {ls.axeStones} stone, axeDurability {ls.axeDurability}, wholeTreeMinM {ls.wholeTreeMinM}, fallen {ls.fallenCount} x {ls.fallenButtCm}/{ls.fallenTopCm} cm {ls.fallenH} m at {ls.fallenFromM}-{ls.fallenToM} m");

            // ---------------- 0. wake: no axe; the keys ----------------
            Check(inv.Inv.CountOf("axe") == 0 && !ns.Has("axe") && Flat(pl.position - fire).magnitude < 8f, $"wakes {Flat(pl.position - fire).magnitude:0.0} m from the fire with no axe (kit: {string.Join(", ", ns.settings.startKit)})");
            yield return GateInput.Tap(Key.Tab); bool tabOpen = inv.PackShown;
            yield return GateInput.Tap(Key.B); bool bSame = inv.PackShown;
            yield return GateInput.Tap(Key.Tab); bool tabShut = !inv.PackShown;
            yield return GateInput.Click(); yield return Frames(3);
            Check(tabOpen && bSame && tabShut && CursorGate.Locked, $"Tab opens the pack ({tabOpen}), B does nothing ({bSame}), Tab closes it ({tabShut}); the cursor locked again");

            Debug.Log($"LOOPC T0 the camp fire at wake: {ns.CampKw():0.00} kW");

            // ---------------- 2. the fallen thin tree: dragged to the fire by one end, pushed in, it burns ----------------
            WoodPiece tree = null;
            foreach (var p in rig.W.Pieces) if (p.Name == "thin tree" && Flat(p.Mid - fire).magnitude < ls.fallenToM + ls.fallenH + 2f && (tree == null || p.Len > tree.Len)) tree = p;
            Check(tree != null, $"the fallen thin tree lies by the camp ({(loop.Fallen.Count > 0 ? "the loop's stand-in" : "the camp's own, Coder 4")}): {(tree != null ? $"'{tree.Name}' #{tree.Id} {tree.Len:0.0} m, {tree.Cm:0.0} cm eq, {tree.Kg:0.0} kg, {Flat(tree.Mid - fire).magnitude:0.0} m from the fire" : "none")}");
            float catchS = -1f;
            if (tree != null)
            {
                bool aNear = Flat(tree.A - fire).magnitude < Flat(tree.B - fire).magnitude; var u = Flat((aNear ? tree.A : tree.B) - fire).normalized; // fire -> the tree
                yield return TakeEnd(tree, aNear);
                Check(tookEnd, $"F on its near end: dragged by one end (a {tree.Len:0.0} m tree is dragged, not carried)");
                if (tookEnd)
                {
                    float td = Time.time; var p0 = pl.position;
                    yield return Walk(fire + u * 1.8f, 0.35f, 120f); // pulled home: it trails behind
                    float dragM = Flat(pl.position - p0).magnitude, dragS = Time.time - td;
                    yield return GateInput.Tap(Key.F); yield return Frames(4);
                    Check(rig.Dragged == null && Flat(tree.Mid - fire).magnitude < tree.Len * 0.5f + 3.5f, $"dragged home {dragM:0.0} m in {dragS:0.0} s ({dragM / Mathf.Max(0.1f, dragS):0.00} m/s), F let go {Flat(tree.Mid - fire).magnitude:0.0} m from the fire");
                    // round to its far end, take it there, walk into the fire: pushed along its line, the inner end into the flame
                    bool aFar = Flat(tree.A - fire).magnitude > Flat(tree.B - fire).magnitude; u = Flat((aFar ? tree.A : tree.B) - fire).normalized;
                    yield return TakeEnd(tree, aFar, 0.75f);
                    Check(tookEnd, "F on its far end: taken to push it in");
                    if (tookEnd)
                    {
                        // the flames' middle: the burning pile nearest the camp (it is not the camp mark: the pit, the feeding)
                        var hearth = fire; float hk = -1f; foreach (var gr in rig.W.Groups) if (Flat(gr.At - fire).magnitude < 2.5f && gr.Kw > hk) { hk = gr.Kw; hearth = gr.At; }
                        Debug.Log($"LOOPC T0 the flames' middle: {Flat(hearth - fire).magnitude:0.00} m off the camp mark ({hk:0.0} kW)");
                        float Inner() => Mathf.Min(Flat(tree.A - hearth).magnitude, Flat(tree.B - hearth).magnitude);
                        // as a player steers it: swing the held end sideways (about the end on the ground) till the tree points at the
                        // hearth, then walk in along it; twice over
                        for (int pass = 0; pass < 3 && Inner() > 0.3f; pass++)
                        {
                            bool aIn = Flat(tree.A - hearth).magnitude < Flat(tree.B - hearth).magnitude; var inner = Flat(aIn ? tree.A : tree.B); var grip = Flat(aIn ? tree.B : tree.A);
                            var radial = (inner - Flat(hearth)).sqrMagnitude > 0.01f ? (inner - Flat(hearth)).normalized : (grip - inner).normalized;
                            float L2 = Flat(grip - inner).magnitude, reach = Flat(grip - pl.position).magnitude;
                            var swingTo = inner + radial * (L2 + reach); swingTo.y = g.SurfaceHeight(swingTo.x, swingTo.z);
                            yield return Walk(swingTo, 0.2f, 30f); yield return Frames(8);
                            float miss = Vector3.Cross(Flat(grip - inner).normalized, Flat(hearth) - inner).magnitude;
                            Debug.Log($"LOOPC T0 push pass {pass}: swung: the line misses the hearth's middle by {miss:0.00} m, inner end {Inner():0.00} m");
                            // walk in along the line, a step at a time, till the inner end is in the hearth's middle
                            for (float step = 0f; step < 4f && Inner() > 0.3f && Flat(pl.position - hearth).magnitude > 1.3f; step += 0.35f)
                            {
                                var inTo = Flat(pl.position) - radial * Mathf.Min(0.35f, Inner()); inTo.y = g.SurfaceHeight(inTo.x, inTo.z);
                                yield return Walk(inTo, 0.12f, 10f); yield return Frames(6);
                            }
                            Debug.Log($"LOOPC T0 push pass {pass}: walked in: body {Flat(pl.position - hearth).magnitude:0.00} m from the hearth's middle, inner end {Inner():0.00} m, dragged {rig.Dragged == tree}");
                        }
                        yield return GateInput.Tap(Key.F); yield return Frames(4);
                        Check(rig.Dragged == null && Inner() < 0.6f, $"walked into the hearth: pushed in, its inner end {Inner():0.00} m from the hearth's middle; F let go");
            // ---------------- 1b. the tree in, the dying fire fed onto it (sticks lying by the camp: F, the bar, hold Q on the fire) ----------------
            {
                var taken = new HashSet<WoodPiece>();
                for (int i = 0; i < 5; i++)
                {
                    WoodPiece s = null; float sd = float.MaxValue;
                    foreach (var p in rig.W.Pieces) if ((p.Kind == "stick" || p.Kind == "twig") && !p.Held && !p.Carried && !p.AnyHot && !taken.Contains(p) && Flat(p.Mid - fire).magnitude > 1.2f) { float d = Flat(p.Mid - fire).magnitude; if (d < sd) { sd = d; s = p; } }
                    if (s == null) break; taken.Add(s); yield return TakeThing(s.Mid);
                }
                yield return Walk(Stop(hearth, 1.4f), 0.35f); int fed = 0; float kwF = ns.CampKw();
                for (int round = 0; round < 8; round++)
                {
                    if (rig.Hands.Count == 0)
                    {
                        int place = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (!inv.Inv.Slots[i].Empty && inv.Inv.Slots[i].Things[inv.Inv.Slots[i].Count - 1] is WoodPiece) { place = i; break; }
                        if (place < 0) break;
                        if (inv.Inv.Selected != place) yield return GateInput.Tap(GateInput.Digit(place));
                        float w0 = Time.time; while (rig.Live == null && Time.time - w0 < 3f) yield return null;
                        if (rig.Live == null) break;
                    }
                    yield return Look(hearth + Vector3.up * 0.1f, 0.8f); yield return Seconds(0.3f);
                    int n0 = rig.Hands.Count; yield return GateInput.HoldFor(Key.Q, 0.8f); yield return Seconds(0.4f); if (rig.Hands.Count < n0) fed += n0 - rig.Hands.Count;
                }
                if (inv.Inv.Selected >= 0) yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected));
                yield return Seconds(6f);
                Check(fed >= 1 && !loop.RunOver, $"the dying fire fed by hand: {fed} sticks / kindling laid on by hold Q, {kwF:0.00} -> {ns.CampKw():0.00} kW");
            }
                        float tb = Time.time, nextLog = 0f;
                        while (!Burning(tree) && Time.time - tb < 240f)
                        {
                            Warm();
                            if (Time.time - tb >= nextLog)
                            {
                                nextLog += 20f; int hi = 0; for (int q = 1; q < tree.S.Length; q++) if (tree.S[q].Heat > tree.S[hi].Heat) hi = q; var sg = tree.S[hi];
                                string gs = ""; foreach (var gr in rig.W.Groups) if (Flat(gr.At - fire).magnitude < 3f) gs += $"[{gr.Kw:0.0} kW, {gr.Burning} burning, flame {gr.FlameM:0.00} m, {Flat(gr.At - sg.At).magnitude:0.00} m off, dy {sg.At.y - gr.At.y:+0.00;-0.00}] ";
                                Debug.Log($"LOOPC T0 wait {Time.time - tb:0}s: the tree's hottest seg #{hi} heat {sg.Heat:0.00} Q {sg.Q:0.0} kW water {sg.Water:0.00} kg, {Flat(sg.At - fire).magnitude:0.00} m from the middle; inner end {Inner():0.00} m; fire groups {gs}");
                            }
                            yield return null;
                        }
                        catchS = Burning(tree) ? Time.time - tb : -1f;
                        Check(catchS >= 0f, $"the whole tree burns on the fire: flame on it {catchS:0} s after it went in [{Segs(tree)}], the camp {ns.CampKw():0.0} kW");
                    }
                }
            }

            // ---------------- 3. stones and sticks taken; the axe made by hand ----------------
            var items = k.Items;
            ItemThing Nearest(string id) { ItemThing b = null; float bd = float.MaxValue; if (items) foreach (var it in items.ByHand) if (it && it.Id == id) { float d = Flat(it.transform.position - pl.position).magnitude; if (d < bd) { bd = d; b = it; } } return b; }
            for (int i = 0; i < 4 && inv.Inv.CountOf("cobble") < ls.axeStones * 2; i++) { var c = Nearest("cobble"); if (!c) break; yield return TakeThing(c.transform.position); }
            for (int i = 0; i < 8 && inv.Inv.CountOf("stick") < ls.axeSticks * 2; i++)
            {
                WoodPiece s = null; float sd = float.MaxValue;
                foreach (var p in rig.W.Pieces) if (p.Kind == "stick" && !p.Held && !p.Carried && Flat(p.Mid - fire).magnitude > 1.5f) { float d = Flat(p.Mid - pl.position).magnitude; if (d < sd) { sd = d; s = p; } }
                if (s == null) break; yield return TakeThing(s.Mid);
            }
            Check(inv.Inv.CountOf("cobble") >= ls.axeStones * 2 && inv.Inv.CountOf("stick") >= ls.axeSticks * 2, $"stones and sticks taken by F: {inv.Inv.CountOf("cobble")} stones, {inv.Inv.CountOf("stick")} sticks (two axes' worth)");
            int st0 = inv.Inv.CountOf("stick"), co0 = inv.Inv.CountOf("cobble");
            yield return MakeAxeByHand();
            int axeAt = AxePlace(); var w1 = axeAt >= 0 ? inv.Inv.WornAt(axeAt) : null;
            Check(axeAt >= 0 && axeAt < inv.Inv.BarSlots && w1 != null && w1.Full && w1.Max == ls.axeDurability && inv.Inv.CountOf("stick") == st0 - ls.axeSticks && inv.Inv.CountOf("cobble") == co0 - ls.axeStones && ns.Has("axe") && inv.WearShown(axeAt) < 0f && !k.AxeInHand,
                $"Tab, a click on BY HAND's AXE line, Tab: the axe on bar place {axeAt + 1} at full ({(w1 != null ? $"{w1.Left} / {w1.Max}" : "-")}, no bar drawn when full), sticks {st0} -> {inv.Inv.CountOf("stick")}, stones {co0} -> {inv.Inv.CountOf("cobble")}; still empty hands");
            if (axeAt < 0) { Done(); yield break; }

            // ---------------- 3. one thin tree punched down: it lies whole ----------------
            WoodAxe.Standing ThinNear(WoodAxe.Standing not)
            {
                WoodAxe.Standing b = null;
                foreach (var x in axe.Trees) if (x != not && !x.Falling && x.Swings == 0 && loop.Thin(x) && !h.Big.Contains(x) && Flat(x.At - fire).magnitude < 70f && (b == null || Flat(x.At - pl.position).magnitude < Flat(b.At - pl.position).magnitude)) b = x;
                return b;
            }
            var ft = ThinNear(null);
            Check(ft != null, $"a thin dead tree standing: {(ft != null ? $"{ft.ButtCm:0}/{ft.TopCm:0} cm x {ft.H:0.0} m{(ft.Burnt ? " (burnt)" : "")}, {Flat(ft.At - fire).magnitude:0} m from the fire" : "none")}");
            if (ft != null)
            {
                int strikes = loop.FistStrikes(ft), need = ft.Need; var ftAt = ft.At;
                yield return Walk(Stop(ft.At, 1.3f + ft.ButtCm * 0.005f), 0.3f, 150f); yield return Aim(ft.At + Vector3.up * 1.2f);
                int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
                int hf0 = loop.HandFelled, f0 = sw ? sw.Contacts.Count : 0; float tp = Time.time, first = -1f; int sh0 = loop.Shakes, ph0 = LoopSound.Count(LoopSound.PunchHit), kk0 = fb ? fb.Kicks : 0, tl0 = LoopSound.Count(LoopSound.TreeLands);
                GateInput.Mouse(true);
                while (loop.HandFelled == hf0 && Time.time - tp < 200f) { Warm(); if (first < 0f && loop.Strikes >= 1) first = Time.time - tp; yield return null; }
                GateInput.Mouse(false); float punchS = Time.time - tp;
                Check(loop.HandFelled > hf0, $"punched down by the held left mouse: {strikes} strikes in {punchS:0.0} s (the axe's need {need} x {loop.AxeSwingS:0.00} s x {ls.fistAxeTimeX} / {ls.swingS} s a punch); the first punch lands {first:0.00} s after the press (a full draw would be {ls.swingS * (sw ? sw.fistDraw : 0.75f):0.00} s to the punch)");
                SwingCheck(sw, f0, false, "the fist, quick first draw (contact frame kept)");
                yield return Seconds(3f);
                Check(loop.Shakes - sh0 >= strikes && LoopSound.Count(LoopSound.PunchHit) - ph0 >= strikes && (fb ? fb.Kicks : 0) > kk0 && LoopSound.Count(LoopSound.TreeLands) > tl0,
                    $"point 8: every punch shook the trunk ({loop.Shakes - sh0} shakes, shakeDeg {ls.shakeDeg}) and called punch_hit ({LoopSound.Count(LoopSound.PunchHit) - ph0}); it landed: camera kick ({(fb ? fb.Kicks : 0) - kk0}), tree_lands");
                WoodPiece whole = null; var names = new Dictionary<string, int>();
                foreach (var p in rig.W.Pieces) if (p.Id > maxId && Flat(p.Mid - ftAt).magnitude < ft.H + 3f) { names.TryGetValue(p.Name, out int c); names[p.Name] = c + 1; if (whole == null || p.Len > whole.Len) whole = p; }
                string ns2 = ""; foreach (var kv in names) ns2 += $"{kv.Value} {kv.Key}, ";
                Check(whole != null && whole.Len >= ls.wholeTreeMinM && whole.Name == "thin tree", $"it lies whole, as a Night1 felled tree: {ns2.TrimEnd(' ', ',')} (longest {(whole != null ? $"{whole.Len:0.0} m" : "-")})");
            }

            // ---------------- 4. another thin tree felled with the axe (Night1's numbers) ----------------
            var at2 = ThinNear(ft); WoodPiece cutMe = null;
            Check(at2 != null, $"another thin dead tree for the axe: {(at2 != null ? $"{at2.ButtCm:0}/{at2.TopCm:0} cm x {at2.H:0.0} m" : "none")}");
            yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.6f);
            Check(k.AxeInHand, $"the axe's number: the axe in the hand (place {axeAt + 1})");
            if (at2 != null)
            {
                yield return Walk(Stop(at2.At, 1.2f + at2.ButtCm * 0.005f), 0.3f, 150f); yield return Aim(at2.At + Vector3.up * 1.4f);
                int maxId = 0; foreach (var p in rig.W.Pieces) maxId = Mathf.Max(maxId, p.Id);
                int sh0 = loop.Shakes, ah0 = LoopSound.Count(LoopSound.AxeHit);
                int need = at2.Need, sf0 = axe.SwingsFell, c0 = sw ? sw.Contacts.Count : 0, q0 = k.QuickAxeSwings; float tp = Time.time, first = -1f; var at2At = at2.At;
                GateInput.Mouse(true);
                while (!at2.Falling && Time.time - tp < 120f) { Warm(); if (first < 0f && axe.SwingsFell > sf0) first = Time.time - tp; yield return null; }
                GateInput.Mouse(false); float fellS = Time.time - tp;
                Check(at2.Falling && axe.SwingsFell - sf0 <= need, $"felled with the axe: {axe.SwingsFell - sf0} strikes (Night1's need {need}) in {fellS:0.0} s; the first strike lands {first:0.00} s after the press (a full wind-up: {loop.AxeSwingS * 0.62f / 1f:0.00} s before the strike); quick swings {k.QuickAxeSwings - q0}");
                SwingCheck(sw, c0, true, true, "the side swing at a standing tree, quick first wind-up");
                Check(loop.Shakes - sh0 >= axe.SwingsFell - sf0 - 1 && LoopSound.Count(LoopSound.AxeHit) - ah0 >= axe.SwingsFell - sf0, $"point 8: every axe hit shook the trunk ({loop.Shakes - sh0} shakes for {axe.SwingsFell - sf0} hits; the last one starts the fall) and called axe_hit ({LoopSound.Count(LoopSound.AxeHit) - ah0})");
                yield return Seconds(3f);
                foreach (var p in rig.W.Pieces) if (p.Id > maxId && Flat(p.Mid - at2At).magnitude < at2.H + 3f && (cutMe == null || p.Len > cutMe.Len)) cutMe = p;
                Check(cutMe != null && cutMe.Name == "thin tree", $"it lies whole too: '{(cutMe != null ? cutMe.Name : "-")}' {(cutMe != null ? cutMe.Len : 0f):0.0} m");
            }

            // ---------------- 5. one cut by length ----------------
            if (cutMe != null)
            {
                var ax = (cutMe.B - cutMe.A).normalized; var cutAt = cutMe.A + ax * Mathf.Min(1.0f, cutMe.Len * 0.4f); var perp = Vector3.Cross(Vector3.up, Flat(ax)).normalized;
                if (Vector3.Dot(perp, Flat(pl.position - cutAt)) < 0f) perp = -perp;
                yield return Walk(cutAt + perp * 1.0f, 0.3f, 60f); yield return Aim(cutAt + Vector3.up * cutMe.R); yield return Frames(3);
                int r0 = axe.RoundsOff, c0 = sw ? sw.Contacts.Count : 0; float tc = Time.time; float len0 = cutMe.Len;
                GateInput.Mouse(true);
                while (axe.RoundsOff == r0 && Time.time - tc < 90f) { Warm(); yield return null; }
                float cutS = Time.time - tc;
                // held on for two more swings (the swing check leaves the first contact out: it holds the walk up)
                while (sw && OverheadSince(sw, c0) < 3 && Time.time - tc < 90f) { Warm(); yield return null; }
                GateInput.Mouse(false); yield return Frames(6);
                string what = "";
                foreach (var p in rig.W.Pieces) if (Flat(p.Mid - cutAt).magnitude < len0 + 1f && p.Id > cutMe.Id) what += $"{p.Name} {p.Len:0.0} m, ";
                Check(axe.RoundsOff > r0, $"cut by length with the axe in {cutS:0.0} s: {what.TrimEnd(' ', ',')} (the {len0:0.0} m tree)");
                SwingCheck(sw, c0, true, false, "the overhead swing at lying wood, quick first wind-up");
            }

            // ---------------- 6. durability: strike until it breaks; the bar goes down; a new axe at full ----------------
            // the five-minute strike beat outlasts the fed fire: the gate turns the fire's run end off for it (said in the report)
            ls.runEndsWhenFireDies = false; Debug.Log("LOOPC T0 the durability beat runs with runEndsWhenFireDies off (a 5-minute strike beat; the fire is not fed meanwhile)");
            var wa = inv.Inv.WornAt(axeAt);
            Check(wa != null && wa.Left < wa.Max && Mathf.Abs(inv.WearShown(axeAt) - wa.Share) < 0.02f, $"each landed strike cost 1: {(wa != null ? $"{wa.Left} / {wa.Max}" : "-")} left, the bar under its icon drawn at {inv.WearShown(axeAt):0.00}");
            if (wa != null)
            {
                int b0 = k.AxesBroken; float tb = Time.time; var marks = new List<string>(); int nextMark = (wa.Left / 30) * 30;
                WoodPiece lyingT = null; WoodAxe.Standing standT = null; bool pressed = false;
                while (k.AxesBroken == b0 && Time.time - tb < 900f)
                {
                    Warm();
                    if (wa.Left <= nextMark && nextMark > 0) { marks.Add($"{wa.Left} left: bar {inv.WearShown(axeAt):0.00}"); nextMark -= 30; }
                    bool alive = (standT != null && !standT.Falling && axe.Trees.Contains(standT)) || (lyingT != null && rig.W.Pieces.Contains(lyingT) && lyingT.Len > 0.8f && !lyingT.AnyHot);
                    if (!alive)
                    {
                        GateInput.Mouse(false); pressed = false; standT = null; lyingT = null; yield return Frames(30);
                        // a lying stem first (cuts land), else the nearest standing tree
                        foreach (var p in rig.W.Pieces) if (!p.Held && !p.Carried && !p.AnyHot && p.Cm >= 6f && p.Len > 1.6f && p.Kind != "stick" && p.Kind != "twig" && Flat(p.Mid - pl.position).magnitude < 25f && (lyingT == null || Flat(p.Mid - pl.position).magnitude < Flat(lyingT.Mid - pl.position).magnitude)) lyingT = p;
                        if (lyingT == null) foreach (var x in axe.Trees) if (!x.Falling && Flat(x.At - fire).magnitude < 70f && (standT == null || Flat(x.At - pl.position).magnitude < Flat(standT.At - pl.position).magnitude)) standT = x;
                        if (lyingT != null)
                        {
                            var ax = (lyingT.B - lyingT.A).normalized; var cutAt = lyingT.A + ax * 1.0f; var perp = Vector3.Cross(Vector3.up, Flat(ax)).normalized; if (Vector3.Dot(perp, Flat(pl.position - cutAt)) < 0f) perp = -perp;
                            yield return Walk(cutAt + perp * 1.0f, 0.3f, 60f); yield return Aim(cutAt + Vector3.up * lyingT.R); yield return Frames(3);
                        }
                        else if (standT != null) { yield return Walk(Stop(standT.At, 1.2f + standT.ButtCm * 0.005f), 0.3f, 150f); yield return Aim(standT.At + Vector3.up * 1.4f); }
                        else break;
                        if (!k.AxeInHand && inv.Inv.CountOf("axe") > 0) { yield return GateInput.Tap(GateInput.Digit(axeAt)); yield return Seconds(0.6f); }
                        continue;
                    }
                    if (!pressed) { GateInput.Mouse(true); pressed = true; }
                    yield return null;
                }
                GateInput.Mouse(false); yield return Frames(6);
                Check(k.AxesBroken == b0 + 1 && wa.Left == 0 && inv.Inv.CountOf("axe") == 0 && !k.AxeInHand && k.Hint.Contains("breaks") && Shown().Contains("breaks"),
                    $"struck until it broke: after {wa.Max} landed strikes ({Time.time - tb:0} s of this beat) it is gone (axes {inv.Inv.CountOf("axe")}), the help line: \"{k.Hint}\"; the bar on the way: {string.Join("; ", marks)}");
                Check(marks.Count >= 2, $"the bar went down as it wore ({marks.Count} marks)");
                int st1 = inv.Inv.CountOf("stick"), co1 = inv.Inv.CountOf("cobble");
                yield return MakeAxeByHand();
                int a2 = AxePlace(); var w2 = a2 >= 0 ? inv.Inv.WornAt(a2) : null;
                Check(w2 != null && w2 != wa && w2.Full && inv.WearShown(a2) < 0f && inv.Inv.CountOf("stick") == st1 - ls.axeSticks && inv.Inv.CountOf("cobble") == co1 - ls.axeStones,
                    $"a new axe from stone + stick: place {a2 + 1}, {(w2 != null ? $"{w2.Left} / {w2.Max}" : "-")} (full: no bar)");
            }
            if (tree != null) Debug.Log($"LOOPC T0 the whole tree on the fire at the end: [{Segs(tree)}], {(rig.W.Pieces.Contains(tree) ? $"{tree.Kg:0.0} kg left" : "gone to ash")}, the camp {ns.CampKw():0.0} kW");
            var sounds = new System.Text.StringBuilder(); foreach (var id in LoopSound.All) sounds.Append($"{id} {LoopSound.Count(id)}, ");
            Debug.Log($"LOOPC T0 sound hooks called this run: {sounds.ToString().TrimEnd(' ', ',')}; camera kicks {(fb ? fb.Kicks : 0)}; last fire word '{(fb ? fb.FireWord : "")}'");
            Check(LoopSound.Count(LoopSound.CraftAxe) == 2 && LoopSound.Count(LoopSound.ToolBreaks) == 1 && LoopSound.Count(LoopSound.PickUp) > 0 && LoopSound.Count(LoopSound.DragStart) >= 2 && LoopSound.Count(LoopSound.DragEnd) >= 2,
                $"point 8: craft_axe {LoopSound.Count(LoopSound.CraftAxe)}, tool_breaks {LoopSound.Count(LoopSound.ToolBreaks)}, pick_up {LoopSound.Count(LoopSound.PickUp)}, drag_start {LoopSound.Count(LoopSound.DragStart)} / drag_end {LoopSound.Count(LoopSound.DragEnd)}");
            ls.runEndsWhenFireDies = true; // the asset as it was
            yield return Seconds(1f);
            Done();
        }
    }
}
