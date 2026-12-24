using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.Move;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>
    /// The walk rules read the surface he stands on, not the land hidden under a rock (MoveBody.StandsOn). Each case with the fix and, test only, without it.
    /// -executeMethod GE.Survival.Playground.EditorTools.FreeClimbGate.Rules ; writes reports/climb/rules/gate.txt
    /// </summary>
    public static partial class FreeClimbGate
    {
        public static void Rules()
        {
            running = true;
            errors = 0;
            firstError = "";
            log.Clear();
            fails.Clear();
            only = "rules";
            Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog;
            PlaygroundTools.MakeScene();
            EditorSceneManager.OpenScene(PlaygroundTools.ScenePath);
            jobs.Clear();
            jobs.Push(RulesRun());
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator RulesRun()
        {
            while (true)
            {
                H = Object.FindAnyObjectByType<PlaygroundHost>();
                if (H && H.Ready && Time.frameCount > 60)
                {
                    F = H.GetComponent<FreeClimber>();
                    Yard = H.GetComponent<PlaygroundCliff>();
                    if (F && H.Body && Yard && Yard.Wall) break;
                }
                yield return null;
            }
            Time.captureFramerate = 60;
            bare = true;
            H.ShowReadout = false;
            bones = new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }.Select(H.Mix.Anim.GetBoneTransform).ToArray();
            hips = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Hips);
            head = H.Mix.Anim.GetBoneTransform(HumanBodyBones.Head);

            Log("-- plain ground: nothing may change");
            foreach (string lane in new[] { "0 packed", "20 packed", "35 deep 45", "40 rock", "45 packed", "45 rock", "55 packed", "20 ice", "36 scree" }) yield return RulesPlain(lane);
            Log("-- a level floor laid over a slope");
            yield return RulesFloor();
            Log("-- the rock's notch (the Lead's case)");
            yield return RulesNotch();
            MoveBody.TestLandOnly = false;
            string to = Path.GetFullPath(Application.dataPath + "/../../reports/climb/rules/");
            Directory.CreateDirectory(to);
            File.WriteAllText(to + "gate.txt", log.ToString() + string.Join("\n", fails.Select(f => "FAIL " + f)) + "\n");
        }

        // the same walk twice: 4 s up the slope from 2 m before its foot, 1.5 s across, 1.5 s down. Every frame's numbers must be the same
        static IEnumerator RulesPlain(string lane)
        {
            Lane(lane, 0f, out var foot);
            var runs = new List<(Vector3 p, float slope, float fall)>[2];
            int onThing = 0;
            for (int k = 0; k < 2; k++)
            {
                MoveBody.TestLandOnly = k == 1;
                yield return Put(foot - Vector3.forward * 2f, Vector3.forward, false);
                rec = null;
                var l = runs[k] = new List<(Vector3, float, float)>();
                for (int i = 0; i < 420; i++)
                {
                    if (i == 0) Mv(0f, 1f);
                    if (i == 240) Mv(1f, 0f);
                    if (i == 330) Mv(0f, -1f);
                    yield return null;
                    if (k == 0 && H.Body.OnThing) onThing++;
                    l.Add((H.Player.transform.position, H.Body.SlopeDeg, H.Body.FallDeg));
                }
                Mv(0f, 0f);
            }
            MoveBody.TestLandOnly = false;
            float far = 0f, deg = 0f;
            for (int i = 0; i < 420; i++)
            {
                far = Mathf.Max(far, (runs[0][i].p - runs[1][i].p).magnitude);
                deg = Mathf.Max(deg, Mathf.Abs(runs[0][i].slope - runs[1][i].slope), Mathf.Abs(runs[0][i].fall - runs[1][i].fall));
            }
            Log($"{lane}: frames that took the new way {onThing} of 420; the two walks apart by {far * 100f:0.0} cm and {deg:0.0} degrees at most; the highest {runs[0].Max(r => r.p.y):0.0} m");
            if (onThing > 0) Fail($"rules, {lane}: {onThing} frames on plain ground took the new way");
            // in deep snow the first walk packs a trail for the second: there only the count above speaks
            if (far > 0.05f && !lane.Contains("deep")) Fail($"rules, {lane}: the walk changed by {far * 100f:0} cm");
        }

        // a level slab, its top 1.5 m over the ground at its low end, over a 45 degree slope: he walks along it
        static IEnumerator RulesFloor()
        {
            Lane("45 rock", 0f, out var foot);
            var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.transform.localScale = new Vector3(3f, 0.3f, 5f);
            // its far end still 1 m clear of the slope
            slab.transform.position = foot + new Vector3(0f, 6f, 2.35f);
            Physics.SyncTransforms();
            for (int k = 0; k < 2; k++)
            {
                MoveBody.TestLandOnly = k == 1;
                yield return Put(foot - Vector3.forward * 3f, Vector3.forward, false);
                rec = null;
                H.Player.Teleport(foot + new Vector3(0f, 6.2f, 0.4f), 0f);
                yield return Frames(20);
                float from = H.Player.transform.position.z, worst = 0f;
                int held = 0;
                Mv(0f, 1f);
                for (int i = 0; i < 90; i++)
                {
                    yield return null;
                    if (H.Player.transform.position.y < foot.y + 5.5f) break;
                    worst = Mathf.Max(worst, Mathf.Abs(H.Body.SlopeDeg));
                    if (H.Body.Refused || H.Body.Sliding) held++;
                }
                Mv(0f, 0f);
                float went = H.Player.transform.position.z - from;
                Log($"floor, {(k == 0 ? "the fix" : "without it (test only)")}: {went:0.0} m in 1.5 s, the rules read up to {worst:0} degrees, held or sliding {held} frames");
                if (k == 0 && (worst > 5f || held > 0 || went < 1.5f)) Fail($"rules, floor: read {worst:0} degrees, held {held} frames, went {went:0.0} m");
            }
            MoveBody.TestLandOnly = false;
            Object.Destroy(slab);
        }

        // what is in front of him, by height over his feet
        static void Ahead()
        {
            var p = H.Player.transform.position;
            var s = new List<string>();
            foreach (float up in new[] { 0.1f, 0.3f, 0.6f, 1f, 1.5f })
                s.Add($"{up:0.0} m: " + (LedgeFind.Ray(H.Climber.Query(), p + Vector3.up * up, Vector3.forward, 2f, out var h) ? $"{h.collider.name}{(LedgeFind.IsTerrain(h.collider) ? " (LAND)" : "")} {h.distance:0.00} m off, {Vector3.Angle(h.normal, Vector3.up):0} deg" : "free"));
            string under = LedgeFind.Ray(H.Climber.Query(), p + Vector3.up * 0.5f, Vector3.down, 2f, out var d) ? $"{d.collider.name}{(LedgeFind.IsTerrain(d.collider) ? " (LAND)" : "")} {p.y - d.point.y:0.00} m under his feet, {Vector3.Angle(d.normal, Vector3.up):0} deg" : "nothing";
            Log($"      under him {under}; the land {p.y - H.Course.Data.SurfaceHeight(p.x, p.z):0.00} m under his feet; ahead " + string.Join(", ", s));
        }

        static IEnumerator RulesNotch()
        {
            var o = Yard.Wall.transform.position;
            foreach (var h in CliffGround.Main.Hands)
                for (int k = 0; k < 2; k++)
                    foreach (float back in new[] { 5.2f, 7.5f, 8.5f, 9.5f, 11f })
                    {
                        MoveBody.TestLandOnly = k == 1;
                        yield return Put(PlaygroundCliff.Foot(h, 12f), Vector3.forward, false);
                        rec = null;
                        if (!LedgeFind.Down(H.Climber.Query(), o + new Vector3(h.Dip, 23f, back), 9f, out var at, out _, out _)) continue;
                        H.Player.Teleport(at + Vector3.up * 0.03f, 0f);
                        float t = 0f, worst = 0f, stood = 0f;
                        int refused = 0;
                        var was = at;
                        // W only, no Space: this is about the walk
                        while (t < 8f && stood < 1.5f && H.Player.transform.position.z - o.z < 20f)
                        {
                            Face(new Vector3(o.x + h.Dip - H.Player.transform.position.x, 0f, 5f));
                            Mv(0f, 1f);
                            yield return null;
                            t += Time.deltaTime;
                            var p = H.Player.transform.position;
                            worst = Mathf.Max(worst, H.Body.SlopeDeg);
                            if (H.Body.Refused) refused++;
                            stood = (p - was).magnitude > 0.15f ? 0f : stood + Time.deltaTime;
                            if (stood == 0f) was = p;
                        }
                        Mv(0f, 0f);
                        var e = H.Player.transform.position - o;
                        bool gone = e.z > 14f;
                        string why = gone ? "OUT" : $"stops at {e.z:0.0} m behind, {e.y:0.0} m up; the rules read {H.Body.SlopeDeg:0} there{(H.Body.Refused ? ", REFUSED" : "")}{(H.Body.Sliding ? ", SLIDING" : "")}";
                        Log($"notch {(h.A ? "A" : "B")}, {(k == 0 ? "the fix" : "without it")}, from {back:0.0} m behind: {why}; at most {worst:0} degrees, refused {refused} frames");
                        if (k == 0 && !gone) Ahead();
                        // the rules may not hold him; a stop with the rules reading level has another cause and is named apart
                        if (k == 0 && !gone && (H.Body.Refused || H.Body.Sliding)) Fail($"rules, notch {(h.A ? "A" : "B")}: held from {back:0.0} m behind");
                        else if (k == 0 && !gone) Log("      NOT the rules: see what is ahead of him (an upright wall is climbed with Space)");
                    }
        }
    }
}
