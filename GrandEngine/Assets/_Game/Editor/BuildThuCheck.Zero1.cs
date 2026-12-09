using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // ZERO-1 (Coder 3, 12-10): the fire-only run. Set ring1_fire_only 1 in the knobs.csv working copy and BTHU_ZERO=1.
    // Wake, gather sticks by hand, fill the fire, then one measured trip each on a white day, in a blizzard and at night:
    // walk straight out from a full warmth meter, turn when the meter left equals the walk back + 5 s, walk back. Logs "ZERO ...".
    // Stills: wake, fire full / half / embers, day, blizzard, night, and the furthest safe point looking back at the fire.
    public static partial class BuildThuCheck
    {
        static bool Zero => System.Environment.GetEnvironmentVariable("BTHU_ZERO") == "1";
        static int z; static float zt, outT, outM, tripStart; static bool turned; static Vector3 outDir;
        static readonly List<string> trips = new List<string>();

        static Campfire Fire0 => Campfire.Fires.Count > 0 ? Campfire.Fires[0] : null;
        static float Rate => Mathf.Max(0.01f, Weather.ColdMult * Gather.DrainK * WarmthMeter.DrainK); // meter seconds lost per second out in the cold

        static void ZeroScript(Engineer en)
        {
            zt += Time.deltaTime;
            var f = Fire0;
            if (en.Dead) { In.FakeMove = Vector2.zero; In.FakeHeld.Clear(); return; }
            switch (z)
            {
                case 0: // wake: what stands around, then the still
                    if (zt < 3f) return;
                    Storm.ToNext = 1e6f; Storm.Left = 0f; // the measured trips choose their own weather
                    ZeroAudit(en);
                    if (!Still("z01_wake")) return;
                    ZNext("sticks"); return;
                case 1: // sticks by hand from the piles and trees around the fire
                    if (GatherTo(OreType.Wood, Mathf.Max(2, Campfire.Cap + 1 - (f != null ? f.Coal : 0)), Gather.Kind.Logs, Gather.Kind.Snag)) ZNext("feed");
                    else if (P.warm >= 0f && P.warm < 20f && f != null && !Heat.WarmAt(en.transform.position)) { Log("ZERO back to the fire to warm up"); target = -1; z = 2; }
                    return;
                case 2: // feed the fire full
                    if (f == null) { Log("ZERO no fire!"); Finish(); return; }
                    if (!Go(f.Centre, 1.6f)) return;
                    if (en.CountOf(OreType.Wood) > 0 && f.Coal < f.Limit && Time.frameCount % 15 == 0) Cmds.Put(f.id, OreType.Wood, 1);
                    if ((f.Coal >= f.Limit || en.CountOf(OreType.Wood) == 0) && P.warm >= WarmthMeter.FullS - 1f)
                    {
                        if (f.Coal < f.Limit && zt < 200f) { z = 1; target = -1; skip.Clear(); return; } // not full yet: more sticks
                        Log($"ZERO fire fed: fuel {f.FuelS:0} s (share {f.FuelK:0.00}), sticks left {en.CountOf(OreType.Wood)}, warmth {P.warm:0}");
                        if (!Still("z02_fire_full")) return;
                        if (!Face(en, f, 20f, "z02b_far_wreck")) return; // polish 3: the wreck from the fire
                        ZNext("trip day"); outDir = Bearing(65f); // zrun1: 20 deg walked into the wreck
                    }
                    return;
                case 3: if (Trip(en, f, "day", "z03_day", "z04_day_far_lookback")) { ZNext("fire burns down"); Time.timeScale = 4f; } return;
                case 4: // keep warm by the fire, unfed, until half; then embers
                    if (!Go(f.Centre, 1.6f)) return;
                    if (f.FuelK <= 0.5f && !stillsDone.Contains("z05_fire_half")) { Time.timeScale = 1f; Log($"ZERO fire half: fuel {f.FuelS:0} s, warm reach {f.StoveWarmM:0.0} m, show {Campfire.ShowK(f.FuelK):0.00}"); if (!Still("z05_fire_half")) return; Time.timeScale = 4f; }
                    if (f.FuelK <= 0.12f || !f.Lit) { Time.timeScale = 1f; Log($"ZERO fire embers: fuel {f.FuelS:0} s, lit {f.Lit}, warm reach {f.StoveWarmM:0.0} m, show {Campfire.ShowK(f.FuelK):0.00}"); if (!Still("z06_fire_embers")) return; ZNext("sticks again"); }
                    return;
                case 5: // fill it again
                    if (GatherTo(OreType.Wood, Campfire.Cap + 1, Gather.Kind.Logs, Gather.Kind.Snag)) ZNext("feed again");
                    return;
                case 6:
                    if (!Go(f.Centre, 1.6f)) return;
                    if (en.CountOf(OreType.Wood) > 0 && f.Coal < f.Limit && Time.frameCount % 15 == 0) Cmds.Put(f.id, OreType.Wood, 1);
                    if ((f.Coal >= f.Limit || en.CountOf(OreType.Wood) == 0) && P.warm >= WarmthMeter.FullS - 1f)
                    { Log($"ZERO fire fed again: fuel {f.FuelS:0} s"); Storm.Force(0.01f); ZNext("trip blizzard"); outDir = Bearing(160f); }
                    return;
                case 7:
                    if (zt < 25f && Weather.ColdMult < 1.9f) { if (Storm.Left <= 0f && Storm.ToNext > 1f) Storm.Force(0.01f); return; } // the blizzard comes in
                    if (Trip(en, f, "blizzard", "z07_blizzard", "z08_blizzard_far_lookback")) { Storm.Left = 0f; Storm.ToNext = 1e6f; Weather.Set(Weather.DayS + Weather.TurnS + 30f); ZNext("trip night"); outDir = Bearing(255f); }
                    return;
                case 8:
                    if (zt < 4f) return;
                    if (!Face(en, f, 300f, "z09b_far_lamp")) return; // polish 3: the far lamp by night
                    if (Trip(en, f, "night", "z09_night", "z10_night_far_lookback")) ZNext("end");
                    return;
                default:
                    Log("ZERO TRIPS: " + string.Join(" | ", trips));
                    Finish(); return;
            }
        }

        // stand at the fire, turn to a bearing (a short step that way, then back), still
        static float faceT = -1f;
        static bool Face(Engineer en, Campfire f, float deg, string still)
        {
            if (stillsDone.Contains(still)) return true;
            if (faceT < 0f) faceT = Time.time;
            In.FakeMove = Vector2.zero;
            if (IsoCamera.I) // the camera follows the mouse, not the walk (zrun4); setting its yaw fields did not turn it either (zrun5): open
            {
                var ty = typeof(IsoCamera); var fl = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                ty.GetField("yaw", fl)?.SetValue(IsoCamera.I, deg); ty.GetField("yawTarget", fl)?.SetValue(IsoCamera.I, deg);
            }
            if (Time.time - faceT < 2.5f) return false; // the camera swings round
            if (!Still(still)) return false;
            faceT = -1f; return true;
        }

        static void ZNext(string name) { Next(name); z++; zt = 0f; turned = false; outT = 0f; target = -1; }
        static Vector3 Bearing(float deg) { float a = deg * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }

        // one measured trip from a full meter at the fire: true when back at the fire
        static bool Trip(Engineer en, Campfire f, string wx, string stillOut, string stillBack)
        {
            var p = en.transform.position;
            if (outT == 0f && !turned)
            {
                if (!Go(f.Centre, 1.6f)) return false;
                if (P.warm < WarmthMeter.FullS - 1f) return false; // fill up first
                Steer(en, f.Centre + outDir * 30f); // face out (the camera follows)
                if (zt < 1.5f) return false;
                if (!Still(stillOut)) return false;
                Log($"ZERO TRIP {wx}: start, warmth {P.warm:0} s, cold x{Weather.ColdMult:0.00} drain x{Rate:0.00} -> a full meter lasts {P.warm / Rate:0} s; fire fuel {f.FuelS:0} s, warm reach {f.StoveWarmM:0.0} m, light {Weather.Light:0.00}, storm {Storm.On}");
                outT = 0.0001f; tripStart = Time.time; return false;
            }
            if (!turned)
            {
                outT = Time.time - tripStart; outM = Flat(p, f.Centre);
                Steer(en, f.Centre + outDir * 500f);
                bool warmHere = Heat.WarmAt(p);
                float leftS = P.warm / Rate;
                if (!warmHere && leftS <= outT + 5f) { turned = true; zt = 0f; Log($"ZERO TRIP {wx}: TURN at {outT:0} s out, {outM:0} m from the fire, meter {P.warm:0} ({leftS:0} s left)"); }
                return false;
            }
            if (zt > 3f && !stillsDone.Contains(stillBack)) { In.FakeMove = Vector2.zero; if (!Still(stillBack)) return false; } // zrun1: at 1.2 s the camera still looked out
            float home = Flat(p, f.Centre);
            if (home > 2.5f) { Go(f.Centre, 2f); return false; } // arrive by the distance itself
            float total = Time.time - tripStart; Log($"ZERO TRIP {wx}: home, {home:0.0} m from the fire");
            string line = $"{wx}: out {outT:0} s / {outM:0} m, round trip {total:0} s, meter on arrival {P.warm:0} s, downs so far {deaths}";
            trips.Add(line); Log("ZERO TRIP " + line);
            return true;
        }

        // what is on the ground that the fire-only build should not have
        static void ZeroAudit(Engineer en)
        {
            var kinds = new Dictionary<string, int>();
            foreach (var s in Gather.Spots) { var k = s.kind.ToString(); kinds[k] = kinds.TryGetValue(k, out var n) ? n + 1 : 1; }
            var g = new List<string>(); foreach (var kv in kinds) g.Add($"{kv.Key} {kv.Value}");
            var b = new List<string>(); foreach (var x in Grid.all) if (x != null && !x.wrecked) b.Add(x.GetType().Name);
            Log($"ZERO AUDIT: fire_only {Ring1FireOnly.On}; gather spots: {string.Join(", ", g)}; buildings: {string.Join(", ", b)}; ore patches {OrePatches.All.Count}; raiders {Raider.All.Count}; ruins {Ruin.All.Count}; sledges {Sledge.All.Count}; fight {Fight.On} ammo {Fight.Ammo} clips {Fight.Clips}; {Inv(en)}");
            Log($"ZERO AUDIT: far shapes on {Ring1FarShapes.On} at ~{Ring1FarShapes.DistM:0} m; white-day fog sight {Knobs.Get("ring1_wx_day_sight_m", 85f):0} m; warmth full {WarmthMeter.FullS:0} s, drain k {WarmthMeter.DrainK:0.00}");
            // every big drawn thing within 120 m that is not the ground, the fire, a gather spot, a far shape or the player
            var me = en.transform.position; int n2 = 0;
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (!r.enabled || r is ParticleSystemRenderer || r.transform.root == en.transform.root) continue;
                var bb = r.bounds; if (bb.size.magnitude < 0.6f || bb.size.x > 60f || bb.size.z > 60f) continue;
                float d = Flat(bb.center, me); if (d > 120f) continue;
                string path = r.name; var top = r.transform; for (var t = r.transform.parent; t != null; t = t.parent) { path = t.name + "/" + path; top = t; }
                if (path.Contains("Gather/") || path.Contains("Campfire") || path.Contains("Ring1FarShapes") || path.StartsWith("Terrain") || path.Contains("Snow")) continue;
                if (n2++ < 40) Log($"  ZERO SEEN {d:0} m  {path}  size {bb.size.x:0.0}x{bb.size.y:0.0}x{bb.size.z:0.0}");
            }
            Log($"ZERO AUDIT: {n2} other drawn things within 120 m");
        }
    }
}
