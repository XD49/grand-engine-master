using UnityEngine;

namespace GE.Survival.FullMap
{
    /// <summary>The full map (reports/ui/ui-radar-4/BUILD-RADAR-4.md). Off on disk: ForceOn, PlayOn or -fullMap turn it on.</summary>
    [CreateAssetMenu(menuName = "GE/Full map settings")]
    public sealed class FullMapSettings : ScriptableObject
    {
        [Tooltip("The one switch. Off: nothing of the map exists in the game")] public bool on;
        public enum Radar { Early80, Middle120, Late160 }
        [Tooltip("The radar he starts with; a save remembers a better one")] public Radar radar = Radar.Early80;
        public enum OpenFire { NotShown, Shown }
        [Tooltip("A fire that warms nobody (open wind). NotShown: the map tells only where it is warm (case A). Shown: its reach is drawn in the faintest amber")] public OpenFire openFire = OpenFire.NotShown;
        [Tooltip("Up and down, s")] public float moveS = 0.25f;
        [Tooltip("One turn of the arm, s")] public float turnS = 4f;
        [Tooltip("Ground nearer than this to his path is known, m")] public float walkedM = 25f;
        [Tooltip("He finds a sleeper when he sees it within this, m")] public float findM = 30f;
        [Tooltip("Asking the snow how warm the dots are: at most this long in a frame, ms")] public float budgetMs = 2.5f;
        [Tooltip("About this many height steps over the ground in reach")] public float heightSteps = 5f;
        public Texture2D ring, plate, plateNormal;
        public Shader glassShader, plateShader;

        static readonly float[] reach = { 80f, 120f, 160f };
        public static float ReachOf(Radar r) => reach[Mathf.Clamp((int)r, 0, 2)];
        /// <summary>Between two rings, m: a quarter of the reach</summary>
        public static float StepOf(Radar r) => ReachOf(r) / 4f;
        public static FullMapSettings Load() => Resources.Load<FullMapSettings>("FullMapSettings");
    }
}
