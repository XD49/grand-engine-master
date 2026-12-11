using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FLAME LOOK item 2 (Coder 4, 2026-12-11): every piece of wood in a fire drawn as itself, read from its FuelPiece only:
    //   size    a cylinder as thick as the piece (Cm) and as long as its mass at wood density; a thick piece (>= 12 cm: a round)
    //           lies across the bed, thinner ones lean in as a teepee. As it burns it shrinks (mass^(1/3) in every direction).
    //   unlit   brown, darker the wetter it is (wet = dark and glossy, and the fire's steam)
    //   catching lit, hardly burned yet: a small tongue on it, its skin just starting to glow
    //   burning lit: glowing seams (emission) under a skin that chars toward black with the share burned; a tongue on it
    //   out     not lit, part burned: black char, no glow, no tongue (the rules' own "went out, wood left" state is coming in
    //           trunk5; until then this is Lit == false with mass burned)
    //   drowned black and wet
    // Pieces are matched to the burn's list by order: the rules only append (Add) and remove (gone), never reorder, so a piece
    // keeps its slot, its first-seen mass (for the share burned) and its place in the stack. No allocation a frame.
    public sealed class FirePieces
    {
        public const int Max = 16;
        const float Density = 480f;  // kg per m3, dry-ish split wood
        readonly Transform[] t = new Transform[Max]; readonly Renderer[] r = new Renderer[Max];
        readonly float[] fullKg = new float[Max], cm = new float[Max], lastKg = new float[Max], yaw = new float[Max];
        readonly bool[] lies = new bool[Max], everLit = new bool[Max];
        int n; readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        readonly Transform parent; readonly Material mat; readonly FireSceneSettings s; readonly float seed;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"), EmissionId = Shader.PropertyToID("_EmissionColor");

        // where the lit pieces burn (the flame tongues sit there) and how far each has caught (0 just lit .. 1 burning well)
        public readonly Vector3[] LitAt = new Vector3[Max]; public readonly float[] LitCaught = new float[Max]; public int LitN; public bool RoundLit;   // a lit round lies in the fire: the flame stands on it, not over it
        public int Shown => n;

        public FirePieces(Transform parent, Material woodMat, FireSceneSettings s, float seed)
        {
            this.parent = parent; mat = woodMat; this.s = s; this.seed = seed;
            mat.EnableKeyword("_EMISSION"); mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            if (!cracks) cracks = MakeCracks(); mat.SetTexture("_EmissionMap", cracks);   // char cracks: the glow shows only in them
        }

        static Texture2D cracks;
        // burnt-wood char: blocky cracks (thin bright lines) on dark; tiles round the log
        static Texture2D MakeCracks()
        {
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat, name = "char cracks" };
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float u = x / (float)N, v = y / (float)N;
                float a = 1f - Mathf.Abs(Mathf.PerlinNoise(u * 6f + 11f, v * 3f) - 0.5f) * 9f;        // long cracks along the grain
                float b = 1f - Mathf.Abs(Mathf.PerlinNoise(u * 3f, v * 9f + 5f) - 0.5f) * 9f;         // short ones across
                float g = Mathf.Clamp01(Mathf.Max(a, b * 0.8f)); g = g * g;
                t.SetPixel(x, y, new Color(g, g, g, 1f));
            }
            t.Apply(); return t;
        }

        Transform Make(int k)
        {
            if (t[k]) return t[k];
            var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder); g.name = "Piece"; Object.Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false); r[k] = g.GetComponent<Renderer>(); r[k].sharedMaterial = mat;
            r[k].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return t[k] = g.transform;
        }

        // match the burn's pieces to the slots (order kept: drop slots whose piece is gone, append new ones)
        void Match(List<FuelPiece> ps)
        {
            int j = 0, m = Mathf.Min(ps.Count, Max);
            for (int i = 0; i < m; i++)
            {
                var p = ps[i];
                // skip slots that no longer match (their piece is gone): same thickness and no heavier than last seen
                while (j < n && !(Mathf.Abs(cm[j] - p.Cm) < 0.01f && p.Kg <= lastKg[j] + 1e-4f)) Drop(j);
                if (j < n) { lastKg[j] = p.Kg; j++; continue; }
                // a new piece
                fullKg[n] = Mathf.Max(p.Kg, 0.01f); cm[n] = p.Cm; lastKg[n] = p.Kg; lies[n] = p.Cm >= 12f; everLit[n] = p.Lit;
                yaw[n] = (n * 137.5f + seed * 40f) % 360f; Make(n); n++; j = n;
            }
            while (n > j) Drop(n - 1);
        }
        void Drop(int k)
        {
            var keep = t[k]; var keepR = r[k];
            for (int i = k; i < n - 1; i++) { t[i] = t[i + 1]; r[i] = r[i + 1]; fullKg[i] = fullKg[i + 1]; cm[i] = cm[i + 1]; lastKg[i] = lastKg[i + 1]; yaw[i] = yaw[i + 1]; lies[i] = lies[i + 1]; everLit[i] = everLit[i + 1]; }
            n--; t[n] = keep; r[n] = keepR; if (keep) keep.gameObject.SetActive(false);
        }

        // ps: the burn's pieces; glow: the coals' glow (0..1); drowned: black and wet; t: time
        public void Show(List<FuelPiece> ps, float glow, bool drowned, float time)
        {
            Match(ps); LitN = 0; RoundLit = false;
            int rounds = 0, sticks = 0;
            for (int k = 0; k < n; k++) { if (lies[k]) rounds++; else sticks++; }
            int ri = 0, si = 0;
            for (int k = 0; k < n; k++)
            {
                var p = ps[k]; var tr = t[k]; if (!tr.gameObject.activeSelf) tr.gameObject.SetActive(true);
                float share = Mathf.Clamp01(p.Kg / fullKg[k]), burned = 1f - share, f = Mathf.Max(0.3f, Mathf.Pow(share, 1f / 3f));
                float d = Mathf.Max(0.02f, cm[k] / 100f), rad = d * 0.5f;
                float len = Mathf.Clamp(fullKg[k] / (Density * Mathf.PI * rad * rad), 0.12f, lies[k] ? 0.8f : 0.55f);   // sticks: cut to fire length
                float dd = d * f, ll = len * f;
                Vector3 top; Quaternion rot; Vector3 pos;
                if (lies[k])
                {
                    // rounds lie across the middle, side by side
                    float off = (ri - (rounds - 1) * 0.5f) * (d * 1.05f); ri++;
                    var y = Quaternion.Euler(0f, yaw[0], 0f);
                    rot = y * Quaternion.Euler(0f, 0f, 90f);                                   // its axis along the bed, flat
                    pos = (y * Vector3.forward) * off + Vector3.up * (dd * 0.5f + 0.02f);
                    top = pos + Vector3.up * dd * 0.45f;
                }
                else
                {
                    // sticks lean in as a teepee round the rounds (or the middle)
                    float a = sticks > 0 ? si * 360f / Mathf.Max(3, sticks) + yaw[0] : 0f; si++;
                    float tilt = 38f + 6f * (k % 2) + (rounds > 0 ? 10f : 0f);
                    var y = Quaternion.Euler(0f, a, 0f); rot = y * Quaternion.Euler(tilt, 0f, 0f);
                    float ring = 0.5f * ll * Mathf.Sin(tilt * Mathf.Deg2Rad) + (rounds > 0 ? 0.18f : 0f);
                    var foot = y * Vector3.back * ring;
                    pos = foot + rot * Vector3.up * (ll * 0.5f) + Vector3.up * 0.02f;
                    top = foot * 1.05f + rot * Vector3.up * (ll * 0.6f);
                }
                tr.localRotation = rot; tr.localPosition = pos;
                tr.localScale = new Vector3(dd, ll * 0.5f, dd);   // a Unity cylinder is 2 high

                // the skin: brown, darker when wet; chars toward black with the share burned (lit or gone out); drowned black
                var c = Color.Lerp(s.dryWood, s.wetWood, Mathf.Clamp01(p.Wet / 0.6f));
                if (p.Lit) everLit[k] = true;
                bool everBurned = burned > 0.02f || everLit[k];   // once lit, its skin is charred even if little mass went (it went out early)
                c = Color.Lerp(c, new Color(0.06f, 0.05f, 0.045f), drowned ? 1f : everBurned ? Mathf.Clamp01((p.Lit ? 0.35f : 0.75f) + burned * 1.6f) : 0f);   // out: black
                // glowing seams: only while lit; catching = a weak glow, burning = strong, flickering; out = none
                float caught = Mathf.Clamp01(burned / 0.06f);
                float em = !drowned && p.Lit ? (0.25f + 0.75f * caught) * (0.75f + 0.5f * Mathf.PerlinNoise(time * 3f, seed + k * 1.7f)) * (0.6f + 0.4f * glow) : 0f;
                mpb.SetColor(BaseColorId, c); mpb.SetColor(EmissionId, new Color(1f, 0.32f, 0.06f) * (em * 3f));
                r[k].SetPropertyBlock(mpb);
                if (p.Lit && !drowned && lies[k]) RoundLit = true;
                if (p.Lit && !drowned && LitN < Max) { LitAt[LitN] = top; LitCaught[LitN] = caught; LitN++; }
            }
        }
    }
}
