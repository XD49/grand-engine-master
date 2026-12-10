using System;
using UnityEngine;

namespace GE.Survival.Anim
{
    // Every ANIM-1 tunable on one asset. Each procedural layer has its own on/off switch (also keys F1-F4 in Play).
    [CreateAssetMenu(menuName = "Survival/Anim Settings", fileName = "AnimSettings")]
    public sealed class AnimSettings : ScriptableObject
    {
        public LayerSwitches layers = new LayerSwitches();
        public StrideSettings stride = new StrideSettings();
        public FeetSettings feet = new FeetSettings();
        public SnowStepSettings snow = new SnowStepSettings();
        public LeanSettings lean = new LeanSettings();
        [Tooltip("The reference body (a Humanoid model with an Animator); made by the scene tool")] public GameObject bodyPrefab;
        [Tooltip("Idle / walk / run blend tree with an IK pass; made by the scene tool")] public RuntimeAnimatorController controller;
    }

    [Serializable]
    public sealed class LayerSwitches
    {
        [Tooltip("1: stride matched to speed: nearest gait, then cadence + stride length (off = blend by speed share, playback 1: the usual foot slide)")] public bool stride = true;
        [Tooltip("2: feet on the real ground, hips lowered so both feet reach")] public bool feet = true;
        [Tooltip("3: feet sink into snow, knees lift higher in deep snow")] public bool snow = true;
        [Tooltip("4: body leans with the slope")] public bool lean = true;
    }

    [Serializable]
    public sealed class StrideSettings
    {
        [Tooltip("Ground speed of each clip, in body units (m/s / human scale); the scene tool measures them")] public float walkClipSpeed = 1.4f, runClipSpeed = 3.5f, sprintClipSpeed = 5.5f;
        [Tooltip("Under this share of the walk speed the walk fades into the idle")] [Range(0.1f, 1f)] public float idleFadeShare = 0.5f;
        [Tooltip("Playback rate limits (cadence)")] public float minRate = 0.7f, maxRate = 1.4f;
        [Tooltip("Cover the speed with longer / shorter steps as well as cadence (off = cadence only: slow motion or fast shuffling)")] public bool strideLength = true;
        [Tooltip("Stride length limits (feet placed further along / closer in)")] public float minWarp = 0.6f, maxWarp = 1.6f;
        [Tooltip("Gaits switch over this share either side of the switch speed")] [Range(0.02f, 0.4f)] public float switchBand = 0.12f;
        [Tooltip("Seconds to settle the gait (start / stop / change)")] public float gaitDamp = 0.12f;
        [Tooltip("Off mode: the speed the naive code calls 'full run' (m/s)")] public float naiveRunSpeed = 4.6f;
    }

    [Serializable]
    public sealed class FeetSettings
    {
        [Tooltip("The most the hips drop to let the low foot reach, m")] public float maxHipDrop = 0.45f;
        [Tooltip("The most a foot is lifted above its animated height, m")] public float maxFootLift = 0.45f;
        [Tooltip("Seconds to follow a new hip height")] public float hipDamp = 0.08f;
        [Tooltip("Seconds to follow a new foot height")] public float footDamp = 0.04f;
        [Tooltip("Tilt the sole to the ground, share")] [Range(0f, 1f)] public float soleTilt = 0.8f;
        [Tooltip("Steepest ground the sole follows, degrees")] public float maxSoleDeg = 35f;
        [Tooltip("Ground normal is sampled this far apart, m")] public float normalSpan = 0.25f;
    }

    [Serializable]
    public sealed class SnowStepSettings
    {
        [Tooltip("A foot sinks this share of the snow depth (the rest is packed under it)")] [Range(0f, 1f)] public float sinkShare = 0.75f;
        [Tooltip("The deepest a foot sinks, m")] public float maxSink = 0.6f;
        [Tooltip("Extra lift of a swinging foot per metre of sink, m/m (knees come up to clear the snow)")] public float kneeLiftPerSink = 0.9f;
        [Tooltip("Lean forward per metre of sink, degrees")] public float leanPerSink = 12f;
        [Tooltip("Seconds to follow a new snow depth")] public float damp = 0.15f;
    }

    [Serializable]
    public sealed class LeanSettings
    {
        [Tooltip("Degrees of lean per degree of slope along the way you go (uphill = forward)")] public float perSlopeDeg = 0.35f;
        [Tooltip("Downhill leans back by this share of the uphill rule")] [Range(0f, 1f)] public float downhillShare = 0.5f;
        [Tooltip("The most lean, degrees")] public float maxDeg = 12f;
        [Tooltip("Seconds to settle the lean")] public float damp = 0.25f;
        [Tooltip("Slope is read this far ahead and behind, m")] public float span = 0.6f;
    }
}
