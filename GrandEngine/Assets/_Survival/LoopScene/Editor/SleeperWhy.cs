using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LAND-12K-1: why a seed has no place for a sleeper. It reads the running game: CrashWatchSleepers' own tests (steep, water, seen by the Watcher) on every place its rule looks at,
    // and whether any set of places would do with another first pick. Nothing is placed or changed. Land12kStart runs it with -l12kSleepers
    public static class SleeperWhy
    {
        const BindingFlags B = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        public static void Run(TerrainOne t, Action<string> say)
        {
            var rigT = Type.GetType("GE.Survival.CrashWatch.CrashWatchRig, GE.Survival.CrashWatch", true); var slT = Type.GetType("GE.Survival.CrashWatch.CrashWatchSleepers, GE.Survival.CrashWatch", true); var rkT = Type.GetType("GE.Survival.CrashWatch.CrashWatchRocks, GE.Survival.CrashWatch", true);
            var r = rigT.GetProperty("I", B).GetValue(null); object Rig(string n) { var f = rigT.GetField(n, B); return f != null ? f.GetValue(r) : rigT.GetProperty(n, B).GetValue(r); }
            var S = Rig("S"); T Num<T>(string n) => (T)S.GetType().GetField(n, B).GetValue(S); var crash = (Vector3)Rig("SpawnAt"); var eye = (Vector3)Rig("EyeAt");
            float ray = Num<float>("sleeperRayM"), deg = Num<float>("sleeperRayDeg"), dry = Num<float>("sleeperWaterM"), apart = Num<float>("sleeperApartM"), turn = Num<float>("sleeperTurnDeg"); var ring = Num<Vector2>("sleeperRingM"); int want = Num<int>("sleeperN");
            MethodInfo mSteep = slT.GetMethod("Steepest", B), mDry = slT.GetMethod("Dry", B), mSeen = rkT.GetMethod("LandSeen", B); var spots = new List<Vector3>(); foreach (var s in (IEnumerable)slT.GetField("Spots", B).GetValue(null)) spots.Add((Vector3)s.GetType().GetField("At", B).GetValue(s));
            Vector2 F(Vector3 v) => new Vector2(v.x, v.z); float Between(Vector2 a, Vector2 b) => Vector2.Angle(a - F(crash), b - F(crash));
            int all = 0, steep = 0, wet = 0, hid = 0, left = 0, lSteep = 0, lWet = 0, lHid = 0, only1 = 0, only2 = 0, only3 = 0, lGood = 0; float mildest = 999f; var good = new List<Vector2>(); var sectors = new int[12];
            for (int a = 0; a < 72; a++) for (float m = ring.x; m <= ring.y; m += 20f)
            {
                float rad = (a * 5f + t.Seed * 37f) * Mathf.Deg2Rad; var q = new Vector2(crash.x + Mathf.Sin(rad) * m, crash.z + Mathf.Cos(rad) * m); all++; float st = (float)mSteep.Invoke(null, new object[] { r, q.x, q.y, ray });
                bool x = st > deg, w = !(bool)mDry.Invoke(null, new object[] { r, q.x, q.y, dry }), h = !(bool)mSeen.Invoke(null, new object[] { r, q.x, q.y }); if (x) steep++; if (w) wet++; if (h) hid++; bool ok = !x && !w && !h; if (ok) { good.Add(q); sectors[Mathf.FloorToInt(Mathf.Repeat(Mathf.Atan2(q.x - crash.x, q.y - crash.z) * Mathf.Rad2Deg, 360f) / 30f) % 12]++; }
                bool open = true; foreach (var s in spots) if (Vector2.Distance(F(s), q) < apart || Between(F(s), q) < turn) open = false; if (!open) continue;
                left++; if (x) lSteep++; if (w) lWet++; if (h) lHid++; if (ok) lGood++; if (x && !w && !h) { only1++; mildest = Mathf.Min(mildest, st); } if (!x && w && !h) only2++; if (!x && !w && h) only3++;
            }
            bool set = false; string how = ""; bool Pair(int i, int j) => Vector2.Distance(good[i], good[j]) >= apart && Between(good[i], good[j]) >= turn;
            for (int i = 0; i < good.Count && !set; i++) for (int j = i + 1; j < good.Count && !set; j++) if (Pair(i, j)) for (int k = j + 1; k < good.Count && !set; k++) if (Pair(i, k) && Pair(j, k)) { set = true; foreach (int n in new[] { i, j, k }) how += $" ({good[n].x - crash.x:0} east, {good[n].y - crash.z:0} north)"; }
            say($"SLEEPERS seed {t.Seed}: {spots.Count} of {want} placed; crash ({crash.x:0}, {crash.z:0}), the Watcher's eye {Vector2.Distance(F(eye), F(crash)):0} m away and {eye.y - crash.y:0} m up; {all} places looked at, {good.Count} pass; turned away (one place can count more than once): over {deg:0} degrees {steep}, water {wet}, not seen by the Watcher {hid}");
            say($"  places that pass, per 30 degrees from north by east: {string.Join(" ", sectors)}");
            say($"  still open by direction and distance after those placed: {left}; of them over {deg:0} degrees {lSteep}, water {lWet}, not seen {lHid}, pass {lGood}; turned away by one test alone: steep {only1} (the mildest {(only1 > 0 ? mildest.ToString("0.0") : "-")} degrees), water {only2}, not seen {only3}");
            say(set ? "  THREE PLACES EXIST under the same rule with another first pick:" + how : "  NO THREE PLACES EXIST under this rule, whatever is picked first: it is the land");
        }
    }
}
