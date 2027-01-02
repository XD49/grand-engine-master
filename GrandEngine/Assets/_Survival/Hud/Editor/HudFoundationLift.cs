using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // FOUNDATION-1, the director's two words of 1 Jan, in real play (his rows plus grid.foundation,1):
    //   A. "Column and beams is to be place on the foundation": a 1 m and a 2 m column on a block level with the ground and on a block
    //      raised 1 m; a wall piece and a floor on their tops; a block under a standing column and the take-up from under one: refused.
    //   B. "The fire should just stay on top of the foundation": a burning fire with loose ring stones, a hot stone and a lying stick; a
    //      bare burning stick; embers only; the wreck's own fire; a fire BESIDE a raised block; a fire with blocks all round it.
    //      For each: what was there before, what is there after, nothing lost. Then ALT+F5 and ALT+F9.
    //   -liftStills <folder outside git>: a picture of each case, before and after (only when Unity draws: batch mode without -nographics)
    // FORCED where said: raised blocks are set with FoundBlock (the hammer sets a raised block only where the land falls away); the
    // once-a-second rule then lifts what lies inside them, which is the same rule a load uses.
    public static partial class HudGate
    {
        static string flDir = "";
        public static void FoundationLift()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-liftStills"); flDir = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : "";
            if (flDir != "") Directory.CreateDirectory(flDir);
            Begin("foundation_lift.txt", RunFoundationLift());
        }
        static void FlStill(string name, Vector3 at) => FlStillFrom(name, at, at + new Vector3(2.4f, 2.0f, -2.4f));
        static void FlStillFrom(string name, Vector3 at, Vector3 from)
        {
            if (flDir == "" || SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            var cam = O.Valley.Camera.GetComponent<Camera>(); if (!cam) cam = Camera.main; if (!cam) return; const int w = 1600, h = 900; var tp = cam.transform; var p0 = tp.position; var r0 = tp.rotation;
            tp.position = from; tp.rotation = Quaternion.LookRotation(at + Vector3.up * 0.4f - from, Vector3.up);
            var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
            string path = Path.Combine(flDir, name + ".png"); File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t); tp.position = p0; tp.rotation = r0; Log($"   still written: {path}");
        }
        // THE THROW, BY ITS PATH (the Lead 1 Jan): one throw proves nothing. n sticks let go with Q from slightly different places on the
        // floor; each stick's middle is read every frame from the hand until it rests. Where it crosses the floor's plane decides:
        // inside the floor's squares = it went THROUGH the floor (a fault); outside = the throw carried it over the edge (no fault).
        static IEnumerator FlThrows(string name, Vector3 sqA, Vector3 sqB, float top, int squares, int n)
        {
            var inv = fdBag.Inv; var pl = O.Valley.Player.transform; float under = top - GridFloor.Thick; int onTop = 0, over = 0, through = 0, notAsked = 0; string each = "";
            var along = (Flat3(sqB) - Flat3(sqA)).normalized; var mid2 = sqA + along * ((squares - 1) * 0.5f); float half = squares * 0.5f; /* the floor: a row of squares from A on */ var across = new Vector3(-along.z, 0f, along.x);
            System.Func<Vector3, bool> inside = q => Mathf.Abs(Vector3.Dot(Flat3(q) - Flat3(mid2), along)) < half && Mathf.Abs(Vector3.Dot(Flat3(q) - Flat3(mid2), across)) < 0.5f;
            for (int i = 0; i < n; i++)
            {
                // he stands on square B, a little off its middle each time, and faces a point on square A
                var stand = sqB + along * (0.25f * Mathf.Sin(i * 1.7f)) + across * (0.3f * Mathf.Cos(i * 2.3f)); var target = sqA + across * (0.35f * Mathf.Sin(i * 0.9f)) + along * (0.3f * Mathf.Cos(i * 1.3f));
                var d = Flat3(target) - Flat3(stand); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; stand.y = top + 0.15f; O.Valley.Player.Teleport(stand, yaw); O.Valley.Camera.ResetView(yaw); yield return Kept(0.8);
                int place = System.Array.FindIndex(inv.Slots, x => x.Empty); var st = Wood.W.MakeOf("stick", fdBag.settings.stickCm, fdBag.settings.stickLenM, 0f, pl.position, pl.position + Vector3.right);
                if (place < 0 || place >= inv.BarSlots || inv.AddAt(place, "stick", st) != place) { notAsked++; continue; }
                inv.Selected = place; yield return Kept(1.2); if (fdBag.FromBar != st) { notAsked++; continue; }
                var aim = target; aim.y = top + (i % 3) * 0.4f; yield return GateInput.LookAt(O.Valley.Camera, aim, 0.5f, 160); yield return Frames(4);
                yield return GateInput.Tap(UnityEngine.InputSystem.Key.Q);
                Vector3 prev = (st.A + st.B) * 0.5f, cross = Vector3.zero; bool crossed = false; float lowest = prev.y, t0 = Time.time, stillFor = 0f;
                while (Time.time - t0 < 9f && stillFor < 1f)
                {
                    yield return null; var m = (st.A + st.B) * 0.5f;
                    if (!crossed && prev.y >= under && m.y < under) { float u = Mathf.InverseLerp(prev.y, m.y, under); cross = Vector3.Lerp(prev, m, u); crossed = true; }
                    stillFor = !st.Held && (m - prev).sqrMagnitude < 1e-8f ? stillFor + Time.deltaTime : 0f; lowest = Mathf.Min(lowest, m.y); prev = m;
                }
                float low = Mathf.Min(st.A.y, st.B.y) - WoodFireRig.VisR(st); string end;
                if (!crossed) { onTop++; end = $"on the top ({(low - top) * 100f:0} cm)"; }
                else if (inside(cross)) { through++; end = $"THROUGH the floor at {Vector3.Dot(Flat3(cross) - Flat3(mid2), along):0.00} m along, {Vector3.Dot(Flat3(cross) - Flat3(mid2), across):0.00} m across"; }
                else { over++; end = $"over the edge at {Vector3.Dot(Flat3(cross) - Flat3(mid2), along):0.00} along, {Vector3.Dot(Flat3(cross) - Flat3(mid2), across):0.00} across{(inside(prev) ? ", rolled under" : "")}"; }
                each += $"\nHUD1       throw {i + 1}: {end}";
                if (Wood.W.Pieces.Contains(st) && !st.Held) Wood.W.Pieces.Remove(st); // cleared away, so the next throw meets a bare floor
                yield return Frames(3);
            }
            Say(through == 0 && onTop + over > 0, $"{name}: {n} sticks let go with Q, each from another place and aim, each one's middle read every frame until it rests (the floor: top {top:0.00}, underside {under:0.00}, {half * 2f:0.0} m by 1 m): {onTop} came to lie on the top, {over} went over the edge (the throw), {through} went THROUGH the floor, {notAsked} not asked{each}");
        }
        // THE REAL DROP (the Lead 1 Jan): he stands on one square of a floor or of blocks, faces the next, and lets a stick go by the game's
        // own two ways: out of the window (LoopInventory.DropOut), and from his hand with Q (F only takes: F-TAKE-ONLY). Each stick must lie on the top, not under it.
        static IEnumerator FlDrop(string name, Vector3 sqA, Vector3 sqB, float top, string still)
        {
            var inv = fdBag.Inv; var pl = O.Valley.Player.transform;
            for (int way = 0; way < 2; way++)
            {
                Vector3 stand = way == 0 ? sqA : sqB, target = way == 0 ? sqB : sqA; var d = Flat3(target) - Flat3(stand); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                stand.y = top + 0.15f; O.Valley.Player.Teleport(stand, yaw); O.Valley.Camera.ResetView(yaw); yield return Kept(1.2); // put exactly there (Place would put him on the land under a floor)
                string how = way == 0 ? "out of the window" : "from his hand with Q";
                if (Mathf.Abs(pl.position.y - top) > 0.2f) { Say(false, $"{name}, {how}: he stands on it ({pl.position.y - top:0.00} m from its top)"); continue; }
                int place = System.Array.FindIndex(inv.Slots, x => x.Empty);
                var st = Wood.W.MakeOf("stick", fdBag.settings.stickCm, fdBag.settings.stickLenM, 0f, pl.position, pl.position + Vector3.right);
                if (place < 0 || inv.AddAt(place, "stick", st) != place) { Say(false, $"{name}, {how}: FORCED: a stick in his pack"); continue; }
                if (way == 0) { fdBag.DropOut(place, 1); yield return Kept(2.5); }
                else
                {
                    if (place >= inv.BarSlots) { Log($"   {name}, {how}: NOT ASKED: no free bar place for the stick"); inv.TakeFrom(place); continue; }
                    inv.Selected = place; yield return Kept(1.5);
                    if (fdBag.FromBar != st) { Log($"   {name}, {how}: NOT ASKED: the stick did not come up into his hand"); continue; }
                    var aim = target; aim.y = top; yield return GateInput.LookAt(O.Valley.Camera, aim, 0.6f, 160); yield return Frames(5);
                    yield return GateInput.Tap(UnityEngine.InputSystem.Key.Q); yield return Kept(3.5); for (int w = 0; w < 12 && st.Held; w++) yield return Kept(0.5); // it is "held" until it has landed
                    if (st.Held) Log($"   {name}, {how}: after 9.5 s the stick is still held: it is {(Mathf.Min(st.A.y, st.B.y) - top) * 100f:0} cm from the top, {(Flat3((st.A + st.B) * 0.5f) - Flat3(pl.position)).magnitude:0.00} m from him; in his hand: {fdBag.FromBar == st}; the bar place holds '{(inv.Slots[place].Empty ? "" : inv.Slots[place].Id)}'");
                }
                var mid = (st.A + st.B) * 0.5f; float low = Mathf.Min(st.A.y, st.B.y) - WoodFireRig.VisR(st), land = FdH(mid.x, mid.z);
                bool lies = !st.Held && Wood.W.Pieces.Contains(st), over = (Flat3(mid) - Flat3(sqA)).magnitude < 0.5f || (Flat3(mid) - Flat3(sqB)).magnitude < 0.5f;
                string said = $"{name}, {how}: the stick lies {(low - top) * 100f:0} cm from its top, {low - land:0.00} m over the snow, {(Flat3(mid) - Flat3(target)).magnitude:0.00} m from the middle of the square he faced (he stands {pl.position.y - top:0.00} m over the top)";
                if (!lies) Say(false, $"{name}, {how}: the stick left him and lies in the world (held {st.Held}; he read '{fdBag.LastSay}')");
                else if (!over) Log($"   NOT SHOWN: {said}: it came to lie beside the two squares");
                else Say(low > top - 0.05f && low < top + 0.15f, said);
                var at = target; at.y = top; FlStill(still + (way == 0 ? "_1_out_of_the_window" : "_2_from_the_hand"), at);
            }
        }
        // a floor as high as the check can stand one (two wall pieces, one on the other, then the floor): FORCED
        static GridFloor FlHighFloor(GridBuild g, GridBuild.Slab s, Vector2Int k, out string why)
        {
            why = ""; GridWall w = null;
            for (int lv = 0; lv < 3 && !w; lv++) if (g.PieceOk(s, k, lv, out why)) w = g.SetWall(s, k, lv);
            if (!w) return null; var top = w;
            for (int lv = w.Level + 1; lv <= w.Level + 4; lv++) if (g.PieceOk(s, k, lv, out _)) { var w2 = g.SetWall(s, k, lv); if (w2) { top = w2; break; } }
            for (int lv = top.Level + 1; lv <= top.Level + 4; lv++) { float t = g.BaseY(s, k, lv); if (g.FloorOk(s, k, lv, t, out why)) return g.SetFloor(s, k, lv, t); }
            return null;
        }
        // the wood over one square: under a height, and on or over it
        static List<WoodPiece> FlUnder(GridBuild.Slab s, Vector2Int k, float y) => FlWood(s, k).Where(p => Mathf.Max(p.A.y, p.B.y) < y).ToList();
        static List<WoodPiece> FlAtSq(Vector3 cell, float yaw, bool under, float y) => Wood.W.Pieces.Where(p => { if (p.Held) return false; var d = Quaternion.Euler(0f, -yaw, 0f) * ((p.A + p.B) * 0.5f - cell); return Mathf.Abs(d.x) <= 0.5f && Mathf.Abs(d.z) <= 0.5f && (Mathf.Max(p.A.y, p.B.y) < y) == under; }).ToList();
        // the lowest drawn point of a piece OVER a square (a stick tipped over a block's edge hangs its low end outside: that end is in the open, not inside)
        static float FlLowOver(GridBuild.Slab s, Vector2Int k, WoodPiece p)
        {
            float lo = float.MaxValue; for (int i = 0; i <= 10; i++) { var q = Vector3.Lerp(p.A, p.B, i / 10f); if (FlInSq(s, k, q)) lo = Mathf.Min(lo, q.y); }
            return lo - WoodFireRig.VisR(p);
        }
        static float FlNone(out float cm) { cm = 0f; return 0f; }
        // how deep a stone stands in a stick, as a share of the stone's height (a stone is set on the block's top, not on wood lying there)
        static float FlStoneDeep(IEnumerable<ItemThing> things, out float deepest)
        {
            deepest = 0f; float ofStone = 0f;
            foreach (var t in things)
            {
                if (!t) continue; var c = t.GetComponentInChildren<Collider>(); if (!c) continue; var bd = c.bounds; float rs = Mathf.Min(bd.extents.x, bd.extents.z);
                foreach (var p in Wood.W.Pieces)
                {
                    if (p.Held || p.AllAsh) continue; var ab = p.B - p.A; float u = Mathf.Clamp01(Vector3.Dot(bd.center - p.A, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude)); var q = p.A + ab * u;
                    float flat = (Flat3(q) - Flat3(bd.center)).magnitude, r = WoodFireRig.VisR(p); if (flat > rs + r) continue;
                    float into = Mathf.Min(bd.max.y, q.y + r) - Mathf.Max(bd.min.y, q.y - r); if (into > deepest) { deepest = into; ofStone = into / Mathf.Max(0.01f, bd.size.y); }
                }
            }
            return ofStone;
        }
        // A FIRE BY ITS PIECES (the Lead 1 Jan): a count of middles over one square was the wrong claim. Each piece by its id tells apart:
        // burnt up (it burned and its weight went into the fire: fine), counted in or out because its middle crossed the square's line
        // (fine, named), and vanished or new from nothing (a fault). No weight may come from nothing.
        sealed class FlSnap { public List<WoodPiece> P; public Dictionary<int, float> Kg = new Dictionary<int, float>(); public HashSet<int> In = new HashSet<int>(), Lit = new HashSet<int>(), World = new HashSet<int>(); public Vector3 At; }
        static FlSnap FlSnapOf(GridBuild.Slab s, Vector2Int k, Vector3 at)
        {
            var n = new FlSnap { At = at, P = Wood.W.Pieces.Where(p => !p.Held && (Flat3((p.A + p.B) * 0.5f) - Flat3(at)).magnitude < 2.5f).ToList() };
            foreach (var p in Wood.W.Pieces) n.World.Add(p.Id);
            foreach (var p in n.P) { n.Kg[p.Id] = p.Kg; if (FlInSq(s, k, (p.A + p.B) * 0.5f)) n.In.Add(p.Id); if (p.AnyBurning || p.AnyHot) n.Lit.Add(p.Id); }
            return n;
        }
        static bool FlSame(FlSnap b, GridBuild.Slab s, Vector2Int k, out string said)
        {
            int burnt = 0, vanished = 0, fresh = 0; float kg0 = 0f, kg1 = 0f; string crossed = "", lost = "", born = "";
            foreach (var p in b.P)
            {
                kg0 += b.Kg[p.Id];
                if (!Wood.W.Pieces.Contains(p)) { if (b.Lit.Contains(p.Id)) { burnt++; lost += $" {p.Id} burnt up ({b.Kg[p.Id]:0.000} kg)"; } else { vanished++; lost += $" {p.Id} VANISHED unlit ({b.Kg[p.Id]:0.000} kg)"; } continue; }
                kg1 += p.Kg; bool now = FlInSq(s, k, (p.A + p.B) * 0.5f); if (now != b.In.Contains(p.Id)) crossed += $" {p.Id} {(now ? "into" : "out of")} the square";
            }
            foreach (var p in Wood.W.Pieces) if (!p.Held && !b.World.Contains(p.Id) && (Flat3((p.A + p.B) * 0.5f) - Flat3(b.At)).magnitude < 2.5f) { fresh++; born += $" {p.Id} NEW ({p.Kg:0.000} kg)"; }
            said = $"by ids, {b.P.Count} pieces within 2.5 m before: {burnt} burnt up, {vanished} vanished, {fresh} new from nothing; middles that crossed the square's line:{(crossed == "" ? " none" : crossed)};{lost}{born} weight {kg0:0.000} kg before, {kg1:0.000} kg after";
            return vanished == 0 && fresh == 0 && kg1 <= kg0 + 0.0005f;
        }
        // each stone's underside against the block's top (the Lead 1 Jan: the ring's stones seemed to hang in the air)
        static void FlStonesRest(string when, Vector3 cell, float yaw, float top)
        {
            int n = 0, bad = 0; float lo = float.MaxValue, hi = float.MinValue; string each = "";
            foreach (var t in Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None))
            {
                var d = Quaternion.Euler(0f, -yaw, 0f) * (t.transform.position - cell); if (Mathf.Abs(d.x) > 0.5f || Mathf.Abs(d.z) > 0.5f || t.transform.position.y < top - 0.5f) continue;
                var c = t.GetComponentInChildren<Collider>(); float under = (c ? c.bounds.min.y : t.transform.position.y) - top; n++; lo = Mathf.Min(lo, under); hi = Mathf.Max(hi, under); each += $" {under * 100f:0.0}"; if (under > 0.03f || under < -0.03f) bad++;
            }
            Say(n > 0 && bad == 0, $"   {when}: each stone's underside against the block's top, cm:{each} ({n} stones, {bad} more than 3 cm off; lowest {lo * 100f:0.0}, highest {hi * 100f:0.0})");
        }
        static bool FlInSq(GridBuild.Slab s, Vector2Int k, Vector3 p) { var d = Quaternion.Euler(0f, -s.Yaw, 0f) * (p - fdG.CellWorld(s, k)); return Mathf.Abs(d.x) <= 0.5f && Mathf.Abs(d.z) <= 0.5f; }
        static List<WoodPiece> FlWood(GridBuild.Slab s, Vector2Int k) => Wood.W.Pieces.Where(p => !p.Held && FlInSq(s, k, (p.A + p.B) * 0.5f)).ToList();
        struct FlSt { public int N, Burn, Hot, Left; public float Low, High; public override string ToString() => $"{N} pieces, {Burn} with flame, {Hot} hot, {Left} parts not yet ash"; }
        static FlSt FlState(List<WoodPiece> ps)
        {
            var r = new FlSt { Low = float.MaxValue, High = float.MinValue };
            foreach (var p in ps)
            {
                r.N++; if (p.AnyBurning) r.Burn++; if (p.AnyHot) r.Hot++; foreach (var sg in p.S) if (sg.S != SegState.Ash) r.Left++;
                r.Low = Mathf.Min(r.Low, Mathf.Min(p.A.y, p.B.y) - WoodFireRig.VisR(p)); r.High = Mathf.Max(r.High, Mathf.Max(p.A.y, p.B.y));
            }
            return r;
        }
        static ItemThing FlStone(Vector3 at, int n, float hotC)
        {
            var items = Object.FindAnyObjectByType<ItemsRig>(); if (!items) return null;
            at.y = FdH(at.x, at.z) + 0.06f; var t = items.SetByHand("cobble", at, 37f * n, 200000 + n); if (!t) return null;
            if (hotC > 0f) HotStones.Put(string.IsNullOrEmpty(t.Key) ? (object)t : t.Key, t.transform.position, hotC, Mathf.Max(1f, t.MassKg), O.Snow.AirC, O.Valley.Ground.PlayTime, t);
            return t;
        }
        // one fire case on a square that gets a RAISED block (FORCED): said what was there, what is there after
        static IEnumerator FlCase(GridBuild.Slab s, Vector2Int k, int lv, string what, string still, System.Action<Vector3> make, bool stones)
        {
            var g = fdG; var at = Ground(g.CellWorld(s, k)); make(at);
            var ring = new List<ItemThing>(); ItemThing hot = null; WoodPiece lying = null;
            if (stones)
            {
                for (int i = 0; i < 6; i++) { var t = FlStone(at + Quaternion.Euler(0f, 60f * i, 0f) * Vector3.forward * 0.4f, k.x * 10 + i, 0f); if (t) ring.Add(t); }
                hot = FlStone(at + new Vector3(0.22f, 0f, 0.22f), k.x * 10 + 7, 240f);
                var la = at + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(-0.3f, 0.06f, -0.38f); lying = Wood.W.Make("stick", 0.1f, la, la + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(0.6f, 0f, 0f)); Wood.W.Pieces.Add(lying);
            }
            yield return Kept(4);
            var was = FlWood(s, k); var before = FlState(was); float air = O.Snow.AirC, hotC0 = hot ? LoopHotStone.LyingC(hot, air) : 0f; int ringIn = ring.Count(t => t && FlInSq(s, k, t.transform.position));
            Log($"   {what}: before the block: {before}{(stones ? $"; {ring.Count} ring stones laid ({ringIn} of them inside the square), a hot stone at {hotC0:0} degrees, an unlit stick lying" : "")}");
            FlStill(still + "_1_before", at);
            float deep0 = stones ? FlStoneDeep(ring.Concat(new[] { hot }), out float deepCm0x) : FlNone(out deepCm0x), deepCm0 = deepCm0x;
            var at2 = new Vector2(at.x, at.z); int ring0 = FireRocks.Count(at, FireRocks.Near.ToList()); float shel0 = FireRocks.RingShelter(at2, Vector2.right, FireRocks.Near.ToList());
            g.FoundBlock(s, k, lv); g.FoundRecount(s); fdForced++;
            yield return Kept(3);
            float top = g.BaseY(s, k, lv); var after = FlState(FlWood(s, k)); int ash = 0, beside = 0; string where = "";
            foreach (var p in was) { if (!Wood.W.Pieces.Contains(p) || p.AllAsh) ash++; else if (!FlInSq(s, k, (p.A + p.B) * 0.5f)) { beside++; where += $" {p.Name} now {(Flat3((p.A + p.B) * 0.5f) - Flat3(at)).magnitude:0.00} m from the middle, {(Mathf.Min(p.A.y, p.B.y) - top) * 100f:0} cm from the top;"; } }
            if (ash + beside > 0) Log($"   {what}: of the {was.Count} pieces before: {ash} burnt to ash, {beside} lie beside the square now:{where}");
            // WHAT MUST BE TRUE (the Lead 1 Jan; before, the check wanted every piece on the top): every piece is on the top or in the open
            // beside the block, none inside or under it, none missing, and at least half on the top. A loose round stick that settles
            // anew may roll off the block's edge: it lies in sight and still burns.
            int onTop = 0, inside = 0; foreach (var p in was) { if (!Wood.W.Pieces.Contains(p) || p.AllAsh || !FlInSq(s, k, (p.A + p.B) * 0.5f)) continue; if (FlLowOver(s, k, p) > top - 0.08f) onTop++; else { inside++; Log($"   INSIDE OR UNDER: piece {p.Id} ({p.Kind}, drawn radius {WoodFireRig.VisR(p) * 100f:0.0} cm): ends {(p.A.y - top) * 100f:0} and {(p.B.y - top) * 100f:0} cm from the top, its lowest point over the square {(FlLowOver(s, k, p) - top) * 100f:0} cm"); }
                if (Mathf.Min(p.A.y, p.B.y) - WoodFireRig.VisR(p) <= top - 0.08f && FlLowOver(s, k, p) > top - 0.08f) Log($"   piece {p.Id} is tipped over the block's edge: its low end hangs {(top - Mathf.Min(p.A.y, p.B.y)) * 100f:0} cm under the top, outside the square"); }
            Say(onTop + inside + ash + beside == was.Count && inside == 0 && onTop > 0 && onTop * 2 >= was.Count - ash && (after.Hot > 0) == (before.Hot > 0) && (after.Burn > 0) == (before.Burn > 0),
                $"{what}, a block raised {lv * 0.5f:0.#} m set on its square (FORCED): after 3 s: of {was.Count} pieces {onTop} on the top, {beside} rolled off and lie in the open beside the block, {inside} inside or under it, {ash} burnt to ash, 0 missing; on the top: {after}; its lowest point {(after.Low - top) * 100f:0} cm from the block's top, it went up {(after.Low - before.Low):0.00} m (before: {before})");
            if (stones)
            {
                int up = ring.Count(t => t && FlInSq(s, k, t.transform.position) && t.transform.position.y > top - 0.02f), below = ring.Count(t => t && FlInSq(s, k, t.transform.position) && t.transform.position.y <= top - 0.02f), gone = ring.Count(t => !t);
                Say(below == 0 && gone == 0, $"   its ring stones: {up} on the block's top, {below} left inside the block, {gone} gone, {ring.Count - up - below - gone} lie outside the square on the land beside the block");
                Say(hot && hot.transform.position.y > top - 0.02f && Mathf.Abs(LoopHotStone.LyingC(hot, air) - hotC0) < 25f, $"   the hot stone: {(hot ? $"{(hot.transform.position.y - top) * 100f:0} cm over the top, {LoopHotStone.LyingC(hot, air):0} degrees (was {hotC0:0})" : "GONE")}");
                { bool there = lying != null && Wood.W.Pieces.Contains(lying), over = there && FlInSq(s, k, (lying.A + lying.B) * 0.5f);
                  Say(there && (!over || Mathf.Min(lying.A.y, lying.B.y) > top - 0.08f), $"   the unlit stick: {(there ? over ? $"lies {(Mathf.Min(lying.A.y, lying.B.y) - top) * 100f:0} cm over the top" : $"lies in the open beside the block, {(top - Mathf.Min(lying.A.y, lying.B.y)) * 100f:0} cm under its top (its middle is outside the square: not lifted, not inside)" : "GONE")}"); }
            }
            if (stones)
            {
                FlStonesRest("3 s after the lift", g.CellWorld(s, k), s.Yaw, top);
                // the stones still belong to the fire: the ring's count and its shelter from the wind, as the fire's own rule reads them
                int ring1 = FireRocks.Count(at, FireRocks.Near.ToList()); float shel1 = FireRocks.RingShelter(at2, Vector2.right, FireRocks.Near.ToList());
                Say(ring1 == ring0 && Mathf.Abs(shel1 - shel0) < 0.02f, $"   the ring still counts as a ring: {ring1} stones round the fire (before {ring0}), its shelter from the wind {shel1:0.00} (before {shel0:0.00}); the fire's rule sees {FireRocks.Near.Count} stones near him");
                // how deep a stone stands in a stick (it is set on the block's top, not on wood lying there)
                float ofStone = FlStoneDeep(ring.Concat(new[] { hot }), out float deepest);
                Log($"   SAID ONLY (the Lead 1 Jan: accepted for 2 January, after it a stone in wood is moved out to the wood's edge): the deepest a stone stands in a stick: {deepest * 100f:0.0} cm, {ofStone * 100f:0} % of the stone's height; before the lift, on the land: {deepCm0 * 100f:0.0} cm, {deep0 * 100f:0} %");
                // the warm stone picked up from the lifted ring, his own way: he stands on the land beside the block, looks at it, F
                if (hot)
                {
                    int took0 = LoopHotStone.I ? LoopHotStone.I.Took : -1; float c0 = LoopHotStone.LyingC(hot, air); var hp = hot.transform.position;
                    O.Move.Place(Ground(at + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(1.15f, 0f, 0.22f)), 0f); yield return Kept(1);
                    int fs = 0; string read = ""; // F takes what he looks at: a ring stone may lie before the warm one, so up to 8 times
                    while (hot && fs < 8) { yield return GateInput.LookAt(O.Valley.Camera, hp + Vector3.up * 0.04f, 0.5f, 160); yield return Frames(5); yield return GateInput.Tap(UnityEngine.InputSystem.Key.F); yield return Frames(8); fs++; read += $" '{fdBag.LastSay}'"; }
                    int took1 = LoopHotStone.I ? LoopHotStone.I.Took : -1; bool gone = !hot; Log($"   F pressed {fs} time(s) looking at the warm stone; he read:{read}");
                    Say(gone && took1 == took0 + 1, $"   the warm stone picked up from the lifted ring with F (he stands on the land beside the block, {Vector3.Distance(O.Valley.Player.transform.position, hp):0.00} m from it): {(gone ? "it left the block" : "IT STILL LIES THERE")}, warm stones taken {took0} > {took1}; it lay at {c0:0} degrees; he read '{fdBag.LastSay}'");
                }
                bool again = g.BlockOk(s, k, out _, out string whyAgain); Log($"   a second block on the same square (stacked, or raised again): {(again ? "ALLOWED" : "refused: '" + whyAgain + "'")}: the game has no stacking today, so the stones are lifted once");
            }
            FlStill(still + "_2_after", new Vector3(at.x, top, at.z));
            if (stones) { var side = Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(1.2f, 0f, 2.2f); FlStillFrom(still + "_3_after_from_the_side", new Vector3(at.x, top, at.z), new Vector3(at.x, top + 0.5f, at.z) + side); }
            string load = g.FoundLoad(s, k); Say(load != "", $"   taking this block up is refused while it carries them: '{load}'");
        }

        static IEnumerator RunFoundationLift()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var g = fdG = GridBuild.Live; fdBag = Object.FindAnyObjectByType<LoopInventory>(); fdForced = 0;
            Say(g && fdBag && fdBag.Inv != null && GridBuild.FoundOn, $"the builder is in the world, he has a pack, grid.frame and grid.foundation are on ({GridBuild.FrameOn}, {FoundSettings.On})");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.FoundOn) yield break;
            var inv = fdBag.Inv;
            yield return ForestCalm();
            var he = forestHe;
            FdStock();
            if (inv.CountOf(GridBuild.HammerId) == 0) inv.Add(GridBuild.HammerId, GridBuild.HammerId);
            int hs = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);

            // the two flattest places near him, 40 m apart at least
            var cand = new List<(float e, Vector3 p)>();
            for (float x = -120f; x <= 120f; x += 5f) for (float z = -120f; z <= 120f; z += 5f)
            {
                var p = he + new Vector3(x, 0f, z); if (new Vector2(x, z).magnitude < 15f) continue;
                float e = FdDeg(p); foreach (var o in new[] { new Vector3(5f, 0f, 0f), new Vector3(-5f, 0f, 0f), new Vector3(0f, 0f, 5f), new Vector3(0f, 0f, -5f), new Vector3(10f, 0f, 0f), new Vector3(15f, 0f, 0f) }) e = Mathf.Max(e, FdDeg(p + o));
                cand.Add((e, p));
            }
            cand.Sort((a, b) => a.e.CompareTo(b.e));
            Vector3 best = Ground(cand[0].p), second = Ground(cand.First(c => (c.p - cand[0].p).magnitude >= 40f).p);
            float YawAt(Vector3 p) { var gr = FdGrad(p); var u = gr.sqrMagnitude > 1e-6f ? new Vector3(gr.x, 0f, gr.y).normalized : Vector3.forward; return Mathf.Atan2(u.x, u.z) * Mathf.Rad2Deg; }
            string P(GridWall w) => $"{w.transform.position.x:0.00},{w.transform.position.y:0.00},{w.transform.position.z:0.00} column {w.Column} high {w.High} sink {w.Sink:0.00}";

            // ---- A. columns on blocks ----
            float yaw = YawAt(best);
            Log($"--- A. columns on blocks: a build at ({best.x:0}, {best.z:0}), the land there {FdDeg(best):0.0} degrees");
            O.Move.Place(Ground(best + Quaternion.Euler(0f, yaw, 0f) * new Vector3(2f, 0f, -6f)), yaw); yield return Kept(1);
            g.FoundSet(0, null, default, best, yaw); var cs = g.Slabs[g.Slabs.Count - 1];
            for (int i = 1; i <= 4; i++) { var k = new Vector2Int(i, 0); if (g.BlockOk(cs, k, out _, out _)) g.FoundSet(0, cs, k, best, yaw); else { g.FoundBlock(cs, k, 0); fdForced++; } }
            for (int i = 0; i <= 4; i++) { g.FoundBlock(cs, new Vector2Int(i, -3), 2); fdForced++; }
            g.FoundRecount(cs); yield return Kept(1);
            GridWall Col(Vector2Int k, GridBuild.Piece p, string where)
            {
                bool ok = g.ColumnOk(cs, k, p, out int lv, out float sink, out string why); var w = ok ? g.SetColumn(cs, k, p) : null;
                float top = cs.Cells[k].Block ? g.BaseY(cs, k, cs.Cells[k].BlockLv) : float.NaN;
                if (!w) { Say(false, $"a {GridBuild.ColSteps(p) * 0.5f:0.#} m column on {where}: REFUSED: '{why}'"); return null; }
                float colTop = g.BaseY(cs, k, w.Level) + GridWall.LevelH, foot = colTop - w.High * GridBuild.StepM - w.Sink;
                Say(w.Column && Mathf.Abs(w.Sink) < 0.001f && Mathf.Abs(foot - top) < 0.01f, $"a {GridBuild.ColSteps(p) * 0.5f:0.#} m column on {where}: set; its foot {(foot - top) * 100f:0.0} cm from the block's top, {w.Sink:0.00} m sunk, its top {colTop - top:0.00} m over the block");
                return w;
            }
            var cA = Col(new Vector2Int(1, 0), GridBuild.Piece.Column, "a block level with the ground");
            var cB = Col(new Vector2Int(3, 0), GridBuild.Piece.ColumnTall, "a block level with the ground");
            var cC = Col(new Vector2Int(1, -3), GridBuild.Piece.Column, "a block raised 1 m");
            var cD = Col(new Vector2Int(3, -3), GridBuild.Piece.Column, "a block raised 1 m");
            var cE = Col(new Vector2Int(2, -3), GridBuild.Piece.ColumnTall, "a block raised 1 m");
            Log("   THE BEAM: the game has no beam piece yet (GridColumns.cs: 'Not in yet: ... the beam'). What can be checked is what a column's top carries: a wall piece and a floor");
            if (cA) { int lw = cA.Level + GridBuild.Up(cs); bool ok = g.PieceOk(cs, cA.K, lw, out string why); var w = ok ? g.SetWall(cs, cA.K, lw) : null; Say(w, $"a wall piece on the top of the column that stands on a block: {(w ? "set" : "REFUSED: '" + why + "'")}"); }
            int floors = 0; string fWhy = "";
            foreach (var c in new[] { cC, cD })
                if (c) { int lf = c.Level + 2; float ft = g.BaseY(cs, c.K, lf); if (g.FloorOk(cs, c.K, lf, ft, out string why) && g.SetFloor(cs, c.K, lf, ft)) floors++; else fWhy = why; }
            Say(floors == 2, $"a floor on the top of each of the two 1 m columns that stand on raised blocks: {floors} of 2 set{(fWhy != "" ? ": '" + fWhy + "'" : "")}");
            if (cC) { int lf = cC.Level + 2; float ft = g.BaseY(cs, cC.K, lf); var m = g.CellWorld(cs, cC.K); var a = m + new Vector3(-0.3f, 0f, 0f); var b = m + new Vector3(0.3f, 0f, 0f); a.y = b.y = ft + 0.25f;
              yield return Kept(1.2); float rest = Wood.RestY(a, b, 0.03f, null) - 0.03f;
              Say(Mathf.Abs(rest - ft) < 0.03f, $"a stick let go 25 cm over that floor rests on the floor by the wood's own rest rule: {(rest - ft) * 100f:0.0} cm from the floor's top (the land is {ft - FdH(m.x, m.z):0.00} m below). Asked of the rule, not dropped from his hand"); }
            if (cC && cD) { var kb = new Vector2Int(2, -3); int lf = cC.Level + 2; float ft = g.BaseY(cs, kb, lf); bool ok = g.FloorOk(cs, kb, lf, ft, out string why); Log($"   a floor on the square BETWEEN the two columns, at their tops' level (a 2 m column stands on that square): {(ok ? "allowed" : "refused: '" + why + "'")} (said only: no beam carries it yet)"); }
            { var kg = new Vector2Int(5, 0); bool okc = g.ColumnOk(cs, kg, GridBuild.Piece.Column, out _, out float sk, out string whyC); var w = okc ? g.SetColumn(cs, kg, GridBuild.Piece.Column) : null;
              if (!w) { string why1 = whyC; okc = g.ColumnOk(cs, kg, GridBuild.Piece.ColumnTall, out _, out sk, out whyC); w = okc ? g.SetColumn(cs, kg, GridBuild.Piece.ColumnTall) : null; Log($"   a 1 m column on the bare ground beside the blocks: '{why1}'; the 2 m column: {(w ? "set" : "'" + whyC + "'")}"); }
              if (!w) Log($"   a column on the bare ground beside the blocks could not be set ('{whyC}'): the block-under-a-column case is not asked");
              else { bool okb = g.BlockOk(cs, kg, out _, out string whyB); Say(!okb && whyB != "", $"a block on the square where a column stands in the earth ({sk:0.00} m sunk): refused: '{whyB}'"); } }
            // by hand: the right mouse on the block under column A
            if (hs >= inv.BarSlots) { int fb = System.Array.FindIndex(inv.Slots, x => x.Empty); if (fb >= 0 && fb < inv.BarSlots) { inv.TakeFrom(hs); hs = inv.AddAt(fb, GridBuild.HammerId, GridBuild.HammerId); Log($"   FORCED: the hammer moved from the pack to bar place {fb + 1} (with pickups going to the pack it lay there)"); } }
            if (hs >= 0 && hs < inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(hs)); yield return Frames(4); }
            if (!g.HammerInHand && hs >= 0 && hs < inv.BarSlots) { inv.Selected = hs; yield return Frames(4); }
            if (cA && g.HammerInHand)
            {
                var k = cA.K; float top = g.BaseY(cs, k, cs.Cells[k].BlockLv); var look = g.CellWorld(cs, new Vector2(k.x + 0.36f, k.y - 0.36f)); look.y = top;
                O.Move.Place(Ground(g.CellWorld(cs, new Vector2(k.x + 0.36f, k.y - 2.6f))), cs.Yaw); yield return Kept(0.8);
                yield return GateInput.LookAt(O.Valley.Camera, look, 0.6f, 160); yield return Frames(6);
                int b0 = g.BlocksOf(cs); GridBuild.GateRight = true; yield return Frames(8);
                Say(g.BlocksOf(cs) == b0, $"the right mouse on the block under the column (the hammer in his hand, aimed at the block's top beside the column): the block {(g.BlocksOf(cs) == b0 ? "stays" : "IS TAKEN UP")}, the column {(cA ? "stands" : "was taken down instead")}; he read '{g.LastLine}'");
                if (cA) { float foot = cA.transform.position.y; Log($"   the column after that: at ({cA.transform.position.x:0.00}, {foot:0.00}, {cA.transform.position.z:0.00}), the block's top at {top:0.00}"); }
            }
            else Log("   the right mouse on the block under the column: not asked (no hammer in his hand)");
            // the real drop: a floor of two squares and two blocks in a row, laid by the check beside the columns
            {
                Vector2Int f1 = new Vector2Int(0, 4), f2 = new Vector2Int(1, 4), b1 = new Vector2Int(0, 3), b2 = new Vector2Int(1, 3); // the floor beside the blocks: a build of blocks has squares only round what stands
                Vector3 pf1 = g.CellWorld(cs, f1), pf2 = g.CellWorld(cs, f2); float fTop = 0f;
                g.FoundBlock(cs, b1, 0); g.FoundBlock(cs, b2, 0); g.FoundRecount(cs); fdForced += 2; yield return Frames(3);
                var fl1 = FbFloor(g, cs, f1, out _, out string fw1); var fl2 = FbFloor(g, cs, f2, out _, out string fw2); g.FoundRecount(cs); fdForced += 2; // each on a wall piece of its own square, as he builds one (a floor laid alone falls)
                if (!fl1 || !fl2) Log($"   the floor for the drop: '{fw1}' '{fw2}'"); else if (Mathf.Abs(fl1.TopY - fl2.TopY) > 0.01f) Log($"   the two floor squares are not level: {fl1.TopY - fl2.TopY:0.00} m apart");
                yield return Kept(1.5);
                if (fl1 && fl2) { float ft = fl1.Col ? fl1.Col.bounds.max.y : fTop; Log($"   FORCED: a wooden floor of two squares, its top {ft - FdH(pf1.x, pf1.z):0.00} m over the snow, and two blocks in a row");
                    yield return FlDrop("a stick dropped on a wooden floor", pf1, pf2, ft, "A2_stick_dropped_on_a_floor"); }
                else Say(false, "FORCED: a wooden floor of two squares for the drop");
                float bt = g.BaseY(cs, b2, 0); Log($"   the two blocks' tops: {g.BaseY(cs, b1, 0) - FdH(g.CellWorld(cs, b1).x, g.CellWorld(cs, b1).z):0.00} m and {bt - FdH(g.CellWorld(cs, b2).x, g.CellWorld(cs, b2).z):0.00} m over the snow");
                if (Mathf.Abs(g.BaseY(cs, b1, 0) - bt) < 0.01f) yield return FlDrop("a stick dropped on a stone block", g.CellWorld(cs, b1), g.CellWorld(cs, b2), bt, "A3_stick_dropped_on_a_block");
                else Log("   NOT ASKED: the two blocks do not stand level with each other");
            }
            var colsBefore = cs.Walls.Where(w => w).Select(P).OrderBy(x => x).ToList(); int colBlocks = g.BlocksOf(cs), colFloors = cs.Floors.Count(f => f && f.Standing);
            FlStill("A_columns_on_blocks", g.CellWorld(cs, new Vector2(2f, -1.5f)));

            // ---- B. fire and blocks ----
            float yaw2 = YawAt(second);
            Log($"--- B. fire and blocks: a build at ({second.x:0}, {second.z:0}), the land there {FdDeg(second):0.0} degrees");
            O.Move.Place(Ground(second + Quaternion.Euler(0f, yaw2, 0f) * new Vector3(8f, 0f, -5f)), yaw2); yield return Kept(1);
            // B1. a burning fire on the square the FIRST block goes on, by the hammer's own rule
            Fire(second, 5, 2); yield return Kept(4);
            var near0 = Wood.W.Pieces.Where(p => (Flat3((p.A + p.B) * 0.5f) - Flat3(second)).magnitude < 0.8f).ToList(); var st0 = FlState(near0);
            FlStill("B1_first_block_on_a_fire_1_before", second);
            bool okF = g.FirstOk(second, yaw2, out string whyF);
            Say(okF, $"a FIRST block aimed at a burning fire ({st0}): {(okF ? "allowed" : "REFUSED: '" + whyF + "'")}");
            if (!okF) yield break;
            g.FoundSet(0, null, default, second, yaw2); var s = g.Slabs[g.Slabs.Count - 1]; yield return Kept(3);
            { float top = g.BaseY(s, Vector2Int.zero, 0); var a = FlState(FlWood(s, Vector2Int.zero));
              Say(a.N > 0 && a.Low > top - 0.08f && a.Burn > 0, $"   after the block: {a}; its lowest point {(a.Low - top) * 100f:0} cm from the block's top (it went up {(a.Low - st0.Low) * 100f:0} cm; before: {st0})");
              FlStill("B1_first_block_on_a_fire_2_after", new Vector3(second.x, top, second.z)); }
            // B2..B4: raised blocks (FORCED)
            yield return FlCase(s, new Vector2Int(3, 0), 2, "a burning fire with loose ring stones, a hot stone and a lying stick", "B2_fire_with_ring", at => Fire(at, 5, 2), true);
            yield return FlCase(s, new Vector2Int(6, 0), 1, "a bare burning stick", "B3_bare_burning_stick", at => BurningStick(at, s.Yaw + 30f), false);
            yield return FlCase(s, new Vector2Int(9, 0), 2, "embers only (a fire of sticks, every part turned to ember)", "B4_embers_only", at =>
            {
                int n0 = Wood.W.Pieces.Count; Fire(at, 5, 0);
                for (int i = n0; i < Wood.W.Pieces.Count; i++) { var p = Wood.W.Pieces[i]; for (int j = 0; j < p.S.Length; j++) { var sg = p.S[j]; sg.S = SegState.Ember; p.S[j] = sg; } }
            }, false);
            // wood laid on the block afterwards rests on its top
            { var k = new Vector2Int(3, 0); var m = g.CellWorld(s, k); float top = g.BaseY(s, k, 2); var a = m + new Vector3(-0.3f, 0f, 0.1f); var b = m + new Vector3(0.3f, 0f, 0.1f);
              a.y = b.y = top + 0.25f; float land = FdH(m.x, m.z), rest = Wood.RestY(a, b, 0.03f, null, top + 0.02f) - 0.03f;
              Say(Mathf.Abs(rest - top) < 0.02f, $"wood he lays or feeds on that block afterwards rests on its top (the wood's own rest rule asked for a stick held 25 cm over it, the wood already there left out): {(rest - top) * 100f:0.0} cm from the top (the land is {(top - land):0.00} m below)"); }
            // B6. a fire BESIDE a raised block
            { var kf = new Vector2Int(12, 0); var at = Ground(g.CellWorld(s, kf)); Fire(at, 5, 2); yield return Kept(4); var b = FlState(FlWood(s, kf)); var sn = FlSnapOf(s, kf, at);
              g.FoundBlock(s, new Vector2Int(13, 0), 2); g.FoundRecount(s); fdForced++; yield return Kept(3); var a = FlState(FlWood(s, kf));
              bool same = FlSame(sn, s, kf, out string ids); Say(same && Mathf.Abs(a.Low - b.Low) < 0.06f && a.Burn > 0, $"a fire BESIDE a block raised 1 m (FORCED): it stays where it is: {a}; its lowest point moved {(a.Low - b.Low) * 100f:0} cm (before: {b}); {ids}");
              FlStill("B6_fire_beside_a_raised_block", at); }
            // B7. blocks all round a fire
            { var kf = new Vector2Int(16, 0); var at = Ground(g.CellWorld(s, kf)); Fire(at, 5, 2); yield return Kept(4); var b = FlState(FlWood(s, kf));
              var pitAll = Wood.W.Pieces.Where(p => !p.Held && (Flat3((p.A + p.B) * 0.5f) - Flat3(at)).magnitude < 2f).ToList(); float kg0 = pitAll.Sum(p => p.Kg); var pitIn0 = new HashSet<int>(FlWood(s, kf).Select(p => p.Id));
              for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if (i != 0 || j != 0) { g.FoundBlock(s, kf + new Vector2Int(i, j), 2); fdForced++; }
              g.FoundRecount(s); yield return Kept(3); var a = FlState(FlWood(s, kf)); float top = g.BaseY(s, kf + Vector2Int.right, 2);
              // the count of middles over the pit's square was the wrong claim (run 10: 5 became 6): a stick that reaches over the next square is pushed
              // out of the block set there. What must be true: every piece is still there, no weight came from nothing, each lies in the pit or on a top.
              { float kg1 = pitAll.Where(p => Wood.W.Pieces.Contains(p)).Sum(p => p.Kg); int gone = pitAll.Count(p => !Wood.W.Pieces.Contains(p)), fresh = FlWood(s, kf).Count(p => !pitAll.Contains(p)), inBlock = 0; string ids = "";
                foreach (var p in pitAll) { var m = (p.A + p.B) * 0.5f; bool pit = FlInSq(s, kf, m), overBlock = false; float lo = Mathf.Min(p.A.y, p.B.y) - WoodFireRig.VisR(p);
                  for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) if ((i != 0 || j != 0) && FlInSq(s, kf + new Vector2Int(i, j), m)) { overBlock = true; lo = FlLowOver(s, kf + new Vector2Int(i, j), p); }
                  bool bad = overBlock && lo < top - 0.08f; if (bad) inBlock++; ids += $" {p.Id}:{(pitIn0.Contains(p.Id) ? "pit" : "out")}>{(pit ? "pit" : !overBlock ? "land beyond the blocks" : bad ? $"INSIDE a block ({(lo - top) * 100f:0} cm)" : "top")}:{p.Kg:0.000}kg"; }
                Say(gone == 0 && fresh == 0 && inBlock == 0 && kg1 <= kg0 + 0.0005f, $"   the pit by ids and weight: {pitAll.Count} pieces within 2 m before, {gone} gone, {fresh} new ids in the pit, {inBlock} inside a block; weight {kg0:0.000} kg before, {kg1:0.000} kg after (burnt away {kg0 - kg1:0.000}); each id, where its middle was > is, weight now:{ids}"); }
              Say(Mathf.Abs(a.Low - b.Low) < 0.06f, $"a fire with blocks raised 1 m all round it (FORCED): it stays on the land, in a pit {top - a.Low:0.00} m deep: {a} (before: {b}). Whether he can still feed it from the blocks: NOT TRIED here");
              FlStill("B7_fire_in_a_pit_of_blocks", new Vector3(at.x, top, at.z)); }

            // B5. the wreck's own fire, a standing tree, a charred stump (each a build of its own)
            { var cw = Object.FindAnyObjectByType<GE.Survival.CrashWatch.CrashWatchRig>(); var hw = cw ? cw.HullFireWood.Where(p => p != null && Wood.W.Pieces.Contains(p)).ToList() : new List<WoodPiece>();
              if (hw.Count == 0) Log("   the wreck's own fire: no wood of it is in the world now: not asked");
              else
              {
                  Vector3 m = Vector3.zero; foreach (var p in hw) m += (p.A + p.B) * 0.5f; m = Ground(m / hw.Count); var b = FlState(hw); bool ok = g.FirstOk(m, 0f, out string why);
                  Log($"   the wreck's own fire: {b}; {hw.Count(p => p.Fixed)} of its pieces held fast; the hull's floor over the land there: {(WoodFireRig.FloorOver != null && WoodFireRig.FloorOver(m.x, m.z) > FdH(m.x, m.z) + 0.02f ? "yes" : "no")}");
                  FlStill("B5_the_wrecks_fire_1_before", m);
                  if (!ok) Say(why != "", $"a first block aimed at the middle of the wreck's own fire: refused: '{why}'");
                  else
                  {
                      O.Move.Place(Ground(m + new Vector3(3f, 0f, -3f)), 0f); yield return Kept(1);
                      g.FoundSet(0, null, default, m, 0f); var ws = g.Slabs[g.Slabs.Count - 1]; yield return Kept(3); float top = g.BaseY(ws, Vector2Int.zero, 0); var a = FlState(hw.Where(p => Wood.W.Pieces.Contains(p)).ToList());
                      int inBlock = hw.Count(p => Wood.W.Pieces.Contains(p) && FlInSq(ws, Vector2Int.zero, (p.A + p.B) * 0.5f) && Mathf.Min(p.A.y, p.B.y) - WoodFireRig.VisR(p) < top - 0.08f);
                      Say(a.N == b.N && inBlock == 0 && (a.Hot > 0) == (b.Hot > 0), $"a first block set on the wreck's own fire: {a}; {inBlock} of its pieces left inside the block; the pile went up {(a.Low - b.Low) * 100f:0} cm (before: {b})");
                      FlStill("B5_the_wrecks_fire_2_after", new Vector3(m.x, top, m.z));
                  }
              } }
            { bool any = g.TreeNearest(he, 400f, out var tAt);
              if (!any) Log("   a standing tree: none within 400 m of where he woke: not asked");
              else { O.Move.Place(Ground(tAt + new Vector3(3f, 0f, -3f)), 0f); yield return Kept(1.5); Log($"   the nearest standing tree is {(Flat3(tAt) - Flat3(he)).magnitude:0} m from where he woke"); FlStill("B9_standing_tree_block_refused", Ground(tAt)); bool ok = g.FirstOk(Ground(tAt), 0f, out string why); Say(!ok && why == GridBuild.TreeWhy, $"a first block aimed at a standing tree: {(ok ? "ALLOWED" : "refused: '" + why + "'")}"); } }
            { Transform stump = null; foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) if (t.name.Contains("charred stump")) { stump = t; break; }
              if (!stump) Log("   a charred stump by the wreck: none is in the world now: not asked");
              else
              {
                  var m = Ground(stump.position); bool ok = g.FirstOk(m, 0f, out string why); var bd = new Bounds(stump.position, Vector3.zero); foreach (var r in stump.GetComponentsInChildren<Renderer>()) bd.Encapsulate(r.bounds);
                  Log($"   a charred stump by the wreck (drawn {bd.size.y:0.00} m high, {Mathf.Max(bd.size.x, bd.size.z):0.00} m wide, {stump.GetComponentsInChildren<Collider>().Length} solid parts): a first block aimed at it: {(ok ? "allowed" : "refused: '" + why + "'")}");
                  if (ok)
                  {
                      O.Move.Place(Ground(m + new Vector3(3f, 0f, -3f)), 0f); yield return Kept(1); FlStill("B8_charred_stump_1_before", m);
                      g.FoundSet(0, null, default, m, 0f); var ws = g.Slabs[g.Slabs.Count - 1]; yield return Kept(2); float top = g.BaseY(ws, Vector2Int.zero, 0);
                      Log($"   with the block on it the stump stands {(bd.max.y - top) * 100f:0} cm out of the block's top (it is only drawn: it stays where it was, the block is set through it)");
                      FlStill("B8_charred_stump_2_block_on_it", new Vector3(m.x, top, m.z));
                  }
              } }

            // B10. a fire under a RAISED floor (the Lead 1 Jan: he builds roofs and floors over a fire): it stays under it
            Log("--- B10. a fire under a raised floor");
            Vector2Int hk0 = new Vector2Int(0, 1), hk1 = new Vector2Int(0, 2), hkA = new Vector2Int(0, 3), hkB = new Vector2Int(0, 4); /* a row out from the first block: each piece set makes the next square */ float hTop = 0f, hUnder = 0f; bool hOk = false; int hA0 = 0, hB0 = 0, hUp0 = 0;
            Vector3 hcA = g.CellWorld(s, hkA), hcB = g.CellWorld(s, hkB), hc0 = g.CellWorld(s, hk0), hc1 = g.CellWorld(s, hk1);
            {
                O.Move.Place(Ground(hcA + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(0f, 0f, -4f)), s.Yaw); yield return Kept(1);
                var f0 = FlHighFloor(g, s, hk0, out string hw0); g.FoundRecount(s); var f1 = FlHighFloor(g, s, hk1, out string hw1); g.FoundRecount(s); fdForced += 2; yield return Frames(3);
                if (!f0 || !f1 || Mathf.Abs(f0.TopY - f1.TopY) > 0.01f) Say(false, $"FORCED: two floor squares on wall pieces, level with each other ('{hw0}' '{hw1}'{(f0 && f1 ? $", {f0.TopY - f1.TopY:0.00} m apart" : "")})");
                else
                {
                    hTop = f1.TopY; hUnder = hTop - GridFloor.Thick; int hLv = f1.Level; float room = hUnder - FdH(hcA.x, hcA.z);
                    Log($"   FORCED: a floor on two wall pieces, its top {hTop - FdH(hc1.x, hc1.z):0.00} m over the snow; the room under the next square: {room:0.00} m");
                    // the floor placed AFTER the fire
                    Fire(hcA, 5, 2); yield return Kept(4);
                    var a0 = FlState(FlWood(s, hkA)); var feel = Ground(hcA) + Quaternion.Euler(0f, s.Yaw, 0f) * new Vector3(0f, 0.5f, -1.2f); float heat0 = Wood.W.FeltC(feel); var snA = FlSnapOf(s, hkA, hcA);
                    FlStill("B10_fire_then_floor_1_before", Ground(hcA));
                    bool okA = g.FloorOk(s, hkA, hLv, hTop, out string whyA); var fA = okA ? g.SetFloor(s, hkA, hLv, hTop) : null; g.FoundRecount(s); yield return Kept(4);
                    if (!fA || !fA.Standing) Say(false, $"a floor laid over a burning fire, on the square beside the walls: '{whyA}'{(fA ? " (it fell)" : "")}");
                    else
                    {
                        var a1 = FlState(FlWood(s, hkA)); float heat1 = Wood.W.FeltC(feel);
                        bool sameA = FlSame(snA, s, hkA, out string idsA); Log($"   the fire under the floor laid over it: {idsA}");
                        Say(sameA && a1.High < hUnder && Mathf.Abs(a1.Low - a0.Low) < 0.05f && a1.Burn > 0 && Mathf.Abs(heat1 - heat0) <= Mathf.Max(3f, heat0 * 0.25f),
                            $"a floor laid {room:0.00} m over a burning fire: the fire stays under it: {a1} (before: {a0}); its top {(hUnder - a1.High) * 100f:0} cm under the floor, it moved {(a1.Low - a0.Low) * 100f:0} cm; felt 1.2 m beside it {heat1:0.0} degrees (before {heat0:0.0})");
                        FlStill("B10_fire_then_floor_2_after", Ground(hcA));
                        // the fire lit AFTER the floor
                        bool okB = g.FloorOk(s, hkB, hLv, hTop, out string whyB); var fB = okB ? g.SetFloor(s, hkB, hLv, hTop) : null; yield return Kept(2);
                        if (!fB || !fB.Standing) Log($"   NOT ASKED: a second floor square to light a fire under: '{whyB}'{(fB ? " (it fell)" : "")}");
                        else
                        {
                            Fire(hcB, 5, 2); yield return Kept(5); var b1 = FlState(FlWood(s, hkB));
                            Say(b1.N >= 7 && b1.High < hUnder && b1.Burn > 0 && FlAtSq(hcB, s.Yaw, false, hUnder).Count == 0, $"a fire lit under a floor that was there first: it burns under it: {b1}; its top {(hUnder - b1.High) * 100f:0} cm under the floor");
                        }
                        hOk = true;
                        yield return FlDrop("a stick dropped on the raised floor", hc0, hc1, hTop, "B10_stick_dropped_on_the_raised_floor");
                        yield return FlThrows("sticks thrown on the raised floor", hc0, hc1, hTop, 4, 20);
                        yield return Kept(2); hA0 = FlAtSq(hcA, s.Yaw, true, hUnder).Count; hB0 = FlAtSq(hcB, s.Yaw, true, hUnder).Count; hUp0 = FlAtSq(hc0, s.Yaw, false, hUnder).Count + FlAtSq(hc1, s.Yaw, false, hUnder).Count;
                        Log($"   before the save: {hA0} and {hB0} pieces under the floor's two open squares, {hUp0} lying on the floor; the wood's physics world holds {g.WoodBoxes} floor boxes");
                    }
                }
            }
            { foreach (var kv in g.LiftsBy) if (kv.Value > 1) { var p = Wood.W.Pieces.FirstOrDefault(x => x.Id == kv.Key); Log($"   lifted {kv.Value} times: {(p != null ? $"{p.Name} {p.Len:0.00} m long at ({(p.A.x + p.B.x) * 0.5f:0.0}, {(p.A.z + p.B.z) * 0.5f:0.0}), {(Flat3((p.A + p.B) * 0.5f) - Flat3(s.At)).magnitude:0.0} m from the fire build's first block, burning {p.AnyBurning}" : "a piece no longer in the world")}"); }
              int most = g.LiftsBy.Count > 0 ? g.LiftsBy.Values.Max() : 0; Say(most <= 1 && g.LiftsBy.Count > 0, $"no lift repeats: {g.LiftsBy.Count} pieces of wood were lifted, each at most {most} time(s) ({g.LiftedWood} lifts, {g.LiftedThings} things, in {g.LiftPasses} passes)"); }

            // ---- save and load ----
            Log("--- ALT+F5, then ALT+F9");
            var caseK = new[] { Vector2Int.zero, new Vector2Int(3, 0), new Vector2Int(6, 0), new Vector2Int(9, 0) };
            var wb = caseK.Select(k => FlState(FlWood(s, k))).ToArray(); var tops = caseK.Select(k => g.BaseY(s, k, s.Cells[k].BlockLv)).ToArray(); int fireBlocks = g.BlocksOf(s);
            var cellsAt = caseK.Select(k => g.CellWorld(s, k)).ToArray(); float sYaw = s.Yaw;
            var stonesB = Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None).Where(t => (Flat3(t.transform.position) - Flat3(cellsAt[1])).magnitude < 0.7f && t.transform.position.y > tops[1] - 0.02f).Count();
            string checkSav = System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath, "foundation_lift_check.sav"); string saidSave = O.SaveDebug(checkSav); yield return Frames(3); // FOUND-CHECKS-1: the check's own file, never the player's save (what Alt+F5 writes)
            yield return Kept(2);
            string saidLoad = O.LoadDebug(checkSav); yield return Frames(3); // FOUND-CHECKS-1: the check's own file
            yield return Kept(5);
            Log($"   save: '{saidSave}'; load: '{saidLoad}'");
            GridBuild.Slab Near(Vector3 p) => g.Slabs.Where(x => x.Found).OrderBy(x => (Flat3(x.At) - Flat3(p)).magnitude).FirstOrDefault();
            var cs2 = Near(best); var s2 = Near(second);
            Say(cs2 != null && s2 != null && cs2 != s2 && g.BlocksOf(cs2) == colBlocks && g.BlocksOf(s2) == fireBlocks, $"after the load both builds stand with their blocks ({(cs2 != null ? g.BlocksOf(cs2) : 0)} of {colBlocks}, {(s2 != null ? g.BlocksOf(s2) : 0)} of {fireBlocks})");
            if (cs2 != null)
            {
                var colsAfter = cs2.Walls.Where(w => w).Select(P).OrderBy(x => x).ToList();
                Say(colsAfter.SequenceEqual(colsBefore), $"the columns and the wall piece stand as before the save, to the centimetre ({colsAfter.Count} of {colsBefore.Count}){(colsAfter.SequenceEqual(colsBefore) ? "" : ": before [" + string.Join(" | ", colsBefore) + "] after [" + string.Join(" | ", colsAfter) + "]")}");
                Say(cs2.Floors.Count(f => f && f.Standing) == colFloors, $"the floors on the columns: {cs2.Floors.Count(f => f && f.Standing)} of {colFloors}");
            }
            if (s2 != null)
                for (int i = 0; i < caseK.Length; i++)
                {
                    var ps = Wood.W.Pieces.Where(p => !p.Held && Mathf.Abs((Quaternion.Euler(0f, -sYaw, 0f) * ((p.A + p.B) * 0.5f - cellsAt[i])).x) <= 0.5f && Mathf.Abs((Quaternion.Euler(0f, -sYaw, 0f) * ((p.A + p.B) * 0.5f - cellsAt[i])).z) <= 0.5f).ToList(); var a = FlState(ps);
                    float lowOver = float.MaxValue; foreach (var p in ps) for (int q = 0; q <= 10; q++) { var pt = Vector3.Lerp(p.A, p.B, q / 10f); var dl = Quaternion.Euler(0f, -sYaw, 0f) * (pt - cellsAt[i]); if (Mathf.Abs(dl.x) <= 0.5f && Mathf.Abs(dl.z) <= 0.5f) lowOver = Mathf.Min(lowOver, pt.y - WoodFireRig.VisR(p)); } /* over the square: a low end hanging outside the edge is in the open */
                    Say(a.N == wb[i].N && (a.N == 0 || lowOver > tops[i] - 0.08f) && (a.Hot > 0) == (wb[i].Hot > 0), $"   case {i + 1} after the load: {a}{(a.N > 0 ? $"; its lowest point {(a.Low - tops[i]) * 100f:0} cm from the block's top" : "")} (before the save: {wb[i]})");
                }
            { int stonesA = Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None).Where(t => (Flat3(t.transform.position) - Flat3(cellsAt[1])).magnitude < 0.7f && t.transform.position.y > tops[1] - 0.02f).Count();
              int inside = Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None).Where(t => { var d = Quaternion.Euler(0f, -sYaw, 0f) * (t.transform.position - cellsAt[1]); return Mathf.Abs(d.x) <= 0.5f && Mathf.Abs(d.z) <= 0.5f && t.transform.position.y <= tops[1] - 0.02f; }).Count();
              Say(inside == 0 && stonesA >= stonesB, $"   the stones on the block of case 2 after the load: {stonesA} on or over its top (before the save {stonesB}), {inside} inside the block"); }
            if (hOk)
            {
                int a = FlAtSq(hcA, sYaw, true, hUnder).Count, b = FlAtSq(hcB, sYaw, true, hUnder).Count, up = FlAtSq(hc0, sYaw, false, hUnder).Count + FlAtSq(hc1, sYaw, false, hUnder).Count, through = FlAtSq(hcA, sYaw, false, hUnder).Count + FlAtSq(hcB, sYaw, false, hUnder).Count;
                Say(a == hA0 && b == hB0 && up == hUp0 && through == 0, $"   the raised floor after the load: {a} and {b} pieces under it (before {hA0} and {hB0}), {up} lying on it (before {hUp0}), {through} carried up through it");
                FlStill("C_after_the_load_fire_under_the_floor", Ground(hcA));
            }
            FlStonesRest("after the load", cellsAt[1], sYaw, tops[1]); FlStillFrom("C_after_the_load_fire_with_ring_from_the_side", new Vector3(cellsAt[1].x, tops[1], cellsAt[1].z), new Vector3(cellsAt[1].x, tops[1] + 0.5f, cellsAt[1].z) + Quaternion.Euler(0f, sYaw, 0f) * new Vector3(1.2f, 0f, 2.2f));
            FlStill("C_after_the_load_fire_with_ring", new Vector3(cellsAt[1].x, tops[1], cellsAt[1].z));
            // a big rock: neither lifted nor a reason to refuse today (the list for after 2 January); one picture, no verdict
            {
                var here = O.Valley.Player.transform.position;
                var rock = Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None).Where(t => ItemShapes.IsRock(t.Id)).OrderBy(t => (t.transform.position - here).sqrMagnitude).FirstOrDefault();
                if (!rock) Log("   a block on a big rock: NOT SHOWN, no big rock is in the world now");
                else
                {
                    var m = Ground(rock.transform.position); O.Move.Place(Ground(m + new Vector3(3f, 0f, -3f)), 0f); yield return Kept(1.5);
                    var rs = rock.GetComponentsInChildren<Renderer>(); float rTop = rs.Length > 0 ? rs.Max(r => r.bounds.max.y) : m.y, rWide = rs.Length > 0 ? rs.Max(r => Mathf.Max(r.bounds.size.x, r.bounds.size.z)) : 0f;
                    FlStill("D_big_rock_1_before", m);
                    bool ok = g.FirstOk(m, 0f, out string why);
                    if (!ok) Log($"   a block on a big rock ({rock.Id}, {rTop - m.y:0.00} m high, {rWide:0.00} m wide): refused: '{why}'");
                    else
                    {
                        int n0 = g.Slabs.Count; g.FoundSet(0, null, default, m, 0f); yield return Kept(2);
                        var rsb = n0 < g.Slabs.Count ? g.Slabs[g.Slabs.Count - 1] : null; float top = rsb != null ? g.BaseY(rsb, Vector2Int.zero, g.Foot(rsb, Vector2Int.zero)) : m.y;
                        Log($"   a block on a big rock ({rock.Id}, {rTop - m.y:0.00} m high, {rWide:0.00} m wide): {(rsb != null ? "set" : "NOT set ('" + g.LastLine + "')")}; the rock {(rock ? $"is still there, its top {(rTop - top) * 100f:0} cm from the block's top (over 0: it sticks out)" : "is gone")}. No rule for this yet");
                        FlStill("D_big_rock_2_block_on_it", new Vector3(m.x, top, m.z));
                    }
                }
            }
            Log($"   lifted by the rule in this run: {g.LiftedWood} wood pieces, {g.LiftedThings} things, in {g.LiftPasses} passes");
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
