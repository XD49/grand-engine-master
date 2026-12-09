using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Ring 1 pass 1, job R13: the field mast and the build circles (walkthrough step 7; mechanics sheet F1 rows "Field mast" and
    // "Long belt"). Behind ring1_on (and ring1_build_circle).
    //   Under ring 1 a building goes down only inside a build circle: the base's (round the home heat source's place, which stays
    //   even if the stove is a ruin; ring1_base_build_m) or a standing field mast's (ring1_mast_build_m, 15 m in the walkthrough).
    //   ONE check (BuildCircle.Why, inside Builder.Check) serves the build view, third person and the sim's Place command alike.
    //   Long belt: a belt tile right next to the end of the belt last laid is allowed anywhere, so one run can leave the circle
    //   (the circle moves with the belt's end). No spool.
    //   The mast is a pocket item (FIELD tab) set down with N, like the field burner. Setting it down is not limited (it is how you
    //   make a circle). It is a building, so an enemy can break it, and its circle goes with it.
    public static class BuildCircle
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_build_circle", 1) == 1;
        public static float BaseM => Knobs.Get("ring1_base_build_m", 20f);
        public static Vector3 BaseAt => Ring1.HomeHeatPos;
        public static string Outside => SetDown.On ? "Outside the build circle: set down a field mast, or lay belt on from a belt's end" : "Outside the build circle: set down a field mast (N), or lay belt on from a belt's end";

        public static bool Inside(Vector3 p)
        {
            if (Flat(p - BaseAt) <= BaseM * BaseM) return true;
            float r = FieldMast.BuildM;
            foreach (var m in FieldMast.All) if (!m.wrecked && Flat(p - m.Centre) <= r * r) return true;
            return false;
        }
        static float Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude; }

        // null = you may build here. beltEnd = the tile of the belt last laid (this drag's in the view, else the sim's)
        public static string Why(BKind k, Vector2Int origin, int size, Vector2Int? beltEnd)
        {
            if (!On) return null;
            if (Inside(Grid.ToWorld(origin) + new Vector3((size - 1) * 0.5f, 0f, (size - 1) * 0.5f))) return null;
            if (k == BKind.Belt && beltEnd.HasValue && (origin - beltEnd.Value).sqrMagnitude == 1) return null; // the circle moves with the belt's end
            return Outside;
        }
    }

    public class FieldMast : Building
    {
        public static readonly List<FieldMast> All = new List<FieldMast>();
        public static float BuildM => Knobs.Get("ring1_mast_build_m", 15f);
        public const string PointNameC = "mast"; // the ruin remembers it by this (Ruin.stove), like the stoves

        public static FieldMast Make(Vector2Int tile)
        {
            var m = new FieldMast { kind = BKind.Wall, origin = tile, dir = 0 }; // Wall: a plain solid building with no ore in it
            Grid.Register(m); All.Add(m);
            Views.Spawn<FieldMastView>(m, "FieldMast", Grid.ToWorld(tile));
            Telemetry.Log("mast_place", "x", tile.x, "z", tile.y);
            return m;
        }
        public override bool CanRotate => false;
        protected internal override void Removed() { All.Remove(this); base.Removed(); }
        public static void Reset() => All.Clear();

        // N with a mast in the pockets (and no burner to set down or switch): the mast goes down on `tile`
        public static FieldMast Press(Engineer en, Vector2Int tile)
        {
            if (!Ring1.On || !en || en.Dead || SetDown.On) return null; // PLAY-2 item 2: through the Builder instead
            int i = en.carry.LastIndexOf(OreType.FieldMast);
            if (i < 0 || Grid.At(tile) != null) return null;
            en.RemoveAt(i);
            return Make(tile);
        }
    }

    // grey box: a thin pole with a small lamp on top
    public class FieldMastView : View
    {
        protected override void Build()
        {
            var iron = new Color(0.3f, 0.3f, 0.32f);
            Prim.Box("Foot", transform, new Vector3(0.6f, 0.15f, 0.6f), new Vector3(0f, 0.08f, 0f), iron);
            Prim.Box("Pole", transform, new Vector3(0.12f, 3f, 0.12f), new Vector3(0f, 1.6f, 0f), iron, false);
            var lamp = Prim.Box("Lamp", transform, new Vector3(0.25f, 0.2f, 0.25f), new Vector3(0f, 3.2f, 0f), new Color(1f, 0.8f, 0.5f), false);
            var r = lamp.GetComponent<Renderer>();
            if (r && Application.isPlaying) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", new Color(2f, 1.4f, 0.7f)); }
            var glow = new GameObject("Glow").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = Vector3.up * 3.2f;
            glow.type = LightType.Point; glow.color = new Color(1f, 0.8f, 0.55f); glow.range = 6f; glow.intensity = 1f;
        }
        protected override void Draw(float dt) { }
    }

    // F1: the edge of every build circle as a plain line on the ground, in the build view only (one line for the base, one per mast)
    public class BuildCircleView : MonoBehaviour
    {
        const int Segs = 64;
        readonly List<LineRenderer> lines = new List<LineRenderer>();
        Material mat;
        public static BuildCircleView Make(Transform parent)
        {
            var g = new GameObject("BuildCircles"); g.transform.SetParent(parent, false);
            return g.AddComponent<BuildCircleView>();
        }
        void LateUpdate()
        {
            bool show = BuildCircle.On && !ColdRule.On && IsoCamera.I && !IsoCamera.Third; // PLAY3-3: no circles under the one placing rule
            int n = 0;
            if (show)
            {
                Ring(n++, BuildCircle.BaseAt, BuildCircle.BaseM);
                foreach (var m in FieldMast.All) if (!m.wrecked) Ring(n++, m.Centre, FieldMast.BuildM);
            }
            for (int i = n; i < lines.Count; i++) lines[i].enabled = false;
        }
        void Ring(int i, Vector3 c, float r)
        {
            while (lines.Count <= i)
            {
                var go = new GameObject("Circle"); go.transform.SetParent(transform, false);
                var l = go.AddComponent<LineRenderer>();
                l.loop = true; l.positionCount = Segs; l.useWorldSpace = true; l.widthMultiplier = 0.15f;
                l.sharedMaterial = mat ? mat : (mat = Prim.Emissive(new Color(0.85f, 0.8f, 0.6f)));
                l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                lines.Add(l);
            }
            var line = lines[i]; line.enabled = true;
            for (int s = 0; s < Segs; s++)
            {
                float a = s * Mathf.PI * 2f / Segs;
                line.SetPosition(s, new Vector3(c.x + Mathf.Cos(a) * r, 0.06f, c.z + Mathf.Sin(a) * r));
            }
        }
    }
}
