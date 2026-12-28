// LAND-12K-HARD-1 (office side session): the land's check sums inside Unity, the same sums the test program outside Unity prints.
// Nothing is saved: the land asset's switch is set in memory for the run and put back.
//   -executeMethod GE.Survival.Terrain.EditorTools.FableLandCheck.RunAndQuit -flcOut <file> [-flcSeeds 1,2,3] [-flcModes off,on] [-flcDump <folder for raw height grids>]
using System; using System.IO; using UnityEditor; using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    public static class FableLandCheck
    {
        static ulong Fnv(float[] a) { ulong h = 1469598103934665603UL; var b = new byte[a.Length * 4]; Buffer.BlockCopy(a, 0, b, 0, b.Length); for (int i = 0; i < b.Length; i += 4) { h ^= (ulong)BitConverter.ToUInt32(b, i); h *= 1099511628211UL; } return h; }
        static ulong Fnv(int[] a) { ulong h = 1469598103934665603UL; for (int i = 0; i < a.Length; i++) { h ^= (ulong)(uint)a[i]; h *= 1099511628211UL; } return h; }
        static void Dump(string f, float[] a) { var b = new byte[a.Length * 4]; Buffer.BlockCopy(a, 0, b, 0, b.Length); File.WriteAllBytes(f, b); }
        static string Arg(string n) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            string file = Path.GetFullPath(Arg("-flcOut")); Directory.CreateDirectory(Path.GetDirectoryName(file)); int bad = 0;
            try
            {
                TerrainSettings land = null; foreach (var g in AssetDatabase.FindAssets("t:TerrainSettings")) { var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(AssetDatabase.GUIDToAssetPath(g)); if (t && AssetDatabase.GUIDToAssetPath(g).EndsWith("LoopTerrainSettings.asset")) land = t; }
                File.AppendAllText(file, $"# Unity {Application.unityVersion}, code optimisation {UnityEditor.Compilation.CompilationPipeline.codeOptimization}, land asset {AssetDatabase.GetAssetPath(land)}\n");
                foreach (var mode in (Arg("-flcModes") ?? "off,on").Split(',')) foreach (var ss in (Arg("-flcSeeds") ?? "1,2,3,4,5,6,7,8").Split(','))
                {
                    int seed = int.Parse(ss); var v = land.shape.valley; v.land12k = mode == "on"; // in memory only: the asset is never saved, and the switch is put back below
                    var w = System.Diagnostics.Stopwatch.StartNew(); var m = new ValleyMap(seed, v); double all = w.Elapsed.TotalMilliseconds; var net = m.Net;
                    w.Restart(); int nn = 1024; var near = new float[nn * nn]; var wat = new float[nn * nn];
                    for (int j = 0; j < nn; j++) for (int i = 0; i < nn; i++) { float x = i - 512 + 0.5f, z = j - 512 + 0.5f; near[j * nn + i] = m.Height(x, z); wat[j * nn + i] = m.WaterLevel(x, z); }
                    double hs = w.Elapsed.TotalMilliseconds; var subs = new int[nn * nn / 16]; for (int j = 0; j < nn / 4; j++) for (int i = 0; i < nn / 4; i++) subs[j * (nn / 4) + i] = (int)m.Sub(i * 4 - 510f, j * 4 - 510f);
                    float W = net.S.worldM; int fn = (int)(W / 16f); var far = new float[fn * fn]; float ox = m.SpawnM.x, oz = m.SpawnM.y;
                    for (int j = 0; j < fn; j++) for (int i = 0; i < fn; i++) far[j * fn + i] = m.Height(i * 16f + 8f - ox, j * 16f + 8f - oz);
                    var ts = new TerrainShape { valley = v }; var gen = new TerrainGen(seed, ts, m) { Scale = mode == "on" ? 1f : 0.75f, KeepFloorM = 0f }; int gn = 512; var gh = new float[gn * gn]; for (int j = 0; j < gn; j++) for (int i = 0; i < gn; i++) gh[j * gn + i] = gen.Height(i * 2 - 511f, j * 2 - 511f);
                    string line = $"Unity\t{mode}\tseed {seed}\tnetH {net.Fingerprint()}\tnetWater {Fnv(net.Water)}\tnetArea {Fnv(net.Area)}\tnetRecv {Fnv(net.Recv)}\tmapNear {Fnv(near)}\tmapWater {Fnv(wat)}\tmapFar {Fnv(far)}\tgame {Fnv(gh)}\tsubs {Fnv(subs)}\tspawn {m.SpawnM.x:R},{m.SpawnM.y:R}\tN {net.N}\ttries {net.Tries}\tnet {net.BuildMs:F0} ms\tmap {all:F0} ms\tsample {hs / (nn * nn) * 1000:F2} us";
                    File.AppendAllText(file, line + "\n"); Debug.Log("FLC " + line); v.land12k = false;
                    string dd = Arg("-flcDump"); if (dd != null) { Directory.CreateDirectory(dd); string p = Path.Combine(dd, $"{mode}_s{seed}_"); Dump(p + "near.f32", near); Dump(p + "water.f32", wat); Dump(p + "far.f32", far); Dump(p + "game.f32", gh); }
                }
            }
            catch (Exception e) { bad = 1; File.AppendAllText(file, "EXCEPTION " + e + "\n"); }
            EditorApplication.Exit(bad);
        }
    }
}
