using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Move;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Camp
{
    // SFX-1 (Lead 12-17): placeholder sounds for Survival_Loop's actions, by watching the counts and states the rigs already show
    // (no edits in Coder 2's files); the levels are guesses, modest. Coder 2's own events can call Sfx.Play(id, at) directly.
    public sealed class LoopSfx : MonoBehaviour
    {
        WoodFireRig rig; WoodAxe axe; LoopRig loop; LoopInventory inv; LoopCraft craft; OneRig one; ColdBody cold; MoveBody body;
        int stored, hands, fed, swings, felled, rounds, splits, strikes, axes, fills, burning = -1; bool pack, ready, breathless; string said = "";
        Vector3 lastFeet; float stepM, shiverT, catchT;
        AudioSource fireS, fireB, windL, windB, drag;
        static readonly string[] refuse = { "too heavy", "is full", "too strong", "too thin", "too hot", "needs ", "nothing ", "too far", "only wood", "too tired", "will not", "cannot", "can't", "no room" };

        void LateUpdate()
        {
            if (!ready)
            {
                rig = GetComponent<WoodFireRig>(); axe = GetComponent<WoodAxe>(); loop = GetComponent<LoopRig>(); inv = GetComponent<LoopInventory>(); craft = GetComponent<LoopCraft>(); cold = GetComponent<ColdBody>();
                one = FindAnyObjectByType<OneRig>(); if (!rig || !rig.Ready || !one || !one.Ready || one.Valley.Player == null) return;
                body = one.Valley.Player.GetComponent<MoveBody>(); lastFeet = one.Valley.Player.transform.position; Sync(); ready = true;
                fireS = Sfx.Loop("fire_small_loop", "fire small"); fireB = Sfx.Loop("fire_big_loop", "fire big"); drag = Sfx.Loop("drag_wood_snow_loop", "drag");
                windL = Sfx.Loop("wind_light_loop", "wind light", false); windB = Sfx.Loop("wind_blizzard_loop", "wind blizzard", false);
                return;
            }
            var pt = one.Valley.Player.transform; var me = pt.position; var ahead = me + pt.forward * 1.2f + Vector3.up;
            // one-shots from the counts
            if (inv && inv.Stored > stored) Sfx.Play("pickup_rustle", me + Vector3.up, 0.5f);
            if (rig.Hands.Count > hands) Sfx.Play("pickup_rustle", me + Vector3.up, 0.5f);
            if (rig.Fed > fed) Sfx.Play("log_drop_snow", rig.FedAt, 0.7f);
            if (axe && axe.SwingsAll > swings) Sfx.Play("axe_chop_wood", ahead, 0.7f);
            if (axe && axe.Felled > felled) Sfx.Play("tree_fall_snow", me + pt.forward * 4f, 0.9f);
            if (axe && axe.RoundsOff > rounds) Sfx.Play("wood_crack", ahead, 0.6f);
            if (axe && axe.Splits > splits) Sfx.Play("wood_split_axe", ahead, 0.7f);
            if (loop && loop.StrikesAll > strikes) Sfx.Play("fist_thud_wood", ahead, 0.6f);
            if (craft && craft.AxesMade > axes) Sfx.Play2D("stone_clack", 0.5f);
            if (craft && craft.BenchFills > fills) Sfx.Play("log_drop_snow", ahead, 0.5f);
            if (inv && inv.PackShown != pack) Sfx.Play2D("cloth_pack_open", inv.PackShown ? 0.45f : 0.3f);
            if (rig.LastSay != said) { said = rig.LastSay; var l = said.ToLowerInvariant(); foreach (var r in refuse) if (l.Contains(r)) { Sfx.Play2D("cant_thud", 0.5f); break; } }
            // a piece catching: the burning count of a fire went up
            int b = 0; WoodGroupAt(out var hot, ref b);
            if (burning >= 0 && b > burning && Time.time > catchT) { catchT = Time.time + 0.6f; Sfx.Play("wood_catch_fire", hot, 0.5f); }
            burning = b; Sync();
            // footsteps in the snow: one per 0.75 m walked on the ground
            var d = me - lastFeet; lastFeet = me; float flat = new Vector2(d.x, d.z).magnitude;
            if (flat < 2f && Mathf.Abs(d.y) < 0.3f) { stepM += flat; if (stepM >= 0.75f) { stepM = 0f; Sfx.Play("footstep_snow", me, 0.35f); } }
            // the body: shivering, out of breath
            if (cold && cold.Warmth < cold.Cold.shiverAt && Time.time > shiverT) { shiverT = Time.time + 6f; Sfx.Play2D("shiver", 0.4f); }
            if (body) { if (!breathless && body.Stamina < 5f) { breathless = true; Sfx.Play2D("heavy_breathing", 0.5f); } else if (body.Stamina > 30f) breathless = false; }
            // loops: the nearest fire (small and big by kW), a dragged log, the wind
            float kw = NearFire(me, out var fat);
            Sfx.SetLoop(fireS, kw > 0.3f ? Mathf.Clamp01(kw / 3f) * (1f - 0.6f * Mathf.InverseLerp(6f, 20f, kw)) * 0.6f : 0f, fat);
            Sfx.SetLoop(fireB, Mathf.InverseLerp(6f, 20f, kw) * 0.6f, fat);
            var dg = rig.Dragged; Sfx.SetLoop(drag, dg != null && flat > 0.01f ? 0.45f : 0f, dg != null ? (dg.A + dg.B) * 0.5f : me);
            var w = one.Snow != null ? one.Snow.Weather : null; bool bliz = w != null && w.Kind == GE.Survival.Snow.WeatherKind.Blizzard; float wms = rig.WindMs;
            Sfx.SetLoop(windL, bliz ? 0f : Mathf.Clamp01(wms / 10f) * 0.35f + 0.05f, me); Sfx.SetLoop(windB, bliz ? 0.5f : 0f, me);
        }
        void Sync()
        {
            stored = inv ? inv.Stored : 0; hands = rig.Hands.Count; fed = rig.Fed; strikes = loop ? loop.StrikesAll : 0; pack = inv && inv.PackShown;
            if (axe) { swings = axe.SwingsAll; felled = axe.Felled; rounds = axe.RoundsOff; splits = axe.Splits; }
            if (craft) { axes = craft.AxesMade; fills = craft.BenchFills; }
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
