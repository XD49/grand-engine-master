using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Swarm.EditorTools
{
    // LOOT-1, the Office Lead 30 Dec: a patrol of the crash world shot with the real rifle, the cost of 40 drops lying, and (-lootStills
    // -lootOut <folder>, on the graphics card) the pictures of a rare and a common drop in night fog. Pictures never go into git.
    public static partial class LootGate
    {
        static readonly bool stills = Arg("-lootStills");
        static MonoBehaviour Named(string n) => Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).FirstOrDefault(x => x.GetType().Name == n);
        static void Clean() { if (!GroundDrops.I) return; foreach (var d in GroundDrops.I.All) if (d.Root) Object.Destroy(d.Root.gameObject); GroundDrops.I.All.Clear(); }
        static Vector3 On(Vector3 p) { p.y = rig.Host.Ground.SurfaceHeight(p.x, p.z); return p; }
        // his camera turned to a point (yaw and pitch set, as his mouse would)
        static IEnumerator Look(Vector3 to) { var c = one.Valley.Camera; for (int i = 0; i < 8; i++) { var d = to - c.Cam.transform.position; c.Yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; c.Pitch = Mathf.Atan2(-d.y, Mathf.Max(0.05f, new Vector2(d.x, d.z).magnitude)) * Mathf.Rad2Deg; yield return null; } }
        static Vector3 Dir(float deg) => Quaternion.Euler(0f, deg, 0f) * Vector3.forward;

        // the patrol is made by its own call (SpawnPatrol), walks at him by itself, and dies by rounds of his rifle: only the trigger, the aim and his health are the gate's
        static IEnumerator PatrolShot()
        {
            var cw = Named("CrashWatchPatrol"); if (!cw) { Check(false, "the patrol's script is found"); yield break; }
            var t = cw.GetType(); one.Move.Place(On((Vector3)t.GetProperty("RifleAt").GetValue(cw)), one.Valley.Player.transform.eulerAngles.y); yield return Wait(1f); t.GetMethod("TakeRifle").Invoke(cw, null); yield return Wait(3f);
            var gun = t.GetProperty("Gun").GetValue(cw) as LoopGun; Check(gun && (bool)t.GetProperty("HasRifle").GetValue(cw), "he took the rifle"); if (!gun) yield break;
            // out of the wreck: ground where nothing stands between him and what comes, 11 m round (the first run stood at the hull's mouth: 6352 rounds, not one hit)
            var home = one.Valley.Player.transform.position; bool Round(Vector3 p) { if (!rig.Host.Ground.Contains(p.x, p.z) || !rig.InWindow(p) || !rig.Reachable(p)) return false; for (int a = 0; a < 16; a++) { var far = On(p + Dir(a * 22.5f) * 11f); if (Physics.Linecast(p + Vector3.up * 1.7f, far + Vector3.up * 0.6f, ~0, QueryTriggerInteraction.Ignore) || Mathf.Abs(far.y - p.y) > 2f || Physics.CheckCapsule(p + Vector3.up * 0.7f, p + Vector3.up * 1.6f, 0.5f, ~0, QueryTriggerInteraction.Ignore)) return false; } return true; }
            bool stood = false; for (int q = 2; q < 14 && !stood; q++) for (int a = 0; a < 16 && !stood; a++) { var p = On(home + Dir(a * 22.5f) * q * 5f); if (Round(p)) { one.Move.Place(p, 0f); stood = true; } } Check(stood, "FORCED: he is put on open ground"); if (!stood) yield break; yield return Wait(2f); var struck = new Dictionary<string, int>();
            Clean(); int kills0 = rig.Kills, laid0 = GroundDrops.I.Laid, scraps0 = life.ScrapsDropped, shots0 = gun.Shots, hits0 = gun.Hits, made = 0, waves = 0; float nearest = 1e9f; var spots = new List<Vector3>(); void Saw(int k, Vector3 at) => spots.Add(at); rig.Died += Saw;
            var seen = new HashSet<GroundDrops.Lying>(); var left = new List<(string item, int n)>(); void Note() { foreach (var d in GroundDrops.I.All) if (seen.Add(d)) left.Add((d.Item, d.Count)); }
            for (; waves < 6 && rig.Kills - kills0 < 36; waves++)
            {
                made += (int)t.GetMethod("SpawnPatrol").Invoke(cw, new object[] { 12, 0 }); float t0 = Time.time;
                while (rig.Alive > 0 && Time.time - t0 < 120f)
                {
                    var me = one.Valley.Player.transform.position; int best = -1; float bd = 30f; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { float d = (rig.Pos[k] - me).magnitude; nearest = Mathf.Min(nearest, d); if (d < bd) { bd = d; best = k; } }
                    if (best < 0) { yield return Wait(0.25f); continue; }
                    yield return Look(rig.Pos[best] + Vector3.up * 0.5f); { var c = one.Valley.Camera.Cam.transform; string what = "nothing"; float hd = 1e9f; foreach (var h in Physics.RaycastAll(c.position, c.forward, 60f, ~0, QueryTriggerInteraction.Ignore)) if (h.distance < hd && !h.collider.transform.IsChildOf(one.Valley.Player.transform)) { hd = h.distance; what = h.collider.name; } what += rig.HasCollider(best) ? "" : " (the machine has no collider)"; struck.TryGetValue(what, out int sn); struck[what] = sn + 1; }
                    if (gun.InMag <= 0) gun.GateFill(); LoopGun.GateTrigger = true; for (int f = 0; f < 5; f++) { yield return Wait(0f); yield return null; Note(); }
                }
                for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) rig.Remove(k);
            }
            Say("  his aim fell on: " + string.Join(", ", struck.OrderByDescending(x => x.Value).Take(6).Select(x => $"{x.Key} {x.Value} times")));
            rig.Died -= Saw; int kills = rig.Kills - kills0, laid = GroundDrops.I.Laid - laid0; var rows = File.ReadAllLines(Path.Combine(Application.streamingAssetsPath, "Tables/drops.csv")).Select(x => x.Split(',')).Where(x => x.Length >= 6 && x[1].StartsWith("small_")).ToDictionary(x => x[2], x => (int.Parse(x[4]), int.Parse(x[5]))); int wrong = left.Count(x => !rows.TryGetValue(x.item, out var m) || x.n < m.Item1 || x.n > m.Item2);
            Check(wrong == 0 && left.Count > 0, $"IN PLAY: {left.Count} drops from {kills} kills, {wrong} against the table's things and amounts; by its chances about {kills * (1f / 5f + 1f / 15f + 1f / 20f):0.0} are due: {string.Join(", ", left.GroupBy(x => x.item).Select(g => $"{g.Key} {g.Count()} times ({string.Join("+", g.Select(x => x.n))})"))}");
            float off = 0f; foreach (var d in GroundDrops.I.All) off = Mathf.Max(off, spots.Count == 0 ? 99f : spots.Min(s => Vector2.Distance(new Vector2(s.x, s.z), new Vector2(d.Root.position.x, d.Root.position.z))));
            Check(kills > 0 && gun.Hits > hits0, $"IN PLAY: {made} machines of the patrol came in {waves} groups (nearest {nearest:0.0} m), {kills} died by his rifle ({gun.Shots - shots0} rounds, {gun.Hits - hits0} hits)");
            Check(laid > 0 && life.ScrapsDropped == scraps0 && off < 3f, $"IN PLAY: they left {laid} things by the table's own chances ({string.Join(", ", GroundDrops.I.All.Select(d => $"{d.Count} {d.Item}"))} still lying, at most {off:0.0} m from where one died) and {life.ScrapsDropped - scraps0} machine scraps"); Clean();
            for (int f = 0; f < 5; f++) yield return null;
        }

        static readonly string[] five = { "wire", "moving_part", "power_cell", "chip", "lens" };
        // 40 lie 3 to 10 m round him: every light is on (they go out past 12 m)
        static IEnumerator Forty() { Clean(); GroundDrops.S.mostLying = 40; var me = one.Valley.Player.transform.position; for (int i = 0; i < 40; i++) GroundDrops.Lay(five[i % 5], 1, On(me + Dir(i * 137.5f) * (3f + 7f * i / 40f)), rig.Host, Vector3.zero); yield return Wait(2f); }
        static IEnumerator Cost()
        {
            yield return Forty(); int lit = GroundDrops.I.All.Count(d => d.Lamp.enabled); var up = typeof(GroundDrops).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance); var go = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), GroundDrops.I, up);
            var w = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 1000; i++) go(); float ms = (float)w.Elapsed.TotalMilliseconds / 1000f;
            float[] sum = new float[2]; int[] n = new int[2]; for (int r = 0; r < 12; r++) { int s = r % 2; GroundDrops.I.gameObject.SetActive(s == 1); for (int f = 0; f < 60; f++) { yield return Wait(0f); yield return null; if (f < 10) continue; sum[s] += Time.unscaledDeltaTime * 1000f; n[s]++; } } GroundDrops.I.gameObject.SetActive(true);
            Check(lit == 40 && ms < 0.2f, $"the cost of {GroundDrops.I.All.Count} drops lying, {lit} with their light on: {ms:0.000} ms a frame for their own work (limit 0.2, the office's own)"); Say($"  the whole frame without drawing: {sum[0] / n[0]:0.00} ms without them, {sum[1] / n[1]:0.00} ms with them (it wavers more than they cost)"); Clean();
        }

        // ---------------- on the graphics card ----------------
        const int PW = 1920, PH = 1080; static string dir;
        static void Render(string file)
        {
            var cam = one.Valley.Camera.Cam; var rt = RenderTexture.GetTemporary(PW, PH, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(PW, PH, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, PW, PH), 0, 0);
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); tex.Apply(); File.WriteAllBytes(Path.Combine(dir, file), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        // one picture drawn and waited for: the processor's and the card's work together
        static float DrawMs(RenderTexture rt, Texture2D one1)
        {
            var cam = one.Valley.Camera.Cam; var old = cam.targetTexture; cam.targetTexture = rt; var w = System.Diagnostics.Stopwatch.StartNew(); cam.Render(); RenderTexture.active = rt; one1.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); float ms = (float)w.Elapsed.TotalMilliseconds; RenderTexture.active = null; cam.targetTexture = old; return ms;
        }
        static IEnumerator Stills()
        {
            bool dry = SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null; var a = System.Environment.GetCommandLineArgs(); int o = System.Array.IndexOf(a, "-lootOut"); dir = o >= 0 && o + 1 < a.Length ? a[o + 1] : Application.temporaryCachePath; Directory.CreateDirectory(dir); ShaderUtil.allowAsyncCompilation = false;
            Say("FORCED: he is put in place, the clock is set, the drops are laid by code, machines are taken away"); GroundDrops.On = true; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) rig.Remove(k);
            var c = one.DaySettings.clock; float day = DayClock.DayS(c), night = DayClock.NightS(c); void Ten() => one.Clock.Set(day + 3f / 12f * night); Ten(); var ns = Object.FindAnyObjectByType<NightScene>(); if (ns) ns.Settings.duskCalmMin = 0f; yield return Wait(40f); Ten(); yield return Wait(1f);
            var wood = Object.FindAnyObjectByType<WoodFireRig>(); var home = one.Valley.Player.transform.position; Vector3 at = home; float deg = -1f; var g = rig.Host.Ground;
            bool Open(Vector3 p) => g.Contains(p.x, p.z) && !Physics.CheckCapsule(p + Vector3.up * 0.7f, p + Vector3.up * 1.6f, 0.4f, ~0, QueryTriggerInteraction.Ignore);
            bool Clear(Vector3 p, float d) { for (int i = 1; i <= 14; i++) { var q = On(p + Dir(d) * i); if (!Open(q) || Mathf.Abs(q.y - p.y) > 0.12f * i) return false; } if (Physics.Raycast(p + Vector3.up * 1.7f, -Dir(d), 3f, ~0, QueryTriggerInteraction.Ignore)) return false;
                foreach (float side in new[] { 0.3f, 2.4f }) { Vector3 eye = p + Vector3.up * 1.7f, end = On(p + Dir(d) * 30f + Dir(d + 90f) * side) + Vector3.up * 0.25f; if (!g.Contains(end.x, end.z) || Physics.Linecast(eye + Dir(d), end, ~0, QueryTriggerInteraction.Ignore)) return false; for (int i = 1; i < 30; i++) { var q = Vector3.Lerp(eye, end, i / 30f); if (g.SurfaceHeight(q.x, q.z) > q.y - 0.05f) return false; } } return true; }
            for (int r = 2; r < 14 && deg < 0f; r++) for (int b = 0; b < 16 && deg < 0f; b++) { var q = On(home + Dir(b * 22.5f) * r * 5f); if (!Open(q) || wood && wood.W != null && wood.W.Groups.Any(x => x.Kw > 3f && (x.At - q).magnitude < 25f)) continue; for (int d = 0; d < 12; d++) if (Clear(q, d * 30f)) { at = q; deg = d * 30f; break; } }
            Check(deg >= 0f, "an open place far from every fire"); if (deg < 0f) yield break;
            float thinnest = 99f, near = 0f, faintest = 9f;
            foreach (float m in new[] { 5f, 12f, 28f, 30f })
            {
                Clean(); one.Move.Place(at, deg); yield return Wait(1f); var f = Dir(deg); var rt = Dir(deg + 90f); GroundDrops.Lay("wire", 3, On(at + f * m + rt * (m > 5f ? 0.4f : 0.3f)), rig.Host, Vector3.zero); GroundDrops.Lay("chip", 1, On(at + f * m + rt * (m > 5f ? 2.4f : 1.7f)), rig.Host, Vector3.zero); GroundDrops.Lay("chip", 1, On(at + f * m + rt * (m > 5f ? 1.4f : 1f)), rig.Host, Vector3.zero); yield return Wait(1.5f);
                yield return Look(On(at + f * m + rt) + Vector3.up * 0.3f); Time.timeScale = 0f; for (int i = 0; i < 4; i++) yield return null;
                var cam = one.Valley.Camera.Cam; string where = string.Join(", ", GroundDrops.I.All.Select(d => { var v = cam.WorldToViewportPoint(d.Root.position); return $"{d.Item} {(d.Root.position - cam.transform.position).magnitude:0.0} m from the camera at {v.x * 100f:0} % across, {v.y * 100f:0} % up, light {(d.Lamp.enabled ? "on" : "off")}"; }));
                foreach (var d in GroundDrops.I.All) { float w = d.Glint.transform.lossyScale.x /* a ball 1 m wide, scaled; its bounds grow as the drop turns */, away = Vector3.Dot(d.Glint.transform.position - cam.transform.position, cam.transform.forward), px = w / away * PH / (2f * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad)); thinnest = Mathf.Min(thinnest, px); if (m < 6f) near = Mathf.Max(near, w); var b = new MaterialPropertyBlock(); d.Glint.GetPropertyBlock(b); faintest = Mathf.Min(faintest, d.Glint.enabled ? b.GetColor("_Color").a : 0f); Say($"  the glint of the {d.Item} at {m:0} m from him: {w:0.000} m across, {px:0.0} pixels of {PH}, {(d.Glint.enabled ? b.GetColor("_Color").a * 100f : 0f):0} % strong"); }
                foreach (var d in GroundDrops.I.All) { float share = d.Core.enabled ? d.Core.transform.localScale.x : 0f; string want = m < 6f ? "all colour" : m < 13f ? "a small white core" : "a white core with its colour as the rim"; Check(m < 6f ? share == 0f : m < 13f ? share > 0f && share < 0.5f : Mathf.Abs(share - GroundDrops.S.glintCore) < 0.01f, $"{m:0} m, {d.Item}: {want} ({share * 100f:0} % of its width)"); }
                Check(Lie() == 3, $"{m:0} m: {where}; his clock {one.Clock.Face}, {one.Snow.Weather.Kind}, fog {one.Snow.Weather.Fog}"); if (!dry) Render($"7_drops_{m:00}_m.png");
                Time.timeScale = 1f;
            }
            Check(near > 0.069f && near < 0.071f, $"near him the glint is its real size: {near:0.000} m at 5 m"); Check(thinnest >= 2.9f, $"never under about 3 pixels wide at {PH} lines, at 5, 12, 28 and 30 m from him (thinnest {thinnest:0.00})"); Check(faintest >= 0.5f, $"and never fainter than half, twinkle and all, out to 30 m (faintest {faintest * 100f:0} %)");
            {   // planted fault: the least width at 0, as before
                float keep = GroundDrops.S.glintPx; GroundDrops.S.glintPx = 0f; yield return null; yield return null; var c0 = one.Valley.Camera.Cam; float px0 = 99f; foreach (var d in GroundDrops.I.All) px0 = Mathf.Min(px0, d.Glint.transform.lossyScale.x / Vector3.Dot(d.Glint.transform.position - c0.transform.position, c0.transform.forward) * PH / (2f * Mathf.Tan(c0.fieldOfView * 0.5f * Mathf.Deg2Rad))); GroundDrops.S.glintPx = keep; Check(px0 < 2.9f, $"  planted fault: with loot.glint_min_px at 0 the same question fails ({px0:0.00} pixels at 30 m)");
            }
            // forty after a fight, from a way off: they lie 14 to 30 m before him, 9 m to each side; three strengths at the far end
            Clean(); var seed = new System.Random(5); for (int i = 0; i < 40; i++) GroundDrops.Lay(five[i % 5], 1, On(at + Dir(deg) * (14f + 16f * (float)seed.NextDouble()) + Dir(deg + 90f) * (18f * (float)seed.NextDouble() - 9f)), rig.Host, Vector3.zero); yield return Wait(2f); yield return Look(On(at + Dir(deg) * 20f) + Vector3.up * 0.3f); Time.timeScale = 0f;
            { float keep = GroundDrops.S.glintFar; foreach (float far in new[] { 1f, 0.7f, 0.4f }) { GroundDrops.S.glintFar = far; for (int i = 0; i < 4; i++) yield return null; if (!dry) Render($"7_drops_forty_far_strength_{far:0.0}.png"); } GroundDrops.S.glintFar = keep; } Time.timeScale = 1f;
            yield return Forty(); yield return Look(On(at + Dir(deg) * 6f)); Time.timeScale = 0f; for (int i = 0; i < 4; i++) yield return null;
            if (!dry)
            {
                Render("7_drops_forty.png"); var t = RenderTexture.GetTemporary(PW, PH, 24); var px = new Texture2D(1, 1, TextureFormat.RGB24, false); var got = new[] { new List<float>(), new List<float>() };
                for (int r = 0; r < 10; r++) { GroundDrops.I.gameObject.SetActive(r % 2 == 1); yield return null; yield return null; for (int i = 0; i < 40; i++) { float ms = DrawMs(t, px); if (i >= 5) got[r % 2].Add(ms); } }
                GroundDrops.I.gameObject.SetActive(true); RenderTexture.ReleaseTemporary(t); foreach (var l in got) l.Sort(); float A(int s) => got[s][got[s].Count / 2]; Say($"  one 1920 x 1080 picture drawn and waited for: {A(0):0.00} ms without the 40 drops, {A(1):0.00} ms with them (middle values of {got[0].Count} each)");
            }
            Time.timeScale = 1f; Clean(); GroundDrops.On = false;
        }
    }
}
