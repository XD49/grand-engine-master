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
        [Tooltip("START: the bank's length, height and depth, m")] public Vector3 bankSizeM = new Vector3(4.5f, 1.4f, 1.6f);
        [Tooltip("START: its middle this far upwind of the fire, m")] public float bankUpwindM = 2.4f;
    }

    public sealed class WindShelter : MonoBehaviour
    {
        public CampSettings settings;
        public static float BodyShelter, Quiet;               // the body's shelter now (0..1); the wind sound's cut
        public static WindShelter I { get; private set; }
        public float KeepNow { get; private set; } = 1f;     // the last felt-heat share given (the gates)
        public Transform Bank { get; private set; }
        WindSettings S => settings.wind;
        OneRig one; NightScene ns; WoodFireRig rig; CampRig camp;
        System.Func<Vector3, float> inner, mine; Vector3 bankFor = new Vector3(1e9f, 0f, 0f); Collider bankCol;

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
                if (snow.ExtraHeat != mine) { inner = snow.ExtraHeat; mine = c => inner == null ? 0f : inner(c) * Keep(c); snow.ExtraHeat = mine; }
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
            float open = Mathf.Max(0f, snow.Weather.WindMs); if (open < 0.05f) return KeepNow = 1f;
            Fire.WoodGroup g = null; float best = 0f;
            foreach (var q in rig.W.Groups) { if (q.Held || q.Kw <= 0f) continue; float d2 = (q.At - chest).sqrMagnitude, sc = q.Kw / Mathf.Max(0.25f, d2); if (sc > best) { best = sc; g = q; } }
            if (g == null) return KeepNow = 1f;
            float cut = snow.Settings.felt.shelterCut;
            float wFire = open * (1f - cut * Mathf.Clamp01(snow.FireShelterAt(g.At)));
            float wBody = open * (1f - cut * Mathf.Clamp01(snow.ShelterAt(chest - Vector3.up * 1.2f, 1f)));
            var to = new Vector2(chest.x - g.At.x, chest.z - g.At.z); float cos = to.sqrMagnitude > 1e-4f ? Vector2.Dot(to.normalized, snow.WindToward) : 0f;
            float w = 0.5f * (wFire + wBody) * (1f - S.downwindLean * Mathf.Max(0f, cos));
            return KeepNow = Mathf.Max(S.heatKeepMin, Mathf.Exp(-w / Mathf.Max(0.1f, S.heatFallMs)));
        }

        // one low rock bank upwind of the start fire: grey, half sunk, a solid wall for the shelter rays
        void PlaceBank(Vector3 fire)
        {
            bankFor = fire; var snow = one.Snow; var gd = one.Valley != null ? one.Valley.Ground : null;
            if (Bank) { if (bankCol) { snow.ExtraWalls.Remove(bankCol); snow.ExtraShare.Remove(bankCol); } Destroy(Bank.gameObject); }
            var up = new Vector3(-snow.WindToward.x, 0f, -snow.WindToward.y).normalized; var at = fire + up * S.bankUpwindM;
            float y = gd != null ? gd.SurfaceHeight(at.x, at.z) : fire.y; var sz = S.bankSizeM;
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere); go.name = "start rock bank (WIND-1)"; Destroy(go.GetComponent<Collider>());
            go.transform.position = new Vector3(at.x, y + sz.y * 0.3f, at.z); go.transform.rotation = Quaternion.LookRotation(up, Vector3.up);
            go.transform.localScale = new Vector3(sz.x, sz.y * 1.4f, sz.z);
            var mr = go.GetComponent<MeshRenderer>(); var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "rock bank" };
            m.SetColor("_BaseColor", new Color(0.42f, 0.42f, 0.43f)); m.SetFloat("_Smoothness", 0.1f); mr.sharedMaterial = m;
            var col = new GameObject("bank wall").AddComponent<BoxCollider>(); col.transform.SetParent(go.transform, false);
            col.transform.localScale = new Vector3(1f / sz.x, 1f / (sz.y * 1.4f), 1f / sz.z);
            col.size = new Vector3(sz.x * 0.9f, sz.y, sz.z * 0.7f); col.center = new Vector3(0f, sz.y * 0.5f - sz.y * 0.3f + 0.0f, 0f);
            col.transform.localPosition = Vector3.zero; col.transform.localRotation = Quaternion.identity;
            Bank = go.transform; bankCol = col; snow.ExtraWalls.Add(col); snow.ExtraShare[col] = 1f;
        }
    }
}
