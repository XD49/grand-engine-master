using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.WeatherLook;
using UnityEngine;

namespace GE.Survival.Searcher.EditorTools
{
    // ROOF-FLAKES-1's check in the director's own world, on the searcher gate's frame: -executeMethod GE.Survival.Searcher.EditorTools.SearcherGate.RunAndQuit -seaOut <folder> -seaRoof -mySwitches <csv with snow.roof_flakes,1>
    // He stands under the roof nearest to where he wakes, snow falling; the same frozen moment is drawn twice, without the roof map and with it: whatever differs is flakes that were under a roof.
    public static partial class SearcherGate
    {
        static readonly bool roofRun = Has("-seaRoof");
        static IEnumerator RoofRun()
        {
            NoFalls(); var rf = Object.FindAnyObjectByType<RoofFlakes>(); Check(RoofFlakes.On && rf, "ON: the switch is read"); yield return Until(() => rf && rf.Map != null && rf.Map.Looked > 3 * RoofMap.N * RoofMap.N, 30f); if (!rf || rf.Map == null) { Check(false, "the roof map is made"); yield break; }
            var me = Him.position; float best = 1e9f; var spot = Vector3.zero; for (float x = -18f; x <= 18f; x += 0.5f) for (float z = -18f; z <= 18f; z += 0.5f) { int ok = 0; for (int k = 0; k < 9; k++) { float a = me.x + x + (k % 3 - 1), b = me.z + z + (k / 3 - 1), t = rf.Map.TopAt(a, b); if (t > cw.GroundY(a, b) + 2.2f) ok++; } float d = x * x + z * z; if (ok == 9 && d < best) { best = d; spot = new Vector3(me.x + x, 0f, me.z + z); } }
            Check(best < 1e9f, $"a roof within 18 m of where he wakes: {Mathf.Sqrt(best):0.0} m off, its top {rf.Map.TopAt(spot.x, spot.z) - cw.GroundY(spot.x, spot.z):0.0} m over the ground; {rf.Map.Under} of {RoofMap.N * RoofMap.N} places have something over them"); if (best >= 1e9f) yield break;
            SnowIntensity.ForceFallCmH = 6f; Say("  FORCED: 6 cm of snow an hour; the place, the hour and the camera");
            foreach (bool night in new[] { false, true })
            {
                Clock(night); Put(spot, 0f); yield return Wait(6f); float y = Mathf.Max(cw.GroundY(spot.x, spot.z), cw.FloorTop(spot.x, spot.z)); var eye = new Vector3(spot.x, y + 1.6f, spot.z); string n = night ? "night" : "day";
                long t0 = rf.Map.Ticks; int f0 = Time.frameCount; yield return Wait(2f); Say($"  {n}: the map's looks take {(rf.Map.Ticks - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency / Mathf.Max(1, Time.frameCount - f0):0.000} ms a frame (this PC, not a timing run)");
                if (!night)
                {
                    // by day next to no snow falls in this world: the same flakes are thrown in by hand, so that the roof has something to hide
                    var st = Object.FindObjectsByType<SnowStreaks>(FindObjectsSortMode.None); foreach (var s in st) { if (!s.Ps.isPlaying) s.Ps.Play(); s.Ps.Emit(2000); } yield return Wait(0.3f); foreach (var s in st) s.R.enabled = true; Say($"  FORCED: {n}: 2000 flakes thrown into each of {st.Length} snow layers and drawn");
                }
                int all = 0, under = 0; foreach (var s in Object.FindObjectsByType<SnowStreaks>(FindObjectsSortMode.None)) { var ps = new ParticleSystem.Particle[s.Ps.particleCount]; int c = s.Ps.GetParticles(ps); for (int i = 0; i < c; i++) { var p = ps[i].position; all++; if (p.y < rf.Map.TopAt(p.x, p.z) && p.y > cw.GroundY(p.x, p.z)) under++; } } Say($"  {n}: {all} flakes alive, {under} of them under a roof"); Check(under > 0, $"{n}: there are flakes under the roof to hide (else the case proves nothing)");
                for (int k = 0; k < 2; k++) { var look = Quaternion.Euler(4f, k * 90f, 0f) * Vector3.forward; RoofPair($"{n}_{(k == 0 ? "north" : "east")}", eye, look, rf, true); }
                var far = eye + new Vector3(0f, 1f, -14f); far.y = Mathf.Max(far.y, cw.GroundY(far.x, far.z) + 1.6f); RoofPair($"{n}_from_outside", far, eye - far, rf, false);
            }
            SnowIntensity.ForceFallCmH = -1f; RoofFlakes.On = false; yield return null; yield return null; Check(rf.Map == null && Shader.GetGlobalVector("_GE_RoofM") == Vector4.zero, "switched off in play: the map is gone and the shader told");
        }
        static void RoofPair(string n, Vector3 at, Vector3 dir, RoofFlakes rf, bool inside)
        {
            var fc = T.Camera; var cam = fc ? fc.Cam : Camera.main; var p0 = cam.transform.position; var r0 = cam.transform.rotation; bool was = fc && fc.enabled; if (fc) fc.enabled = false; cam.transform.SetPositionAndRotation(at, Quaternion.LookRotation(dir)); var hid = new List<Renderer>(); foreach (var r in Him.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; hid.Add(r); }
            Shader.SetGlobalVector("_GE_RoofM", Vector4.zero); var a = Shoot(cam, $"{n}_1_off"); var a2 = Shoot(cam, null); rf.Map.Show(); var b = Shoot(cam, $"{n}_2_on"); int diff = 0, noise = 0; for (int i = 0; i < a.Length; i++) { if (Apart(a[i], b[i]) > 6) diff++; if (Apart(a[i], a2[i]) > 6) noise++; }
            foreach (var r in hid) r.enabled = true; cam.transform.SetPositionAndRotation(p0, r0); if (fc) fc.enabled = was; string say = $"{n}: {diff} of {a.Length} points of the picture differ with the roof map (the same picture drawn twice: {noise})"; if (inside) Check(diff > 20 * (noise + 1), say); else Say("  " + say);
        }
        static int Apart(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b);
        static Color32[] Shoot(Camera cam, string name)
        {
            var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            if (name != null) File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG()); var c = tex.GetPixels32(); Object.DestroyImmediate(tex); return c;
        }
    }
}
