using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.Beat
{
    // BEAT-PLACE-1 (director 12-24): placeholder things scattered over the crash world, so he can walk and feel how often
    // something is in sight and whether things repeat. The places are the Level Designer's (LD-BEAT-PLACE-1, by seed: x, z, kind
    // K01 to K20), the shapes are Art's 20 flat-coloured markers (ART-BEAT-PLACEHOLDERS-1, pivot at the foot).
    // Each thing is made when its 40 m piece of land comes within reach of him and taken away when it is far, as the trees are
    // (TerrainTrees: 40 m cells), so the far ones cost nothing. The four tall kinds (K17 to K20) carry a small light at night.
    // They are solid to walk into and nothing else: no loot, no prompt.
    // One switch for the whole set: BeatRig.PlayOn / ForceOn (the start line throws PlayOn), or -beatPlaces on the command line;
    // BeatRig.Off (or -noBeatPlaces) takes them away whatever else is set.
    public sealed class BeatRig : MonoBehaviour
    {
        public static BeatRig I { get; private set; }
        public static bool ForceOn, PlayOn, Off;
        static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { hooked = false; I = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install() { if (!hooked) { hooked = true; SceneManager.sceneLoaded += (s, m) => Attach(); } Attach(); }
        public static bool SwitchedOn()
        {
            var a = Environment.GetCommandLineArgs();
            return !Off && Array.IndexOf(a, "-noBeatPlaces") < 0 && (ForceOn || PlayOn || Array.IndexOf(a, "-beatPlaces") >= 0);
        }
        static void Attach()
        {
            if (I || !SwitchedOn()) return; var t = FindAnyObjectByType<TerrainOne>(); if (!t) return;
            var r = new GameObject("Beat places (BEAT-PLACE-1)").AddComponent<BeatRig>(); r.T = t;
        }

        [Serializable] public sealed class Place { public int place; public string kind; public bool big, tall_or_lit; public float[] scene_xz; public float ground_m; }
        [Serializable] public sealed class World { public int seed; public int count; public Place[] places; }
        [Serializable] sealed class File { public World[] worlds; }
        public sealed class Kind { public string Id, Shape; public Color Colour; public bool Glows; public float HeightM, BelowM, WidthM; public GameObject Model; public Material Mat; public bool Stand; }
        public sealed class Thing { public Place P; public Kind K; public Vector3 At; public float Yaw; public GameObject Go; public Light Lamp; public Vector2Int Cell; public float SunkM; /* lowered on a slope so no side of the foot hangs */ }

        // live numbers (no asset yet: placeholders)
        public const float FootShare = 0.71f; /* of the width: the foot's reach from the middle, a box's corner */
        public float cellM = 40f, reachM = 300f; public int makePerFrame = 4;
        public float lampRangeM = 22f, lampIntensity = 6f, glowDay = 0.6f, glowNight = 2.5f;

        public TerrainOne T;
        public readonly Dictionary<string, Kind> Kinds = new Dictionary<string, Kind>();
        public readonly List<Thing> Things = new List<Thing>();       // every place of this seed (made or not)
        public int Standing { get; private set; }                      // made now
        public int SeedLaid { get; private set; } = int.MinValue;      // the seed the places are for
        public bool Laid { get; private set; }                         // the places of this land are read
        public bool All;                                               // the gates: every thing stands, near or far
        public string Note { get; private set; } = "";
        readonly Dictionary<Vector2Int, List<Thing>> byCell = new Dictionary<Vector2Int, List<Thing>>();
        readonly HashSet<Vector2Int> made = new HashSet<Vector2Int>(); readonly List<Vector2Int> drop = new List<Vector2Int>();
        File file; int builds = -1; OneRig one; bool night; Transform root;

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; foreach (var k in Kinds.Values) if (k.Mat) Destroy(k.Mat); }

        void Load()
        {
            var places = Resources.Load<TextAsset>("Beat/beat_places"); var kinds = Resources.Load<TextAsset>("Beat/kinds");
            if (!places || !kinds) { Note = "the place file or Art's kind list is missing (Resources/Beat)"; Debug.LogWarning($"BEAT {Note}"); file = new File { worlds = new World[0] }; return; }
            file = JsonUtility.FromJson<File>(places.text) ?? new File { worlds = new World[0] };
            // Art's list: "K01": { "shape": "box", "colour": "#FF4600", "emissive": false, ... "height_m": 1.6, "below_ground_m": 0.5, "width_m": 1.6 }
            foreach (Match m in Regex.Matches(kinds.text, "\"(K\\d\\d)\"\\s*:\\s*\\{([^}]*)\\}"))
            {
                string body = m.Groups[2].Value;
                string Str(string key) { var x = Regex.Match(body, "\"" + key + "\"\\s*:\\s*\"([^\"]*)\""); return x.Success ? x.Groups[1].Value : ""; }
                float Num(string key, float d) { var x = Regex.Match(body, "\"" + key + "\"\\s*:\\s*(-?[0-9.]+)"); return x.Success && float.TryParse(x.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : d; }
                var k = new Kind { Id = m.Groups[1].Value, Shape = Str("shape"), Glows = Regex.IsMatch(body, "\"emissive\"\\s*:\\s*true"), HeightM = Num("height_m", 2f), BelowM = Num("below_ground_m", 0.5f), WidthM = Num("width_m", 1f) };
                if (!ColorUtility.TryParseHtmlString(Str("colour"), out k.Colour)) k.Colour = Color.magenta;
                k.Model = Resources.Load<GameObject>("Beat/" + k.Id);
                Kinds[k.Id] = k;
            }
        }

        // the places of this land (a new seed, a rebuilt land: laid again)
        void Lay()
        {
            Clear(); Things.Clear(); byCell.Clear(); Laid = false; if (file == null) Load();
            builds = T.Builds; SeedLaid = T.Seed; World w = null; foreach (var x in file.worlds) if (x.seed == T.Seed) w = x;
            if (w == null || w.places == null) { Note = $"no places for seed {T.Seed} (the file has seeds {string.Join(", ", Array.ConvertAll(file.worlds, x => x.seed.ToString()))})"; Debug.Log($"BEAT {Note}"); Laid = true; return; }
            int noKind = 0;
            foreach (var p in w.places)
            {
                if (p.scene_xz == null || p.scene_xz.Length < 2 || !Kinds.TryGetValue(p.kind ?? "", out var k)) { noKind++; continue; }
                float x = p.scene_xz[0], z = p.scene_xz[1];
                // on a slope the downhill side of the foot would hang: the thing goes down until the lowest land under its foot is still inside the part Art made for under the ground
                float y = T.Gen.Height(x, z), low = y, rad = k.WidthM * FootShare;
                for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f; low = Mathf.Min(low, T.Gen.Height(x + Mathf.Cos(a) * rad, z + Mathf.Sin(a) * rad)); }
                float sunk = Mathf.Max(0f, y - (low + k.BelowM - 0.05f));
                var t = new Thing { P = p, K = k, SunkM = sunk, At = new Vector3(x, y - sunk, z), Yaw = Mathf.Repeat(p.place * 137.5f, 360f), Cell = new Vector2Int(Mathf.FloorToInt(x / cellM), Mathf.FloorToInt(z / cellM)) };
                Things.Add(t); if (!byCell.TryGetValue(t.Cell, out var l)) byCell[t.Cell] = l = new List<Thing>(); l.Add(t);
            }
            float most = 0f; int low3 = 0; foreach (var t in Things) { most = Mathf.Max(most, t.SunkM); if (t.SunkM > 0.3f) low3++; }
            Note = $"seed {T.Seed}: {Things.Count} places in {byCell.Count} pieces of {cellM:0} m; {low3} lowered more than 0.3 m for a slope (most {most:0.0} m){(noKind > 0 ? $", {noKind} with no kind or place" : "")}";
            Debug.Log($"BEAT laid: {Note}"); Laid = true;
        }

        public void Clear()
        {
            foreach (var t in Things) { if (t.Go) Destroy(t.Go); t.Go = null; t.Lamp = null; }
            made.Clear(); Standing = 0;
        }

        Material MatOf(Kind k)
        {
            if (k.Mat) return k.Mat;
            var sh = Shader.Find("Universal Render Pipeline/Lit"); if (!sh) sh = Shader.Find("Standard");
            k.Mat = new Material(sh) { name = "MK_" + k.Id + " (beat placeholder)" };
            k.Mat.color = k.Colour; if (k.Mat.HasProperty("_BaseColor")) k.Mat.SetColor("_BaseColor", k.Colour);
            if (k.Mat.HasProperty("_Smoothness")) k.Mat.SetFloat("_Smoothness", 0.1f);
            if (k.Glows) { k.Mat.EnableKeyword("_EMISSION"); k.Mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; k.Mat.SetColor("_EmissionColor", k.Colour.linear * (night ? glowNight : glowDay)); }
            return k.Mat;
        }

        void Make(Thing t)
        {
            if (t.Go) return; var k = t.K; GameObject go;
            if (k.Model) go = Instantiate(k.Model);
            else
            {   // Art's file is not there: a plain shape of the kind's height and width, the same colour
                go = new GameObject(); var body = GameObject.CreatePrimitive(k.HeightM > 8f ? PrimitiveType.Cylinder : PrimitiveType.Cube); body.transform.SetParent(go.transform, false);
                float h = k.HeightM + k.BelowM; body.transform.localScale = k.HeightM > 8f ? new Vector3(k.WidthM * 0.5f, h * 0.5f, k.WidthM * 0.5f) : new Vector3(k.WidthM, h, k.WidthM);
                body.transform.localPosition = new Vector3(0f, k.HeightM - h * 0.5f, 0f);
            }
            k.Stand = !k.Model; go.name = $"beat {t.P.place} {k.Id} {k.Shape}"; go.transform.SetParent(root, false);
            go.transform.SetPositionAndRotation(t.At, Quaternion.Euler(0f, t.Yaw, 0f) * go.transform.rotation);
            var mat = MatOf(k);
            foreach (var r in go.GetComponentsInChildren<Renderer>()) { r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; }
            foreach (var c in go.GetComponentsInChildren<Collider>()) Destroy(c);
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh) { var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; }
            if (k.Glows)
            {
                var lg = new GameObject("night light"); lg.transform.SetParent(go.transform, false); lg.transform.position = t.At + Vector3.up * Mathf.Max(2.5f, k.HeightM * 0.35f);
                t.Lamp = lg.AddComponent<Light>(); t.Lamp.type = LightType.Point; t.Lamp.range = lampRangeM; t.Lamp.intensity = lampIntensity; t.Lamp.color = k.Colour; t.Lamp.shadows = LightShadows.None; t.Lamp.enabled = night;
            }
            t.Go = go; Standing++;
        }
        void Unmake(Thing t) { if (!t.Go) return; Destroy(t.Go); t.Go = null; t.Lamp = null; Standing--; }

        void Update()
        {
            if (!T) { T = FindAnyObjectByType<TerrainOne>(); if (!T) return; }
            if (!T.Ready || T.Gen == null) return;
            if (!SwitchedOn()) { if (Standing > 0 || Things.Count > 0) { Clear(); Things.Clear(); byCell.Clear(); builds = -1; Laid = false; } return; }
            if (!root) { root = new GameObject("things").transform; root.SetParent(transform, false); }
            if (builds != T.Builds || SeedLaid != T.Seed) Lay();
            if (!one) one = FindAnyObjectByType<OneRig>();
            bool n = one && one.Clock != null && one.Clock.Night;
            if (n != night)
            {
                night = n; foreach (var t in Things) if (t.Lamp) t.Lamp.enabled = night;
                foreach (var k in Kinds.Values) if (k.Glows && k.Mat) k.Mat.SetColor("_EmissionColor", k.Colour.linear * (night ? glowNight : glowDay));
            }
            var cam = Camera.main; if (!cam && !All) return;
            if (All) { foreach (var t in Things) Make(t); foreach (var c in byCell.Keys) made.Add(c); return; }
            var p = cam.transform.position; int r = Mathf.CeilToInt(reachM / cellM), cx = Mathf.FloorToInt(p.x / cellM), cz = Mathf.FloorToInt(p.z / cellM);
            drop.Clear(); foreach (var c in made) if (Mathf.Abs(c.x - cx) > r + 1 || Mathf.Abs(c.y - cz) > r + 1) drop.Add(c);
            foreach (var c in drop) { made.Remove(c); foreach (var t in byCell[c]) Unmake(t); }
            int left = Mathf.Max(1, makePerFrame);
            foreach (var kv in byCell)
            {
                if (made.Contains(kv.Key) || Mathf.Abs(kv.Key.x - cx) > r || Mathf.Abs(kv.Key.y - cz) > r) continue;
                foreach (var t in kv.Value) Make(t);
                made.Add(kv.Key); left -= kv.Value.Count; if (left <= 0) break;
            }
        }
    }
}
