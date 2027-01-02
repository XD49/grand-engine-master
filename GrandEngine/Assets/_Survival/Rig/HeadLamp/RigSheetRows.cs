using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Rig.RigSheetRows))]

namespace GE.Survival.Rig
{
    // This area's rows of the balance sheet (numbers.csv) and its my-switches. HEADLAMP-1: all stand-ins; the director tunes them.
    static class RigSheetRows
    {
        static void Rows()
        {
            SwStatic("gear.head_lamp", () => HeadLamp.SwitchOn, v => HeadLamp.SwitchOn = v); // off: no head light is made
            SwStatic("anim.knee_reach", () => PlayerRig.KneeReach, v => PlayerRig.KneeReach = v); // KNEES-1, off: his feet on the loose snow's top, as before
            SwStatic("anim.plain_walk", () => AnimMix.MixBody.PlainWalkOn, v => AnimMix.MixBody.PlainWalkOn = v); // WALK-UNARMED-1, off: with no rifle in his hands he still goes in the rifle set, turned about 40 deg
            SwStatic("gear.snowshoes", () => Snowshoes.SwitchOn, v => Snowshoes.SwitchOn = v); // off: no snowshoes are made
            SwStatic("body.suit", () => BodyLookSettings.Live.on, v => BodyLookSettings.Live.on = v); // SUIT-IN-1, off: the grey mannequin
            Where<BodyLookSettings>(() => new[] { BodyLookSettings.Live });
            H<BodyLookSettings>("body.suit_red", s => s.suitR, (s, v) => s.suitR = v);
            H<BodyLookSettings>("body.suit_green", s => s.suitG, (s, v) => s.suitG = v);
            H<BodyLookSettings>("body.suit_blue", s => s.suitB, (s, v) => s.suitB = v);
            H<BodyLookSettings>("body.cap_red", s => s.capR, (s, v) => s.capR = v);
            H<BodyLookSettings>("body.cap_green", s => s.capG, (s, v) => s.capG = v);
            H<BodyLookSettings>("body.cap_blue", s => s.capB, (s, v) => s.capB = v);
            H<BodyLookSettings>("body.lamp_up_m", s => s.lampUpM, (s, v) => s.lampUpM = v);
            H<BodyLookSettings>("body.lamp_ahead_m", s => s.lampAheadM, (s, v) => s.lampAheadM = v);
            H<BodyLookSettings>("body.lamp_tilt_deg", s => s.lampTiltDeg, (s, v) => s.lampTiltDeg = v);
            Where<SnowshoesSettings>(() => new[] { SnowshoesSettings.Live });
            H<SnowshoesSettings>("shoes.cost_stick", s => s.costStick, (s, v) => s.costStick = v);
            H<SnowshoesSettings>("shoes.cost_cloth", s => s.costCloth, (s, v) => s.costCloth = v);
            H<SnowshoesSettings>("shoes.kpa", s => s.kPa, (s, v) => s.kPa = v);
            H<SnowshoesSettings>("shoes.track_x", s => s.trackX, (s, v) => s.trackX = v);
            Where<HeadLampSettings>(() => new[] { HeadLampSettings.Live });
            H<HeadLampSettings>("lamp.drain_per_s", s => s.drainPerS, (s, v) => s.drainPerS = v);
            H<HeadLampSettings>("lamp.flicker_share", s => s.flickerShare, (s, v) => s.flickerShare = v);
            H<HeadLampSettings>("lamp.flicker_hz", s => s.flickerHz, (s, v) => s.flickerHz = v);
            H<HeadLampSettings>("lamp.flicker_low", s => s.flickerLow, (s, v) => s.flickerLow = v);
            H<HeadLampSettings>("lamp.debug_cells", s => s.debugCells, (s, v) => s.debugCells = v);
            H<HeadLampSettings>("lamp.pool_m", s => s.poolM, (s, v) => s.poolM = v);
            H<HeadLampSettings>("lamp.pool_deg", s => s.poolDeg, (s, v) => s.poolDeg = v);
            H<HeadLampSettings>("lamp.pool_light", s => s.poolLight, (s, v) => s.poolLight = v);
            H<HeadLampSettings>("lamp.pool_down_deg", s => s.poolDownDeg, (s, v) => s.poolDownDeg = v);
            H<HeadLampSettings>("lamp.pool_ahead_m", s => s.poolAheadM, (s, v) => s.poolAheadM = v);
            H<HeadLampSettings>("lamp.pool_soft", s => s.poolSoft, (s, v) => s.poolSoft = v);
            H<HeadLampSettings>("lamp.pool_near_light", s => s.poolNearLight, (s, v) => s.poolNearLight = v);
            H<HeadLampSettings>("lamp.wall_deg", s => s.wallDeg, (s, v) => s.wallDeg = v);
            H<HeadLampSettings>("lamp.glow_m", s => s.glowM, (s, v) => s.glowM = v);
            H<HeadLampSettings>("lamp.glow_light", s => s.glowLight, (s, v) => s.glowLight = v);
            H<HeadLampSettings>("lamp.glow_full", s => s.glowFull, (s, v) => s.glowFull = v);
            H<HeadLampSettings>("lamp.glow_behind", s => s.glowBehind, (s, v) => s.glowBehind = v);
            H<HeadLampSettings>("lamp.foot_deg", s => s.footDeg, (s, v) => s.footDeg = v);
            H<HeadLampSettings>("lamp.foot_light", s => s.footLight, (s, v) => s.footLight = v);
            H<HeadLampSettings>("lamp.meet_m", s => s.meetM, (s, v) => s.meetM = v);
            H<HeadLampSettings>("lamp.rest_s", s => s.restS, (s, v) => s.restS = v);
            H<HeadLampSettings>("lamp.foot_ahead_m", s => s.footAheadM, (s, v) => s.footAheadM = v);
            H<HeadLampSettings>("lamp.spill_m", s => s.spillM, (s, v) => s.spillM = v);
            H<HeadLampSettings>("lamp.spill_deg", s => s.spillDeg, (s, v) => s.spillDeg = v);
            H<HeadLampSettings>("lamp.spill_light", s => s.spillLight, (s, v) => s.spillLight = v);
            H<HeadLampSettings>("lamp.spill_wall_light", s => s.spillWallLight, (s, v) => s.spillWallLight = v);
            H<HeadLampSettings>("lamp.spill_soft", s => s.spillSoft, (s, v) => s.spillSoft = v);
            H<HeadLampSettings>("lamp.spill_drop", s => s.spillDrop, (s, v) => s.spillDrop = v);
            H<HeadLampSettings>("lamp.spill_ahead_m", s => s.spillAheadM, (s, v) => s.spillAheadM = v);
            H<HeadLampSettings>("lamp.spill_aim_share", s => s.spillAimShare, (s, v) => s.spillAimShare = v);
            H<HeadLampSettings>("lamp.foot_off_m", s => s.footOffM, (s, v) => s.footOffM = v);
            H<HeadLampSettings>("lamp.down_share", s => s.downShare, (s, v) => s.downShare = v);
            H<HeadLampSettings>("lamp.wall_back_m", s => s.wallBackM, (s, v) => s.wallBackM = v);
            H<HeadLampSettings>("lamp.wall_soft", s => s.wallSoft, (s, v) => s.wallSoft = v);
            H<HeadLampSettings>("lamp.wall_light", s => s.wallLight, (s, v) => s.wallLight = v);
            H<HeadLampSettings>("lamp.centre_soft", s => s.centreSoft, (s, v) => s.centreSoft = v);
            H<HeadLampSettings>("lamp.centre_up_deg", s => s.centreUpDeg, (s, v) => s.centreUpDeg = v);
            H<HeadLampSettings>("lamp.cost_lens", s => s.costLens, (s, v) => s.costLens = v);
            H<HeadLampSettings>("lamp.cost_wire", s => s.costWire, (s, v) => s.costWire = v);
            H<HeadLampSettings>("lamp.cost_cloth", s => s.costCloth, (s, v) => s.costCloth = v);
            H<HeadLampSettings>("lamp.centre_m", s => s.centreM, (s, v) => s.centreM = v);
            H<HeadLampSettings>("lamp.centre_deg", s => s.centreDeg, (s, v) => s.centreDeg = v);
            H<HeadLampSettings>("lamp.centre_light", s => s.centreLight, (s, v) => s.centreLight = v);
            H<HeadLampSettings>("lamp.near_light", s => s.nearLight, (s, v) => s.nearLight = v);
            H<HeadLampSettings>("lamp.near_from_m", s => s.nearFromM, (s, v) => s.nearFromM = v);
            H<HeadLampSettings>("lamp.shadow", s => s.shadow, (s, v) => s.shadow = v);
            H<HeadLampSettings>("lamp.shadow_near_m", s => s.shadowNearM, (s, v) => s.shadowNearM = v);
            H<HeadLampSettings>("lamp.view_share", s => s.viewShare, (s, v) => s.viewShare = v);
            H<HeadLampSettings>("lamp.yaw_deg", s => s.yawDeg, (s, v) => s.yawDeg = v);
            H<HeadLampSettings>("lamp.up_deg", s => s.upDeg, (s, v) => s.upDeg = v);
            H<HeadLampSettings>("lamp.down_deg", s => s.downDeg, (s, v) => s.downDeg = v);
            H<HeadLampSettings>("lamp.bob_s", s => s.bobS, (s, v) => s.bobS = v);
            H<HeadLampSettings>("lamp.turn_s", s => s.turnS, (s, v) => s.turnS = v);
            H<HeadLampSettings>("lamp.turn_most_deg_s", s => s.turnDegS, (s, v) => s.turnDegS = v);
            H<HeadLampSettings>("lamp.strap_up_m", s => s.strapUpM, (s, v) => s.strapUpM = v);
            H<HeadLampSettings>("lamp.strap_ahead_m", s => s.strapAheadM, (s, v) => s.strapAheadM = v);
            H<HeadLampSettings>("lamp.strap_behind_m", s => s.strapBehindM, (s, v) => s.strapBehindM = v);
            H<HeadLampSettings>("lamp.strap_side_m", s => s.strapSideM, (s, v) => s.strapSideM = v);
            H<HeadLampSettings>("lamp.red", s => s.red, (s, v) => s.red = v);
            H<HeadLampSettings>("lamp.green", s => s.green, (s, v) => s.green = v);
            H<HeadLampSettings>("lamp.blue", s => s.blue, (s, v) => s.blue = v);
            H<HeadLampSettings>("lamp.seen_from_m", s => s.seenFromM, (s, v) => s.seenFromM = v);
        }
    }
}
