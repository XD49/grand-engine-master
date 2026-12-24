using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-PILE-1 (WINDOWED, the siege scene): the swarm climbs by piling, slowly, at a wall and at what he stands on.
    //   Unity -projectPath . -executeMethod GE.Survival.Swarm.EditorTools.SwarmGate.PileClimbGate -logFile <log>
    // 40 machines each time. Cases: a 2 m wall round him that holds; a 2 m rock; the back of a sleeper's ice block; a 2 m wall of real
    // stick pieces; a 2 m earth ledge. On: the first one over/up, bites; stills at the start, half and over. Off: as before. SWARM_PILE_ONLY picks cases (W R I S L T).
    public static partial class SwarmGate
    {
        static string PcDir => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loop/swarm-pile-1"));
        public static void PileClimbGate()
        {
            EditorSceneManager.OpenScene(SiegeScene);
            running = true; fails.Clear(); jobs.Clear(); jobs.Push(RunPileClimb()); t0 = EditorApplication.timeSinceStartup; Directory.CreateDirectory(PcDir);
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void PcStill(string name, SwarmRig rig, Vector3 at, Vector3 look)
        {
            var cam = rig.Host.Camera.GetComponent<Camera>(); var go = new GameObject("still camera"); var c2 = go.AddComponent<Camera>(); c2.CopyFrom(cam); c2.enabled = false; c2.fieldOfView = 55f;
            go.transform.SetPositionAndRotation(at, Quaternion.LookRotation(look - at)); var rt = RenderTexture.GetTemporary(1280, 720, 24); c2.targetTexture = rt; c2.Render();
            var was = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = was;
            File.WriteAllBytes(Path.Combine(PcDir, name + ".jpg"), tex.EncodeToJPG(85)); c2.targetTexture = null; RenderTexture.ReleaseTemporary(rt); Object.Destroy(tex); Object.Destroy(go); Log($"still {name}.jpg");
        }
        sealed class PcRun { public float First = -1f, Press = -1f, Bite = -1f, Ms, MsMax, Frame, Frame95, FirstGnawed = -1f, HighestUp; public int Leaked; public float High; public float LeakT; public int Over, UpMost, Bites, Alive, Broken, Falls; public string Why = ""; }
        // a flat open place for a case: rise under 0.35 m over 12 m, 20 m of land round it, away from walls and sleepers, not used before
        static readonly List<Vector3> pcUsed = new List<Vector3>();
        static Vector3 PcSpot(SwarmRig rig)
        {
            var g = rig.Host.Ground; var h = rig.Host.StartPoint; Vector3 best = h; float bs = float.MaxValue;
            for (float x = -44f; x <= 44f; x += 4f) for (float z = -44f; z <= 44f; z += 4f)
                {
                    var c = new Vector3(h.x + x, 0f, h.z + z); if (!g.Contains(c.x - 22f, c.z - 22f) || !g.Contains(c.x + 22f, c.z + 22f) || !rig.InWindowPub(c + new Vector3(18f, 0f, 0f)) || !rig.InWindowPub(c - new Vector3(18f, 0f, 0f)) || !rig.InWindowPub(c + new Vector3(0f, 0f, 12f)) || !rig.InWindowPub(c - new Vector3(0f, 0f, 12f))) continue;
                    if (SwarmSleeper.All.Any(s => Flat(s.transform.position - c) < 16f) || pcUsed.Any(u => Flat(u - c) < 14f) || BreakCells.All.Any(b => b != null && b.Blocking && Flat(b.Bounds.center - c) < 12f)) continue;
                    float lo = 1e9f, hi = -1e9f; for (int i = -6; i <= 6; i += 2) for (int j = -6; j <= 6; j += 2) { float y = g.SurfaceHeight(c.x + i, c.z + j); lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); if (rig.Blocked != null && rig.Blocked(c.x + i, c.z + j)) hi += 5f; }
                    if (hi - lo < bs) { bs = hi - lo; best = c; }
                }
            best.y = g.SurfaceHeight(best.x, best.z); pcUsed.Add(best); Log($"spot {best.x:0},{best.z:0}: rise {bs:0.00} m over 12 m"); return best;
        }
        // 40 from 16 m along `from`; he stands at `at`; until waitS, or 12 s after the first one is over (inside: a body no longer on the outside)
        static void PcDay() { var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (one && one.Clock != null) one.Clock.Set(GE.Survival.One.DayClock.DayS(one.DaySettings.clock) * 0.25f); }
        static IEnumerator PcWave(SwarmRig rig, PcRun r, Vector3 at, Vector3 from, float waitS, bool on, string shots, System.Func<Vector3, bool> inside, System.Func<int> broken = null, int num = 40)
        {
            var pl = rig.Host.Player; var life = rig.GetComponent<SwarmLife>(); var RS = rig.settings; var g = rig.Host.Ground;
            rig.Clear(); PcDay(); yield return Frames(3); RS.pileOn = on; rig.FirstPressT = -1f; rig.PileJoins = rig.PileClimbs = rig.PileCollapses = rig.PileDropped = rig.PileLayerMost = 0; rig.RiseSMin = 99f;
            pl.Teleport(at, Quaternion.LookRotation(from).eulerAngles.y); yield return Seconds(1f); at = pl.transform.position; yield return GateInput.LookAt(rig.Host.Camera, at + from * 20f, 1.5f);
            int b0 = life.Bites; var sp = OnGround(rig, at.x + from.x * 16f, at.z + from.z * 16f); float t = Time.time; rig.SpawnGroup(sp, at - sp, num, SwarmRig.Shape.Clump);
            var frames = new List<float>(); double ms = 0; bool s1 = false, s2 = false, s3 = false; int msN = 0, n9 = 0; float said = -9f; string pSaid = rig.PileSaid; var trail = Enumerable.Range(0, 64).Select(_ => new List<Vector3>()).ToArray(); var trT = new float[64]; var clT = Enumerable.Repeat(-1f, 64).ToArray();
            while (Time.time - t < waitS)
            {
                float now = Time.time - t; int inN = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && inside(rig.Pos[k]) && !rig.InPile(k) && !rig.Climbing(k)) inN++;
                r.UpMost = Mathf.Max(r.UpMost, inN); r.High = Mathf.Max(r.High, rig.PileHeight); if (rig.PileClimbs == 0 && (broken == null || broken() == 0) && inN > r.Leaked) {
                    r.Leaked = inN; r.LeakT = now; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && inside(rig.Pos[k])) Log($"  LEAK t {now:0.0} body {k}: {string.Join(" > ", trail[k].Select(q => $"({q.x - at.x:0.00},{q.y - at.y:0.00},{q.z - at.z:0.00})"))} last climb {(clT[k] < 0f ? "never" : $"{now - clT[k]:0.0} s ago")}");
                }
                for (int k = 0; k < rig.Count && k < 64; k++) { if (rig.Climbing(k)) clT[k] = now; if (trail[k].Count == 0 || now - trT[k] > 0.1f) { trT[k] = now; trail[k].Add(rig.Pos[k]); if (trail[k].Count > 20) trail[k].RemoveAt(0); } }
 if (r.First < 0f && inN > r.Leaked) r.First = now; if (rig.PileSaid != pSaid) { pSaid = rig.PileSaid; if (n9++ < 25) Log($"  t {now:0.0}: {pSaid}"); } if (r.Press < 0f && rig.FirstPressT > 0f) r.Press = rig.FirstPressT - t;
                if (life.Bites > b0 && r.Bite < 0f) r.Bite = now; if (broken != null && r.FirstGnawed < 0f && broken() > 0) r.FirstGnawed = now;
                if (now > 4f) { frames.Add(Time.unscaledDeltaTime * 1000f); ms += rig.UpdateMs; msN++; r.MsMax = Mathf.Max(r.MsMax, rig.UpdateMs); }
                if (now - said > 5f) { said = now; Log($"  {shots ?? "-"} on {on} t {now:0}: high {rig.HighOn} ({rig.HighWhy}), piles [{rig.PileList}], grown {rig.PileGrown:0.00} of {rig.PileHeight:0.00} m, over {rig.PileClimbs}, inside/up {inN}, perched {rig.PerchedN}, bites {life.Bites - b0}, he is {pl.transform.position.y - at.y:0.00} m off his height"); }
                if (shots != null && rig.PileSize > 0)
                {
                    var f = rig.PileFaceOf(out var inD); var sd = Vector3.Cross(Vector3.up, inD); f.y = g.SurfaceHeight(f.x, f.z);
                    void Still(string n) => PcStill($"{shots}_{n}", rig, f - inD * 5f + sd * 5f + Vector3.up * 3.2f, f + inD * 0.3f + Vector3.up * 1.1f);
                    if (!s1 && rig.PileSize >= 3) { s1 = true; yield return Seconds(1f); Still("1_start"); }
                    else if (!s2 && rig.PileGrown >= rig.PileHeight * 0.6f && rig.PileTop >= 1) { s2 = true; yield return Seconds(1f); Still("2_half"); }
                    else if (!s3 && r.First >= 0f && now > r.First + 1.2f) { s3 = true; Still("3_over"); }
                }
                if (r.First >= 0f && now > r.First + 12f) break;
                yield return null;
            }
            frames.Sort(); r.Frame = frames.Count > 0 ? frames.Average() : 0f; r.Frame95 = frames.Count > 0 ? frames[(int)(frames.Count * 0.95f)] : 0f; r.Ms = msN > 0 ? (float)(ms / msN) : 0f;
            r.Over = rig.PileClimbs; r.Bites = life.Bites - b0; r.Alive = rig.Alive; r.Broken = broken != null ? broken() : 0; r.Why = rig.HighWhy;
        }
        static string PcSay(PcRun r) => $"first press {(r.Press < 0f ? "never" : $"{r.Press:0.0} s")}, first one over/up {(r.First < 0f ? "never" : $"{r.First:0.0} s{(r.Press > 0f ? $" ({r.First - r.Press:0.0} s after the press)" : "")}")}, over from a pile {r.Over}, most over/up at once {r.UpMost}, first bite {(r.Bite < 0f ? "never" : $"{r.Bite:0.0} s")}, bites {r.Bites}; swarm code {r.Ms:0.00} ms a frame (worst {r.MsMax:0.00}), frame {r.Frame:0.0} ms (p95 {r.Frame95:0.0}){(r.FirstGnawed >= 0f ? $"; first wall piece gnawed down {r.FirstGnawed:0.0} s, {r.Broken} down at the end" : "")}{(r.Leaked > 0 ? $"; NOT by a pile or a gap: {r.Leaked} inside from {r.LeakT:0.0} s" : "")}";
        // the case, on and off, and the check: on = the first one over 20 to 34 s after the first press at 25 s for 2 m (x the height); off = none
        static IEnumerator PcCase(SwarmRig rig, string tag, string what, float high, Vector3 at, Vector3 from, System.Func<Vector3, bool> inside, bool needBite)
        {
            float want = rig.settings.pileSPer2M * high / 2f; var a = new PcRun(); yield return PcWave(rig, a, at, from, want + 45f, true, tag, inside);
            float took = a.First - a.Press; if (a.High > 0.5f) want = rig.settings.pileSPer2M * a.High / 2f; Check(a.First > 0f && took >= want - 1f && took <= want + 12f && (!needBite || a.Bite > 0f), $"{tag} ON, {what}, {high:0.0} m, 40 machines, {rig.settings.pileSPer2M:0} s for 2 m (the pile has {a.High:0.00} m to climb, so {want:0.0} s): {PcSay(a)}; {a.Why}");
            var b = new PcRun(); yield return PcWave(rig, b, at, from, want + 15f, false, null, inside); Check(b.First < 0f && b.Bites == 0 && rig.PileJoins == 0 && rig.PerchedN == 0, $"{tag} OFF, the same: {PcSay(b)}");
            rig.Clear(); yield return Frames(3);
        }
        static Mesh PcRock(int seed)
        {   // a lumpy rock 2 m high, 8 sides, flat enough on top to stand on (a stand-in, not art)
            var rnd = new System.Random(seed); var v = new List<Vector3>(); var tr = new List<int>(); float[] hs = { -0.5f, 0.9f, 1.75f, 2f }, rs = { 2.1f, 1.95f, 1.6f, 1.25f }; const int N = 10;
            for (int l = 0; l < 4; l++) for (int i = 0; i < N; i++) { float a = i * Mathf.PI * 2f / N, q = rs[l] * (1f + (float)(rnd.NextDouble() - 0.5) * 0.14f); v.Add(new Vector3(Mathf.Cos(a) * q, hs[l], Mathf.Sin(a) * q)); }
            v.Add(new Vector3(0f, 2f, 0f)); for (int l = 0; l < 3; l++) for (int i = 0; i < N; i++) { int j = (i + 1) % N, p = l * N; tr.AddRange(new[] { p + i, p + N + i, p + j, p + j, p + N + i, p + N + j }); }
            for (int i = 0; i < N; i++) tr.AddRange(new[] { 3 * N + i, 4 * N, 3 * N + (i + 1) % N });
            var m = new Mesh { name = "gate rock" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
        static IEnumerator RunPileClimb()
        {
            float t = Time.time; SwarmRig rig = null;
            while ((rig = R) == null || rig.Host == null || !rig.Host.Ready || SwarmSleeper.All.Count < 2 || Time.time - t < 4f) { if (Time.time - t > 120f) { Check(false, "0: the siege scene never got ready"); yield break; } yield return null; }
            holdCold = holdHealth = true; pcUsed.Clear(); GateInput.Begin(); var RS = rig.settings; var life = rig.GetComponent<SwarmLife>(); var pl = rig.Host.Player; var g = rig.Host.Ground;
            Check(!RS.pileOn, $"the switch ships OFF; {RS.pileSPer2M:0} s for 2 m; hunt tickets {life.settings.huntTickets}"); foreach (var s in SwarmSleeper.All) s.GateLit = 0;
            var one = Object.FindAnyObjectByType<GE.Survival.One.OneRig>(); if (one && one.Clock != null) one.Clock.Set(GE.Survival.One.DayClock.DayS(one.DaySettings.clock) * 0.25f);
            foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); yield return Seconds(1f);
            string only = System.Environment.GetEnvironmentVariable("SWARM_PILE_ONLY") ?? ""; bool Do(string c) => only == "" || only.Contains(c); var X = Vector3.right;
            var lit = rig.Host.Camera.GetComponent<Camera>();
            if (Do("R"))
            {   // a 2 m rock (blocked in the swarm's grid as the world's rocks are)
                var me = PcSpot(rig); var go = new GameObject("gate rock"); go.transform.position = me; var m = PcRock(3); go.AddComponent<MeshFilter>().sharedMesh = m; go.AddComponent<MeshCollider>().sharedMesh = m;
                var mt = new Material(Shader.Find("Universal Render Pipeline/Lit")); mt.SetColor("_BaseColor", new Color(0.35f, 0.36f, 0.38f)); mt.SetFloat("_Smoothness", 0.1f); go.AddComponent<MeshRenderer>().sharedMaterial = mt;
                var was = rig.Blocked; rig.Blocked = (x, z) => new Vector2(x - me.x, z - me.z).magnitude < 2.2f || (was != null && was(x, z)); rig.ReadGround(); yield return Frames(3);
                var on = me + Vector3.up * 2.05f; System.Func<Vector3, bool> up = p => Flat(p - me) < 2f && p.y - me.y > 1.4f;
                yield return PcCase(rig, "rock", "him on a rock", 2f, on, X, up, true);
                if (Do("T"))
                {   // half the time: one number moves it
                    RS.pileSPer2M = 12f; var q = new PcRun(); yield return PcWave(rig, q, on, X, 45f, true, null, up); Check(q.First > 0f && q.First - q.Press >= 11f && q.First - q.Press < 21f, $"rock, the number at 12 s for 2 m: {PcSay(q)}"); 
                    // he gets down: those up there come down after him
                    int upN = rig.PerchedN; pl.Teleport(OnGround(rig, me.x - 9f, me.z) + Vector3.up * 0.1f, 90f); float td = Time.time, hiMax = 0f; int b1 = life.Bites; while (Time.time - td < 8f) yield return null;
                    int still = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { if (up(rig.Pos[k])) still++; hiMax = Mathf.Max(hiMax, rig.Pos[k].y - g.SurfaceHeight(rig.Pos[k].x, rig.Pos[k].z)); }
                    Check(upN > 0 && still == 0 && hiMax < 0.1f && !rig.HighOn && rig.Piles == 0, $"he gets down: {upN} were up there; 8 s later up there {still}, highest body {hiMax:0.00} m over the ground, piles {rig.Piles}, bites on him since {life.Bites - b1}");
                    // guns answer it: a foot body killed at half height drops the ones above and costs height
                    RS.pileSPer2M = 25f; rig.Clear(); yield return Frames(3); pl.Teleport(on, 90f); yield return Seconds(1f); var sp = OnGround(rig, me.x + 16f, me.z); rig.SpawnGroup(sp, me - sp, 40, SwarmRig.Shape.Clump); td = Time.time;
                    while (Time.time - td < 50f && (rig.PileGrown < 1.45f || rig.PileSize < 8)) yield return null; float g0 = rig.PileGrown; int n0 = rig.PileSize, d0 = rig.PileDropped, foot = rig.PileAt(0); if (foot >= 0) rig.Kill(foot); yield return Frames(2);
                    Check(foot >= 0 && rig.PileDropped - d0 == n0 - RS.pileLayerN && rig.PileGrown < g0 - 0.5f, $"one kill at the foot at {g0:0.00} m: {n0} in the pile, {rig.PileDropped - d0} dropped, height {g0:0.00} -> {rig.PileGrown:0.00} m");
                    // each kill at the top: does shooting the top ones hold it? (a fact)
                    td = Time.time; int kills = 0; float nextK = 0f; int b2 = life.Bites, o0 = rig.PileClimbs; while (Time.time - td < 40f) { if (Time.time > nextK) { nextK = Time.time + 2f; int top = rig.PileAt(rig.PileSize - 1); if (rig.PileTop >= 1 && top >= 0) { rig.Kill(top); kills++; } } yield return null; }
                    Log($"fact: one kill at the top of the pile every 2 s for 40 s: {kills} kills, got up {rig.PileClimbs - o0}, bites {life.Bites - b2}");
                    rig.Clear(); RS.pileOn = false;
                }
                Object.Destroy(go); rig.Blocked = was; rig.ReadGround(); yield return Frames(3);
            }
            foreach (float thick in new[] { 1f, 0.4f }) if (Do("W"))
            {   // a 2 m wall all round him (7 x 7), pieces that never break
                var me = PcSpot(rig) + new Vector3(0.5f, 0f, 0.5f); /* each piece in one cell of the swarm's grid */ const int H = 3; var made = new List<GameObject>();
                for (int x = -H; x <= H; x++) for (int z = -H; z <= H; z++) for (int lv = 0; lv < 2; lv++)
                        {
                            if (Mathf.Abs(x) != H && Mathf.Abs(z) != H) continue; var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = $"gate wall {x} {z} {lv}"; go.transform.position = new Vector3(me.x + x, me.y + 0.5f + lv, me.z + z);
                            go.transform.localScale = Mathf.Abs(x) == H && Mathf.Abs(z) == H ? Vector3.one : Mathf.Abs(x) == H ? new Vector3(thick, 1f, 1f) : new Vector3(1f, 1f, thick); go.AddComponent<SwarmWallCell>().hp = 1e9f; made.Add(go);
                        }
                Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(4);
                yield return PcCase(rig, thick > 0.5f ? "wall" : "wall_thin", $"him inside a wall that holds, {thick:0.0} m thick", 2f, me + Vector3.up * 0.1f, X, p => Mathf.Abs(p.x - me.x) < H - 0.2f && Mathf.Abs(p.z - me.z) < H - 0.2f, true);
                if (thick > 0.5f)
                {   // the old fault (not of this job): a wall lying across two cells of the grid, the switch OFF: how often is one through it?
                    var by = new Vector3(0.5f, 0f, 0.5f); foreach (var o in made) o.transform.position += by; Physics.SyncTransforms(); BreakCells.Changed(); yield return Frames(4); var m2 = me + by; int thr = 0;
                    for (int n = 0; n < 4; n++) { var q = new PcRun(); yield return PcWave(rig, q, m2 + Vector3.up * 0.1f, X, 40f, false, null, p => Mathf.Abs(p.x - m2.x) < H - 0.2f && Mathf.Abs(p.z - m2.z) < H - 0.2f); if (q.Leaked > 0) thr++; }
                    Log($"fact, old fault: the switch OFF, a 1 m thick wall half a cell off the swarm's grid: one or more got THROUGH it in {thr} of 4 waves of 40 (40 s each)");
                }
                foreach (var o in made) Object.Destroy(o); BreakCells.Changed(); yield return Frames(3);
            }
            var site0 = rig.Site;
            if (Do("I"))
            {   // the back of a sleeper's ice block (his own block, 3.2 x 2.2 x 2.4 m, the same size on survival/sleeper-1)
                var s = Named("Sleeper B"); s.GateSetThaw(0f); var c = s.transform.position; Log($"ice: block at {c.x:0.0},{c.z:0.0}, path window round {rig.Site.x:0.0},{rig.Site.z:0.0}"); if (!only.Contains("j")) { rig.SetSite(c); yield return Frames(3); } var back = -s.transform.forward; back.y = 0f; back.Normalize(); float gy = g.SurfaceHeight(c.x, c.z);
                yield return PcCase(rig, "ice", $"him on the sleeper's ice block, they come at its back", s.settings.blockM.y, c + Vector3.up * (s.settings.blockM.y + 0.05f), back, p => Flat(p - c) < 2.3f && p.y - c.y > 1.5f, true);
                // how many machines does the block take? small waves, nobody shoots
                foreach (int num in new[] { 5, 6, 7, 8, 12 })
                {
                    var q = new PcRun(); yield return PcWave(rig, q, c + Vector3.up * (s.settings.blockM.y + 0.05f), back, 60f, true, num == 7 ? "ice_seven" : null, p => Flat(p - c) < 2.3f && p.y - c.y > 1.5f, null, num);
                    Log($"fact: the ice block with {num} machines: {(q.First > 0f ? "REACHED" : "not reached")}: {PcSay(q)}");
                }
                rig.SetSite(site0); yield return Frames(3);
            }
            if (Do("S"))
            {   // a 2 m wall of real stick pieces he built (GridBuild: 60 health a piece), 7 x 7
                var gb = Object.FindAnyObjectByType<GridBuild>(); var me = PcSpot(rig); var slab = gb.SetSlab(me, 0f, gb.bigSlabR); yield return Frames(4); const int H = 3;
                void Build() { foreach (var w in slab.Walls.ToList()) if (w) Object.DestroyImmediate(w.gameObject); slab.Walls.Clear(); for (int lv = 0; lv < 2; lv++) for (int x = -H; x <= H; x++) for (int z = -H; z <= H; z++) if (Mathf.Abs(x) == H || Mathf.Abs(z) == H) gb.SetWall(slab, new Vector2Int(x, z), lv); Physics.SyncTransforms(); BreakCells.Changed(); }
                int Down() => slab.Walls.Count(w => w && !w.Blocking); System.Func<Vector3, bool> ins = p => Mathf.Abs(p.x - me.x) < H - 0.2f && Mathf.Abs(p.z - me.z) < H - 0.2f; float gn = life.settings.gnawDps;
                for (int n = 0; n < 3; n++) {
                Build(); yield return Frames(4); var a = new PcRun(); yield return PcWave(rig, a, me + Vector3.up * 0.1f, X, 60f, true, n == 0 ? "stick" : null, ins, Down); Log($"stick ON, real pieces ({slab.Walls.Count} of {gb.wallHp:0} health), they gnaw as always: {PcSay(a)}");
                rig.Clear(); Build(); yield return Frames(4); var b = new PcRun(); yield return PcWave(rig, b, me + Vector3.up * 0.1f, X, 60f, false, null, ins, Down); Log($"stick OFF, the same: {PcSay(b)}"); rig.Clear(); }
                rig.Clear(); Build(); yield return Frames(4); life.settings.gnawDps = 0f; var q = new PcRun(); yield return PcWave(rig, q, me + Vector3.up * 0.1f, X, 60f, true, "stick_nognaw", ins, Down); life.settings.gnawDps = gn;
                Check(q.First > 0f && q.First - q.Press >= 24f && q.First - q.Press < 38f && q.Broken == 0, $"stick ON, the gnaw paused, so only a pile gets them over: {PcSay(q)}");
                rig.Clear(); foreach (var w in slab.Walls.ToList()) if (w) Object.DestroyImmediate(w.gameObject); slab.Walls.Clear(); BreakCells.Changed(); yield return Frames(3);
            }
            if (Do("L"))
            {   // a 2.5 m earth ledge all round (2 m: its bank is at the limit of what they run up, switch off too) (6 x 6 m raised ground)
                var me = PcSpot(rig); var pts = new List<Vector2Int>(); int r = Mathf.CeilToInt(3f / g.Cell); int ci = Mathf.RoundToInt((me.x - g.Origin.x) / g.Cell), cj = Mathf.RoundToInt((me.z - g.Origin.y) / g.Cell);
                for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) { g.ChangeGround(ci + i, cj + j, 2.5f); pts.Add(new Vector2Int(ci + i, cj + j)); }
                rig.ReadGround(); yield return Seconds(1.5f); float top = g.SurfaceHeight(me.x, me.z); Log($"ledge: ground cell {g.Cell:0.00} m, top {top - me.y:0.00} m up");
                {   // on the fresh bank first, the switch off: do they run up it before any wave has trodden it?
                    System.Func<Vector3, bool> up = p => Mathf.Abs(p.x - me.x) < 2.8f && Mathf.Abs(p.z - me.z) < 2.8f && p.y - me.y > 2f; string Bank() => string.Join(" ", Enumerable.Range(0, 9).Select(i => $"{g.SurfaceHeight(me.x + 2.5f + i * 0.25f, me.z + 1f) - me.y:0.00}")); Log("ledge bank, fresh: " + Bank());
                    for (int n = 0; n < 2; n++) { var f = new PcRun(); yield return PcWave(rig, f, new Vector3(me.x, top + 0.1f, me.z), X, 40f, false, null, up); Log($"fact: ledge OFF, wave {n + 1} since the bank was made: {PcSay(f)}; bank now: {Bank()}"); }
                }
                yield return PcCase(rig, "ledge", "him on an earth ledge, no way round", 2.5f, new Vector3(me.x, top + 0.1f, me.z), X, p => Mathf.Abs(p.x - me.x) < 2.8f && Mathf.Abs(p.z - me.z) < 2.8f && p.y - me.y > 2f, true);
                foreach (var q in pts) g.ChangeGround(q.x, q.y, -2.5f); rig.ReadGround(); yield return Frames(3);
            }
            rig.Clear(); RS.pileOn = false;
        }
    }
}
