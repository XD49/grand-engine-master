using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // START-1 stills from the real game with ring1_start_zero on: plays the Graybox scene in batch, walks the first steps by
    // commands (the same calls the tests use) and saves what the game camera sees after each step. Run WITHOUT -quit:
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.Start1Tools.Run
    // Own save path (the real slot is neither loaded nor written). Camera only: no HUD, so no prompts in the shots.
    public static class Start1Tools
    {
        // IMPORT-1: -s1out <stem> names the files (default the START-1 set); -s1look adds the look round from the fire first (N/E/S/W
        // and toward the nearest ore patch), with the weather on at noon and no storm
        static string Out = "../reports/playtest/2026-12-09_start1_";
        static bool lookRound; static int look;
        static void Args()
        {
            var a = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < a.Length; i++) { if (a[i] == "-s1out" && i + 1 < a.Length) Out = a[i + 1]; if (a[i] == "-s1look") lookRound = true; }
        }
        static void Noon() { Weather.Set(300f); Storm.Left = 0f; Storm.ToNext = 9999f; if (WeatherLook.I) WeatherLook.I.Storm = 0f; }
        static int step, frames; static double t0, since;
        static bool Waited(double s) => frames >= 30 && EditorApplication.timeSinceStartup - since >= s;

        public static void Run()
        {
            step = 0; frames = 0; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            Args(); look = 0; if (lookRound) Weather.OnForTest = 1;
            Start1.OnForTest = 1; Craft.Reload(); IsoCamera.Mode = ViewMode.Third;
            Ring1Save.PathForTest = Path.Combine(Path.GetFullPath("Temp"), "start1_tool_save.json"); if (File.Exists(Ring1Save.PathForTest)) File.Delete(Ring1Save.PathForTest);
            EditorApplication.update += Tick;
            EditorApplication.EnterPlaymode();
        }

        static Engineer En => Engineer.I;
        static void Next() { step++; frames = 0; since = EditorApplication.timeSinceStartup; }

        static void Tick()
        {
            if (EditorApplication.timeSinceStartup - t0 > 400) { Debug.Log("START1 STILLS timed out at step " + step); Done(3); return; }
            if (!EditorApplication.isPlaying || !IsoCamera.I || !Engineer.I) return;
            if (frames++ == 0 && step == 0) since = EditorApplication.timeSinceStartup;
            try { Steps(); }
            catch (System.Exception e) { Debug.LogError("START1 STILLS failed at step " + step + ": " + e); Done(2); }
        }

        static void Steps()
        {
            var en = En;
            if (lookRound && step == 0 && look < 8) // IMPORT-1: the look round from the dying fire, before anything is taken
            {
                if (look == 0) { if (!Waited(3)) return; Noon(); look = 1; since = EditorApplication.timeSinceStartup; return; }
                if (EditorApplication.timeSinceStartup - since < 1.5) return;
                if (look > 1) Shot(LookName(look - 1));
                if (look == 7) { Debug.Log($"START1 STILLS look round done: weather on {Weather.On} light {Weather.Light:0.00} trees {CountSnags()} art props {PropArt.On}"); look = 8; since = EditorApplication.timeSinceStartup; return; }
                var fire = Start1.FirePos; float yaw = look <= 4 ? (look - 1) * 90f : look == 5 ? OreYaw(fire) : 200f;
                Stand(fire - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (look == 6 ? 3.5f : 1.5f), yaw, look == 6 ? 28f : 4f); Noon();
                look++; since = EditorApplication.timeSinceStartup; return;
            }
            if (step == 0 && Waited(3))
            {
                Weather.Set(300f); if (lookRound) Noon(); // noon
                var f = Campfire.Fires.Count > 0 ? Campfire.Fires[0] : null; var p = en.transform.position;
                Debug.Log($"START1 STILLS wake: zero {Start1.On} plain {Ring1.Plain} home stove {(HomeHeat.I == null ? "none" : "STANDS")} fire {(f == null ? "none" : $"lit {f.Lit} fuel {f.FuelS:0} s, {(p - f.Centre).magnitude:0.0} m away")} warm here {Heat.WarmAt(p)} sack {en.carry.Count} ammo {Fight.Ammo}/{Fight.Clips} spare, raids held {Start1.RaidsHeld}, spots {Gather.Spots.Count}, bunk {Start1.HasBunk}");
                Next();
            }
            else if (step == 1 && Waited(2)) { Shot("1_wake"); LookAt(Nearest(Gather.Kind.Logs, Start1.FirePos), 5f); Next(); }
            else if (step == 2 && Waited(2))
            {
                Shot("2_bare_hands");
                for (int i = 0; i < 7; i++) Take(Gather.Kind.Logs, Start1.FirePos);
                for (int i = 0; i < 5; i++) Take(Gather.Kind.Scrap, Start1.FirePos);
                Hold(OreType.Wood, OreType.Scrap);
                Make("campfire"); Make("axe_r1"); Make("pick");
                int t = Nearest(Gather.Kind.Snag, Start1.FirePos); var tree = Gather.Spots[t];
                Take(Gather.Kind.Snag, Start1.FirePos);
                Debug.Log($"START1 STILLS tree: axe {Start1.HasAxe(en)} pick {Start1.HasPick(en)} wood {en.CountOf(OreType.Wood)} felled {tree.Taken} at {(tree.pos - Start1.FirePos).magnitude:0.0} m");
                StandFacing(tree.pos, 4f); Next();
            }
            else if (step == 3 && Waited(2))
            {
                Shot("3_tree_felled");
                for (int i = 0; i < 5; i++) Take(Gather.Kind.Coal, Start1.FirePos);
                Hold(OreType.Coal);
                while (en.CountOf(OreType.Scrap) < 6) Take(Gather.Kind.Scrap, en.transform.position);
                Make("stove_r1"); Next();
            }
            else if (step == 4 && frames > 5)
            {
                if (HomeHeat.I == null) { if (frames > 200) throw new System.Exception("the stove never stood"); return; }
                Stand(HomeHeat.I.Centre, 0f); for (int i = 0; i < 2; i++) Stove.StepSack(en, 0.5f);
                while (en.CountOf(OreType.Scrap) < 6) Take(Gather.Kind.Scrap, en.transform.position);
                Make("bench_r1"); Bench.Make(HomeHeat.Tile + new Vector2Int(3, 0)); en.Take(OreType.Bench, 1);
                Weather.Set(300f); Stand(Ring1.HomeHeatPos + new Vector3(1.5f, 0f, -7f), 0f, 14f); Next();
            }
            else if (step == 5 && Waited(3))
            {
                Debug.Log($"START1 STILLS stove: lit {HomeHeat.I.Lit} fuel {HomeHeat.I.FuelS:0} s, litT {Start1.LitT:0.0}, bench shows after {Ring1Make.Shows(Row("bench_r1"))}, stove row hidden {!Ring1Make.Shows(Row("stove_r1"))}");
                Shot("4_stove_and_bench");
                var s = Smelter.Make(HomeHeat.Tile + new Vector2Int(-4, 0), 0); smelter = s;
                for (int i = 0; i < 4; i++) s.Take(OreType.Iron, s.origin); s.Take(OreType.Coal, s.origin);
                Stand(s.Centre + new Vector3(2.5f, 0f, -7f), -18f, 14f); Next();
            }
            else if (step == 6 && Waited(4))
            {
                Debug.Log($"START1 STILLS smelter: bars out {smelter.outN}");
                Shot("5_smelter");
                Start1.LitT = Mathf.Max(Start1.LitT, Start1.FirstRaidS - 1f); raids0 = Ring1Visits.Visits; Next();
            }
            else if (step == 7)
            {
                if (Raider.All.Count == 0) { if (frames > 6000) throw new System.Exception("no raider came"); return; }
                Time.timeScale = 4f; var r = Raider.All[0].pos; // let it walk in
                if ((r - Ring1.HomeHeatPos).magnitude > 22f && EditorApplication.timeSinceStartup - since < 150) return;
                Time.timeScale = 1f;
                Debug.Log($"START1 STILLS raid: raiders {Raider.All.Count} visits {raids0}->{Ring1Visits.Visits}, first at {(r - Ring1.HomeHeatPos).magnitude:0.0} m from the stove");
                var home = Ring1.HomeHeatPos; var dir = r - home; dir.y = 0f; dir.Normalize();
                Stand(home + dir * 3f, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg, 8f); Next();
            }
            else if (step == 8 && Waited(1)) { Shot("6_first_raider"); Done(0); }
        }
        static Smelter smelter; static int raids0;
        static string LookName(int i) => i == 1 ? "0a_fire_north" : i == 2 ? "0b_fire_east" : i == 3 ? "0c_fire_south" : i == 4 ? "0d_fire_west" : i == 5 ? "0e_fire_to_ore" : "0f_campfire";
        static int CountSnags() { int n = 0; foreach (var s in Gather.Spots) if (s.kind == Gather.Kind.Snag) n++; return n; }
        static float OreYaw(Vector3 fire)
        {
            OrePatch near = null; float nd = float.MaxValue; Vector3 at = fire;
            foreach (var p in OrePatches.All) { var c = new Vector3(p.x0 + p.w * 0.5f, 0f, p.y0 + p.h * 0.5f); var v = c - fire; v.y = 0f; if (v.magnitude < nd) { nd = v.magnitude; near = p; at = c; } }
            Debug.Log($"START1 STILLS nearest ore patch: {(near == null ? "none" : near.type + $" {nd:0} m from the fire")}");
            var d = at - fire; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        }

        // ---- helpers (the same calls as Start1Tests) ----
        static int Nearest(Gather.Kind k, Vector3 p)
        {
            int best = -1; float bd = float.MaxValue;
            for (int i = 0; i < Gather.Spots.Count; i++) { var s = Gather.Spots[i]; if (s.kind != k || s.Taken) continue; var v = s.pos - p; v.y = 0f; if (v.magnitude < bd) { bd = v.magnitude; best = i; } }
            if (best < 0) throw new System.Exception("no " + k + " left");
            return best;
        }
        static void Take(Gather.Kind k, Vector3 from)
        {
            int i = Nearest(k, from); var s = Gather.Spots[i]; Place(s.pos + Vector3.right * 0.5f);
            for (int n = 0; n < 50 && !s.Taken; n++) { var r = Cmds.Apply(new Cmd { kind = CmdKind.Gather, id = i }); if (!r.Ok) throw new System.Exception(k + ": " + r.why); }
        }
        static Craft.Recipe Row(string id) { foreach (var r in Craft.Builds) if (r.id == id) return r; foreach (var r in Craft.Parts) if (r.id == id) return r; return null; }
        static void Make(string id)
        {
            var r = Row(id); if (r == null || !Ring1Make.Shows(r)) throw new System.Exception(id + " does not show");
            if (!Craft.Add(r)) throw new System.Exception(id + ": " + Craft.Denied); Craft.Tick(99f);
        }
        static void Hold(params OreType[] ts) { foreach (var t in ts) Ring1Make.Held.Add(t); }

        static void Place(Vector3 p)
        {
            var en = En; var cc = en.GetComponent<CharacterController>(); bool was = cc && cc.enabled; if (cc) cc.enabled = false;
            en.transform.position = p; if (cc) cc.enabled = was;
        }
        static void Stand(Vector3 p, float yaw, float pitch = 12f) { Place(p); En.transform.rotation = Quaternion.Euler(0f, yaw, 0f); Fight.Yaw = yaw; Fight.Pitch = pitch; }
        // stand `back` m from a point on the side of the home fire, looking at it
        static void StandFacing(Vector3 at, float back)
        {
            var d = at - Ring1.HomeHeatPos; d.y = 0f; if (d.sqrMagnitude < 0.01f) d = Vector3.forward; d.Normalize();
            var p = at - d * back; Stand(p, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg);
        }
        static void LookAt(int spot, float back) => StandFacing(Gather.Spots[spot].pos, back);

        static void Shot(string view)
        {
            if (lookRound) Noon(); // IMPORT-1: keep it noon and clear for every shot
            var cam = IsoCamera.I.GetComponent<Camera>(); const int W = 1280, H = 720;
            var rt = new RenderTexture(W, H, 24); var was = cam.targetTexture; cam.targetTexture = rt; cam.Render();
            RenderTexture.active = rt; var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = was;
            File.WriteAllBytes(Out + view + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); rt.Release();
            Debug.Log($"START1 STILLS {view}: camera at {cam.transform.position}, player at {En.transform.position}");
        }
        static void Done(int code) { EditorApplication.update -= Tick; Time.timeScale = 1f; Start1.OnForTest = -1; Weather.OnForTest = -1; Ring1Save.PathForTest = null; EditorApplication.Exit(code); }
    }
}
