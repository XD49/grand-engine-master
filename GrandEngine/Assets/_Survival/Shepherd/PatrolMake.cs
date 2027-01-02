using System.Collections.Generic;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Shepherd.ShepherdSheetRows))]

namespace GE.Survival.Shepherd
{
    // PATROL-MAKE-1 (the director 1 Jan 2027): the Shepherd's patrol as rules only. Nothing in this folder draws, moves a body or reads a scene:
    // the game tells it who stands where and what was hit, and it answers who wakes, who piles and where. So it is tested without Unity.
    // Co-op: all state here is the WORLD's (one Shepherd, its rollers, its wall). Players come in by their id; a hit names who shot.
    // Nobody reads the switch yet: the hooks in the patrol and the swarm come after joint-17. Until then on and off are both today.
    public static class PatrolMake
    {
        /// <summary>patrol.make, OFF: today's patrol</summary>
        public static bool On { get => state.On; set => state.On = value; } sealed class World { public bool On; } static readonly World state = new World(); // the world's, the same for every player
    }

    /// <summary>Every single number of the Shepherd, how its rollers come up, the pile and the guard wall: rows of numbers.csv, all stand-ins for the director
    /// to tune. What goes with a tier is in Tables/shepherd_tiers.csv; health and parts in enemies.csv and enemy_parts.csv</summary>
    public sealed class ShepherdNumbers
    {
        /// <summary>The sheet's numbers: the world's, the same for every player</summary>
        public static readonly ShepherdNumbers Now = new ShepherdNumbers();

        public float plantedTurnDegS = 0f, winchS = 1.1f, windupS = 1.5f, swingPlantS = 1.2f, loseS = 8f, lostStandS = 8f, turnDegS = 90f, walkMs = 0.26f, swarmLostS = 3f;
        public float riseNearM = 4f, riseFarM = 10f, riseFromPlayerM = 6f, riseUnderM = 1.5f, riseApartM = 1.2f, riseBulgeS = 1f, riseRiseS = 0.5f, riseTries = 24f;
        /// <summary>The Shepherd on the land: the highest step up and down, the steepest long slope, its half width, its speed over a high step; what snow, slope and wind take of it (1 = as much as of a man); water and ice; how hard a foot packs the snow</summary>
        public float stepUpM = 1.1f, stepDownM = 1.1f, slopeDeg = 35f, bodyHalfM = 0.95f, stepSlow = 0.6f, snowShare = 0.4f, slopeShare = 0.5f, windShare = 0.3f, waterM = 0.8f, iceLeastM = 0.3f, pressShare = 0.8f, footHalfM = 0.4f, leanDeg = 5f, staffFurrowM = 0.18f, staffFurrowHalfM = 0.13f, damagedShare = 0.5f, coreFlickerShare = 0.25f, core1Share = 0.75f, core2Share = 0.5f, coreBright = 3f, hurt1Share = 0.75f, hurt2Share = 0.5f, hurt3Share = 0.25f, hurtSmokeS = 14f, hurtLimpDeg = 9f, hurtHoodDeg = 24f, hurtWalkX = 0.6f, hurtRestS = 0.5f, coreLeakS = 22f;
        public float HurtShare(int i) => i == 0 ? hurt1Share : i == 1 ? hurt2Share : hurt3Share;
        // the director 2 Jan: half the speed of Art's clips, "it make it felt weightless when it fast"; and the ground shakes
        public float clipSpeed = 0.5f, shakePlant = 1f, shakeBlow = 0.7f, shakeStep = 0.18f, shakeReachM = 45f, shakeS = 0.7f, shakeDeg = 2.5f; public int wakesABlow = 2;
        /// <summary>The seconds as they are played: the rows are at the clip's own speed</summary>
        float Clip => UnityEngine.Mathf.Max(0.05f, clipSpeed); public float WindS => windupS / Clip; public float SwingS => swingPlantS / Clip; public float HaulS => winchS / Clip; public float TurnS => turnDegS * Clip; public float Slowed(float s) => s / Clip;
        /// <summary>Shot at by someone it does not see (ShotSearch): harm of all players together within so many seconds that makes it look; how fast its hood turns to it, and how long it stares before it walks; how long and how far round the place it looks, and how long at each spot</summary>
        public float searchHit = 210f, searchHitS = 5f, searchTurnDegS = 30f, searchHoldS = 1.5f, searchS = 60f, searchM = 8f, searchLookS = 6f;
        public float sightHoodM = 2f, sightRollerM = 0.9f, sightEveryS = 0.2f, sightChestShare = 0.62f, sightHeadShare = 0.92f;
        public float wanderHomeM = 80f, wanderLegLeastM = 15f, wanderLegMostM = 40f, wanderStandLeastS = 4f, wanderStandMostS = 12f, wanderLookDeg = 60f, wanderArriveM = 2f, wanderGiveUpS = 20f;
        public float pileOn = 0f, pileUnitM = 0.9f, pileLayerM = 0.78f, pileJoinS = 1.5f;
        public float rollerMs = 2.4f, rollerSnowShare = 0.4f, rollerSlopeShare = 0.5f, rollerWindShare = 0.6f, rollerClimbMs = 1.2f, rollerOverM = 1.5f, rollerRadiusM = 0.45f, rollerLeapM = 4f, rollerWindupS = 0.8f, rollerLeapMs = 9f, rollerLeapUpM = 0.6f, rollerOvershootM = 1f, rollerBiteM = 0.75f, rollerBite = 14f, rollerRecoverS = 1.2f, rollerLeapMost = 5f, rollerStuckS = 3f, rollerGnawS = 6f, rollerGnawMost = 2f, pileFarM = 6f, pileWaitM = 2.5f, pileOverS = 0.8f;
        /// <summary>The fight's own room only (fight.*): what a round does there (a roll, and what the magazine adds), where the Shepherd stands, how strong the pieces are</summary>
        public float fightRifleLeast = 8f, fightRifleMost = 12f, fightMagazineAdd = 4f, fightAwayM = 60f, fightHomeM = 20f, fightPieceHealth = 300f, coreNearM = 0.05f, headCritX = 1.5f, headWeakM = 0.25f, headWeakRightM = 0f, headWeakUpM = 1.4696f, headWeakAheadM = 2.1085f, headWeakTurnDeg = 0f, headWeakDownDeg = 39.73f, cowlGlow = 1f, brainGlow = 1f;
        /// <summary>Its three ground strikes (GroundStrikes): where the hammer meets the ground from its middle (to its right, ahead); how far above or below that a body is still hurt; do walls stop it; then each strike's own numbers; how the charged one throws rollers about</summary>
        public float hammerXM = 1.56f, hammerZM = 1.8f, strikeUpM = 3f, strikeWallsStop = 0f, callHarm = 20f, callRadiusM = 3f, callPushM = 1.5f, pulseRadiusM = 4f, pulsePushM = 1.5f, pulseHarm = 5f, chargeNearM = 6f, chargeHoldS = 3f, chargeS = 4.5f, chargeSpreadS = 0.5f, chargeRadiusM = 5.7f, chargeHarm = 40f, chargeThrowM = 3.5f, chargeDownS = 1.2f, chargeRestS = 1f, scatterM = 3.5f, scatterS = 3f, scatterHarm = 0f, shakeStrike = 0.9f;
        /// <summary>Its two forms: how near he is for it to plant at once, and how long it faces one farther off first; drawing the staff out again; how far it keeps somebody it fights (by day; at night or in fog)</summary>
        public float plantRangeM = 12f, plantWaitS = 3f, keepM = 25f, keepMarginM = 2f, followAfterS = 5f, followX = 3f, walkMaxS = 10f, plantHoldS = 8f; public int lastWakes = 6; public float sightByRollers = 1f, pullOutS = 2f, chargeLook = 0f, armourBright = 1f, knownDayM = 90f, knownNightM = 50f; public float PullS => Slowed(pullOutS);
        /// <summary>Its two deaths: the core blazes up so long, then bursts; how long the body stays in each before it is a wreck</summary>
        public float deathBurstS = 1.2f, deathCoreS = 5f, deathBodyS = 6f;
        /// <summary>A plate takes this many magazines of the base rifle (the director 2 Jan: "around 1.5 magazine each"). rifleRounds: rifle.magazine, given by the scene</summary>
        public float plateMagazines = 1.5f, rifleRounds = 45f;
        /// <summary>What one round of the base rifle does, on average (the fight's own roll and what the magazine adds)</summary>
        public float RoundHarm => (fightRifleLeast + fightRifleMost) * 0.5f + fightMagazineAdd;
        public float PlateHealth(EnemyPart p) => plateMagazines * rifleRounds * RoundHarm * p.PartX;
        /// <summary>Its lamp as a part that can be shot out (a try, the director 2 Jan): 0 = plain iron; and what is left of its own night sight without it</summary>
        public float lampOn = 1f, lampNightSightX = 0.5f;
        /// <summary>What a round does to its lamp (LampSwing.cs): how far one throws it, until it hangs as before, once out and back; the round that breaks it; Art 2's stops (v13c), for clip and kick together, and how much of a throw comes back off them; how far the dead head drops</summary>
        public float lampKickDeg = 25f, lampKickSettleS = 1.5f, lampKickBeatS = 0.8f, lampBreakKickX = 1.6f, lampHingeAheadDeg = 52f, lampHingeBackDeg = 16f, lampHingeSideDeg = 18f, lampHingeYokeDeg = 50f, lampBounce = 0.5f, lampDeadDeg = 35f, lampRootLeftM = 0.5f, lampRootUpM = 2.28f, lampRootAheadM = 0.9f;
        /// <summary>Its lamp while it is planted: a neck of four segments with the lamp as its head (LampHead.cs; the director 2 Jan): how long it takes to rise, how fast the eye turns; m of neck, how late it follows the eye, each joint's stop, the head's; how low it comes, how far over his own line of sight it stays and how far behind him his view is; it breathes; what a round does to the head and to the whole neck</summary>
        /// <summary>The motors of its neck, and its moods (NeckMood.cs)</summary>
        public float lampMoods = 1f, lampAngryAgainS = 10f, lampUpStanding = 1f, lampEaseS = 0.35f, lampStartDeg = 3f, lampSettleDeg = 1.2f, lampSettleS = 0.4f, lampTiltDegS = 45f, lampMoodHoldS = 1.5f, lampSearchDegS = 32f, lampSearchHoldS = 2.2f, lampSearchWideDeg = 80f, lampSearchTiltDeg = 6f, lampSearchReachM = 0.6f, lampSearchHighM = -1f, lampCuriousS = 7f, lampCuriousAgainS = 4f, lampCuriousDegS = 45f, lampCuriousTiltDeg = 38f, lampCuriousTiltS = 1.8f, lampCuriousReachM = 1.2f, lampCuriousNudgeDeg = 3f, lampAngryS = 6f, lampAngryDegS = 90f, lampAngryRearS = 1.4f, lampAngryBackM = 2.2f, lampAngryReachM = 1.6f, lampAngryLowM = 2.4f, lampAngryTrembleDeg = 0.7f;
        public float lampUpS = 0.9f, lampTurnDegS = 90f, lampNeckM = 4.4f, lampNeckDelayS = 0.5f, lampJointDeg = 60f, lampHeadDeg = 110f, lampLowM = 2.7f, lampViewDeg = 18f, lampViewBackM = 3.5f, lampSwayDeg = 3f, lampOffPort = 1f, lampOffConeDeg = 5f, lampOffStrength = 1f, lampFlinchDeg = 12f, lampFlinchS = 0.5f, lampRecoilDeg = 12f, lampRecoilS = 0.7f;
        /// <summary>One lamp, more players: it stays on one of them until another has been nearer for so long</summary>
        public float lampHoldS = 2f;
        /// <summary>Its light: the same cone as the Watcher's and the searcher's (the room's LampBeam.cs): on, how wide, how far, how strong planted and on the walk, seconds the view dims when it finds him</summary>
        public float lampConeOn = 1f, lampConeDeg = 18f, lampConeM = 45f, lampConeLight = 1f, lampConeWalk = 0.5f, lampConeDimS = 4f, lampConeAir = 0.15f;
        /// <summary>The rollers that go round it while it walks after somebody (WalkGuard.cs)</summary>
        public float guardWalkOn = 1f, guardWalkShare = 0.5f, guardWalkRingM = 4f, guardWalkReachM = 8f, guardWalkMarginM = 2f, guardWalkArcDeg = 160f, guardWalkGapDeg = 20f; public int guardWalkLeast = 2;
        /// <summary>The roller as a ball (BallMoves.cs) and the shield that flows (ShieldFlow.cs)</summary>
        public float rollerBall = 1f, rollerStopM = 6f, rollerAimS = 1f, rollerChargeS = 0.8f, rollerHitM = 1.2f, rollerAimSpreadS = 0.35f, rollerAccel = 1.8f, rollerBrake = 2.6f, rollerTurn = 5f, rollerBounceShare = 0.5f, rollerBounceUp = 0.45f, rollerRunDown = 3f, rollerStunS = 0.5f, rollerCoreStunS = 1f, rollerCorePushM = 1.5f, rollerHitBreaks = 1f, guardFlowDegS = 35f, guardSwayDeg = 5f;
        public float guardJoinS = 1.5f, guardNearM = 12f, guardPlayerM = 10f, guardFrontM = 3f, guardHoldS = 6f, guardAgainS = 10f, guardTurnDeg = 45f, guardOpenDeg = 45f, guardSideS = 3f, guardKeepAttacking = 2f, guardArriveM = 2f;
    }

    static class ShepherdSheetRows
    {
        static void Rows()
        {
            Where<ShepherdNumbers>(() => new[] { ShepherdNumbers.Now });
            SwStatic("patrol.make", () => PatrolMake.On, v => PatrolMake.On = v);
            H<ShepherdNumbers>("shepherd.clip_speed", n => n.clipSpeed, (n, v) => n.clipSpeed = v);
            H<ShepherdNumbers>("shepherd.shake_plant", n => n.shakePlant, (n, v) => n.shakePlant = v);
            H<ShepherdNumbers>("shepherd.shake_blow", n => n.shakeBlow, (n, v) => n.shakeBlow = v);
            H<ShepherdNumbers>("shepherd.shake_step", n => n.shakeStep, (n, v) => n.shakeStep = v);
            H<ShepherdNumbers>("shepherd.shake_reach_m", n => n.shakeReachM, (n, v) => n.shakeReachM = v);
            H<ShepherdNumbers>("shepherd.shake_s", n => n.shakeS, (n, v) => n.shakeS = v);
            H<ShepherdNumbers>("shepherd.shake_deg", n => n.shakeDeg, (n, v) => n.shakeDeg = v);
            H<ShepherdNumbers>("shepherd.wakes_a_blow", n => n.wakesABlow, (n, v) => n.wakesABlow = UnityEngine.Mathf.RoundToInt(v));
            H<ShepherdNumbers>("strike.hammer_x_m", n => n.hammerXM, (n, v) => n.hammerXM = v);
            H<ShepherdNumbers>("strike.hammer_z_m", n => n.hammerZM, (n, v) => n.hammerZM = v);
            H<ShepherdNumbers>("strike.up_m", n => n.strikeUpM, (n, v) => n.strikeUpM = v);
            H<ShepherdNumbers>("strike.walls_stop", n => n.strikeWallsStop, (n, v) => n.strikeWallsStop = v);
            H<ShepherdNumbers>("strike.call_harm", n => n.callHarm, (n, v) => n.callHarm = v);
            H<ShepherdNumbers>("strike.call_radius_m", n => n.callRadiusM, (n, v) => n.callRadiusM = v);
            H<ShepherdNumbers>("strike.call_push_m", n => n.callPushM, (n, v) => n.callPushM = v);
            H<ShepherdNumbers>("shepherd.plant_range_m", n => n.plantRangeM, (n, v) => n.plantRangeM = v);
            H<ShepherdNumbers>("shepherd.keep_m", n => n.keepM, (n, v) => n.keepM = v);
            H<ShepherdNumbers>("shepherd.keep_margin_m", n => n.keepMarginM, (n, v) => n.keepMarginM = v);
            H<ShepherdNumbers>("shepherd.follow_after_s", n => n.followAfterS, (n, v) => n.followAfterS = v);
            H<ShepherdNumbers>("shepherd.walk_max_s", n => n.walkMaxS, (n, v) => n.walkMaxS = v);
            H<ShepherdNumbers>("shepherd.plant_hold_s", n => n.plantHoldS, (n, v) => n.plantHoldS = v);
            H<ShepherdNumbers>("shepherd.last_wakes", n => n.lastWakes, (n, v) => n.lastWakes = UnityEngine.Mathf.RoundToInt(v));
            H<ShepherdNumbers>("guard.walk_on", n => n.guardWalkOn, (n, v) => n.guardWalkOn = v);
            H<ShepherdNumbers>("guard.walk_share", n => n.guardWalkShare, (n, v) => n.guardWalkShare = v);
            H<ShepherdNumbers>("guard.walk_least", n => n.guardWalkLeast, (n, v) => n.guardWalkLeast = UnityEngine.Mathf.RoundToInt(v));
            H<ShepherdNumbers>("guard.walk_ring_m", n => n.guardWalkRingM, (n, v) => n.guardWalkRingM = v);
            H<ShepherdNumbers>("guard.walk_reach_m", n => n.guardWalkReachM, (n, v) => n.guardWalkReachM = v);
            H<ShepherdNumbers>("guard.walk_margin_m", n => n.guardWalkMarginM, (n, v) => n.guardWalkMarginM = v);
            H<ShepherdNumbers>("guard.walk_arc_deg", n => n.guardWalkArcDeg, (n, v) => n.guardWalkArcDeg = v);
            H<ShepherdNumbers>("guard.walk_gap_deg", n => n.guardWalkGapDeg, (n, v) => n.guardWalkGapDeg = v);
            H<ShepherdNumbers>("shepherd.sight_by_rollers", n => n.sightByRollers, (n, v) => n.sightByRollers = v);
            H<ShepherdNumbers>("shepherd.follow_x", n => n.followX, (n, v) => n.followX = v);
            H<ShepherdNumbers>("shepherd.plant_wait_s", n => n.plantWaitS, (n, v) => n.plantWaitS = v);
            H<ShepherdNumbers>("shepherd.pull_out_s", n => n.pullOutS, (n, v) => n.pullOutS = v);
            H<ShepherdNumbers>("shepherd.known_day_m", n => n.knownDayM, (n, v) => n.knownDayM = v);
            H<ShepherdNumbers>("shepherd.known_night_m", n => n.knownNightM, (n, v) => n.knownNightM = v);
            H<ShepherdNumbers>("shepherd.death_burst_s", n => n.deathBurstS, (n, v) => n.deathBurstS = v);
            H<ShepherdNumbers>("shepherd.death_core_s", n => n.deathCoreS, (n, v) => n.deathCoreS = v);
            H<ShepherdNumbers>("shepherd.death_body_s", n => n.deathBodyS, (n, v) => n.deathBodyS = v);
            H<ShepherdNumbers>("shepherd.plate_magazines", n => n.plateMagazines, (n, v) => n.plateMagazines = v);
            H<ShepherdNumbers>("shepherd.core_1_share", n => n.core1Share, (n, v) => n.core1Share = v);
            H<ShepherdNumbers>("shepherd.core_2_share", n => n.core2Share, (n, v) => n.core2Share = v);
            H<ShepherdNumbers>("strike.pulse_radius_m", n => n.pulseRadiusM, (n, v) => n.pulseRadiusM = v);
            H<ShepherdNumbers>("strike.pulse_push_m", n => n.pulsePushM, (n, v) => n.pulsePushM = v);
            H<ShepherdNumbers>("strike.pulse_harm", n => n.pulseHarm, (n, v) => n.pulseHarm = v);
            H<ShepherdNumbers>("strike.charge_near_m", n => n.chargeNearM, (n, v) => n.chargeNearM = v);
            H<ShepherdNumbers>("strike.charge_hold_s", n => n.chargeHoldS, (n, v) => n.chargeHoldS = v);
            H<ShepherdNumbers>("strike.charge_s", n => n.chargeS, (n, v) => n.chargeS = v);
            H<ShepherdNumbers>("strike.charge_spread_s", n => n.chargeSpreadS, (n, v) => n.chargeSpreadS = v);
            H<ShepherdNumbers>("strike.charge_radius_m", n => n.chargeRadiusM, (n, v) => n.chargeRadiusM = v);
            H<ShepherdNumbers>("strike.charge_harm", n => n.chargeHarm, (n, v) => n.chargeHarm = v);
            H<ShepherdNumbers>("strike.charge_throw_m", n => n.chargeThrowM, (n, v) => n.chargeThrowM = v);
            H<ShepherdNumbers>("strike.charge_down_s", n => n.chargeDownS, (n, v) => n.chargeDownS = v);
            H<ShepherdNumbers>("strike.charge_rest_s", n => n.chargeRestS, (n, v) => n.chargeRestS = v);
            H<ShepherdNumbers>("strike.scatter_m", n => n.scatterM, (n, v) => n.scatterM = v);
            H<ShepherdNumbers>("strike.scatter_s", n => n.scatterS, (n, v) => n.scatterS = v);
            H<ShepherdNumbers>("strike.scatter_harm", n => n.scatterHarm, (n, v) => n.scatterHarm = v);
            H<ShepherdNumbers>("lamp.on", n => n.lampOn, (n, v) => n.lampOn = v);
            H<ShepherdNumbers>("lamp.night_sight_x", n => n.lampNightSightX, (n, v) => n.lampNightSightX = v);
            H<ShepherdNumbers>("shepherd.core_near_m", n => n.coreNearM, (n, v) => n.coreNearM = v);
            Where<GE.Survival.Core.Dodge.Numbers>(() => new[] { GE.Survival.Core.Dodge.Numbers.Now });
            H<GE.Survival.Core.Dodge.Numbers>("roll.safe_from_s", n => n.safeFromS, (n, v) => n.safeFromS = v);
            H<GE.Survival.Core.Dodge.Numbers>("roll.safe_s", n => n.safeS, (n, v) => n.safeS = v);
            Where<LeapNumbers>(() => new[] { LeapNumbers.Now });
            H<LeapNumbers>("leap.far_m", n => n.farM, (n, v) => n.farM = v);
            H<LeapNumbers>("leap.air_s", n => n.airS, (n, v) => n.airS = v);
            H<LeapNumbers>("leap.up_m", n => n.upM, (n, v) => n.upM = v);
            H<LeapNumbers>("leap.roll_window_s", n => n.rollWindowS, (n, v) => n.rollWindowS = v);
            H<LeapNumbers>("leap.roll_s", n => n.rollS, (n, v) => n.rollS = v);
            H<LeapNumbers>("leap.speed_kept", n => n.speedKept, (n, v) => n.speedKept = v);
            H<LeapNumbers>("leap.stand_s", n => n.standS, (n, v) => n.standS = v);
            H<LeapNumbers>("leap.lie_least_s", n => n.lieLeastS, (n, v) => n.lieLeastS = v);
            H<LeapNumbers>("leap.snow_least", n => n.snowLeast, (n, v) => n.snowLeast = v);
            H<ShepherdNumbers>("shepherd.shake_strike", n => n.shakeStrike, (n, v) => n.shakeStrike = v);
            H<ShepherdNumbers>("shepherd.winch_s", n => n.winchS, (n, v) => n.winchS = v);
            H<ShepherdNumbers>("shepherd.windup_s", n => n.windupS, (n, v) => n.windupS = v);
            H<ShepherdNumbers>("shepherd.swing_plant_s", n => n.swingPlantS, (n, v) => n.swingPlantS = v);
            H<ShepherdNumbers>("shepherd.lose_s", n => n.loseS, (n, v) => n.loseS = v);
            H<ShepherdNumbers>("shepherd.walk_ms", n => n.walkMs, (n, v) => n.walkMs = v);
            H<ShepherdNumbers>("shepherd.swarm_lost_s", n => n.swarmLostS, (n, v) => n.swarmLostS = v);
            H<ShepherdNumbers>("shepherd.lost_stand_s", n => n.lostStandS, (n, v) => n.lostStandS = v);
            H<ShepherdNumbers>("shepherd.turn_deg_s", n => n.turnDegS, (n, v) => n.turnDegS = v);
            H<ShepherdNumbers>("shepherd.planted_turn_deg_s", n => n.plantedTurnDegS, (n, v) => n.plantedTurnDegS = v);
            H<ShepherdNumbers>("shepherd.lamp_kick_deg", n => n.lampKickDeg, (n, v) => n.lampKickDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_kick_settle_s", n => n.lampKickSettleS, (n, v) => n.lampKickSettleS = v);
            H<ShepherdNumbers>("shepherd.lamp_kick_beat_s", n => n.lampKickBeatS, (n, v) => n.lampKickBeatS = v);
            H<ShepherdNumbers>("shepherd.lamp_break_kick_x", n => n.lampBreakKickX, (n, v) => n.lampBreakKickX = v);
            H<ShepherdNumbers>("shepherd.lamp_root_left_m", n => n.lampRootLeftM, (n, v) => n.lampRootLeftM = v);
            H<ShepherdNumbers>("shepherd.lamp_root_up_m", n => n.lampRootUpM, (n, v) => n.lampRootUpM = v);
            H<ShepherdNumbers>("shepherd.lamp_root_ahead_m", n => n.lampRootAheadM, (n, v) => n.lampRootAheadM = v);
            H<ShepherdNumbers>("shepherd.lamp_hinge_ahead_deg", n => n.lampHingeAheadDeg, (n, v) => n.lampHingeAheadDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_hinge_back_deg", n => n.lampHingeBackDeg, (n, v) => n.lampHingeBackDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_hinge_yoke_deg", n => n.lampHingeYokeDeg, (n, v) => n.lampHingeYokeDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_bounce", n => n.lampBounce, (n, v) => n.lampBounce = v);
            H<ShepherdNumbers>("shepherd.lamp_hinge_side_deg", n => n.lampHingeSideDeg, (n, v) => n.lampHingeSideDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_dead_deg", n => n.lampDeadDeg, (n, v) => n.lampDeadDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_up_s", n => n.lampUpS, (n, v) => n.lampUpS = v);
            H<ShepherdNumbers>("shepherd.lamp_turn_deg_s", n => n.lampTurnDegS, (n, v) => n.lampTurnDegS = v);
            H<ShepherdNumbers>("shepherd.lamp_neck_m", n => n.lampNeckM, (n, v) => n.lampNeckM = v);
            H<ShepherdNumbers>("shepherd.lamp_neck_delay_s", n => n.lampNeckDelayS, (n, v) => n.lampNeckDelayS = v);
            H<ShepherdNumbers>("shepherd.lamp_joint_deg", n => n.lampJointDeg, (n, v) => n.lampJointDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_head_deg", n => n.lampHeadDeg, (n, v) => n.lampHeadDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_low_m", n => n.lampLowM, (n, v) => n.lampLowM = v);
            H<ShepherdNumbers>("shepherd.lamp_view_deg", n => n.lampViewDeg, (n, v) => n.lampViewDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_view_back_m", n => n.lampViewBackM, (n, v) => n.lampViewBackM = v);
            H<ShepherdNumbers>("shepherd.lamp_moods", n => n.lampMoods, (n, v) => n.lampMoods = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_again_s", n => n.lampAngryAgainS, (n, v) => n.lampAngryAgainS = v);
            H<ShepherdNumbers>("shepherd.lamp_sway_deg", n => n.lampSwayDeg, (n, v) => n.lampSwayDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_off_port", n => n.lampOffPort, (n, v) => n.lampOffPort = v);
            H<ShepherdNumbers>("shepherd.lamp_off_cone_deg", n => n.lampOffConeDeg, (n, v) => n.lampOffConeDeg = v); H<ShepherdNumbers>("shepherd.lamp_off_strength", n => n.lampOffStrength, (n, v) => n.lampOffStrength = v);
            H<ShepherdNumbers>("shepherd.lamp_up_standing", n => n.lampUpStanding, (n, v) => n.lampUpStanding = v);
            H<ShepherdNumbers>("shepherd.lamp_ease_s", n => n.lampEaseS, (n, v) => n.lampEaseS = v);
            H<ShepherdNumbers>("shepherd.lamp_start_deg", n => n.lampStartDeg, (n, v) => n.lampStartDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_settle_deg", n => n.lampSettleDeg, (n, v) => n.lampSettleDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_settle_s", n => n.lampSettleS, (n, v) => n.lampSettleS = v);
            H<ShepherdNumbers>("shepherd.lamp_tilt_deg_s", n => n.lampTiltDegS, (n, v) => n.lampTiltDegS = v);
            H<ShepherdNumbers>("shepherd.lamp_mood_hold_s", n => n.lampMoodHoldS, (n, v) => n.lampMoodHoldS = v);
            H<ShepherdNumbers>("shepherd.lamp_search_deg_s", n => n.lampSearchDegS, (n, v) => n.lampSearchDegS = v);
            H<ShepherdNumbers>("shepherd.lamp_search_hold_s", n => n.lampSearchHoldS, (n, v) => n.lampSearchHoldS = v);
            H<ShepherdNumbers>("shepherd.lamp_search_wide_deg", n => n.lampSearchWideDeg, (n, v) => n.lampSearchWideDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_search_tilt_deg", n => n.lampSearchTiltDeg, (n, v) => n.lampSearchTiltDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_search_reach_m", n => n.lampSearchReachM, (n, v) => n.lampSearchReachM = v);
            H<ShepherdNumbers>("shepherd.lamp_search_high_m", n => n.lampSearchHighM, (n, v) => n.lampSearchHighM = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_s", n => n.lampCuriousS, (n, v) => n.lampCuriousS = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_again_s", n => n.lampCuriousAgainS, (n, v) => n.lampCuriousAgainS = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_deg_s", n => n.lampCuriousDegS, (n, v) => n.lampCuriousDegS = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_tilt_deg", n => n.lampCuriousTiltDeg, (n, v) => n.lampCuriousTiltDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_tilt_s", n => n.lampCuriousTiltS, (n, v) => n.lampCuriousTiltS = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_reach_m", n => n.lampCuriousReachM, (n, v) => n.lampCuriousReachM = v);
            H<ShepherdNumbers>("shepherd.lamp_curious_nudge_deg", n => n.lampCuriousNudgeDeg, (n, v) => n.lampCuriousNudgeDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_s", n => n.lampAngryS, (n, v) => n.lampAngryS = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_deg_s", n => n.lampAngryDegS, (n, v) => n.lampAngryDegS = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_rear_s", n => n.lampAngryRearS, (n, v) => n.lampAngryRearS = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_back_m", n => n.lampAngryBackM, (n, v) => n.lampAngryBackM = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_reach_m", n => n.lampAngryReachM, (n, v) => n.lampAngryReachM = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_low_m", n => n.lampAngryLowM, (n, v) => n.lampAngryLowM = v);
            H<ShepherdNumbers>("shepherd.lamp_angry_tremble_deg", n => n.lampAngryTrembleDeg, (n, v) => n.lampAngryTrembleDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_flinch_deg", n => n.lampFlinchDeg, (n, v) => n.lampFlinchDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_flinch_s", n => n.lampFlinchS, (n, v) => n.lampFlinchS = v);
            H<ShepherdNumbers>("shepherd.lamp_recoil_deg", n => n.lampRecoilDeg, (n, v) => n.lampRecoilDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_recoil_s", n => n.lampRecoilS, (n, v) => n.lampRecoilS = v);
            H<ShepherdNumbers>("shepherd.lamp_hold_s", n => n.lampHoldS, (n, v) => n.lampHoldS = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_on", n => n.lampConeOn, (n, v) => n.lampConeOn = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_deg", n => n.lampConeDeg, (n, v) => n.lampConeDeg = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_m", n => n.lampConeM, (n, v) => n.lampConeM = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_light", n => n.lampConeLight, (n, v) => n.lampConeLight = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_walk", n => n.lampConeWalk, (n, v) => n.lampConeWalk = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_air", n => n.lampConeAir, (n, v) => n.lampConeAir = v);
            H<ShepherdNumbers>("shepherd.lamp_cone_dim_s", n => n.lampConeDimS, (n, v) => n.lampConeDimS = v);
            H<ShepherdNumbers>("shepherd.armour_bright", n => n.armourBright, (n, v) => n.armourBright = v);
            H<ShepherdNumbers>("shepherd.charge_look", n => n.chargeLook, (n, v) => n.chargeLook = v);
            H<ShepherdNumbers>("shepherd.head_weak_m", n => n.headWeakM, (n, v) => n.headWeakM = v);
            H<ShepherdNumbers>("shepherd.head_weak_right_m", n => n.headWeakRightM, (n, v) => n.headWeakRightM = v);
            H<ShepherdNumbers>("shepherd.head_weak_up_m", n => n.headWeakUpM, (n, v) => n.headWeakUpM = v);
            H<ShepherdNumbers>("shepherd.head_weak_ahead_m", n => n.headWeakAheadM, (n, v) => n.headWeakAheadM = v);
            H<ShepherdNumbers>("shepherd.head_weak_turn_deg", n => n.headWeakTurnDeg, (n, v) => n.headWeakTurnDeg = v);
            H<ShepherdNumbers>("shepherd.head_weak_down_deg", n => n.headWeakDownDeg, (n, v) => n.headWeakDownDeg = v);
            H<ShepherdNumbers>("shepherd.cowl_glow", n => n.cowlGlow, (n, v) => n.cowlGlow = v); H<ShepherdNumbers>("shepherd.brain_glow", n => n.brainGlow, (n, v) => n.brainGlow = v);
            H<ShepherdNumbers>("shepherd.head_crit_x", n => n.headCritX, (n, v) => n.headCritX = v);
            H<ShepherdNumbers>("fight.rifle_least", n => n.fightRifleLeast, (n, v) => n.fightRifleLeast = v);
            H<ShepherdNumbers>("fight.rifle_most", n => n.fightRifleMost, (n, v) => n.fightRifleMost = v);
            H<ShepherdNumbers>("fight.magazine_add", n => n.fightMagazineAdd, (n, v) => n.fightMagazineAdd = v);
            H<ShepherdNumbers>("fight.away_m", n => n.fightAwayM, (n, v) => n.fightAwayM = v);
            H<ShepherdNumbers>("fight.home_m", n => n.fightHomeM, (n, v) => n.fightHomeM = v);
            H<ShepherdNumbers>("fight.piece_health", n => n.fightPieceHealth, (n, v) => n.fightPieceHealth = v);
            H<ShepherdNumbers>("shepherd.search_hit", n => n.searchHit, (n, v) => n.searchHit = v);
            H<ShepherdNumbers>("shepherd.search_hit_s", n => n.searchHitS, (n, v) => n.searchHitS = v);
            H<ShepherdNumbers>("shepherd.search_turn_deg_s", n => n.searchTurnDegS, (n, v) => n.searchTurnDegS = v);
            H<ShepherdNumbers>("shepherd.search_hold_s", n => n.searchHoldS, (n, v) => n.searchHoldS = v);
            H<ShepherdNumbers>("shepherd.search_s", n => n.searchS, (n, v) => n.searchS = v);
            H<ShepherdNumbers>("shepherd.search_m", n => n.searchM, (n, v) => n.searchM = v);
            H<ShepherdNumbers>("shepherd.search_look_s", n => n.searchLookS, (n, v) => n.searchLookS = v);
            H<ShepherdNumbers>("shepherd.step_up_m", n => n.stepUpM, (n, v) => n.stepUpM = v);
            H<ShepherdNumbers>("shepherd.step_down_m", n => n.stepDownM, (n, v) => n.stepDownM = v);
            H<ShepherdNumbers>("shepherd.slope_deg", n => n.slopeDeg, (n, v) => n.slopeDeg = v);
            H<ShepherdNumbers>("shepherd.body_half_m", n => n.bodyHalfM, (n, v) => n.bodyHalfM = v);
            H<ShepherdNumbers>("shepherd.step_slow", n => n.stepSlow, (n, v) => n.stepSlow = v);
            H<ShepherdNumbers>("shepherd.snow_share", n => n.snowShare, (n, v) => n.snowShare = v);
            H<ShepherdNumbers>("shepherd.slope_share", n => n.slopeShare, (n, v) => n.slopeShare = v);
            H<ShepherdNumbers>("shepherd.wind_share", n => n.windShare, (n, v) => n.windShare = v);
            H<ShepherdNumbers>("shepherd.water_m", n => n.waterM, (n, v) => n.waterM = v);
            H<ShepherdNumbers>("shepherd.ice_least_m", n => n.iceLeastM, (n, v) => n.iceLeastM = v);
            H<ShepherdNumbers>("shepherd.press_share", n => n.pressShare, (n, v) => n.pressShare = v);
            H<ShepherdNumbers>("shepherd.foot_half_m", n => n.footHalfM, (n, v) => n.footHalfM = v);
            H<ShepherdNumbers>("shepherd.lean_deg", n => n.leanDeg, (n, v) => n.leanDeg = v);
            H<ShepherdNumbers>("shepherd.staff_furrow_m", n => n.staffFurrowM, (n, v) => n.staffFurrowM = v);
            H<ShepherdNumbers>("shepherd.staff_furrow_half_m", n => n.staffFurrowHalfM, (n, v) => n.staffFurrowHalfM = v); H<ShepherdNumbers>("shepherd.damaged_share", n => n.damagedShare, (n, v) => n.damagedShare = v); H<ShepherdNumbers>("shepherd.core_flicker_share", n => n.coreFlickerShare, (n, v) => n.coreFlickerShare = v); H<ShepherdNumbers>("shepherd.core_bright", n => n.coreBright, (n, v) => n.coreBright = v);
            H<ShepherdNumbers>("shepherd.hurt_1_share", n => n.hurt1Share, (n, v) => n.hurt1Share = v); H<ShepherdNumbers>("shepherd.hurt_2_share", n => n.hurt2Share, (n, v) => n.hurt2Share = v); H<ShepherdNumbers>("shepherd.hurt_3_share", n => n.hurt3Share, (n, v) => n.hurt3Share = v); H<ShepherdNumbers>("shepherd.hurt_smoke_s", n => n.hurtSmokeS, (n, v) => n.hurtSmokeS = v); H<ShepherdNumbers>("shepherd.hurt_limp_deg", n => n.hurtLimpDeg, (n, v) => n.hurtLimpDeg = v); H<ShepherdNumbers>("shepherd.hurt_hood_deg", n => n.hurtHoodDeg, (n, v) => n.hurtHoodDeg = v); H<ShepherdNumbers>("shepherd.hurt_walk_x", n => n.hurtWalkX, (n, v) => n.hurtWalkX = v); H<ShepherdNumbers>("shepherd.core_leak_s", n => n.coreLeakS, (n, v) => n.coreLeakS = v); H<ShepherdNumbers>("shepherd.hurt_rest_s", n => n.hurtRestS, (n, v) => n.hurtRestS = v);
            H<ShepherdNumbers>("roller.snow_share", n => n.rollerSnowShare, (n, v) => n.rollerSnowShare = v);
            H<ShepherdNumbers>("roller.slope_share", n => n.rollerSlopeShare, (n, v) => n.rollerSlopeShare = v);
            H<ShepherdNumbers>("roller.wind_share", n => n.rollerWindShare, (n, v) => n.rollerWindShare = v);
            H<ShepherdNumbers>("sight.hood_m", n => n.sightHoodM, (n, v) => n.sightHoodM = v);
            H<ShepherdNumbers>("sight.roller_m", n => n.sightRollerM, (n, v) => n.sightRollerM = v);
            H<ShepherdNumbers>("sight.every_s", n => n.sightEveryS, (n, v) => n.sightEveryS = v);
            H<ShepherdNumbers>("sight.chest_share", n => n.sightChestShare, (n, v) => n.sightChestShare = v);
            H<ShepherdNumbers>("sight.head_share", n => n.sightHeadShare, (n, v) => n.sightHeadShare = v);
            H<ShepherdNumbers>("wander.home_m", n => n.wanderHomeM, (n, v) => n.wanderHomeM = v);
            H<ShepherdNumbers>("wander.leg_least_m", n => n.wanderLegLeastM, (n, v) => n.wanderLegLeastM = v);
            H<ShepherdNumbers>("wander.leg_most_m", n => n.wanderLegMostM, (n, v) => n.wanderLegMostM = v);
            H<ShepherdNumbers>("wander.stand_least_s", n => n.wanderStandLeastS, (n, v) => n.wanderStandLeastS = v);
            H<ShepherdNumbers>("wander.stand_most_s", n => n.wanderStandMostS, (n, v) => n.wanderStandMostS = v);
            H<ShepherdNumbers>("wander.look_deg", n => n.wanderLookDeg, (n, v) => n.wanderLookDeg = v);
            H<ShepherdNumbers>("wander.arrive_m", n => n.wanderArriveM, (n, v) => n.wanderArriveM = v);
            H<ShepherdNumbers>("wander.give_up_s", n => n.wanderGiveUpS, (n, v) => n.wanderGiveUpS = v);
            H<ShepherdNumbers>("rise.near_m", n => n.riseNearM, (n, v) => n.riseNearM = v);
            H<ShepherdNumbers>("rise.far_m", n => n.riseFarM, (n, v) => n.riseFarM = v);
            H<ShepherdNumbers>("rise.from_player_m", n => n.riseFromPlayerM, (n, v) => n.riseFromPlayerM = v);
            H<ShepherdNumbers>("rise.under_m", n => n.riseUnderM, (n, v) => n.riseUnderM = v);
            H<ShepherdNumbers>("rise.apart_m", n => n.riseApartM, (n, v) => n.riseApartM = v);
            H<ShepherdNumbers>("rise.bulge_s", n => n.riseBulgeS, (n, v) => n.riseBulgeS = v);
            H<ShepherdNumbers>("rise.rise_s", n => n.riseRiseS, (n, v) => n.riseRiseS = v);
            H<ShepherdNumbers>("rise.tries", n => n.riseTries, (n, v) => n.riseTries = v);
            H<ShepherdNumbers>("pile.on", n => n.pileOn, (n, v) => n.pileOn = v);
            H<ShepherdNumbers>("pile.unit_m", n => n.pileUnitM, (n, v) => n.pileUnitM = v);
            H<ShepherdNumbers>("pile.layer_m", n => n.pileLayerM, (n, v) => n.pileLayerM = v);
            H<ShepherdNumbers>("pile.join_s", n => n.pileJoinS, (n, v) => n.pileJoinS = v);
            H<ShepherdNumbers>("roller.ball", n => n.rollerBall, (n, v) => n.rollerBall = v);
            H<ShepherdNumbers>("roller.stop_m", n => n.rollerStopM, (n, v) => n.rollerStopM = v);
            H<ShepherdNumbers>("roller.aim_s", n => n.rollerAimS, (n, v) => n.rollerAimS = v);
            H<ShepherdNumbers>("roller.charge_s", n => n.rollerChargeS, (n, v) => n.rollerChargeS = v);
            H<ShepherdNumbers>("roller.hit_m", n => n.rollerHitM, (n, v) => n.rollerHitM = v);
            H<ShepherdNumbers>("roller.aim_spread_s", n => n.rollerAimSpreadS, (n, v) => n.rollerAimSpreadS = v);
            H<ShepherdNumbers>("roller.accel_ms2", n => n.rollerAccel, (n, v) => n.rollerAccel = v);
            H<ShepherdNumbers>("roller.brake_ms2", n => n.rollerBrake, (n, v) => n.rollerBrake = v);
            H<ShepherdNumbers>("roller.turn_ms2", n => n.rollerTurn, (n, v) => n.rollerTurn = v);
            H<ShepherdNumbers>("roller.bounce_share", n => n.rollerBounceShare, (n, v) => n.rollerBounceShare = v);
            H<ShepherdNumbers>("roller.bounce_up", n => n.rollerBounceUp, (n, v) => n.rollerBounceUp = v);
            H<ShepherdNumbers>("roller.run_down_ms2", n => n.rollerRunDown, (n, v) => n.rollerRunDown = v);
            H<ShepherdNumbers>("roller.stun_s", n => n.rollerStunS, (n, v) => n.rollerStunS = v);
            H<ShepherdNumbers>("roller.core_stun_s", n => n.rollerCoreStunS, (n, v) => n.rollerCoreStunS = v);
            H<ShepherdNumbers>("roller.core_push_m", n => n.rollerCorePushM, (n, v) => n.rollerCorePushM = v);
            H<ShepherdNumbers>("guard.flow_deg_s", n => n.guardFlowDegS, (n, v) => n.guardFlowDegS = v);
            H<ShepherdNumbers>("guard.sway_deg", n => n.guardSwayDeg, (n, v) => n.guardSwayDeg = v);
            H<ShepherdNumbers>("roller.hit_breaks", n => n.rollerHitBreaks, (n, v) => n.rollerHitBreaks = v);
            H<ShepherdNumbers>("roller.move_ms", n => n.rollerMs, (n, v) => n.rollerMs = v);
            H<ShepherdNumbers>("roller.climb_ms", n => n.rollerClimbMs, (n, v) => n.rollerClimbMs = v);
            H<ShepherdNumbers>("roller.over_m", n => n.rollerOverM, (n, v) => n.rollerOverM = v);
            H<ShepherdNumbers>("roller.radius_m", n => n.rollerRadiusM, (n, v) => n.rollerRadiusM = v);
            H<ShepherdNumbers>("roller.leap_m", n => n.rollerLeapM, (n, v) => n.rollerLeapM = v);
            H<ShepherdNumbers>("roller.windup_s", n => n.rollerWindupS, (n, v) => n.rollerWindupS = v);
            H<ShepherdNumbers>("roller.leap_ms", n => n.rollerLeapMs, (n, v) => n.rollerLeapMs = v);
            H<ShepherdNumbers>("roller.leap_up_m", n => n.rollerLeapUpM, (n, v) => n.rollerLeapUpM = v);
            H<ShepherdNumbers>("roller.overshoot_m", n => n.rollerOvershootM, (n, v) => n.rollerOvershootM = v);
            H<ShepherdNumbers>("roller.bite_m", n => n.rollerBiteM, (n, v) => n.rollerBiteM = v);
            H<ShepherdNumbers>("roller.bite", n => n.rollerBite, (n, v) => n.rollerBite = v);
            H<ShepherdNumbers>("roller.recover_s", n => n.rollerRecoverS, (n, v) => n.rollerRecoverS = v);
            H<ShepherdNumbers>("roller.leap_most", n => n.rollerLeapMost, (n, v) => n.rollerLeapMost = v);
            H<ShepherdNumbers>("roller.stuck_s", n => n.rollerStuckS, (n, v) => n.rollerStuckS = v);
            H<ShepherdNumbers>("roller.gnaw_s", n => n.rollerGnawS, (n, v) => n.rollerGnawS = v);
            H<ShepherdNumbers>("roller.gnaw_most", n => n.rollerGnawMost, (n, v) => n.rollerGnawMost = v);
            H<ShepherdNumbers>("pile.far_m", n => n.pileFarM, (n, v) => n.pileFarM = v);
            H<ShepherdNumbers>("pile.wait_m", n => n.pileWaitM, (n, v) => n.pileWaitM = v);
            H<ShepherdNumbers>("pile.over_s", n => n.pileOverS, (n, v) => n.pileOverS = v);
            H<ShepherdNumbers>("guard.join_s", n => n.guardJoinS, (n, v) => n.guardJoinS = v);
            H<ShepherdNumbers>("guard.near_m", n => n.guardNearM, (n, v) => n.guardNearM = v);
            H<ShepherdNumbers>("guard.player_m", n => n.guardPlayerM, (n, v) => n.guardPlayerM = v);
            H<ShepherdNumbers>("guard.front_m", n => n.guardFrontM, (n, v) => n.guardFrontM = v);
            H<ShepherdNumbers>("guard.hold_s", n => n.guardHoldS, (n, v) => n.guardHoldS = v);
            H<ShepherdNumbers>("guard.again_s", n => n.guardAgainS, (n, v) => n.guardAgainS = v);
            H<ShepherdNumbers>("guard.turn_deg", n => n.guardTurnDeg, (n, v) => n.guardTurnDeg = v);
            H<ShepherdNumbers>("guard.open_deg", n => n.guardOpenDeg, (n, v) => n.guardOpenDeg = v);
            H<ShepherdNumbers>("guard.side_s", n => n.guardSideS, (n, v) => n.guardSideS = v);
            H<ShepherdNumbers>("guard.keep_attacking", n => n.guardKeepAttacking, (n, v) => n.guardKeepAttacking = v);
            H<ShepherdNumbers>("guard.arrive_m", n => n.guardArriveM, (n, v) => n.guardArriveM = v);
        }
    }

    /// <summary>A roll that is the same on every machine and after every load: from the world's seed and whole numbers only</summary>
    static class Roll
    {
        public static uint Of(int a, int b, int c, int d = 0)
        {
            unchecked
            {
                uint h = 2166136261u;
                foreach (int x in new[] { a, b, c, d }) { h ^= (uint)x; h *= 16777619u; h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; }
                return h;
            }
        }
        public static float Share(int a, int b, int c, int d = 0) => (Of(a, b, c, d) >> 8) / 16777216f; // 0 up to, never, 1
    }
}
