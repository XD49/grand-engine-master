using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // M1-05 push 3 (dir-siphon-pack-v01; Systems - Siphon pack v01): the Siphon pack. A Siphon still never hunts unprovoked.
    //  - provoked: hit by the Master (a shot, a bash, the wrench, a stroke; not a turret), it turns ANGRY at him; a kneel finishes first
    //  - friends join: up to pack_join_max within pack_call_m, nearest first; each calls once; pack_angry_cap angry at most
    //  - anger ends pack_angry_s after the Master last hit it or a friend near it; then it goes back to work, sack and all
    //  - claw: pack_melee_slots claw at once (reach siphon_claw_m, every siphon_claw_period_s, siphon_claw_tell_s tell); the rest circle
    //  - downed: the hit that brings it to siphon_down_hp downs it (its sack spills); the next hit kills. The nearest calm friend
    //    within pack_help_m drops its sack and drags it home at x help_drag_mult; nobody in siphon_down_s = it gets up and runs
    //  - fear: fear_kills Siphon deaths within fear_window_s and fear_see_m = it runs; rout_share of the raid dead = all run.
    //    A frightened Siphon drops its sack (flee_drop_loot), ignores anger and does not come back this raid.
    public sealed partial class Raider
    {
        public bool PackSiphon => !ring1 && !brute && !hunter && !caller && !ranged && !v2 && Thief && Knobs.GetI("siphon_anger_on_hit", 1) == 1;
        public float packAngryT; public bool PackAngry => packAngryT > 0f;
        public bool angerPending, clawSlot, downed, dragging, scared;
        public Raider helper, helping;
        bool packCalled, packCounted;
        float clawCd, clawTell, downT, helpPollT;
        static readonly Vector3 DownScale = new Vector3(1.3f, 0.32f, 1.25f);

        // the raid's tally: deaths seen (fear), deaths and size (rout)
        public static float PackNow;
        public static int PackBase, PackSeen, PackDeaths, PackDowns, PackHelps, PackDragged, PackClaws, PackAngers;
        public static bool Routed;
        static readonly List<(float t, Vector3 p)> deaths = new List<(float, Vector3)>();

        public static void PackReset() { PackNow = 0f; PackBase = PackSeen = PackDeaths = PackDowns = PackHelps = PackDragged = PackClaws = PackAngers = 0; Routed = false; deaths.Clear(); }
        // Fight.StartRaid: a new raid (not one that overlaps a live one) starts a new rout count
        public static void PackRaidStart(int siphons, bool overlapping)
        {
            if (!overlapping) { PackBase = 0; PackDeaths = 0; Routed = false; PackSeen = 0; foreach (var r in All) if (!r.dead && r.raider && r.PackSiphon) { r.packCounted = true; PackSeen++; } }
            PackBase += Mathf.Max(0, siphons);
        }
        static void PackStep(float dt)
        {
            PackNow += dt;
            float keep = Knobs.Get("fear_window_s", 10f);
            while (deaths.Count > 0 && deaths[0].t < PackNow - keep) deaths.RemoveAt(0);
        }
        public static int AngryCount() { int n = 0; foreach (var r in All) if (!r.dead && r.PackAngry) n++; return n; }
        public static int SlotsUsed() { int n = 0; foreach (var r in All) if (!r.dead && r.clawSlot) n++; return n; }

        // a hit on a pack Siphon (Raider.Hit sends it here). master = the Master's (a turret's isn't)
        void PackHit(float dmg, Vector3 dir, bool master)
        {
            view.Flash();
            if (!downed && !Kneeling) { var push = Flat(dir).normalized * Knobs.Get("fight_hit_push_m", 0.12f); pos += push; prevPos += push; }
            hp -= dmg;
            if (hp <= 0f) { Kill(false); return; } // a downed one dies to the next hit (and an overkill kills outright)
            if (master) RefreshNear(); // anger lasts pack_angry_s from the Master's last hit on it or a friend near it
            if (!downed && hp <= Knobs.Get("siphon_down_hp", 1f)) GoDown();
            if (!master) return;
            if (downed) { CallFriends(); return; } // the hit that downs it still calls the pack
            if (scared) return; // only a frightened Siphon ignores anger (one going home with loot, or from a gone yard, turns)
            if (Kneeling) { angerPending = true; return; } // locked: a hit does not break the kneel; anger starts when it ends
            Anger(false);
        }

        void RefreshNear()
        {
            float r = Knobs.Get("pack_call_m", 12f), s = Knobs.Get("pack_angry_s", 8f);
            foreach (var g in All) if (!g.dead && g.PackAngry && Flat(g.pos - pos).sqrMagnitude <= r * r) g.packAngryT = Mathf.Max(g.packAngryT, s);
        }

        bool Anger(bool joined)
        {
            if (dead || downed || scared) return false;
            if (!PackAngry)
            {
                if (AngryCount() >= Knobs.GetI("pack_angry_cap", 8)) return false;
                if (helping != null) StopHelping();
                PackAngers++; Telemetry.Log("siphon_angry", "joined", joined, "angry", AngryCount() + 1);
            }
            packAngryT = Knobs.Get("pack_angry_s", 8f); idle = false; thinkT = 0f; fleeing = false; // when calm it thinks again (a full sack: home again)
            CallFriends();
            return true;
        }

        void CallFriends()
        {
            if (packCalled && Knobs.GetI("pack_call_once", 1) == 1) return;
            packCalled = true;
            float r = Knobs.Get("pack_call_m", 12f); int max = Knobs.GetI("pack_join_max", 4);
            var near = new List<Raider>();
            foreach (var g in All)
                if (g != this && !g.dead && g.PackSiphon && !g.downed && !g.scared && !g.PackAngry && !g.angerPending && g.helping == null && Flat(g.pos - pos).sqrMagnitude <= r * r) near.Add(g);
            var at = pos; near.Sort((a, b) => Flat(a.pos - at).sqrMagnitude.CompareTo(Flat(b.pos - at).sqrMagnitude));
            int n = 0;
            foreach (var g in near)
            {
                if (n >= max) break;
                if (g.Kneeling) { g.angerPending = true; n++; continue; }
                if (!g.Anger(true)) break; // the cap is full
                n++;
            }
        }

        void EndAnger()
        {
            bool was = PackAngry || clawSlot || clawTell > 0f;
            packAngryT = 0f; clawSlot = false;
            if (clawTell > 0f) { clawTell = 0f; view?.SetTell(false); bodyScale = Vector3.one; }
            if (was) { thinkT = 0f; Telemetry.Log("siphon_calm"); }
        }

        // the pack's part of the Siphon's tick; true = handled this tick
        bool PackTick(Engineer en, bool playerOk, float pd, float dt)
        {
            if (!PackSiphon) return false;
            if (!packCounted && raider) { packCounted = true; PackSeen++; }
            if (downed) { DownTick(dt); return true; }
            if (Routed && raider && !fleeing) Scare("rout"); // a raid that broke: late arrivals turn round too
            if (helping != null && HelpTick(dt)) return true;
            if (angerPending && !Kneeling) { angerPending = false; Anger(false); }
            if (!PackAngry) { if (clawSlot) EndAnger(); return false; }
            packAngryT -= dt;
            if (scared || !playerOk || packAngryT <= 0f) { EndAnger(); return false; }
            AngryTick(en, pd, dt);
            return true;
        }

        void AngryTick(Engineer en, float pd, float dt)
        {
            var mp = en.transform.position;
            Face(mp);
            if (clawTell > 0f)
            {
                clawTell -= dt;
                float tell = Mathf.Max(0.01f, Knobs.Get("siphon_claw_tell_s", 0.4f));
                bodyScale = Vector3.Lerp(Vector3.one, new Vector3(1.15f, 0.72f, 1.05f), 1f - Mathf.Clamp01(clawTell / tell));
                if (clawTell > 0f) return;
                clawTell = 0f; view.SetTell(false); bodyScale = Vector3.one; Lunge(1f); Sfx.Bite();
                clawCd = Knobs.Get("siphon_claw_period_s", 2f); PackClaws++;
                bool hit = pd < Knobs.Get("fight_siphon_lunge_m", 2.2f); // a roll out of reach dodges it
                if (hit) en.Hurt(HitDmg);
                Telemetry.Log("siphon_claw", "hit", hit, "dmg", hit ? HitDmg : 0f);
                return;
            }
            clawCd -= dt;
            if (!clawSlot && SlotsUsed() < Knobs.GetI("pack_melee_slots", 2)) clawSlot = true;
            if (clawSlot)
            {
                if (pd > Knobs.Get("siphon_claw_m", 1.6f)) { MoveTo(mp, dt); return; }
                if (clawCd <= 0f) { clawTell = Knobs.Get("siphon_claw_tell_s", 0.4f); view.SetTell(true); }
                return;
            }
            // no slot: circle at pack_circle_m, edging round
            var off = Flat(pos - mp); if (off.sqrMagnitude < 0.01f) off = Vector3.forward; off.Normalize();
            var at = mp + Quaternion.Euler(0f, 30f * orbitDir, 0f) * off * Knobs.Get("pack_circle_m", 3f);
            if (Flat(at - pos).magnitude > 0.4f) MoveTo(at, dt); else Face(mp);
        }

        // ---- downed / helped ----
        void GoDown()
        {
            downed = true; downT = Knobs.Get("siphon_down_s", 6f); helpPollT = 0f;
            EndAnger(); angerPending = false;
            if (helping != null) StopHelping();
            winding = false; tellT = 0f; view?.SetTell(false);
            if (loot.Count > 0) { Spill.MakeMixed(pos, new List<OreType>(loot)); loot.Clear(); }
            idle = false; wrecking = false; target = null; bodyScale = DownScale;
            PackDowns++; Telemetry.Log("siphon_downed", "hp", hp);
            FindHelper();
        }

        void FindHelper()
        {
            float r = Knobs.Get("pack_help_m", 10f), bd = r * r; Raider best = null;
            foreach (var g in All)
            {
                if (g == this || g.dead || !g.PackSiphon || g.downed || g.fleeing || g.PackAngry || g.angerPending || g.helping != null) continue;
                float d = Flat(g.pos - pos).sqrMagnitude; if (d <= bd) { bd = d; best = g; }
            }
            if (best == null) return;
            helper = best; best.helping = this; best.dragging = false;
            if (best.loot.Count > 0) { Spill.MakeMixed(best.pos, new List<OreType>(best.loot)); best.loot.Clear(); } // it drops its sack
            best.idle = false; best.wrecking = false; best.target = null;
            PackHelps++; Telemetry.Log("siphon_help");
        }

        void DownTick(float dt)
        {
            bodyScale = DownScale;
            if (helper != null && (helper.dead || helper.helping != this)) { helper = null; GetUp("helper_lost"); return; }
            if (helper != null && helper.dragging) return; // on its way home: the helper moves it
            downT -= dt;
            if (helper == null && (helpPollT -= dt) <= 0f) { helpPollT = 0.5f; FindHelper(); }
            if (downT <= 0f) GetUp("nobody");
        }

        void GetUp(string why)
        {
            downed = false; hp = Mathf.Max(hp, Knobs.Get("siphon_down_hp", 1f)); bodyScale = Vector3.one;
            if (helper != null) { helper.helping = null; helper.dragging = false; helper.thinkT = 0f; helper = null; }
            fleeing = true; scared = true; // up with 1 hp: home, and not back this raid
            Telemetry.Log("siphon_got_up", "why", why);
        }

        void StopHelping()
        {
            var d = helping; helping = null; dragging = false; thinkT = 0f;
            if (d != null && d.helper == this) d.helper = null;
        }

        // the helper's tick: go to the downed friend, then drag it home at x help_drag_mult
        bool HelpTick(float dt)
        {
            var d = helping;
            if (d == null || d.dead || !d.downed || d.helper != this) { StopHelping(); return false; }
            if (!dragging)
            {
                if (Flat(d.pos - pos).magnitude > 1.3f) { MoveTo(d.pos, dt); return true; }
                dragging = true; Telemetry.Log("siphon_drag");
            }
            MoveTo(home, dt);
            var back = Flat(rot * Vector3.back); if (back.sqrMagnitude < 0.01f) back = Vector3.back;
            d.pos = pos + back.normalized * 0.9f; d.rot = rot;
            if (Flat(home - pos).magnitude < 1.2f)
            {
                PackDragged++; Telemetry.Log("siphon_dragged_home");
                helping = null; dragging = false; d.helper = null;
                d.Escape(); Escape(); // both left with nothing
            }
            return true;
        }
        float DragMult => dragging ? Knobs.Get("help_drag_mult", 0.5f) : 1f;

        // ---- fear ----
        public void Scare(string why)
        {
            if (dead || downed || (fleeing && scared)) return;
            scared = true; fleeing = true; EndAnger(); angerPending = false;
            if (helping != null) StopHelping();
            if (Knobs.GetI("flee_drop_loot", 1) == 1 && loot.Count > 0) { Spill.MakeMixed(pos, new List<OreType>(loot)); loot.Clear(); }
            idle = false; wrecking = false; target = null;
            Telemetry.Log("siphon_fear", "why", why);
        }

        // Kill: a pack Siphon died at p
        void PackDied(Vector3 p)
        {
            EndAnger();
            if (helping != null) StopHelping(); // the friend it was dragging gets up and runs (DownTick)
            if (helper != null) { helper.helping = null; helper.dragging = false; helper.thinkT = 0f; helper = null; }
            deaths.Add((PackNow, p));
            if (raider) PackDeaths++;
            float share = Knobs.Get("rout_share", 0.5f); int size = Mathf.Max(PackBase, PackSeen);
            if (raider && !Routed && share > 0f && size > 0 && PackDeaths >= share * size)
            {
                Routed = true; Telemetry.Log("siphon_rout", "dead", PackDeaths, "of", size);
                foreach (var g in All.ToArray()) if (g != this && g.raider && g.PackSiphon) g.Scare("rout");
                return;
            }
            int k = Knobs.GetI("fear_kills", 6); float m = Knobs.Get("fear_see_m", 25f), w = Knobs.Get("fear_window_s", 10f);
            if (k <= 0) return;
            foreach (var g in All.ToArray())
            {
                if (g == this || g.dead || !g.PackSiphon || g.fleeing || g.downed) continue;
                int n = 0; foreach (var dd in deaths) if (dd.t >= PackNow - w && Flat(dd.p - g.pos).sqrMagnitude <= m * m) n++;
                if (n >= k) g.Scare("fear");
            }
        }
    }
}
