using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // BENCH-ALWAYS-1 (the Lead 31 Dec): some worlds had no place for the bench, and with it went every step that needs one. The first
    // choice is PickBenchSpot's own, untouched. Where it finds none: 2 = anywhere on foot inside or beside the hull, 2 to 7 m from his
    // place, a wall between is fine; 3 = out in the open round the wood pile, the nearest level free place on foot, up to 30 m.
    // Switch crash.bench_always, OFF: one choice, as before.
    public sealed partial class CrashWatchRig
    {
        public static bool BenchAlways;
        public int BenchChoice { get; private set; }
        const int BenchWays = 10;          // ways on foot tried in one choice at most: each reads the whole floor between
        const float BenchLevelM = 0.25f;   // the ground under the bench's four corners, highest less lowest
        struct BenchTryAt { public Vector3 At; public float Yaw, Score; public bool Sky; }

        /// <summary>Test only: forgets the spot and picks again, beginning at this choice (1 = as the game does)</summary>
        public bool BenchPickAgain(int from) { benchLaid.Remove(LayKey); BenchSpotSet = false; BenchChoice = 0; if (from <= 1) PickBenchSpot(HullBodyAt, HullFireAt); else BenchOther(HullBodyAt, HullFireAt, from, "TEST: begun at choice " + from); return BenchSpotSet; }

        bool BenchOther(Vector3 body, Vector3 fAt, int from, string first)
        {
            for (int choice = from; choice <= 3; choice++)
            {
                var clock = System.Diagnostics.Stopwatch.StartNew(); int tried = 0, floor = 0, near = 0, way = 0, room = 0, front = 0, cut = 0, ways = 0; var fit = new List<BenchTryAt>();
                var mid = choice == 2 ? body : PileAt; float lo = 2f, hi = choice == 2 ? 7f : 30f, step = choice == 2 ? 0.5f : 1f;
                for (float rr = lo; rr <= hi + 0.01f && (choice == 2 || fit.Count < 40); rr += step) for (int k = 0; k < 24; k++)
                {
                    var q = mid + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * rr; if (T.Ground == null || !T.Ground.Contains(q.x, q.z)) continue; tried++;
                    bool sky = OpenSky(q.x, q.z); if (choice == 3 && !sky) { floor++; continue; } if (sky && !DryAt(q.x, q.z)) { floor++; continue; }
                    q.y = BenchFloor(q.x, q.z); if (choice == 2 && Mathf.Abs(q.y - body.y) > 1f) { floor++; continue; }
                    if (BenchNearThing(q, body, fAt)) { near++; continue; }
                    if (BenchWayDist(q) < 1.2f) { way++; continue; }
                    if (!BenchRoom(q)) { room++; continue; }
                    // it faces him if there is room to stand there, else the nearest free side
                    float to = Mathf.Atan2(body.x - q.x, body.z - q.z) * Mathf.Rad2Deg, yaw = -1f;
                    for (int s = 0; s < 8 && yaw < 0f; s++) { float a = to + (s % 2 == 1 ? 1f : -1f) * 45f * ((s + 1) / 2); if (BenchFront(q, a) && BenchLevel(q, a)) yaw = Mathf.Repeat(a, 360f); }
                    if (yaw < 0f) { front++; continue; }
                    fit.Add(new BenchTryAt { At = q, Yaw = yaw, Sky = sky, Score = rr + (choice == 2 && sky ? 10f : 0f) + k * 0.001f });
                }
                fit.Sort((a, b) => a.Score.CompareTo(b.Score));
                foreach (var f in fit)
                {
                    if (ways >= BenchWays) break; ways++; var stand = f.At + Quaternion.Euler(0f, f.Yaw, 0f) * Vector3.forward * 0.9f;
                    if (WayOnFoot(body, stand) == null) { cut++; continue; }
                    BenchSpotAt = f.At; BenchSpotYaw = f.Yaw; BenchSpotSet = true; BenchChoice = choice; benchLaid[LayKey] = (f.At, f.Yaw);
                    BenchSpotNote = $"choice {choice}: reserved at ({f.At.x:0.0}, {f.At.z:0.0}), {Flat(f.At - body).magnitude:0.0} m from his place, {Flat(f.At - PileAt).magnitude:0.0} m from the pile, {(f.Sky ? "under open sky" : "under the hull's roof")}, turned {f.Yaw:0} degrees, {clock.ElapsedMilliseconds} ms. {first}";
                    Debug.Log("CW bench spot: " + BenchSpotNote); return true;
                }
                first += $" | choice {choice}: {tried} tried, {fit.Count} fit; not on a floor he can use {floor}, near a fire, the pile or his place {near}, on his way out {way}, no room {room}, no level side to stand at {front}, no way on foot {cut} of {ways}, {clock.ElapsedMilliseconds} ms";
            }
            BenchSpotNote = "NO bench spot found in three choices. " + first; Debug.LogError("CW bench spot: " + BenchSpotNote); return false;
        }

        float BenchFloor(float x, float z) => Mathf.Max(StandY(x, z), G(x, z));
        bool DryAt(float x, float z) { var g = T.Ground; for (int k = 0; k < 9; k++) { float a = k * Mathf.PI / 4f, d = k == 8 ? 0f : 1f, qx = x + Mathf.Sin(a) * d, qz = z + Mathf.Cos(a) * d; if (!g.Contains(qx, qz) || g.WaterDepth(qx, qz) > 0.02f) return false; } return true; }
        public bool BenchRoom(Vector3 q) => StandFree(q.x, q.y, q.z, 1.8f, out _) && !WorldThing(q.x, q.y, q.z, 1.8f);
        public bool BenchFront(Vector3 q, float yaw) { var f = q + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 0.9f; f.y = BenchFloor(f.x, f.z); return Mathf.Abs(f.y - q.y) <= 0.35f && BenchRoom(f); }
        public bool BenchLevel(Vector3 q, float yaw)
        {
            float a = 1e9f, b = -1e9f; var rot = Quaternion.Euler(0f, yaw, 0f);
            foreach (float x in new[] { -0.5f, 0.5f }) foreach (float z in new[] { -0.3f, 0.3f }) { var c = q + rot * new Vector3(x, 0f, z); float y = BenchFloor(c.x, c.z); a = Mathf.Min(a, y); b = Mathf.Max(b, y); }
            return b - a <= BenchLevelM;
        }
        bool BenchNearThing(Vector3 q, Vector3 body, Vector3 fAt)
        {
            if (Flat(q - fAt).magnitude < 1.8f || Flat(q - PileAt).magnitude < 1.8f || Flat(q - body).magnitude < 1.8f || (AxeLaid && Flat(q - AxeAt).magnitude < 1.2f)) return true;
            for (int i = 0; i < FirePoints.Count && i < FireWood.Count; i++) if (FireWood[i].Count > 0 && Flat(FirePoints[i] - q).magnitude < 2.5f) return true; return false;
        }
        float BenchWayDist(Vector3 c)
        {
            float best = 1e9f; if (wakeWay == null) return best;
            for (int k = 1; k < wakeWay.Count; k++) { var a = Flat(wakeWay[k - 1]); var b = Flat(wakeWay[k]) - a; float L2 = b.sqrMagnitude, t = L2 > 1e-4f ? Mathf.Clamp01(Vector3.Dot(Flat(c) - a, b) / L2) : 0f; best = Mathf.Min(best, (Flat(c) - a - b * t).magnitude); }
            return best;
        }
    }
}
