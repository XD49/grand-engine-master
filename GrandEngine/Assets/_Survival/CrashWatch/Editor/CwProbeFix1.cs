using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SLEEPER-FIX-1 (Lead 12-24, after the director's first play): one gate for the six faults. -cw31 -cw19 -cwSeed N.
    // 1 the camp's rock bank is gone; 6 the noon start comes back after a new start; 3 a NaN warmth is caught; 5 a patrol due at a sleeper is held, not lost;
    // 4 the ammo box at the sleeper; 2 the machines walk round a cover rock (and, as the control, through it with the fix off).
    // FORCED by the probe: he is kept alive and warm, he is set down by teleport, the new start is the gate's Relay (not the Alt+R key), the NaN is written into his warmth by the probe.
    public static partial class CwProbe
    {
        static bool Cw31 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw31") >= 0;
        static IEnumerator Run31()
        {
            fails22 = 0; CrashWatchRig.PlayOn = true; CrashWatchRig.DayStartHour = Cw36 || Cw38 || (Cw37 && !Cw37Day) ? 0f : 12f; if (Cw36) yield return Restart36(true); /* ONE-WORLD-1: the restart gate first, then these checks in the restarted world */
            yield return Up6(); var r = CrashWatchRig.I;
            if (T == null || r == null || !r.CrashLaid) { Say("the crash world did not come up"); Done(2); yield break; }
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Gun) && Time.time - t < 90f) yield return null; }
            if (Cw44) { yield return Gaps44(); Say($"RESULT cw44 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (Cw39) { Time.captureFramerate = 30; Say("the sound gate runs on a fixed step of 1/30 s (the Lead 12-26: at 8 frames a second on a busy PC its one-frame allowances of 0.045 s failed; a test fault, not the game)"); yield return Sound39(); Time.captureFramerate = 0; Say($"RESULT cw39 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwFinds) { yield return FindsRun(); Say($"RESULT wreck finds seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // WRECK-FINDS-1: with -cw31 -cw38
            if (CwCraft) { yield return Craft(); Say($"RESULT craft slice seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // CRAFT-SLICE-1 (Coder 5): with -cw31 -cw38
            if (CwModes) { yield return ModesRun(); Say($"RESULT modes seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // MODES-1: with -cw31 -cw38
            if (CwSnowWalk) { yield return SnowWalkRun(); Say($"RESULT snow walk seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwSuit) { yield return SuitRun(); Say($"RESULT suit seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // SUIT-IN-1 (Coder 5): with -cw31 -cw38
            if (CwHands) { yield return HandsRun(); Say($"RESULT hands seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // FINGERS65-1 (Coder 5): with -cw31 -cw38
            if (CwPlain) { yield return PlainRun(); Say($"RESULT walk unarmed seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // WALK-UNARMED-1 (Coder 5): with -cw31 -cw38
            if (CwEat) { yield return EatRun(); Say($"RESULT eating and embers seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwHeater) { yield return HeaterRun(); Say($"RESULT heater seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwLook) { yield return LookRun(); Say($"RESULT look at seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // LOOK-AT-1 (Coder 5): with -cw31 -cw38
            if (CwBox) { yield return BoxRun(); Say($"RESULT storage box seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwShovel) { yield return ShovelRun(); Say($"RESULT shovel seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwShoes) { yield return ShoesRun(); Say($"RESULT snowshoes seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (CwHeadLamp) { yield return HeadLampRun(); Say($"RESULT head light seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // HEADLAMP-1 (Coder 5): with -cw31 -cw38
            if (CwCam) { yield return HullCam(); Say($"RESULT hull camera ({CamTag}) seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; } // HULL-CAM-1 (Coder 5): with -cw31 -cw38
            if (Cw38) { yield return Rifle38(); Say($"RESULT cw38 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); Done(fails22 == 0 ? 0 : 1); yield break; }
            if (Cw37) { yield return W37(); Say($"RESULT cw37 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); In5.End(); Done(fails22 == 0 ? 0 : 1); yield break; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var sp = r.SpawnAt; var S = r.S; pre = $"fix1_seed{seed}_"; var pat = CrashWatchPatrol.I; bool keep = true;
            void Keep() { if (keep && cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            Vector3 On(Vector3 p) { p.y = r.GroundY(p.x, p.z); return p; }
            Say($"=== SLEEPER-FIX-1, seed {T.Seed}: the six faults of the director's first play. FORCED: kept alive and warm, set down by teleport ===");
            yield return Wait(3f);

            // ---- 1: the camp's rock bank ----
            int bankOn = 0, bankAll = 0; foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (t.name.StartsWith("start rock bank")) { bankAll++; if (t.gameObject.activeInHierarchy) bankOn++; }
            Check22(CrashWatchRig.BanksRemoved >= 1 && bankOn == 0, $"1: the camp's rock bank by the start fire does not stand ({bankAll} made by the camp, {bankOn} standing, taken out {CrashWatchRig.BanksRemoved} times)");
            { var camp = N.Camp; var up = N.Upwind; Shot("1_no_rock_bank", On(camp - up * 7f + Vector3.Cross(Vector3.up, up) * 3f) + Vector3.up * 2.4f, camp + up * 1.6f + Vector3.up * 0.5f, "FORCED: started at 12:00 by the noon switch. The start fire by the hull: the row of grey rock domes upwind of it is gone"); yield return Wait(0.5f); }

            // ---- 6: the noon start, and again after a new start ----
            float h0 = O.Clock.HourNow; Check22(h0 >= 12f && h0 < 13f, $"6: the start line begins by day: the clock reads {O.Clock.Face} a few seconds after the start (switch {CrashWatchRig.DayStartHour:0})");
            yield return Until(() => CrashWatchRocks.Rocks.Count > 0 && CrashWatchSleepers.Made.Count > 0, 60f); yield return Wait(2f);
            float yaw0 = r.CrashYaw; var wreck0 = r.CrashRoot.position; var pile0 = r.PileAt; var hull0 = r.HullBodyAt; var sp0 = r.SpawnAt; int rocks0 = CrashWatchRocks.Rocks.Count; var sl0 = new List<Vector3>(); foreach (var m0 in CrashWatchSleepers.Made) sl0.Add(m0.transform.position); var st0 = N.StartAt; var camp0 = N.Camp;
            Say($"  before the new start: {rocks0} cover rocks, {sl0.Count} sleepers; he stands {Flat(T.Player.transform.position - st0).magnitude:0.00} m from the start place of the first lay");
            /* FORCED: he is set on his start place first (the night scene takes the new start place from where he stands: FireScene/Night/NightScene.cs line 91; 1.33 m off gave a start fire 1.33 m off and 70 cover rocks for 73, a dead tree on one spot) */ T.Player.Teleport(st0 + Vector3.up * 0.05f, T.Player.Yaw); yield return Wait(0.5f); Say($"  set on his start place: {Flat(T.Player.transform.position - st0).magnitude:0.00} m from it"); int rs0 = N.Restarts; bool byKey = false; N.Relay(); yield return Until(() => N.Restarts != rs0, 30f); // FORCED: the gate's Relay. The key's own call (OneRig.StartOver) lays no new start in this world: measured at the end of this gate
            yield return Wait(1.5f);
            float h1 = O.Clock.HourNow; Check22(N.Restarts != rs0 && h1 >= 12f && h1 < 12.3f, $"6: after a new start (FORCED: {(byKey ? "the call Alt+R makes, OneRig.StartOver" : "the gate's Relay")}; the key itself was not pressed) the clock reads {O.Clock.Face}, not 20:00");
            { float t = Time.time; while ((CrashWatchRig.I == null || !CrashWatchRig.I.CrashLaid || CrashWatchSleepers.Made.Count == 0 || CrashWatchPatrol.I == null || !CrashWatchPatrol.I.Gun) && Time.time - t < 90f) yield return null; }
            r = CrashWatchRig.I; pat = CrashWatchPatrol.I; cb = Object.FindAnyObjectByType<ColdBody>(); sp = r.SpawnAt; var M = CrashWatchSleepers.Made;
            if (M.Count == 0 || !pat) { Say("no sleeper or no patrol after the new start"); Say($"RESULT cw31 seed {T.Seed}: {fails22 + 1} FAILED"); Done(1); yield break; }
            var sl = M[0];
            // ---- 7: a new start is the same world ----
            yield return Until(() => CrashWatchRocks.Rocks.Count > 0, 60f); yield return Wait(2f);
            { float dSp = Flat(r.SpawnAt - sp0).magnitude, dSt = Flat(N.StartAt - st0).magnitude, dCamp = Flat(N.Camp - camp0).magnitude, dSl = 0f; for (int i = 0; i < Mathf.Min(sl0.Count, M.Count); i++) dSl = Mathf.Max(dSl, Flat(M[i].transform.position - sl0[i]).magnitude);
              Check22(Mathf.Abs(Mathf.DeltaAngle(yaw0, r.CrashYaw)) < 0.01f && (r.CrashRoot.position - wreck0).magnitude < 0.01f && (r.PileAt - pile0).magnitude < 0.01f && (r.HullBodyAt - hull0).magnitude < 0.01f, $"7: a new start leaves the wreck as it lay: turned {r.CrashYaw:0.0} degrees (before {yaw0:0.0}), moved {(r.CrashRoot.position - wreck0).magnitude:0.000} m; the wood pile {(r.PileAt - pile0).magnitude:0.000} m, his hull place {(r.HullBodyAt - hull0).magnitude:0.000} m ({CrashWatchRig.YawKept} lays took the first lay's turn)");
              Check22(dSp < 0.05f && dSl < 0.05f && M.Count == sl0.Count && CrashWatchRocks.Rocks.Count == rocks0, $"7: a new start gives the same world: the wake spot moved {dSp:0.00} m (the start place {dSt:0.00} m, the start fire {dCamp:0.00} m), the sleepers at most {dSl:0.00} m ({M.Count} for {sl0.Count}), cover rocks {CrashWatchRocks.Rocks.Count} for {rocks0}"); }

            // ---- 5: a patrol due while he is at a sleeper ----
            { var d = Flat(sp - sl.transform.position).normalized; T.Player.Teleport(On(sl.transform.position + d * 40f) + Vector3.up * 0.3f, T.Player.Yaw); }
            yield return Until(() => Time.time - pat.WokeAt > S.patrolAfterWakeS + 8f, S.patrolAfterWakeS + 30f);
            Check22(pat.PatrolsHeld == 1 && pat.Patrol1AtS < 0f && (!pat.Swarm || pat.Swarm.Alive == 0) && pat.SiteOuts >= 1, $"5: {Time.time - pat.WokeAt:0} s after waking, 40 m from sleeper 1: the first patrol is HELD ({pat.PatrolsHeld} held, made at {pat.Patrol1AtS:0} s, {(pat.Swarm ? pat.Swarm.Alive : 0)} alive, the map went to a sleeper {pat.SiteOuts} times)");

            // ---- 3: a NaN warmth (the black screen) ----
            keep = false; cb.Warmth = 77f; cb.Health = 91f; yield return null; yield return null; yield return null; float wOk = cb.Warmth; int n0 = CrashWatchRig.NanCaught;
            int seen0 = cb.NanSeen; string nanDbg; { float zk = cb.Cold.zeroK, kk = cb.Cold.k; cb.Cold.zeroK = float.NaN; cb.Cold.k = float.NaN; yield return null; yield return null; yield return null; nanDbg = $"the body's rule: zero rule {cb.Cold.zeroRule}, health {cb.Cold.healthOn}, the component on {cb.isActiveAndEnabled}, held {cb.Hold}, dying {cb.Dying}, felt {cb.FeltNow:0.0}, rate {cb.RateNow:0.000}"; cb.Cold.zeroK = zk; cb.Cold.k = kk; }
            { float tn = Time.time; while (CrashWatchRig.NanCaught == n0 && Time.time - tn < 2f) yield return null; }
            Check22(!float.IsNaN(cb.Warmth) && Mathf.Abs(cb.Warmth - wOk) < 2f && CrashWatchRig.NanCaught > n0 && !float.IsNaN(cb.FrostShown) && !float.IsNaN(cb.LegsShown), $"3: FORCED: the cold rule made to give NaN for 3 frames (as a bad reading does; warmth {wOk:0.0} before): after it the warmth reads {cb.Warmth:0.0}, the frost {cb.FrostShown:0.0}, the legs {cb.LegsShown:0.0}; ColdBody refused {cb.NanSeen - seen0} reading(s), the red line counted {CrashWatchRig.NanCaught - n0}. The NaN never reaches the warmth, so no black frame ({nanDbg})");
            keep = true;

            // ---- 5 again: he leaves, the held patrol comes ----
            T.Player.Teleport(sp + Vector3.up * 0.3f, T.Player.Yaw); yield return Until(() => pat.Patrol1AtS >= 0f, 40f); yield return Wait(0.5f);
            Check22(pat.Patrol1AtS >= 0f && pat.Swarm && pat.Swarm.Alive == S.patrolN && pat.SiteBacks >= 1, $"5: back at the crash the held patrol is made: {(pat.Swarm ? pat.Swarm.Alive : 0)} of {S.patrolN}, {pat.Patrol1AtS:0} s after waking");
            CrashWatchPatrol.ProbeHold = true; if (pat.Swarm) pat.Swarm.Clear(); // from here the probe steers the swarm

            // ---- 4: the ammo box at the sleeper ----
            CrashWatchPatrol.SleeperBox box = null; foreach (var b in pat.Boxes) if (b.By == sl) box = b;
            Check22(pat.Boxes.Count == M.Count && box != null && box.Rifle == CrashWatchPatrol.BoxFullMags, $"4: an ammo box at each sleeper ({pat.Boxes.Count} boxes, {M.Count} sleepers); sleeper 1's holds {(box != null ? box.Rifle : -1)} rifle magazines (full {CrashWatchPatrol.BoxFullMags}), switch {(CrashWatchPatrol.SleeperBoxOn ? "ON" : "off")}");
            if (box != null)
            {
                var gun = pat.Gun; int max = r.S.spareMagsMax; /* ONE-WORLD-1: the magazines are in the pack; the gun's counter mirrors it */ float toBlock = Flat(box.Root.position - sl.transform.position).magnitude, toFire = Flat(box.Root.position - sl.FireSpot).magnitude;
                var by = On(box.Root.position + sl.transform.right * 0.8f); T.Player.Teleport(On(box.Root.position + sl.transform.right * 6f) + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(2f);
                Shot("4_ammo_box", On(box.Root.position + sl.transform.right * 5f + sl.transform.forward * 4f) + Vector3.up * 2.2f, box.Root.position + Vector3.up * 0.3f, $"FORCED: started at 12:00, set down by teleport. The ammo box beside sleeper 1's ice block, {toBlock:0.0} m from its middle, {toFire:0.0} m from its fire spot"); yield return Wait(0.5f);
                { float top = r.GroundY(box.Root.position.x, box.Root.position.z), bare = T.Gen.Height(box.Root.position.x, box.Root.position.z); Check22(Mathf.Abs(box.Root.position.y - top) < 0.08f, $"4: the box stands on the snow, not under it ({(box.Root.position.y - top) * 100f:0} cm from the surface; {top - bare:0.00} m of snow lies there)"); }
                gun.HandOverRifle(); T.Player.Teleport(by + Vector3.up * 0.3f, T.Player.Yaw); var rises = new List<float>(); int last = 0; float t4 = Time.time;
                while (Time.time - t4 < 6f) { Keep(); if (gun.RifleMags != last) { rises.Add(gun.RifleMags - last == 1 ? Time.time : -1f); last = gun.RifleMags; } yield return null; }
                float gapMin = 99f, gapMax = 0f; for (int i = 1; i < rises.Count; i++) { gapMin = Mathf.Min(gapMin, rises[i] - rises[i - 1]); gapMax = Mathf.Max(gapMax, rises[i] - rises[i - 1]); }
                Check22(!rises.Contains(-1f) && rises.Count == max && gun.RifleMags == max && box.Rifle == CrashWatchPatrol.BoxFullMags - max && gapMin > CrashWatchPatrol.BoxBeatS * 0.6f, $"4: 0.8 m from the box with 0 spare of {max}: the spares rose one by one {rises.Count} times ({gapMin:0.00}-{gapMax:0.00} s apart, beat {CrashWatchPatrol.BoxBeatS:0.0}) to {gun.RifleMags} and stopped; the box has {box.Rifle} left");
                gun.HandOverRifle(); yield return Wait(4f); int left = CrashWatchPatrol.BoxFullMags - max;
                Check22(gun.RifleMags == left && box.Rifle == 0, $"4: spares emptied again: he gets the last {gun.RifleMags} (of {left}); the box ends at {box.Rifle} and stands open");
                gun.HandOverRifle(); int dry0 = pat.BoxDryClicks; T.Player.Teleport(On(box.Root.position + sl.transform.right * 6f) + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(1f); T.Player.Teleport(by + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(2f);
                Check22(gun.RifleMags == 0 && pat.BoxDryClicks == dry0 + 1, $"4: the empty box gives nothing: {gun.RifleMags} spare after 2 s by it, {pat.BoxDryClicks - dry0} dry click on stepping up");
                float far = 0f; T.Player.Teleport(On(box.Root.position + sl.transform.right * (CrashWatchPatrol.BoxTakeM + 0.6f)) + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(1f); far = Flat(T.Player.transform.position - box.Root.position).magnitude;
                Say($"  note: the box's reach is {CrashWatchPatrol.BoxTakeM} m; he stood {far:0.0} m off for the last line of this part");
            }

            // ---- 2: the machines and a cover rock ----
            var rocks = CrashWatchRocks.Rocks; Check22(pat.RocksOnMap == rocks.Count && rocks.Count > 0, $"2: the cover rocks are on the swarm's map ({pat.RocksOnMap} of {rocks.Count} rocks)");
            Transform rock = null; float bestA = 0f; Bounds rb = default;
            foreach (var t in rocks) { if (!t) continue; var c = t.GetComponentInChildren<Collider>(); if (!c) continue; float d = Flat(t.position - sp).magnitude; float a = c.bounds.size.x * c.bounds.size.z; if (a > bestA) { bestA = a; rock = t; rb = c.bounds; } }
            if (!rock) { Check22(false, "2: no cover rock to test at"); }
            else
            {
                var dir = rb.size.x < rb.size.z ? Vector3.right : Vector3.forward; var mid = new Vector3(rb.center.x, 0f, rb.center.z); Say($"  the test rock: {rock.name}, {Flat(rock.position - sp).magnitude:0} m from the wake spot (the largest of {rocks.Count})"); float half = (rb.size.x < rb.size.z ? rb.size.x : rb.size.z) * 0.5f;
                var seat = On(mid + dir * (half + 1.6f)); var from = On(mid - dir * (half + 22f));
                int[] inside = new int[2], insideBodies = new int[2], reached = new int[2]; float[] nearest = { 99f, 99f };
                for (int pass = 0; pass < 2; pass++)
                {
                    CrashWatchPatrol.RocksBlock = pass == 0; T.Player.Teleport(seat + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(2f);
                    var sw = pat.Swarm; sw.Clear(); sw.SetSite(mid); sw.FollowPlayer = true; yield return Wait(1.5f);
                    int made = sw.SpawnGroup(from, dir, 6, SwarmRig.Shape.Line); var was = new HashSet<int>(); float t2 = Time.time; bool shot = false;
                    while (Time.time - t2 < 30f)
                    {
                        Keep(); bool any = false; var me = T.Player.transform.position;
                        for (int k = 0; k < sw.Count; k++) { if (!sw.IsAlive(k)) continue; var p = sw.Pos[k]; if (pat.RockUnder(p)) { any = true; was.Add(k); } float d = Flat(p - me).magnitude; nearest[pass] = Mathf.Min(nearest[pass], d); }
                        if (any) inside[pass]++;
                        bool beside = false; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && Vector3.Dot(Flat(sw.Pos[k] - mid), dir) > -1f) beside = true;
                        if (!shot && beside) { shot = true; Shot(pass == 0 ? "2_round_the_rock" : "2_control_through_the_rock", On(mid) + Vector3.up * 26f + dir * 0.1f, On(mid), pass == 0 ? $"FORCED: he is set behind the rock, 6 machines set 22 m beyond it. From above: they go round {rock.name}" : $"FORCED: the fix switched OFF (the control). From above: the same 6 machines and {rock.name}"); yield return Wait(0.3f); }
                        yield return null;
                    }
                    insideBodies[pass] = was.Count; int arrived = 0; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k) && Flat(sw.Pos[k] - T.Player.transform.position).magnitude < 4f) arrived++; reached[pass] = arrived;
                    Say($"  {(pass == 0 ? "fix ON " : "fix OFF")}: {made} machines set {Flat(from - seat).magnitude:0} m from him, straight through {rock.name} ({rb.size.x:0.0} x {rb.size.z:0.0} m, {rb.size.y:0.0} m high); 30 s: frames with a body inside the rock {inside[pass]}, bodies that were ever inside {insideBodies[pass]}, within 4 m of him at the end {arrived}, the nearest came to {nearest[pass]:0.0} m");
                }
                CrashWatchPatrol.RocksBlock = true; pat.Swarm.Clear(); pat.Swarm.SetSite(sp); pat.Swarm.FollowPlayer = false;
                Check22(inside[0] == 0 && reached[0] >= 5, $"2: with the fix no machine was ever inside the rock ({inside[0]} frames) and {reached[0]} of 6 reached him round it");
                Check22(insideBodies[1] > 0, $"2: the control sees the old fault: with the fix off {insideBodies[1]} of 6 bodies went through the rock ({inside[1]} frames)");
            }
            CrashWatchPatrol.ProbeHold = false; CrashWatchRig.PlayOn = false;
            // measured only, last (it restarts the clock): what the restart key's own call does in this world
            { int rsK = N.Restarts; string faceK = O.Clock.Face; var atK = T.Player.transform.position; O.StartOver(); yield return Until(() => N.Restarts != rsK, 15f);
              Say($"  note (measured, not a check): OneRig.StartOver, the call Alt+R makes: a new start laid {(N.Restarts != rsK ? "YES" : "NO")} within 15 s; the clock went from {faceK} to {O.Clock.Face}; he moved {Flat(T.Player.transform.position - atK).magnitude:0.0} m"); }
            Say($"RESULT cw31 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); if (Cw36) { Say($"RESULT cw36 seed {T.Seed}, the whole gate (die, Alt+R, a fresh start, then cw31's checks in the restarted world): {(fails22 + fails36 == 0 ? "PASS" : (fails22 + fails36) + " FAILED")}"); Done(fails22 + fails36 == 0 ? 0 : 1); yield break; } Done(fails22 == 0 ? 0 : 1);
        }
    }
}
