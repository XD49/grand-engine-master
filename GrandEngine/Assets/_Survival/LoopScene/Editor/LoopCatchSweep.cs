using System.Collections;
using System.Reflection;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // CATCH-4 (director 12-17): the weak start fire must be fed sticks first; the thin stem on it alone not catching is right.
    // How many sticks it takes: the start fire as it is, 0-4 sticks laid on at the lay, the thin stem pushed in 60 s later (as the
    // pit pull leaves it: WoodFireRig.PitPull, the game's own path) from three bearings, flame in 120 s? Time scale 4 (checked by
    // the unfed life against the measured 5.7 min). Also logs the body's materials + two
    // stills (frost layer on/off) and what stands 1.2-8 m from the fire.
    // Unity -projectPath . -executeMethod GE.Survival.LoopScene.EditorTools.LoopGate.CatchSweep  (batch is fine: no input)
    public static partial class LoopGate
    {
        static bool sweepMode;
        public static void CatchSweep()
        {
            seed = 1; sweepMode = true; frameN = 0;
            outDir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../reports/loopscene/sweep/")); System.IO.Directory.CreateDirectory(outDir);
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            LoopSceneTools.Make(); var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = seed;
            EditorSceneManager.OpenScene(LoopSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(SweepRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static string PathOf(Transform t) { var s = t.name; while (t.parent) { t = t.parent; s = t.name + "/" + s; } return s; }

        static IEnumerator SweepRun()
        {
            float t = Time.time; GE.Survival.Camp.CampRig camp = null;
            while ((T == null || !T.Ready || O == null || !O.Ready || W == null || !W.Ready || N == null || L == null || (camp = Object.FindAnyObjectByType<GE.Survival.Camp.CampRig>()) == null || camp.Planted == 0) && Time.time - t < 180f) yield return null;
            var ns = N; var rig = W; var loop = L; var gd = O.Valley.Ground; var c = ns.Camp; var st = ns.Settings;
            var cb = C; if (cb) { cb.Warmth = 100f; cb.Hold = true; }
            yield return Seconds(3f);

            // the grey block and the rest: what stands 1.2-8 m from the mark
            int nNear = 0;
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy || r is ParticleSystemRenderer) continue; var b = r.bounds; float d = Flat(b.center - c).magnitude;
                if (d < 1.2f || d > 8f || b.size.magnitude > 15f || b.size.magnitude < 0.3f || nNear++ > 40) continue;
                Debug.Log($"LOOPS near the fire: {PathOf(r.transform)} [{r.sharedMaterial?.name}] at {d:0.0} m, bearing {Mathf.Atan2(b.center.x - c.x, b.center.z - c.z) * Mathf.Rad2Deg:0}, size {b.size.x:0.00} x {b.size.y:0.00} x {b.size.z:0.00}");
            }
            // the body: its materials, two stills (the frost layer on, then off)
            var pl = O.Valley.Player.transform; Transform body = null; foreach (Transform ch in pl) if (ch.name.StartsWith("Body: ") && ch.gameObject.activeInHierarchy) body = ch;
            if (body) foreach (var r in body.GetComponentsInChildren<Renderer>()) foreach (var m in r.sharedMaterials) if (m)
                Debug.Log($"LOOPS body {r.name}: {m.name} ({m.shader.name}) base {(m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor").ToString("F2") : "-")} smooth {(m.HasProperty("_Smoothness") ? m.GetFloat("_Smoothness") : -1f):0.00} map {(m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") ? m.GetTexture("_BaseMap").name : "-")}");
            { var pp = pl.position; var eye = pp + Flat(pp - c).normalized * 2.6f + Vector3.up * 1.6f; Shot("body_frost_on", eye, pp + Vector3.up * 0.9f, "the body, frost layer on");
              var fr = Object.FindAnyObjectByType<ColdBodyFrost>(); if (fr) { fr.enabled = false; yield return Frames(3); }
              Shot("body_frost_off", eye, pp + Vector3.up * 0.9f, "the body, frost layer off"); if (fr) fr.enabled = true; }

            var dying = typeof(NightScene).GetMethod("DyingFire", BindingFlags.NonPublic | BindingFlags.Instance);
            var pull = typeof(WoodFireRig).GetMethod("PitPull", BindingFlags.NonPublic | BindingFlags.Instance);
            var src = camp.Lying; float cm = src != null ? src.Cm : 11f, len = src != null ? src.Len : 4f;
            Time.timeScale = 4f;
            void Clear() => rig.W.Pieces.RemoveAll(q => !q.Held && !q.Carried && Flat(q.Mid - c).magnitude < 3f + q.Len * 0.5f);
            {   // the start fire as it is (director 12-17: weak, fed sticks first), its unfed life: checks the time scale against 5.7 min
                Clear(); dying.Invoke(ns, null); yield return Seconds(1f); float lay = Time.time, kw0 = ns.CampKw();
                while (!loop.CampDead() && Time.time - lay < 1500f) yield return null;
                Debug.Log($"LOOPS unfed: {(loop.CampDead() ? "dead" : "alive")} after {(Time.time - lay) / 60f:0.0} min ({kw0:0.0} kW at the lay)");
            }
            foreach (int sticks in new[] { 0, 1, 2, 3, 4 })
            {
                int caught = 0; string times = ""; float kwSum = 0f;
                foreach (float off in new[] { 0f, 110f, -110f })
                {
                    Clear(); dying.Invoke(ns, null); yield return Seconds(1f);
                    // fed at the lay: sticks across the embers, each turned from the last (as Q puts them down on the fire)
                    var side = Vector3.Cross(Vector3.up, camp.LandDir).normalized;
                    for (int k = 0; k < sticks; k++)
                    {
                        var d = Quaternion.Euler(0f, 50f * k, 0f) * side; var at = c + Vector3.up * (0.06f + 0.03f * k);
                        var sk = rig.W.MakeOf("stick", 2f, 0.7f, rig.startWet, at - d * 0.35f, at + d * 0.35f); rig.W.Pieces.Add(sk); rig.PlaceAt(sk, at, d);
                    }
                    float peak = 0f, tf = Time.time; while (Time.time - tf < 60f) { peak = Mathf.Max(peak, ns.CampKw()); yield return null; }
                    float kwIn = ns.CampKw(); kwSum += peak;
                    var u = Quaternion.Euler(0f, off, 0f) * camp.LandDir; u.y = 0f; u.Normalize();
                    var pit = rig.W.Pits.Near(new Vector2(c.x, c.z)); float pr = pit != null ? pit.R : 0.6f;
                    var inner = c + u * (pr + 0.25f); var outer = inner + u * len; inner.y = gd.SurfaceHeight(inner.x, inner.z); outer.y = gd.SurfaceHeight(outer.x, outer.z);
                    var tree = rig.W.MakeOf("trunk", cm, len, rig.startWet, inner, outer); rig.W.Pieces.Add(tree); rig.PlaceAt(tree, (inner + outer) * 0.5f, u);
                    pull.Invoke(rig, new object[] { tree });
                    var e = Flat(tree.A - c).magnitude < Flat(tree.B - c).magnitude ? tree.A : tree.B;
                    float tl = Time.time; bool lit = false;
                    while (Time.time - tl < 120f && !lit) { foreach (var sg in tree.S) if (sg.S == SegState.Burning) lit = true; yield return null; }
                    if (lit) caught++; times += $"{off:0}: {(lit ? $"{Time.time - tl:0} s" : "no")} (peak {peak:0.0} kW, {kwIn:0.0} kW at the push, end {Flat(e - c).magnitude:0.00} m); ";
                }
                Debug.Log($"LOOPS {sticks} sticks fed first: the stem catches {caught} / 3 - {times}");
            }
            Time.timeScale = 1f; sweepMode = false;
            Done();
        }
    }
}
