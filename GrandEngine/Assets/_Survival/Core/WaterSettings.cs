using UnityEngine;

namespace GE.Survival.Core
{
    // WATER-1 (director 12-26): every number of the water rules in one place, ready for the balance sheet (tab "Water", SYS-WATER-1; the
    // sheet's row is named in each line). Resources/Water.asset: change it while the game plays, it acts at once and stays after Play.
    // STEP A only: he floats and swims at the surface. All are stand-ins, the director's to set. Depths are shares of his height.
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
