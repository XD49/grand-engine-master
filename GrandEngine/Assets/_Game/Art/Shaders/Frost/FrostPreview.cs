using UnityEngine;

namespace GrandEngine.ArtTools
{
    // Art, 2026-12-02: EDIT-MODE ONLY preview driver for the frost-ground shader (Heat.hlsl globals). Put it on any object in a
    // test scene with a plane using Resources/Frost/M_FrostGround and drag the sliders. In Play mode it does nothing: the game's radial Power
    // field is the one heat source and sets _HeatR / _HeatCentre / _HeatWarmth / _HeatBuild itself.
    [ExecuteAlways]
    public class FrostPreview : MonoBehaviour
    {
        [Range(0, 6)] public int stage = 0;
        public float baseR = 50f, perStage = 15f;                    // locked: heat_base_m 50, heat_per_stage_m 15
        public bool north, east, south = true, west;                 // open faces (Power.FaceOf order N=+z, E=+x, S=-z, W=-x)
        [Range(0, 1)] public float warmth = 0f;
        public bool buildMode = false;
        public Vector2 centre = Vector2.zero;

        void Update()
        {
            if (Application.isPlaying) return;
            float R = baseR + perStage * stage;
            Shader.SetGlobalVector("_HeatR", new Vector4(north ? R : 0, east ? R : 0, south ? R : 0, west ? R : 0));
            Shader.SetGlobalVector("_HeatCentre", new Vector4(centre.x, centre.y, 0, 0));
            Shader.SetGlobalFloat("_HeatWarmth", warmth);
            Shader.SetGlobalFloat("_HeatBuild", buildMode ? 1f : 0f);
        }
    }
}
