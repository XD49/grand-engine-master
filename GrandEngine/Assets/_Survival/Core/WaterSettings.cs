using UnityEngine;

namespace GE.Survival.Core
{
    // WATER-1 (director 12-26): every number of the water rules in one place, ready for the balance sheet (tab "Water", SYS-WATER-1; the
    // sheet's row is named in each line). Resources/Water.asset: change it while the game plays, it acts at once and stays after Play.
    // Step A: he floats and swims at the surface. Step B: stamina, going under, wet at once, the current, what he carries. All are stand-ins, the director's to set. Depths are shares of his height.
    [CreateAssetMenu(menuName = "GE/Survival/Water settings")]
    public sealed class WaterSettings : ScriptableObject
    {
        [Tooltip("water.knee: in water deeper than this the bed's slope does not stop him, share of his height")] [Range(0.05f, 0.6f)] public float knee = 0.28f;
        [Tooltip("water.waist: a fall into water deeper than this hurts nothing, share of his height (SYS-WATER-1: his own rule)")] [Range(0.2f, 0.85f)] public float waist = 0.55f;
        [Tooltip("water.swim_from: deeper than this he swims, share of his height. He also floats this deep, so nothing jumps when he starts")] [Range(0.4f, 0.85f)] public float swimFrom = 0.72f;
        [Tooltip("water.stand_from: swimming, he stands again when it is shallower than this, share of his height (keep it under swim_from)")] [Range(0.3f, 0.85f)] public float standFrom = 0.67f;
        [Tooltip("water.swim_ms: how fast he swims, m/s")] [Range(0.1f, 3f)] public float swimMs = 0.8f;
        [Tooltip("not on the sheet yet: seconds to reach that speed or stop")] [Range(0.05f, 2f)] public float swimAccelS = 0.4f;
        [Tooltip("water.out_reach_m: a bank or an ice edge he can climb is this near, m")] [Range(0.5f, 3f)] public float outReachM = 1.6f;
        [Tooltip("water.out_high_m: and its top is no higher over the water than this, m")] [Range(0.1f, 1.5f)] public float outHighM = 0.6f;
        [Tooltip("water.out_hold_s: he pushes toward it this long and climbs out, s")] [Range(0f, 2f)] public float outHoldS = 0.35f;
        [Tooltip("water.out_safe_s: ice he has just climbed onto does not crack for this long, s")] [Range(0f, 10f)] public float outSafeS = 2f;

        [Header("Strength and cold (step B)")]
        [Tooltip("water.swim_stamina: swimming costs this much each second, moving or not; nothing comes back")] [Range(0f, 10f)] public float swimStamina = 1f;
        [Tooltip("water.under_health: stamina empty, he goes under and loses this much health each second")] [Range(0f, 50f)] public float underHealth = 12.5f;
        [Tooltip("water.under_ms: under, he still moves this fast the way he pushes, m/s")] [Range(0f, 2f)] public float underMs = 0.4f;
        [Tooltip("not on the sheet: under, the top of his head is this far below the surface, m")] [Range(0.02f, 1f)] public float underM = 0.15f;
        [Tooltip("water.wet_from: in water deeper than this he is fully wet at once, share of his height")] [Range(0.05f, 0.85f)] public float wetFrom = 0.28f;

        [Header("The current (step B)")]
        [Tooltip("water.flow_k: the flow in m/s is this times the root of the river's slope")] [Range(0f, 40f)] public float flowK = 14f;
        [Tooltip("water.flow_min: a river flows at least this fast, m/s")] [Range(0f, 3f)] public float flowMin = 0.3f;
        [Tooltip("water.flow_max: and at most this fast, m/s")] [Range(0f, 8f)] public float flowMax = 3f;
        [Tooltip("water.flow_edge: at the river's edge the flow is this share of mid-stream")] [Range(0f, 1f)] public float flowEdge = 0.3f;
        [Tooltip("water.mouth_m: into still water past a river's mouth the flow dies out over this, m")] [Range(0.5f, 60f)] public float mouthM = 12f;
        [Tooltip("water.push_waist: the share of the flow that moves him at the waist (0 at the knee, 1 when he swims)")] [Range(0f, 1f)] public float pushWaist = 0.5f;
        [Tooltip("water.sweep_ms: past the waist a flow this fast takes him off his feet, m/s")] [Range(0.1f, 5f)] public float sweepMs = 1f;
        [Tooltip("water.sweep_s: ... after this long, s")] [Range(0f, 5f)] public float sweepS = 1f;

        [Header("What he carries (step B)")]
        [Tooltip("water.let_go_s: at the chest with wood or a core he stops; pushing on this long lets it go, s")] [Range(0f, 5f)] public float letGoS = 0.7f;
        [Tooltip("water.body_flow: dead bodies and dead small machines move at this share of the flow (they float where it is deeper than 0.4 m)")] [Range(0f, 1f)] public float bodyFlow = 0.7f;
        [Tooltip("water.loot_flow: loot that floats (wood, reeds, cloth, clothes)")] [Range(0f, 1f)] public float lootFlow = 0.9f;
        [Tooltip("water.heavy_flow: heavy loot (metal, stone, magazines, tins) rolls along the bed at this share of the flow")] [Range(0f, 1f)] public float heavyFlow = 0.2f;
        [Tooltip("water.small_dies_m: a small machine in open water deeper than this goes dark, m")] [Range(0.05f, 2f)] public float smallDiesM = 0.3f;
        [Tooltip("water.log_flow: a floating log or core moves at this share of the flow")] [Range(0f, 1f)] public float logFlow = 0.9f;

        // the two swim clips (SWIM-CLIPS-1). The heights are Coder 5's, measured on the clips: treading his root stays, swimming his body lies at the surface. Pictures only: nothing here moves him
        [Header("The swim clips (step B)")]
        [Tooltip("off = no swim clips: he stands in the water as before")] public bool swimClips = true;
        [Tooltip("into the water and out of it: the change of pose takes this long, s")] [Range(0.05f, 1.5f)] public float swimFadeS = 0.35f;
        [Tooltip("from treading water to swimming on, and back, s")] [Range(0.05f, 2f)] public float swimBlendS = 0.6f;
        [Tooltip("treading water: his body is lifted this much, m (minus = lower in the water)")] [Range(-0.5f, 1f)] public float swimTreadUp = 0f;
        [Tooltip("swimming on: his body is lifted this much, m, so that he lies at the surface")] [Range(-0.5f, 1.2f)] public float swimForwardUp = 0.65f;
        [Tooltip("swimming, he turns to the way he swims this fast, degrees a second")] [Range(30f, 720f)] public float swimTurnDegS = 240f;

        // ICE-CRACK-1: all stand-ins, no row on the sheet yet. Ice under 5 cm is open water (GroundData.MinWalkIce); a shore's ice is 7.5 cm
        [Header("Thin ice (ICE-CRACK-1)")]
        [Tooltip("off = thin ice never creaks or breaks")] public bool thinIce = true;
        [Tooltip("on ice thinner than this it creaks and thin lines show, cm")] [Range(5f, 15f)] public float iceWarnCm = 7.5f;
        [Tooltip("on ice thinner than this it cracks and then breaks, cm")] [Range(5f, 12f)] public float iceBreakCm = 6f;
        [Tooltip("from the loud crack to the break, s")] [Range(0.2f, 5f)] public float iceBreakS = 1.2f;
        [Tooltip("the hole is this wide, m (only ice under the warning thickness goes, and what is right under him)")] [Range(0.5f, 6f)] public float iceHoleM = 2f;
        [Tooltip("s between two creaks while he walks on it")] [Range(0.2f, 5f)] public float iceCreakS = 0.8f;

        static WaterSettings live;
        public static WaterSettings Live { get { if (!live) { live = Resources.Load<WaterSettings>("Water"); if (!live) live = CreateInstance<WaterSettings>(); } return live; } }
        // Play starts without a domain reload: the next Play reads the asset again
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { live = null; }
    }
}
