using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Core.EditorTools
{
    // PART-REDRAW: runs beside any gate in any scene. GROUND_AUDIT=<file>: every fourth frame each kept ground piece is worked out whole again and compared with what is
    // drawn; the worst goes into the file at the end of each Play. GROUND_OLD=1: whole pieces, the old way. Without either it does nothing.
    [InitializeOnLoad]
    static class GroundAudit
    {
        static readonly string file = System.Environment.GetEnvironmentVariable("GROUND_AUDIT");
        static readonly bool old = System.Environment.GetEnvironmentVariable("GROUND_OLD") == "1";
        const float DriftStepM = 0.01f; // SnowField changes the snow quietly and marks a cell once it has moved this far (DriftSettings.writeStep): until then no way of drawing shows it
        static int frame, seen, over, quads, rebuilds, parts, plays; static float gap, cover; static string first; static GroundChunks.KeptWorst worst = new GroundChunks.KeptWorst();

        static GroundAudit()
        {
            if (string.IsNullOrEmpty(file) && !old) return;
            EditorApplication.playModeStateChanged += s =>
            {
                if (s == PlayModeStateChange.EnteredPlayMode) { seen = over = quads = rebuilds = parts = 0; gap = cover = 0f; first = null; worst = new GroundChunks.KeptWorst(); }
                if (s == PlayModeStateChange.ExitingPlayMode) Write();
            };
            EditorApplication.update += Tick;
            EditorApplication.quitting += () => { if (EditorApplication.isPlaying) Write(); };
        }
        static void Tick()
        {
            if (!EditorApplication.isPlaying) return;
            if (old) GroundChunks.WholePieces = true;
            if (string.IsNullOrEmpty(file) || Time.frameCount == frame) return;
            frame = Time.frameCount; int r = 0, p = 0;
            foreach (var c in Object.FindObjectsByType<GroundChunks>())
            {
                r += c.Rebuilds; p += c.PartRebuilds; if (frame % 4 != 0) continue;
                seen += c.CompareKept(out float g, out int o, out int q, out float cv, DriftStepM, worst);
                gap = Mathf.Max(gap, g); over += o; quads += q; cover = Mathf.Max(cover, cv);
                if (o > 0 && first == null) first = $"first at frame {frame}: {o} points, {g * 1000f:0.0} mm, focus {c.Focus}";
            }
            rebuilds = Mathf.Max(rebuilds, r); parts = Mathf.Max(parts, p);
        }
        static string Where() => $" | worst height was {worst.GapAt:0.0} m from him, allowed there {worst.GapLimit * 1000f:0.0} mm; worst cover {worst.CoverAt:0.0} m from him, allowed there {worst.CoverLimit:0.000}, points past it {worst.CoverOver}; " +
            $"quads split otherwise: worst middle {worst.Quad * 1000f:0.0} mm, {worst.QuadAt:0.0} m from him, allowed there {worst.QuadLimit * 1000f:0.0} mm, quads past it {worst.QuadOver}";
        static void Write()
        {
            if (string.IsNullOrEmpty(file)) return;
            File.AppendAllText(file, $"Play {++plays} ({UnityEngine.SceneManagement.SceneManager.GetActiveScene().name}{(old ? ", old way" : "")}): {rebuilds} redraws, {parts} of them in part; {seen} pieces compared, " +
                $"worst height {gap * 1000f:0.00} mm, points past the threshold and the drift's 10 mm: {over}, quads split otherwise {quads}, worst cover {cover:0.000}{Where()}{(first == null ? "" : "; " + first)}\n");
        }
    }
}
