using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Camp
{
    // SFX-1 (Lead 12-17): placeholder sounds for Survival_Loop's actions; the levels are guesses, modest.
    // SFX-2 (Lead 12-17): the named events come from Coder 2's LoopSound.Played (one map below, id -> clip, volume, pitch);
    // only what LoopSound does not name stays watched here: rounds off / splits, the pack, catching, footsteps, shiver, the loops.
    public sealed class LoopSfx : MonoBehaviour
    {
        WoodFireRig rig; WoodAxe axe; LoopRig loop; LoopInventory inv; LoopCraft craft; OneRig one; ColdBody cold; MoveBody body;
        int rounds, splits, burning = -1; bool pack, ready, hooked; string said = "";
        Vector3 lastFeet; float stepM, shiverT, catchT, refusedT = -9f, coldBreathT;
        // LoopSound id -> (clip, volume, pitch, 2D). Clips with no own recording take the nearest one (a guess); tool_break is played by
        // LoopCraft itself through Sfx, so it is not mapped here (it would sound twice)
        static readonly System.Collections.Generic.Dictionary<string, (string clip, float vol, float pitch, bool flat)> map =
            new System.Collections.Generic.Dictionary<string, (string, float, float, bool)>
        {
            { LoopSound.PunchHit, ("fist_thud_wood", 0.6f, 1f, false) }, { LoopSound.AxeHit, ("axe_chop_wood", 0.7f, 1f, false) },
            { LoopSound.AxeCut, ("axe_chop_wood", 0.6f, 1.08f, false) }, { LoopSound.TreeFalls, ("tree_fall_snow", 0.9f, 1f, false) },
            { LoopSound.TreeLands, ("log_drop_snow", 1f, 0.55f, false) }, { LoopSound.CraftAxe, ("stone_clack", 0.5f, 1f, true) },
            { LoopSound.BenchSet, ("stone_drop_snow", 0.5f, 0.9f, false) }, { LoopSound.BenchPiece, ("log_drop_snow", 0.5f, 1f, false) },
            { LoopSound.BenchBuilt, ("log_drop_snow", 0.8f, 0.75f, false) }, { LoopSound.SledgeMade, ("wood_crack", 0.6f, 0.85f, false) },
            { LoopSound.PickUp, ("pickup_rustle", 0.5f, 1f, false) }, { LoopSound.PutDown, ("pickup_rustle", 0.35f, 0.9f, false) },
            { LoopSound.DragEnd, ("log_drop_snow", 0.4f, 0.9f, false) }, { LoopSound.Throw, ("pickup_rustle", 0.35f, 1.2f, false) },
            { LoopSound.FireEmbers, ("wood_crack", 0.4f, 0.7f, false) }, { LoopSound.FireDies, ("wood_catch_fire", 0.4f, 0.55f, false) },
            { LoopSound.FireCatches, ("wood_catch_fire", 0.6f, 1f, false) }, { LoopSound.OutOfBreath, ("heavy_breathing", 0.5f, 1f, true) },
            { LoopSound.Refused, ("cant_thud", 0.5f, 1f, true) },
        };
        public static int Voiced; // the gate reads it: LoopSound events turned into a clip
        void OnDisable() { if (hooked) { LoopSound.Played -= Heard; hooked = false; } }
        void Heard(string id, Vector3 at)
        {
            if (!map.TryGetValue(id, out var m)) return;
            if (id == LoopSound.Refused) refusedT = Time.time;
            Voiced++; if (m.flat) Sfx.Play2D(m.clip, m.vol, m.pitch); else Sfx.Play(m.clip, at, m.vol, m.pitch);
        }
        AudioSource fireS, fireB, windL, windB, drag; bool wasBliz; float blizFrom = -99f;
        static readonly string[] refuse = { "too heavy", "is full", "too strong", "too thin", "too hot", "needs ", "nothing ", "too far", "only wood", "too tired", "will not", "cannot", "can't", "no room" };

        void LateUpdate()
        {
            if (!ready)
            {
                rig = GetComponent<WoodFireRig>(); axe = GetComponent<WoodAxe>(); loop = GetComponent<LoopRig>(); inv = GetComponent<LoopInventory>(); craft = GetComponent<LoopCraft>(); cold = GetComponent<ColdBody>();
                one = FindAnyObjectByType<OneRig>(); if (!rig || !rig.Ready || !one || !one.Ready || one.Valley.Player == null) return;
                body = one.Valley.Player.GetComponent<MoveBody>(); lastFeet = one.Valley.Player.transform.position; Sync(); ready = true;
                if (!hooked) { LoopSound.Played += Heard; hooked = true; }
                if (!GetComponent<FallHurt>()) gameObject.AddComponent<FallHurt>(); // FALL-1: a drop hurts, is heard and seen
                fireS = Sfx.Loop("fire_small_loop", "fire small"); fireB = Sfx.Loop("fire_big_loop", "fire big"); drag = Sfx.Loop("drag_wood_snow_loop", "drag");
                windL = Sfx.Loop("wind_light_loop", "wind light", false); windB = Sfx.Loop("wind_blizzard_loop", "wind blizzard", false);
                return;
            }
            var pt = one.Valley.Player.transform; var me = pt.position; var ahead = me + pt.forward * 1.2f + Vector3.up;
            // what LoopSound does not name: a round coming off, a split, the pack, the fire-hold's own refusals
            if (axe && axe.RoundsOff > rounds) Sfx.Play("wood_crack", ahead, 0.6f);
            if (axe && axe.Splits > splits) Sfx.Play("wood_split_axe", ahead, 0.7f);
            if (inv && inv.PackShown != pack) Sfx.Play2D("cloth_pack_open", inv.PackShown ? 0.45f : 0.3f);
            if (rig.LastSay != said) { said = rig.LastSay; var l = said.ToLowerInvariant(); if (Time.time - refusedT > 0.3f) foreach (var r in refuse) if (l.Contains(r)) { Sfx.Play2D("cant_thud", 0.5f); break; } }
            // a piece catching: the burning count of a fire went up
            int b = 0; WoodGroupAt(out var hot, ref b);
            if (burning >= 0 && b > burning && Time.time > catchT) { catchT = Time.time + 0.6f; Sfx.Play("wood_catch_fire", hot, 0.5f); }
            burning = b; Sync();
            // footsteps in the snow: one per 0.75 m walked on the ground
            var d = me - lastFeet; lastFeet = me; float flat = new Vector2(d.x, d.z).magnitude;
            if (flat < 2f && Mathf.Abs(d.y) < 0.3f) { stepM += flat; if (stepM >= 0.75f) { stepM = 0f; Sfx.Play("footstep_snow", me, 0.35f); } }
            // the body: shivering, out of breath
            if (cold && cold.Warmth < cold.Cold.shiverAt && Time.time > shiverT) { shiverT = Time.time + 6f; Sfx.Play2D("shiver", 0.4f); }
            // PLAY-FIX (Lead 12-19): the Cold stage was silent: a quiet cold breath every ~10 s from coldAt down to the shiver
            else if (cold && cold.Warmth < cold.Cold.coldAt && cold.Warmth >= cold.Cold.shiverAt && Time.time > coldBreathT) { coldBreathT = Time.time + Random.Range(9f, 11f); Sfx.Play2D("cold_breath", 0.3f); }
            // loops: the nearest fire (small and big by kW), a dragged log, the wind
            float kw = NearFire(me, out var fat);
            Sfx.SetLoop(fireS, kw > 0.3f ? Mathf.Clamp01(kw / 3f) * (1f - 0.6f * Mathf.InverseLerp(6f, 20f, kw)) * 0.6f : 0f, fat);
            Sfx.SetLoop(fireB, Mathf.InverseLerp(6f, 20f, kw) * 0.6f, fat);
            var dg = rig.Dragged; Sfx.SetLoop(drag, dg != null && flat > 0.01f ? 0.45f : 0f, dg != null ? (dg.A + dg.B) * 0.5f : me);
            var w = one.Snow != null ? one.Snow.Weather : null; bool bliz = w != null && w.Kind == GE.Survival.Snow.WeatherKind.Blizzard; float wms = rig.WindMs;
            // FREE-DAY-1: the night's wind comes in with the recorded rise (32 s, it builds), the blizzard loop fading in under its end
            if (bliz && !wasBliz) { blizFrom = Time.time; Sfx.Play2D("wind_rise_night", 0.8f); } wasBliz = bliz;
            float blizIn = bliz ? Mathf.Clamp01((Time.time - blizFrom - 22f) / 10f) : 0f;
            float hush = (1f - WindShelter.Quiet) * (one.Snow != null ? one.Snow.WindHeard * one.Snow.LiveShare : 1f); /* WEATHER-WORLD-1: less among trees, and the lull is heard; both 1 with the switch off */ // POST-WALL-1: behind a wall (any shelter) the wind is heard less
            Sfx.SetLoop(windL, hush * (bliz ? 0.4f * (1f - blizIn) : Mathf.Clamp01(wms / 10f) * 0.35f + 0.05f), me); Sfx.SetLoop(windB, hush * 0.5f * blizIn, me);
        }
        void Sync()
        {
            pack = inv && inv.PackShown;
            if (axe) { rounds = axe.RoundsOff; splits = axe.Splits; }
        }
        void WoodGroupAt(out Vector3 at, ref int burning)
        {
            at = Vector3.zero; int best = 0;
            foreach (var g in rig.W.Groups) { burning += g.Burning; if (g.Burning > best) { best = g.Burning; at = g.At; } }
        }
        float NearFire(Vector3 me, out Vector3 at)
        {
            at = me; float kw = 0f, bd = 30f * 30f;
            foreach (var g in rig.W.Groups) { float d = (g.At - me).sqrMagnitude; if (g.Kw > 0.3f && d < bd) { bd = d; kw = g.Kw; at = g.At; } }
            return kw;
        }
    }
}
