using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.Items;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // WRECK-FINDS-1 (the director's placing of 12-29: what lies at the Nose, what lies in sight of the wreck, what lies at the Mid and the Tail). Switch crash.finds_by_rule, OFF: the typed list lies as before.
    // Every row of Tables/crash_finds.csv is laid round the wreck part it names, where that part lies on this seed, on a place the seed rolls and the rules allow. The same rows on every seed; no code for a new row.
    //   near  nose  = round his place, and he can walk to it from there (inside the hull or out)
    //         sight = round his place, under open sky, with a clear line from the pile (the first open place on his way out); a hand rock with a clear line from where he wakes
    //         mid, tail = round that hull's outline, under open sky; laid once the fine ground lies there (the hull may be far off as he wakes)
    //   Everything laid here rests on the surface he would stand on, the hull's floor or open ground (Rest, FINDS-REST-1).
    //   lit_n, lit_m: the first lit_n things of a row lie within lit_m of a fire that burns from the start, with a clear line from its flames (the director 12-31: he finds the axe's stone by firelight). 0 = the row does not ask.
    // Rules for all: dry, never in more than 1 m of snow, level, free, clear of the fires, his place, the pile and the way between them, and apart from each other.
    public static class CrashFinds
    {
        public static bool ByRule; // a gate that turns it on puts it back; no reset here, the switches are read before the resets
        public static bool Active(CrashWatchRig r) => ByRule && r && r.Lay != null && r.Lay.Puts.Count > 0;
        public const float SnowMostM = 1f, SnowMostWideM = 2.5f, WideX = 1.5f, WayHalfM = 1.5f, LevelM = 0.5f; public const int Tries = 500;

        public sealed class Thing { public string Row, What, Near; public Vector3 At; public float FromM; public bool Wide; public ItemThing Item; public bool Lit; public string Line = ""; }
        public static readonly List<Thing> All = new List<Thing>(); public static readonly List<string> Short = new List<string>(); static readonly HashSet<string> done = new HashSet<string>();
        public static float WorstMs { get; private set; }
        public static bool Finished => done.Contains("nose") && done.Contains("sight") && done.Contains("mid") && done.Contains("tail");
        public static bool Done(string near) => done.Contains(near);
        static CrashWatchRig r; static ItemsRig items;

        public static void Begin(CrashWatchRig rig) { r = rig; items = null; All.Clear(); Short.Clear(); done.Clear(); WorstMs = 0f; }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static uint Hash(int seed, string row, int a, int b) { unchecked { uint h = 2166136261u; foreach (char c in row) h = (h ^ c) * 16777619u; foreach (int v in new[] { seed, a, b, 7411 }) { h = (h ^ (uint)v) * 16777619u; h ^= h >> 15; } h *= 2246822519u; h ^= h >> 13; h *= 3266489917u; h ^= h >> 16; return h; } }
        static float U(uint h, int k) { unchecked { h ^= (uint)(k * 374761393); h *= 2654435761u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; } }
        public static CrashLayout.Put Hull(string near) { string n = near == "mid" ? "Hauler_Mid" : near == "tail" ? "Hauler_Tail" : "Hauler_Nose"; if (r && r.Lay != null) foreach (var p in r.Lay.Puts) if (p.Name == n) return p; return null; }
        static float DistSeg(Vector3 p, Vector3 a, Vector3 b) { p = Flat(p); a = Flat(a); b = Flat(b); var ab = b - a; float t = ab.sqrMagnitude > 1e-4f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude) : 0f; return (a + ab * t - p).magnitude; }
        public static bool Dry(float x, float z) { var g = r.T.Ground; if (g == null || !g.Contains(x, z)) return false; if (g.WaterDepth(x, z) > 0.02f) return false; for (int k = 0; k < 8; k++) { float a = k * Mathf.PI / 4f; float qx = x + Mathf.Sin(a), qz = z + Mathf.Cos(a); if (!g.Contains(qx, qz) || g.WaterDepth(qx, qz) > 0.02f) return false; } return true; }
        // FINDS-REST-1 (the director 1 Jan, of stones under the hull: "If it is on top of the hull floor then i wouldnt mind"): one rule for everything laid here. A thing rests on the surface he would
        // stand on at that spot, the hull's floor or open ground; never under a floor, a plate or the soot sheet, never inside a body. All faces of the wreck in the column count, solid and drawn.
        const float FloorMostM = 1f, FreeOverM = 1.2f, FloorUnderM = 0.6f, RingStepM = 0.3f;
        /// <summary>the surface a thing rests on at this spot; false: covered, inside something, or no such surface here</summary>
        public static bool Rest(CrashWatchRig r, float x, float z, out float y, out bool onFloor)
        {
            y = r.GroundY(x, z); onFloor = false; float ground = y, low = ground - FloorUnderM, drawn = r.ModelTop(x, z, 1e9f, true), from = Mathf.Max(drawn, ground + 2f) + 0.5f; faces.Clear();
            for (int k = 0; k < 40 && from > low; k++) { if (!Physics.Raycast(new Vector3(x, from, z), Vector3.down, out var h, from - low, ~0, QueryTriggerInteraction.Ignore)) break; if (r.CrashRoot && h.collider.transform.IsChildOf(r.CrashRoot)) faces.Add((h.point.y, h.normal.y > 0.85f)); from = h.point.y - 0.01f; }
            for (int k = 0; k < 40 && drawn > low; k++) { faces.Add((drawn, false)); drawn = r.ModelTop(x, z, drawn - 0.01f, true); }
            bool under = false; foreach (var f in faces) if (f.floor && f.y <= ground + 0.02f) under = true;
            if (SolidTop.Find(new Vector3(x, ground, z), ground + FloorMostM, ground, out float top)) // the game's one rule for the top of what is solid here; only the wreck's own floor carries a find, not a log or a rock
            { bool floor = false; foreach (var f in faces) if (f.floor && Mathf.Abs(f.y - top) < 0.02f) floor = true; y = top; onFloor = floor; return floor && Free(top); }
            foreach (var f in faces) if (f.y > ground + 0.02f) { onFloor = under; return under && Free(ground); } // covered: only where the hull's floor lies under the snow he stands on
            return true;
            bool Free(float at) { foreach (var f in faces) if (f.y > at + 0.02f && f.y < at + FreeOverM) return false; return true; }
        }
        static readonly List<(float y, bool floor)> faces = new List<(float, bool)>();
        /// <summary>the same for a thing this wide: the spot and eight points round it, all on one surface</summary>
        public static bool Rest(CrashWatchRig r, float x, float z, float half, out float y, out bool onFloor)
        {
            if (!Rest(r, x, z, out y, out onFloor)) return false; for (int k = 0; k < 8; k++) if (!Rest(r, x + Mathf.Sin(k * Mathf.PI / 4f) * half, z + Mathf.Cos(k * Mathf.PI / 4f) * half, out float e, out _) || Mathf.Abs(e - y) > RingStepM) return false; return true;
        }

        /// <summary>a clear line from where he stands at the pile to a thing: the ground, the wreck, the trees all count</summary>
        public static bool Seen(Vector3 thing) => Seen(thing, r.PileAt, 0.35f);
        /// <summary>a clear line from where he wakes, stood up, to the top of a hand rock: a rock is low, so the line ends lower than for the rest</summary>
        public static bool SeenAwake(Vector3 thing) => Seen(thing, r.HullBodyAt, 0.12f);
        static bool Seen(Vector3 thing, Vector3 stand, float up) { var eye = stand + Vector3.up * 1.6f; var to = thing + Vector3.up * up; var d = to - eye; float len = d.magnitude; if (len < 0.5f) return true; d /= len; for (float m = 0.5f; m < len - 0.4f; m += 0.5f) { var q = eye + d * m; if (r.GroundY(q.x, q.z) > q.y) return false; } return !Physics.Raycast(eye + d * 0.4f, d, len - 0.7f, ~0, QueryTriggerInteraction.Ignore); }

        /// <summary>FINDS-VIEW-1 (31 Dec, seed 4: a loose log laid seconds after the finds hid the bag). Would a thing put down now at c, half as wide and high as said, lie on a find or stand in a line that find was laid by: from the pile or his wake place, or from a fire that lights it.
        /// Asked by whatever is laid near the hull after the finds; what lies there before them, the finds themselves see. Rule off: never</summary>
        public static bool Spoils(Vector3 c, float half, float high)
        {
            if (!Active(r)) return false; float gy = r.GroundY(c.x, c.z); var rows = TableReader.Get("crash_finds");
            bool Cuts(Vector3 a, Vector3 b) { var ab = Flat(b - a); float t = ab.sqrMagnitude > 1e-4f ? Mathf.Clamp01(Vector3.Dot(Flat(c - a), ab) / ab.sqrMagnitude) : 0f; var q = Vector3.Lerp(a, b, t); return Flat(q - c).magnitude < half + ViewFreeM && q.y - gy < high + ViewFreeM; }
            foreach (var x in All)
            {
                if (Flat(x.At - c).magnitude < half + OnFindM) return true; if (x.Near != "sight") continue; bool rock = x.What == "rock";
                if (Cuts((rock ? r.HullBodyAt : r.PileAt) + Vector3.up * 1.6f, x.At + Vector3.up * (rock ? 0.12f : 0.35f))) return true; if (!x.Lit) continue;
                float litM = rows != null ? rows[x.Row].Number("lit_m") : 0f; bool Fire(Vector3 f) => Flat(f - x.At).magnitude <= litM && Cuts(f + Vector3.up * FlameUpM, x.At + Vector3.up * 0.12f);
                if (Fire(r.HullFireAt)) return true; foreach (var f in r.FirePoints) if (Fire(f)) return true;
            }
            return false;
        }
        const float ViewFreeM = 0.1f, OnFindM = 0.5f;

        /// <summary>the same line put in words, for the checks: what stops it and where, and how near it passes over the ground. Reads only, decides nothing</summary>
        public static string LineSays(Thing x)
        {
            bool awake = x.What == "rock"; var stand = awake ? r.HullBodyAt : r.PileAt; var eye = stand + Vector3.up * 1.6f; var to = x.At + Vector3.up * (awake ? 0.12f : 0.35f); var d = to - eye; float len = d.magnitude; if (len < 0.5f) return "at his feet"; d /= len;
            float least = 1e9f, leastAt = 0f, cut = -1f; for (float m = 0.5f; m < len - 0.4f; m += 0.5f) { var q = eye + d * m; float over = q.y - r.GroundY(q.x, q.z); if (over < 0f && cut < 0f) cut = m; if (over < least) { least = over; leastAt = m; } }
            string s = $"from ({stand.x:0.00}, {stand.y:0.00}, {stand.z:0.00}) to ({x.At.x:0.00}, {x.At.y:0.00}, {x.At.z:0.00}), {len:0.0} m, ground there {r.GroundY(x.At.x, x.At.z):0.00}; passes {least * 100f:0} cm over the ground at {leastAt:0.0} m"; if (cut >= 0f) s += $"; THE GROUND cuts it at {cut:0.0} m";
            if (Physics.Raycast(eye + d * 0.4f, d, out var h, len - 0.7f, ~0, QueryTriggerInteraction.Ignore)) { string path = h.collider.name; for (var t = h.collider.transform.parent; t; t = t.parent) path = t.name + "/" + path; s += $"; STOPPED at {h.distance + 0.4f:0.0} m, ({h.point.x:0.0}, {h.point.y:0.0}, {h.point.z:0.0}), by {path}{(h.rigidbody ? ", a loose body" : "")}"; }
            return s;
        }

        /// <summary>does a fire light the ground here: one of the wreck's fires laid burning at the start (the hull fire or a crash fire), at most `most` m off, with nothing between its flames and the place. By the fires as laid, not by how they burn now, so the same seed gives the same places</summary>
        public static bool LitAt(Vector3 thing, float most, out float off, out string by)
        {
            off = float.MaxValue; by = ""; if (!r) return false; float best = float.MaxValue; if (One(r.HullFireAt)) by = "the hull fire"; for (int i = 0; i < r.FirePoints.Count && i < r.FireWood.Count; i++) if (r.FireWood[i].Count > 0 && One(r.FirePoints[i])) by = r.FireName(i); off = best; return by != "";
            bool One(Vector3 f)
            {
                float flat = Flat(f - thing).magnitude; if (flat > most || flat >= best) return false; var a = thing + Vector3.up * 0.12f; var d = f + Vector3.up * FlameUpM - a; float len = d.magnitude - FireOwnM; if (len > 0f) { d.Normalize(); for (float m = 0.5f; m < len; m += 0.5f) { var q = a + d * m; if (r.GroundY(q.x, q.z) > q.y) return false; } if (Physics.Raycast(a, d, len, ~0, QueryTriggerInteraction.Ignore)) return false; }
                best = flat; return true;
            }
        }
        const float FlameUpM = 0.6f, FireOwnM = 0.9f; // the flames' height over the ground; the fire's own wood and rocks stop no light

        /// <summary>may a row start: the hull it names has the fine ground under it and all round it</summary>
        static bool Ready(string near)
        {
            if (near == "nose" || near == "sight") return r.HullNightLaid;
            var p = Hull(near); if (p == null || r.T.Ground == null) return p == null; float m = p.Rad + 20f; var c = p.Centre;
            return r.T.Ground.Contains(c.x - m, c.y - m) && r.T.Ground.Contains(c.x + m, c.y + m);
        }
        /// <summary>lays the rows near one part of the wreck, once</summary>
        public static bool LayNear(CrashWatchRig rig, string near)
        {
            r = rig; if (done.Contains(near) || !Ready(near)) return false; done.Add(near); var table = TableReader.Get("crash_finds"); if (table == null) { Debug.LogError("CW finds by rule: no table crash_finds, nothing laid"); return true; }
            if (!items) items = Object.FindAnyObjectByType<ItemsRig>(); var clock = System.Diagnostics.Stopwatch.StartNew(); int asked = 0, laid = 0; var sb = new StringBuilder(); Physics.SyncTransforms();
            foreach (var row in table.Rows)
            {
                if (row.Text("near") != near) continue; int want = row.Whole("count"), got = 0; asked += want; string why = "";
                int litN = row.Whole("lit_n"); for (int i = 0; i < want; i++)
                {
                    Vector3 at = Vector3.zero; float d = 0f; bool wide = false, lit = i < litN && Place(row, near, i, true, out at, out d, out wide, out why); if (i < litN && !lit) { Short.Add($"{row.Id} {i + 1} is in no fire's light: {why}"); Debug.LogError($"CW finds by rule: {row.Id} {i + 1} has no place in a fire's light, laid without: {why}"); }
                    if (!lit && !Place(row, near, i, false, out at, out d, out wide, out why)) break; if (!Put(row, near, i, at, d, wide, out why)) break; All[All.Count - 1].Lit = lit; if (near == "sight") All[All.Count - 1].Line = LineSays(All[All.Count - 1]); got++;
                }
                laid += got; if (got < want) { Short.Add($"{row.Id} {got} of {want}: {why}"); Debug.LogError($"CW finds by rule: {row.Id} laid {got} of {want}: {why}"); }
                sb.Append(sb.Length > 0 ? "; " : "").Append(row.Id).Append(' ').Append(got); foreach (var t in All) if (t.Row == row.Id) sb.Append($" ({t.At.x:0.0}, {t.At.z:0.0} {t.FromM:0} m{(t.Wide ? " wide" : "")})");
            }
            float ms = (float)clock.Elapsed.TotalMilliseconds; WorstMs = Mathf.Max(WorstMs, ms); Debug.Log($"CW finds by rule, {near}: {laid} of {asked} laid in {ms:0} ms: {sb}"); return true;
        }

        static bool Place(TableRow row, string near, int n, bool lit, out Vector3 at, out float dist, out bool wide, out string why)
        {
            var S = r.S; var hull = near == "mid" || near == "tail" ? Hull(near) : null; at = Vector3.zero; dist = 0f; wide = false; why = "";
            if ((near == "mid" || near == "tail") && hull == null) { why = "the wreck has no such hull on this seed"; return false; }
            float lo = row.Number("from_m"), hi = row.Number("to_m"), apart = row.Number("apart_m"), litM = row.Number("lit_m"); int[] no = new int[9]; string[] word = { "outside the band", "water or no fine ground", "deep snow", "not level", "under the wreck, inside it or on no floor", "too near a fire, his place or his way", "too near another", "not free, not in sight or no way to it", "in no fire's light" };
            bool wake = near == "sight" && row.Text("what") == "rock"; // a hand rock: in sight from where he wakes; if no place in both bands is, in sight from the pile and said aloud
            int most = wake && !lit ? Tries * 3 : Tries * 2; for (int t = 0; t < most; t++)
            {
                wide = t >= Tries; float top = wide ? hi * WideX : hi; uint h = Hash(r.T.Seed, row.Id, n, t); Vector3 q;
                if (hull != null)
                {   // over the square round the hull, kept where its own outline is from..to away
                    float m = hull.Rad + top; q = new Vector3(hull.Centre.x + (U(h, 1) * 2f - 1f) * m, 0f, hull.Centre.y + (U(h, 2) * 2f - 1f) * m); var q2 = new Vector2(q.x, q.z);
                    if (hull.Inside(q2, lo) || !hull.Inside(q2, top)) { no[0]++; continue; } dist = Flat(q - new Vector3(hull.Centre.x, 0f, hull.Centre.y)).magnitude;
                }
                else { float a = U(h, 1) * Mathf.PI * 2f; dist = Mathf.Sqrt(Mathf.Lerp(lo * lo, top * top, U(h, 2))); q = r.HullBodyAt + new Vector3(Mathf.Sin(a) * dist, 0f, Mathf.Cos(a) * dist); }
                if (!Dry(q.x, q.z)) { no[1]++; continue; }
                float y = r.GroundY(q.x, q.z); if (y - r.T.Gen.Height(q.x, q.z) > (wide ? SnowMostWideM : SnowMostM)) { no[2]++; continue; }
                float clear = Mathf.Max(S.findClearM, 1.5f), c = Mathf.Min(Flat(r.HullFireAt - q).magnitude, Flat(r.HullBodyAt - q).magnitude, Flat(r.PileAt - q).magnitude); foreach (var fp in r.FirePoints) c = Mathf.Min(c, Flat(fp - q).magnitude);
                if (c < clear || DistSeg(q, r.HullBodyAt, r.PileAt) < (near == "nose" ? 0.6f : WayHalfM)) { no[5]++; continue; }
                bool close = false; foreach (var o in All) if (Flat(o.At - q).magnitude < apart) { close = true; break; } if (close) { no[6]++; continue; }
                bool sky = r.OpenSky(q.x, q.z); if (near != "nose" && !wake && !sky) { no[4]++; continue; } // a hand stone may lie on the hull's floor too
                if (!Rest(r, q.x, q.z, row.Text("what") == "plate" ? 0.75f : 0.35f, out float rest, out bool floor) || !sky && !floor) { no[4]++; continue; }
                if (floor) y = rest; else { float a = y, b = y; for (int k = 0; k < 8; k++) { float e = r.GroundY(q.x + Mathf.Sin(k * Mathf.PI / 4f) * 0.6f, q.z + Mathf.Cos(k * Mathf.PI / 4f) * 0.6f); a = Mathf.Min(a, e); b = Mathf.Max(b, e); } if (b - a > LevelM) { no[3]++; continue; } }
                q.y = y;
                if (lit && !LitAt(q, litM, out _, out _)) { no[8]++; continue; }
                float half = row.Text("what") == "plate" ? 0.75f : 0.3f; if (Physics.CheckCapsule(q + Vector3.up * (half + 0.15f), q + Vector3.up * Mathf.Max(half + 0.2f, 0.9f), half, ~0, QueryTriggerInteraction.Ignore)) { no[7]++; continue; }
                if (near == "sight" && !(wake && t < Tries * 2 ? SeenAwake(q) : Seen(q))) { no[7]++; continue; }
                if (wake && t >= Tries * 2) Debug.LogError($"CW finds by rule: {row.Id} {n + 1} has no place in sight from where he wakes, laid in sight from the pile");
                if (near == "nose") { var way = r.WayOnFoot(r.HullBodyAt, q); if (way == null) { no[7]++; continue; } }
                at = q; return true;
            }
            var sb = new StringBuilder("no free place in ").Append(most).Append(" tries ("); for (int k = 0; k < no.Length; k++) if (no[k] > 0) sb.Append(word[k]).Append(' ').Append(no[k]).Append(", "); why = sb.Append("nothing else)").ToString(); return false;
        }

        static bool Put(TableRow row, string near, int n, Vector3 at, float dist, bool wide, out string why)
        {
            why = ""; string what = row.Text("what"), holds = row.Text("holds"); float yaw = U(Hash(r.T.Seed, row.Id, n, -1), 3) * 360f; var th = new Thing { Row = row.Id, What = what, Near = near, At = at, FromM = dist, Wide = wide }; var cs = CraftSlice.On ? CraftSlice.I : null;
            switch (what)
            {
                case "crew_slumped": Spot(CrashWatchSettings.FindModel.CrewSlumped); break;
                case "crew_side": Spot(CrashWatchSettings.FindModel.CrewSide); break;
                case "locker": Spot(CrashWatchSettings.FindModel.LockerDown); break;
                case "kit_bag": Spot(CrashWatchSettings.FindModel.KitBag); break;
                case "ammo_case": if (!CrashWatchPatrol.I) { why = "the patrol part, which owns the cases, is off"; return false; } CrashWatchPatrol.I.AddCase($"{row.Id} {n + 1}", at, yaw, holds); break;
                case "rock": if (!items) { why = "the item part is not there"; return false; } th.Item = items.SetByHand("cobble", at, yaw, 640000 + All.Count); if (!th.Item) { why = "the item table has no cobble"; return false; } break;
                case "metal": case "cloth": case "powder": if (!cs) { why = "loose pieces need the switch craft.slice"; return false; } if (cs.LayOne(what == "metal" ? 0 : what == "cloth" ? 1 : 2, at, yaw) < 0) { why = "the crafting slice has not begun"; return false; } break;
                case "plate": if (!cs) { why = "plates need the switch craft.slice"; return false; } cs.LayPlate(at, yaw); Physics.SyncTransforms(); break;
                default: why = $"the word '{what}' is not known"; return false;
            }
            All.Add(th); return true;
            void Spot(CrashWatchSettings.FindModel m) => CrashWatchSearch.I.AddSpot(row.Id, m, at, yaw, holds);
        }
    }
}
