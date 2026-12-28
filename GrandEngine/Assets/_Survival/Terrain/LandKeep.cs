using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // LAND-KEEP-1 (director 12-28: "keep the land"): a restart in the same Play (Alt+R, a death) with the same seed and shape takes the
    // land's seed-made numbers from the start before it: the valley map, the base ground (the one patch, or the first window), the water sheets' meshes
    // and the far land's vertices. Kept right after they were made, before anything in the game can touch the ground; nothing a player
    // changes is in here (snow dug or packed, trails, trees, burnt ground: all live in the ground's own arrays or in the scene, and are
    // new). Another key, or a missing part: made as before. Switch: TerrainSettings.keepLandOnRestart.
    public static class LandKeep
    {
        public sealed class GroundCopy
        {
            public int N; public float Cell; public long OffI, OffJ; public int Shifts;
            public Vector2 Origin; public float[] Ground, Snow, Packed, Ice, Water; public GroundKind[] Kind;
            // the generated points as they stand (right after the land is made: nothing has changed a point yet)
            public static GroundCopy Of(GroundData d)
            {
                int n = d.Nx; var c = new GroundCopy { N = n, Cell = d.Cell, Origin = d.Origin, Ground = new float[n * n], Snow = new float[n * n], Packed = new float[n * n], Ice = new float[n * n], Water = new float[n * n], Kind = new GroundKind[n * n] };
                Parallel.For(0, n, j =>
                {
                    for (int i = 0; i < n; i++)
                    {
                        int k = j * n + i; c.Ground[k] = d.BaseGroundAt(i, j); c.Snow[k] = d.BaseSnowAt(i, j); c.Packed[k] = d.BasePackedAt(i, j);
                        c.Ice[k] = d.BaseIceAt(i, j); c.Water[k] = d.WaterAt(i, j); c.Kind[k] = d.KindAt(i, j);
                    }
                });
                return c;
            }
            // copied into a new ground, never shared with it
            public GroundData Into(GroundData d)
            {
                int n = N; d.SetGeneratedBlock(0, 0, n, n, Ground, Kind, Snow, Ice);
                Parallel.For(0, n, j => { for (int i = 0; i < n; i++) { int k = j * n + i; d.SetWater(i, j, Water[k]); if (Packed[k] > 0f) d.SetGeneratedPacked(i, j, Packed[k]); } });
                return d;
            }
        }
        public sealed class FarTile { public float X, Z, Size, Cell; public float[] H; public Vector3[] V, N; public Color[] C; public Vector2[] U; }

        static string key;
        public static ValleyMap Valley; public static GroundCopy Ground; public static List<FarTile> Far; public static List<(string name, Mesh mesh)> Water;
        public static int Reused { get; private set; }
        public static string LastSaid { get; private set; } = "";

        // once a Play, not SubsystemRegistration or BeforeSceneLoad: a restart runs those again (CrashWatchRestart), and the land must live through it
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        public static void Clear()
        {
            if (Water != null) foreach (var (_, m) in Water) if (m) { if (Application.isPlaying) Object.Destroy(m); else Object.DestroyImmediate(m); }
            key = null; Valley = null; Ground = null; Far = null; Water = null; Reused = 0; LastSaid = "";
        }

        /// <summary>The start of a land. True: every part is here for this key and is to be used; false: the store is empty, ready for the new land's parts</summary>
        public static bool Open(string k)
        {
            string why = key == null ? "nothing kept yet" : key != k ? "another seed or shape" : Valley == null || Ground == null || Far == null || Water == null || Water.Exists(w => !w.mesh) ? "a part is missing" : null;
            if (why == null) { Reused++; LastSaid = "kept"; return true; }
            int r = Reused; Clear(); Reused = r; key = k; LastSaid = "made: " + why; return false;
        }
    }
}
