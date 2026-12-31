using System.Collections.Generic;
using System.Linq;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // SNOWFIELD-COLD-1: -l12kOpen: one straight walk from 100 m inside the forest to 200 m out on the open snowfield, read by the cold's own rule every 10 m (feels-like without clothes),
    // the switch off and on, by day in calm, normal and strong wind, and at night. FORCED: the hour, the wind's speed, and he is set down at each place; his shelter, the ground and the air are the game's own
    public static partial class Land12kStart
    {
        static readonly bool open = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kOpen") >= 0;
        static readonly List<Vector2> line = new List<Vector2>(); static int openAt; static float openT; static bool openWas; static readonly (string n, bool night, float ms)[] winds = { ("day calm 0.5", false, 0.5f), ("day normal 1.2", false, 1.2f), ("day strong 5", false, 5f), ("day storm 15", false, 15f), ("night calm 1.2", true, 1.2f), ("night 6", true, 6f) };
        static readonly float[,,] got = new float[31, 6, 2];
        static bool LayLine(TerrainOne t)
        {
            var f = t.Gen.Valley.Forest; var w = Wake(t); if (f == null) return false; float best = 1e9f; bool Dry(Vector2 q) => !(t.Gen.WaterLevel(q.x, q.y) > t.Gen.Height(q.x, q.y));
            for (int a = 0; a < 180; a++)
            {
                var d = new Vector2(Mathf.Sin(a * Mathf.PI / 90f), Mathf.Cos(a * Mathf.PI / 90f));
                for (float r = 150f; r < 3000f && r < best; r += 10f)
                {
                    var e = w + d * r; if (f.Share(e.x, e.y) > 0f || f.Share(e.x - d.x * 10f, e.y - d.y * 10f) <= 0f) continue; bool ok = true;
                    for (int k = -100; k <= 200 && ok; k += 10) { var q = e + d * k; ok = Dry(q) && t.InsideEdge(new Vector3(q.x, 0f, q.y)) && (k > 0 ? f.Share(q.x, q.y) <= 0f && LandBiome.At(t.Gen.Valley, q.x, q.y) == "open_snowfield" : k > -60 || f.Share(q.x, q.y) > 0.99f); }
                    if (!ok) continue; best = r; line.Clear(); for (int k = -100; k <= 200; k += 10) line.Add(e + d * k); break;
                }
            }
            if (line.Count > 0) Say($"  THE WALK: {best:0} m from where he wakes, from {line[0].x:0}, {line[0].y:0} to {line[30].x:0}, {line[30].y:0}; the forest ends at its 100 m mark"); return line.Count > 0;
        }
        static void OpenStep(TerrainOne t, float now)
        {
            var o = Object.FindAnyObjectByType<OneRig>(); var sn = o ? o.Snow : null; var f = t.Gen.Valley.Forest;
            if (step == 60) { openWas = Felt.OpenWindOn; Check(sn && LayLine(t), "a walk from the forest out on the open snowfield was found"); if (line.Count == 0) { step = 5; return; } openAt = -1; step = 61; openT = -99f; }
            if (now - openT < 1.5f) return;
            if (openAt >= 0)
            {
                var c = line[openAt]; var feetAt = new Vector3(c.x, t.Ground.SurfaceHeight(c.x, c.y), c.y); if (!t.Ground.Contains(c.x, c.y)) Check(false, $"the ground is under him at {c.x:0}, {c.y:0}");
                float hour = o.Clock.S == null ? 0f : o.Clock.T, day = DayClock.DayS(o.Clock.S); float airWas = sn.Weather.AirC, msWas = sn.Weather.WindMs; string row = $"  {openAt * 10 - 100,4} m, share {f.Share(c.x, c.y):0.00}, rays {sn.RayShelterAt(feetAt, 1f):0.00}, height {feetAt.y:0}:";
                for (int i = 0; i < winds.Length; i++)
                {
                    o.Clock.Set(winds[i].night ? day + 0.5f * DayClock.NightS(o.Clock.S) : 0.4f * day); sn.Weather.WindMs = winds[i].ms; float air = DayClock.AirC(o.Clock.S, o.Clock.T);
                    sn.Weather.AirC = air - (sn.AirC - sn.Weather.AirC); for (int k = 0; k < 2; k++) { Felt.OpenWindOn = k == 1; got[openAt, i, k] = sn.ReadingAt(feetAt).FeltC; } row += $" [{winds[i].n}: {got[openAt, i, 0]:0.0} / {got[openAt, i, 1]:0.0}]";
                }
                Felt.OpenWindOn = openWas; sn.Weather.AirC = airWas; sn.Weather.WindMs = msWas; o.Clock.Set(hour); Say(row);
            }
            if (++openAt < line.Count) { var q = line[openAt]; t.Player.Teleport(new Vector3(q.x, t.Gen.Height(q.x, q.y) + 1.2f, q.y), 0f); openT = now; return; }
            // height cools the air on both sides alike, so what the switch adds is on against off at the same place
            for (int i = 0; i < winds.Length; i++)
            {
                float most = 0f, inside = 0f, jump = 0f; for (int k = 0; k <= 30; k++) { float add = got[k, i, 0] - got[k, i, 1]; most = Mathf.Max(most, add); if (k <= 4) inside = Mathf.Max(inside, Mathf.Abs(add)); if (k > 0) jump = Mathf.Max(jump, Mathf.Abs(add - (got[k - 1, i, 0] - got[k - 1, i, 1]))); }
                float Mean(int a, int b, int s) { float m = 0f; for (int k = a; k <= b; k++) m += got[k, i, s]; return m / (b - a + 1); }
                Say($"  {winds[i].n} m/s: the snowfield (100 m out and more) feels {Mean(0, 4, 0) - Mean(20, 30, 0):0.0} C colder than the forest with the switch off, {Mean(0, 4, 1) - Mean(20, 30, 1):0.0} C with it on; the switch takes at most {most:0.00} C, biggest change in 10 m {jump:0.00} C");
                Check(inside < 0.001f, $"{winds[i].n}: the forest feels as before ({inside:0.000} C)"); if (winds[i].night) Check(most < 0.001f, $"{winds[i].n}: nothing is taken at night ({most:0.000} C)");
            }
            var wk = Wake(t); Felt.OpenWindOn = true; float day2 = DayClock.DayS(o.Clock.S); o.Clock.Set(0.4f * day2); var wp = new Vector3(wk.x, t.Gen.Height(wk.x, wk.y), wk.y); Say($"  where he wakes: the open's share {sn.OpenByDay?.Invoke(wp) ?? -1f:0.00} by day"); Check(sn.OpenByDay != null && sn.OpenByDay(wp) < 0.01f, "where he wakes the day is as free as before"); Felt.OpenWindOn = openWas; step = 5; liftAt -= 100f;
        }
    }
}
