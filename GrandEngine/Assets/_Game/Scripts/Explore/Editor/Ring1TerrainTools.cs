using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.Explore
{
    // TERR-1 (Coder 3): makes the terrain scene, and checks it in Play in batch (no -quit: it exits itself):
    //   -executeMethod GrandEngine.Explore.Ring1TerrainTools.MakeScene      (writes Scenes/Ring1_Terrain.unity)
    //   -executeMethod GrandEngine.Explore.Ring1TerrainTools.Run            (Play: checks, a test shot, three stills)
    // Every line it logs starts with TERR1.
    [InitializeOnLoad]
    public static class Ring1TerrainTools
    {
        public const string ScenePath = "Assets/_Game/Scenes/Ring1_Terrain.unity";
        const string Flag = "terr1_run", Stem = "../reports/playtest/2026-12-10_terr1_";
        static int frames, phase, errors, shot; static string firstError = ""; static double t0;

        public static void MakeScene()
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("Ring1Terrain").AddComponent<Ring1Terrain>();
            EditorSceneManager.SaveScene(s, ScenePath); Debug.Log("TERR1 scene written: " + ScenePath);
        }

        static Ring1TerrainTools()
        {
            if (!SessionState.GetBool(Flag, false)) return;
            Application.logMessageReceived += (msg, stack, type) => { if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) { errors++; if (firstError == "") firstError = msg + " | " + stack.Split('\n')[0]; } };
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
        }
        public static void Run()
        {
            EditorSceneManager.OpenScene(ScenePath);
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => { Debug.Log("TERR1 asking for Play"); EditorApplication.isPlaying = true; };
        }
        static void Done(int code) { SessionState.SetBool(Flag, false); Debug.Log("TERR1 errors logged in Play: " + errors + (errors > 0 ? " (first: " + firstError + ")" : "")); Debug.Log("TERR1 done"); EditorApplication.Exit(code); }

        static Vector3 walk0; static float gapMax, walkT; static int airFrames;
        static Vector3 slopeAt, ridgeAt; static float slopeYaw, ridgeYaw; static Raider upTarget;
        static void Put(Vector3 p, float yaw, float pitch)
        {
            var t = Ring1Terrain.I; p.y = t.Bench.W.Sample(p.x, p.z) + 0.1f; t.Bench.GuestPut(p);
            Engineer.I.transform.rotation = Quaternion.Euler(0f, yaw, 0f); Fight.Yaw = yaw; Fight.Pitch = pitch;
        }
        static void Shoot(string name)
        {
            const int W = 1280, H = 720; var cam = IsoCamera.I.GetComponent<Camera>();
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG()); Object.Destroy(tex);
            var e = Engineer.I.transform.position; var w = Ring1Terrain.I.Bench.W;
            Debug.Log($"TERR1 still {name}: player {e:0.0}, ground there {w.Sample(e.x, e.z):0.00}, slope {Mathf.Atan(w.Slope(e.x, e.z)) * Mathf.Rad2Deg:0} deg, cam {cam.transform.position:0.0} (ground under cam {w.Sample(cam.transform.position.x, cam.transform.position.z):0.0}), fog {RenderSettings.fogStartDistance:0}..{RenderSettings.fogEndDistance:0}");
        }

        static void Step()
        {
            if (!EditorApplication.isPlaying) { if (EditorApplication.timeSinceStartup - t0 > 150) { Debug.Log("TERR1 FAILED: Play did not start"); Done(1); } return; }
            frames++;
            try
            {
                var t = Ring1Terrain.I;
                if (phase == 0 && frames > 90)
                {
                    if (!t || !t.Ready || !Engineer.I || !IsoCamera.I) { Debug.Log($"TERR1 FAILED: not ready (scene {(bool)t}, ready {(t ? t.Ready : false)}, player {(bool)Engineer.I}, camera {(bool)IsoCamera.I})"); Done(1); return; }
                    var e = Engineer.I.transform.position; var w = t.Bench.W; var cc = Engineer.I.GetComponent<CharacterController>();
                    Debug.Log($"TERR1 in Play: ground knob on {Ground.On}, world {w.Size:0} m seed {w.Seed}, terrain collider {(t.Bench.Ter && t.Bench.Ter.GetComponent<TerrainCollider>() ? "yes" : "NO")}, player at {e:0.00}, ground under it {Ground.Y(e):0.00}, grounded {cc.isGrounded}, third person {IsoCamera.Third}");
                    foreach (var r in t.Targets) Debug.Log($"TERR1 raider: pos {r.pos:0.0}, view y {(r.view ? r.view.transform.position.y.ToString("0.00") : "no view")}, ground there {Ground.Y(r.pos):0.00}, hp {r.hp:0}");
                    // a test shot: from the player's chest straight at the first raider's body
                    if (t.Targets.Count > 0 && t.Targets[0].view)
                    {
                        var r = t.Targets[0]; var from = e + Vector3.up * 1.4f; var to = r.view.transform.position + Vector3.up * 0.8f; float hp0 = r.hp; int k0 = Fight.Kills;
                        var hitR = Ring1Enemy.RayHit(from, (to - from).normalized, 60f, out float rd);
                        bool terr = Physics.Raycast(from, (to - from).normalized, out var th, (to - from).magnitude - 1.5f, ~0, QueryTriggerInteraction.Ignore);
                        for (int i = 0; i < 12 && !r.dead; i++) Ring1Terrain.TestShot(from, (to - from).normalized);
                        Debug.Log($"TERR1 test shot at raider 0 from {(to - from).magnitude:0.0} m: hit box found {(hitR ? "yes at " + rd.ToString("0.0") + " m" : "NO")}, something in the way {(terr ? th.collider.name : "nothing")}, hp {hp0:0} -> {r.hp:0}, dead {r.dead}, kills {k0} -> {Fight.Kills}");
                        // and a shot into the hillside must stop at the terrain
                        bool gh = Fight.ShotRay(from, (Vector3.forward + Vector3.down * 0.5f).normalized, 80f, out var gHit);
                        Debug.Log($"TERR1 shot into the ground: {(gh ? "stops at " + gHit.collider.name + " after " + gHit.distance.ToString("0.0") + " m, ground there " + Ground.Y(gHit.point).ToString("0.00") + " vs hit y " + gHit.point.y.ToString("0.00") : "goes through (NO collider hit)")}");
                    }
                    // find the stills' spots: the steepest walkable ground within 120 m, and the top of the big hill
                    var st = e; float best = 0f; slopeAt = e;
                    for (float dx = -120f; dx <= 120f; dx += 6f) for (float dz = -120f; dz <= 120f; dz += 6f)
                    {
                        float x = st.x + dx, z = st.z + dz; if (x < 5f || z < 5f || x > w.Size - 5f || z > w.Size - 5f || !w.Free(x, z, 2f)) continue;
                        float sl = Mathf.Atan(w.Slope(x, z)) * Mathf.Rad2Deg; if (sl > best && sl < 28f) { best = sl; slopeAt = new Vector3(x, 0f, z); }
                    }
                    var g = new Vector2(w.Sample(slopeAt.x + 1f, slopeAt.z) - w.Sample(slopeAt.x - 1f, slopeAt.z), w.Sample(slopeAt.x, slopeAt.z + 1f) - w.Sample(slopeAt.x, slopeAt.z - 1f));
                    slopeYaw = Mathf.Atan2(g.x, g.y) * Mathf.Rad2Deg; // facing uphill
                    ridgeAt = new Vector3(w.HillTop.x, 0f, w.HillTop.y);
                    var col = t.Bench.Col; ridgeYaw = col != null ? Mathf.Atan2(col.Pos.x - ridgeAt.x, col.Pos.z - ridgeAt.z) * Mathf.Rad2Deg : 0f;
                    Debug.Log($"TERR1 spots: slope {best:0} deg at {slopeAt:0}, hill top {ridgeAt:0}, colossus {(col != null ? "at " + col.Pos.ToString("0") : "none")}");
                    // walk 2 s straight up the slope with the real move code
                    Put(slopeAt - Quaternion.Euler(0f, slopeYaw, 0f) * Vector3.forward * 8f, slopeYaw, 10f); walk0 = Engineer.I.transform.position; In.FakeMove = Vector2.up; gapMax = 0f; airFrames = 0; walkT = 0f;
                    phase = 5; frames = 0;
                }
                else if (phase == 5)
                {
                    var e = Engineer.I.transform.position; var cc = Engineer.I.GetComponent<CharacterController>(); walkT += Time.deltaTime;
                    if (frames > 5) { gapMax = Mathf.Max(gapMax, Mathf.Abs(e.y - Ground.Y(e))); if (!cc.isGrounded) airFrames++; }
                    if (walkT < 2f) return;
                    In.FakeMove = null; var d = e - walk0; d.y = 0f;
                    Debug.Log($"TERR1 walk up the slope: {d.magnitude:0.0} m in {walkT:0.00} s ({d.magnitude / walkT:0.0} m/s; walk speed knob {Knobs.Get("ring1_walk_speed", 4.5f):0.0}, slope mult there {Ground.Speed(e, d.normalized):0.00}), rose {e.y - walk0.y:0.00} m (ground rose {Ground.Y(e) - Ground.Y(walk0):0.00}), largest feet-to-ground gap {gapMax:0.00} m, frames not grounded {airFrames} of {frames - 5}");
                    Put(slopeAt, slopeYaw + 90f, 10f); phase = 1; frames = 0; shot = 0;
                }
                else if (phase == 1 && frames > 40)
                {
                    if (shot == 0)
                    {
                        Shoot("1_on_a_slope");
                        var e = Engineer.I.transform.position; var cc = Engineer.I.GetComponent<CharacterController>();
                        Debug.Log($"TERR1 standing on the slope: feet {e.y:0.00} vs ground {Ground.Y(e):0.00}, grounded {cc.isGrounded}");
                        // a raider 12 m up the hill, the player aiming up at it
                        var up = Quaternion.Euler(0f, slopeYaw, 0f) * Vector3.forward; var rp = slopeAt + up * 9f;
                        upTarget = Ring1Enemy.Spawn(1, rp)[0]; upTarget.rot = upTarget.prevRot = upTarget.rootRot = Quaternion.Euler(0f, slopeYaw + 180f, 0f);
                        float rise = Ground.Y(rp) - Ground.Y(slopeAt); Put(slopeAt, slopeYaw, -Mathf.Atan2(rise, 9f) * Mathf.Rad2Deg + 4f);
                    }
                    else if (shot == 1)
                    {
                        Shoot("2_aiming_up_a_hill_at_a_raider");
                        var from = Engineer.I.transform.position + Vector3.up * 1.4f; var to = upTarget.view.transform.position + Vector3.up * 0.8f; float hp0 = upTarget.hp;
                        bool blk = Fight.ShotRay(from, (to - from).normalized, (to - from).magnitude, out var bh); int n = 0;
                        { var dd = (to - from).normalized; var rt = Vector3.Cross(Vector3.up, dd).normalized; var upv = Vector3.Cross(dd, rt); var sb = new System.Text.StringBuilder();
                          for (int i = 0; i < 8; i++) { float an = i * Mathf.PI / 4f, tn = Mathf.Tan(3.5f * Mathf.Deg2Rad); var d2 = (dd + rt * Mathf.Cos(an) * tn + upv * Mathf.Sin(an) * tn).normalized;
                            bool w2 = Fight.ShotRay(from, d2, 60f, out var h2); var g2 = Ring1Enemy.RayHit(from, d2, w2 ? h2.distance : 60f, out float r2);
                            sb.Append($" [{i * 45} deg: ray {(w2 ? h2.collider.name + " " + h2.distance.ToString("0.0") : "nothing")}, box {(g2 ? r2.ToString("0.0") : "no")}]"); }
                          Debug.Log("TERR1 ring of rays 3.5 deg off the aim (0 = right, 90 = up):" + sb); }
                        int hits = 0; float hpA = upTarget.hp; for (; n < 20; n++) { upTarget.hp = 100f; float h0 = upTarget.hp; bool ok = Ring1Terrain.TestShot(from, (to - from).normalized); if (upTarget.hp < h0) hits++; } upTarget.hp = hpA - 1f; Debug.Log($"TERR1 uphill accuracy: {hits} of 20 rounds from the hip did damage at {(to - from).magnitude:0.0} m (spread now {Fight.SpreadDeg:0.0} deg)");
                        Debug.Log($"TERR1 uphill shot: {n} round(s) to land one, line of fire {(blk ? "meets " + bh.collider.name + " at " + bh.distance.ToString("0.0") + " m of " + (to - from).magnitude.ToString("0.0") : "clear")}, raider view y {upTarget.view.transform.position.y:0.00}, ground there {Ground.Y(upTarget.pos):0.00}, {to.y - from.y:0.0} m above the gun, hp {hp0:0} -> {upTarget.hp:0}");
                        Put(ridgeAt, ridgeYaw, 4f);
                    }
                    else if (shot == 2)
                    {
                        Shoot("3_hill_top_colossus_behind");
                        // close on a raider standing on sloped ground: are its feet on it
                        var up = Quaternion.Euler(0f, slopeYaw, 0f) * Vector3.forward; Put(slopeAt + up * 4f + Quaternion.Euler(0f, slopeYaw + 90f, 0f) * Vector3.forward * 1.5f, slopeYaw, 6f);
                    }
                    else
                    {
                        Shoot("4_raider_close_feet");
                        float lo = float.MaxValue; foreach (var rn in upTarget.view.GetComponentsInChildren<Renderer>()) if (rn.enabled && !(rn is ParticleSystemRenderer) && !(rn is TrailRenderer) && !(rn is LineRenderer)) lo = Mathf.Min(lo, rn.bounds.min.y);
                        Debug.Log($"TERR1 raider on the slope: lowest point of the model {lo:0.00}, ground under it {Ground.Y(upTarget.pos):0.00} (gap {lo - Ground.Y(upTarget.pos):0.00} m)");
                        Done(errors > 0 ? 2 : 0); return;
                    }
                    if (false) { Done(errors > 0 ? 2 : 0); return; }
                    shot++; frames = 0;
                }
                if (EditorApplication.timeSinceStartup - t0 > 400) { Debug.Log("TERR1 FAILED: timeout in phase " + phase); Done(1); }
            }
            catch (System.Exception ex) { Debug.Log("TERR1 FAILED: " + ex); Done(1); }
        }
    }
}
