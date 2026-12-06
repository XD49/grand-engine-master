using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Knocker v2 (Systems "Knocker v2 spec v01", approved for now by the director 5 Dec): the Charger feel. FIGHT GYM ONLY.
    // A Raider with v2 set; only FightGym's "knocker v2" row sets it (MakeV2), so the real game's Knocker and raid mix are
    // untouched. Where the spec changes a live fight_knocker_* row (hp, walk, tell, charge speed, charge hit) v2 reads its own
    // knocker_v2_* copy, so the real game's Locked 0.6 s tell stays as it is. Knob names follow the spec, except the cone's
    // min/max (knocker_charge_cone_min_m / _max_m) and the run length (knocker_charge_run_m): the spec used _max_m for both.
    //   Armour zones (spec §2): the front plate, hammer arm and head shutter bounce the starter gun and the turret (pen 1);
    //   the slit (open only in a tell) x2; shin plates x0.5 (10 hp, then off), bare leg x1.5 (15 hp, then a limp: x0.5 speed,
    //   no charge); sides/claw x1; back x1.5; back core x2.5. Leg damage goes to the leg, not the body (60 hp).
    //   Behaviour (spec §3): walk 3 m/s, face you at 90 deg/s within 30 m; the charge tell 0.8 s (plant, three knocks, slit
    //   open, tracks at 120 deg/s) when you're in its +-30 deg cone at 6-26 m with line of sight, or you hit it; the charge to
    //   13 m/s over 0.5 s, turning 25 deg/s, until it passes you / 30 m / 3 s; a 10 m/s^2 overshoot; a 1.6 s stumble turning
    //   round at 60 deg/s; a solid building in the way takes 20 and stuns it 2.5 s; small things are trampled; 4 s cool-down.
    //   Close in: the kept smash (reach 4 m). Behind it for 1 s within 3 m: the back-kick (0.5 s tell, 20 + a 4 m shove).
    //   The knockdown (spec §3.4) is kept here (KnockedDown); Engineer.Move reads it with one line (queued for Coder 1).
    //   Not done: the hit-marker colours are UI.
    public sealed partial class Raider
    {
        public bool v2;
        // ---- the knockdown hook (spec §3.4). The Engineer is a shared file, so the state lives here and Engineer.Move() reads it
        // with one line (the Lead queues it for Coder 1):   var m = RevLock || Raider.KnockedDown(id) ? Vector2.zero : In.Move();
        static readonly Dictionary<int, float> downUntil = new Dictionary<int, float>();
        public static System.Action<int, float> OnPlayerKnockdown; // (player id, seconds): for a fall anim / camera later
        public static bool KnockedDown(int player) => downUntil.TryGetValue(player, out var t) && Sim.Time < t && t - Sim.Time <= K("knocker_knockdown_s", 1.2f) + 0.05f; // sim time; a stale entry from an earlier world (Sim.Time reset) never counts
        public static void ClearKnockdowns() => downUntil.Clear();
        // set / clear a knockdown (the charge hit uses it; tests too). s <= 0 clears it
        public static void SetKnockdown(int player, float s) { if (s > 0f) downUntil[player] = Sim.Time + s; else downUntil.Remove(player); }
        public enum KState { Walk, Tell, Charge, Brake, Stumble, Stun, Kick }
        public KState ks;
        public float ksT, chargeV, chargeRun, chargeCd, behindT; // public for the Gym checks
        Building chargeB, turSeen; bool chargeHitDone; float turScanT;
        readonly HashSet<int> trampled = new HashSet<int>(); // this charge's victims (one damage command each)
        public float shinL, shinR, legL, legR;
        public bool limp;
        public bool SlitOpen => v2 && (ks == KState.Tell || winding);

        public const int ZPlate = 0, ZArm = 1, ZHead = 2, ZSlit = 3, ZShin = 4, ZLeg = 5, ZSide = 6, ZBack = 7, ZCore = 8;
        public static readonly string[] ZoneNames = { "plate", "arm", "head", "slit", "shin", "leg", "side", "back", "core" };
        // Gym counters (FightGym shows them; Clear resets)
        public static readonly int[] ZoneShots = new int[9];
        public static readonly float[] ZoneDmg = new float[9];
        public static int V2Tells, V2Charges, V2ChargeHits, V2Walls, V2Kicks, V2KickHits, V2LegBreaks, V2Smashes;
        public static float V2LastOvershootM, V2LastWindowS; // the punish window: from passing you (or the wall hit) to walking again
        float winStart;
        public static void ResetV2Stats()
        {
            downUntil.Clear();
            System.Array.Clear(ZoneShots, 0, 9); System.Array.Clear(ZoneDmg, 0, 9);
            V2Tells = V2Charges = V2ChargeHits = V2Walls = V2Kicks = V2KickHits = V2LegBreaks = V2Smashes = 0; V2LastOvershootM = 0f; V2LastWindowS = 0f;
        }

        // the Gym's status line
        public static string V2Status()
        {
            Raider k = null; foreach (var r in All) if (r.v2 && !r.dead) { k = r; break; }
            string live = k == null ? "no v2 alive" : $"hp {k.hp:0}/{k.MaxHp:0} {k.ks}{(k.limp ? " LIMP" : "")}  shins {k.shinL:0}/{k.shinR:0}  legs {k.legL:0}/{k.legR:0}  cd {Mathf.Max(0f, k.chargeCd):0.0}";
            var z = ""; for (int i = 0; i < 9; i++) if (ZoneShots[i] > 0) z += $" {ZoneNames[i]} {ZoneShots[i]}/{ZoneDmg[i]:0}";
            return $"{live} | tells {V2Tells}, charges {V2Charges} (hit you {V2ChargeHits}, walls {V2Walls}, overshoot {V2LastOvershootM:0.0} m, punish window {V2LastWindowS:0.0} s), smashes {V2Smashes}, kicks {V2Kicks} (hit {V2KickHits}), legs {V2LegBreaks}\nshots/dmg by zone:{(z.Length > 0 ? z : " none")}";
        }

        static float K(string k, float d) => Knobs.Get(k, d);
        static float S => Mathf.Max(0.3f, K("fight_knocker_model_m", 5.4f) / 5.4f); // the spec's sizes are for a 5.4 m Knocker
        float V2Speed => K("knocker_v2_speed", 3f) * (limp ? K("knocker_limp_mult", 0.5f) : 1f);
        static float ShoveV(float m) => Mathf.Sqrt(2f * 30f * Mathf.Max(0f, m)); // Engineer.knock decays at 30 m/s^2: v for m metres
        Vector3 Fwd => rot * Vector3.forward;

        // FightGym: turn a just-made Knocker into a v2 (hp, legs, the spec's collider: capsule r 1.25 h 5 + the hammer box)
        public void MakeV2()
        {
            v2 = true; hp = MaxHp; ks = KState.Walk;
            shinL = shinR = K("knocker_shin_hp", 10f); legL = legR = K("knocker_leg_hp", 15f);
            if (view == null) return;
            var go = view.gameObject; float s = S;
            foreach (var c in go.GetComponents<Collider>()) Object.Destroy(c);
            var cap = go.AddComponent<CapsuleCollider>(); cap.radius = 1.25f * s; cap.height = 5f * s; cap.center = new Vector3(0f, 2.5f * s, 0f);
            var box = go.AddComponent<BoxCollider>(); box.size = Vector3.one * 1.4f * s; box.center = new Vector3(1.78f * s, 1.2f * s, 0f);
        }

        // ---------------- armour zones ----------------
        public int Zone(Vector3 at, Vector3 dir)
        {
            float s = S;
            var l = Quaternion.Inverse(rot) * (at - pos); // x right (the hammer side), y up, z forward
            var d = Flat(dir); if (d.sqrMagnitude < 0.0001f) d = -Fwd; d.Normalize();
            float face = Vector3.Dot(Fwd, -d), fc = K("knocker_front_cos", 0.707f);
            bool front = face > fc, back = face < -fc;
            if (front && SlitOpen && Mathf.Abs(l.x) < 0.4f * s && Mathf.Abs(l.y - 3.6f * s) < 0.075f * s) return ZSlit;
            if (l.y > 3.3f * s) return ZHead;
            if (l.y < 1.0f * s) return front && (l.x < 0f ? shinL : shinR) > 0f ? ZShin : ZLeg;
            if (l.x > 1.0f * s) return ZArm;
            if (front) return l.x < -1.2f * s ? ZSide : ZPlate; // the claw, outside the plate, is a side hit
            if (back) return Mathf.Abs(l.x) < 0.45f * s && l.y > 2.4f * s && l.y < 3.2f * s ? ZCore : ZBack;
            return ZSide;
        }

        // a hit with no point (melee, turret): the body's surface facing the shot, at torso height (under the core)
        public Vector3 SurfacePoint(Vector3 dir) { var d = Flat(dir); if (d.sqrMagnitude < 0.0001f) d = -Fwd; return pos - d.normalized * 1.25f * S + Vector3.up * 1.9f * S; }

        // returns false for a bounce (no damage)
        public static bool GunShot; // set by Fight.HostShoot: the gun's bounce sound is played by the view (hit sounds v02)
        public bool HitV2(float dmg, Vector3 dir, Vector3 at) => HitV2(dmg, dir, at, false, default);
        // byTurret: a turret round from "shooter" (it charges that turret, never you)
        public bool HitV2(float dmg, Vector3 dir, Vector3 at, bool byTurret, Vector3 shooter)
        {
            if (dead) return false;
            int z = Zone(at, dir);
            float m; bool left = (Quaternion.Inverse(rot) * (at - pos)).x < 0f;
            switch (z)
            {
                case ZPlate: m = K("knocker_plate_mult", 0f); break;
                case ZArm: m = K("knocker_arm_mult", 0f); break;
                case ZHead: m = K("knocker_head_mult", 0f); break;
                case ZSlit: m = K("knocker_slit_mult", 2f); break;
                case ZShin: m = K("knocker_shin_mult", 0.5f); break;
                case ZLeg: m = K("knocker_leg_mult", 1.5f); break;
                case ZBack: m = K("knocker_back_mult", 1.5f); break;
                case ZCore: m = K("knocker_core_mult", 2.5f); break;
                default: m = 1f; break;
            }
            float dd = dmg * m;
            ZoneShots[z]++; ZoneDmg[z] += dd;
            bool bounce = dd <= 0f;
            Telemetry.Log("knocker_zone_hit", "zone", ZoneNames[z], "dmg", dd, "bounce", bounce);
            Provoke(true);
            V2Provoked(byTurret, shooter);
            if (bounce) { if (!GunShot) Sfx.Chip(); return false; } // the ping: it must sound useless (the gun's bounce sound is the view's: Fight.ShowShot)
            view.Flash();
            if (z == ZShin)
            {
                if (left) { shinL -= dd; if (shinL <= 0f) { shinL = 0f; Telemetry.Log("knocker_shin_break", "side", "left"); Sfx.Bite(); } }
                else { shinR -= dd; if (shinR <= 0f) { shinR = 0f; Telemetry.Log("knocker_shin_break", "side", "right"); Sfx.Bite(); } }
                return true;
            }
            if (z == ZLeg)
            {
                if (left) legL -= dd; else legR -= dd;
                if (!limp && (legL <= 0f || legR <= 0f))
                {
                    limp = true; V2LegBreaks++; Telemetry.Log("knocker_leg_break", "side", left ? "left" : "right");
                    Sfx.Squeal(true); Gibs(pos + Vector3.up * 0.6f * S, 6, 0.25f, new Color(0.15f, 0.12f, 0.16f), 3f, 2f);
                    if (ks == KState.Tell || ks == KState.Charge) { ks = KState.Stumble; ksT = K("knocker_stumble_s", 1.4f); view.SetTell(false); winStart = age; }
                }
                return true;
            }
            hp -= dd;
            if (hp <= 0f) Kill(false);
            return true;
        }

        // hit while walking: tell + charge if it can, else it just turns to you (Walk faces you anyway)
        void V2Provoked(bool byTurret, Vector3 shooter)
        {
            if (ks != KState.Walk || winding || limp || chargeCd > 0f || hp <= 0f) return;
            if (byTurret)
            {
                var b = Grid.At(Grid.ToTile(shooter)); // a grid turret; a Gym practice turret isn't a building: no charge
                if (b != null && IsTurret(b) && !b.wrecked && b.Alive) StartTell(b);
                return;
            }
            var en = Engineer.I; if (!en || en.Dead) return;
            StartTell(null);
        }

        void StartTell(Building turret)
        {
            chargeB = turret; ks = KState.Tell; ksT = 0f; knocksDone = 0; V2Tells++;
            float tell = K("knocker_v2_charge_tell_s", 0.8f);
            view.SetTell(true); if (animated) view.PlayAnim("hit_react", 1f);
            Sfx.KnockerTell(view.gameObject);
            Fight.OnKnockerTell?.Invoke(view.transform.position, tell);
            Telemetry.Log("knocker_tell", "s", tell, "at", turret != null ? "turret" : "player");
        }

        Vector3 ChargeGoal(Engineer en) => chargeB != null ? chargeB.Centre : en ? en.transform.position : pos + Fwd * 10f;
        void TurnTo(Vector3 at, float dps, float dt) { var d = Flat(at - pos); if (d.sqrMagnitude > 0.01f) rot = rootRot = Quaternion.RotateTowards(rot, Quaternion.LookRotation(d), dps * dt); }

        // line of sight over the grid (solid buildings block)
        bool Sees(Vector3 to, Building target = null)
        {
            var d = Flat(to - pos); float n = d.magnitude; if (n < 0.01f) return true; d /= n;
            for (float t = 1.5f * S; t < n - 0.5f; t += 0.5f) { var b = Grid.At(Grid.ToTile(pos + d * t)); if (b != null && b != target && !b.wrecked && Gleaner.Solid(b)) return false; } // its target's own tiles don't block
            return true;
        }
        bool InCone(Vector3 at, out float dist)
        {
            var d = Flat(at - pos); dist = d.magnitude;
            return dist >= K("knocker_charge_cone_min_m", 6f) && dist <= K("knocker_charge_cone_max_m", 26f) && Vector3.Angle(Fwd, d) <= K("knocker_charge_cone_deg", 30f);
        }

        // the v2 brain; false = fall through to the shared Knocker code (smash, goal walking, wall smashing)
        bool V2Tick(Engineer en, bool playerOk, float pd, float dt)
        {
            if (chargeCd > 0f) chargeCd -= dt;
            var p = pos; float s = S;
            switch (ks)
            {
                case KState.Tell:
                {
                    float tell = K("knocker_v2_charge_tell_s", 0.8f);
                    ksT += dt;
                    while (knocksDone < Gleaner.TellKnocks && ksT >= Gleaner.KnockAt(knocksDone, tell))
                    { knocksDone++; Lunge(0.35f); Gibs(p + Fwd * 1.2f * s, 3, 0.12f, new Color(0.45f, 0.38f, 0.3f), 2f, 1.5f); } // dust from the scrape
                    TurnTo(ChargeGoal(en), K("knocker_tell_track_dps", 120f), dt);
                    if (ksT >= tell)
                    {
                        view.SetTell(false);
                        if (hp <= 0f || (chargeB == null && !playerOk)) { ks = KState.Walk; return true; }
                        ks = KState.Charge; ksT = 0f; chargeV = 0f; chargeRun = 0f; chargeHitDone = false; trampled.Clear(); V2Charges++;
                        Telemetry.Log("knocker_charge_start", "at", chargeB != null ? "turret" : "player");
                    }
                    return true;
                }
                case KState.Charge:
                {
                    ksT += dt;
                    float vmax = K("knocker_v2_charge_speed", 13f);
                    chargeV = Mathf.Min(vmax, chargeV + vmax / Mathf.Max(0.05f, K("knocker_charge_accel_s", 0.5f)) * dt);
                    if (chargeB != null && (chargeB.wrecked || !chargeB.Alive)) chargeB = null;
                    TurnTo(ChargeGoal(en), K("knocker_charge_turn_dps", 25f), dt);
                    if (ChargeStep(dt)) return true; // hit something solid: stunned
                    if (!chargeHitDone && playerOk) ChargeContact(en);
                    if (ksT - dt < 0.1f || ((int)(ksT * 8f) != (int)((ksT - dt) * 8f))) Lunge(0.25f); // the thunder of fast knocks (body)
                    bool passed = chargeB == null && playerOk && Vector3.Dot(Fwd, Flat(en.transform.position - pos)) < 0f;
                    if (passed || chargeRun >= K("knocker_charge_run_m", 30f) || ksT >= K("knocker_charge_max_s", 3f))
                    {
                        ks = KState.Brake; ksT = 0f; chargeRun = 0f; winStart = age;
                        if (!chargeHitDone) Telemetry.Log("knocker_charge", "result", "miss");
                    }
                    return true;
                }
                case KState.Brake:
                {
                    chargeV = Mathf.MoveTowards(chargeV, 0f, K("knocker_overshoot_brake", 13f) * dt);
                    if (ChargeStep(dt)) return true;
                    if ((int)(chargeRun * 2f) != (int)((chargeRun - chargeV * dt) * 2f)) Gibs(p, 1, 0.12f, new Color(0.45f, 0.38f, 0.3f), 1f, 0.5f); // the skid
                    if (chargeV <= 0f) { V2LastOvershootM = chargeRun; ks = KState.Stumble; ksT = K("knocker_stumble_s", 1.4f); }
                    return true;
                }
                case KState.Stumble:
                    ksT -= dt;
                    if (playerOk) TurnTo(en.transform.position, K("knocker_recover_dps", 60f), dt);
                    if (ksT <= 0f) { ks = KState.Walk; chargeCd = K("knocker_charge_cd_s", 4f); V2LastWindowS = age - winStart; }
                    return true;
                case KState.Stun:
                    ksT -= dt;
                    bodyOff = new Vector3(Mathf.Sin(age * 25f) * 0.06f, 0f, 0f) * s; // dazed rattle
                    if (ksT <= 0f) { ks = KState.Walk; chargeCd = K("knocker_charge_cd_s", 4f); V2LastWindowS = age - winStart; }
                    return true;
                case KState.Kick:
                {
                    ksT -= dt;
                    bodyOff = -Fwd * 0.25f * s * (1f - Mathf.Clamp01(ksT / K("knocker_kick_tell_s", 0.5f))); // the foot lifts back
                    if (ksT > 0f) return true;
                    view.SetTell(false); ks = KState.Walk; behindT = 0f; V2Kicks++;
                    if (playerOk && Behind(en, out var away)) { en.Hurt(K("knocker_kick_hit", 20f) * HitMult); en.Knock(away * ShoveV(K("knocker_kick_shove_m", 4f))); V2KickHits++; Lunge(-0.6f); Telemetry.Log("knocker_kick", "hit", true); }
                    else Telemetry.Log("knocker_kick", "hit", false);
                    return true;
                }
            }
            // ---- Walk ----
            if (winding) return false; // the smash in progress (shared code)
            if (playerOk && Behind(en, out _)) behindT += dt; else behindT = 0f;
            if (behindT >= K("knocker_kick_behind_s", 1f))
            {
                ks = KState.Kick; ksT = K("knocker_kick_tell_s", 0.5f); view.SetTell(true); Sfx.Cough(); // the steam hiss (placeholder)
                return true;
            }
            if (!limp && chargeCd <= 0f)
            {
                if (playerOk && InCone(en.transform.position, out _) && Sees(en.transform.position)) { StartTell(null); return true; }
                if ((turScanT -= dt) <= 0f) { turScanT = K("fight_knocker_turret_scan_s", 0.25f); turSeen = NearestTurret(p, K("knocker_turret_m", 40f)); } // throttled: not every sub-step
                var tu = turSeen != null && !turSeen.wrecked ? turSeen : null;
                if (tu != null && InCone(tu.Centre, out _) && Sees(tu.Centre, tu)) { StartTell(tu); return true; }
            }
            if (playerOk && pd < K("knocker_v2_smash_reach_m", 4f))
            {
                // the smash (shared code) only when you're in front; else it turns to you at its own pace (so its back can be camped, and kicked)
                if (Vector3.Angle(Fwd, Flat(en.transform.position - p)) < 45f) return false;
                TurnTo(en.transform.position, K("knocker_face_dps", 90f), dt); return true;
            }
            if (playerOk && pd < K("knocker_face_m", 30f) && Sees(en.transform.position))
            {
                TurnTo(en.transform.position, K("knocker_face_dps", 90f), dt);
                var f = Fwd;
                var b = Grid.At(Grid.ToTile(p + f * 1.5f * s));
                if (b != null && !b.wrecked && Gleaner.Solid(b)) return false; // a wall in the way: the shared code smashes it
                pos += f * V2Speed * dt;
                return true;
            }
            return false;
        }

        bool Behind(Engineer en, out Vector3 away)
        {
            var d = Flat(en.transform.position - pos); away = d.sqrMagnitude > 0.0001f ? d.normalized : -Fwd;
            return Vector3.Dot(Fwd, d) < 0f && d.magnitude < 1.25f * S + K("knocker_kick_m", 3f);
        }

        // one step of the charge or the skid; true if it hit something solid (and is now stunned)
        bool ChargeStep(float dt)
        {
            var f = Fwd; float s = S; var rt = Vector3.Cross(Vector3.up, f);
            // the 2.5 m body: three probes across its front (centre and both shoulders), not one tile
            Building b = null;
            if (chargeV > 1f)
                for (int i = -1; i <= 1 && b == null; i++)
                {
                    var c = Grid.At(Grid.ToTile(pos + f * 1.6f * s + rt * (i * 1.0f * s)));
                    if (c == null || c.wrecked) continue;
                    if (Gleaner.Solid(c)) b = c;
                    else if (K("knocker_trample", 1f) > 0f && trampled.Add(c.id)) { Cmds.DamageBuilding(c.id, 999f, DmgSource.Brute); Telemetry.Log("knocker_trample", "kind", c.GetType().Name); } // once per victim
                }
            if (b != null)
            {
                {
                    Cmds.DamageBuilding(b.id, K("knocker_charge_build_dmg", 20f) * HitMult, DmgSource.Brute);
                    bool tur = IsTurret(b);
                    ks = KState.Stun; ksT = K("knocker_wall_stun_s", 2.5f); chargeV = 0f; V2Walls++; winStart = age;
                    Telemetry.Log("knocker_charge", "result", tur ? "turret" : "wall");
                    Gibs(pos + f * 1.5f * s + Vector3.up * 1.5f * s, 8, 0.25f, new Color(0.4f, 0.4f, 0.42f), 4f, 3f);
                    Sfx.Bite(); Lunge(1f);
                    var en = Engineer.I; if (en && Flat(en.transform.position - pos).sqrMagnitude < 900f) IsoCamera.Kick(0.35f);
                    return true;
                }
            }
            float step = chargeV * dt;
            pos += f * step; chargeRun += step;
            // Swarmlings' bigger cousins in the way are shoved aside, no damage
            foreach (var g in All)
            {
                if (g == this || g.dead) continue;
                var o = Flat(g.pos - pos); if (o.sqrMagnitude > 4f * s * s || Vector3.Dot(o, f) < 0f) continue;
                var side = Vector3.Cross(Vector3.up, f) * (Vector3.Dot(o, Vector3.Cross(Vector3.up, f)) >= 0f ? 1f : -1f);
                g.Shove(side * 6f * dt, 0f);
            }
            return false;
        }

        void ChargeContact(Engineer en)
        {
            var l = Quaternion.Inverse(rot) * Flat(en.transform.position - pos); float s = S;
            if (l.z < 0f || l.z > 1.25f * s + 0.6f || Mathf.Abs(l.x) > 1.5f * s) return; // its front, 3 m wide
            chargeHitDone = true; V2ChargeHits++;
            var side = Vector3.Cross(Vector3.up, Fwd) * (l.x >= 0f ? 1f : -1f);
            en.Hurt(K("knocker_v2_charge_hit", 60f) * HitMult);
            float kd = K("knocker_knockdown_s", 1.2f);
            if (kd > 0f) { SetKnockdown(en.id, kd); OnPlayerKnockdown?.Invoke(en.id, kd); }
            en.Knock((side + Fwd * 0.3f).normalized * ShoveV(K("knocker_shove_m", 6f))); // mostly sideways: it runs on past you
            IsoCamera.Kick(0.5f); Sfx.Bite();
            Telemetry.Log("knocker_charge", "result", "hit");
        }
    }
}
