using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R6b: heat numbers and visits (mechanics sheet section 7). Behind ring1_on.
    //   Every machine gives its heat number (Building.HeatNumber: drill ring1_heat_drill 15, smelter ring1_heat_smelter 5) off into
    //   the ONE shared field as a point with no warm radius; the home heat source (10) and a lit field burner (10) are points there
    //   already. A site = heat points close together (within ring1_site_link_m of each other); its heat = the sum. The visits read
    //   only the field, never a kind. Every site, home included, gets visits:
    //     interval = ring1_visit_base_s 360 - ring1_visit_step_s 60 per ring1_visit_heat_step 25 heat, never under ring1_visit_min_s 180
    //     size     = ring1_visit_base_n 1 + 1 per ring1_visit_heat_per_n 15 heat
    //   ring1_visit_call_s 20 before a visit a far call sounds from the side they will come from (no marker). They come out of the
    //   fog: fog_far_m + ring1_visit_fog_pad_m from the site, on a random side.
    public static class Ring1Visits
    {
        public class Site { public Vector3 at; public float heat; public int points; public float t; public bool called; public Vector3 dir; public int came; } // came: visits this site has had (FUN-1b)
        public static readonly List<Site> Sites = new List<Site>();
        public const string MachinePoint = "machine";
        public static int Visits;              // tests / telemetry
        public static int HomeVisits;          // TUR-1 (Lead 12-09): raids on the home site only (the turret unlock counts these, not field-site raids)
        public static bool IsHome(Site s) { var d = s.at - ColdRule.HomePos; // PLAY3-4: follows the base under the one rule
            d.y = 0f; return d.sqrMagnitude <= BuildCircle.BaseM * BuildCircle.BaseM; }
        public static float PlayT;             // W2: play seconds since the ring started (the first-visit gate)
        public static float FirstS => Knobs.Get("ring1_first_visit_min_s", 720f);
        public static System.Action<Site> Called, Came; // tests (and a hook for the HUD later: none now, no marker)
        static float syncT;

        public static float LinkM => Knobs.Get("ring1_site_link_m", 12f);
        public static float CallS => Knobs.Get("ring1_visit_call_s", 20f);
        public static float IntervalS(float heat) =>
            Mathf.Max(Knobs.Get("ring1_visit_min_s", 180f),
                Knobs.Get("ring1_visit_base_s", 360f) - Knobs.Get("ring1_visit_step_s", 60f) * Mathf.Floor(heat / Mathf.Max(1f, Knobs.Get("ring1_visit_heat_step", 25f))));
        public static int Size(float heat) => Knobs.GetI("ring1_visit_base_n", 1) + Mathf.FloorToInt(heat / Mathf.Max(1f, Knobs.Get("ring1_visit_heat_per_n", 15f)));
        // FUN-1b (Lead): raids grow. With ring1_visit_grow 1 a site's k-th visit brings min(k, ring1_visit_grow_max 3) raiders instead of
        // ring1_visit_base_n, plus the heat extra as before: 1, 2, 3, 3... They come ring1_visit_spread_m apart so they do not stack.
        public static bool Grow => Knobs.GetI("ring1_visit_grow", 1) == 1;
        public static int SizeAt(Site s) => !Grow ? Size(s.heat) : Size(s.heat) - Knobs.GetI("ring1_visit_base_n", 1) + Mathf.Clamp(s.came + 1, 1, Turret1.RaidCap(Mathf.Max(1, Knobs.GetI("ring1_visit_grow_max", 3)))); // TUR-1: ring1_visit_grow_max_turret while a turret stands
        public static float FromM => Knobs.Get("fog_far_m", 60f) + Knobs.Get("ring1_visit_fog_pad_m", 6f);

        public static void Reset() { Sites.Clear(); Visits = 0; HomeVisits = 0; syncT = 0f; PlayT = 0f; }

        // the machines' heat numbers into the shared field (dropped and put back each sync)
        public static void SyncMachines()
        {
            Heat.Points.RemoveAll(p => p.name == MachinePoint);
            foreach (var b in Grid.all)
            {
                if (b.wrecked || !b.Alive) continue;
                float h = b.HeatNumber;
                if (h > 0f) Heat.Points.Add(new Heat.Point { pos = b.Centre, r = 0f, heat = h, name = MachinePoint });
            }
        }

        // sites from the field: points with a heat number, linked when within LinkM of each other; a site keeps its clock while
        // its centre stays within LinkM of where it was
        public static void BuildSites()
        {
            var pts = new List<Heat.Point>();
            foreach (var p in Heat.Points) if (p.heat > 0f) pts.Add(p);
            int n = pts.Count; var group = new int[n];
            for (int i = 0; i < n; i++) group[i] = i;
            float l2 = LinkM * LinkM;
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                {
                    var d = pts[i].pos - pts[j].pos; d.y = 0f;
                    if (d.sqrMagnitude > l2) continue;
                    int a = Root(group, i), b = Root(group, j); if (a != b) group[b] = a;
                }
            var made = new Dictionary<int, Site>();
            for (int i = 0; i < n; i++)
            {
                int g = Root(group, i);
                if (!made.TryGetValue(g, out var s)) made[g] = s = new Site();
                s.at += pts[i].pos * pts[i].heat; s.heat += pts[i].heat; s.points++;
            }
            var old = new List<Site>(Sites); Sites.Clear();
            foreach (var s in made.Values)
            {
                s.at /= s.heat; s.at.y = 0f;
                Site was = null; float bd = l2;
                foreach (var o in old) { var d = o.at - s.at; d.y = 0f; if (d.sqrMagnitude <= bd) { bd = d.sqrMagnitude; was = o; } }
                if (was != null) { s.t = was.t; s.called = was.called; s.dir = was.dir; s.came = was.came; old.Remove(was); }
                Sites.Add(s);
            }
        }
        static int Root(int[] g, int i) { while (g[i] != i) i = g[i] = g[g[i]]; return i; }

        public static void Tick(float dt)
        {
            if (!Ring1.On || dt <= 0f) return;
            syncT -= dt; PlayT += dt; Start1.Tick(dt);
            if (syncT <= 0f) { syncT = 1f; SyncMachines(); BuildSites(); }
            foreach (var s in Sites)
            {
                if (Start1.RaidsHeld) { s.t = 0f; s.called = false; continue; } // START-1: no raid before the first stove is lit
                s.t += dt;
                float iv = IntervalS(s.heat);
                // W2 (Lead): no visit before play minute 12 - a base wiped while the player still learns to mine is a loss loop.
                // The clock is held so the first visit lands at ring1_first_visit_min_s at the earliest; later visits unchanged.
                if (Start1.On) s.t = Start1.HoldClock(Visits, iv, s.t); // START-1: the first raid lands ring1_zero_first_raid_s after the first lit stove; then the usual clocks
                else if (PlayT < FirstS) s.t = Mathf.Min(s.t, iv - (FirstS - PlayT));
                if (!s.called && s.t >= iv - CallS) Call(s);
                if (s.t >= iv) { Come(s); s.t = 0f; s.called = false; }
            }
        }

        // the far call: a sound from the side they will come from, out in the fog; no marker
        static void Call(Site s)
        {
            s.called = true;
            float a = Random.value * Mathf.PI * 2f; s.dir = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            if (Application.isPlaying && !Feel.FeelCore.MuteOld("horn")) Sfx.RaidWarningAt(s.at + s.dir * FromM, "ring1");
            Telemetry.Log("ring1_far_call", "heat", s.heat, "x", s.at.x, "z", s.at.z);
            Called?.Invoke(s);
        }

        public static void Come(Site s) // public for tests (TUR-1)
        {
            if (!s.called) Call(s); // a site that was born less than CallS before its visit still gets its call
            int n = Start1.On ? Start1.RaidSize(Visits, SizeAt(s)) : SizeAt(s); s.came++; // START-1: the first raid is one raider; START-1b: the first two, then two
            Start1.OnRaid(Visits);
            Ring1Enemy.Spawn(n, s.at + s.dir * FromM, Grow ? Knobs.Get("ring1_visit_spread_m", 4f) : 0f, Vector3.Cross(Vector3.up, s.dir)); // FUN-1d: side by side, all at the fog edge
            Visits++;
            bool home = IsHome(s); if (home) HomeVisits++;
            if (home) Turret1.OnVisit(); // TUR-1: the turret recipe opens when home raid ring1_turret_unlock_raids comes
            if (home && Ring1Heavy.Due(HomeVisits)) Ring1Heavy.Spawn(s.at + s.dir * FromM); // HEAVY-1: with every third raid on HOME (a far site sends none)
            Telemetry.Log("ring1_visit", "n", n, "heat", s.heat, "interval_s", IntervalS(s.heat));
            Came?.Invoke(s);
        }
    }
}
