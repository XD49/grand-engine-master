using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // C2-A: the Sump's grey box, and the F8 debug overlay (build view only): one flat tile per live warmth cell, coloured by how
    // much it holds, the Sump's cell outlined, and a line of numbers, so you can see why a raid came. The tiles are pooled.
    public class WarmthView : MonoBehaviour
    {
        public static bool Show;
        GameObject sump; Vector3 sumpAt;
        readonly List<GameObject> tiles = new List<GameObject>();
        readonly List<Renderer> rends = new List<Renderer>();
        MaterialPropertyBlock mpb;
        float redrawT;
        static readonly int ColorId = Shader.PropertyToID("_BaseColor"), ColorId2 = Shader.PropertyToID("_Color");

        void Update()
        {
            if (Warmth.SumpPlaced && !Ring1FireOnly.On && (sump == null || sumpAt != Warmth.SumpPos))
            {
                if (sump) Destroy(sump);
                sumpAt = Warmth.SumpPos;
                sump = Prim.Shape(PrimitiveType.Cylinder, "Sump", null, new Vector3(7f, 1.2f, 7f), sumpAt + Vector3.up * 0.6f, new Color(0.18f, 0.12f, 0.1f), true);
                Prim.Shape(PrimitiveType.Cylinder, "Sump mouth", sump.transform, new Vector3(0.55f, 1.1f, 0.55f), Vector3.up * 0.2f, new Color(0.05f, 0.03f, 0.03f));
            }
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f8Key.wasPressedThisFrame && IsoCamera.Mode == ViewMode.Build) { Show = !Show; Telemetry.Log("warmth_overlay", "on", Show); }
            bool on = Show && IsoCamera.Mode == ViewMode.Build;
            if (!on) { for (int i = 0; i < tiles.Count; i++) if (tiles[i].activeSelf) tiles[i].SetActive(false); return; }
            if ((redrawT -= Time.unscaledDeltaTime) > 0f) return;
            redrawT = 0.25f;
            if (mpb == null) mpb = new MaterialPropertyBlock();
            int n = Warmth.LiveCells; float c = Warmth.Cell, top = Mathf.Max(1f, Knobs.Get("warmth_overlay_full", 20f));
            while (tiles.Count < n)
            {
                var t = Prim.Shape(PrimitiveType.Cube, "Warmth cell", transform, Vector3.one, Vector3.zero, Color.white);
                tiles.Add(t); rends.Add(t.GetComponent<Renderer>());
            }
            for (int i = 0; i < tiles.Count; i++)
            {
                if (i >= n) { if (tiles[i].activeSelf) tiles[i].SetActive(false); continue; }
                Warmth.Live(i, out int x, out int z, out float v);
                var t = tiles[i]; if (!t.activeSelf) t.SetActive(true);
                t.transform.position = Warmth.CellCentre(x, z) + Vector3.up * 0.15f;
                t.transform.localScale = new Vector3(c * 0.94f, 0.05f, c * 0.94f);
                float k = Mathf.Clamp01(Mathf.Log10(1f + v) / Mathf.Log10(1f + top));
                var col = Color.Lerp(new Color(0.2f, 0.25f, 0.6f, 1f), new Color(1f, 0.25f, 0.05f, 1f), k);
                mpb.SetColor(ColorId, col); mpb.SetColor(ColorId2, col); rends[i].SetPropertyBlock(mpb);
            }
        }

        void OnGUI()
        {
            if (!Show || IsoCamera.Mode != ViewMode.Build) return;
            GUI.Label(new Rect(12, 120, 900, 22),
                $"WARMTH (F8)  cells {Warmth.LiveCells}  total {Warmth.Total:0.0}  added {Warmth.Added:0.0}  soaked {Warmth.Soaked:0.0}  " +
                $"Sump: reached {Warmth.Absorbed:0.0}  stored {Warmth.Stored:0.0}/{Knobs.Get("sump_cost_siphon", 4f):0}  waiting {Warmth.Waiting}/{Knobs.GetI("sump_group", 6)}  sent {Warmth.Sent} in {Warmth.Raids} raids");
        }
    }
}
