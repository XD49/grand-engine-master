using UnityEngine;

namespace GrandEngine
{
    // IMPORT-1 (Coder 3): Art's ART-2 batch (17 D0 models, 12-09) in place of the grey boxes. ONE switch, ring1_art_props (ships 0 =
    // the grey boxes exactly), and one knob per group (ring1_prop_<part>, 1 = use it) so any one can fall back:
    //   gather (scrap chunks A/B/C, coal heap, dead trees A/B, log pile, supply crate), orerock (A/B on each ore patch's rim),
    //   campfire, bench, sledge, burner (field burner), drill (burner drill).
    // The files are copies in Resources/Props/<Name>/<Name>.fbx + <Name>_atlas.png (from ArtSource, the import list on main 9ed67bd7).
    // Materials, filtering (ring1_art_bilinear) and the albedo lift are BaseArt's, shared with the base set. The models carry no
    // colliders: a building that had a solid grey box keeps an unseen one (BaseArt.Blocker) fitted to the model, not the box.
    public static class PropArt
    {
        public const string Gather = "gather", OreRock = "orerock", Campfire = "campfire", Bench = "bench", Sledge = "sledge", Burner = "burner", Drill = "drill";
        public static bool On => Knobs.Get("ring1_art_props", 0f) > 0.5f;
        public static bool Use(string part) => On && Knobs.Get("ring1_prop_" + part, 1f) > 0.5f;

        // the model under parent (its foot at the parent's origin), skinned with its atlas; null when the part is off or the file is missing
        public static GameObject Make(string part, string name, Transform parent)
        {
            if (!Use(part)) return null;
            string res = "Props/" + name + "/" + name;
            var m = Resources.Load<GameObject>(res); if (!m) { Debug.LogWarning("IMPORT-1: missing " + res); return null; }
            var go = Object.Instantiate(m, parent, false); go.name = "Art_" + name; // not the grey box names
            var mat = BaseArt.Mat(res + "_atlas", res + "_atlas", null);
            if (mat) BaseArt.Skin(go, mat);
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(c);
            return go;
        }

        // turn the model about Y (under its own root turn) so Art's node `node` lies on the side `sign` of the parent's local Z
        // (+1 = front/+Z, -1 = back/-Z); Art's Blender forward does not always match the grey box's front
        public static void Face(GameObject art, string node, float sign)
        {
            var n = BaseArt.Node(art ? art.transform : null, node); if (!n) return;
            var p = art.transform.parent; if (!p) return;
            var l = p.InverseTransformPoint(n.position); l.y = 0f;
            if (l.sqrMagnitude < 1e-4f) return;
            float want = sign > 0f ? 0f : 180f, have = Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg;
            art.transform.RotateAround(p.position, p.up, want - have);
        }

        // the model's size in the parent's space (renderers' bounds), for its unseen collider
        public static Bounds Size(GameObject art)
        {
            var p = art.transform.parent; var b = new Bounds(); bool any = false;
            foreach (var r in art.GetComponentsInChildren<Renderer>(true))
            {
                var wb = r.bounds; var c = p ? p.InverseTransformPoint(wb.center) : wb.center;
                var lb = new Bounds(c, wb.size); // the parents here are unscaled and upright
                if (!any) { b = lb; any = true; } else b.Encapsulate(lb);
            }
            return b;
        }
        // an unseen box collider round the model (walking into it stays like walking into the grey box did)
        public static GameObject Blocker(GameObject art, float shrink = 0.9f)
        {
            var b = Size(art); var s = b.size; s.x *= shrink; s.z *= shrink;
            return BaseArt.Blocker("Blocker", art.transform.parent, PrimitiveType.Cube, s, b.center);
        }

        // a soft flame for the campfire / burner: a small upward particle stream (the models carry only an empty at the flame point)
        public static ParticleSystem Flame(Transform parent, Vector3 local, float size)
        {
            var ps = Puffs.Make(parent, local, new Color(1f, 0.55f, 0.18f, 0.9f), size, 0.45f, 0.6f);
            var main = ps.main; main.loop = true; main.startSpeed = 0.6f;
            var em = ps.emission; em.enabled = true; em.rateOverTime = Knobs.Get("ring1_prop_flame_rate", 28f);
            var sh = ps.shape; sh.angle = 8f; sh.radius = 0.08f * size / 0.3f;
            ps.Play();
            return ps;
        }
    }

    // IMPORT-1: ore rocks A/B (scenery, no collider, nothing to mine) on each ore patch's rim, ring1_prop_orerock_n per patch, on
    // tiles just outside the ore with no building, so a field reads from afar and a drill never stands in a rock. Seeded by the patch.
    public class OreRockView : MonoBehaviour
    {
        int built = -1;
        public static OreRockView Make(Transform parent) { var g = new GameObject("OreRocks"); g.transform.SetParent(parent, false); return g.AddComponent<OreRockView>(); }
        void Update()
        {
            int want = PropArt.Use(PropArt.OreRock) ? OrePatches.All.Count : 0;
            if (want == built) return;
            built = want;
            foreach (Transform c in transform) Destroy(c.gameObject);
            if (want == 0) return;
            int n = Mathf.Max(0, Knobs.GetI("ring1_prop_orerock_n", 3));
            foreach (var p in OrePatches.All)
            {
                var rim = new System.Collections.Generic.List<Vector2Int>();
                for (int x = p.x0 - 1; x <= p.x0 + p.w; x++)
                    for (int y = p.y0 - 1; y <= p.y0 + p.h; y++)
                    {
                        var t = new Vector2Int(x, y); if (OrePatches.HasOre(t) || Grid.At(t) != null) continue;
                        if (OrePatches.HasOre(t + Vector2Int.right) || OrePatches.HasOre(t + Vector2Int.left) || OrePatches.HasOre(t + Vector2Int.up) || OrePatches.HasOre(t + Vector2Int.down)) rim.Add(t);
                    }
                var rng = new System.Random(p.x0 * 7919 + p.y0 * 104729 + OrePatches.Seed);
                for (int i = 0; i < n && rim.Count > 0; i++)
                {
                    int j = rng.Next(rim.Count); var t = rim[j]; rim.RemoveAt(j);
                    var at = new GameObject("OreRock").transform; at.SetParent(transform, false); at.position = new Vector3(t.x, 0f, t.y);
                    var art = PropArt.Make(PropArt.OreRock, i % 2 == 0 ? "OreRockA" : "OreRockB", at);
                    if (art) art.transform.RotateAround(at.position, Vector3.up, rng.Next(360));
                }
            }
        }
    }
}
