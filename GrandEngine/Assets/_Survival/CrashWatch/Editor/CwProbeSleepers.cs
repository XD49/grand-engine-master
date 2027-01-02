using System.Collections;
using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using GE.Survival.WatchGaze;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // SLEEPER-1: the first sleepers in the crash world. -cw29 -cw19 -cwSeed N [-cwSleeper 1..3].
    // Part 1: the places (the Level Designer's list on the game's own ground). Part 2: the sleeper's own fire under the crash world's
    // fire rules. Part 3: the Watcher's raid there (the raid clock, the 20 Dec numbers): how the machines cope with the ground.
    // He is kept alive and warm by the probe. The thaw's warmth is FORCED in part 3 (said in the facts and on the stills).
    public static partial class CwProbe
    {
        static bool Cw29 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw29") >= 0;
        static IEnumerator Run29()
        {
            fails22 = 0; if (Cw36) yield return Restart36(false); /* ONE-WORLD-1: the thaw, the lock and the raid in a restarted world */ yield return Up6(); var r = CrashWatchRig.I; var g = GazeRig.I;
            { float t = Time.time; while ((g == null || !g.Ready) && Time.time - t < 60f) { g = GazeRig.I; yield return null; } }
            if (T == null || r == null || !r.CrashLaid || g == null || !g.Ready || !g.Calls) { Say("the crash world or the gaze did not come up"); Done(2); yield break; }
            { float t = Time.time; while (CrashWatchSleepers.Made.Count == 0 && Time.time - t < 60f) yield return null; }
            var cb = Object.FindAnyObjectByType<ColdBody>(); var pt = T.Player.transform; var sp = r.SpawnAt; var S = r.S; pre = $"sleeper_seed{seed}_"; var pat = CrashWatchPatrol.I;
            void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } }
            IEnumerator Wait(float s) { float until = Time.time + s; while (Time.time < until) { Keep(); yield return null; } }
            IEnumerator Until(System.Func<bool> ok, float max) { float until = Time.time + max; while (Time.time < until && !ok()) { Keep(); yield return null; } }
            var M = CrashWatchSleepers.Made; var P = CrashWatchSleepers.Spots;
            Say($"=== SLEEPER-1, seed {T.Seed}: {P.Count} places picked, {M.Count} sleepers stand; he is kept alive and warm by the probe ===");
            foreach (var line in CrashWatchSleepers.Note.Split('\n')) Say("  " + line.Trim());
            // ---- part 1: the places ----
            Check22(P.Count == S.sleeperN && M.Count == P.Count, $"{S.sleeperN} places and as many sleepers ({P.Count} places, {M.Count} sleepers)");
            if (M.Count == 0) { Say($"RESULT cw29 seed {T.Seed}: {fails22} FAILED"); Done(1); yield break; }
            float nearPair = 1e9f, nearCrash = 1e9f, farCrash = 0f, steep = 0f; int easy = 0, notOk = 0, unseen = 0, moved = 0;
            for (int a = 0; a < P.Count; a++)
            {
                float dc = Flat(P[a].At - sp).magnitude; nearCrash = Mathf.Min(nearCrash, dc); farCrash = Mathf.Max(farCrash, dc); steep = Mathf.Max(steep, P[a].SteepDeg); if (P[a].Easy) easy++; if (!P[a].Ok) notOk++; if (P[a].MovedM > 0f) moved++;
                for (int b = a + 1; b < P.Count; b++) nearPair = Mathf.Min(nearPair, Flat(P[a].At - P[b].At).magnitude);
                bool seen = CrashWatchRocks.LandSeen(r, P[a].At.x, P[a].At.z); if (!seen) unseen++;
                float rock = 1e9f; foreach (var t in CrashWatchRocks.Rocks) if (t) rock = Mathf.Min(rock, Flat(t.position - P[a].At).magnitude);
                Say($"  place {a + 1}: the Watcher {(seen ? "sees" : "DOES NOT SEE")} its ground; the eye is {Flat(r.EyeAt - P[a].At).magnitude:0} m off; nearest cover rock {(rock > 1e8f ? "none" : rock.ToString("0") + " m")}; bearing from the crash {(Mathf.Atan2(P[a].At.x - sp.x, P[a].At.z - sp.z) * Mathf.Rad2Deg + 360f) % 360f:0} degrees");
                Check22(rock >= S.sleeperRockFreeM, $"place {a + 1}: no cover rock within {S.sleeperRockFreeM:0} m (nearest {(rock > 1e8f ? "none" : rock.ToString("0.0") + " m")})");
            }
            Say($"  the rocks' rule refused {CrashWatchRocks.BySleeper} spots for standing within {S.sleeperRockFreeM:0} m of a sleeper; {CrashWatchRocks.Groups.Count} groups laid");
            Check22(nearPair >= S.sleeperApartM, $"sleepers at least {S.sleeperApartM:0} m apart (nearest two {nearPair:0} m)");
            Check22(nearCrash >= 150f && farCrash <= 620f, $"all 300 to 600 m from the crash, none within 150 m (nearest {nearCrash:0} m, farthest {farCrash:0} m)");
            Check22(notOk == 0 && steep <= S.sleeperRayDeg, $"36 rays to {S.sleeperRayM:0} m on the game's ground: nothing over {S.sleeperRayDeg:0} degrees (steepest {steep:0.0}; {moved} moved, {notOk} failed)");
            Check22(easy >= 1, $"an easy place is among them ({easy} easy)");
            Check22(unseen == 0, $"the Watcher sees the ground of every place ({unseen} unseen: there a sleeper's beat cannot bring the raid)");
            // ---- the swarm's map before any raid ----
            yield return Wait(3f);
            bool ruled = CrashWatchPatrol.ByPlayer && pat && pat.Swarm && pat.HuntNow != "Out" && pat.Swarm.Alive > 0; // PATROL-PLAYER-1: with a patrol out the map lies round what it searches
            if (pat && pat.Swarm) Check22((ruled ? Flat(pat.Swarm.SiteWanted - pat.RingAt).magnitude < 21f : Flat(pat.Swarm.Site - sp).magnitude < 2f) && !pat.Aside, $"before any raid the one swarm rig's map is round {(ruled ? "what the patrol searches" : "the crash")} (it is {Flat(pat.Swarm.Site - sp).magnitude:0} m from it; given back {pat.SiteBacks} time(s); stepped aside {pat.Asides})");
            else Check22(false, "the one swarm rig stands before a sleeper can call");
            Check22(Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None).Length == 1, $"one swarm rig in the crash world ({Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None).Length})");
            // ---- which sleeper ----
            int pick = -1; { var args = System.Environment.GetCommandLineArgs(); int ai = System.Array.IndexOf(args, "-cwSleeper"); if (ai >= 0 && ai + 1 < args.Length && int.TryParse(args[ai + 1], out int n)) pick = n - 1; }
            if (pick < 0 || pick >= M.Count) { pick = 0; for (int a = 0; a < P.Count; a++) if (P[a].Easy) { pick = a; break; } }
            var sl = M[pick]; var fs = sl.FireSpot;
            // wait for the first patrol, so the stepping aside is seen with machines alive
            yield return Until(() => pat && pat.Swarm && pat.Swarm.Alive > 0, 100f); int patrolAlive = pat && pat.Swarm ? pat.Swarm.Alive : 0;
            Say($"--- sleeper {pick + 1} ({(P[pick].Easy ? "easy" : "not easy")}): the patrol has {patrolAlive} alive at the crash when he goes there (he is put there by the probe: the walk is not tested here) ---");
            var stand = sl.transform.position + sl.transform.forward * (sl.settings.blockM.z * 0.5f + sl.settings.fireSpotM + 3.5f); stand.y = r.GroundY(stand.x, stand.z);
            T.Player.Teleport(stand + Vector3.up * 0.5f, T.Player.Yaw); yield return Until(() => sl.layFire && sl.LaidPieces > 0, 30f); yield return Wait(2f);
            fs = sl.FireSpot; stand = fs + sl.transform.forward * 3.5f; stand.y = r.GroundY(stand.x, stand.z); T.Player.Teleport(stand + Vector3.up * 0.3f, T.Player.Yaw); yield return Wait(1.5f);
            Check22(sl.layFire && sl.LaidPieces > 0, $"near him the sleeper is set on the snow and its fire laid ({sl.LaidPieces} pieces; {CrashWatchSleepers.Seated} sleeper(s) seated)");
            yield return Wait(1.5f); var axe29 = Object.FindAnyObjectByType<WoodAxe>(); int inList = 0; if (axe29) foreach (var t in axe29.Trees) if (t != null && t.Go && Flat(t.At - sl.transform.position).magnitude <= S.sleeperTreesM) inList++;
            Say($"  wood: {CrashWatchSleepers.TreesReal} of the land's dead trees within {S.sleeperTreesM:0} m are now trees he can fell ({CrashWatchSleepers.TreesWaiting} wait for the fine ground to reach them); in the axe's list within {S.sleeperTreesM:0} m: {inList}; the nearest {CrashWatchSleepers.NearestTree(sl.transform.position):0} m from the sleeper; drawn copies hidden {CrashWatchSleepers.DrawnHidden}");
            Check22(inList >= 3 && CrashWatchSleepers.NearestTree(sl.transform.position) <= 60f, $"at least 3 trees he can fell within {S.sleeperTreesM:0} m, one within 60 m ({inList}; nearest {CrashWatchSleepers.NearestTree(sl.transform.position):0} m). Felling one and carrying the wood is NOT tested here");
            float sink = r.GroundY(sl.transform.position.x, sl.transform.position.z) - sl.transform.position.y;
            Say($"  the block stands {sink:0.00} m into the snow; the fire spot is {fs.y - sl.transform.position.y:+0.00;-0.00} m against the block's foot; snow there {r.GroundY(fs.x, fs.z) - T.Gen.Height(fs.x, fs.z):0.00} m deep; it is {O.Clock.Face}");
            var back = sl.transform.forward; var side = sl.transform.right;
            Shot($"sleeper{pick + 1}_1_as_found", fs + back * 9f + side * 4f + Vector3.up * 2.6f, sl.transform.position + Vector3.up * 1.2f, "the sleeper as he finds it: the raider coder's grey boxes, the fire laid, the log pile"); yield return Wait(0.5f);
            // ---- part 2: its own fire, the crash world's rules ----
            var Wf = W.W; var twigs = new List<GE.Survival.Fire.WoodPiece>(); int logs = 0;
            foreach (var p in Wf.Pieces) { if (Flat(p.Mid - fs).magnitude > 1.2f) continue; if (p.Kind == "twig") twigs.Add(p); else if (p.Kind == "log") logs++; }
            float gone = 0f; foreach (var p in twigs) gone = Mathf.Max(gone, Mathf.Abs(p.Mid.y - (r.GroundY(p.Mid.x, p.Mid.z))));
            Say($"  the laid fire: {twigs.Count} twigs and {logs} logs within 1.2 m of the spot; a twig lies at most {gone:0.00} m off the snow's surface");
            string lit = ""; foreach (var p in twigs) { var res = Wf.Light(p, p.A, false); lit += res + " "; }
            Say($"  lighting the {twigs.Count} twigs with a flame: {lit}");
            float t0 = Time.time, faceMax = 0f, thaw0 = sl.Thaw; int litFrames = 0, frames = 0; float firstLit = -1f, lastLit = -1f; string trace = "";
            float nextNote = 0f;
            while (Time.time - t0 < 75f)
            {
                Keep(); frames++; if (sl.FireLit) { litFrames++; if (firstLit < 0f) firstLit = Time.time - t0; lastLit = Time.time - t0; } faceMax = Mathf.Max(faceMax, sl.FaceC);
                if (Time.time - t0 >= nextNote) { nextNote += 15f; int burn = 0, ember = 0; foreach (var p in Wf.Pieces) if (Flat(p.Mid - fs).magnitude < 1.5f) foreach (var s in p.S) { if (s.S == GE.Survival.Fire.SegState.Burning) burn++; else if (s.S == GE.Survival.Fire.SegState.Ember) ember++; } trace += $"{Time.time - t0:0} s: {burn} flame, {ember} ember, face {sl.FaceC:0} C, thaw {sl.Thaw:0.000}; "; }
                yield return null;
            }
            Say($"  75 s of its own fire: {trace}");
            Say($"  lit {100f * litFrames / Mathf.Max(1, frames):0}% of the time (first {firstLit:0.0} s, last {lastLit:0.0} s); warmest at the face {faceMax:0} C (the thaw needs over {sl.settings.stallC:0}, full at {sl.settings.fullC:0}); thaw {thaw0:0.000} -> {sl.Thaw:0.000}; pulses {sl.Pulses}; gaze calls taken {g.Calls.Taken} of {g.Calls.Beats} beats");
            Check22(litFrames > 0, "its fire catches from a flame under the crash world's fire rules");
            { // THAW-1: with thaw.sleeper_big_fire on, the row of thaw_sites.csv must rule (the old rule gives the thaw at full warmth)
                float r0 = SwarmSleeper.ThawRate(sl.settings, sl.FaceC), r1 = SwarmSleeper.ThawBy != null ? SwarmSleeper.ThawBy(sl) : r0; Say($"  THAW RATE now: {(r0 > 0f ? 1f / r0 / 60f : 0f):0.0} minutes by the old rule, {(r1 > 0f ? 1f / r1 / 60f : 0f):0.0} by the one in use; {Mathf.Max(0f, CrashWatchThaw.FireC(Wf, sl.Front)):0} C from the fire"); if (CrashWatchThaw.SleeperOn) Check22(Mathf.Abs(r1 - r0) > 0.02f * r0, "the switch thaw.sleeper_big_fire changes the thaw"); }
            Check22(sl.Thaw > thaw0, $"its own fire thaws it (thaw {sl.Thaw:0.000} after 75 s; at this rate the full thaw would take {(sl.Thaw > thaw0 ? 75f / (sl.Thaw - thaw0) / 60f : 0f):0.0} minutes against {sl.settings.thawS / 60f:0.0} at full warmth)");
            Shot($"sleeper{pick + 1}_2_its_fire", fs + back * 7f + side * 3f + Vector3.up * 2.2f, sl.transform.position + Vector3.up * 1.0f, $"its own fire 75 s after lighting, face {sl.FaceC:0} C"); yield return Wait(0.5f);
            // ---- part 3: the Watcher's raid here. The thaw's warmth is FORCED (80 C at the face) so the nine waves come on the table ----
            var rig = pat ? pat.Swarm : SwarmRig.I; if (!rig) { Check22(false, "a swarm rig for the raid"); Say($"RESULT cw29 seed {T.Seed}: {fails22} FAILED"); Done(1); yield break; }
            sl.GateFaceC = CrashWatchThaw.SleeperOn ? 2000f : 80f; sl.GateLit = 1; float tr = Time.time; int found = 0; g.OnFound += _ => found++;
            Say($"--- the raid: thaw FORCED warm (80 C at the face) from here; raid switch {(g.Calls.RaidOn ? "on" : "OFF")}; the swarm's set speed {rig.settings.speedMs.x:0.0} to {rig.settings.speedMs.y:0.0} m/s ---");
            yield return Until(() => RaidClock.I && RaidClock.I.Running, 60f); var rc = RaidClock.I;
            Check22(rc && rc.Running && rc.Source == sl, $"the sleeper's beat calls the gaze, found starts the raid clock at this sleeper ({Time.time - tr:0.0} s after the fire counted as lit; found {found})");
            if (!rc || !rc.Running) { Say($"  gaze state {g.State}, in light {g.InLight}, calls taken {g.Calls.Taken} of {g.Calls.Beats}, unheard {g.Calls.Unheard}"); Say($"RESULT cw29 seed {T.Seed}: {fails22} FAILED"); Done(1); yield break; }
            yield return Wait(0.3f);
            Check22(pat.Aside, $"the patrol stepped aside: body health {rig.settings.hp:0} (20 Dec: {S.raidHp:0}), bite {rig.GetComponent<SwarmLife>().settings.biteHurt:0} (the patrol's was {S.patrolBiteHurt:0}), hunt tickets {rig.GetComponent<SwarmLife>().settings.huntTickets}, bite tickets {rig.GetComponent<SwarmLife>().settings.biteTickets}; the map is round the sleeper ({Flat(rig.Site - sl.transform.position).magnitude:0} m off)");
            Check22(Mathf.Approximately(sl.settings.thawS, S.sleeperThawS) && sl.settings.maxAlive == S.sleeperMaxAlive && sl.settings.breakersMax == S.sleeperBreakersMax, $"the 20 Dec numbers on the sleeper: thaw {sl.settings.thawS:0} s, at most {sl.settings.maxAlive} alive, {sl.settings.breakersMax} breaker");
            // every machine the clock sends: where born, how long to the fire, where it stood still
            const int Max = 512; var seenK = new bool[Max]; var bornT = new float[Max]; var bornAt = new Vector3[Max]; var arrT = new float[Max]; var lastAt = new Vector3[Max]; var lastT = new float[Max]; var stuck = new bool[Max]; var genOf = new int[Max];
            int born = 0, arrived = 0, stuckN = 0, shotDead = 0; var times = new List<float>(); var speeds = new List<float>(); var stuckNotes = new List<string>(); float worstSlopeBorn = 0f, worstClimb = 0f; bool midShot = false; int aliveMax = 0;
            float until = Time.time + 150f; var him = pt;
            // ROLLER-1: what the raid costs, measured and not felt: he stands still, shoots nothing and is healed each frame, so what each frame took is added up. -cwRaidWall: FORCED, a closed ring of 24 stand-in wall pieces of 60 health, 4 m round him
            var rl = rig.GetComponent<SwarmLife>(); float lost = 0f, deadAt = -1f, firstHurt = -1f; int bites0 = rl.Bites, kills0 = rig.Kills, gnaws0 = rl.Gnaws; var ring = new List<SwarmWallCell>();
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwRaidWall") >= 0)
            {
                for (int i = 0; i < 24; i++) { var q = Quaternion.Euler(0f, i * 15f, 0f); var w = him.position + q * Vector3.forward * 4f; w.y = r.GroundY(w.x, w.z) + 1f; var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = "raid check wall"; go.SetActive(false); go.transform.SetPositionAndRotation(w, q); go.transform.localScale = new Vector3(1.08f, 2.8f, 0.3f); var wc = go.AddComponent<SwarmWallCell>(); wc.hp = 60f; go.SetActive(true); ring.Add(wc); }
                Physics.SyncTransforms(); GE.Survival.Core.BreakCells.Changed();
            }
            while (Time.time < until && !(sl.Thawed && Time.time - tr > 125f))
            {
                if (cb && cb.Health < 100f) { lost += 100f - cb.Health; if (firstHurt < 0f) firstHurt = Time.time - tr; if (deadAt < 0f && lost >= 100f) deadAt = Time.time - tr; }
                Keep(); float now = Time.time; aliveMax = Mathf.Max(aliveMax, rig.Alive);
                for (int k = 0; k < rig.Count && k < Max; k++)
                {
                    if (!rig.IsAlive(k) || !rig.FromRaid[k]) { seenK[k] = false; continue; }
                    if (seenK[k] && (rig.Born[k] - bornAt[k]).sqrMagnitude > 0.01f) seenK[k] = false; // the slot was used again
                    var p = rig.Pos[k];
                    if (!seenK[k]) { seenK[k] = true; born++; bornT[k] = now; bornAt[k] = rig.Born[k]; arrT[k] = -1f; lastAt[k] = p; lastT[k] = now; stuck[k] = false; worstSlopeBorn = Mathf.Max(worstSlopeBorn, CrashWatchRocks.SlopeDeg(r, p.x, p.z)); worstClimb = Mathf.Max(worstClimb, Mathf.Abs(p.y - fs.y)); continue; }
                    if (arrT[k] >= 0f) continue;
                    float df = Flat(p - fs).magnitude, dh = Flat(p - him.position).magnitude;
                    if (df < 6f || dh < 4f) { arrT[k] = now - bornT[k]; arrived++; times.Add(arrT[k]); float way = Flat(bornAt[k] - p).magnitude; speeds.Add(way / Mathf.Max(0.1f, arrT[k])); continue; }
                    if (now - lastT[k] >= 6f)
                    {
                        if (Flat(p - lastAt[k]).magnitude < 1f && !stuck[k] && df > 16f) { /* within 16 m they wait their turn in the ring (hunt and bite tickets) */ stuck[k] = true; stuckN++; if (stuckNotes.Count < 8) stuckNotes.Add($"one stood still 6 s, {df:0} m from the fire, on {CrashWatchRocks.SlopeDeg(r, p.x, p.z):0} degrees, {p.y - fs.y:+0.0;-0.0} m against the fire, snow {r.GroundY(p.x, p.z) - T.Gen.Height(p.x, p.z):0.0} m deep"); }
                        lastAt[k] = p; lastT[k] = now;
                    }
                }
                if (!midShot && rc.Wave >= 5 && rig.Alive >= 8) { midShot = true; Shot($"sleeper{pick + 1}_3_the_raid", fs + back * 14f + side * 7f + Vector3.up * 6f, fs + Vector3.up * 0.8f, $"FORCED: thaw warmth 80 C. The raid at wave {rc.Wave}, {rig.Alive} machines alive, thaw {sl.Thaw:0.00}"); }
                yield return null;
            }
            times.Sort(); speeds.Sort(); string waves = ""; int wantAll = 0, madeAll = 0; for (int i = 0; i < rc.WaveSizes.Count; i++) { int want = Mathf.RoundToInt(rc.settings.machines[i] * rc.settings.size); wantAll += want; madeAll += rc.WaveSizes[i]; waves += $"{rc.WaveSizes[i]}/{want} "; }
            Say($"  waves sent {rc.Wave} of {rc.Waves} in {Time.time - tr:0} s (made/wanted: {waves}); {madeAll} of {wantAll} machines made; most alive at once {aliveMax}; a wall breaker: {rc.Breakers}; thaw {sl.Thaw:0.00}{(sl.Thawed ? " (thawed)" : "")}");
            int ringDown = 0; foreach (var w in ring) if (!w || w.Down) ringDown++; int raidLive = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.FromRaid[k]) raidLive++;
            Say($"  WHAT IT COST with {(SwarmRig.RollerOn ? "rollers" : "the small machines")}{(ring.Count > 0 ? ", a ring of walls round him" : ", no walls")} (he stands still and never shoots): {born} came, {raidLive} live at the end, {rig.Kills - kills0} died; {rl.Bites - bites0} hits on him, {lost:0} health taken in all, the first at {firstHurt:0} s; {(deadAt < 0f ? "he would have lived" : $"he would have died at {deadAt:0} s")}; wall pieces broken {ringDown} of {ring.Count}, gnaws {rl.Gnaws - gnaws0}");
            Say($"  born 40 to 55 m out: steepest ground at a birth place {worstSlopeBorn:0} degrees, the most height against the fire {worstClimb:0.0} m");
            Say($"  {arrived} of {born} reached the fire or him; time from birth: quickest {(times.Count > 0 ? times[0] : 0f):0.0} s, middle {(times.Count > 0 ? times[times.Count / 2] : 0f):0.0} s, slowest {(times.Count > 0 ? times[times.Count - 1] : 0f):0.0} s; straight-line pace: middle {(speeds.Count > 0 ? speeds[speeds.Count / 2] : 0f):0.0} m/s, slowest {(speeds.Count > 0 ? speeds[0] : 0f):0.0} m/s");
            int never = 0; for (int k = 0; k < Max && k < rig.Count; k++) if (seenK[k] && arrT[k] < 0f && rig.IsAlive(k) && Time.time - bornT[k] > 30f) never++;
            Say($"  stood still 6 s more than 16 m from the fire: {stuckN}; alive over 30 s and never arrived: {never}"); foreach (var n in stuckNotes) Say("    " + n);
            Check22(rc.Wave >= 8, $"the clock sent its waves ({rc.Wave} of {rc.Waves})");
            Check22(madeAll >= wantAll * 0.9f || aliveMax >= rc.settings.maxAlive - 2, $"the waves found places to be born ({madeAll} of {wantAll}; short only by the cap of {rc.settings.maxAlive} alive)");
            Check22(born > 0 && arrived >= born * 0.85f, $"at least 85% of the machines reach the fire or him ({arrived} of {born})");
            Check22(stuckN <= born * 0.1f, $"at most 10% stand still 6 s more than 16 m from the fire ({stuckN} of {born})");
            int patrolLeft = 0; float patrolFar = 0f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && !rig.FromRaid[k]) { patrolLeft++; patrolFar = Mathf.Max(patrolFar, Flat(rig.Pos[k] - sp).magnitude); }
            Say($"  the patrol's own machines meanwhile: {patrolLeft} alive, the farthest {patrolFar:0} m from the wake spot (they are not steered while the raid is on)");
            Shot($"sleeper{pick + 1}_4_end", fs + back * 12f + side * 6f + Vector3.up * 5f, fs + Vector3.up * 0.8f, $"FORCED: thaw warmth 80 C. After the raid's waves, {rig.Alive} alive, thaw {sl.Thaw:0.00}"); yield return Wait(0.5f);
            Say($"RESULT cw29 seed {T.Seed}: {(fails22 == 0 ? "PASS" : fails22 + " FAILED")}"); if (Cw36) { In5.Begin(); yield return Die36("after dying at the end of the thaw and the raid, no key"); In5.End(); }
            if (Cw36) { Say($"RESULT cw36 seed {T.Seed}, the whole gate (die, Alt+R, a fresh start, then the thaw, the lock and the raid in the restarted world): {(fails22 + fails36 == 0 ? "PASS" : (fails22 + fails36) + " FAILED")}"); Done(fails22 + fails36 == 0 ? 0 : 1); yield break; } Done(fails22 == 0 ? 0 : 1);
        }
    }
}
