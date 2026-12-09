using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Raid addendum B (Factorio rules): a building at 0 hp is destroyed. Its contents spill, and it leaves a ruin
    // (a red outline, Factorio 2.0's ghost on death). Click the ruin with the item in stock to rebuild it: that uses
    // the item, its full recipe again. Right-click clears it. Ruins never block building; building over one clears it.
    // ghost_on_death 0 = no ruins (harder still).
    public class Ruin : MonoBehaviour
    {
        public static readonly List<Ruin> All = new List<Ruin>();
        public static Ruin Hover; // the ruin under the mouse (Builder sets it; Hud shows its hint)
        public BKind kind; public Vector2Int origin; public int dir; public Deposit dep; public string stove; // R14: a stove's point name (it is a Chest kind)
        readonly List<Vector2Int> tiles = new List<Vector2Int>();
        Transform pin; float t;
        static Material red, pinMat, pinRed;

        public static Ruin At(Vector2Int tile) { foreach (var r in All) if (r && r.tiles.Contains(tile)) return r; return null; }

        public string HintText
        {
            get
            {
                string nm = GameState.BNames[(int)kind].Replace(" x2", "");
                int n = GameState.Stock[(int)kind];
                return n > 0 ? $"Ruined {nm}: click to rebuild ({n} in stock)   right-click to clear" : $"Ruined {nm}: craft one to rebuild it (TAB)   right-click to clear";
            }
        }

        // The building dies: contents spill, a ruin stays, the building is gone.
        public static void Break(Building b)
        {
            if (b == null || !b.Alive || b is EngineDock) return; // plain data: a removed building is not Unity-null, so Alive
            var c = b.Centre;
            var items = b.Drain();
            if (b is Drill d) { if (d.deposit) d.deposit.drill = null; GameState.Catalysts += d.TakeCharges(); } // charges go back to you (not ore)
            if (items.Count > 0) Spill.MakeMixed(c, items);
            if (b is Wall) Fight.OnWallWrecked(b); // the break-in, before the tile empties
            Fight.LostKinds.Add(b.kind);
            if (Knobs.GetI("ghost_on_death", 1) == 1) Make(b);
            for (int i = 0; i < 6; i++)
            {
                var g = Prim.Shape(PrimitiveType.Cube, "Rubble", null, Vector3.one * Random.Range(0.15f, 0.35f), c + Vector3.up * 0.6f, new Color(0.2f, 0.19f, 0.18f), true);
                g.layer = Layers.Debris;
                var rb = g.AddComponent<Rigidbody>(); rb.linearVelocity = Random.insideUnitSphere * 4f + Vector3.up * 3f;
                Object.Destroy(g, 2f);
            }
            Sfx.Die(true); if (Ring1.On) Sides.Explode(c); // R6a F1: it explodes
            var en = Engineer.I; if (en && (en.transform.position - c).sqrMagnitude < 400f) IsoCamera.Kick(0.15f);
            Telemetry.Log("building_destroyed", "kind", b.kind.ToString(), "x", b.origin.x, "y", b.origin.y, "spilled", items.Count);
            Grid.Remove(b); // unregister + the view goes
        }

        // SAVE-1: a saved ruin comes back: b is a fresh building of its kind, made only to give the ruin its footprint, then removed
        public static void Restore(Building b) { if (b == null) return; Make(b); Grid.Remove(b); }
        static void Make(Building b)
        {
            if (!red) { red = Prim.Emissive(new Color(1f, 0.2f, 0.15f)); red.SetColor("_EmissionColor", new Color(1f, 0.15f, 0.1f) * 2.5f); }
            if (!pinMat) { pinMat = Prim.Emissive(new Color(1f, 0.45f, 0.2f)); pinMat.SetColor("_EmissionColor", new Color(1f, 0.4f, 0.15f) * 3f); }
            if (!pinRed) { pinRed = Prim.Emissive(new Color(1f, 0.15f, 0.1f)); pinRed.SetColor("_EmissionColor", new Color(1f, 0.12f, 0.08f) * 5f); }
            var go = new GameObject("Ruin");
            var r = go.AddComponent<Ruin>();
            r.kind = b.kind; r.origin = b.origin; r.dir = b.dir;
            if (b is Drill d) r.dep = d.deposit;
            if (b is Stove st) r.stove = st.PointName;
            if (b is FieldMast) r.stove = FieldMast.PointNameC; // R13
            if (b is Bench) r.stove = Bench.PointNameC; // INV-1b: a repair brings the bench back
            if (b is Hopper) r.stove = Hopper.PointNameC; // W1: so a repair brings the hopper back, not a chest
            foreach (var t in b.Tiles()) r.tiles.Add(t);
            // the red outline around the footprint
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (var t in r.tiles) { x0 = Mathf.Min(x0, t.x); y0 = Mathf.Min(y0, t.y); x1 = Mathf.Max(x1, t.x); y1 = Mathf.Max(y1, t.y); }
            float cx = (x0 + x1) * 0.5f, cy = (y0 + y1) * 0.5f, w = x1 - x0 + 0.9f, h = y1 - y0 + 0.9f, th = 0.08f;
            go.transform.position = new Vector3(cx, 0, cy);
            Edge(go.transform, new Vector3(w, 0.06f, th), new Vector3(0, 0.02f, h * 0.5f));
            Edge(go.transform, new Vector3(w, 0.06f, th), new Vector3(0, 0.02f, -h * 0.5f));
            Edge(go.transform, new Vector3(th, 0.06f, h), new Vector3(w * 0.5f, 0.02f, 0));
            Edge(go.transform, new Vector3(th, 0.06f, h), new Vector3(-w * 0.5f, 0.02f, 0));
            // the pin over it (the wreck marker); red and tall for the break-in wall
            bool breakIn = b is Wall && Fight.IsHoleTile(b.origin);
            var p = Prim.Shape(PrimitiveType.Cube, "Pin", go.transform, new Vector3(0.35f, 0.35f, 0.35f), Vector3.up * 3f, Color.white);
            p.transform.localRotation = Quaternion.Euler(45f, 0, 45f);
            var s = Prim.Shape(PrimitiveType.Cylinder, "Stem", go.transform, new Vector3(0.06f, 1f, 0.06f), Vector3.up * 1.8f, Color.white);
            foreach (var rr in go.GetComponentsInChildren<Renderer>()) { rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; if (rr.gameObject != p.gameObject && rr.gameObject != s.gameObject) rr.sharedMaterial = red; }
            p.GetComponent<Renderer>().sharedMaterial = s.GetComponent<Renderer>().sharedMaterial = breakIn ? pinRed : pinMat;
            if (breakIn) { p.transform.localPosition *= 1.8f; p.transform.localScale *= 1.8f; s.transform.localPosition *= 1.8f; s.transform.localScale = new Vector3(0.1f, 1.8f, 0.1f); }
            foreach (var col in go.GetComponentsInChildren<Collider>()) Object.Destroy(col);
            r.pin = p.transform;
            All.Add(r);
        }

        static void Edge(Transform parent, Vector3 size, Vector3 at)
        {
            var e = Prim.Shape(PrimitiveType.Cube, "Edge", parent, size, at, Color.white);
            e.transform.localPosition = at;
        }

        public void Clear() { All.Remove(this); if (Hover == this) Hover = null; Object.Destroy(gameObject); }

        void Update()
        {
            // built over (by hand or by rebuilding): gone
            foreach (var tl in tiles) { var b = Grid.At(tl); if (b != null && !b.wrecked) { Clear(); return; } }
            if (dep && dep.drill != null) { Clear(); return; }
            t += Time.deltaTime;
            if (pin) pin.localRotation = Quaternion.Euler(45f, t * 90f, 45f);
        }

        void OnDestroy() { All.Remove(this); }
        public static void ClearAll() { foreach (var r in All.ToArray()) if (r) Object.Destroy(r.gameObject); All.Clear(); Hover = null; }
    }

    // Raid addendum A: the world tells you, not text. Dust columns where they come over the edge, birds flushed up.
    public class RaidFx : MonoBehaviour
    {
        static Material dust, bird;
        readonly List<Transform> parts = new List<Transform>();
        readonly List<Vector3> vel = new List<Vector3>();
        float t, life; bool grow;

        public static void Dust(Vector3 at, int n)
        {
            if (!dust) dust = Prim.Mat(new Color(0.42f, 0.38f, 0.33f), 0.05f);
            var fx = new GameObject("RaidDust").AddComponent<RaidFx>(); fx.life = 4.5f; fx.grow = true;
            at.y = 0;
            for (int i = 0; i < n * 4; i++)
            {
                var off = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)) * (2f + n);
                var g = Prim.Shape(PrimitiveType.Sphere, "Dust", fx.transform, Vector3.one * Random.Range(0.8f, 1.6f), at + off + Vector3.up * 0.5f, Color.white, true);
                g.GetComponent<Renderer>().sharedMaterial = dust; g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                foreach (var c in g.GetComponents<Collider>()) Object.Destroy(c);
                fx.parts.Add(g.transform); fx.vel.Add(Vector3.up * Random.Range(1.5f, 3f) + off.normalized * 0.4f);
            }
        }

        public static void Birds(Vector3 at)
        {
            if (!bird) bird = Prim.Mat(new Color(0.08f, 0.08f, 0.09f), 0.05f);
            var fx = new GameObject("RaidBirds").AddComponent<RaidFx>(); fx.life = 5f;
            at.y = 1f; var away = at; away.y = 0; away = away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward;
            for (int i = 0; i < 9; i++)
            {
                var g = Prim.Shape(PrimitiveType.Cube, "Bird", fx.transform, new Vector3(0.35f, 0.06f, 0.15f), at + Random.insideUnitSphere * 4f, Color.white, true);
                g.GetComponent<Renderer>().sharedMaterial = bird;
                foreach (var c in g.GetComponents<Collider>()) Object.Destroy(c);
                fx.parts.Add(g.transform); fx.vel.Add(away * Random.Range(5f, 8f) + Vector3.up * Random.Range(4f, 7f) + Random.insideUnitSphere * 1.5f);
            }
        }

        void Update()
        {
            float dt = Time.deltaTime; t += dt;
            for (int i = 0; i < parts.Count; i++)
            {
                if (!parts[i]) continue;
                parts[i].position += vel[i] * dt;
                if (grow) { vel[i] *= 1f - dt * 0.4f; parts[i].localScale *= 1f + dt * 0.35f; if (t > life - 1.2f) parts[i].localScale *= 1f - dt * 2.5f; }
                else parts[i].localScale = new Vector3(0.35f * (0.6f + 0.4f * Mathf.Abs(Mathf.Sin(t * 14f + i))), 0.06f, 0.15f);
            }
            if (t > life) Destroy(gameObject);
        }
    }
}
