using System;
using GE.Survival.Core;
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
        public FeelSettings feel = new FeelSettings();
        public ViewSteps view = new ViewSteps();
        public ArmSettings arms = new ArmSettings();
        public TorsoSettings torso = new TorsoSettings();
        [Tooltip("TEX-2 part 2 (K): the props measured for the texture density comparison (made by GE/Anim/Make density set)")] public TexDensitySet density;
        [Tooltip("S0-MOVE's settings: the snow speed curve (loose depth / leg -> speed share) the deep-snow drag stand-in reads, until Core's walker slows in deep snow itself")] public GE.Survival.Move.MoveSettings move;
        [Tooltip("F8: a neutral light for judging bodies (bright overcast, light grey ground, no fog); the valley's dusk look is the other state")] public LookSettings reviewLook = ReviewLookDefaults();
        [Tooltip("Review light: the sun comes from over the camera's shoulder (else from the look's own angle, which leaves the side we look at in shade)")] public bool reviewSunFromCamera = true;
        [Tooltip("Review light: the sun's height and its turn from the camera's view, degrees")] public float reviewSunPitch = 40f, reviewSunYaw = 35f;
        [Tooltip("The reference body (a Humanoid model with an Animator); made by the scene tool")] public GameObject bodyPrefab;
        [Tooltip("Idle / walk / run blend tree with an IK pass; made by the scene tool")] public RuntimeAnimatorController controller;
        [Tooltip("Other test bodies F7 cycles through after the reference body: the same controller, clips, layers and code")] public BodyChoice[] bodies = new BodyChoice[0];
        [Tooltip("The body Play starts with (and the main check's stills use): a name from the bodies list; empty or unknown = the reference body")] public string defaultBody = "A2b";
        [Tooltip("T: bodies wear the lighter base colour when they have one (else their own)")] public bool lightTexture = true;
        [Header("COLD-1 run choice (R cycles in Survival_Anim)")]
        [Tooltip("Tripo A's run stride (one cycle, in place), put in place of the run clip when R picks it")] public AnimationClip tripoRunA;
        [Tooltip("Tripo A's own ground speed in body units (m/s / human scale), like the other clip speeds; 0 = RunCompare's 2.12 m/s on this body. GE/Anim/Check runs measures it (the speed at which a planted foot stands still)")] public float tripoRunAClipSpeed = 0f;

        public static LookSettings ReviewLookDefaults() => new LookSettings
        {
            sky = new Color(0.70f, 0.72f, 0.75f), fogStart = 400f, fogEnd = 600f,
            sunColor = new Color(1f, 0.98f, 0.95f), sunIntensity = 1.0f, sunAngles = new Vector2(55f, -35f), ambient = 0.75f, bloom = 0.15f, exposure = 0f,
            snow = new Color(0.62f, 0.63f, 0.64f), frozenSoil = new Color(0.50f, 0.49f, 0.48f), rubble = new Color(0.55f, 0.55f, 0.56f), rock = new Color(0.42f, 0.42f, 0.44f), ice = new Color(0.66f, 0.69f, 0.72f), snowCoverDepth = 0.2f,
        };
    }

    // a test body: a Humanoid model. Per-body numbers only where a body cannot do without them (listed in the ANIM-1 report)
    [Serializable]
    public sealed class BodyChoice
    {
        public string name;
        public GameObject prefab;
        [Tooltip("Base colour maps: Art's own, and a lifted (lighter) one if Art made it; T swaps them")] public Texture2D dark, light;
        [Tooltip("TEX-1: the lighter map at smaller sizes, smallest first (real downscaled assets with mips, imported like the original; made by GE/Anim/Make texture sizes). X cycles them and the original")] public Texture2D[] lightSizes;
    }

    // TEX-1: V steps the camera through three distances (close = the play camera itself, over the shoulder)
    [Serializable]
    public sealed class ViewSteps
    {
        [Tooltip("Normal third-person play distance, m from the body's chest")] public float normalBack = 4f;
        [Tooltip("Far, m")] public float farBack = 15f;
        [Tooltip("The point the normal and far views keep in the middle: this high over the feet, m")] public float aimHeight = 1.1f;
    }

    [Serializable]
    public sealed class LayerSwitches
    {
        [Tooltip("1: stride matched to speed: nearest gait, then cadence + stride length (off = blend by speed share, playback 1: the usual foot slide)")] public bool stride = true;
        [Tooltip("2: feet on the real ground, hips lowered so both feet reach")] public bool feet = true;
        [Tooltip("3: feet sink into snow, knees lift higher in deep snow")] public bool snow = true;
        [Tooltip("4: body leans with the slope")] public bool lean = true;
        [Tooltip("1b: foot locking: a planted foot is held where it landed until it lifts (kills the rest of the slide)")] public bool lockFeet = true;
        [Tooltip("5: arms clear the coat: each upper arm turns out only while the hand passes beside the torso, only as far as clears it (measured from the mesh, F9)")] public bool arms = true;
        [Tooltip("3b: deep snow gait (F10): a swinging foot never rises above the standing leg's knee height and the knee stays under the hip; snow deeper than the foot can clear is ploughed (the leg drags through it) instead of stepped over. Off = the old high knees")] public bool plough = true;
        [Tooltip("6: heavy run (F11): less bounce and air time, shorter flight, harder plant, hips lower, torso a little forward, arms closer and calmer")] public bool heavyRun = true;
        [Tooltip("3c: ploughing, the walk blends into the UAL 2 zombie walk (F12) on top of the code-made plough")] public bool ploughClip = false;
    }

    [Serializable]
    public sealed class StrideSettings
    {
        [Tooltip("Ground speed of each clip, in body units (m/s / human scale); the scene tool measures them")] public float walkClipSpeed = 1.4f, runClipSpeed = 3.5f, sprintClipSpeed = 5.5f;
        [Tooltip("Ground speed of the plough clip (UAL 2 zombie walk) blended into the walk, body units; the tool measures it")] public float ploughClipSpeed = 0.8f;
        [Tooltip("Under this share of the walk speed the walk fades into the idle")] [Range(0.1f, 1f)] public float idleFadeShare = 0.5f;
        [Tooltip("Playback rate limits (cadence)")] public float minRate = 0.7f, maxRate = 1.4f;
        [Tooltip("Cover the speed with longer / shorter steps as well as cadence (off = cadence only: slow motion or fast shuffling)")] public bool strideLength = true;
        [Tooltip("Stride length limits (feet placed further along / closer in)")] public float minWarp = 0.6f, maxWarp = 1.6f;
        [Tooltip("Gaits switch over this share either side of the switch speed")] [Range(0.02f, 0.4f)] public float switchBand = 0.12f;
        [Tooltip("COLD-1 (C): when > 0, the walk-run and run-sprint switch speeds use this run speed (body units) instead of the run clip's own: a swapped-in run clip (R: Tripo A) plays over the same speeds as the one it replaces")] public float switchRunClipSpeed = 0f;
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
        [Tooltip("Locking: the toe counts as down while it is within this of its lowest height in the clip, m")] public float plantBand = 0.035f;
        [Tooltip("Locking: ...and while the animated toe moves over the ground slower than this share of the body's speed")] [Range(0.05f, 1f)] public float plantSpeedShare = 0.45f;
        [Tooltip("Locking: ...or slower than this, m/s (slow walks)")] public float plantSpeedMin = 0.35f;
        [Tooltip("Locking: release if the animated toe gets this far from the held one, m (no over-stretched leg)")] public float lockReleaseDist = 0.25f;
        [Tooltip("Locking: seconds to blend a released foot back onto the animation (the offset fades while the foot swings)")] public float lockBlendOut = 0.12f;
    }

    [Serializable]
    public sealed class SnowStepSettings
    {
        [Tooltip("Stand on Core's firm support and sink into its loose snow (Walker.SinkInLooseSnow, GroundData.FirmHeight / LooseDepth): the body and the mover agree. Off = the old own share of the snow depth below")] public bool coreFirm = true;
        [Tooltip("Snow thinner than this barely changes the walk, m (the sink counts only the snow above it)")] public float thinDepth = 0.12f;
        [Tooltip("A foot sinks this share of the snow above the thin depth (the rest is packed under it)")] [Range(0f, 1f)] public float sinkShare = 0.85f;
        [Tooltip("The deepest a foot sinks, m")] public float maxSink = 0.6f;
        [Tooltip("The hips drop only this share of the sink: the body stays upright, the legs stand in the snow")] [Range(0f, 1f)] public float hipShare = 0.3f;
        [Tooltip("The most the hips drop for snow, m")] public float maxHipForSnow = 0.15f;
        [Tooltip("Extra lift of a swinging foot per metre of sink, m/m (high knees to clear the snow)")] public float kneeLiftPerSink = 1.3f;
        [Tooltip("Steps shorten by this share per metre of sink (cadence makes up the speed)")] public float strideShortPerSink = 0.9f;
        [Tooltip("Lean forward per metre of sink, degrees")] public float leanPerSink = 8f;
        [Tooltip("Snow depth for the knees is read this far ahead (the fresh snow the next step goes into), m")] public float lookAhead = 0.6f;
        [Tooltip("Press a print into the snow under each planted foot")] public bool pressPrints = true;
        [Tooltip("Prints go into Core's fine snow layer (SnowPrints.PressBox: a sole-shaped cut with walls, draw only); off = the old way, the nearest 0.5 m ground point loses its loose snow")] public bool finePrints = true;
        [Tooltip("Fine layer points per ground cell (5 = 0.1 m)")] public int printDiv = 5;
        [Tooltip("The fine layer's surface drop per metre of packed snow (Core's (1 - density) / density)")] public float printSqueeze = 1.5f;
        [Tooltip("The print reaches behind the ankle (the heel) by this share of ankle-to-ball, and past the ball (the toes) by this share")] public float printHeelShare = 0.35f, printTipShare = 0.45f;
        [Tooltip("The print's half width, as a share of ankle-to-ball")] public float printWidthShare = 0.45f;
        [Tooltip("Seconds to follow a new snow depth")] public float damp = 0.15f;
        [Tooltip("3b: a swinging sole rises at most this share of the standing leg's knee height (knee bone over the sole, measured from the body) above its ground")] [Range(0.3f, 1.2f)] public float footCapShare = 1f;
        [Tooltip("3b: the plough starts when the loose snow is this share of the knee height deep, and is full at the second share (between: step over and plough blend)")] [Range(0f, 1.5f)] public float ploughStart = 0.55f, ploughFull = 0.9f;
        [Tooltip("3b: at full plough the steps are this share of the usual length")] [Range(0.2f, 1f)] public float ploughStride = 0.6f;
        [Tooltip("3b: a ploughing sole rises at most this share of the loose depth above its firm ground (stays under the surface)")] [Range(0f, 1f)] public float ploughFootShare = 0.6f;
        [Tooltip("3b: at full plough the body leans this much more forward, degrees, and the shoulders twist with the stride this much, degrees (the torso works)")] public float ploughLeanDeg = 10f, ploughTwistDeg = 7f;
        [Tooltip("3b: ploughing feet cut a trench as they drag through the snow (Core's fine layer, down to the sole), not only prints where they plant")] public bool ploughTrench = true;
        [Tooltip("3b: the trench a ploughing leg cuts: half width as a share of ankle-to-ball (the shin and the knee push the snow aside, wider than the boot)")] public float ploughWidthShare = 0.8f;
        [Tooltip("S0-MOVE-4's rules on the walker (MoveBody with `move`: loose snow under the footprint, plough drag, stamina, packing), so the deep-snow gait plays at the game's true speed. Off = Core's old walker slowdown (none under 0.5 m)")] public bool moveRules = true;
    }

    // 6 and the load: how heavy the body moves. The game may drive `load` later (pack weight, fatigue)
    [Serializable]
    public sealed class FeelSettings
    {
        [Tooltip("6: the run's up-down bounce keeps this share (the rest is taken out of the hips)")] [Range(0f, 1f)] public float runBounceKeep = 0.15f;
        [Tooltip("6: running steps are this share of their length (shorter flight; cadence makes up the speed)")] [Range(0.5f, 1f)] public float runStride = 0.72f;
        [Tooltip("6: running hips sit lower by this share of the leg length")] [Range(0f, 0.15f)] public float runHipShare = 0.05f;
        [Tooltip("6: running upper body leans forward this much, degrees")] public float runLeanDeg = 7f;
        [Tooltip("6: running, the torso (hips to neck) leans at most this far forward of the body's own rest pose, degrees, clip + run + load lean together (a loaded man, not a sprinter's dive). Slope lean comes on top")] public float runLeanCapDeg = 12f;
        [Tooltip("6: running, the lowest this share of the knee height of a foot's rise is kept as the clip has it (lift-off and landing stay the clip's, so the plant and the foot lock read them)")] [Range(0f, 0.5f)] public float runFootFreeShare = 0.15f;
        [Tooltip("6: ...above it a running foot rises only this share of the clip's rise (a loaded run is close to a shuffle: the feet barely leave the ground)")] [Range(0.1f, 1f)] public float runFootLift = 0.45f;
        [Tooltip("6: running, a swinging sole rises at most this share of the knee height over its ground (no high heel kick behind)")] [Range(0.1f, 1f)] public float runFootCapShare = 0.4f;
        [Tooltip("The head turns back up by this share of the torso's lean over its rest pose (eyes ahead, not on the ground), walking and running")] [Range(0f, 1f)] public float headUpShare = 0.8f;
        [Tooltip("6: running arms swing this share of the clip's swing (closer, calmer)")] [Range(0f, 1f)] public float runArmSwing = 0.6f;
        [Tooltip("Pack load / fatigue, 0..1 (keys - and =): the upper body leans forward and the arms swing less, walking and running")] [Range(0f, 1f)] public float load = 0.5f;
        [Tooltip("At full load the upper body leans forward this much, degrees")] public float loadLeanDeg = 12f;
        [Tooltip("At full load the hips sit lower by this share of the leg length, and the steps shorten by this share")] [Range(0f, 0.2f)] public float loadHipShare = 0.03f, loadStrideShort = 0.08f;
        [Tooltip("At full load the arms swing this share less")] [Range(0f, 1f)] public float loadArmCalm = 0.35f;
        [Tooltip("Seconds over which the arm swing's middle is found (the swing is scaled about it)")] public float armMidSeconds = 0.5f;
    }


    // ANIM-FIX-1: the bought locomotion clips swing the shoulders against the hips too far and too fast (reads like a comic).
    // A loaded pack locks the torso: after the Animator the chest's twist over the hips is cut and slowed, and the head is
    // turned back by the same amount so the gaze stays where the clip had it
    [Serializable]
    public sealed class TorsoSettings
    {
        [Tooltip("Y: calm the torso twist (off = the clips' own swing)")] public bool on = true;
        [Tooltip("Y's third state: calmer (strongKeep in place of twistKeep)")] public bool strong = false;
        [Tooltip("The twist swing (chest yaw over the hips, about its slow middle) keeps this share after the low-pass. The low-pass alone already takes the swing to about half at walk and run cadence (measured: AnimCheck.CheckTwist), so 1 = about half of the clip's")] [Range(0f, 1f)] public float twistKeep = 1f;
        [Tooltip("Calmer (Y's third state): keeps this share after the low-pass (0.5 = about a quarter of the clip's)")] [Range(0f, 1f)] public float strongKeep = 0.5f;
        [Tooltip("The twist swing is low-passed over this many seconds (slower)")] public float twistSmooth = 0.2f;
        [Tooltip("The twist's slow middle (a lasting turn, the rest pose's own offset; kept as it is) is found over this many seconds")] public float twistMidSeconds = 1.0f;
        [Tooltip("The neck and head turn back by this share of the cut (1 = the gaze stays where the clip had it)")] [Range(0f, 1f)] public float headCounter = 1f;
    }

    [Serializable]
    public sealed class ArmSettings
    {
        [Tooltip("Room left between the arm and the torso's edge, m")] public float margin = 0.015f;
        [Tooltip("The most an upper arm turns out, degrees")] public float maxDeg = 20f;
        [Tooltip("The most a point is pushed out when searching for the edge, m")] public float maxPush = 0.2f;
        [Tooltip("In front of / behind the torso the turn fades out over this last share of its depth")] [Range(0.05f, 1f)] public float fade = 0.35f;
        [Tooltip("The fist's middle past the wrist, as a share of the forearm")] [Range(0f, 0.6f)] public float fistShare = 0.3f;
        [Tooltip("Seconds to ease the arm back in after the hand has passed (it turns out at once)")] public float release = 0.08f;
        [Tooltip("Torso vertices: the band from the hips up this share of hips-to-neck")] [Range(0.2f, 1f)] public float bandTop = 0.65f;
        [Tooltip("... and down this share below the hips (the belt and pouches the hand passes)")] [Range(0f, 0.5f)] public float bandBottom = 0.15f;
        [Tooltip("Torso edge = this percentile of the vertices' distance out, per sector (drops stray verts)")] [Range(0.8f, 1f)] public float percentile = 0.97f;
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
