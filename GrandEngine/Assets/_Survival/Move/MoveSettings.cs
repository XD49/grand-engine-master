using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // One point of the snow curve: at loose snow this deep against the leg (depth / leg), this speed share and this effort.
    [Serializable]
    public struct SnowPoint
    {
        public float ratio, speed, effort;
        public SnowPoint(float r, float s, float e) { ratio = r; speed = s; effort = e; }
    }

    // One mover: the same rules, its own body. Leg = hip height for walkers, ground clearance for a sledge or wheeled box.
    [Serializable]
    public sealed class MoverSpec
    {
        public string name = "player";
        [Tooltip("Hip height (walkers) or ground clearance (box), m: snow depth is measured against this")] public float leg = 0.85f;
        [Tooltip("Firm-ground walk, m/s (people walk 1.4-1.6)")] public float walkSpeed = 1.5f;
        [Tooltip("Firm-ground run, m/s (people run 4-4.6; stamina-limited)")] public float sprintSpeed = 4.0f;
        public bool canSprint = true;
        public float height = 1.8f;
        public float radius = 0.35f;
        [Tooltip("Uphill steeper than this is refused, deg")] public float refuseUpDeg = 38f;
        [Tooltip("Wheels/runners: slope speed loss multiplied by this (1 = like legs)")] public float slopeLossMul = 1f;
        [Tooltip("Track packed: share of the body radius (over 1: the trench is wider than the body, as feet go out to the sides)")] public float trackShare = 1.25f;
        public bool usesStamina = true;

        public MoverSpec Copy() => (MoverSpec)MemberwiseClone();
    }

    [Serializable]
    public sealed class GroundRules
    {
        [Tooltip("Loose snow over this depth against the leg: no running")] public float runMaxRatio = 0.6f;
        [Tooltip("Speed share and effort by loose snow depth / leg (piecewise linear)")]
        public SnowPoint[] snow =
        {
            new SnowPoint(0f, 1f, 1f),        // firm ground, packed snow
            new SnowPoint(0.18f, 0.8f, 1.5f), // ankle (15 cm on a 0.85 m leg)
            new SnowPoint(0.53f, 0.5f, 4f),   // knee (45 cm)
            new SnowPoint(0.88f, 0.22f, 6.5f),// thigh (75 cm)
            new SnowPoint(1.2f, 0.1f, 9f),    // waist: wallowing
            new SnowPoint(1.6f, 0f, 10f),     // deeper than you are tall at the hip by half: stuck
        };
        [Tooltip("Bare rubble: speed share, effort")] public float rubbleSpeed = 0.85f, rubbleEffort = 1.3f;
        [Tooltip("Bare rock: speed share, effort")] public float rockSpeed = 1f, rockEffort = 1.05f;
        [Tooltip("Under this loose snow the ground kind shows through (ice, rock), m")] public float bareUnder = 0.03f;
        [Tooltip("Firm ground: seconds to reach full speed / to stop")] public float accelTime = 0.18f;
        [Tooltip("Bare ice: seconds to reach full speed")] public float iceAccelTime = 1.6f;
        [Tooltip("Bare ice: seconds to stop from full speed")] public float iceStopTime = 2.4f;
        [Tooltip("Bare ice: body turn, deg/s (firm: the walker's own)")] public float iceTurnDeg = 120f;
        [Tooltip("Deep snow: seconds to reach speed (you push through it)")] public float deepAccelTime = 0.6f;
        [Tooltip("The snow that slows you is read this far past the edge of your own track, m (the next step: breaking trail)")] public float stepAhead = 0.4f;
    }

    [Serializable]
    public sealed class SlopeRules
    {
        [Tooltip("Tobler's hiking function strength (3.5 = Tobler): uphill speed share = exp(-k |g + 0.05|) / exp(-k 0.05)")] public float toblerK = 3.5f;
        [Tooltip("Downhill a little faster: up to this share more")] public float downBonus = 0.15f;
        [Tooltip("Uphill effort per unit of grade (10% grade = +this x 0.1)")] public float upEffortPerGrade = 8f;
        [Tooltip("Downhill effort share")] public float downEffort = 0.8f;
        [Tooltip("Uphill from here it is a scramble, deg")] public float scrambleFromDeg = 32f;
        public float scrambleSpeed = 0.14f, scrambleEffortMul = 1.8f;
        [Tooltip("Slopes steeper than this make you slide (snow and soil), deg")] public float slideSnowDeg = 33f;
        public float slideRubbleDeg = 30f, slideRockDeg = 42f;
        [Tooltip("Bare ice slides from here, deg")] public float slideIceDeg = 9f;
        [Tooltip("Deep loose snow holds you: the slide angle rises by this many deg per 10 cm of loose snow")] public float slideHoldPer10cm = 3f;
        [Tooltip("Slide: acceleration down the fall line, m/s^2 per unit of sin(angle)")] public float slideAccel = 6f;
        [Tooltip("Slide: top speed, m/s")] public float slideTop = 9f;
        [Tooltip("Slide: how much of your asked-for move still counts")] public float slideControl = 0.25f;
        [Tooltip("Grade is measured over this many m ahead and behind")] public float probe = 0.75f;
        [Tooltip("The fall line (slides) is measured over this many m each side, so a trench wall is not a slope")] public float fallProbe = 1f;
    }

    [Serializable]
    public sealed class StaminaRules
    {
        public float max = 100f;
        [Tooltip("Effort you can keep up for ever (a firm walk = 1, ankle snow = 1.5)")] public float sustain = 1.6f;
        [Tooltip("Stamina spent per s per unit of effort over sustain")] public float drain = 0.35f;
        [Tooltip("Stamina spent per m moved per unit of effort over sustain (added to the per-s drain; 0 = off)")] public float drainPerMetre = 0f;
        [Tooltip("Refill per s standing still")] public float refillRest = 10f;
        [Tooltip("Refill per s while moving at or under sustain")] public float refillMoving = 4f;
        [Tooltip("Sprint effort multiplier")] public float sprintEffort = 3f;
        [Tooltip("Empty: forced slow walk at this share of the speed, no sprint")] public float exhaustedSpeed = 0.5f;
        [Tooltip("Empty until stamina is back to this")] public float recoverAt = 30f;
    }

    [Serializable]
    public sealed class PackRules
    {
        [Tooltip("Share of the loose snow pressed down by one pass")] [Range(0f, 1f)] public float passShare = 0.55f;
        [Tooltip("Packed snow thickness per m of loose snow pressed (density ratio)")] [Range(0.1f, 1f)] public float density = 0.4f;
        [Tooltip("The same mover packs the same point again only after this many s (one pass)")] public float passGap = 4f;
        [Tooltip("Snowfall in the test, cm per game hour (falls as loose snow on the packed paths)")] public float fallCmPerHour = 3f;
    }

    // S0-MOVE tunables. All numbers here; nothing in code.
    [CreateAssetMenu(menuName = "Survival/Move Settings", fileName = "MoveSettings")]
    public sealed class MoveSettings : ScriptableObject
    {
        public GroundRules ground = new GroundRules();
        public SlopeRules slope = new SlopeRules();
        public StaminaRules stamina = new StaminaRules();
        public PackRules pack = new PackRules();
        public MoverSpec player = new MoverSpec();
        public MoverSpec tallWalker = new MoverSpec { name = "tall walker", leg = 1.6f, walkSpeed = 2.4f, sprintSpeed = 4f, canSprint = false, height = 3.2f, radius = 0.5f, refuseUpDeg = 34f, usesStamina = false };
        public MoverSpec box = new MoverSpec { name = "wheeled box", leg = 0.28f, walkSpeed = 2.5f, sprintSpeed = 2.5f, canSprint = false, height = 1.0f, radius = 0.5f, refuseUpDeg = 22f, slopeLossMul = 1.6f, trackShare = 1f, usesStamina = false };
        [Tooltip("Game time per real second for the snowfall (T cycles x1, x60, x600)")] public float timeScale = 1f;
        [Tooltip("S0-MOVE-2: movers stand on ground + packed snow and sink into loose snow (off = stand on the snow surface, as S0-MOVE)")] public bool sinkIntoLooseSnow = true;
        public Material tallMaterial, boxMaterial, trackMaterial;
        [Tooltip("Drawn over bare ice so it reads before you step on it (glossy, a little darker)")] public Material iceSheenMaterial;
    }
}
