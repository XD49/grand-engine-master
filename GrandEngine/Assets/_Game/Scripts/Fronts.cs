using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // R3 smoke fronts (Locked ld-raid-routes R3 + ld-court-r3; numbers: reports/Systems - R3 smoke fronts numbers.md "Final R3 knob values").
    // A raid comes out of a front: a fog bank (on screen: the Blow-by) front_w_m wide in an open face's sector at the map edge.
    // Each raid the front moves front_shift 30-60 deg (0-30 while a nest stands, and within nest_front_pull_deg of it).
    // Big raids (raid points >= front2_points) come from 2 fronts, 60/40, the second at least front2_min_deg away.
    // Holes: a front chews at most front_holes_max holes (2 / 3 / 4 by tier); a group joins its front's hole within
    // front_gather_m; past the cap, its front's nearest hole. raid_fronts 0 = the old side-based raids.
    // Bearings: degrees, 0 = south, +90 = east (as Layout's ring bearings).
    public static class Fronts
    {
        public static bool On => Knobs.GetI("raid_fronts", 1) == 1;
        public class Front { public int id; public float deg, width; public BlowBy bank; public readonly List<Building> holes = new List<Building>(); }
        public static readonly List<Front> Live = new List<Front>();
        public static float Last = float.NaN;
        static int nextId;
        // Systems R3: clearing a nest buys quiet: raid points drop nest_clear_relief for the next nest_clear_raids raids
        public static int Relief;
        public static void NestCleared() => Relief = Knobs.GetI("nest_clear_raids", 2);
        public static int Relieve(int points)
        {
            if (Relief <= 0) return points;
            Relief--;
            return Mathf.Max(1, Mathf.RoundToInt(points * (1f - Mathf.Clamp01(Knobs.Get("nest_clear_relief", 0.2f)))));
        }
        public static void Reset()
        {
            Last = float.NaN; Live.Clear(); nextId = 0; Relief = 0;
            foreach (var b in Object.FindObjectsByType<BlowBy>()) if (b) Object.Destroy(b.gameObject);
        }

        public static Vector3 Dir(float deg) => new Vector3(Mathf.Sin(deg * Mathf.Deg2Rad), 0, -Mathf.Cos(deg * Mathf.Deg2Rad));
        public static float DegOf(Vector3 p) => Mathf.Atan2(p.x, -p.z) * Mathf.Rad2Deg;
        public static bool OpenAt(float deg) => Fight.Open[Fight.SideOfPos(Dir(deg))];
        static float FaceDeg(int s) => s == 2 ? 0f : s == 1 ? 90f : s == 0 ? 180f : -90f;
        static float Wrap(float d) => Mathf.Repeat(d + 180f, 360f) - 180f;

        public static int Tier { get { int n = 0; foreach (var t in Pacing.Tiers) if (t.reachedAt >= 0) n = Mathf.Max(n, t.index); return n; } }
        public static int HolesMax => Tier >= 3 ? Knobs.GetI("front_holes_max_t3", 4) : Tier >= 2 ? Knobs.GetI("front_holes_max_t2", 3) : Knobs.GetI("front_holes_max", 2);
        public static float OfflineShare => Tier >= 2 ? Knobs.Get("group_offline_share_t2", 0.33f) : Knobs.Get("group_offline_share", 0.25f);
        public static float TellFar => Tier >= 2 ? Knobs.Get("front_tell_far_s_t2", 20f) : Knobs.Get("front_tell_far_s", 30f);
        public static float TellNear => Knobs.Get("front_tell_near_s", 10f);
        public static float GatherM => Knobs.Get("front_gather_m", 12f);
        public static float Width(int points) { float lo = Knobs.Get("front_w_m", 30f); return Mathf.Clamp(lo + points / 10f * Knobs.Get("front_w_per_10pts_m", 1f), lo, Knobs.Get("front_w_max_m", 60f)); }
        public static float Far => Fight.EdgeFar;

        // the next front's bearing: a shift from the last one, inside the open sectors (pulled to a standing nest)
        public static float Pick(Vector3? nestAt)
        {
            float lo = Knobs.Get("front_shift_min_deg", 30f), hi = Knobs.Get("front_shift_max_deg", 60f), pull = Knobs.Get("nest_front_pull_deg", 30f), nd = 0f;
            bool nest = nestAt.HasValue;
            if (nest) { nd = DegOf(nestAt.Value); lo = 0f; hi = Knobs.Get("front_shift_nest_max_deg", 30f); }
            var open = new List<int>(); for (int s = 0; s < 4; s++) if (Fight.Open[s]) open.Add(s);
            if (open.Count == 0) return Last = 0f;
            if (float.IsNaN(Last) || !OpenAt(Last))
            {
                float d0 = nest ? nd + Random.Range(-pull, pull) : FaceDeg(open[Random.Range(0, open.Count)]) + Random.Range(-30f, 30f);
                return Last = OpenAt(d0) ? Wrap(d0) : FaceDeg(open[0]);
            }
            for (int i = 0; i < 40; i++)
            {
                float d = Last + Random.Range(lo, hi) * (Random.value < 0.5f ? -1f : 1f);
                if (nest && Mathf.Abs(Mathf.DeltaAngle(d, nd)) > pull) continue;
                if (!OpenAt(d)) continue;
                return Last = Wrap(d);
            }
            // boxed in (one open face is 90 deg wide): the far edge of the sector, as far from the last front as it gets
            float best = Last, bd = -1f;
            for (float d = -180f; d < 180f; d += 5f)
            {
                if (!OpenAt(d) || (nest && Mathf.Abs(Mathf.DeltaAngle(d, nd)) > pull)) continue;
                float g = Mathf.Abs(Mathf.DeltaAngle(d, Last)); if (g > bd) { bd = g; best = d; }
            }
            return Last = best;
        }
        // a second front at least front2_min_deg from the first, in an open sector; NaN if there is none
        public static float PickSecond(float first)
        {
            float min = Knobs.Get("front2_min_deg", 90f);
            for (int i = 0; i < 60; i++) { float d = Random.Range(-180f, 180f); if (OpenAt(d) && Mathf.Abs(Mathf.DeltaAngle(d, first)) >= min) return d; }
            return float.NaN;
        }

        public static Front Add(float deg, float width)
        {
            var f = new Front { id = nextId++, deg = deg, width = width };
            if (Knobs.GetI("blowby_on", 1) == 1) f.bank = BlowBy.Make(deg, width, Far + 4f);
            Live.Add(f);
            return f;
        }
        public static Front Get(int id) { foreach (var f in Live) if (f.id == id) return f; return null; }

        // a group's point on its front: a random spot along the width (spread = an off-line group's turn), never in a sealed sector
        public static Vector3 GroupPoint(int id, float spread)
        {
            var f = Get(id); if (f == null) return Fight.Out(Fight.RaidSide >= 0 ? Fight.RaidSide : 2) * Far;
            var d = Dir(f.deg + spread); var across = new Vector3(-d.z, 0, d.x);
            for (int i = 0; i < 6; i++)
            {
                var p = d * Far + across * Random.Range(-f.width * 0.5f, f.width * 0.5f);
                if (Fight.Open[Fight.SideOfPos(p)]) return p;
            }
            return d * Far;
        }
        // an off-line turn that stays in the open sectors (flipped, else none)
        public static float Offline(float deg, float off)
        {
            if (off == 0f || OpenAt(deg + off)) return off;
            return OpenAt(deg - off) ? -off : 0f;
        }

        // the far beat: dust all along the front. The near beat (front_tell_near_s before they come): the shriek, the bank rolls in.
        public static void FarBeat()
        {
            foreach (var f in Live)
            {
                var d = Dir(f.deg); var across = new Vector3(-d.z, 0, d.x);
                for (int i = -1; i <= 1; i++) RaidFx.Dust(d * Far + across * (f.width * 0.4f * i), 3);
            }
            IsoCamera.Kick(0.12f);
        }
        public static void NearBeat()
        {
            foreach (var f in Live)
            {
                if (f.bank) f.bank.Roll();
                var d = Dir(f.deg); var across = new Vector3(-d.z, 0, d.x);
                for (int i = -2; i <= 2; i++) RaidFx.Dust(d * (Far - 6f) + across * (f.width * 0.22f * i), 2);
                RaidFx.Birds(d * (Far - 10f));
            }
            IsoCamera.Kick(0.25f); // the shriek is gone (Sound 12-03: the raid warning at the call is the sound)
        }
        public static void EndRaid() { foreach (var f in Live) if (f.bank) f.bank.Thin(); Live.Clear(); }

        // holes per front
        public static void AddHole(int id, Building w) { var f = Get(id); if (f != null && w != null && !f.holes.Contains(w)) f.holes.Add(w); }
        public static int HoleCount(int id) { var f = Get(id); return f == null ? 0 : f.holes.Count; }
        public static Building HoleNear(int id, Vector3 p, float r)
        {
            var f = Get(id); if (f == null) return null;
            Building best = null; float bd = r * r;
            foreach (var w in f.holes)
            {
                if (!Building.Live(w) || w.wrecked) continue; // plain-data base: a removed wall is no longer Unity-null
                var v = w.Centre - p; v.y = 0; if (v.sqrMagnitude < bd) { bd = v.sqrMagnitude; best = w; }
            }
            return best;
        }
    }

    // The Blow-by, look A (Locked): a rolling bank, a dense dark wall of Cold Smoke about front_w wide and 10-15 m deep.
    // It rises at the far beat, rolls blowby_roll_m toward the engine from the near beat, and thins after the raid.
    public class BlowBy : MonoBehaviour
    {
        static Material mat;
        readonly List<Transform> puffs = new List<Transform>(); readonly List<float> sizes = new List<float>(); readonly List<Vector3> homes = new List<Vector3>();
        Vector3 inward; float grow, rolled, age; bool rolling, thinning;
        public static BlowBy Make(float deg, float width, float far)
        {
            if (!mat) { var sh = Shader.Find("Sprites/Default"); mat = sh ? new Material(sh) { color = new Color(0.13f, 0.14f, 0.16f, 0.86f) } : Prim.Mat(new Color(0.13f, 0.14f, 0.16f)); }
            var d = Fronts.Dir(deg);
            var go = new GameObject("BlowBy");
            go.transform.position = d * far; go.transform.rotation = Quaternion.LookRotation(-d);
            var b = go.AddComponent<BlowBy>(); b.inward = -d;
            int n = Mathf.Max(4, Mathf.CeilToInt(width / 3.2f));
            for (int row = 0; row < 3; row++)
                for (int i = 0; i < n; i++)
                {
                    float s = Random.Range(5f, 8.5f) * (row == 0 ? 0.85f : 1f);
                    var home = new Vector3(-width * 0.5f + (i + 0.5f) * width / n + Random.Range(-1f, 1f), s * 0.3f, -row * 4.5f - Random.Range(0f, 2f));
                    var p = GameObject.CreatePrimitive(PrimitiveType.Sphere); p.name = "Smoke";
                    Prim.Kill(p.GetComponent<Collider>());
                    var r = p.GetComponent<Renderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    p.transform.SetParent(go.transform, false); p.transform.localPosition = home; p.transform.localScale = Vector3.zero;
                    b.puffs.Add(p.transform); b.sizes.Add(s); b.homes.Add(home);
                }
            return b;
        }
        public void Roll() => rolling = true;
        public void Thin() => thinning = true;
        void Update()
        {
            float dt = Time.deltaTime; age += dt;
            grow = Mathf.MoveTowards(grow, thinning ? 0f : 1f, dt / (thinning ? 8f : 5f));
            if (thinning && grow <= 0f) { Destroy(gameObject); return; }
            if (rolling && !thinning && rolled < Knobs.Get("blowby_roll_m", 12f)) { float m = dt * 1.3f; rolled += m; transform.position += inward * m; }
            for (int i = 0; i < puffs.Count; i++)
            {
                float w = 1f + 0.07f * Mathf.Sin(age * 0.6f + i * 1.7f);
                puffs[i].localScale = new Vector3(1.25f, 0.8f, 1f) * sizes[i] * grow * w;
                puffs[i].localPosition = homes[i] + new Vector3(Mathf.Sin(age * 0.3f + i) * 0.6f, 0f, Mathf.Sin(age * 0.45f + i * 0.7f) * 0.8f);
            }
        }
    }
}
