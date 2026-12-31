using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Camp;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Snow;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRAFT-SLICE-1 (Coder 5): the first crafting slice played through once in the play build's world. Run with -cw31 -cw38 -cwCraft -cwSeed N.
    // What the gate forces is said in its lines with the word FORCED.
    public static partial class CwProbe
    {
        static bool CwCraft => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwCraft") >= 0;
        static IEnumerator Craft()
        {
            var r = CrashWatchRig.I; var S = r.S; var cb = Object.FindAnyObjectByType<ColdBody>(); var inv = Object.FindAnyObjectByType<LoopInventory>(); var pt = O.Valley.Player.transform;
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/craft/craft-slice-1/")); Directory.CreateDirectory(outDir); pre = $"seed{seed}_";
            { float tw = Time.time; while ((CraftSlice.I == null || !CraftSlice.I.Laid || inv.Inv == null) && Time.time - tw < 90f) yield return null; }
            var cs = CraftSlice.I; Say($"=== CRAFT-SLICE-1, seed {T.Seed} ===");
            Check22(cs && cs.Laid, "the slice is laid in the play build's world"); if (!cs || !cs.Laid) yield break;
            var sh = CrashWatchSheet.I; Check22(sh && sh.FileFaults.Count == 0, $"numbers.csv is read with no fault ({(sh ? sh.FileFaults.Count : -1)} faults{(sh && sh.FileFaults.Count > 0 ? ": " + sh.FileFaults[0] : "")})");
            Say($"  the numbers as read: clothes cloth {FrozenDead.I.settings.frozen.scrapsForClothes} + metal {S.craftClothesMetal}; ammo powder {S.craftAmmoPowder} + metal {S.craftAmmoMetal} = {S.craftAmmoRounds} rounds; near the bench {S.craftNearBenchM} m; by hand axe and bench only {S.craftHandAxeBenchOnly}");
            Say($"  lying: scrap metal {cs.Lying(0)}, cloth {cs.Lying(1)}, powder tins {cs.Lying(2)}, plates {cs.Plates.Count}, in {cs.Chunks} drawn squares; the bench's spot: {cs.BenchNote}, {Flat(cs.BenchAt - r.HullFireAt).magnitude:0.0} m from the hull fire, facing {cs.BenchYaw:0} degrees ({r.BenchSpotNote})");
            Check22(cs.Lying(0) >= S.craftMetalSmallN / 2 && cs.Plates.Count >= 1, "small scrap and at least one plate found ground to lie on");
            O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); O.Snow.SetWeatherNow(WeatherKind.Calm); Say("  FORCED: the clock set to 13:00 and calm weather (for stills by day); he is kept warm and is put beside each thing; no patrol is waited for");
            { float tw = Time.realtimeSinceStartup; while (CrashWatchRestart.KeysDead && Time.realtimeSinceStartup - tw < 180f) yield return null; Say($"  waited {Time.realtimeSinceStartup - tw:0.0} s for the first black screen to lift (the game drops every key until then)"); Check22(!CrashWatchRestart.KeysDead, "the first black screen is up and his keys live"); }
            In5.Begin(); Time.captureFramerate = 30;
            void Keep() { cb.Warmth = 100f; cb.Health = 100f; }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); In5.Tick(); yield return null; } }
            // the game camera's own picture, as it stands (batch draws no screen: the game's HUD and its top line are not on it; the bench list is, on its canvas)
            IEnumerator Still(string name)
            {
                // TRUNK-MERGE-1 (the Lead 12-29): a -nographics gate has no picture to take (Camera.Render crashes): the still is skipped, said plainly, and
                // proves nothing; the waits stay as they were so every check runs at the same moments. No check reads a still
                if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) { yield return Wait(0.2f); Say($"  STILL SKIPPED, no graphics: {name} (the top line says '{W.LastSay}')"); yield return Wait(0.2f); yield break; }
                yield return Wait(0.2f); var cam = Cam(); const int Wd = 1280, Ht = 720; var lc = cs.ListCanvas; bool list = cs.ListOpen && lc;
                var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt;
                if (list) { lc.renderMode = RenderMode.ScreenSpaceCamera; lc.worldCamera = cam; lc.planeDistance = 0.4f; Canvas.ForceUpdateCanvases(); }
                cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
                if (list) { lc.renderMode = RenderMode.ScreenSpaceOverlay; lc.worldCamera = null; Canvas.ForceUpdateCanvases(); }
                File.WriteAllBytes(outDir + pre + name + ".png", tex.EncodeToPNG()); Object.Destroy(tex); Say($"  still {name}: the top line says '{W.LastSay}'"); yield return Wait(0.2f);
            }
            bool aimed = false; string noStand = "";
            IEnumerator Aim(Vector3 at, float dist, System.Func<bool> offered)
            {
                aimed = false; noStand = "";
                for (int a = 0; a < 12 && !aimed; a++)
                {
                    var from = at + Quaternion.Euler(0f, a * 30f, 0f) * Vector3.forward * dist; from.y = r.SeenY(from.x, from.z); float foot = r.SeenY(at.x, at.z); // the floor he stands on (a hull floor lies over the ground), compared with the floor under the aimed thing, not with the point aimed at
                    if (Mathf.Abs(from.y - foot) > 0.8f) { noStand += $"{a * 30} deg: floor {(from.y - foot) * 100f:+0;-0} cm off; "; continue; } if (Physics.CheckCapsule(from + Vector3.up * 0.5f, from + Vector3.up * 1.5f, 0.3f, ~0, QueryTriggerInteraction.Ignore)) { noStand += $"{a * 30} deg: no room; "; continue; }
                    var to = Flat(at - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 35f; }
                    yield return Wait(0.6f);
                    for (int k = 0; k < 3 && !aimed; k++) { if (T.Camera) { var d3 = at - Cam().transform.position; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; } yield return Wait(0.3f); aimed = offered(); }
                }
            }
            int Nearest(int kind, Vector3 to) { int b = -1; float bd = 1e9f; for (int i = 0; i < cs.Pieces.Count; i++) { var p = cs.Pieces[i]; if (p.Gone || p.Kind != kind) continue; float d = Flat(p.At - to).sqrMagnitude; if (d < bd) { bd = d; b = i; } } return b; }
            int Metal() => inv.Inv.CountOf(CraftSlice.Metal);
            // what the game's keyboard reads: every keyboard, which one is current, and whether the crash's key filter drops keys (it drops them from any keyboard)
            string KeyTrace() { var b = new System.Text.StringBuilder(); foreach (var d in InputSystem.devices) if (d is Keyboard k) b.Append($"{k.name}#{k.deviceId}{(k == Keyboard.current ? "*" : "")} on {k.enabled} F {k.fKey.isPressed} last {k.lastUpdateTime:0.000}; "); return $"keys dead {CrashWatchRestart.KeysDead}, dropped {CrashWatchRestart.KeysDropped}, black up {CrashWatchRestart.BlackUp}, he dies {cb.Dying}, warmth {cb.Warmth:0}, health {cb.Health:0}, now {Time.realtimeSinceStartupAsDouble:0.000}: {b}"; }
            string BenchTrace()
            {
                var me = pt.position; var mid = cs.BenchAt + Vector3.up * 0.6f; var ray = T.Camera ? T.Camera.AimRay : new Ray(Cam().transform.position, Cam().transform.forward); var tr = cs.BenchSolid.transform;
                bool cross = new Bounds(new Vector3(0f, 0.5f, 0f), new Vector3(CraftSlice.BenchLongM + 0.3f, 1.2f, CraftSlice.BenchDeepM + 0.3f)).IntersectRay(new Ray(tr.InverseTransformPoint(ray.origin), tr.InverseTransformVector(ray.direction)));
                return $"he stands {Flat(me - mid).magnitude:0.00} m from it (feet {(me.y - cs.BenchAt.y) * 100f:+0;-0} cm from its foot), the crosshair's ray {(cross ? "meets" : "MISSES")} it, a lying piece aimed: {cs.Aimed}{(cs.Aimed >= 0 ? $" (kind {cs.Pieces[cs.Aimed].Kind}, {Flat(cs.Pieces[cs.Aimed].At - cs.BenchAt).magnitude:0.00} m from the bench)" : "")}, pack shown {inv.PackShown}, lies dead {CrashWatchDeath.Down}, offered {cs.BenchAimed}";
            }
            int CountGone() { int g = 0; foreach (var p in cs.Pieces) if (p.Gone) g++; return g; }
            int magsStart = inv.Inv.CountOf(CrashWatchPatrol.MagId); var lay0 = new[] { cs.Lying(0), cs.Lying(1), cs.Lying(2), cs.Plates.Count, cs.Pieces.Count };

            // ---- 0 no bench at the start; by hand with no metal is refused ----
            Check22(!cs.BenchBuilt && !inv.HandCan(1), $"no bench stands at the start; the pack's BY HAND row reads 'BENCH {inv.HandNeeds(1)}'");
            inv.ByHand(1); yield return Wait(0.3f); Check22(!cs.BenchBuilt && cs.LastSaid.Contains("the bench needs"), $"BY HAND, BENCH with no metal is refused in words: '{cs.LastSaid}'");
            // ---- 1 small scrap: a tap of F takes one ----
            int i1 = Nearest(0, r.WakeAt); yield return Aim(cs.Pieces[i1].At + Vector3.up * 0.05f, 1.2f, () => cs.Aimed == i1);
            Check22(aimed, $"a piece of scrap metal {Flat(cs.Pieces[i1].At - r.WakeAt).magnitude:0} m from where he wakes is offered under the crosshair ('{W.LastSay}')");
            yield return Still("1_scrap_offered"); int m0 = Metal(), all0 = inv.Inv.Total; var wf1 = Object.FindFirstObjectByType<WoodFireRig>(); int hands0 = wf1 ? wf1.Hands.Count : -1; bool core0 = GE.Survival.Core.FKey.CoreOwns; int aim0 = cs.Aimed; string top0 = W.LastSay; string fr = ""; int fp0 = cs.FPresses;
            { In5.Hold(Key.F, true); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; var kb = Keyboard.current; fr += $"[down {i}: frame {Time.frameCount}, F used in frame {GE.Survival.Core.FKey.ActedFrame}, key seen {(kb != null && kb.fKey.isPressed)}, aims {cs.Aimed}, {KeyTrace()}, core {GE.Survival.Core.FKey.CoreOwns}, pack shown {inv.PackShown}, lies dead {CrashWatchDeath.Down}, claimed {(LoopInventory.FClaimed != null && LoopInventory.FClaimed())}] "; }
              In5.Hold(Key.F, false); for (int i = 0; i < 3; i++) { In5.Tick(); yield return null; fr += $"[up {i}: frame {Time.frameCount}, F used in frame {GE.Survival.Core.FKey.ActedFrame}, aims {cs.Aimed}] "; } }
            yield return Wait(0.3f);
            Say($"  the tap of F, frame by frame: {fr}; search place aimed: {(CrashWatchSearch.I && CrashWatchSearch.I.Aimed != null)}; the slice saw {cs.FPresses - fp0} press of F ({cs.FPressNote})");
            if (Metal() != m0 + 1) Say($"  WHY the tap took nothing: before the tap the slice aimed piece {aim0} (wanted {i1}), the core owned F: {core0}, the top line '{top0}'; after it the top line '{W.LastSay}', wood in his hands {hands0} to {(wf1 ? wf1.Hands.Count : -1)}, things in the pack {all0} to {inv.Inv.Total}, the slice aims {cs.Aimed}; frame by frame: {fr}; the piece lies {cs.Pieces[i1].At.y - pt.position.y:+0.00;-0.00} m from his feet's height, {Flat(cs.Pieces[i1].At - pt.position).magnitude:0.00} m from him");
            Check22(Metal() == m0 + 1 && inv.Inv.Total == all0 + 1 && cs.Pieces[i1].Gone, $"a tap of F takes that one piece and nothing else: scrap metal in the pack {m0} to {Metal()} ('{cs.LastSaid}')");

            // ---- 2 a held F takes all near ----
            int i2 = Nearest(0, pt.position); var at2 = cs.Pieces[i2].At;
            Say($"  FORCED: 3 more pieces of scrap metal and 1 cloth laid within 1.5 m of the next piece (the seed spreads them wider than a held F reaches)");
            for (int k = 0; k < 3; k++) { var q = at2 + Quaternion.Euler(0f, k * 120f, 0f) * Vector3.forward * 1.1f; q.y = r.GroundY(q.x, q.z); cs.LayOne(0, q, k * 50f); } { var q = at2 + Vector3.right * 0.6f; q.y = r.GroundY(q.x, q.z); cs.LayOne(1, q); }
            yield return Aim(at2 + Vector3.up * 0.05f, 1.2f, () => cs.Aimed >= 0); yield return Still("2_scrap_heap"); m0 = Metal(); int c0 = inv.Inv.CountOf(CraftSlice.Cloth);
            In5.Hold(Key.F, true); yield return Wait(0.8f); In5.Hold(Key.F, false); yield return Wait(0.3f);
            Check22(aimed && Metal() >= m0 + 4 && inv.Inv.CountOf(CraftSlice.Cloth) >= c0 + 1, $"a held F takes all that lies near: scrap metal {m0} to {Metal()}, cloth {c0} to {inv.Inv.CountOf(CraftSlice.Cloth)} ('{cs.LastSaid}')");

            // ---- 3 a plate, worked with the axe ----
            if (cs.Plates.Count > 0)
            {
                var pl = cs.Plates[0]; var plAt = pl.At; int lying0 = cs.Lying(0), plates0 = cs.Plates.Count; var lc = Object.FindAnyObjectByType<LoopCraft>();
                if (inv.Inv.CountOf("axe") == 0) { inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999)); Say("  FORCED: an axe put into his pack (he makes it by hand in the game)"); }
                int slot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") slot = i; inv.Inv.Selected = slot;
                for (int pi = 0; pi < cs.Plates.Count; pi++)
                {   // the first plate he can stand before (a plate may lie where the gate finds no clear place to stand)
                    pl = cs.Plates[pi]; plAt = pl.At; yield return Aim(plAt + Vector3.up * 0.4f, 1.5f, () => O.Dig && O.Dig.HasAim && O.Dig.AimInReach && Flat(O.Dig.AimPoint - plAt).magnitude < 1.2f);
                    if (aimed) break; Say($"  plate {pi + 1} of {cs.Plates.Count}: the gate found no place to stand with it in the axe's reach");
                }
                Check22(aimed, "the plate is under the crosshair and in the axe's reach"); yield return Still("3_plate_before");
                float t0 = Time.time; int wear0 = LoopCraft.ExtraStrikes; lc.GateChop = true; string said = "";
                while (Time.time - t0 < 30f && cs.PlatesBroken == 0) { Keep(); In5.Tick(); if (cs.LastSaid.StartsWith("the axe bites the plate") && !said.Contains(cs.LastSaid)) said += cs.LastSaid + "; "; yield return null; }
                lc.GateChop = false; yield return Wait(0.5f);
                Check22(cs.PlatesBroken == 1 && cs.Plates.Count == plates0 - 1 && cs.Lying(0) == lying0 + S.craftMetalBigGives, $"{S.craftMetalBigStrikes} strikes break the plate into {S.craftMetalBigGives} pieces in {Time.time - t0:0.0} s: lying scrap metal {lying0} to {cs.Lying(0)}; said on the way: {said}then '{cs.LastSaid}'; the axe wore {LoopCraft.ExtraStrikes - wear0}");
                yield return Still("3_plate_broken");
                m0 = Metal(); int ip = Nearest(0, plAt); yield return Aim(cs.Pieces[ip].At + Vector3.up * 0.05f, 1.1f, () => cs.Aimed >= 0); In5.Hold(Key.F, true); yield return Wait(0.8f); In5.Hold(Key.F, false); yield return Wait(0.3f);
                Check22(Metal() >= m0 + 1, $"the pieces are picked up as any small scrap: scrap metal {m0} to {Metal()}");
                inv.Inv.Selected = slot == 0 ? 1 : 0;
            }

            // ---- 3b the bench, built by hand (its row in pieces.csv) ----
            {
                int Pay() => inv.Inv.CountOf(CraftSlice.BenchPays); if (Pay() < CraftSlice.BenchCosts) { int add = CraftSlice.BenchCosts - Pay(); for (int k = 0; k < add; k++) inv.Inv.Add(CraftSlice.BenchPays, CraftSlice.BenchPays); Say($"  FORCED: {add} {CraftSlice.BenchPays}s put into his pack for the bench"); }
                if (Metal() < 2) { int add = 2 - Metal(); for (int k = 0; k < add; k++) inv.Inv.Add(CraftSlice.Metal, CraftSlice.Metal); Say($"  FORCED: {add} scrap metal put into his pack (the steps before gave too little on this seed)"); }
                int mb = Pay(); float spotFar = Flat(cs.BenchAt - pt.position).magnitude; string rowFar = inv.HandNeeds(1); bool canFar = inv.HandCan(1); inv.ByHand(1); yield return Wait(0.4f);
                Check22(spotFar > S.craftBenchBuildM && !canFar && !cs.BenchBuilt && Pay() == mb && cs.LastSaid.Contains("go there"), $"{spotFar:0} m from the spot with {mb} {CraftSlice.BenchPays}s: the row reads 'BENCH {rowFar}' and BY HAND, BENCH is refused in words: '{cs.LastSaid}' (the limit {S.craftBenchBuildM:0} m)");
                O.Move.Place(cs.BenchAt, cs.BenchYaw); yield return Wait(0.5f); inv.ByHand(1); yield return Wait(0.4f);
                Check22(!cs.BenchBuilt && cs.LastSaid.Contains("step aside"), $"standing on the spot it is refused in words: '{cs.LastSaid}'");
                yield return Aim(cs.BenchAt + Vector3.up * 0.5f, 2.5f, () => true); spotFar = Flat(cs.BenchAt - pt.position).magnitude; bool can = inv.HandCan(1); string row = inv.HandNeeds(1); inv.ByHand(1); yield return Wait(0.15f);
                float sc = cs.BenchSolid ? cs.BenchSolid.transform.localScale.x : -1f; yield return Still("3c_bench_rising"); yield return Wait(0.8f);
                Check22(can && cs.BenchBuilt && Pay() == mb - CraftSlice.BenchCosts && sc > 0f && sc < 1f, $"BY HAND, BENCH (row 'BENCH {row}') builds it from {CraftSlice.BenchCosts} {CraftSlice.BenchPays}s: in the pack {mb} to {Pay()}; he stood {spotFar:0.0} m from its spot and it rose before him (at {sc * 100f:0} percent of its size 0.15 s after the build; '{cs.LastSaid}'); the row now reads 'BENCH {inv.HandNeeds(1)}'");
                inv.ByHand(1); yield return Wait(0.3f); Check22(cs.BenchBuilds == 1 && cs.LastSaid.Contains("is built"), $"a second BY HAND, BENCH builds nothing: '{cs.LastSaid}'");
            }
            if (!cs.BenchBuilt) { Check22(false, "the bench was not built: the bench steps, the restart and the death are NOT run"); Time.captureFramerate = 0; In5.End(); yield break; }
            // ---- 4 the bench ----
            var fd = FrozenDead.I; var pat = CrashWatchPatrol.I; var bAt = cs.BenchAt + Vector3.up * 0.85f; Check22(cs.BenchSpotKnown && r.BenchSolids.Contains(cs.BenchSolid), $"the bench stands on the crash's reserved spot ({Flat(cs.BenchSolid.bounds.center - r.BenchSpotAt).magnitude:0.00} m from it) and the crash was told its solid ({r.BenchSolids.Count} solid); footprint {CraftSlice.BenchLongM:0.0} m by {CraftSlice.BenchDeepM:0.0} m, top {CraftSlice.BenchTopM:0.00} m");
            string bt = ""; int bn = 0; yield return Aim(bAt, 1.7f, () => { if (!cs.BenchAimed) bt += $"[try {++bn}: {BenchTrace()}] "; return cs.BenchAimed; }); Say($"  the bench's tries: {(bt == "" ? "none refused; " : bt)}now {BenchTrace()}; standing places passed over: {(noStand == "" ? "none" : noStand)}"); Check22(aimed, $"the bench is offered under the crosshair ('{W.LastSay}')"); yield return Still("4_bench");
            // ---- 4a the walk from his wake place to the bench, and its feet ----
            {
                var rot = Quaternion.Euler(0f, cs.BenchYaw, 0f); var goal = cs.BenchAt + rot * Vector3.forward * 0.9f; float sx = cs.BenchAt.x, sz = cs.BenchAt.z;
                Say($"  the spot's height {cs.BenchAt.y:0.00}: the solid floor there {r.StandY(sx, sz):0.00}, the fine ground {r.GroundY(sx, sz):0.00}, the drawn old model's top face {r.ModelTop(sx, sz):0.00} ({(r.ModelTop(sx, sz) - cs.BenchAt.y) * 100f:+0;-0} cm from the spot); his wake place is at {r.WakeAt.y:0.00} ({(cs.BenchAt.y - r.WakeAt.y) * 100f:+0;-0} cm from it to the spot)");
                var w0 = r.WakeAt; { var to = Flat(goal - w0); O.Move.Place(w0, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg); } yield return Wait(0.6f); float y0 = pt.position.y, tw = Time.time, d0 = Flat(goal - pt.position).magnitude; In5.Hold(Key.W, true);
                while (Time.time - tw < 10f && Flat(goal - pt.position).magnitude > 0.3f) { var to = Flat(goal - pt.position); if (T.Camera) { T.Camera.Yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; T.Camera.Pitch = 15f; } Keep(); In5.Tick(); yield return null; }
                Say("  the floor from the bench's middle out to where he stands (cm from the bench's foot; the solid floor / the fine ground): " + string.Join(", ", Enumerable.Range(0, 7).Select(q => { var at = cs.BenchAt + rot * Vector3.forward * (q * 0.3f); return $"{q * 0.3f:0.0} m {(r.StandY(at.x, at.z) - cs.BenchAt.y) * 100f:+0;-0}/{(r.GroundY(at.x, at.z) - cs.BenchAt.y) * 100f:+0;-0}"; })));
                In5.Hold(Key.W, false); float took = Time.time - tw; yield return Wait(0.6f);
                {   // what holds him up: every solid under his body, with its height over the bench's foot
                    var cc = pt.GetComponent<CharacterController>(); var me = pt.position; string under = ""; float rad = cc ? cc.radius : 0.35f;
                    foreach (var h in Physics.SphereCastAll(me + Vector3.up * 1.2f, rad, Vector3.down, 1.8f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pt) && h.distance > 0f) under += $"{h.collider.name} touched {(h.point.y - cs.BenchAt.y) * 100f:+0;-0} cm, {Flat(h.point - me).magnitude * 100f:0} cm aside, slope {Vector3.Angle(h.normal, Vector3.up):0} deg; ";
                    string line = ""; foreach (var h in Physics.RaycastAll(me + Vector3.up * 1f, Vector3.down, 2f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(pt)) line += $"{h.collider.name} {(h.point.y - cs.BenchAt.y) * 100f:+0;-0} cm; ";
                    Say($"  under his body (round {rad * 100f:0} cm, skin {(cc ? cc.skinWidth * 100f : -1f):0} cm, grounded {(cc ? cc.isGrounded.ToString() : "?")}, feet {(me.y - cs.BenchAt.y) * 100f:+0;-0} cm): {under}straight down: {line}the game's own floor there {(r.StandY(me.x, me.z) - cs.BenchAt.y) * 100f:+0;-0} cm");
                    string cor = ""; foreach (var c in new[] { (-1f, 1f, "front left"), (1f, 1f, "front right"), (-1f, -1f, "back left"), (1f, -1f, "back right") }) { var q = cs.BenchAt + rot * new Vector3(c.Item1 * CraftSlice.BenchLongM * 0.5f, 0f, c.Item2 * CraftSlice.BenchDeepM * 0.5f); cor += $"{c.Item3} {(r.SeenY(q.x, q.z) - cs.BenchAt.y) * 100f:+0;-0} cm; "; }
                    Say("  the floor at the bench's four corners, against its foot: " + cor);
                } float left = Flat(goal - pt.position).magnitude, feet = pt.position.y - cs.BenchAt.y;
                Check22(left < 0.45f && Mathf.Abs(feet) < 0.25f, $"he walks (W held) from his wake place to 0.9 m in front of the bench: {d0:0.0} m in {took:0.0} s, ends {left:0.00} m from that place, his feet {feet * 100f:+0;-0} cm from the bench's foot height (he rose {(pt.position.y - y0) * 100f:+0;-0} cm on the way), {Flat(cs.BenchAt - pt.position).magnitude:0.00} m from the bench's middle");
                if (T.Camera) { var d3 = cs.BenchAt + Vector3.up * 0.1f - Cam().transform.position; T.Camera.Yaw = Mathf.Atan2(d3.x, d3.z) * Mathf.Rad2Deg; T.Camera.Pitch = Mathf.Asin(Mathf.Clamp(-d3.normalized.y, -1f, 1f)) * Mathf.Rad2Deg; }
                yield return Wait(0.4f); yield return Still("4a_bench_feet_after_the_walk");
            }
            // ---- 4b wood let go by HIS hand over the bench top (the call Q makes: WoodFireRig.QTap), a stick and a split log, 3 times each ----
            {
                var wf = Object.FindFirstObjectByType<WoodFireRig>(); var rot = Quaternion.Euler(0f, cs.BenchYaw, 0f); float top = cs.BenchSolid.bounds.max.y, floor = r.SeenY(cs.BenchAt.x, cs.BenchAt.z);
                Say($"  the bench top is {top - floor:0.00} m over the floor he sees");
                foreach (var kind in new[] { "stick", "log" }) for (int n = 0; n < 3; n++)
                {
                    // he stands square in front of the bench, as near as its solid lets him, looking down at the top (try 1), level (try 2), up (try 3)
                    float pitch = n == 0 ? 35f : n == 1 ? 5f : -25f; { var from = cs.BenchAt + rot * Vector3.forward * 0.68f; O.Move.Place(from, cs.BenchYaw + 180f); if (T.Camera) { T.Camera.Yaw = cs.BenchYaw + 180f; T.Camera.Pitch = pitch; } } yield return Wait(0.6f);
                    float len = kind == "stick" ? 0.7f : 0.45f; var near = pt.position - pt.forward * 0.7f; near.y = r.SeenY(near.x, near.z);
                    var q = wf.W.Make(kind, 0.1f, near, near + pt.right * len); wf.W.Pieces.Add(q); wf.PlaceAt(q, near, pt.right); yield return Wait(0.6f);
                    bool took = wf.TakeIntoHand(q); if (T.Camera) { T.Camera.Yaw = cs.BenchYaw + 180f; T.Camera.Pitch = pitch; } yield return Wait(1f); float rad = WoodFireRig.VisR(q); var l0 = Quaternion.Inverse(rot) * ((q.A + q.B) * 0.5f - cs.BenchAt); float h0 = Mathf.Min(q.A.y, q.B.y) - rad - top;
                    bool over = Mathf.Abs(l0.x) < CraftSlice.BenchLongM * 0.5f && Mathf.Abs(l0.z) < CraftSlice.BenchDeepM * 0.5f; bool let = wf.QTap(); string said = W.LastSay; yield return Wait(0.3f); var e03 = Quaternion.Inverse(rot) * ((q.A + q.B) * 0.5f - cs.BenchAt); float h03 = Mathf.Min(q.A.y, q.B.y) - rad - top; yield return Wait(3.2f); var m1 = (q.A + q.B) * 0.5f; yield return Wait(0.5f);
                    float lowA = q.A.y - rad - top, lowB = q.B.y - rad - top; var loc = Quaternion.Inverse(rot) * ((q.A + q.B) * 0.5f - cs.BenchAt); float drift = ((q.A + q.B) * 0.5f - m1).magnitude;
                    bool on = Mathf.Abs(lowA) < 0.04f && Mathf.Abs(lowB) < 0.04f, down = Mathf.Abs(q.A.y - rad - floor) < 0.12f && Mathf.Abs(q.B.y - rad - floor) < 0.12f;
                    Say($"  WOOD BY HAND {kind} {n + 1}, camera pitch {pitch:0} (down is plus): {(took ? "in his hand" : "NOT taken into the hand")}, standing {Flat(pt.position - cs.BenchAt).magnitude:0.00} m from the bench's middle; when let go its middle was {l0.x:+0.00;-0.00} m along and {l0.z:+0.00;-0.00} m across from the bench's middle, its lowest point {h0 * 100f:+0;-0} cm from the top ({(over ? "over the top" : "NOT over the top")}); Q {(let ? "let it go" : "did NOTHING")} ('{said}'); 0.3 s later its middle was {e03.z:+0.00;-0.00} m across, its lowest point {h03 * 100f:+0;-0} cm from the top; after 4 s its ends' undersides are {lowA * 100f:+0;-0} cm and {lowB * 100f:+0;-0} cm from the top, its middle {loc.x:+0.00;-0.00} m along and {loc.z:+0.00;-0.00} m across, it moved {drift * 100f:0.0} cm in the last half second: {(on ? "it LIES ON THE TOP" : down ? "it lies on the floor" : "it lies NEITHER flat on the top nor flat on the floor")}");
                }
                yield return Still("4b_wood_on_bench");
                {   // the same let-go with no bench near, to tell what the bench adds
                    var from = cs.BenchAt + rot * Vector3.forward * 2.6f; from.y = r.SeenY(from.x, from.z); O.Move.Place(from, cs.BenchYaw); if (T.Camera) { T.Camera.Yaw = cs.BenchYaw; T.Camera.Pitch = 5f; } yield return Wait(0.6f);
                    var near = pt.position - pt.forward * 0.7f; near.y = r.SeenY(near.x, near.z); var q = wf.W.Make("stick", 0.1f, near, near + pt.right * 0.7f); wf.W.Pieces.Add(q); wf.PlaceAt(q, near, pt.right); yield return Wait(0.6f);
                    bool took = wf.TakeIntoHand(q); if (T.Camera) { T.Camera.Yaw = cs.BenchYaw; T.Camera.Pitch = 5f; } yield return Wait(1f); float rad = WoodFireRig.VisR(q), y0 = Mathf.Min(q.A.y, q.B.y) - rad; var m0w = (q.A + q.B) * 0.5f; wf.QTap(); float hi = y0;
                    for (float t = Time.time; Time.time - t < 1f;) { hi = Mathf.Max(hi, Mathf.Min(q.A.y, q.B.y) - rad); Keep(); In5.Tick(); yield return null; }
                    yield return Wait(3f); Say($"  WOOD BY HAND with NO bench near (he stands {Flat(pt.position - cs.BenchAt).magnitude:0.0} m from it, his back to it, pitch 5): {(took ? "in his hand" : "NOT taken")}; let go {(y0 - pt.position.y) * 100f:0} cm over his feet; in the next second it rose at most {(hi - y0) * 100f:+0;-0} cm; after 4 s it lies {Flat((q.A + q.B) * 0.5f - m0w).magnitude:0.00} m from where it was let go, {(Mathf.Min(q.A.y, q.B.y) - rad - pt.position.y) * 100f:+0;-0} cm from his feet's height");
                }
                // the bench by the hull fire at night, no light of the gate's
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 22f)); yield return Wait(1.5f);
                { var toFire = Flat(r.HullFireAt - cs.BenchAt).normalized; var from = cs.BenchAt + toFire * 1.5f + Quaternion.Euler(0f, 90f, 0f) * toFire * 0.5f; from.y = r.SeenY(from.x, from.z); var to = Flat(cs.BenchAt - from); float yw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; O.Move.Place(from, yw); if (T.Camera) { T.Camera.Yaw = yw; T.Camera.Pitch = 20f; } }
                yield return Wait(1f); Say($"  FORCED: the clock set to 22:00 for one still of the bench by the hull fire ({Flat(r.HullFireAt - cs.BenchAt).magnitude:0.0} m from it); no light added"); yield return Still("4c_bench_by_hull_fire_night");
                O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, 13f)); yield return Aim(bAt, 1.7f, () => cs.BenchAimed);
            }
            bool locked = Cursor.lockState == CursorLockMode.Locked; yield return Click5(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); yield return Wait(0.3f);
            bool byClick = cs.ListOpen; if (!byClick) { cs.OpenList(); Say($"  FORCED: the list opened by the gate's own call (the cursor was {(locked ? "locked" : "not locked in this batch run, and the click needs the locked cursor of play")})"); }
            Check22(cs.ListOpen, $"a left click on the bench opens its list{(byClick ? "" : " (NOT proved by a click in this run)")}"); yield return Wait(0.3f);
            var k0 = cs.Clothes(); var a0 = cs.Ammo(); string Line(CraftSlice.Recipe k) { string o = k.Name + ":"; foreach (var c in k.Costs) o += $" {c.Word} {c.Have}/{c.Want}"; return o + (k.Ready ? " READY" : k.Done ? " WORN" : " not yet"); }
            Say($"  the list, as he comes with what he picked up: {Line(k0)} | {Line(a0)}"); yield return Still("5_list_not_yet");
            yield return Click5(cs.MakeAt0); yield return Wait(0.3f);
            Check22(!FrozenDead.ClothesOn && cs.LastSaid.Contains("still needs"), $"MAKE with too little is refused in words: '{cs.LastSaid}'");
            // the materials: the coat as found, cloth in the pack, metal and powder lying by the bench
            FrozenDead.CoatC = S.coatC; int needCloth = fd.settings.frozen.scrapsForClothes; while (inv.Inv.CountOf(CraftSlice.Cloth) < needCloth) inv.Inv.Add(CraftSlice.Cloth, CraftSlice.Cloth);
            while (Metal() > 0) inv.TakeOne(CraftSlice.Metal);
            int needMetal = S.craftClothesMetal + S.craftAmmoMetal; for (int k = 0; k < needMetal; k++) { var q = cs.BenchAt + Quaternion.Euler(0f, cs.BenchYaw - 25f + k * 25f, 0f) * Vector3.forward * 2.2f; q.y = r.GroundY(q.x, q.z); cs.LayOne(0, q, k * 70f); }
            { var q = cs.BenchAt + Quaternion.Euler(0f, cs.BenchYaw + 55f, 0f) * Vector3.forward * 3.5f; q.y = r.GroundY(q.x, q.z); cs.LayOne(2, q); } { var q = cs.BenchAt + Quaternion.Euler(0f, cs.BenchYaw + 55f, 0f) * Vector3.forward * (S.craftNearBenchM + 1.5f); q.y = r.GroundY(q.x, q.z); cs.LayOne(2, q); }
            Say($"  FORCED: the found coat put on him (+{S.coatC:0}), cloth in the pack made up to {needCloth}, his scrap metal taken out of the pack; {needMetal} scrap metal laid 2.2 m from the bench, one powder tin 3.5 m from it and one {S.craftNearBenchM + 1.5f:0.0} m from it (outside the {S.craftNearBenchM:0} m)");
            yield return Wait(0.3f); k0 = cs.Clothes(); a0 = cs.Ammo(); Say($"  the list now: {Line(k0)} | {Line(a0)}");
            Check22(k0.Ready && a0.Ready && Metal() == 0 && cs.Have(CraftSlice.Powder) == 1, $"what lies within {S.craftNearBenchM:0} m of the bench counts and what lies beyond does not: scrap metal {cs.Have(CraftSlice.Metal)} with 0 in the pack, powder tins {cs.Have(CraftSlice.Powder)} of the 2 laid");
            yield return Still("6_list_ready");
            float felt0 = SnowRig.ClothesC; int lyingM = cs.Lying(0); yield return Click5(cs.MakeAt0); yield return Wait(1.5f);
            Check22(FrozenDead.ClothesOn && inv.Inv.CountOf(CraftSlice.Cloth) == 0 && cs.Lying(0) == lyingM - S.craftClothesMetal, $"MAKE on the warm clothes: worn at once, {needCloth} cloth and {S.craftClothesMetal} lying scrap metal spent ('{cs.LastSaid}'); what he wears warms him by {felt0:0.0} then {SnowRig.ClothesC:0.0} deg C (the cold's own number, SnowRig.ClothesC)");
            int mags0 = inv.Inv.CountOf(CrashWatchPatrol.MagId), tins0 = cs.Lying(2); yield return Click5(cs.MakeAt1); yield return Wait(0.5f);
            int magSize = pat && pat.Gun ? pat.Gun.Frames[3].MagSize : 0;
            Check22(inv.Inv.CountOf(CrashWatchPatrol.MagId) == mags0 + Mathf.Max(1, Mathf.RoundToInt(S.craftAmmoRounds / (float)Mathf.Max(1, magSize))) && cs.Lying(2) == tins0 - 1, $"MAKE on the ammo: magazines in the pack {mags0} to {inv.Inv.CountOf(CrashWatchPatrol.MagId)} (a magazine holds {magSize}), one lying powder tin and {S.craftAmmoMetal} scrap metal spent ('{cs.LastSaid}')");
            yield return Still("7_list_made");
            yield return Click5(cs.MakeAt1); yield return Wait(0.3f); Check22(cs.LastSaid.Contains("still needs"), $"a second MAKE with nothing left is refused in words: '{cs.LastSaid}'");
            yield return Tap5(Key.F); yield return Wait(0.3f); Check22(!cs.ListOpen, "F closes the list");

            // ---- 5 cheap data: thousands lying far off ----
            int n0 = cs.Pieces.Count; var far = r.WakeAt + Vector3.forward * 150f; var swl = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < 5000; i++) { var q = far + new Vector3((i % 100) * 1.5f - 75f, 0f, (i / 100) * 1.5f); q.y = r.WakeAt.y; cs.LayOne(i % 3, q, i * 37f); }
            float layMs = (float)swl.Elapsed.TotalMilliseconds; yield return Wait(0.5f); float allMs = cs.LastRebuildMs; int objs = 0; foreach (var t in Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)) if (t.name.Contains("CRAFT")) objs++;
            int i5 = Nearest(0, pt.position); if (i5 >= 0 && Flat(cs.Pieces[i5].At - pt.position).magnitude < 40f) { yield return Aim(cs.Pieces[i5].At + Vector3.up * 0.05f, 1.2f, () => cs.Aimed == i5); yield return Tap5(Key.F); yield return Wait(0.3f); }
            Say($"  FORCED: 5000 things laid 150 m off as data: laying took {layMs:0.0} ms, drawing all their squares once {allMs:0.0} ms ({cs.Chunks} squares); taking one thing by him afterwards redrew its own square in {cs.LastRebuildMs:0.00} ms; bodies made by the slice: {objs}");
            Check22(cs.Pieces.Count == n0 + 5000 && cs.LastRebuildMs < 5f && objs == 0, "5000 lying things add no object, no body and no frame work: a pick-up redraws one 16 m square");
            // ---- 6 restart (Alt+R) and death with the slice ----
            {
                var spot0 = cs.BenchAt; int made = (FrozenDead.ClothesOn ? 1 : 0); int magsNow = inv.Inv.CountOf(CrashWatchPatrol.MagId);
                Say($"  before the restart: bench {(cs.BenchBuilt ? "built" : "not built")}, the crash holds {r.BenchSolids.Count} bench solid, scrap metal in the pack {Metal()}, warm clothes {(made == 1 ? "worn" : "not worn")}, magazines {magsNow}, lying things {cs.Pieces.Count - CountGone()}, plates broken {cs.PlatesBroken}");
                for (int round = 0; round < 2; round++)
                {
                    string how = round == 0 ? "Alt+R" : "death"; int rs0 = CrashWatchRestart.Count;
                    if (round == 1)
                    {   // something to lose again: metal into the pack, the bench built
                        for (int k = 0; k < CraftSlice.BenchCosts; k++) inv.Inv.Add(CraftSlice.BenchPays, CraftSlice.BenchPays); for (int k = 0; k < 2; k++) inv.Inv.Add(CraftSlice.Metal, CraftSlice.Metal);
                        yield return Aim(cs.BenchAt + Vector3.up * 0.5f, 2.5f, () => true); inv.ByHand(1); yield return Wait(1f);
                        Say($"  FORCED before the death: {CraftSlice.BenchCosts} {CraftSlice.BenchPays}s and 2 scrap metal put in the pack, the bench built again ({(cs.BenchBuilt ? "built" : "NOT built")}, the crash holds {r.BenchSolids.Count} solid), {Metal()} scrap metal left in the pack");
                        cb.Kill("FORCED: killed by the gate");
                    }
                    else yield return AltR36();
                    { double t0 = UnityEditor.EditorApplication.timeSinceStartup; while ((CrashWatchRestart.Count == rs0 || CrashWatchRestart.Busy) && UnityEditor.EditorApplication.timeSinceStartup - t0 < 400.0) yield return null; }
                    { double t0 = UnityEditor.EditorApplication.timeSinceStartup; while ((CraftSlice.I == null || !CraftSlice.I.Laid || Object.FindAnyObjectByType<LoopInventory>() == null || Object.FindAnyObjectByType<LoopInventory>().Inv == null) && UnityEditor.EditorApplication.timeSinceStartup - t0 < 120.0) yield return null; }
                    cs = CraftSlice.I; r = CrashWatchRig.I; S = r.S; cb = Object.FindAnyObjectByType<ColdBody>(); inv = Object.FindAnyObjectByType<LoopInventory>(); pt = O.Valley.Player.transform; yield return Wait(1f);
                    Check22(CrashWatchRestart.Count == rs0 + 1 && cs && cs.Laid, $"{how}: the restart ran ({CrashWatchRestart.LastWhy}) and the slice is laid again");
                    Check22(!cs.BenchBuilt && cs.BenchBuilds == 0 && r.BenchSolids.Count == 0 && !inv.HandCan(1), $"{how}: the bench is gone (the crash holds {r.BenchSolids.Count} bench solid); the row reads 'BENCH {inv.HandNeeds(1)}'");
                    Check22(Flat(cs.BenchAt - spot0).magnitude < 0.01f, $"{how}: the reserved spot is the same place ({Flat(cs.BenchAt - spot0).magnitude:0.00} m from before)");
                    Check22(Metal() == 0 && inv.Inv.CountOf(CraftSlice.Cloth) == 0 && inv.Inv.CountOf(CraftSlice.Powder) == 0, $"{how}: no scrap metal, cloth or powder tin in the pack ({Metal()}, {inv.Inv.CountOf(CraftSlice.Cloth)}, {inv.Inv.CountOf(CraftSlice.Powder)})");
                    Check22(!FrozenDead.ClothesOn && SnowRig.ClothesC < 0.01f && FrozenDead.CoatC <= 0f, $"{how}: no warm clothes and no coat on him (what he wears warms him by {SnowRig.ClothesC:0.0})");
                    Check22(inv.Inv.CountOf(CrashWatchPatrol.MagId) == magsStart, $"{how}: magazines in the pack {inv.Inv.CountOf(CrashWatchPatrol.MagId)}, as at the first start ({magsStart})");
                    Check22(cs.Lying(0) == lay0[0] && cs.Lying(1) == lay0[1] && cs.Lying(2) == lay0[2] && cs.Plates.Count == lay0[3] && cs.PlatesBroken == 0 && cs.Pieces.Count == lay0[4], $"{how}: the wreck's things lie as at the first start: scrap metal {cs.Lying(0)}, cloth {cs.Lying(1)}, powder tins {cs.Lying(2)}, plates {cs.Plates.Count} whole (first start {lay0[0]}, {lay0[1]}, {lay0[2]}, {lay0[3]}); the 5000 laid by the gate are gone ({cs.Pieces.Count} things in all)");
                    { var k2 = cs.Clothes(); var a2 = cs.Ammo(); Say($"  {how}: the recipes read: {Line(k2)} | {Line(a2)}"); }
                }
            }
            Time.captureFramerate = 0; In5.End();
        }
    }
}
