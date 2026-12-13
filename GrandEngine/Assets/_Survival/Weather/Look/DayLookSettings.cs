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

        [Header("Flakes by day (white flakes vanish on white)")]
        [Range(0f, 1f)] public float flakeGrey = 0.5f;
        [Range(0f, 1f)] public float flakeAlpha = 0.7f;

        [Header("Blizzard by day")]
        [Tooltip("The air colour times this")] public float blizzardAirMult = 1.04f;
        [Tooltip("The whiter haze at the screen edges (0..1)")] [Range(0f, 1f)] public float blizzardEdge = 0.55f;
        [Tooltip("The edge haze at the bottom of the screen, times (keeps it off the player)")] [Range(0f, 1f)] public float edgeLow = 0.35f;
    }
}
