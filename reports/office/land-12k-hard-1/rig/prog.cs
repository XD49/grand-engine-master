// LAND-12K-HARD-1: the game's ValleyNet + ValleyMap outside Unity, one check sum per stage, optional raw dumps.
// prog <LoopTerrainSettings.asset> <off|on> <dumpdir or -> <seeds...>
using System; using System.IO; using System.Globalization; using System.Collections.Generic; using GE.Survival.Terrain; using UnityEngine;
static class P { static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
  static ulong Fnv(float[] a) { ulong h = 1469598103934665603UL; var b = new byte[a.Length * 4]; Buffer.BlockCopy(a, 0, b, 0, b.Length); for (int i = 0; i < b.Length; i += 4) { h ^= (ulong)BitConverter.ToUInt32(b, i); h *= 1099511628211UL; } return h; }
  static ulong Fnv(int[] a) { ulong h = 1469598103934665603UL; for (int i = 0; i < a.Length; i++) { h ^= (ulong)(uint)a[i]; h *= 1099511628211UL; } return h; }
  static void Dump(string dir, string name, float[] a) { if (dir == "-") return; var b = new byte[a.Length * 4]; Buffer.BlockCopy(a, 0, b, 0, b.Length); File.WriteAllBytes(Path.Combine(dir, name), b); }
  public static ValleyShape Shape(string asset) { var v = new ValleyShape(); bool on = false;
      foreach (var l in File.ReadAllLines(asset)) { if (l == "    valley:") { on = true; continue; } if (!on) continue; if (!l.StartsWith("      ")) break; if (l[6] == ' ' || l[6] == '-') continue;
        int c = l.IndexOf(':'); string q = l.Substring(c + 1).Trim(); var f = typeof(ValleyShape).GetField(l.Substring(6, c - 6)); if (f == null || q == "") continue;
        if (f.FieldType == typeof(float)) f.SetValue(v, F(q)); else if (f.FieldType == typeof(int)) f.SetValue(v, int.Parse(q)); else if (f.FieldType == typeof(bool)) f.SetValue(v, q == "1"); else if (f.FieldType == typeof(Vector2)) { var p = q.Trim('{', '}').Split(','); f.SetValue(v, new Vector2(F(p[0].Split(':')[1]), F(p[1].Split(':')[1]))); } }
      v.netJson = ""; return v; }
  static void Main(string[] a) {
    string mode = a[1], dir = a[2]; string rt = Type.GetType("Mono.Runtime") != null ? "Mono" : ".NET";
    for (int k = 3; k < a.Length; k++) {
      var v = Shape(a[0]); int seed = int.Parse(a[k]); Prog2.Switch(v, mode == "on");
      var w = System.Diagnostics.Stopwatch.StartNew(); var m = new ValleyMap(seed, v); double all = w.Elapsed.TotalMilliseconds; var net = m.Net;
      // the map's heights: near (1 m over 1024 m round the start) and far (16 m over the whole net square), and water
      w.Restart(); int nn = 1024; var near = new float[nn * nn]; var wat = new float[nn * nn];
      for (int j = 0; j < nn; j++) for (int i = 0; i < nn; i++) { float x = i - 512 + 0.5f, z = j - 512 + 0.5f; near[j * nn + i] = m.Height(x, z); wat[j * nn + i] = m.WaterLevel(x, z); }
      double hs = w.Elapsed.TotalMilliseconds; var subs = new int[nn * nn / 16]; for (int j = 0; j < nn / 4; j++) for (int i = 0; i < nn / 4; i++) subs[j * (nn / 4) + i] = (int)m.Sub(i * 4 - 510f, j * 4 - 510f);
      float W = net.S.worldM; int fn = (int)(W / 16f); var far = new float[fn * fn]; float ox = Prog2.OriginX(m), oz = Prog2.OriginZ(m);
      for (int j = 0; j < fn; j++) for (int i = 0; i < fn; i++) far[j * fn + i] = m.Height(i * 16f + 8f - ox, j * 16f + 8f - oz);
      // the game's own ground: TerrainGen over the map, at the scale the game uses (0.75 today, 1 on the 12 km land), 2 m apart over 1024 m
      var ts = new TerrainShape { valley = v }; var gen = new TerrainGen(seed, ts, m) { Scale = mode == "on" ? 1f : 0.75f, KeepFloorM = 0f }; int gn = 512; var gh = new float[gn * gn]; for (int j = 0; j < gn; j++) for (int i = 0; i < gn; i++) gh[j * gn + i] = gen.Height(i * 2 - 511f, j * 2 - 511f);
      string tag = $"{rt}\t{mode}\tseed {seed}";
      Console.WriteLine($"{tag}\tnetH {net.Fingerprint()}\tnetWater {Fnv(net.Water)}\tnetArea {Fnv(net.Area)}\tnetRecv {Fnv(net.Recv)}\tmapNear {Fnv(near)}\tmapWater {Fnv(wat)}\tmapFar {Fnv(far)}\tgame {Fnv(gh)}\tsubs {Fnv(subs)}\tspawn {m.SpawnM.x:R},{m.SpawnM.y:R}\tN {net.N}\ttries {net.Tries}\tnet {net.BuildMs:F0} ms\tmap {all:F0} ms\tsample {hs / (nn * nn) * 1000:F2} us");
      if (dir != "-") { string p = $"{mode}_s{seed}_"; Dump(dir, p + "netH.f32", net.H); Dump(dir, p + "near.f32", near); Dump(dir, p + "water.f32", wat); Dump(dir, p + "far.f32", far); }
    }
  } }
