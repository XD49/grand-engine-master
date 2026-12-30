using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // SWARM-CLIMB-1 on the pieces HE places (the director 30 Dec: "Can we test with the grid wall?"): the siege scene, a slab, and wall, floor and
    // stair pieces set by GridBuild's own calls and its own rules (PieceOk, FloorOk), square to the swarm's map and turned 30 degrees off it.
    //   -batchmode -nographics -executeMethod GE.Survival.Swarm.EditorTools.SwarmClimbGrid.Go [-climbRed]
    public static class SwarmClimbGrid
    {
        const string Scene = "Assets/_Survival/Loop/Siege/Scenes/Survival_SiegePlay.unity";
        static bool red; static string pics; static int fails, seen, exc; static string exc1; static double t0; static readonly List<string> lines = new List<string>(); static readonly Stack<IEnumerator> job = new Stack<IEnumerator>();
        static SwarmRig rig; static SwarmLife life; static GridBuild g; static LoopGun gun; static GridBuild.Slab slab; static Vector3 spot; static float gnaw0;
        static void Say(string s) { lines.Add(s); Debug.Log("CLIMBGRID " + s); } static void Check(bool ok, string s) { if (!ok) fails++; Say($"{(ok ? "ok    " : "FAILED")} {s}"); }
        public static void Go()
        {
            red = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-climbRed") >= 0; { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-climbOut"); pics = i < 0 ? null : a[i + 1]; if (pics != null) Directory.CreateDirectory(pics); } EditorSceneManager.OpenScene(Scene); t0 = EditorApplication.timeSinceStartup; fails = exc = 0; seen = -1; exc1 = ""; lines.Clear(); job.Clear(); job.Push(Run());
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Exception && exc++ == 0) exc1 = m + " " + s; };
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 2700) { Check(false, "in time"); End(); return; } if (!EditorApplication.isPlaying || Time.frameCount == seen) return; seen = Time.frameCount; Time.captureFramerate = 30;
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = cb.Health = 100f; } if (gun) gun.GateHeal();
            try { while (job.Count > 0) { var j = job.Peek(); if (!j.MoveNext()) { job.Pop(); continue; } if (j.Current is IEnumerator i) { job.Push(i); continue; } return; } End(); } catch (System.Exception e) { Check(false, "EXCEPTION " + e); End(); }
        }
        static void End()
        {
            EditorApplication.update -= Step; Check(exc == 0, $"no exception while it played: {exc} {exc1}"); Say($"RESULT climbing on the grid's pieces{(red ? " (RED RUN: the switch stays off)" : "")}: {(fails == 0 ? "PASSED" : fails + " FAILED")}");
            if (pics == null) { var dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/climb-grid-1")); Directory.CreateDirectory(dir); File.WriteAllLines(Path.Combine(dir, red ? "gate_red.txt" : "gate.txt"), lines); } Time.captureFramerate = 0; EditorApplication.Exit(fails == 0 ? 0 : 1);
        }
        static IEnumerator Frames(int n) { while (n-- > 0) yield return null; }
        static IEnumerator Known() { yield return Frames(5); int n = 0; while (rig.settings.climbHigh && !rig.FacesKnown && n++ < 900) yield return null; yield return Frames(90); }

        // ---- building, by the grid's own calls ----
        static string why = ""; static int refused;
        static GridWall Put(int x, int z, int lv, int stair = -1) { var k = new Vector2Int(x, z); bool ok = stair >= 0 ? g.StairOk(slab, k, lv, out why) : g.PieceOk(slab, k, lv, out why); if (!ok) { refused++; Say($"note     the grid refuses a piece at {k}, level {lv}: {why}"); return null; } return g.SetWall(slab, k, lv, stair); }
        static void Lay(IEnumerable<Vector2Int> cells, int lv)
        {
            var left = cells.ToList(); bool more = true;
            while (more && left.Count > 0) { more = false; foreach (var k in left.ToArray()) { float top = g.BaseY(slab, k, lv); if (!g.PieceAt(slab, k, lv - 1)) foreach (var d in GridWall.D4) { var f = g.FloorAt(slab, k + d, lv); if (f) top = f.TopY; } if (!g.FloorOk(slab, k, lv, top, out why)) continue; g.SetFloor(slab, k, lv, top); left.Remove(k); more = true; } }
            if (left.Count > 0) { refused++; Say($"note     the grid refuses {left.Count} floor pieces, the first at {left[0]}: {why}"); }
        }
        static IEnumerable<Vector2Int> Square(int r, bool ring) { for (int x = -r; x <= r; x++) for (int z = -r; z <= r; z++) if (!ring || Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) == r) yield return new Vector2Int(x, z); }
        static void Ring(int r, int high, System.Func<int, int, int, bool> hole = null) { for (int lv = 0; lv < high; lv++) foreach (var k in Square(r, true)) if (hole == null || !hole(k.x, k.y, lv)) Put(k.x, k.y, lv); }
        static void Down()
        {
            rig.Clear(); if (slab == null) return; foreach (var f in slab.Floors) if (f) Object.DestroyImmediate(f.gameObject); foreach (var w in slab.Walls) if (w) Object.DestroyImmediate(w.gameObject); g.Slabs.Remove(slab); if (slab.View) Object.DestroyImmediate(slab.View.gameObject); if (slab.Root) Object.DestroyImmediate(slab.Root.gameObject); slab = null;
        }
        static Vector3 Mid { get { var m = g.CellWorld(slab, Vector2.zero); m.y = rig.Host.Ground.SurfaceHeight(m.x, m.z); return m; } }
        // turned: the slab off the swarm's map by a third of a cell and 30 degrees, as he will set it; else square to it, cell on cell
        static void New(bool turned) { Down(); var at = new Vector3(Mathf.Floor(spot.x) + 0.5f, spot.y, Mathf.Floor(spot.z) + 0.5f); if (turned) at += new Vector3(0.37f, 0f, 0.21f); slab = g.SetSlab(at, turned ? 30f : 0f, g.bigSlabR); rig.Host.Player.Place(Mid + Vector3.up * 0.15f, 180f); Physics.SyncTransforms(); }
        static Vector3 Local(Vector3 p) => Quaternion.Euler(0f, -slab.Yaw, 0f) * (p - Mid);

        // ---- watching, measured as in the test yard's own check ----
        sealed class Seen { public int Send, Climbers, Up, Over, In, Walked, MaxUp, Gnaws, Broken, Held, NoFeet, OneFoot, FarBody, Falls, Bad, Waits; public float HighY, LongS, FirstS = -1f; }
        static readonly Collider[] near = new Collider[48]; static bool Touch(Vector3 p, float m) { int n = Physics.OverlapSphereNonAlloc(p, m, near, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (SwarmFace.Solid(near[i])) return true; return false; }
        static IEnumerator Watch(string name, int r, float secs, Seen s, bool gnaws = false, Vector3? him = null, int n = 12)
        {
            rig.Clear(); life.settings.gnawDps = gnaws ? gnaw0 : 0f; if (him.HasValue) rig.Host.Player.Teleport(him.Value, 0f); BreakBase = slab.Walls.Count(w => w && !w.Blocking); yield return Known(); Random.InitState(100); if (him.HasValue) Say($"note     he stands {rig.Host.Player.transform.position.y - Mid.y:0.00} m up");
            var me = Mid; var at = new Vector3(me.x, 0f, me.z - 24f); at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); s.Send = rig.SpawnGroup(at, me - at, n, SwarmRig.Shape.Clump); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Climber(k)) s.Climbers++;
            int notes = 0; int u0 = rig.HighClimbs, o0 = rig.HighOver, f0 = rig.HighFalls, g0 = life.Gnaws; var up = new float[SwarmRig.Max]; var was = new bool[SwarmRig.Max]; var In = new HashSet<int>(); var walk = new HashSet<int>(); rig.FallWhy.Clear();
            for (float t = 0f; t < secs; t += Time.deltaTime)
            {
                int now = 0; for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k)) continue; var p = rig.Pos[k]; float gy = rig.Host.Ground.SurfaceHeight(p.x, p.z); var d = Local(p); float y = p.y - Mid.y;
                    if (rig.OnWall(k))
                    {
                        now++; was[k] = true; up[k] += Time.deltaTime; s.LongS = Mathf.Max(s.LongS, up[k]); s.HighY = Mathf.Max(s.HighY, y); if (s.FirstS < 0f) s.FirstS = t;
                        if (rig.Holds(k) && p.y - gy > 0.5f) { s.Held++; int on = 0; for (int l = 0; l < 4; l++) if (Touch(rig.DrawnFoot(k, l), 0.2f)) on++; if (on == 0) s.NoFeet++; else if (on == 1) s.OneFoot++; if (on < 2 && notes++ < 6) Say($"note     {on} feet on: {d:0.00} from the middle, {rig.ClimbNote(k)}, roll {rig.EdgeRoll(k):0.00}"); bool rolls = rig.EdgeRoll(k) > 0.05f && rig.EdgeRoll(k) < 0.95f; if (rig.Look[k] != 2 /* it bites him: it rears up, as on the ground; its feet still count */ && !Touch(rig.DrawnMid(k), rolls ? 0.65f : 0.9f)) { if (s.FarBody++ < 4) Say($"note     body far: {d:0.00} from the middle, {rig.ClimbNote(k)}, body {rig.DrawnMid(k).y - p.y:0.00} over its feet, he is {Vector3.Distance(p, rig.Host.Player.transform.position):0.0} m off"); } }
                    }
                    else { up[k] = 0f; if (Mathf.Abs(d.x) < r - 0.6f && Mathf.Abs(d.z) < r - 0.6f && Mathf.Abs(p.y - rig.Host.Player.transform.position.y) < 1f) (was[k] ? In : walk).Add(k); }
                    if (p.y < gy - 0.3f || (!rig.OnWall(k) && p.y > gy + 1.6f)) s.Bad++;
                }
                s.MaxUp = Mathf.Max(s.MaxUp, now); yield return null;
            }
            s.Up = rig.HighClimbs - u0; s.Over = rig.HighOver - o0; s.Falls = rig.HighFalls - f0; s.Gnaws = life.Gnaws - g0; s.In = In.Count; s.Walked = walk.Count; s.Broken = slab.Walls.Count(w => w && !w.Blocking) - BreakBase; foreach (var w in rig.FallWhy.Take(4)) Say($"note     let go: {w}");
            Say($"ROW | {name} | lip row {rig.settings.climbLipM:0.00} | sides open {rig.SidesOpen}, shut {rig.SidesShut} | climbers {s.Climbers} of {s.Send} | up {s.Up} | over {s.Over} | in over the wall {s.In} | in by walking {s.Walked} | fell {s.Falls} | on the wall at once {s.MaxUp}, highest {s.HighY:0.0} m | gnawed {s.Gnaws}, broken {s.Broken} | {s.Held} body-frames up: no foot {s.NoFeet}, one foot {s.OneFoot}, body far {s.FarBody} | first up {s.FirstS:0.0} s, longest {s.LongS:0.0} s | in the air or under {s.Bad}");
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Climber(k) && !In.Contains(k) && !walk.Contains(k)) { bool w = rig.WaitsTurn(k); if (w) s.Waits++; var d = Local(rig.Pos[k]); Say($"note     climber {k} is not in, {(w ? "it waits its turn (others stand at every place in its reach)" : "NOT waiting its turn")}: {d:0.0} from the middle, {rig.ClimbNote(k)}"); }
            if (s.Waits > 0) Say($"note     waits its turn: {s.Waits} of {s.Climbers} climbers");
        }
        static int BreakBase; static bool Clean(Seen s) => s.Held > 0 && s.Falls == 0 && s.NoFeet == 0 && s.OneFoot == 0 && s.FarBody == 0 && s.Bad == 0;

        // how far a floor's edge stands out from the face under it, asked with rays every 5 cm along the south side
        static void Measure(string name, int r, int lv, float outM)
        {
            var q = Quaternion.Euler(0f, slab.Yaw, 0f); float y = Mid.y + lv - 0.04f - 0.03f; var post = new List<float>(); var panel = new List<float>(); Physics.SyncTransforms();
            for (float x = -r + 0.3f; x <= r - 0.3f; x += 0.05f)
            {
                var from = Mid + q * new Vector3(x, 0f, -r - outM - 2f); float a = SwarmFace.Ray(new Vector3(from.x, y, from.z), q * Vector3.forward, 6f), b = SwarmFace.Ray(new Vector3(from.x, Mid.y + lv - 0.5f, from.z), q * Vector3.forward, 6f); if (a < 0f || b < 0f) continue;
                var c = g.PieceAt(slab, new Vector2Int(Mathf.RoundToInt(x), -r), lv - 1); (c && c.HasPole && Mathf.Abs(x - Mathf.Round(x)) < 0.24f ? post : panel).Add(b - a);
            }
            string Of(List<float> l) => l.Count == 0 ? "none" : $"{l.Min():0.0000} to {l.Max():0.0000} m ({l.Count} rays)"; Say($"MEASURED {name}: the floor's edge stands out from a panel {Of(panel)}, from a post {Of(post)}");
        }
        static void Snow(float m, int sign) { var G = rig.Host.Ground; for (int i = -9; i <= 9; i++) for (int j = -9; j <= -5; j++) { var p = Mid + new Vector3(i, 0f, j); int a = Mathf.RoundToInt((p.x - G.Origin.x) / G.Cell), b = Mathf.RoundToInt((p.z - G.Origin.y) / G.Cell); G.ChangeSnow(a, b, sign * m); } rig.ReadGround(); }

        // ---- pictures (-climbOut <folder>): the same buildings, turned as he will set them; his own camera, put where the line says ----
        static void Picture(string name, Vector3 from, Vector3 at)
        {
            Say($"picture {name}: camera {Local(from):0.0} looks at {Local(at):0.0} from the middle, on the wall {Ups()}"); if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return; const int W = 1600, H = 900; var cam = rig.Host.Camera.GetComponent<Camera>(); var p0 = cam.transform.position; var r0 = cam.transform.rotation; cam.transform.position = from; cam.transform.LookAt(at);
            var rt = RenderTexture.GetTemporary(W, H, 24); cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Path.Combine(pics, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex); cam.transform.SetPositionAndRotation(p0, r0);
        }
        static int Ups() { rig.ClimbCount(out _, out _, out int u); return u; }
        static int Who(string state, float over) { for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.ClimbNote(k).Contains(" " + state + " ") && rig.Pos[k].y > Mid.y + over) return k; return -1; }
        static IEnumerator Until(System.Func<bool> ok, float s, string what) { for (float t = 0f; t < s && !ok(); t += Time.deltaTime) yield return null; Check(ok(), $"the moment came: {what}"); }
        static IEnumerator Send(Vector3? him = null) { rig.Clear(); life.settings.gnawDps = 0f; if (him.HasValue) rig.Host.Player.Teleport(him.Value, 0f); yield return Known(); Random.InitState(100); var me = Mid; var at = me + Vector3.back * 24f; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); rig.SpawnGroup(at, me - at, 12, SwarmRig.Shape.Clump); }
        static IEnumerator Stills()
        {
            ShaderUtil.allowAsyncCompilation = false;
            var q = Quaternion.Euler(0f, 30f, 0f); Vector3 L(float x, float y, float z) => Mid + q * new Vector3(x, y, z); var S = rig.settings;
            foreach (int high in new[] { 3, 6 })
            {
                New(true); Ring(4, high); yield return Frames(3); yield return Send(); yield return Until(() => Ups() >= (high == 6 ? 2 : 3) && Who("Up", high * 0.4f) >= 0, 40f, $"{high} m: {(high == 6 ? "two" : "three")} on the wall"); Picture($"{high}m_1_from_outside", L(5f, 3f, -14f), L(0f, high * 0.45f, -4f));
                { int k = Mathf.Max(0, Who("Up", 0.8f)); var p = rig.Pos[k] + Vector3.up * 0.6f; Picture($"{high}m_2_close", p + q * new Vector3(2.2f, 0.5f, -2.2f), p); }
                yield return Until(() => Who("Down", 1f) >= 0 && rig.Pos[Who("Down", 1f)].y < Mid.y + high - 0.8f, 30f, "one coming down inside"); { int k = Mathf.Max(0, Who("Down", 1f)); Picture($"{high}m_3_from_where_he_stands", L(0f, 1.7f, 0f), rig.Pos[k]); }
            }
            foreach (int outN in new[] { 1, 2 }) foreach (float lip in new[] { 0.5f, 0.25f })
                {
                    New(true); Ring(4, 3); Put(2, -3, 0); Put(2, -3, 1); Put(2, -3, 2); Lay(Square(outN == 1 ? 4 : 5, true).Concat(Square(4, true)).Distinct(), 3); S.climbLipM = lip; yield return Frames(3); yield return Send(); string n = $"floor_{outN}_out_row_{lip * 100f:00}"; bool climb = outN == 1 && lip > 0.3f;
                    if (climb) yield return Until(() => Ups() >= 3 && Who("Up", 1f) >= 0, 40f, n + ": three on the wall"); else { yield return Frames(30 * 20); Check(Ups() == 0, n + ": nobody on the wall"); } Picture(n, L(5f, 2.4f, -12f), L(0f, 1.5f, -4f));
                }
            foreach (float lip in new[] { 0.5f, 0.25f }) foreach (bool roof in new[] { false, true })
                {
                    New(true); Ring(2, 3); Lay(Square(2, false), 3); S.climbLipM = lip; yield return Frames(3); yield return Send(roof ? Mid + Vector3.up * 3.25f : (Vector3?)null); string n = $"hut_he_is_{(roof ? "on_the_roof" : "inside")}_row_{lip * 100f:00}";
                    if (roof && lip > 0.3f) yield return Until(() => Ups() >= 2 && Who("Top", 2.8f) >= 0, 40f, n + ": two up, one of them on the roof"); else { yield return Frames(30 * 18); Check(Ups() == 0, n + ": nobody on the wall"); } Picture(n, L(6f, 4.5f, -9f), L(0f, 1.6f, 0f));
                }
            S.climbLipM = 0.5f;
        }

        static IEnumerator Run()
        {
            float w0 = Time.realtimeSinceStartup; while (!(rig = Object.FindAnyObjectByType<SwarmRig>()) || rig.Host == null || !rig.Host.Ready || !rig.Host.Player || !(g = Object.FindAnyObjectByType<GridBuild>()) || !(gun = Object.FindAnyObjectByType<LoopGun>()) || !gun.Ready) { if (Time.realtimeSinceStartup - w0 > 300f) { Check(false, "the siege scene came up"); yield break; } yield return null; }
            yield return Frames(150); life = rig.GetComponent<SwarmLife>(); var S = rig.settings; gnaw0 = life.settings.gnawDps; foreach (var o in SwarmBreaker.All.ToArray()) Object.Destroy(o.gameObject); rig.Clear();
            // flat ground near the start, 24 m clear to the south
            var G = rig.Host.Ground; float best = 1e9f; var st = rig.Host.Player.transform.position; for (int i = -4; i <= 4; i++) for (int j = -3; j <= 3; j++) { var c = st + new Vector3(i * 8f, 0f, j * 8f); float lo = 1e9f, hi = -1e9f; for (int a = -10; a <= 10; a += 2) for (int b = -28; b <= 10; b += 2) { if (!G.Contains(c.x + a, c.z + b)) { hi = 1e9f; continue; } float h = G.SurfaceHeight(c.x + a, c.z + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); } if (hi - lo < best - 0.01f) { best = hi - lo; spot = c; } } spot.y = G.SurfaceHeight(spot.x, spot.z);
            Say($"=== the siege scene, the spot {spot:0.0} (level to {best:0.00} m). FORCED: the pieces are free, his health is held, he is moved by code; the climb row {S.climbSpeedMs:0.0} m/s; in every row but 'pieces break' the gnawing does no damage"); Check(!S.climbHigh, "the switch starts OFF"); S.climbHigh = !red;

            if (pics != null) { yield return Stills(); life.settings.gnawDps = gnaw0; Down(); yield break; }
            foreach (bool turned in new[] { false, true }) foreach (int high in new[] { 3, 6 })
                {
                    New(turned); Ring(4, high); yield return Frames(3); var s = new Seen(); string n = $"{high} m wall, {(turned ? "slab turned 30 deg" : "slab square to the map")}"; yield return Watch(n, 4, high == 6 ? 50f : 40f, s); Check(s.In > 0 && s.In + s.Waits == s.Climbers && s.Waits * 5 <= s.Climbers && s.Gnaws > 0, $"{n}: the climbers get in to him ({s.In} of {s.Climbers}), waits its turn: {s.Waits} of {s.Climbers} (the Office Lead's rule: at most 1 in 5, and only while others hold every place in reach); the others gnaw"); Check(Clean(s) && s.Over == s.Up, $"{n}: two feet or more always on it, none falls");
                }
            foreach (int outN in new[] { 1, 2 }) foreach (bool turned in new[] { false, true })
                {
                    New(turned); Ring(4, 3); Put(2, -3, 0); Put(2, -3, 1); Put(2, -3, 2); Lay(Square(outN == 1 ? 4 : 5, true).Concat(Square(4, true)).Distinct(), 3); yield return Frames(3); string n = $"3 m wall, floor {(outN == 1 ? "on the wall tops (one piece out)" : "one further (two pieces out)")}, {(turned ? "turned" : "square")}"; Measure(n, 4, 3, outN - 0.5f);
                    foreach (float lip in new[] { 0.5f, 0.25f, 0.2f }) { S.climbLipM = lip; var s = new Seen(); yield return Watch(n, 4, 35f, s); if (outN == 2) Check(!red && s.Climbers > 0 && s.Up == 0, $"{n}, row {lip:0.00}: none climbs"); else if (s.Up > 0) Check(Clean(s), $"{n}, row {lip:0.00}: those that climb hold on"); } S.climbLipM = 0.5f;
                }
            foreach (bool turned in new[] { false, true })
            {
                New(turned); Ring(2, 3); Lay(Square(2, false), 3); yield return Frames(3); string n = $"a hut 5 x 5, 3 m, roofed, {(turned ? "turned" : "square")}";
                foreach (float lip in new[] { 0.5f, 0.25f, 0.2f }) { S.climbLipM = lip; var s = new Seen(); yield return Watch(n + ", he is inside", 2, 35f, s); Check(!red && s.In == 0, $"{n}, row {lip:0.00}: nobody comes in over its walls"); s = new Seen(); yield return Watch(n + ", he stands on its roof", 2, 35f, s, false, Mid + new Vector3(0f, 3.25f, 0f)); if (s.Up > 0) Check(Clean(s), $"{n}, row {lip:0.00}, he is on the roof: those that climb hold on"); if (lip == 0.5f) Check(!red && s.Up > 0, $"{n}, row {lip:0.00}: they climb to him on the roof"); rig.Host.Player.Place(Mid + Vector3.up * 0.15f, 180f); } S.climbLipM = 0.5f;
            }
            foreach (bool turned in new[] { false, true }) foreach (bool climb in new[] { false, true }) { if (climb && red) continue; S.climbHigh = climb; New(turned); Ring(4, 3, (x, z, lv) => x == 0 && z == -4 && lv < 2); yield return Frames(3); var s = new Seen(); yield return Watch($"3 m wall with a doorway 1 wide, 2 high, {(turned ? "turned" : "square")}, switch {(climb ? "on" : "off")}", 4, 35f, s); if (climb) Check(s.Up == 0 || Clean(s), "a doorway: those that climb hold on"); } S.climbHigh = !red;
            { New(true); Ring(4, 3, (x, z, lv) => x == 0 && z == -4 && lv == 1); yield return Frames(3); var s = new Seen(); yield return Watch("3 m wall with a window (its middle piece out)", 4, 40f, s); Check(!red && s.Up > 0, "a wall with a window: climbers still climb"); }
            { New(true); Ring(4, 3); Put(0, -5, 0, 2); yield return Frames(3); var s = new Seen(); yield return Watch("3 m wall with a stair against its outside", 4, 40f, s); Check(!red && s.In > 0, "a stair outside: climbers still get in"); }
            { New(true); Ring(4, 3); Snow(1.5f, 1); yield return Frames(3); Say($"FORCED: 1.5 m of snow banked against the south side: the snow stands {G.SurfaceHeight(Mid.x, Mid.z - 5.5f) - Mid.y:0.00} m over his floor"); var s = new Seen(); yield return Watch("3 m wall, 1.5 m of snow against it", 4, 40f, s); Check(!red && s.In > 0 && s.Falls == 0, "snow against the wall: climbers climb what is left of it"); Snow(1.5f, -1); }
            { New(true); Ring(4, 3); yield return Frames(3); var s = new Seen(); yield return Watch("3 m wall, pieces break", 4, 60f, s, true); Check(!red && s.Up > 0 && s.Broken > 0 && s.Bad == 0, "the wall as he will meet it: some over, some through"); }
            {   // the pieces under two of them broken
                New(true); Ring(4, 3); yield return Frames(3); life.settings.gnawDps = 0f; S.climbSpeedMs = 0.4f; rig.Clear(); yield return Known(); Random.InitState(5); var me = Mid; var at = me + Vector3.back * 24f; at.y = G.SurfaceHeight(at.x, at.z); rig.SpawnGroup(at, me - at, 12, SwarmRig.Shape.Clump); int up = 0; for (float t = 0f; t < 30f && up < 2; t += Time.deltaTime) { rig.ClimbCount(out _, out _, out up); yield return null; } yield return Frames(45);
                var on = new List<int>(); var cut = new HashSet<Vector2Int>(); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.OnWall(k) && rig.Pos[k].y > Mid.y + 0.4f) { on.Add(k); GridWall w = null; float d = 9f; foreach (var q in slab.Walls) if (q && q.Blocking && q.Level == 0) { var v = q.transform.position - rig.Pos[k]; v.y = 0f; if (v.magnitude < d) { d = v.magnitude; w = q; } } if (w) cut.Add(w.K); }
                foreach (var k in cut) { var w = g.PieceAt(slab, k, 0); if (w) w.Damage(1e9f); } yield return Frames(90); int left = 0; foreach (int k in on) if (rig.IsAlive(k)) { var p = rig.Pos[k]; if (p.y > G.SurfaceHeight(p.x, p.z) + 0.4f && !Touch(p, 0.9f)) left++; } int over = slab.Walls.Count(w => w && w.Blocking && w.Level > 0 && cut.Contains(w.K));
                Say($"note     broken: the ground pieces of {cut.Count} columns; {over} pieces above them still stand, held by their neighbours; hanging unheld by the grid's own count {g.Hanging(slab)}"); foreach (var w in rig.FallWhy.Take(4)) Say($"note     let go: {w}"); Check(on.Count > 1 && left == 0, $"the piece under them breaks while {on.Count} are up: {left} hang in the air 3 s later"); S.climbSpeedMs = 1f;
            }
            if (!red)
            {   // one that waits takes the place when it comes free. The same sendings twice: with the gnawer beside it taken away, and with nothing done (it may get a place by itself: then taking the gnawer away shows nothing)
                New(false); Ring(4, 3); yield return Frames(3); life.settings.gnawDps = 0f; var freed = new List<float>(); var left = new List<float>(); int there = 0;
                for (int seed = 100; seed < 106; seed++) foreach (bool take in new[] { true, false })
                {
                    rig.Clear(); yield return Known(); Random.InitState(seed); int who = -1, gn = -1; var me = Mid; var at = me + Vector3.back * 24f; at.y = G.SurfaceHeight(at.x, at.z); rig.SpawnGroup(at, me - at, 16, SwarmRig.Shape.Clump); var held = new float[SwarmRig.Max];
                    for (float t = 0f; t < 40f && who < 0; t += Time.deltaTime)
                    {
                        for (int k = 0; k < rig.Count && who < 0; k++)
                        {
                            bool w = rig.WaitsTurn(k); held[k] = w || (held[k] > 0f && rig.GoesToSide(k)) ? held[k] + Time.deltaTime : 0f; if (!w || held[k] < 3f) continue; float bd = 3f; gn = -1;
                            for (int o = 0; o < rig.Count; o++) { if (o == k || !rig.IsAlive(o) || rig.Climber(o) || rig.OnWall(o)) continue; var l = Local(rig.Pos[o]); if (Mathf.Max(Mathf.Abs(l.x), Mathf.Abs(l.z)) > 5.2f) continue; float d = Vector3.Distance(rig.Pos[o], rig.Pos[k]); if (d < bd) { bd = d; gn = o; } }
                            if (gn >= 0) who = k;
                        }
                        yield return null;
                    }
                    if (who < 0) { Say($"note     sending {seed}, {(take ? "gnawer taken away" : "nothing done")}: nobody waited 3 s"); continue; }
                    Vector3 at0 = Local(rig.Pos[who]), g0 = Local(rig.Pos[gn]); if (take) rig.Kill(gn); float s = 0f; while (s < 15f && !rig.OnWall(who)) { s += Time.deltaTime; yield return null; } bool on = rig.OnWall(who); var u = Local(rig.Pos[who]); u.y = g0.y; float off = Vector3.Distance(u, g0); (take ? freed : left).Add(on ? s : 99f); if (take && on && off < 1f) there++;
                    Say($"note     sending {seed}, {(take ? "gnawer taken away" : "nothing done")}: climber {who} waits at {at0:0.0}, the gnawer beside it at {g0:0.0}; {(on ? $"on the wall {s:0.0} s later, {off:0.0} m from where that gnawer stood" : "not on the wall in 15 s")}");
                }
                string T(List<float> l) => string.Join(", ", l.Select(v => v > 90f ? "over 15" : v.ToString("0.0"))); Say($"WAITING gnawer taken away: on the wall after {T(freed)} s, {there} of {freed.Count} at that gnawer's place | nothing done: after {T(left)} s");
                Check(freed.Count >= 2 && freed.All(v => v <= 6f), $"FORCED: 16 machines at a 3 m wall: one that waited 3 s is on the wall within 6 s once the gnawer beside it is taken away ({freed.Count(v => v <= 6f)} of {freed.Count})");
            }
            Say($"pieces the grid refused: {refused}"); life.settings.gnawDps = gnaw0; Down();
        }
    }
}
