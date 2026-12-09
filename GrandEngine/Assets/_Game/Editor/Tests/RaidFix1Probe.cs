using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using GrandEngine.Raider4Bench;

namespace GrandEngine.Tests
{
    // RAID-FIX-1 probe (Explicit): steps a ring 1 raider's strike frame by frame through the real brain + view + rig and writes
    // every part's per-frame turn and the body's up vector to Logs/raidfix1_probe_*.csv.
    public class RaidFix1Probe
    {
        static readonly Vector2Int T = new Vector2Int(60, -120);
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1; Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll(); Knobs.Reload(); Raider4Pieces.Clear(); }
        [TearDown] public void Down()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
            if (Engineer.I) Object.DestroyImmediate(Engineer.I.gameObject); Engineer.I = null;
            Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Raider4Pieces.Clear();
            Knobs.Reload(); FreshStatics.End();
        }

        public struct Worst { public float upMin, jump; public int frame, capped; public string part; }

        // mode 0: player stands 1.4 m in front; 1: player circles the raider at 1.4 m (90 deg/s); 2: player walks through behind it
        public static Worst Run(int mode, bool r5, string tag, int frames = 600, int stripAt = -1, string strip = null)
        {
            Knobs.Set("ring1_raider5", r5 ? 1f : 0f);
            var at = Grid.ToWorld(T);
            var en = Engineer.Make(at + new Vector3(0f, 0f, 1.4f)); Engineer.I = en; Players.Get(en.id).hurtT = 1e6f;
            Chest.Make(T + new Vector2Int(0, -30));
            var r = Ring1Enemy.Spawn(1, at)[0];
            var lu = typeof(Gleaner).GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var rig = r.view.r4.Rig; float dt = 1f / 60f;
            var parts = new List<Transform> { rig.body, rig.head }; foreach (var L in rig.legs) { parts.Add(L.u); parts.Add(L.l); }
            var prev = new Quaternion[parts.Count];
            foreach (var L in rig.legs) Debug.Log($"RAIDFIX1 geo {tag} {L.tag} hip {L.hip:F2} knee0 {L.knee0:F2} tip0 {L.tip0:F2} L1 {L.L1:F2} L2 {L.L2:F2}");
            var accF = typeof(Sim).GetField("acc", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Camera cam = null; RenderTexture rt = null; Texture2D sheet = null; GameObject lightGo = null, ground = null; int shot = 0; const int SW = 480, SH = 360;
            if (strip != null)
            {
                lightGo = new GameObject("probe light"); var li = lightGo.AddComponent<Light>(); li.type = LightType.Directional; li.intensity = 1.3f; lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.position = at; ground.transform.localScale = Vector3.one * 3f;
                cam = new GameObject("probe cam").AddComponent<Camera>(); cam.fieldOfView = 40f; cam.backgroundColor = new Color(0.55f, 0.57f, 0.6f); cam.clearFlags = CameraClearFlags.SolidColor;
                rt = new RenderTexture(SW, SH, 24); cam.targetTexture = rt; sheet = new Texture2D(SW * 8, SH, TextureFormat.RGB24, false);
            }
            var sb = new StringBuilder("f,stab,stabT,yaw,upY,fwdY,worst,part,deg\n");
            var w = new Worst { upMin = 1f };
            for (int f = 0; f < frames; f++)
            {
                float t = f * dt;
                if (mode == 3 && f == 0) en.transform.position = at + new Vector3(4f, 0f, 22f); // the gallop in, then the strike
                if (mode == 1) { float a = t * 90f * Mathf.Deg2Rad; en.transform.position = r.pos + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 1.4f; }
                if (mode == 2) en.transform.position = at + new Vector3(Mathf.Lerp(-3f, 3f, Mathf.PingPong(t * 0.5f, 1f)), 0f, Mathf.Lerp(1.4f, -1.4f, Mathf.PingPong(t * 0.25f, 1f)));
                if (f % 3 == 0) { Raider.StepAll(dt * 3f); Cmds.ApplyAll(); Players.Tick(dt * 3f); } // the game: a 20 Hz sim, a 60 fps view between steps
                accF.SetValue(null, (f % 3) * dt);
                lu.Invoke(r.view, null); r.view.r4.Tick(dt);
                if (strip != null && f >= stripAt - 4 && f < stripAt + 4 && shot < 8)
                {
                    var c = rig.body.position; var side = Quaternion.Euler(0f, rig.Yaw - 90f, 0f) * Vector3.forward;
                    cam.transform.position = c + side * 5f + Vector3.up * 0.6f; cam.transform.LookAt(c + Vector3.down * 0.2f);
                    cam.Render(); RenderTexture.active = rt; var tx = new Texture2D(SW, SH, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, SW, SH), 0, 0); tx.Apply(); RenderTexture.active = null;
                    sheet.SetPixels(shot * SW, 0, SW, SH, tx.GetPixels()); Object.DestroyImmediate(tx); shot++;
                }
                float worst = 0f; string wp = "";
                for (int i = 0; i < parts.Count; i++)
                {
                    var q = parts[i].rotation;
                    if (f > 0) { float d = Quaternion.Angle(prev[i], q); if (d > worst) { worst = d; wp = parts[i].name; } }
                    prev[i] = q;
                }
                float upY = Vector3.Dot(rig.body.rotation * Quaternion.Inverse(BodyRest(rig)) * Vector3.up, Vector3.up);
                if (f > 2 && upY < w.upMin) w.upMin = upY;
                if (f > 2 && worst > Knobs.Get("raider4_leg_max_dps", 1800f) / 60f - 0.5f) w.capped++;
                if (f > 2 && worst > w.jump) { w.jump = worst; w.frame = f; w.part = wp; }
                if (f > 2 && worst > 40f && strip == null && tag == "r5_walk") { var bq = (Quaternion)F(rig, "bodyQ"); var ba = (Vector3)F(rig, "bodyAt"); var sbx = new StringBuilder();
                    foreach (var L in rig.legs) { var tl = Quaternion.Inverse(bq) * (L.pos - ba) - L.hip; sbx.Append($" {L.tag}:({tl.x:F2},{tl.y:F2},{tl.z:F2}) d{tl.magnitude:F2}"); }
                    Debug.Log($"RAIDFIX1 jump {tag} f{f} {wp} {worst:F0} stab {rig.Stabbing}{sbx}"); }
                sb.Append($"{f},{(rig.Stabbing ? 1 : 0)},{rig.StabT:F3},{rig.Yaw:F1},{r.rot.eulerAngles.y:F1}/{r.prevRot.eulerAngles.y:F1}/{r.view.transform.eulerAngles.y:F1}/{rig.transform.eulerAngles.y:F1}/{(r.pos - r.prevPos).magnitude:F3},{upY:F3},{(rig.body.rotation * Quaternion.Inverse(BodyRest(rig)) * Vector3.forward).y:F3},{worst:F1},{wp},\n");
            }
            System.IO.File.WriteAllText($"Logs/raidfix1_probe_{tag}.csv", sb.ToString());
            if (strip != null) { sheet.Apply(); System.IO.File.WriteAllBytes(strip, sheet.EncodeToPNG()); Object.DestroyImmediate(sheet); Object.DestroyImmediate(cam.gameObject); rt.Release(); Object.DestroyImmediate(lightGo); Object.DestroyImmediate(ground); }
            Debug.Log($"RAIDFIX1 probe {tag}: upMin {w.upMin:F3} worst jump {w.jump:F1} deg at frame {w.frame} ({w.part})");
            return w;
        }
        static object F(Raider4Rig rig, string n) => typeof(Raider4Rig).GetField(n, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(rig);
        static Quaternion BodyRest(Raider4Rig rig) => (Quaternion)typeof(Raider4Rig).GetField("bodyRest", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(rig);

        // the strips: 8 frames (60 fps) round the worst jump of the walk-by run, the same frames before and after the fix
        static string Rep(string n) => System.IO.Path.GetFullPath("../reports/playtest/" + n);
        static readonly string[] Fix = { "raider4_vel_rate", "raider4_stab_settle_rate", "raider4_ik_pole", "raider4_stab_follow", "raider4_leg_max_dps", "ring1_enemy_face_dps", "ring1_enemy_reach_hyst_m", "ring1_enemy_rig_real_speed" };
        static void Old() { foreach (var k in Fix) Knobs.Set(k, 0f); }
        // the worst frame of the OLD rig's walk-by, then the same 8 frames with the old rig (before) and the fix (after)
        void Strip(bool r5)
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; string m = r5 ? "r5" : "r4";
            Old(); var w = Run(2, r5, m + "_old"); Up2();
            Old(); Run(2, r5, m + "_b", w.frame + 5, w.frame, Rep($"2026-12-09_raidfix1_attack_{m}_before.png")); Up2();
            Run(2, r5, m + "_a", w.frame + 5, w.frame, Rep($"2026-12-09_raidfix1_attack_{m}_after.png"));
            Debug.Log($"RAIDFIX1 strip {m}: frames {w.frame - 4}..{w.frame + 3}, old worst {w.jump:F0} deg ({w.part})");
        }
        [Test, Explicit] public void Strip_R4() => Strip(false);
        [Test, Explicit] public void Strip_R5() => Strip(true);
        void Up2() { Down(); Up(); }

        // part 3: a 4-raider raid on one chest from above, 8 frames 0.75 s apart (spacing on = the env RF1_SPACING, default 1)
        [Test, Explicit] public void Strip_Raid()
        {
            UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
            int on = int.Parse(System.Environment.GetEnvironmentVariable("RF1_SPACING") ?? "1"); Knobs.Set("ring1_enemy_spacing", on);
            var ch = Chest.Make(T); var c = ch.Centre; var dir = new Vector3(0.3f, 0f, 1f).normalized;
            var rs = Ring1Enemy.Spawn(4, c + dir * 30f, 4f, Vector3.Cross(Vector3.up, dir));
            var lu = typeof(Gleaner).GetMethod("LateUpdate", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var lightGo = new GameObject("probe light"); var li = lightGo.AddComponent<Light>(); li.type = LightType.Directional; li.intensity = 1.3f; lightGo.transform.rotation = Quaternion.Euler(60f, -30f, 0f);
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.position = c + dir * 15f; ground.transform.localScale = Vector3.one * 6f;
            var cam = new GameObject("probe cam").AddComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 19f; cam.backgroundColor = new Color(0.55f, 0.57f, 0.6f); cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = c + dir * 15f + Vector3.up * 60f; cam.transform.rotation = Quaternion.LookRotation(Vector3.down, dir);
            const int SW = 480, SH = 720; var rt = new RenderTexture(SW, SH, 24); cam.targetTexture = rt; cam.aspect = SW / (float)SH;
            var sheet = new Texture2D(SW * 8, SH, TextureFormat.RGB24, false); int shot = 0; float dt = 1f / 60f;
            for (int f = 0; f < 60 * 6 && shot < 8; f++)
            {
                if (f % 3 == 0) { Raider.StepAll(dt * 3f); Cmds.ApplyAll(); Players.Tick(dt * 3f); }
                foreach (var r in rs) if (!r.dead && r.view) { lu.Invoke(r.view, null); r.view.r4?.Tick(dt); }
                if (f % 45 == 0)
                {
                    cam.Render(); RenderTexture.active = rt; var tx = new Texture2D(SW, SH, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, SW, SH), 0, 0); tx.Apply(); RenderTexture.active = null;
                    sheet.SetPixels(shot * SW, 0, SW, SH, tx.GetPixels()); Object.DestroyImmediate(tx); shot++;
                }
            }
            sheet.Apply(); System.IO.File.WriteAllBytes(Rep($"2026-12-09_raidfix1_raid_top_{(on == 1 ? "spacing_on" : "old")}.png"), sheet.EncodeToPNG());
            Object.DestroyImmediate(sheet); Object.DestroyImmediate(cam.gameObject); rt.Release(); Object.DestroyImmediate(lightGo); Object.DestroyImmediate(ground);
        }
        [Test, Explicit] public void Probe_R4_Still() => Run(0, false, "r4_still");
        [Test, Explicit] public void Probe_R4_Circle() => Run(1, false, "r4_circle");
        [Test, Explicit] public void Probe_R4_Walk() => Run(2, false, "r4_walk");
        [Test, Explicit] public void Probe_R5_Still() => Run(0, true, "r5_still");
        [Test, Explicit] public void Probe_R5_Circle() => Run(1, true, "r5_circle");
        [Test, Explicit] public void Probe_R5_Walk() => Run(2, true, "r5_walk");
        [Test, Explicit] public void Probe_R4_Gallop() => Run(3, false, "r4_gallop");
        [Test, Explicit] public void Probe_R5_Gallop() => Run(3, true, "r5_gallop");
    }
}
