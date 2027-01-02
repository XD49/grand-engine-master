using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.Shepherd.Room.EditorTools
{
    /// <summary>A camera beside a walker that writes numbered frames (every one the game draws; the run goes at a fixed step)</summary>
    public sealed class WalkFilm
    {
        readonly string dir; readonly int w, h; Camera cam; RenderTexture rt; Texture2D tx; public int Frames { get; private set; } public float Fov = 46f, Soft = 2.5f; Vector3 at, look; bool set;
        public WalkFilm(string folder, int width = 960, int height = 540) { dir = Path.GetFullPath(folder); w = width; h = height; Directory.CreateDirectory(dir); foreach (var f in Directory.GetFiles(dir, "f*.jpg")) File.Delete(f); }
        /// <summary>Once a frame: what was drawn last frame is written, then the camera goes to its next place</summary>
        public void Tick(Vector3 from, Vector3 to)
        {
            if (!cam)
            {
                rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); tx = new Texture2D(w, h, TextureFormat.RGB24, false); cam = new GameObject("film camera").AddComponent<Camera>(); cam.CopyFrom(Camera.main); { var a = cam.gameObject.AddComponent<UniversalAdditionalCameraData>(); var b = Camera.main.GetUniversalAdditionalCameraData(); a.renderPostProcessing = true; a.volumeLayerMask = b.volumeLayerMask; a.volumeTrigger = b.volumeTrigger; a.antialiasing = b.antialiasing; cam.allowHDR = true; } cam.targetTexture = rt; cam.fieldOfView = Fov; cam.depth = -60;
            }
            else { var was = RenderTexture.active; RenderTexture.active = rt; tx.ReadPixels(new Rect(0, 0, w, h), 0, 0); tx.Apply(); RenderTexture.active = was; File.WriteAllBytes(Path.Combine(dir, $"f{Frames++:00000}.jpg"), tx.EncodeToJPG(88)); }
            if (!set) { set = true; at = from; look = to; } float k = 1f - Mathf.Exp(-Time.deltaTime * Soft); at = Vector3.Lerp(at, from, k); look = Vector3.Lerp(look, to, k); cam.transform.position = at; cam.transform.LookAt(look);
        }
        public void End() { if (cam) UnityEngine.Object.Destroy(cam.gameObject); if (rt) rt.Release(); cam = null; set = false; }
    }

    /// <summary>What a walk over the land shows, in numbers</summary>
    public sealed class WalkWatch
    {
        readonly ShepherdDriver d; readonly Func<float, float, float> surface; Vector3 was, mark; float markT, t0; bool on;
        public float M, WorstOff, MeanOff, WorstTilt, StuckS, HighStep, LowY = 1e9f, HighY = -1e9f, WorstShort, FastestRise, WorstSink; int n; readonly float[] foot = new float[2]; readonly bool[] air = { true, true }; float endHigh, endLow, edgeS, flyS, dragS; int fell, clear; bool hooked;
        public WalkWatch(ShepherdDriver driver, Func<float, float, float> land) { d = driver; surface = land; }
        public float Seconds => Time.time - t0;
        public void Tick(float dt)
        {
            var at = d.Squad.At; var L = d.Crane.Legs; if (!on) { on = true; was = mark = at; t0 = Time.time; foot[0] = foot[1] = float.NaN; }
            M += new Vector2(at.x - was.x, at.z - was.z).magnitude; var body = d.Crane.transform; FastestRise = Mathf.Max(FastestRise, Mathf.Abs(body.position.y - lastY) / Mathf.Max(dt, 1e-4f) * (n > 0 ? 1f : 0f)); lastY = body.position.y; was = at;
            if (!hooked) { hooked = true; d.Crane.StaffFell += (p, ms) => fell++; } if (d.Crane.Drags) Staff1(dt, at);
            for (int i = 0; i < 2; i++) { bool a = L.InAir(i); if (air[i] && !a) { float y = L.Sole(i).y; if (!float.IsNaN(foot[i])) HighStep = Mathf.Max(HighStep, Mathf.Abs(y - foot[1 - i])); foot[i] = y; } air[i] = a; if (!a) WorstSink = Mathf.Max(WorstSink, surface(L.Sole(i).x, L.Sole(i).z) - L.Sole(i).y); }
            if (L.OffGround > WorstOff) { WorstOff = L.OffGround; if (WorstOff > 0.05f) Note($"a standing sole {WorstOff:0.00} m off, soles at {L.Sole(0)} {L.Sole(1)}", at); } MeanOff += L.OffGround; n++; WorstShort = Mathf.Max(WorstShort, L.TooShort); LowY = Mathf.Min(LowY, at.y); HighY = Mathf.Max(HighY, at.y); WorstTilt = Mathf.Max(WorstTilt, Vector3.Angle(body.up, Vector3.up));
            if (d.Squad.State == ShepherdState.Walks && !d.Walk.Held) { markT += dt; if (new Vector2(at.x - mark.x, at.z - mark.z).magnitude > 0.3f) { mark = at; markT = 0f; } StuckS = Mathf.Max(StuckS, markT); } else { markT = 0f; mark = at; }
        }
        // the shaft against the land, read again here on its own (not the sums that set it): every 0.1 m from a third of it to its end
        void Staff1(float dt, Vector3 at)
        {
            dragS += dt; if (d.Crane.OnEdge) edgeS += dt; var h = d.Crane.StaffHand; var e = d.Crane.StaffEnd; float gap = 9f, where = 0f; for (int i = 20; i <= 60; i++) { var p = Vector3.Lerp(h, e, i / 60f); float g = d.Feel.Under(p + Vector3.up * 0.02f, 0.45f) - (Sink != null ? Sink(p) : 0f), o = p.y - 0.05f - g; if (o < gap) { gap = o; where = i / 10f; } }
            bool rests = !d.Crane.StaffFalls; int nowClear = rests && gap > 0.05f ? clear + 1 : 0; clear = nowClear; if (rests && (gap <= 0.05f || clear > 1) && gap > endHigh) { endHigh = gap; Note($"staff {gap:0.00} m over the land", at); } if (gap < endLow) { endLow = gap; Note($"staff {-gap:0.00} m in the land, {where:0.0} m out", at); } if (gap < -0.05f) flyS += dt; if (!d.Crane.StaffFalls && gap > 0.05f) offS += dt; if (d.Crane.StaffFalls) fallS += dt;
        }
        public Func<Vector3, float> Sink; float offS, fallS, noteT = -9f; void Note(string s, Vector3 at) { if (Time.time - noteT < 0.1f) return; noteT = Time.time; Debug.Log($"WATCH {Time.time - t0:0.00} s, frame {n}, at {at.x:0.0} {at.y:0.00} {at.z:0.0}: {s}"); }
        public float EndHigh => endHigh; public float EndLow => endLow; public string Staff => $"staff: dragged {dragS:0} s ({edgeS:0.0} s of it on an edge, {fallS:0.0} s falling off one, {fell} landings); never more than {endHigh:0.00} m clear of the land while it rests ({offS:0.0} s over 5 cm), never more than {-endLow:0.00} m into it ({flyS:0.0} s over 5 cm)";
        float lastY;
        public string Say => $"{M:0.0} m in {Seconds:0} s ({M / Mathf.Max(0.1f, Seconds):0.00} m/s), ground from {LowY:0.0} to {HighY:0.0}; standing sole off the ground at most {WorstOff:0.00} m, mean {MeanOff / Mathf.Max(1, n):0.000}; snow over a sole at most {WorstSink:0.00} m; step between feet at most {HighStep:0.00} m; body rises at most {FastestRise:0.0} m/s; longest without moving while walking {StuckS:0.0} s; leg too short by {WorstShort:0.00} m";
    }
}
