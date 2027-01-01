using GE.Survival.Core;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // ROOF-FLAKES-1 (the director: "No snow or wind go through our building"; the Lead's OK 1 Jan): no flake is drawn under a roof. Behind snow.roof_flakes; off = nothing is looked at and the shader draws as before.
    // A map round the camera says how high the highest still thing stands at each place (the roof rule is SnowOverhead's: built or wrecked things, no bodies). A flake lower than that is not drawn (LitAir.shader, its vertex part).
    // A LOOK only, one camera's own: the snow that settles is fire.roof's, the wind and the cold are not touched.
    public sealed class RoofMap
    {
        public const int N = 80, Looks = 64, NearCells = 16; public const float CellM = 0.5f, UpM = 25f, OverM = 0.6f, None = -1e5f; // 40 m round the camera (the flakes' box is 34); places looked at in a frame, half of them near; a thing must stand this far over the snow to be a roof
        readonly SnowOverhead roof; readonly int[] gx = new int[N * N], gz = new int[N * N]; readonly float[] top = new float[N * N]; Texture2D tex; int near, rest; bool dirty = true;
        static readonly int TexId = Shader.PropertyToID("_GE_RoofTex"), MId = Shader.PropertyToID("_GE_RoofM");
        public int Looked { get; private set; } public long Ticks { get; private set; } public Vector2Int Corner { get; private set; } = new Vector2Int(int.MinValue, 0);
        public RoofMap(SnowOverhead r) { roof = r; for (int i = 0; i < top.Length; i++) { top[i] = None; gx[i] = int.MinValue; } }
        static int Slot(int x, int z) => ((z % N + N) % N) * N + (x % N + N) % N;
        /// <summary>The top of what stands at a place, m in the world; None = open sky, or not looked at yet</summary>
        public float TopAt(float x, float z) { int a = Mathf.FloorToInt(x / CellM), b = Mathf.FloorToInt(z / CellM), s = Slot(a, b); return gx[s] == a && gz[s] == b ? top[s] : None; }
        public int Under { get { int c = 0; foreach (var h in top) if (h > None) c++; return c; } }

        public void Tick(GroundData g, Vector3 eye)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); roof.GatherBuilt(); int cx = Mathf.FloorToInt(eye.x / CellM), cz = Mathf.FloorToInt(eye.z / CellM); var c = new Vector2Int(cx - N / 2, cz - N / 2);
            if (c != Corner)
            {   // the camera went on: places new in the map are open until they are looked at
                Corner = c; for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int x = c.x + i, z = c.y + j, s = Slot(x, z); if (gx[s] == x && gz[s] == z) continue; gx[s] = x; gz[s] = z; if (top[s] != None) { top[s] = None; dirty = true; } }
            }
            int side = 2 * NearCells; for (int k = 0; k < Looks / 2; k++) { near = (near + 1) % (side * side); Look(g, cx - NearCells + near % side, cz - NearCells + near / side); }
            for (int k = 0; k < Looks / 2; k++) { rest = (rest + 1) % (N * N); Look(g, c.x + rest % N, c.y + rest / N); }
            Ticks += System.Diagnostics.Stopwatch.GetTimestamp() - t0;
        }
        void Look(GroundData g, int x, int z)
        {
            float wx = (x + 0.5f) * CellM, wz = (z + 0.5f) * CellM, gxm = (wx - g.Origin.x) / g.Cell, gzm = (wz - g.Origin.y) / g.Cell; Looked++;
            float h = gxm < 0f || gzm < 0f || gxm > g.Nx - 1 || gzm > g.Nz - 1 ? None : roof.TopOver(new Vector3(wx, g.SurfaceHeight(wx, wz), wz), OverM, UpM, None); int s = Slot(x, z); if (top[s] != h) { top[s] = h; dirty = true; }
        }
        public void Show()
        {
            if (!tex) { tex = new Texture2D(N, N, TextureFormat.RFloat, false, true) { name = "Roof map", filterMode = FilterMode.Point, hideFlags = HideFlags.HideAndDontSave }; dirty = true; }
            if (dirty) { tex.SetPixelData(top, 0); tex.Apply(false); dirty = false; }
            Shader.SetGlobalTexture(TexId, tex); Shader.SetGlobalVector(MId, new Vector4(Corner.x, Corner.y, 1f / CellM, N));
        }
        public void Close() { Shader.SetGlobalVector(MId, Vector4.zero); if (tex) { if (Application.isPlaying) Object.Destroy(tex); else Object.DestroyImmediate(tex); } tex = null; }
    }

    [DefaultExecutionOrder(6150)] // after the camera and the flakes (SnowIntensity 6100)
    public sealed class RoofFlakes : MonoBehaviour
    {
        public static bool On; // snow.roof_flakes
        public RoofMap Map { get; private set; } OneRig one; WoodFireRig fire; SnowOverhead roof; GroundData of;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { var r = FindAnyObjectByType<OneRig>(); if (r && !r.GetComponent<RoofFlakes>()) r.gameObject.AddComponent<RoofFlakes>(); }
        void LateUpdate()
        {
            if (!On) { Drop(); return; } if (!one) one = GetComponent<OneRig>(); if (!one || !one.Ready || one.Valley == null || one.Valley.Ground == null) return; var cam = one.Valley.Camera ? one.Valley.Camera.Cam : null; if (!cam) return;
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>();
            if (Map == null || of != one.Valley.Ground) { Drop(); of = one.Valley.Ground; roof = new SnowOverhead(one.Valley.Player ? one.Valley.Player.transform : null); Map = new RoofMap(roof); }
            roof.Wood = fire ? fire.W : null; Map.Tick(of, cam.transform.position); Map.Show();
        }
        void Drop() { Map?.Close(); Map = null; }
        void OnDestroy() => Drop();
    }
}
