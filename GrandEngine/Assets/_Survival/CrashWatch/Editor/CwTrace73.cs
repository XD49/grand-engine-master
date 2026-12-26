using System;
using System.Globalization;
using System.IO;
using System.Text;
using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace GE.Survival.OfficeRetest5
{
    // OFFICE-RETEST-5 (the Lead, 12-26, the lake, point 3): cw30's way, logged. With CW_TRACE set to a file path, every 0.25 s of play
    // the walker's place, the water under him (live and as born), the ice and wet go to that file. It reads only; it moves nothing.
    [InitializeOnLoad]
    public static class CwTrace73
    {
        static readonly string path = Environment.GetEnvironmentVariable("CW_TRACE");
        static readonly CultureInfo I = CultureInfo.InvariantCulture;
        static OneRig O; static TerrainGen G; static double next, look; static readonly StringBuilder buf = new StringBuilder();
        static CwTrace73()
        {
            if (string.IsNullOrEmpty(path)) return;
            if (!File.Exists(path)) File.WriteAllText(path, "t,x,y,z,waterHere,liveDepth,liveIce,bornDepth,bornIce,wet,move_y,focus\n");
            EditorApplication.update += Tick;
        }
        static string N(float v) => v.ToString("0.###", I);
        static void Tick()
        {
            if (!EditorApplication.isPlaying) { Flush(); O = null; return; }
            double now = EditorApplication.timeSinceStartup;
            if (!O || G == null) { if (now < look) return; look = now + 1; O = Object.FindAnyObjectByType<OneRig>(); var t = Object.FindAnyObjectByType<GE.Survival.Terrain.TerrainOne>(); G = t ? t.Gen : null; return; }
            if (now < next || !O.Ready || O.Valley == null || !O.Valley.Player) return;
            next = now + 0.25;
            var w = O.Valley.Player; var p = w.transform.position;
            float ld = w.Ground is IWaterGround wg ? wg.WaterDepth(p.x, p.z) : -1f, li = O.Valley.Ground != null ? O.Valley.Ground.IceThickness(p.x, p.z) : -1f;
            float lv = G.WaterLevel(p.x, p.z, out var bi, out _), bd = lv == GroundData.NoWater ? 0f : Mathf.Max(0f, lv - G.Height(p.x, p.z));
            var f = EditorWindow.focusedWindow;
            buf.Append(N(Time.time)).Append(',').Append(N(p.x)).Append(',').Append(N(p.y)).Append(',').Append(N(p.z)).Append(',').Append(N(w.WaterHere)).Append(',').Append(N(ld)).Append(',').Append(N(li)).Append(',')
               .Append(N(bd)).Append(',').Append(N(bi)).Append(',').Append(N(w.Wet)).Append(',').Append(N(w.Move.y)).Append(',').Append(f ? f.GetType().Name : "none").Append('\n');
            if (buf.Length > 4000) Flush();
        }
        static void Flush() { if (buf.Length == 0) return; File.AppendAllText(path, buf.ToString()); buf.Clear(); }
    }
}
