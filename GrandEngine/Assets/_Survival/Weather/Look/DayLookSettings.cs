using UnityEngine;

namespace GE.Survival.WeatherLook
{
    // WX-DAY (the WX-0 port, the Lead 12-13): the white day's look. Night is left exactly as the survival scenes have it.
    // The sight comes from the weather sim's ClimateProfile (WeatherSim.Live); with no sim, from the weather kind below.
    [CreateAssetMenu(menuName = "GE Survival/Day look (WX-0)", fileName = "DayLook")]
    public sealed class DayLookSettings : ScriptableObject
    {
        [Header("Sight past the player by day, m, when no weather sim drives the scene (by the weather kind)")]
        public float calmSightM = 90f;
        public float snowfallSightM = 35f;
        public float blizzardSightM = 15f;
        public float clearSightM = 300f;
        [Tooltip("By day the fog starts this far from the camera, m (WX-0: 3)")] public float fogStartM = 3f;
        [Tooltip("In a blizzard by day, m (WX-0: 0.5)")] public float fogStartBlizzardM = 0.5f;
        [Tooltip("Seconds the sight and the blizzard share take to follow the weather")] public float easeS = 8f;

        [Header("The snow ground (WX-0: 0.9)")]
        [Tooltip("How far flat open snow goes to the air colour by day (0 = lit as before); the relief keeps its ratio")] [Range(0f, 1f)] public float groundToAir = 0.9f;

        [Header("Packed snow by day (the BAND fix: the trodden clearing must not cut a hard line across the view)")]
        [Tooltip("Share of the packed tint kept by day: 0 = packed reads as loose, 1 = the full duller tint (the hard band). Slight keeps a trodden path readable")] [Range(0f, 1f)] public float packedKeepDay = 0.3f;
        [Tooltip("By day the packed edge widens over this share (0 = the night edge, 1 = as soft as the ground cells allow)")] [Range(0f, 1f)] public float packedFeatherDay = 0.7f;

        [Header("Day grey (director 12-13: 'a bit greyer so we can see the depth and silhouette', between the open world and the white day)")]
        [Tooltip("0 = the WX-0 white day, 1 = the mid grey day below; one number drives the air, the ground step and the ground's shade")] [Range(0f, 1f)] public float dayGrey = 0f;
        [Tooltip("The air / fog colour at dayGrey 1 (a little darker, slightly cool, not brown)")] public Color greyAir = new Color(0.56f, 0.59f, 0.63f);
        [Tooltip("The ground step at dayGrey 1 (flat snow takes this share of the air colour: below groundToAir so slopes shade and the ground parts from the sky)")] [Range(0f, 1f)] public float greyGroundToAir = 0.6f;
        [Tooltip("At dayGrey 1 flat snow sits this x the air colour (under 1: the ground a touch darker than the sky)")] [Range(0.5f, 1f)] public float greyGroundShade = 0.9f;

        [Header("Flakes by day (white flakes vanish on white)")]
        [Range(0f, 1f)] public float flakeGrey = 0.5f;
        [Range(0f, 1f)] public float flakeAlpha = 0.7f;

        [Header("Blizzard by day")]
        [Tooltip("The air colour times this")] public float blizzardAirMult = 1.04f;
        [Tooltip("The whiter haze at the screen edges (0..1)")] [Range(0f, 1f)] public float blizzardEdge = 0.55f;
        [Tooltip("The edge haze at the bottom of the screen, times (keeps it off the player)")] [Range(0f, 1f)] public float edgeLow = 0.35f;
    }
}
