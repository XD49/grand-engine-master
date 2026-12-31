using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.Rendering;

[assembly: SheetRowsFrom(typeof(GE.Survival.CrashWatch.WatchTowerSheetRows))]

namespace GE.Survival.CrashWatch
{
    // TOWER-1 (the director 12-25 and 1 Jan: the Watcher is a lighthouse on the massif's summit, the old giant's body goes): a plain grey stand-in until Art has a model.
    // Where it stands is by rule from the land alone: the highest drawn ground at the land's highest cell. Nothing here knows a player: the tower is the world's, one per world,
    // and anyone may ask it whether it sees a place (Sees), so each player is judged for himself.
    // The switch watch.tower, off: the giant as before. CrashWatchRig.Seat hands over with one call at its end.
    public sealed class WatchTower
    {
        public static bool On;

        /// <summary>The tower's numbers (numbers.csv, watch.tower_*)</summary>
        public sealed class Numbers { public float HighM = 120f; }
        public static readonly Numbers N = new Numbers();

        /// <summary>The same number on every machine for the same land: the land's highest cell; -1 = the older land, which has no such cell</summary>
        public int Id { get; private set; }
        public Vector3 Foot { get; private set; }
        public float HighM { get; private set; }
        /// <summary>The eye is the lamp at the tower's full height; the roof over it is only looks</summary>
        public Vector3 Eye => Foot + Vector3.up * HighM;

        const float RoundM = 60f, StepM = 4f;

        /// <summary>The land's summit: the highest ground within RoundM of the land's highest cell. fallback: the older land's own peak</summary>
        public static WatchTower Of(TerrainGen g, Vector3 fallback, float highM)
        {
            var geo = g.Valley != null ? g.Valley.Geo : null; int cell = geo != null && geo.Tiers != null ? geo.Tiers.Tower : -1;
            var c = cell >= 0 ? geo.Place(cell) : new Vector2(fallback.x, fallback.z); var top = new Vector3(c.x, g.Height(c.x, c.y), c.y);
            for (float z = -RoundM; z <= RoundM; z += StepM) for (float x = -RoundM; x <= RoundM; x += StepM)
            { float h = g.Height(c.x + x, c.y + z); if (h > top.y) top = new Vector3(c.x + x, h, c.y + z); }
            return new WatchTower { Id = cell, Foot = top, HighM = highM };
        }

        /// <summary>Does the eye see the ground at this place, over the bare land? Asked for each player's own place</summary>
        public bool Sees(TerrainGen g, Vector3 at) => CrashWatchRocks.LandSeen(g, Eye, at.x, at.z);

        // ---------------- the stand-in ----------------
        const string Name = "Watcher tower (grey stand-in)";
        /// <summary>Stands the tower in the giant's place under root and hides his body; off: takes the tower away and shows him again. The rig keeps its own materials, so fog and light are its own</summary>
        public static WatchTower Stand(TerrainGen g, Vector3 fallback, Transform root, Transform giant, Material body, Material eye)
        {
            var was = root.Find(Name); if (was) { was.name = "gone"; Object.Destroy(was.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(was.gameObject); }
            if (giant) giant.gameObject.SetActive(!On); if (!On) return null;
            var t = Of(g, fallback, N.HighM); float h = t.HighM, foot = h * 0.11f, low = t.Foot.y;
            for (int i = 0; i < 16; i++) { float a = i * Mathf.PI / 8f; low = Mathf.Min(low, g.Height(t.Foot.x + Mathf.Cos(a) * foot, t.Foot.z + Mathf.Sin(a) * foot)); }
            float down = t.Foot.y - low + 40f; // its foot goes on into the rock: the far land's coarse cells may lie under the true summit
            var go = new GameObject(Name); go.transform.position = t.Foot;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterials = new[] { body, eye }; mr.shadowCastingMode = ShadowCastingMode.Off; mr.receiveShadows = false;
            go.AddComponent<MeshFilter>().sharedMesh = Shape(h, down); go.transform.SetParent(root, true);
            Debug.Log($"CW tower: {h:0} m on the land's summit ({t.Foot.x:0}, {t.Foot.z:0}), ground {t.Foot.y:0} m, id {t.Id}; its foot goes {down:0} m down");
            return t;
        }

        // rings of eight sides, from the rock up: shaft, gallery, lamp room (the eye), roof
        static Mesh Shape(float h, float down)
        {
            var v = new List<Vector3>(); var stone = new List<int>(); var lamp = new List<int>();
            void Band(List<int> to, float y0, float r0, float y1, float r1)
            {
                for (int i = 0; i < 8; i++)
                {
                    float a = i * Mathf.PI / 4f, b = (i + 1) * Mathf.PI / 4f; int k = v.Count;
                    v.Add(new Vector3(Mathf.Cos(a) * r0, y0, Mathf.Sin(a) * r0)); v.Add(new Vector3(Mathf.Cos(a) * r1, y1, Mathf.Sin(a) * r1));
                    v.Add(new Vector3(Mathf.Cos(b) * r1, y1, Mathf.Sin(b) * r1)); v.Add(new Vector3(Mathf.Cos(b) * r0, y0, Mathf.Sin(b) * r0));
                    to.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                }
            }
            float s = h * 0.045f; // half the lamp room's height
            Band(stone, -down, h * 0.11f, 0f, h * 0.11f); Band(stone, 0f, h * 0.11f, h - s * 1.6f, h * 0.055f);
            Band(stone, h - s * 1.6f, h * 0.055f, h - s * 1.4f, h * 0.085f); Band(stone, h - s * 1.4f, h * 0.085f, h - s, h * 0.085f); Band(stone, h - s, h * 0.085f, h - s, h * 0.045f);
            Band(lamp, h - s, h * 0.045f, h + s, h * 0.045f);
            Band(stone, h + s, h * 0.065f, h + s * 2.6f, 0f);
            var m = new Mesh { name = Name }; m.SetVertices(v); var white = new Color[v.Count]; for (int i = 0; i < white.Length; i++) white[i] = Color.white; m.SetColors(white);
            m.subMeshCount = 2; m.SetTriangles(stone, 0); m.SetTriangles(lamp, 1); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }
    }

    // the tower's own rows: one switch (my-switches.csv) and its height (numbers.csv)
    static class WatchTowerSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("watch.tower", () => WatchTower.On, v => WatchTower.On = v); // TOWER-1, off: the giant's body on its flank
            SheetRows.Where<WatchTower.Numbers>(() => new[] { WatchTower.N });
            SheetRows.H<WatchTower.Numbers>("watch.tower_high_m", n => n.HighM, (n, v) => n.HighM = v);
        }
    }
}
