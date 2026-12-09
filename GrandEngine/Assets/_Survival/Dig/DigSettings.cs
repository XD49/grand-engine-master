using System;
using UnityEngine;

namespace GE.Survival.Dig
{
    // Every tunable of the S0-DIG test in one asset. Change it in the Inspector while playing: the rig reads it every frame.
    [CreateAssetMenu(menuName = "Survival/Dig Settings", fileName = "DigSettings")]
    public sealed class DigSettings : ScriptableObject
    {
        public GroundToolSettings ground = new GroundToolSettings();
        public SwingSettings swing = new SwingSettings();
        public PieceSettings pieces = new PieceSettings();
        [Tooltip("See-through, vertex-coloured (GE/Survival/Ghost)")] public Material ghostMaterial;
        [Tooltip("Placed pieces (URP Lit, grey)")] public Material pieceMaterial;
        [Tooltip("Crumbs thrown by a swing (URP Particles/Unlit)")] public Material debrisMaterial;
    }

    // The rules of the ground tools (pure numbers; DigRules reads them, the tests build them by hand).
    [Serializable]
    public sealed class GroundToolSettings
    {
        [Header("Brush")]
        [Tooltip("Brush radius at the start, m")] public float radius = 0.9f;
        public float minRadius = 0.5f;
        public float maxRadius = 2f;
        [Tooltip("Share of the radius that is cut at full strength; outside it the strength falls off smoothly to 0")] [Range(0f, 0.95f)] public float flatCore = 0.45f;

        [Header("Per swing")]
        [Tooltip("Ground taken at the brush centre per swing on easy ground (rubble), m")] public float digPerSwing = 0.25f;
        [Tooltip("Snow taken at the brush centre per swing, m (snow goes first, then the ground)")] public float snowPerSwing = 0.35f;
        [Tooltip("Ground added at the brush centre per swing, m")] public float raisePerSwing = 0.15f;
        [Tooltip("Most a cell moves toward the level height per swing, m")] public float levelPerSwing = 0.15f;

        [Header("How hard each ground is (share of a full swing)")]
        [Range(0f, 2f)] public float rubble = 1f;
        [Range(0f, 2f)] public float frozenSoil = 0.3f;
        [Range(0f, 2f)] public float ice = 0.25f;
        [Tooltip("Rock cannot be dug (0)")] [Range(0f, 2f)] public float rock = 0f;

        [Header("Limits")]
        [Tooltip("Deepest the ground can be dug below where the world made it, m")] public float maxDepth = 2f;
        [Tooltip("Highest the ground can be raised above where the world made it, m")] public float maxRaise = 2f;
        [Tooltip("Dug or piled ground steeper than this slumps down, degrees")] [Range(20f, 85f)] public float slumpDeg = 55f;
        [Tooltip("Snow walls steeper than this slump (packed snow holds steep walls; 40 tried: pits refill and trenches collapse), degrees")] [Range(20f, 89f)] public float snowSlumpDeg = 70f;
        [Tooltip("Share of the excess that moves per slump pass")] [Range(0.05f, 0.5f)] public float slumpRate = 0.35f;

        [Header("Snow")]
        [Tooltip("Snow dug out is piled on a ring this wide just outside the brush, m (the trench banks)")] public float snowRimWidth = 0.8f;

        public float Hardness(Core.GroundKind k) =>
            k == Core.GroundKind.Rock ? rock : k == Core.GroundKind.Rubble ? rubble : k == Core.GroundKind.Ice ? ice : frozenSoil;
    }

    [Serializable]
    public sealed class SwingSettings
    {
        [Tooltip("Raise the tool, s")] public float windUp = 0.16f;
        [Tooltip("From the strike back to ready, s (a held button swings again after this)")] public float recover = 0.26f;
        [Tooltip("The ground settles to its new shape over this time, s")] public float crumbleTime = 0.14f;
        [Tooltip("Camera kick at the strike, m")] public float shake = 0.035f;
        [Tooltip("Camera kick when the tool hits rock, m")] public float rockShake = 0.07f;
        public float shakeTime = 0.12f;
        [Tooltip("Crumbs thrown per strike")] public int debris = 14;
        [Tooltip("Reach of the ground tools from the chest, m")] public float reach = 4.5f;
        [Tooltip("The body turns to face the swing at this speed, deg/s")] public float faceTurnDeg = 720f;
    }

    [Serializable]
    public sealed class PieceSettings
    {
        [Tooltip("Reach for placing pieces, m")] public float reach = 7f;
        [Tooltip("Snap points closer than this join, m")] public float snapDistance = 0.55f;
        [Tooltip("Longest post a piece may stand on, m")] public float maxPost = 3f;
        [Tooltip("Rotation step of the mouse wheel and Q/E, degrees")] public float rotateStep = 15f;
        public float postRadius = 0.07f;
        [Tooltip("Floor top over the highest snow under it, m")] public float floorClearance = 0.06f;
        public Vector3 wallSize = new Vector3(2f, 1.8f, 0.12f);
        public Vector3 floorSize = new Vector3(2f, 0.1f, 2f);
        public Vector3 roofSize = new Vector3(2.4f, 0.1f, 2.4f);
        public Color ghostOk = new Color(0.55f, 0.9f, 0.6f, 0.35f);
        public Color ghostBad = new Color(1f, 0.35f, 0.3f, 0.35f);
        public Color ghostSnap = new Color(0.55f, 0.8f, 1f, 0.45f);
    }
}
