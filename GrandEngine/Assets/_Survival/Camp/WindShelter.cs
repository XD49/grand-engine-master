using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Camp
{
    // WIND-1 (director 12-18: "wind steals heat and eats wood if we don't block it"). Real wind does not put an established fire out:
    // it burns it hotter and faster, lays the flames over and carries the heat away downwind. Here, from the existing shelter rays:
    //   HEAT: the fire's felt warmth x exp(-w / heatFallMs), w = the mean of the wind at the fire and at the body (each after its
    //         shelter), w cut on the downwind side by downwindLean x cos (the heat is carried that way). Replaces HARD-1's strip.
    //   FUEL: WoodFireSettings.windEatPerMs (the burn-away only); the wood's own wind reads the walls too (GridWoodSnow.RayShelter),
    //         so a fire behind a wall burns, leans and eats as sheltered.
    //   START: one rock bank upwind of the start fire (a shelter wall for the rays), so night one is survivable before any wall.
    //   SEEN / HEARD: the wind loops and the snow streaks fall with the body's shelter; the HUD names "sheltered" / "in the wind".
    // All numbers are first guesses for the director's tuning.
    [System.Serializable]
    public sealed class WindSettings
    {
        [Tooltip("Off: the fire, the HUD and the sound as before WIND-1")] public bool on = true;
        [Tooltip("HEAT: the felt fire heat x exp(-w / this), w = the mean wind at the fire and at the body after shelter, m/s (probe 12-18: 6.2 = 8 kW at 6 m/s in the open holds feels-like 0 to about 1.5 m across)")] public float heatFallMs = 6.2f;
        [Tooltip("HEAT: on the downwind side w x (1 - this x cos) (the heat is carried there)")] [Range(0f, 1f)] public float downwindLean = 0.35f;
        [Tooltip("HEAT: never under this share")] [Range(0f, 1f)] public float heatKeepMin = 0.05f;
        [Tooltip("FUEL: the wood burnt away x (1 + this x the wind at the piece after shelter, m/s): x2.5 at 6 m/s (guess)")] public float eatPerMs = 0.25f;
        [Tooltip("Heard: the wind loops x (1 - this x the body's shelter)")] [Range(0f, 1f)] public float windQuiet = 0.75f;
        [Tooltip("Seen: the snow streaks x (1 - this x the body's shelter)")] [Range(0f, 1f)] public float streakQuiet = 0.8f;
        [Tooltip("START: one rock bank upwind of the start fire")] public bool startBank = true;
        [Tooltip("START (Lead 12-18): the bank's length along its curve, m")] public float bankLengthM = 6f;
        [Tooltip("START: its height (the shelter wall), m")] public float bankHeightM = 1.2f;
        [Tooltip("START: its thickness, m")] public float bankDepthM = 1.2f;
        [Tooltip("START: a shallow curve, open downwind: the radius it bends on, m (larger = straighter)")] public float bankCurveR = 5f;
        [Tooltip("START: pieces it is made of (grey box)")] [Range(3, 12)] public int bankPieces = 7;
        [Tooltip("START: its middle this far upwind of the fire, m")] public float bankUpwindM = 1.6f;
    }

    public sealed class WindShelter : MonoBehaviour
    {
        public CampSettings settings;
        public static float BodyShelter, Quiet;               // the body's shelter now (0..1); the wind sound's cut
        public static System.Func<Vector3, float> OnHim;      // warmth he carries on his body, deg C as SnowRig.ExtraHeat: the wind at the fire does not take it (its setter clears it)
        public static WindShelter I { get; private set; }
        public float KeepNow { get; private set; } = 1f;     // the last felt-heat share given (the gates)
        public Transform Bank { get; private set; }
        WindSettings S => settings.wind;
        OneRig one; NightScene ns; WoodFireRig rig; CampRig camp;
        System.Func<Vector3, float> inner, mine; Vector3 bankFor = new Vector3(1e9f, 0f, 0f); readonly System.Collections.Generic.List<Collider> bankCols = new System.Collections.Generic.List<Collider>();

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; BodyShelter = Quiet = 0f; LookTest.StreakHush = 0f; GE.Survival.Snow.SnowRig.ShelterWord = false; }

        void Update()
        {
            if (!settings || settings.wind == null) return;
            if (!one) { one = FindAnyObjectByType<OneRig>(); ns = GetComponent<NightScene>(); rig = GetComponent<WoodFireRig>(); camp = GetComponent<CampRig>(); }
            if (!one || !one.Snow || !rig || rig.W == null) return;
            var snow = one.Snow;
            GE.Survival.Snow.SnowRig.ShelterWord = S.on;
            rig.Fire.windEatPerMs = S.on ? S.eatPerMs : 0f;
            if (rig.W.Snow is GridWoodSnow gs) gs.RayShelter = S.on ? (System.Func<Vector3, float>)snow.FireShelterAt : null;
            // the heat: wrap the rig's own hook once (again if someone set it anew)
            if (S.on)
            {
                rig.FireWindStripPerMs = 0f;
                if (snow.ExtraHeat != mine) { inner = snow.ExtraHeat; mine = c => (inner == null ? 0f : inner(c) * Keep(c)) + (OnHim == null ? 0f : OnHim(c)); snow.ExtraHeat = mine; }
            }
            else if (mine != null && snow.ExtraHeat == mine) { snow.ExtraHeat = inner; mine = null; }
            BodyShelter = S.on ? Mathf.Clamp01(snow.Now.Shelter) : 0f;
            Quiet = S.windQuiet * BodyShelter; LookTest.StreakHush = S.streakQuiet * BodyShelter;
            if (S.on && S.startBank && ns && camp && camp.Planted > 0 && (ns.Camp - bankFor).sqrMagnitude > 9f) PlaceBank(ns.Camp);
        }

        public float RawHeat(Vector3 chest) => inner == null ? 0f : inner(chest); // the gates: the heat before the wind
        // the felt fire heat's share at the chest: the wind at the fire (its rays) and at the body (its rays), downwind leaning
        float Keep(Vector3 chest)
        {
            var snow = one.Snow; if (snow.Weather == null) return KeepNow = 1f;
            if (snow.Weather.WindMs < 0.05f) return KeepNow = 1f;
            Fire.WoodGroup g = null; float best = 0f;
            foreach (var q in rig.W.Groups) { if (q.Held || q.Kw <= 0f) continue; float d2 = (q.At - chest).sqrMagnitude, sc = q.Kw / Mathf.Max(0.25f, d2); if (sc > best) { best = sc; g = q; } }
            if (g == null) return KeepNow = 1f;
            float cut = snow.Settings.felt.shelterCut;
            float wFire = Mathf.Max(0f, snow.WindMsAt(g.At)) * (1f - cut * Mathf.Clamp01(GE.Survival.FireScene.FireRocks.WithRing(snow.FireShelterAt(g.At), new Vector2(g.At.x, g.At.z)))); // FIRE-ROCKS-2: the ring's shield
            float wBody = Mathf.Max(0f, snow.WindMsAt(chest)) * (1f - cut * Mathf.Clamp01(snow.ShelterAt(chest - Vector3.up * 1.2f, 1f)));
            var to = new Vector2(chest.x - g.At.x, chest.z - g.At.z); float cos = to.sqrMagnitude > 1e-4f ? Vector2.Dot(to.normalized, snow.WindToward) : 0f;
            float w = 0.5f * (wFire + wBody) * (1f - S.downwindLean * Mathf.Max(0f, cos));
            return KeepNow = Mathf.Max(S.heatKeepMin, Mathf.Exp(-w / Mathf.Max(0.1f, S.heatFallMs)));
        }

        // one low rock bank upwind of the start fire, a shallow curve open downwind (Lead 12-18: ~6 m, 1.2 m high): grey pieces, half
        // sunk, each a solid wall for the shelter rays
        void PlaceBank(Vector3 fire)
        {
            bankFor = fire; var snow = one.Snow; var gd = one.Valley != null ? one.Valley.Ground : null;
            foreach (var c in bankCols) if (c) { snow.ExtraWalls.Remove(c); snow.ExtraShare.Remove(c); }
            bankCols.Clear(); if (Bank) Destroy(Bank.gameObject);
            var up = new Vector3(-snow.WindToward.x, 0f, -snow.WindToward.y).normalized; var across = Vector3.Cross(Vector3.up, up);
            float R = Mathf.Max(S.bankLengthM * 0.35f, S.bankCurveR), span = S.bankLengthM / R, h = S.bankHeightM; int n = Mathf.Max(3, S.bankPieces);
            var mid = fire + up * S.bankUpwindM; var centre = mid - up * R; // the curve's centre lies downwind: the ends bend toward the fire
            var root = new GameObject("start rock bank (WIND-1)").transform; root.position = mid; Bank = root;
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "rock bank" };
            m.SetColor("_BaseColor", new Color(0.42f, 0.42f, 0.43f)); m.SetFloat("_Smoothness", 0.1f);
            float seg = S.bankLengthM / n;
            for (int k = 0; k < n; k++)
            {
                float a = (k + 0.5f) / n * span - span * 0.5f;
                var dir = up * Mathf.Cos(a) + across * Mathf.Sin(a); var at = centre + dir * R;
                float y = gd != null ? gd.SurfaceHeight(at.x, at.z) : fire.y;
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere); go.name = "bank piece " + k; Destroy(go.GetComponent<Collider>());
                go.transform.SetParent(root, true);
                go.transform.position = new Vector3(at.x, y + h * 0.15f, at.z); go.transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
                go.transform.localScale = new Vector3(seg * 1.45f, h * 1.7f, S.bankDepthM);
                go.GetComponent<MeshRenderer>().sharedMaterial = m;
                var col = new GameObject("bank wall " + k).AddComponent<BoxCollider>(); col.transform.SetParent(root, false);
                col.transform.position = new Vector3(at.x, y + h * 0.5f - 0.15f, at.z); col.transform.rotation = go.transform.rotation;
                col.size = new Vector3(seg * 1.1f, h + 0.3f, S.bankDepthM * 0.7f);
                bankCols.Add(col); snow.ExtraWalls.Add(col); snow.ExtraShare[col] = 1f;
            }
        }
    }
}
