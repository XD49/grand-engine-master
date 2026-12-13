using UnityEngine;

namespace GE.Survival.FireScene
{
    // TOOL-1 (12-13): the tool bar's and the head light's numbers (Resources/ToolBar.asset)
    [CreateAssetMenu(menuName = "Survival/Tool bar settings", fileName = "ToolBar")]
    public sealed class ToolBarSettings : ScriptableObject
    {
        static ToolBarSettings live;
        public static ToolBarSettings Live { get { if (!live) live = Resources.Load<ToolBarSettings>("ToolBar"); if (!live) live = CreateInstance<ToolBarSettings>(); return live; } }

        [Header("The bar (bottom centre, icons, no words)")]
        [Tooltip("The most twigs the kindling slot counts to (the slot flashes when full)")] public int kindlingMax = 30;
        [Tooltip("The most sticks the sticks slot counts to")] public int sticksMax = 15;
        [Tooltip("The bar stays this many s after a change, then fades")] public float showS = 2f;
        [Tooltip("The fade, s")] public float fadeS = 0.6f;
        public float slotPx = 54f, gapPx = 6f, bottomPx = 58f;

        [Header("The head light (V)")]
        public float lampIntensity = 900f, lampRange = 30f, lampAngle = 46f;
        [Range(0f, 1f)] public float lampInner = 0.2f;
        [Tooltip("The most light the nearest snow in the cone gets (intensity / distance squared): 0.5: 1.2 still blew the pool white (Lead 12-13); 103 of 900 at ~2.7 m burnt it")] public float lampCapE = 0.6f;
        [Range(0f, 1f)] public float lampNearMin = 0.001f;
        [Tooltip("The cap counts nothing nearer than this, m: the ground just ahead set it and left the beam at 2 of 900 under the approved night")] public float lampCapFromM = 5f;
        [Tooltip("... nor nearer than this share of the aim distance (aimed 8 m out, the pool there is what is capped)")] [Range(0f, 1f)] public float lampCapAimShare = 0.8f;
        [Tooltip("The wide faint spill around the beam, its share of the beam's light")] [Range(0f, 1f)] public float spillShare = 0.12f;
        [Tooltip("The wide fill's own intensity, NOT capped (0 = spillShare of the capped beam). Under the approved night: ground to ~8 m, snags inside ~60 deg as dim shapes")] public float spillIntensity = 16f;
        [Tooltip("LAMP-B: the long throw, a narrow spot at the aimed point, not capped (0 = off)")] public float throwIntensity = 40f;
        [Tooltip("LAMP-B: the throw's cone, degrees")] public float throwAngle = 12f;
        [Tooltip("LAMP-B: the throw's reach, m")] public float throwRange = 30f;
        [Tooltip("LAMP-B: the throw's inner (full) cone share")] [Range(0f, 1f)] public float throwInner = 0.5f;
        public float spillAngle = 70f, spillRange = 12f; // 110 lit the hood and the pack from the head (a white blob looking down)
        public Color lampColour = new Color(1f, 0.95f, 0.86f);
        [Tooltip("The lamp on the head: this high over the feet, this far ahead of the face (ahead of the hood so the hood rim does not flare)")] public float headUpM = 1.66f, headForwardM = 0.38f; // 0.24 sat inside the hood's reach
        [Tooltip("How far the head turns from the body, deg: the light follows the crosshair inside this")] public float yawMax = 60f, pitchUpMax = 35f, pitchDownMax = 35f;
        [Tooltip("Looking level or up (nothing within this), the beam lands this far out along the look")] public float farM = 26f;
    }
}
