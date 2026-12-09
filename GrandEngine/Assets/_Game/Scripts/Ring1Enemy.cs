using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R6a: the one enemy (mechanics sheet section 8, the director's rules of 8 Dec). Behind ring1_on.
    //   A grey-box four-legged walker. It is a Raider (the same plain-data brain, stepping, view, collider the gun hits), with a
    //   brain of its own here: every think it asks Sides.Pick for a target (whoever shot it; else a fighter of another side within
    //   ring1_enemy_aggro_m 12; else the nearest building of another side, tie: more heat) and deals every hit through Sides.Hit.
    //   It never asks what a building is. Speed ring1_enemy_speed 7 (HARD-1; player run 6, walking while shooting 3). Dies to
    //   ring1_enemy_hits 5 pistol hits; ring1_enemy_hit 25 a hit, so 4 hits kill the player. A building takes 1 hp a second off
    //   its ring 1 toughness (Sides.BreakHp: 8 s, belt 2 s; the home heat source ring1_home_break_s 20 s).
    public static class Ring1Enemy
    {
        public static float Hp => Mathf.Max(1, Knobs.GetI("ring1_enemy_hits", 5)) * Fight.GunDamage;
        public static float AggroM => Knobs.Get("ring1_enemy_aggro_m", 12f);
        public static float LoseM => Knobs.Get("ring1_enemy_lose_m", 25f);
        // RAID-4: armour plates. ring1_enemy_plates plates, each worth ring1_enemy_plate_hp pistol hits; while any is on, a hit goes to the plates
        // and the body takes nothing. Defaults 4 x 0.5: two full hits strip it, so 5 hits to kill become 7.
        public static int Plates => Mathf.Max(0, Knobs.GetI("ring1_enemy_plates", 4));
        public static float PlateHp => Mathf.Max(0.01f, Knobs.Get("ring1_enemy_plate_hp", 0.5f)) * Fight.GunDamage;
        public static int HitsToKill(float dmg) { float a = Plates * PlateHp; return (a > 0f ? Mathf.CeilToInt(a / dmg - 1e-4f) : 0) + Mathf.CeilToInt(Hp / dmg - 1e-4f); }
        // FUN-1 flinch: a hit makes it stutter ring1_enemy_flinch_s at ring1_enemy_flinch_slow less speed. A new flinch may start only
        // flinch_s x slow / cap after the last one began, so under any rate of fire it loses at most ring1_enemy_flinch_cap of its speed.
        public static bool FlinchOn => Knobs.GetI("ring1_enemy_flinch_on", 1) == 1;
        public static float FlinchS => Mathf.Max(0f, Knobs.Get("ring1_enemy_flinch_s", 0.12f));
        public static float FlinchSlow => Mathf.Clamp01(Knobs.Get("ring1_enemy_flinch_slow", 0.6f));
        // FUN-1b (Lead): the jerk keeps its rhythm (a new one at most every ring1_enemy_flinch_gap_s); only the speed dip shrinks so that
        // under any rate of fire the loss stays under ring1_enemy_flinch_cap: dip = min(flinch_slow, cap x gap / flinch_s)
        public static float FlinchCap => Mathf.Clamp01(Knobs.Get("ring1_enemy_flinch_cap", 0.05f));
        public static float FlinchGap => Mathf.Max(FlinchS, Knobs.Get("ring1_enemy_flinch_gap_s", 0.48f));
        public static float FlinchDip => FlinchS > 0f ? Mathf.Min(FlinchSlow, FlinchCap * FlinchGap / FlinchS) : 0f;
        public static int KillScrap => Mathf.Max(0, Knobs.GetI("ring1_enemy_kill_scrap", 2)); // FUN-1: scrap a kill leaves (FUN-1b Lead: 2)
        // FUN-1e: the gun also tests each ring 1 raider against a box the size of the spiked model (the old collider was 1.1 m wide,
        // the legs spread 2.1 m, so about a third of point-blank shots on the visible raider went between the legs and missed). No
        // collider: plain maths, so how the raider blocks the player is unchanged. Returns the nearest raider the ray enters before maxD.
        public static Gleaner RayHit(Vector3 from, Vector3 dir, float maxD, out float dist)
        {
            dist = maxD; Gleaner best = null; if (Knobs.GetI("ring1_enemy_hit_box", 1) != 1) return null;
            var half = new Vector3(Knobs.Get("ring1_enemy_hit_w", 2f), Knobs.Get("ring1_enemy_hit_h", 1.6f), Knobs.Get("ring1_enemy_hit_l", 2.1f)) * 0.5f;
            var box = new Bounds(new Vector3(0f, half.y, 0f), half * 2f);
            foreach (var r in Raider.All)
            {
                if (!r.ring1 || r.dead || r.view == null) continue;
                var t = r.view.transform; if (Vector3.Dot(t.position - from, dir) <= 0f) continue; // behind the shooter
                var ray = new Ray(t.InverseTransformPoint(from), t.InverseTransformDirection(dir));
                if (!box.IntersectRay(ray, out float d)) continue;
                d = Mathf.Max(0f, d); if (d < dist) { dist = d; best = r.view; }
            }
            return best;
        }
        // FUN-1e: a short rising whine from the raider on its strike tell (made in code like the other feel sounds)
        public static void TellSoundAt(Vector3 at) { if (Knobs.Get("feel_on", 1f) > 0.5f && Knobs.Get("feel_tell_on", 1f) > 0.5f) Feel.FeelSound.At(Feel.FeelSound.Tell, at, Knobs.Get("feel_tell_vol", 0.9f)); }
        // RAID-FIX-1 (director 12-09: "all the enemies come in lines ... they even overlap each other ... looks very cheap"). Spacing only,
        // no new states. ring1_enemy_spacing 1: raiders keep ring1_enemy_sep_m apart (a body width and a bit) and steer round each other
        // (ring1_enemy_sep_steer); raiders on one target fan out, each on its own bearing round it ring1_enemy_fan_deg apart (ordered by the
        // side they are on, so paths do not cross), aiming at a point on that bearing that closes in as they near (ring1_enemy_fan_share of
        // the distance, at most ring1_enemy_fan_max_m out); a raid's raiders set off ring1_enemy_stagger_s apart (a shot starts one at once).
        // 0 = the old behaviour (R6b's 1.2 m push, straight at the target, all at once).
        public static bool SpacingOn => Knobs.GetI("ring1_enemy_spacing", 1) == 1;
        public static float SepM => Mathf.Max(0f, Knobs.Get("ring1_enemy_sep_m", 2.4f));
        public static float FanDeg => Knobs.Get("ring1_enemy_fan_deg", 28f);
        public static int Alive { get { int n = 0; foreach (var r in Raider.All) if (r.ring1 && !r.dead) n++; return n; } }

        // the test hook: n walkers at a point, spread on a small ring (Lead, tests, Play checks; R6b's visits call it too)
        public static List<Raider> Spawn(int n, Vector3 at, float spreadM = 0f, Vector3 side = default) // FUN-1b: spreadM > 0 puts the 2nd and later ones that far out; FUN-1d: side given = side by side across it (left, right, ...), all at the same distance out
        {
            var list = new List<Raider>();
            for (int i = 0; i < n; i++)
            {
                float a = i * 2.39996f, d = n > 1 ? (spreadM > 0f ? (i == 0 ? 0f : spreadM) : 1.2f + 0.4f * i) : 0f;
                var off = new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d);
                if (spreadM > 0f && side.sqrMagnitude > 1e-4f) { side.y = 0f; off = side.normalized * spreadM * ((i + 1) / 2) * (i % 2 == 1 ? 1f : -1f); }
                var r = Gleaner.Make(at + off, 0, false, false, ring1: true).r;
                r.raider = true; list.Add(r);
                if (SpacingOn && i > 0) r.r1Hold = i * Mathf.Max(0f, Knobs.Get("ring1_enemy_stagger_s", 0.4f)) * (0.75f + 0.5f * ((i * 0.618034f) % 1f)); // RAID-FIX-1: staggered arrivals
            }
            Telemetry.Log("ring1_spawn", "n", n, "x", at.x, "z", at.z);
            return list;
        }
    }

    public sealed partial class Raider : IFighter
    {
        public bool ring1;
        public IFighter r1Foe, r1Grudge;
        public IFighter r1Commit; public float r1CommitT; // PLAY-0b (Lead): the building it picked, kept until wrecked or ring1_enemy_commit_s passes
        IFighter r1Biting; // the building it is biting now (the first bite comes one bite_s after it arrives)
        float r1Think; bool r1InReach;
        float r1Armour = -1f; int r1PlatesOn; // RAID-4: armour left (hp) and plates still on; set at the first look
        public float Armour { get { if (r1Armour < 0f) { r1PlatesOn = ring1 && !heavy ? Ring1Enemy.Plates : 0; r1Armour = r1PlatesOn * Ring1Enemy.PlateHp; } return r1Armour; } }
        public int PlatesOn { get { _ = Armour; return r1PlatesOn; } }
        float r1FlinchT, r1Clock, r1FlinchNext; // FUN-1
        public float FlinchK => Ring1Enemy.FlinchS > 0f ? Mathf.Clamp01(r1FlinchT / Ring1Enemy.FlinchS) : 0f; // the view's jerk, 0..1
        public float R1FlinchMult => r1FlinchT > 0f ? 1f - Ring1Enemy.FlinchDip : 1f;
        public int Flinches; // tests
        public bool r1Leaving; // the raid is over for it: no building of another side left (sheet section 8)

        Side IFighter.Side => Side.Raiders;
        Vector3 IFighter.At => pos;
        bool IFighter.Down => dead || hp <= 0f;
        bool IFighter.Mobile => true;
        void IFighter.TakeHit(float dmg, Vector3 dir, IFighter by)
        {
            if (dead) return;
            if (Armour > 0f) // RAID-4: the plates take it; one falls each time the armour drops past a plate's worth
            {
                r1Armour = Mathf.Max(0f, r1Armour - dmg);
                int left = r1Armour <= 1e-4f ? 0 : Mathf.CeilToInt(r1Armour / Ring1Enemy.PlateHp - 1e-4f);
                if (left < r1PlatesOn)
                {
                    Telemetry.Log("ring1_enemy_plate", "off", r1PlatesOn - left, "left", left);
                    r1PlatesOn = left; if (view != null && view.r4) view.r4.Shed(left / (float)Mathf.Max(1, Ring1Enemy.Plates));
                }
            }
            else hp -= dmg;
            if (ring1 && Ring1Enemy.FlinchOn && r1Clock >= r1FlinchNext && Ring1Enemy.FlinchS > 0f) { r1FlinchT = Ring1Enemy.FlinchS; r1FlinchNext = r1Clock + Ring1Enemy.FlinchGap; Flinches++; } // FUN-1
            view?.Flash();
            if (by != null && (by.Mobile || (Turret1.On && by is Turret))) // shot: it and its group (every walker within ring1_enemy_pack_m of it) turn on the shooter (TUR-1: a turret too)
            {
                float pk = Knobs.Get("ring1_enemy_pack_m", 15f);
                foreach (var o in All) if (o == this || (o.ring1 && !o.dead && Flat(o.pos - pos).sqrMagnitude <= pk * pk)) o.TurnOn(by);
            }
            if (!heavy) { var push = Flat(dir).normalized * Knobs.Get("fight_hit_push_m", 0.12f); pos += push; prevPos += push; } // HEAVY-1: a shot does not move it off its line
            if (hp <= 0f) Kill(false);
        }

        void TurnOn(IFighter by)
        {
            if (heavy) return; // HEAVY-1: the heavy keeps its own target
            r1Grudge = r1Foe = by; r1Think = Knobs.Get("ring1_enemy_think_s", 0.5f); r1Hold = 0f;
            if (!by.Mobile) { r1Commit = by; r1CommitT = Knobs.Get("ring1_enemy_commit_s", 6f); } // TUR-1: a building that shot it (the turret) is committed to at once, so the old pick does not win the next think
        }

        // R6b (Lead): walkers keep a little room between them, so two on one target read as two (a cheap push apart)
        void TellSound() => Ring1Enemy.TellSoundAt(pos);
        public float r1Hold; // RAID-FIX-1: seconds before it sets off (the stagger)
        Vector3 r1FanDir; // RAID-FIX-1: its own bearing round its target (target -> it), zero = straight in
        public Vector3 FanDir => r1FanDir; // tests
        public static float FlatLen(Vector3 v) => new Vector2(v.x, v.z).magnitude;
        void Spread()
        {
            float sp = Ring1Enemy.SpacingOn ? Ring1Enemy.SepM : Knobs.Get("ring1_enemy_space_m", 1.2f);
            foreach (var o in All)
            {
                if (o == this || !o.ring1 || o.dead) continue;
                var d = Flat(pos - o.pos); float m = d.magnitude;
                if (m >= sp) continue;
                var away = m > 1e-3f ? d / m : Quaternion.Euler(0f, (GetHashCode() & 255) * 1.41f, 0f) * Vector3.forward;
                pos += away * (sp - m) * 0.5f;
            }
        }

        // RAID-FIX-1: steer round the raiders near it: away from each one inside 1.75 x sep_m, harder the closer
        Vector3 SepSteer()
        {
            float R = Ring1Enemy.SepM * 1.75f; if (R <= 0f) return Vector3.zero; var sum = Vector3.zero;
            foreach (var o in All)
            {
                if (o == this || !o.ring1 || o.dead) continue;
                var d = Flat(pos - o.pos); float m = d.magnitude; if (m >= R || m < 1e-3f) continue;
                sum += d / m * (1f - m / R);
            }
            return sum;
        }

        // RAID-FIX-1 fan-out: every raider on the same target (that is not the heavy) gets a slot, ordered by its side round the group's
        // mean bearing, and its bearing = that mean turned by (slot - middle) x fan_deg (capped at +-80). Picked every think.
        static readonly List<Raider> r1Group = new();
        void PickFan()
        {
            r1FanDir = Vector3.zero;
            if (!Ring1Enemy.SpacingOn || r1Foe == null || heavy) return;
            var at = r1Foe.At; r1Group.Clear(); var mean = Vector3.zero;
            foreach (var o in All) if (o.ring1 && !o.dead && !o.heavy && !o.r1Leaving && o.r1Foe == r1Foe) { r1Group.Add(o); var b = Flat(o.pos - at); if (b.sqrMagnitude > 1e-4f) mean += b.normalized; }
            if (r1Group.Count < 2) return;
            if (mean.sqrMagnitude < 1e-4f) mean = Flat(pos - at); if (mean.sqrMagnitude < 1e-4f) return; mean.Normalize();
            r1Group.Sort((a, b) => { float sa = Vector3.SignedAngle(mean, Flat(a.pos - at), Vector3.up), sb = Vector3.SignedAngle(mean, Flat(b.pos - at), Vector3.up); return sa != sb ? sa.CompareTo(sb) : a.id.CompareTo(b.id); });
            int k = r1Group.IndexOf(this), n = r1Group.Count;
            float off = Mathf.Clamp((k - (n - 1) * 0.5f) * Ring1Enemy.FanDeg, -80f, 80f);
            r1FanDir = Quaternion.Euler(0f, off, 0f) * mean;
        }

        // RAID-FIX-1: where it heads on its way in: its fan point (closing in with the distance), plus the steer round its neighbours
        Vector3 Approach(Vector3 to, float d, float reach)
        {
            var dir = to / Mathf.Max(0.001f, d);
            if (!Ring1Enemy.SpacingOn) return dir;
            float near = reach + 0.8f;
            if (r1FanDir.sqrMagnitude > 0.5f && d > near)
            {
                float out_ = Mathf.Clamp(d * Knobs.Get("ring1_enemy_fan_share", 0.55f), near, Knobs.Get("ring1_enemy_fan_max_m", 14f));
                var aim = Flat(r1Foe.At + r1FanDir * out_ - pos); if (aim.sqrMagnitude > 0.04f) dir = aim.normalized;
            }
            var w = dir + SepSteer() * Knobs.Get("ring1_enemy_sep_steer", 1.5f); w.y = 0f;
            return w.sqrMagnitude > 1e-4f ? w.normalized : dir;
        }

        // PLAY-0b (Lead call): once it picks a building it keeps it until that building is down or ring1_enemy_commit_s (6) passes;
        // a fighter it picks (the player in range, whoever shot it) still pulls it at once. 0 = re-pick every think (the old flipping).
        IFighter Commit(IFighter pick)
        {
            if (pick == null || pick.Mobile) return pick;
            if (r1Commit != null && !r1Commit.Down && r1CommitT > 0f) return r1Commit;
            r1Commit = pick; r1CommitT = Knobs.Get("ring1_enemy_commit_s", 6f); return pick;
        }

        // FUN-1c (Lead call): raiders split their targets. A building another living raider has picked is skipped if another one
        // stands within ring1_enemy_split_m of the taken one; if not, they share it. A fighter (the player in range) still pulls as before.
        static readonly HashSet<IFighter> r1Taken = new();
        IFighter Split(IFighter pick)
        {
            if (pick == null || pick.Mobile || Knobs.GetI("ring1_enemy_split", 1) != 1) return pick;
            if (pick == r1Grudge) return pick; // TUR-1: a grudge (the turret that shot it) is never split off to another building
            if (r1Commit != null && !r1Commit.Down && r1CommitT > 0f) return pick; // already committed: Commit keeps it
            r1Taken.Clear();
            foreach (var r in All) if (r != this && r.ring1 && !r.dead && r.r1Commit != null && !r.r1Commit.Down) r1Taken.Add(r.r1Commit);
            if (!r1Taken.Contains(pick)) return pick;
            var alt = Sides.PickBuilding(this, Knobs.GetI("ring1_enemy_target_smart", 1) == 1, r1Taken);
            float reach = Knobs.Get("ring1_enemy_split_m", 40f);
            if (alt != null && Flat(alt.At - pick.At).sqrMagnitude <= reach * reach) { Split_n++; return alt; } // reach counts from the taken building, not the raider
            return pick;
        }
        public static int Split_n; // tests/telemetry: picks moved off a taken building

        void Ring1Tick(float dt)
        {
            if (heavy) { HeavyTick(dt); return; } // HEAVY-1 (Ring1Heavy.cs)
            actT -= dt; r1Think -= dt; r1CommitT -= dt; r1Clock += dt; r1FlinchT -= dt;
            Spread();
            if (r1Hold > 0f) { r1Hold -= dt; if (r1Hold > 0f) return; } // RAID-FIX-1: the stagger
            if (r1Think <= 0f || r1Foe == null || r1Foe.Down)
            {
                r1Think = Knobs.Get("ring1_enemy_think_s", 0.5f);
                var was = r1Foe;
                r1Foe = Sides.Pick(this, Ring1Enemy.AggroM, Ring1Enemy.LoseM, r1Grudge, true, Knobs.GetI("ring1_enemy_target_smart", 1) == 1); // RAID-4
                r1Foe = Commit(Split(r1Foe)); // PLAY-0b, FUN-1c
                if (r1Foe != r1Grudge) r1Grudge = null; // out of reach or down: forgotten
                if (r1Foe != was && winding) { winding = false; view.SetTell(false); bodyScale = Vector3.one; }
                if (!r1Leaving && Sides.Pick(this, 0f, 0f, null) == null) { r1Leaving = true; r1Foe = null; view.SetTell(false); winding = false; bodyScale = Vector3.one; Telemetry.Log("ring1_enemy_leaves"); }
                PickFan(); // RAID-FIX-1
            }
            if (r1Leaving) { r1Foe = null; if (Flat(home - pos).magnitude < 1.5f) Remove(); else Step(Flat(home - pos).normalized, dt); return; } // back where it came from, then gone
            if (r1Foe == null) return;
            var to = Flat(r1Foe.At - pos); float d = to.magnitude;
            float reach = r1Foe.Mobile ? Knobs.Get("ring1_enemy_reach_m", 1.6f) : Knobs.Get("ring1_enemy_bite_reach_m", 1.3f);
            if (winding) // the strike's tell: a crouch, then the hit if the target is still in reach
            {
                windT -= dt; R1Face(r1Foe.At, dt);
                bodyScale = Vector3.Lerp(Vector3.one, new Vector3(1.15f, 0.72f, 1.05f), 1f - Mathf.Clamp01(windT / Mathf.Max(0.01f, windS)));
                if (windT > 0f) return;
                // RAID-3: with the raider body the hit lands when the spike tip does (OnStabHit); never later than
                // ring1_enemy_stab_wait_s past the windup, so a missing view never drops a hit
                if (view != null && view.r4 && !view.r4.Dead && !tipHit && windT > -Knobs.Get("ring1_enemy_stab_wait_s", 0.4f)) return;
                winding = false; view.SetTell(false); bodyScale = Vector3.one; Lunge(1f); Sfx.Bite();
                actT = Knobs.Get("ring1_enemy_swing_s", 1f);
                if (d <= reach + 0.6f) { Sides.Hit(r1Foe, Knobs.Get("ring1_enemy_hit", 25f), to.normalized, this); Telemetry.Log("ring1_enemy_hit"); }
                return;
            }
            // RAID-FIX-1: once in reach it stays put until the target is ring1_enemy_reach_hyst_m further (it no longer steps and stops on
            // alternate sim steps at the edge of its reach, which made the legs twitch)
            float hyst = r1InReach ? Mathf.Max(0f, Knobs.Get("ring1_enemy_reach_hyst_m", 0.35f)) : 0f;
            r1InReach = d <= reach + hyst;
            if (!r1InReach) { R1Step(Approach(to, d, reach), dt); return; } // HARD-1: limited turning
            R1Face(r1Foe.At, dt);
            float bite = Knobs.Get("ring1_enemy_bite_s", 1f); // a building loses 1 hp a second of biting
            if (!r1Foe.Mobile && r1Biting != r1Foe) { r1Biting = r1Foe; actT = bite; }
            if (actT > 0f) return;
            if (r1Foe.Mobile) { windS = windT = Knobs.Get("ring1_enemy_windup_s", 0.3f); winding = true; tipHit = false; view.SetTell(true); view.r4?.Stab(); TellSound(); return; } // RAID-3: the spike starts with the tell
            actT = bite; lastBite = age; Lunge(0.6f); Sfx.Bite();
            Sides.Hit(r1Foe, bite, to.normalized, this);
        }

        // RAID-FIX-1: in reach it turns to face its target at most ring1_enemy_face_dps (it snapped round every step before: a body
        // spinning ~400 deg/s under a planted stab foot whirled the legs); 0 = the snap, as before. Visual only: the hit is by distance.
        void R1Face(Vector3 at, float dt)
        {
            float dps = Knobs.Get("ring1_enemy_face_dps", 240f);
            if (dps <= 0f) { Face(at); return; }
            var d = Flat(at - pos); if (d.sqrMagnitude <= 0.01f) return;
            rot = Quaternion.RotateTowards(rot, Quaternion.LookRotation(d), dps * dt);
        }

        public bool tipHit; // RAID-3: the raider body's spike tip landed this strike (Gleaner sets it from OnStabHit)
        void Ring1Died(Vector3 p)
        {
            Fight.Kills++; if (raider) { Fight.LastKillAt = p; Fight.RaidKills++; }
            Sfx.Die(false);
            if (Ring1Enemy.KillScrap > 0) Sack.Leave(p, OreType.Scrap, Ring1Enemy.KillScrap); // FUN-1: a pickup among the pieces
            if (Application.isPlaying) { if (view != null && view.r4) { view.EyeFlare(false); view.r4.Die(); } else Gibs(p + Vector3.up * 0.8f, 6, 0.22f, new Color(0.35f, 0.35f, 0.37f), 4f, 4f); } // RAID-3: the raider falls to pieces
            Telemetry.Log("ring1_enemy_killed", "age_s", age);
            Remove();
        }
    }

    public partial class Gleaner
    {
        Transform[] legs;
        public Raider4Bench.Raider4Body r4; // RAID-3: the four-legged raider body (ring1_enemy_raider4 1); null = the grey box
        // R6a grey box: a body, a head, four legs that swing, one lantern
        void BuildWalker(Color dark)
        {
            if (r.heavy) { BuildHeavy(dark); return; } // HEAVY-1
            var col = gameObject.AddComponent<BoxCollider>(); col.size = new Vector3(1.1f, 1.4f, 2f); col.center = new Vector3(0, 0.8f, 0.1f);
            if (Knobs.GetI("ring1_enemy_raider4", 1) == 1) { r4 = Raider4Bench.Raider4Body.Attach(gameObject); if (r4) { var me = r; r4.OnStabHit += _ => { if (me != null) me.tipHit = true; }; return; } }
            var grey = new Color(0.4f, 0.4f, 0.42f);
            Prim.Shape(PrimitiveType.Cube, "Body", body, new Vector3(0.95f, 0.5f, 1.6f), new Vector3(0, 0.95f, 0), grey);
            Prim.Shape(PrimitiveType.Cube, "Head", body, new Vector3(0.5f, 0.42f, 0.5f), new Vector3(0, 1.05f, 0.95f), dark);
            legs = new Transform[4];
            for (int i = 0; i < 4; i++)
            {
                var pv = new GameObject("LegPivot").transform; pv.SetParent(body, false);
                pv.localPosition = new Vector3(i % 2 == 0 ? -0.42f : 0.42f, 0.8f, i < 2 ? 0.6f : -0.6f);
                Prim.Shape(PrimitiveType.Cube, "Leg", pv, new Vector3(0.16f, 0.8f, 0.16f), new Vector3(0, -0.4f, 0), dark);
                legs[i] = pv;
            }
            var l = Prim.Shape(PrimitiveType.Sphere, "Lantern", body, Vector3.one * 0.26f, new Vector3(0, 1.45f, 0.9f), Color.white);
            l.GetComponent<Renderer>().sharedMaterial = lantern;
        }

        // FUN-1e: on the strike tell the eye flares, so the tell reads in the dark. The eye is the Head mesh's material slot named Eye
        // (the skin's glowing eye): that slot glows ring1_enemy_tell_eye times brighter, a glowing ball (no collider) the eye's size times
        // ring1_enemy_tell_eye_size sits over it, and a short orange light (ring1_enemy_tell_light, 0 = none) lights the snow around it.
        Renderer eyeR; int eyeSlot = -1; Material eyeMat; GameObject eyeBall; Light eyeLight; static Material eyeHot; static int eyeVer = -1;
        public void EyeFlare(bool on)
        {
            if (!r4) return;
            if (eyeSlot < 0)
            {
                foreach (var rr in r4.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var ms = rr.sharedMaterials;
                    for (int i = 0; i < ms.Length; i++) if (ms[i] && ms[i].name.IndexOf("eye", System.StringComparison.OrdinalIgnoreCase) >= 0) { eyeR = rr; eyeSlot = i; eyeMat = ms[i]; break; }
                    if (eyeR) break;
                }
                if (!eyeR) { eyeSlot = 99; return; }
            }
            if (!eyeR) return;
            float k = Knobs.Get("ring1_enemy_tell_eye", 3f); on &= k > 0f;
            if (on && (!eyeHot || eyeVer != Knobs.Version)) { eyeVer = Knobs.Version; eyeHot = new Material(eyeMat) { name = "Raider4 eye (tell)" }; eyeHot.EnableKeyword("_EMISSION"); eyeHot.SetColor("_EmissionColor", eyeMat.GetColor("_EmissionColor") * k); }
            var mats = eyeR.sharedMaterials; if (eyeSlot < mats.Length) { mats[eyeSlot] = on ? eyeHot : eyeMat; eyeR.sharedMaterials = mats; }
            if (on && !eyeBall)
            {
                var mf = eyeR.GetComponent<MeshFilter>(); var sb = mf && mf.sharedMesh && eyeSlot < mf.sharedMesh.subMeshCount ? mf.sharedMesh.GetSubMesh(eyeSlot).bounds : new Bounds(Vector3.zero, Vector3.one * 0.1f);
                eyeBall = GameObject.CreatePrimitive(PrimitiveType.Sphere); eyeBall.name = "Eye flare"; Object.DestroyImmediate(eyeBall.GetComponent<Collider>());
                eyeBall.transform.SetParent(eyeR.transform, false); eyeBall.transform.localPosition = sb.center;
                eyeBall.transform.localScale = Vector3.one * Mathf.Max(sb.size.x, sb.size.y, sb.size.z);
                var br = eyeBall.GetComponent<Renderer>(); br.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                eyeLight = eyeBall.AddComponent<Light>(); eyeLight.type = LightType.Point; eyeLight.color = new Color(1f, 0.35f, 0.1f); eyeLight.shadows = LightShadows.None;
            }
            if (eyeBall)
            {
                eyeBall.SetActive(on);
                if (on)
                {
                    eyeBall.GetComponent<Renderer>().sharedMaterial = eyeHot;
                    var s0 = eyeBall.transform.localScale; float want = Mathf.Max(0.1f, Knobs.Get("ring1_enemy_tell_eye_size", 3f));
                    var mf = eyeR.GetComponent<MeshFilter>(); if (mf && mf.sharedMesh && eyeSlot < mf.sharedMesh.subMeshCount) { var sz = mf.sharedMesh.GetSubMesh(eyeSlot).bounds.size; eyeBall.transform.localScale = Vector3.one * Mathf.Max(sz.x, sz.y, sz.z) * want; }
                    float li = Knobs.Get("ring1_enemy_tell_light", 0f); eyeLight.enabled = li > 0f; eyeLight.intensity = li; eyeLight.range = Knobs.Get("ring1_enemy_tell_light_m", 4f);
                }
            }
        }

        void WalkerView(float dt)
        {
            if (r4)
            {
                bool mv = (r.pos - r.prevPos).sqrMagnitude > 1e-6f;
                float sp = Knobs.GetI("ring1_enemy_rig_real_speed", 1) == 1 ? Raider.FlatLen(r.pos - r.prevPos) / Sim.Dt : Knobs.Get("ring1_enemy_speed", 7f) * Ring1Pace.EnemyMult; // RAID-FIX-1: its real speed (it brakes in turns), not the full speed while it moves at all
                r4.SetMove(transform.position, body.rotation.eulerAngles.y, mv ? sp : 0f,
                    // RAID-FIX-1: the turn over one SIM step is a rate over the sim step (it was divided by the frame time: 3x too fast at
                    // 60 fps, 15x at 300, and a 180 deg snap read as ~10000 deg/s; the rig leans into a turn, so the body rolled right over)
                    Mathf.DeltaAngle(r.prevRot.eulerAngles.y, r.rot.eulerAngles.y) / (Knobs.GetI("ring1_enemy_rig_real_speed", 1) == 1 ? Sim.Dt : Mathf.Max(dt, 1e-3f)), null);
                if (r4.Rig) r4.Rig.Jerk = r.FlinchK; // FUN-1
                return;
            }
            if (legs == null) return;
            bool moving = (r.pos - r.prevPos).sqrMagnitude > 1e-6f;
            float rate = r.heavy ? 12f * Ring1Heavy.Speed / Mathf.Max(0.1f, Knobs.Get("ring1_enemy_speed", 7f)) : 12f; // the heavy: a slow swing matched to its 2 m/s
            float a = moving ? Mathf.Sin(phase * rate) * 35f : 0f; // diagonal pairs swing together
            for (int i = 0; i < 4; i++) legs[i].localRotation = Quaternion.Euler(i == 0 || i == 3 ? a : -a, 0f, 0f);
        }
    }
}
