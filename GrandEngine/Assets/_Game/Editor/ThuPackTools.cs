using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // THU-PACK: the real game in batch on a PLAIN start with the heavy ON, through a full cycle to the third raid on home (clock x8).
    // The tool stands in for the player: it keeps the fire fed and kills the normal raiders 30 m out; it never touches the heavy.
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.ThuPackTools.Run   (no -quit)
    public static class ThuPackTools
    {
        const string Out = "../reports/playtest/2026-12-09_thupack_";
        static int step, frames, raids, killed; static double t0, since; static float nextLog; static Raider hv; static bool atFire, stood;
        static bool Waited(double s) => frames >= 20 && EditorApplication.timeSinceStartup - since >= s;

        public static void Run()
        {
            step = 0; frames = 0; raids = 0; killed = 0; hv = null; atFire = stood = said = false; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity"); IsoCamera.Mode = ViewMode.Third; Ring1.PlainForTest = 1;
            Ring1Save.PathForTest = Path.Combine(Path.GetFullPath("Temp"), "thupack_tool_save.json"); if (File.Exists(Ring1Save.PathForTest)) File.Delete(Ring1Save.PathForTest);
            EditorApplication.update += Tick; EditorApplication.EnterPlaymode();
        }
        static void OnCame(Ring1Visits.Site s)
        {
            raids++; int h = 0, n = 0; foreach (var r in Raider.All) { if (r.dead) continue; if (r.heavy) { h++; hv = r; } else n++; }
            Debug.Log($"PACK RAID {raids} at play {Ring1Visits.PlayT:0} s: home raid {Ring1Heavy.HomeVisits}, raiders {n}, heavies {h}, site {(s.at - Ring1.HomeHeatPos).magnitude:0.0} m from the fire");
        }
        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 555) { Debug.Log($"PACK TOOL timed out at step {step}, play {Ring1Visits.PlayT:0} s, raids {raids}"); Done(3); return; }
            if (!EditorApplication.isPlaying || !IsoCamera.I || !Engineer.I) return;
            if (frames++ == 0) since = EditorApplication.timeSinceStartup;
            var fire = Ring1.HomeHeatPos; fire.y = 0f; var home = HomeHeat.I;
            if (step == 0 && Waited(3))
            {
                Knobs.Set("ring1_heavy_on", 1); Ring1Visits.Came += OnCame;
                Debug.Log($"PACK TOOL: plain {Ring1.Plain}, heavy on {Ring1Heavy.On}, heavy hp {Ring1Heavy.Hp}, fire lit {home != null && home.Lit}, first raid at {Ring1Visits.FirstS} s, then every {Ring1Visits.IntervalS(10f)} s");
                Stand(fire + new Vector3(0f, 0f, -45f), 0f, 8f); var p = Engineer.I.transform.position; // the scale picture: south of the base looking north (their lit side), the clock stopped
                var a = Ring1Heavy.Spawn(p + new Vector3(2.5f, 0f, 7f)); a.rot = Quaternion.Euler(0f, -90f, 0f);
                var w = Ring1Enemy.Spawn(1, p + new Vector3(-3f, 0f, 6f))[0]; w.rot = Quaternion.Euler(0f, -90f, 0f); Next();
            }
            else if (step == 1 && frames >= 3) { Time.timeScale = 0f; Next(); }
            else if (step == 2 && Waited(2))
            {
                Shot("grey_beside_a_raider");
                var pp = Engineer.I.transform.position; // THU-PACK-b: why is the body red in this picture? every light near it, and the body's own colours
                foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled && l.gameObject.activeInHierarchy && (l.type == LightType.Directional || (l.transform.position - pp).magnitude < l.range + 2f))
                    Debug.Log($"PACK RED light '{l.name}' under '{(l.transform.parent ? l.transform.parent.name : "-")}' {l.type} colour {l.color} x {l.intensity:0.00} range {l.range:0.0} at {(l.transform.position - pp).magnitude:0.0} m");
                foreach (var r in Engineer.I.GetComponentsInChildren<Renderer>()) { var m = r.sharedMaterial; if (!m) continue; var mb = new MaterialPropertyBlock(); r.GetPropertyBlock(mb);
                    Debug.Log($"PACK RED body '{r.name}' mat '{m.name}' shader '{m.shader.name}' base {(m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString() : "-")} emis {(m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor").ToString() : "-")} block empty {mb.isEmpty}"); }
                Debug.Log($"PACK RED player hp {Engineer.I.hp} warm {Players.Get(0).warm:0.0} hurtT {Players.Get(0).hurtT:0.0} wokeT {Players.Get(0).wokeT:0.0} sim {Sim.Time:0.0}");
                foreach (var r in Raider.All.ToArray()) for (int i = 0; i < 4 && !r.dead; i++) Sides.Hit(r, 999f, Vector3.forward, null); // the two models go
                if (redOnly) { Body("clock stopped"); Time.timeScale = 1f; step = 20; frames = 0; return; }
                Stand(Ring1.WakePos, 270f, 10f); Time.timeScale = 8f; Next();
            }
            else if (step == 3)
            {
                if (home != null && home.Alive && home.FuelS < 60f) home.SetFuelS(90f);                 // the player's coal, stood in for
                foreach (var r in Raider.All.ToArray())                                                                  // the player's gun, stood in for
                    if (!r.heavy && !r.dead && (r.pos - fire).magnitude < 30f) { for (int i = 0; i < 4 && !r.dead; i++) Sides.Hit(r, 999f, Vector3.forward, null); killed++; }
                if (hv == null) return;
                float d = (hv.pos - fire).magnitude; var dir = (hv.home - fire).normalized; var side = new Vector3(-dir.z, 0f, dir.x);
                if (!stood && d < 40f) { stood = true; var at = fire - dir * 4f + side * 4f; var look = fire + dir * 2f - at; Stand(at, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg, 8f); }
                if (Ring1Visits.PlayT >= nextLog) { nextLog = Ring1Visits.PlayT + 10f; Debug.Log($"PACK WALK play {Ring1Visits.PlayT:0} s: heavy {d:0.0} m from the fire, hp {hv.hp}, fire {(home != null && home.Alive ? "standing, hp " + home.hp : "broken")}, leaving {hv.r1Leaving}, player hp {Engineer.I.hp}"); }
                if (!atFire && d < 6f) { atFire = true; Shot("at_the_plain_fire"); }
                if (hv.dead || !Raider.All.Contains(hv))
                {
                    Shot("after");
                    Debug.Log($"PACK END play {Ring1Visits.PlayT:0} s: raids {raids}, normal raiders killed by the tool {killed}, heavy gone back into the fog {hv.r1Leaving}, fire {(home != null && home.Alive ? "standing" : "broken")}, warm at the fire {Heat.WarmAt(fire + Vector3.right * 2f)}, player hp {Engineer.I.hp}");
                    tBroke = Ring1Visits.PlayT; Stand(fire + new Vector3(0f, 0f, -9f), 0f, 8f); Next(); // THU-PACK-b: the death loop. Out of the bunk's spot, in the cold
                    Debug.Log($"PACK LOOP play {tBroke:0} s: the player stands in the cold 9 m from the broken fire, warmth {Players.Get(0).warm:0.0} s, hp {Engineer.I.hp}, carrying {Engineer.I.carry.Count}");
                }
            }
            else if (step == 20 && Waited(4)) { Body("clock running"); Shot("red_check_clock_running"); redOnly = false; Done(0); }
            else if (step == 4)
            {
                var ps = Players.Get(0);
                if (ps.Dead) { tDied = Ring1Visits.PlayT; Debug.Log($"PACK LOOP play {tDied:0} s: died of cold {tDied - tBroke:0} s after the heavy left (fire still {(home != null && home.Alive ? "standing" : "broken")})"); Next(); }
            }
            else if (step == 5)
            {
                var ps = Players.Get(0); if (ps.Dead || frames < 5) return;
                var en = Engineer.I; tWoke = Ring1Visits.PlayT;
                Debug.Log($"PACK LOOP play {tWoke:0} s: woke {tWoke - tDied:0} s after dying, {(en.transform.position - Ring1.WakePos).magnitude:0.0} m from the wake point, hp {en.hp}, warmth {ps.warm:0.0} s, coal in hand {en.CountOf(OreType.Coal)}, carrying {en.carry.Count}; fire {(home != null && home.Alive ? "STANDING" : "missing")}, lit {home != null && home.Lit}, fuel {(home != null ? home.FuelS : -1f):0} s, ruin there {Ruin.At(HomeHeat.Tile) != null}");
                Shot("woke_fire_back"); Stand(fire + new Vector3(0f, 0f, 1.8f), 180f, 14f); Next(); // walk the 3 m to the fire: coal goes in by standing there
            }
            else if (step == 6)
            {
                var en = Engineer.I; if (home == null) { Debug.Log("PACK LOOP: no fire to feed"); Done(4); return; }
                if (en.CountOf(OreType.Coal) > 0 && Ring1Visits.PlayT - tWoke < 30f) return;
                Debug.Log($"PACK LOOP play {Ring1Visits.PlayT:0} s: coal in the fire {home.Coal}, in hand {en.CountOf(OreType.Coal)}, lit {home.Lit} (it stays out until E is held)");
                Cmds.Send(new Cmd { kind = CmdKind.Relight, id = home.id }); tLit = Ring1Visits.PlayT; Next(); // holding E for ring1_relight_s, stood in for
            }
            else if (step == 7)
            {
                var ps = Players.Get(0); float t = Ring1Visits.PlayT;
                if (t - tLit < 1f) return;
                if (!said) { said = true; Debug.Log($"PACK LOOP play {t:0} s: fire lit {home != null && home.Lit}, fuel {(home != null ? home.FuelS : 0f):0} s, warm at the fire {Heat.WarmAt(fire + Vector3.right * 2f)}, warmth {ps.warm:0.0} of {WarmthMeter.Max(0):0} s"); Shot("fire_relit"); }
                if (ps.warm >= WarmthMeter.Max(0) - 0.5f || t - tLit > 40f)
                {
                    Debug.Log($"PACK LOOP END play {t:0} s: warmth {ps.warm:0.0} s after {t - tLit:0} s by the fire, fuel left {(home != null ? home.FuelS : 0f):0} s, hp {Engineer.I.hp}. Whole loop from the heavy leaving: {t - tBroke:0} s");
                    Done(0);
                }
            }
        }
        static float tBroke, tDied, tWoke, tLit; static bool said;
        // the red-body check alone: the same staged picture, then the same view with the clock running (exits after about a minute)
        public static void Red() { redOnly = true; Run(); }
        static bool redOnly; static int redStep;
        static void Body(string when)
        {
            foreach (var r in Engineer.I.GetComponentsInChildren<Renderer>(true)) { var m = r.sharedMaterial; if (!m) continue;
                Debug.Log($"PACK RED2 {when}: '{r.name}' on {r.enabled && r.gameObject.activeInHierarchy} mat '{m.name}' base {(m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString() : "-")} tex {(m.mainTexture ? m.mainTexture.name + " " + m.mainTexture.width : "none")} keywords {string.Join(",", m.shaderKeywords)}"); }
            var cam = IsoCamera.I.GetComponent<Camera>(); Debug.Log($"PACK RED2 {when}: timeScale {Time.timeScale}, camera to player {(cam.transform.position - Engineer.I.transform.position).magnitude:0.0} m, Feel red {(Object.FindFirstObjectByType<Feel.Feel>() ? Object.FindFirstObjectByType<Feel.Feel>().Red : -1f):0.00}");
        }
        static void Next() { step++; frames = 0; }
        static void Stand(Vector3 at, float yaw, float pitch)
        {
            var en = Engineer.I; var cc = en.GetComponent<CharacterController>(); bool was = cc && cc.enabled; if (cc) cc.enabled = false;
            en.transform.position = at; en.transform.rotation = Quaternion.Euler(0f, yaw, 0f); if (cc) cc.enabled = was; Fight.Yaw = yaw; Fight.Pitch = pitch;
        }
        static void Shot(string view)
        {
            var cam = IsoCamera.I.GetComponent<Camera>(); const int W = 1280, H = 720;
            var rt = new RenderTexture(W, H, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render();
            RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = was;
            File.WriteAllBytes(Out + view + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); rt.Release();
        }
        static void Done(int code) { EditorApplication.update -= Tick; Ring1Visits.Came -= OnCame; Time.timeScale = 1f; Ring1.SavedPlain = -1; Ring1.PlainForTest = -1; Ring1Save.PathForTest = null; EditorApplication.Exit(code); }
    }
}
