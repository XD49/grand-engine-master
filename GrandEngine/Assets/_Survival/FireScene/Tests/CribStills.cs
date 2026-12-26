using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene.Tests
{
    // CRIB-1 (Lead 12-26): the crib of CribProbeTests again, step for step, with what a person would see of a rise: the piece's height every physics
    // step, what woke, and four pictures (before, during, after, wide). Run by hand; the pictures and lines go to the folder in GE_CRIB_OUT.
    // GE_CRIB_SURE = 0: the old catch rule alone (sureCatchS 0), to ask what causes a rise. Never a setting for the game.
    public class CribStills
    {
        struct Pose { public Vector3 A, B, Cg, WA, WB; public int Left; public float[] R; public byte[] St; public bool Awake; }
        Scene scene; WoodFire w; WoodBodies bodies; System.Random rnd;
        static string Env(string n, string d) { var v = System.Environment.GetEnvironmentVariable(n); return string.IsNullOrEmpty(v) ? d : v; }
        static readonly float kg0 = WoodBodies.MinKg, ms0 = WoodBodies.ApartMs; static float Num(string n, float d) => Env(n, null) is string v ? float.Parse(v, System.Globalization.CultureInfo.InvariantCulture) : d;
        [TearDown] public void Drop() { WoodBodies.MinKg = kg0; WoodBodies.ApartMs = ms0; WoodBodies.SceneMaker = null; if (scene.IsValid()) EditorSceneManager.ClosePreviewScene(scene); }
        static float Len(string kind) { foreach (var k in WoodFire.Kinds) if (k.kind == kind) return k.len; return 0.5f; }
        float Top() { float t = 0f; foreach (var p in w.Pieces) t = Mathf.Max(t, Mathf.Max(p.A.y, p.B.y) + WoodFireRig.VisR(p)); return t; }
        WoodPiece Put(string kind, Vector3 at, Vector3 dir)
        {
            at += new Vector3((float)rnd.NextDouble() - 0.5f, 0f, (float)rnd.NextDouble() - 0.5f) * 0.01f; dir = Quaternion.Euler(0f, ((float)rnd.NextDouble() - 0.5f) * 4f, 0f) * dir;
            float len = Len(kind); var p = w.Make(kind, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); float y = Top() + p.R + WoodBodies.DropM;
            p.A.y = p.B.y = y; p.Layout(); w.Pieces.Add(p); bodies.Sync(); bodies.Put(p, false); bodies.Put(p, true); return p;
        }
        void Settle() { for (float t = 0f; t < 10f; t += 0.02f) { bodies.Fixed(0.02f); bool any = false; foreach (var b in bodies.List) if (b.Awake) any = true; if (!any) return; } }
        Pose Of(WoodPiece p) { var b = bodies.Of(p); var o = new Pose { A = p.A, B = p.B, R = new float[p.S.Length], St = new byte[p.S.Length], Awake = b != null && b.Awake }; for (int i = 0; i < p.S.Length; i++) { o.R[i] = WoodFireRig.VisR(p, i); o.St[i] = p.S[i].S == SegState.Ash ? (byte)9 : p.S[i].S == SegState.Burning ? (byte)2 : p.S[i].S == SegState.Ember ? (byte)1 : p.S[i].Charred ? (byte)3 : (byte)0; }
            // what is left of it: its centre of weight, and its ends without the parts that are ash (no collider, not drawn)
            float kg = 0f; int n = p.S.Length, i0 = -1, i1 = -1; o.Cg = Vector3.zero; for (int i = 0; i < n; i++) { if (o.St[i] == 9) continue; if (i0 < 0) i0 = i; i1 = i; o.Left++; kg += p.S[i].Kg; o.Cg += Vector3.Lerp(p.A, p.B, (i + 0.5f) / n) * p.S[i].Kg; }
            o.Cg = kg > 0f ? o.Cg / kg : (p.A + p.B) * 0.5f; o.WA = i0 < 0 ? o.Cg : Vector3.Lerp(p.A, p.B, (float)i0 / n); o.WB = i0 < 0 ? o.Cg : Vector3.Lerp(p.A, p.B, (i1 + 1f) / n); return o; }

        List<WoodPiece> Crib()
        {
            var fx = Vector3.forward; var fz = Vector3.right; var crib = new List<WoodPiece>();
            for (int layer = 0; layer < 11; layer++)
            {
                if (layer == 1)
                {
                    for (int k = 0; k < 4; k++) crib.Add(Put("twig", fz * ((k - 1.5f) * 0.03f), Quaternion.Euler(0f, k * 45f, 0f) * fx)); Settle();
                    for (int k = 0; k < 4; k++) crib.Add(Put("stick", fz * ((k - 1.5f) * 0.035f), Quaternion.Euler(0f, (k - 1.5f) * 8f, 0f) * fx)); Settle();
                }
                string kind = layer < 6 ? "log" : "branch"; var along = layer % 2 == 0 ? fx : fz; var across = layer % 2 == 0 ? fz : fx;
                crib.Add(Put(kind, across * 0.17f, along)); Settle(); crib.Add(Put(kind, across * -0.17f, along)); Settle();
            }
            return crib;
        }

        // CRIB-1 (Lead 12-26): for a person to judge by eye: a rise of one piece from his eyes (1.65 m) at 3 m, with the game's lens (70 degrees) and close
        // (the same place, 18 degrees): a clip in real time and six stills across the rise. GE_CRIB_OUT: the folder. Nothing here is a setting of the game.
        [Test, Explicit("run by hand")] public void TheRiseFromHisEyes([Values(2, 4)] int seed)
        {
            string dir = Env("GE_CRIB_OUT", null); if (dir == null) Assert.Ignore("GE_CRIB_OUT is not set"); Directory.CreateDirectory(dir); int id = seed == 2 ? 22 : 30;
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; }; w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null); rnd = new System.Random(seed); bodies.Rest.TouchM = 0.04f; bodies.Rest.ByEnds = false; bodies.Rest.MovedM = 0.01f;
            var crib = Crib(); foreach (var p in crib) if (p.Kind == "twig") { w.Light(p, p.Mid, true); break; }
            var fine = new Dictionary<WoodPiece, List<(float t, Pose p)>>(); foreach (var p in crib) fine[p] = new List<(float, Pose)>(); float t = 0f; var rw = new WoodRise { Inside = bodies.InsideOf }; rw.Start(crib);
            for (int k = 0; k < 2700; k++) // four and a half minutes: both rises are before 3.5
            {
                w.Step(0.1f, Vector2.zero, 0f); bodies.AfterModelStep(); bodies.Sync();
                for (int f = 0; f < 5; f++) { t += 0.02f; bodies.Fixed(0.02f); foreach (var p in crib) if (w.Pieces.Contains(p)) fine[p].Add((t, Of(p))); rw.Step(t, w.Pieces.Contains); }
            }
            Debug.Log($"CRIB1 seed {seed}: {rw.Line}"); var who = crib.First(p => p.Id == id); Record(crib, fine, who, 3f, $"seed{seed}_{who.Kind}{id}", $"crib test, seed {seed}: {who.Kind} {id}", dir);
        }
        // the same pile, not lit, one more log set 5 cm into the two branches on its top and let go: the simulation really pushes it out
        [Test, Explicit("run by hand")] public void ARealPushOutFromHisEyes()
        {
            string dir = Env("GE_CRIB_OUT", null); if (dir == null) Assert.Ignore("GE_CRIB_OUT is not set"); Directory.CreateDirectory(dir);
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; }; w = new WoodFire(null); bodies = new WoodBodies(w, (x, z) => 0f, () => null); rnd = new System.Random(1); bodies.Rest.TouchM = 0.04f; bodies.Rest.ByEnds = false; bodies.Rest.MovedM = 0.01f;
            var crib = Crib(); var top = crib[crib.Count - 1]; float len = Len("log"); var a = w.Make("log", 0.1f, Vector3.zero, Vector3.right * len); var dir2 = Vector3.Cross(Vector3.up, (top.B - top.A).normalized);
            var fine = new Dictionary<WoodPiece, List<(float t, Pose p)>>(); foreach (var p in crib) fine[p] = new List<(float, Pose)>(); fine[a] = new List<(float, Pose)>(); float t = 0f;
            for (int i = 0; i < 100; i++) { t += 0.02f; bodies.Fixed(0.02f); foreach (var p in crib) fine[p].Add((t, Of(p))); }
            float y = top.Mid.y + top.R + a.R - 0.05f; a.A = new Vector3(0f, y, 0f) - dir2 * len * 0.5f; a.B = new Vector3(0f, y, 0f) + dir2 * len * 0.5f; a.Layout(); w.Pieces.Add(a); bodies.Sync(); bodies.Put(a, false);
            // it is shown lying in them for the two seconds before, so the eye has something to compare
            var still = Of(a); foreach (var x in fine[top]) fine[a].Add((x.t, still)); crib.Add(a); foreach (var p in crib) bodies.Rest.Wake(bodies.Of(p), "test"); var rw = new WoodRise { Inside = bodies.InsideOf }; rw.Start(crib, t);
            for (int i = 0; i < 200; i++) { t += 0.02f; bodies.Fixed(0.02f); foreach (var p in crib) fine[p].Add((t, Of(p))); rw.Step(t, w.Pieces.Contains); }
            Debug.Log($"CRIB1 real push out: {rw.Line}"); Record(crib, fine, a, 3f, "real_push_out", "MADE BY THE TEST: a log set 5 cm into two branches", dir); Assert.That(rw.Fail, Is.True, "no push out: nothing to compare with. " + rw.Line);
        }
        // the largest rise of the wood that is left within 2.5 s (what WoodRise goes by), then the clips and the stills
        void Record(List<WoodPiece> crib, Dictionary<WoodPiece, List<(float t, Pose p)>> fine, WoodPiece who, float away, string name, string title, string dir)
        {
            var L = fine[who]; int n = L.Count; var h = new float[n]; for (int i = 1; i < n; i++) { if (L[i].p.Left == 0) { h[i] = h[i - 1]; continue; } var (e0, e1) = EndsAs(L[i - 1].p, L[i].p.St); h[i] = h[i - 1] + ((L[i].p.WA.y - e0.y) + (L[i].p.WB.y - e1.y)) * 0.5f; }
            int a = 0, b = 0; for (int i = 0; i < n; i++) { int j = i; for (int k = i; k < Mathf.Min(n, i + 125); k++) if (h[k] > h[j]) j = k; if (h[j] - h[i] > h[b] - h[a] + 1e-4f) { a = i; b = j; } } while (a + 1 < b && h[a + 1] - h[a] < 0.0005f) a++;
            float t0 = L[a].t, t1 = L[b].t, up = h[b] - h[a]; var ax = L[a].p.B - L[a].p.A; ax.y = 0f; var side = Vector3.Cross(Vector3.up, ax.normalized); if (Vector3.Dot(side, new Vector3(1.3f, 0f, -2.1f)) < 0f) side = -side; // across the piece: where its rise shows most
            eye = side * away + Vector3.up * 1.65f; string facts = $"{title}: its middle up {up * 100f:0.0} cm from {t0:0.00} to {t1:0.00} s ({t1 - t0:0.00} s); 1.65 m high, {away:0} m from the pile's middle, seen across the piece\n";
            File.AppendAllText(Path.Combine(dir, "eyes.txt"), facts); Debug.Log("CRIB1 " + facts);
            string Words(float at) { int k = Mathf.Clamp(L.FindIndex(x => x.t >= at - 0.001f), 0, n - 1); return $"{title}. Flames, smoke, snow and night NOT shown\n{at - t0:+0.00;-0.00} s from the start of the rise: up {(h[k] - h[a]) * 100f:0.0} cm"; }
            for (int i = 0; i < 6; i++) { float at = Mathf.Lerp(t0, t1, i / 5f); paint = false; lens = 70f; Shot(crib, fine, who, at, true, Words(at), Path.Combine(dir, $"{name}_eye_{i + 1}.png")); paint = true; lens = 18f; Shot(crib, fine, who, at, true, "CLOSE, painted yellow: " + Words(at), Path.Combine(dir, $"{name}_close_{i + 1}.png")); }
            foreach (bool close in new[] { false, true })
            {
                paint = close; lens = close ? 18f : 70f; var v = new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(25), width = 1600, height = 900, includeAlpha = false, bitRateMode = UnityEditor.VideoBitrateMode.High };
                using (clip = new UnityEditor.Media.MediaEncoder(Path.Combine(dir, $"{name}_{(close ? "close" : "eye")}.mp4"), v)) for (float at = Mathf.Max(L[0].t, t0 - 1.5f); at <= Mathf.Min(L[n - 1].t, t1 + 2f); at += 0.04f) Shot(crib, fine, who, at, true, (close ? "CLOSE, painted yellow: " : "") + Words(at), null);
                clip = null;
            }
            eye = null; paint = true; lens = 60f;
        }
        Vector3? eye; bool paint = true; float lens = 60f; UnityEditor.Media.MediaEncoder clip;

        [Test, Explicit("run by hand")]
        public void WhatAPersonSeesOfTheRise([Values(1, 2, 3, 4, 5)] int seed)
        {
            string dir = Env("GE_CRIB_OUT", null); if (dir == null) Assert.Ignore("GE_CRIB_OUT is not set"); Directory.CreateDirectory(dir);
            WoodBodies.SceneMaker = () => { scene = EditorSceneManager.NewPreviewScene(); return scene; };
            w = new WoodFire(null); if (Env("GE_CRIB_SURE", "") == "0") w.Set.sureCatchS = 0f; WoodBodies.MinKg = Num("GE_CRIB_MINKG", kg0); WoodBodies.ApartMs = Num("GE_CRIB_APART", ms0); bodies = new WoodBodies(w, (x, z) => 0f, () => null);  rnd = new System.Random(seed); bodies.Rest.TouchM = 0.04f; bodies.Rest.ByEnds = false; bodies.Rest.MovedM = 0.01f;
            var crib = Crib();
            var rw = new WoodRise { Inside = bodies.InsideOf }; rw.Start(crib); foreach (var p in crib) if (p.Kind == "twig") { w.Light(p, p.Mid, true); break; }
            var fine = new Dictionary<WoodPiece, List<(float t, Pose p)>>(); foreach (var p in crib) fine[p] = new List<(float, Pose)>();
            var wakes = new List<(float t, WoodPiece p, string why)>(); float t = 0f, now = 0f; bodies.Rest.OnWakeWhy = (b, why) => wakes.Add((now, b.P, why));
            for (int min = 1; min <= 40; min++)
            {
                for (int k = 0; k < 600; k++)
                {
                    now = t; w.Step(0.1f, Vector2.zero, 0f); bodies.AfterModelStep(); bodies.Sync();
                    for (int f = 0; f < 5; f++) { now = t + (f + 1) * 0.02f; bodies.Fixed(0.02f); foreach (var p in crib) if (w.Pieces.Contains(p)) fine[p].Add((now, Of(p))); rw.Step(now, w.Pieces.Contains); }
                    t += 0.1f;
                }
                int burning = 0; foreach (var p in w.Pieces) if (p.AnyBurning) burning++; if (w.Pieces.Count == 0 || burning == 0 && min > 3) break;
            }
            int thrown = 0; float tipMs = 0f; string tipWho = "none"; var ends = new System.Text.StringBuilder(); foreach (var p in crib)
            {
                var L = fine[p]; float m = 0f, at = 0f, low = 1e9f, cgUp = 0f, cgAt = 0f, cgMs = 0f; for (int i = 0; i < L.Count; i++) { float y = L[i].p.Cg.y; if (i > 0 && L[i].p.Left != L[i - 1].p.Left) low = 1e9f; if (y < low) low = y; else if (y - low > cgUp) { cgUp = y - low; cgAt = L[i].t; } if (i < 5 || L[i].p.Left == 0) continue; var (e0, e1) = EndsAs(L[i - 5].p, L[i].p.St); float v = Mathf.Max(L[i].p.WA.y - e0.y, L[i].p.WB.y - e1.y) / 0.1f; if (v > m) { m = v; at = L[i].t; } if (L[i].p.Left == L[i - 5].p.Left) cgMs = Mathf.Max(cgMs, (y - L[i - 5].p.Cg.y) / 0.1f); }
                if (m > 2f) thrown++; if (m > tipMs) { tipMs = m; tipWho = $"{p.Kind} {p.Id} at {at:0.0} s"; } if (m > 1f || cgUp > 0.02f) ends.AppendLine($"  WOOD LEFT {p.Kind} {p.Id}: an end of the wood that is left up at {m:0.0} m/s at most ({at:0.0} s, {L[Mathf.Max(0, L.FindIndex(x => x.t >= at))].p.Left} of {p.S.Length} parts left); its centre of weight up {cgUp:0.000} m at most (by {cgAt:0.0} s), {cgMs:0.0} m/s");
            }
            ends.Insert(0, $"SEED {seed}, counted on the wood that is left (ash parts have no body and are not drawn): thrown {thrown}\n"); Debug.Log("CRIB1 " + ends.ToString().Split('\n')[0]);
            string head = $"SEED {seed} (sure catch {w.Set.sureCatchS:0} s, least weight {WoodBodies.MinKg:0.00} kg, taken apart at {WoodBodies.ApartMs:0.00} m/s): burnt {t / 60f:0.0} min; thrown (an end of the wood that is left up faster than 2 m/s over 0.1 s): {thrown}, fastest end up {tipMs:0.0} m/s, {tipWho}; {rw.Line}"; Debug.Log("CRIB1 " + head); string file = Path.Combine(dir, "facts.txt"); File.AppendAllText(file, head + "\n" + ends);
            foreach (var p in crib)
            {
                // the largest rise of its middle over the lowest it has been, and how fast it went
                var L = fine[p]; float low = float.MaxValue, tl = 0f, up = 0f, t0 = 0f, t1 = 0f; foreach (var (ti, q) in L) { float y = (q.A.y + q.B.y) * 0.5f; if (y < low) { low = y; tl = ti; } else if (y - low > up) { up = y - low; t0 = tl; t1 = ti; } }
                if (up < 0.02f) continue; int a = L.FindIndex(x => x.t >= t0), b = L.FindIndex(x => x.t >= t1); float fast = 0f; float tf = 0f; for (int i = a + 1; i <= b; i++) { float v = (Mid(L[i].p).y - Mid(L[i - 1].p).y) / 0.02f; if (v > fast) { fast = v; tf = L[i].t; } }
                float Y(float at) => Mid(L[Mathf.Clamp(L.FindIndex(x => x.t >= at), 0, L.Count - 1)].p).y; float s1 = 0f, s01 = 0f; for (int i = a; i <= b; i++) { int j = Mathf.Min(L.Count - 1, i + 50), m = Mathf.Min(L.Count - 1, i + 5); s1 = Mathf.Max(s1, Mid(L[j].p).y - Mid(L[i].p).y); s01 = Mathf.Max(s01, Mid(L[m].p).y - Mid(L[i].p).y); }
                var o = new System.Text.StringBuilder($"  {p.Kind} {p.Id}: up {up:0.000} m, lowest at {t0:0.00} s, highest at {t1:0.00} s; fastest {fast:0.00} m/s at {tf:0.00} s; most in any 0.1 s {s01:0.000} m, in any 1 s {s1:0.000} m\n"); // what paid for the rise: how far it went sideways, and what the rest of the pile did in the same time (its middle, by weight), and the piece it lay on
                var qa = L[a].p; var qb = L[b].p; var side = Mid(qb) - Mid(qa); side.y = 0f; float kg = 0f, sum = 0f, under = 0f; string on = "nothing";
                foreach (var q in crib) { if (q == p) continue; var M = fine[q]; int i0 = M.FindIndex(x => x.t >= t0 - 0.001f), i1 = M.FindIndex(x => x.t >= t1 - 0.001f); if (i0 < 0) continue; if (i1 < 0) i1 = M.Count - 1; var d = Mid(M[i1].p) - Mid(M[i0].p); float m = q.Len * M[i0].p.R.Average() * M[i0].p.R.Average(); kg += m; sum += m * d.y;
                    GE.Survival.Core.RestRule<WoodBody>.SegSeg(qa.A, qa.B, M[i0].p.A, M[i0].p.B, out var c0, out var c1); if (c1.y < c0.y && (c0 - c1).magnitude < qa.R.Max() + M[i0].p.R.Max() + 0.01f && d.magnitude > under) { under = d.magnitude; on = $"{q.Kind} {q.Id}"; } }
                o.AppendLine($"    from its lowest to its highest ({t1 - t0:0.00} s): {side.magnitude:0.000} m sideways; the rest of the pile's middle {(kg > 0f ? sum / kg : 0f):+0.000;-0.000} m; of what it lay on, {on} moved most, {under:0.000} m");
                if (up < 0.03f) { File.AppendAllText(file, o.ToString()); continue; }
                float next = -1f; foreach (var (ti, q) in L) { if (ti < tf - 3f || ti > tf + 4f || ti < next) continue; next = ti + (Mathf.Abs(ti - tf) < 0.6f ? 0.02f : 0.2f) - 0.001f; o.AppendLine($"    {ti:0.00} s: A {q.A.x:0.000} {q.A.y:0.000} {q.A.z:0.000}  B {q.B.x:0.000} {q.B.y:0.000} {q.B.z:0.000}  mid {Mid(q).y:0.000} weight {q.Cg.y:0.000} [{string.Concat(q.St.Select(x => x == 9 ? '.' : (char)('0' + x)))}] {(q.Awake ? "awake" : "frozen")}"); }
                foreach (var x in wakes.Where(x => x.t > tf - 3f && x.t < tf + 2f)) o.AppendLine($"    wake {x.t:0.00} s {x.p.Kind} {x.p.Id}: {x.why}");
                foreach (var q in crib) { var M = fine[q]; int i0 = M.FindIndex(x => x.t >= tf - 1f), i1 = M.FindIndex(x => x.t >= tf + 1f); if (i0 < 0) continue; if (i1 < 0) i1 = M.Count - 1; var d = Mid(M[i1].p) - Mid(M[i0].p); o.AppendLine($"    other {q.Kind} {q.Id}: from ({V(M[i0].p.A)} / {V(M[i0].p.B)}) r {M[i0].p.R.Max():0.000} moved ({V(d)}) in the 2 s round it; {string.Join("", M[i0].p.St)}"); }
                File.AppendAllText(file, o.ToString()); if (Env("GE_CRIB_PICTURES", "1") == "0") continue;
                string say = $"crib test, seed {seed}: {p.Kind} {p.Id} (painted yellow). Test pile on flat snow, flames not drawn"; float ts = Mathf.Max(t0, tf - 1f);
                Shot(crib, fine, p, ts, false, $"{say}\nBEFORE, {ts:0.00} s: middle at {Y(ts) * 100f:0.0} cm", Path.Combine(dir, $"seed{seed}_{p.Kind}{p.Id}_1_before.png"));
                Shot(crib, fine, p, tf, false, $"{say}\nDURING, {tf:0.00} s: middle at {Y(tf) * 100f:0.0} cm", Path.Combine(dir, $"seed{seed}_{p.Kind}{p.Id}_2_during.png"));
                Shot(crib, fine, p, Mathf.Max(t1, tf + 0.5f), false, $"{say}\nAFTER, {Mathf.Max(t1, tf + 0.5f):0.00} s: middle at {Y(Mathf.Max(t1, tf + 0.5f)) * 100f:0.0} cm", Path.Combine(dir, $"seed{seed}_{p.Kind}{p.Id}_3_after.png"));
                Shot(crib, fine, p, tf, true, $"{say}\nWIDE, {tf:0.00} s, from a standing man's eyes 2.5 m away", Path.Combine(dir, $"seed{seed}_{p.Kind}{p.Id}_4_wide.png"));
            }
        }
        // the ends a pose had, taken for the parts that are left later: so a part turning to ash is no move, and no move is left out
        static (Vector3, Vector3) EndsAs(Pose p, byte[] st) { int n = st.Length, a = System.Array.FindIndex(st, x => x != 9), b = System.Array.FindLastIndex(st, x => x != 9); return (Vector3.Lerp(p.A, p.B, (float)a / n), Vector3.Lerp(p.A, p.B, (b + 1f) / n)); }
        static Vector3 Mid(Pose p) => (p.A + p.B) * 0.5f;
        static string V(Vector3 v) => $"{v.x:0.000} {v.y:0.000} {v.z:0.000}";
        void Shot(List<WoodPiece> crib, Dictionary<WoodPiece, List<(float t, Pose p)>> fine, WoodPiece who, float at, bool wide, string words, string file)
        {
            var sc = EditorSceneManager.NewPreviewScene(); var made = new List<Object>(); var lit = Shader.Find("Universal Render Pipeline/Lit");
            Material M(Color c, float glow) { var m = new Material(lit); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.05f); if (glow > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(1f, 0.32f, 0.05f) * glow); } made.Add(m); return m; }
            var cold = M(new Color(0.42f, 0.29f, 0.18f), 0f); var burn = M(new Color(0.12f, 0.08f, 0.06f), 0.16f); var ember = M(new Color(0.1f, 0.08f, 0.07f), 0.05f); var char_ = M(new Color(0.09f, 0.08f, 0.08f), 0f); var mark = M(new Color(0.95f, 0.8f, 0.1f), 0f); var white = M(new Color(0.85f, 0.88f, 0.93f), 0f);
            GameObject G(PrimitiveType t, Material m) { var g = GameObject.CreatePrimitive(t); Object.DestroyImmediate(g.GetComponent<Collider>()); g.GetComponent<MeshRenderer>().sharedMaterial = m; SceneManager.MoveGameObjectToScene(g, sc); return g; }
            var fl = G(PrimitiveType.Cube, white); fl.transform.localScale = new Vector3(12f, 0.1f, 12f); fl.transform.position = Vector3.down * 0.05f;
            // a rule beside the pile: a post with a dark band every 10 cm
            for (int i = 0; i < 10; i++) { var r = G(PrimitiveType.Cube, i % 2 == 0 ? char_ : white); r.transform.localScale = new Vector3(0.03f, 0.1f, 0.03f); r.transform.position = new Vector3(-0.6f, 0.05f + 0.1f * i, 0.45f); }
            foreach (var q in crib)
            {
                var L = fine[q]; int k = L.FindIndex(x => x.t >= at - 0.001f); if (k < 0) continue; var p = L[k].p; int n = p.R.Length; var ax = p.B - p.A;
                for (int i = 0; i < n; i++) { if (p.St[i] == 9) continue; var g = G(PrimitiveType.Cylinder, q == who && paint ? mark : p.St[i] == 2 ? burn : p.St[i] == 1 ? ember : p.St[i] == 3 ? char_ : cold); g.transform.position = p.A + ax * ((i + 0.5f) / n); g.transform.rotation = Quaternion.FromToRotation(Vector3.up, ax); g.transform.localScale = new Vector3(2f * p.R[i], ax.magnitude / n * 0.5f, 2f * p.R[i]); }
            }
            var lg = new GameObject("sun"); SceneManager.MoveGameObjectToScene(lg, sc); var li = lg.AddComponent<Light>(); li.type = LightType.Directional; li.intensity = 1.1f; li.shadows = LightShadows.Soft; lg.transform.rotation = Quaternion.Euler(48f, 60f, 0f);
            var cg = new GameObject("cam"); SceneManager.MoveGameObjectToScene(cg, sc); var cam = cg.AddComponent<Camera>(); cam.scene = sc; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.62f, 0.68f, 0.76f); cam.nearClipPlane = 0.05f;
            var look = new Vector3(0f, 0.2f, 0f); cg.transform.position = eye.HasValue ? eye.Value : wide ? new Vector3(1.3f, 1.65f, -2.1f) : new Vector3(0.75f, 0.6f, -1.1f); cam.fieldOfView = wide ? lens : 40f; cg.transform.LookAt(look);
            var tg = new GameObject("words"); SceneManager.MoveGameObjectToScene(tg, sc); var tm = tg.AddComponent<TextMesh>(); tm.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); tg.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material; tm.text = words; tm.color = Color.black; tm.fontSize = 48; tm.anchor = TextAnchor.UpperLeft; float h = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad); tm.characterSize = 0.0095f * h; tg.transform.SetParent(cg.transform, false); tg.transform.localPosition = new Vector3(-h * 16f / 9f * 0.97f, h * 0.96f, 1f);
            var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; cam.targetTexture = rt; cam.aspect = 16f / 9f; cam.Render(); var was = RenderTexture.active; RenderTexture.active = rt; var tx = new Texture2D(1600, 900, clip != null ? TextureFormat.RGBA32 : TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1600, 900), 0, 0); RenderTexture.active = was; if (clip != null) clip.AddFrame(tx); else File.WriteAllBytes(file, tx.EncodeToPNG());
            cam.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(tx); foreach (var m in made) Object.DestroyImmediate(m); EditorSceneManager.ClosePreviewScene(sc);
        }
    }
}
