using System.Collections.Generic;
using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FLAME LOOK item 2 (Coder 4, 2026-12-11): every piece of wood in a fire drawn as itself, read from its FuelPiece only:
    //   size    a cylinder as thick as the piece (Cm) and as long as its mass at wood density. As it burns it shrinks
    //           (mass^(1/3) in every direction).
    //   place   PILE-1: each piece has its own cell in the pile (FirePile): a round lies flat low down (criss-cross by layer, a
    //           log cabin), anything thinner leans in toward the middle on top of what is there (a teepee), the pile spreading
    //           out when the middle is full. Its height comes from the pieces under it each frame, so the pile settles as they burn.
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
        public const int Max = 96;   // PILE-1: no cap on pieces in a fire; past this many the rest are not drawn
        const float Density = 480f;  // kg per m3, dry-ish split wood
        readonly Transform[] t = new Transform[Max]; readonly Renderer[] r = new Renderer[Max];
        readonly float[] fullKg = new float[Max], cm = new float[Max], lastKg = new float[Max], yaw = new float[Max];
        readonly bool[] lies = new bool[Max], everLit = new bool[Max];
        readonly int[] cell = new int[Max]; readonly float[] thickNow = new float[Max]; readonly float[] h = new float[FirePile.CellCount]; readonly int[] layers = new int[FirePile.CellCount]; int seq;
        int n; readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        readonly Transform parent; readonly Material mat; readonly FireSceneSettings s; readonly float seed;
        static readonly int BaseColorId = Shader.PropertyToID("_BaseColor"), EmissionId = Shader.PropertyToID("_EmissionColor");

        // where the lit pieces burn (the flame tongues sit there) and how far each has caught (0 just lit .. 1 burning well)
        public readonly Vector3[] LitAt = new Vector3[Max]; public readonly float[] LitCaught = new float[Max]; public int LitN; public bool RoundLit;   // a lit round lies in the fire: the flame stands on it, not over it
        public int Shown => n;
        // PILE-1: the pile's extent (fire-local, m): how far out any piece reaches, and the lit ones; its top
        public float PileRadius, LitRadius, PileTop;
        // PILE-1: where the burn's piece k is drawn (world), for picking it out of the fire; false past Max
        public bool PieceAt(int k, out Vector3 at) { if (k < 0 || k >= n || !t[k]) { at = default; return false; } at = t[k].position; return true; }
        // TEEPEE (director 12-12): the lit pile's top and lit wood (the flame stands on them), pieces that landed in the last
        // LickS (a lick of flame climbs each: foot to top, its age), and how many landed this frame (sparks, a jump in light)
        public const float LickS = 1.2f; public const int MaxLicks = 4;
        public float LitTop, LitKg; public int Landed, LickN;
        public readonly Vector3[] LickFoot = new Vector3[MaxLicks], LickTop = new Vector3[MaxLicks]; public readonly float[] LickAge = new float[MaxLicks];
        readonly float[] landT = new float[Max];
        // a stick's length in the fire, m: kindling short, branches and split logs long enough to stand in a teepee
        public static float Bark = 0.45f, StickGlow = 0.35f;   // PILE-2: the wood colour's darkness on the fire (1 = the settings' pale split wood)
        public static float StickCap(float cm) => Mathf.Min(1.3f, 0.35f + 0.3f * cm);   // twig 0.47, branch 1.1, log 1.3 m

        public FirePieces(Transform parent, Material woodMat, FireSceneSettings s, float seed)
        {
            this.parent = parent; mat = woodMat; this.s = s; this.seed = seed;
            mat.EnableKeyword("_EMISSION"); mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            if (!cracks) cracks = MakeCracks(); mat.SetTexture("_EmissionMap", cracks);   // char cracks: the glow shows only in them
            if (!charUp) charUp = MakeCharUp(); mat.SetTexture("_BaseMap", charUp);   // PILE-2: black char from the foot up (moved per piece by the map offset)
        }

        static Texture2D cracks;
        // PILE-2: char from the foot up: black under v 0.5, wood over it, a short soft edge; a cylinder's v runs foot to top, so
        // offsetting the map by (0.5 - line) puts the char line at 'line' of the length
        static Texture2D charUp;
        static Texture2D MakeCharUp()
        {
            const int N = 64; var t = new Texture2D(1, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "char up" };
            for (int y = 0; y < N; y++) { float v = (y + 0.5f) / N, g = Mathf.Lerp(0.1f, 1f, Mathf.SmoothStep(0f, 1f, (v - 0.47f) / 0.06f)); t.SetPixel(0, y, new Color(g, g, g, 1f)); }
            t.Apply(); return t;
        }
        static readonly int BaseMapStId = Shader.PropertyToID("_BaseMap_ST");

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
        void Match(List<FuelPiece> ps, float time)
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
                yaw[n] = (seq * 137.5f + seed * 40f) % 360f; Make(n); landT[n] = time; Landed++;
                // its cell in the pile, from the heights of the pieces already there (PILE-1)
                System.Array.Clear(h, 0, h.Length); for (int q = 0; q < n; q++) Stack(q, thickNow[q]);
                float d0 = Mathf.Max(0.02f, p.Cm / 100f); thickNow[n] = Thick(d0, lies[n]); cell[n] = FirePile.Choose(h, thickNow[n], lies[n], seq++, lies[n] ? d0 * 0.5f : 0f);
                n++; j = n;
            }
            while (n > j) Drop(n - 1);
            // many at once is a fire made or loaded with its wood, not wood put on: no licks, no sparks
            if (Landed > 3) { for (int k = n - Landed; k < n; k++) landT[k] = -99f; Landed = 0; }
        }
        void Drop(int k)
        {
            var keep = t[k]; var keepR = r[k];
            for (int i = k; i < n - 1; i++) { cell[i] = cell[i + 1]; thickNow[i] = thickNow[i + 1]; landT[i] = landT[i + 1]; t[i] = t[i + 1]; r[i] = r[i + 1]; fullKg[i] = fullKg[i + 1]; cm[i] = cm[i + 1]; lastKg[i] = lastKg[i + 1]; yaw[i] = yaw[i + 1]; lies[i] = lies[i + 1]; everLit[i] = everLit[i + 1]; }
            n--; t[n] = keep; r[n] = keepR; if (keep) keep.gameObject.SetActive(false);
        }

        // piece k onto the heights (h): a round on the highest cell under it, lifting them all; a stick on its cell. Returns
        // the height it lies on
        float Stack(int k, float thick)
        {
            int c = cell[k];
            if (lies[k]) { float r = thick * 0.5f, y = FirePile.Under(h, c, r); FirePile.Lay(h, c, r, y + thick); return y; }
            float y0 = h[c]; h[c] += thick; return y0;
        }
        // a piece's share of the pile's height: a round its thickness; a leaning stick a little more (it crosses others)
        static float Thick(float d, bool flat) => flat ? d : d * 1.2f;

        // ps: the burn's pieces; glow: the coals' glow (0..1); drowned: black and wet; t: time
        public void Show(List<FuelPiece> ps, float glow, bool drowned, float time)
        {
            Landed = 0; Match(ps, time); LitN = 0; RoundLit = false; PileRadius = 0f; LitRadius = 0f; PileTop = 0f; LitTop = 0f; LitKg = 0f; LickN = 0;
            System.Array.Clear(h, 0, h.Length); System.Array.Clear(layers, 0, layers.Length);
            int sj = 0;   // TEEPEE: a stick's place in the ring of sticks (by order among those still there: the teepee closes in as they burn)
            for (int pass = 0; pass < 2; pass++)   // rounds first (they lie low on the bed), then the sticks stand round and on them
            for (int k = 0; k < n; k++)
            {
                if (lies[k] != (pass == 0)) continue;
                var p = ps[k]; var tr = t[k]; if (!tr.gameObject.activeSelf) tr.gameObject.SetActive(true);
                float share = Mathf.Clamp01(p.Kg / fullKg[k]), burned = 1f - share, f = Mathf.Max(0.3f, Mathf.Pow(share, 1f / 3f));
                float d = Mathf.Max(0.02f, cm[k] / 100f), rad = d * 0.5f;
                if (cm[k] < 1f) d = 0.025f;   // PILE-2: a handful of twigs reads as one 2.5 cm bundle (one 4 mm twig is invisible)
                float len = Mathf.Clamp(fullKg[k] / (Density * Mathf.PI * rad * rad), 0.12f, lies[k] ? 0.8f : StickCap(cm[k]));   // sticks: cut to fire length
                float dd = d * f, ll = len * f;
                // PILE-1: on top of what is under it in its cell (their burned-down size: the pile settles)
                int ck = cell[k], layer = layers[ck]++; thickNow[k] = Thick(dd, lies[k]); float y0 = lies[k] ? Stack(k, thickNow[k]) : 0f;
                var cxz = FirePile.CellXZ(ck); var mid = new Vector3(cxz.x, 0f, cxz.y); int ring = FirePile.RingOf(ck);
                Vector3 top; Quaternion rot; Vector3 pos; float reach;
                if (lies[k])
                {
                    // a round lies flat: log cabin, each layer in a cell turned 90 deg to the one under it (ring 0 by its own yaw;
                    // out on the rings along the ring, then across it)
                    float a = ring == 0 ? yaw[k] : Mathf.Atan2(cxz.x, cxz.y) * Mathf.Rad2Deg + 90f;
                    var y = Quaternion.Euler(0f, a + 90f * (layer % 2), 0f);
                    rot = y * Quaternion.Euler(0f, 0f, 90f);                                   // its axis along the bed, flat
                    pos = mid + Vector3.up * (y0 + dd * 0.5f + 0.02f);
                    top = pos + Vector3.up * dd * 0.45f; reach = cxz.magnitude + ll * 0.5f;
                }
                else
                {
                    // TEEPEE: a stick stands round the middle, its foot on a ring that widens as sticks are added (a sunflower
                    // spread), leaning in 18-28 deg from upright so its top crosses the others over the middle; on a round if
                    // one lies under its foot
                    int j = sj++; float ga = (j * 137.5f + seed * 40f) * Mathf.Deg2Rad, R = Mathf.Min(0.08f + 0.085f * Mathf.Sqrt(j), 0.42f * ll);   // PILE-2: 30 pieces ~1 m across
                    var foot0 = new Vector3(Mathf.Sin(ga), 0f, Mathf.Cos(ga)) * R;
                    var inward = Quaternion.Euler(0f, (k * 53 % 17) - 8f, 0f) * -foot0.normalized;
                    float tilt = Mathf.Clamp(Mathf.Asin(Mathf.Clamp01(R * 0.95f / Mathf.Max(0.1f, ll * 0.85f))) * Mathf.Rad2Deg, 10f, 32f) + 4f * (Mathf.PerlinNoise(k * 0.71f, seed) - 0.5f);   // tops meet over the middle
                    var y = Quaternion.LookRotation(inward, Vector3.up); rot = y * Quaternion.Euler(tilt, 0f, 0f);
                    float under = h[FirePile.Nearest(new Vector2(foot0.x, foot0.z))];
                    var foot = foot0 + Vector3.up * (under + 0.02f);
                    pos = foot + rot * Vector3.up * (ll * 0.5f);
                    top = foot + rot * Vector3.up * (ll * 0.85f);
                    reach = R + dd;
                    if (time - landT[k] < LickS && LickN < MaxLicks) { LickFoot[LickN] = foot; LickTop[LickN] = foot + rot * Vector3.up * ll; LickAge[LickN] = time - landT[k]; LickN++; }
                }
                PileRadius = Mathf.Max(PileRadius, reach); PileTop = Mathf.Max(PileTop, top.y + dd * 0.5f);
                if (p.Lit) { LitRadius = Mathf.Max(LitRadius, reach); LitTop = Mathf.Max(LitTop, top.y); LitKg += p.Kg; }
                if (lies[k] && time - landT[k] < LickS && LickN < MaxLicks) { LickFoot[LickN] = pos; LickTop[LickN] = top + Vector3.up * 0.1f; LickAge[LickN] = time - landT[k]; LickN++; }
                tr.localRotation = rot; tr.localPosition = pos;
                tr.localScale = new Vector3(dd, ll * 0.5f, dd);   // a Unity cylinder is 2 high

                // the skin: brown, darker when wet; chars toward black with the share burned (lit or gone out); drowned black
                var c = Color.Lerp(s.dryWood, s.wetWood, Mathf.Clamp01(p.Wet / 0.6f)) * Bark;   // PILE-2: dark bark (the reference's sticks are dark against the flame)
                if (p.Lit) everLit[k] = true;
                bool everBurned = burned > 0.02f || everLit[k];   // once lit, its skin is charred even if little mass went (it went out early)
                c = Color.Lerp(c, new Color(0.06f, 0.05f, 0.045f), drowned ? 1f : everBurned ? Mathf.Clamp01((p.Lit ? 0.1f : 0.75f) + burned * 1.2f) : 0f);   // out: black
                // PILE-2: lit, the char climbs from the foot (where the flame is) to the top as it burns
                float line = p.Lit || everBurned ? Mathf.Clamp01(0.2f + burned * 1.6f + (p.Lit ? 0.1f : 0f)) : 0f;
                mpb.SetVector(BaseMapStId, new Vector4(1f, 1f, 0f, 0.53f - line));
                // glowing seams: only while lit; catching = a weak glow, burning = strong, flickering; out = none
                float caught = Mathf.Clamp01(burned / 0.06f);
                float em = !drowned && p.Lit ? (0.25f + 0.75f * caught) * (0.75f + 0.5f * Mathf.PerlinNoise(time * 3f, seed + k * 1.7f)) * (0.6f + 0.4f * glow) : 0f;
                if (!lies[k]) em *= StickGlow;   // PILE-2: standing sticks read dark against the flame, glowing only in their cracks
                mpb.SetColor(BaseColorId, c); mpb.SetColor(EmissionId, new Color(1f, 0.32f, 0.06f) * (em * 3f));
                r[k].SetPropertyBlock(mpb);
                if (p.Lit && !drowned && lies[k]) RoundLit = true;
                if (p.Lit && !drowned && LitN < Max) { LitAt[LitN] = top; LitCaught[LitN] = caught; LitN++; }
            }
        }
    }
}
