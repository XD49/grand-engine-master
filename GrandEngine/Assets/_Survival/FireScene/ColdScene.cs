using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // COLD-1 test scene Survival_Cold1 (Lead 12-12): Fire2 at night, a lit fire at camp, the wood 40 m away, one upright wall (the
    // snow rig's placeholder test wall) just upwind of the fire as a wind wall. Sets itself up once the fire scene is ready: the
    // player is placed so the camp lands 1.6 m downwind of the wall, the camp is laid again (WoodFireRig.Setup), the store's heaps
    // are carried 40 m off to the side, branches and logs go on the tinder and it is lit, the clock goes to early night.
    // The look switch (Ctrl+L, Ctrl+J flashlight, Ctrl+B bounce) is added here as in Fire2.
    public sealed class ColdScene : MonoBehaviour
    {
        [Tooltip("The wood store this far from the camp, m")] public float storeM = 40f;
        [Tooltip("The camp this far downwind of the wall, m")] public float campBehindWallM = 1.6f;
        [Tooltip("Minutes into the night at the start")] public float nightMin = 1f;
        public bool Done { get; private set; }
        public Vector3 WindToward3 { get; private set; }
        public Vector3 StoreAt { get; private set; }

        OneRig one; WoodFireRig rig;

        void Start()
        {
            one = FindAnyObjectByType<OneRig>(); rig = GetComponent<WoodFireRig>();
            if (!FindAnyObjectByType<LookTest>()) new GameObject("Look test (Ctrl+L)").AddComponent<LookTest>();
            if (!GetComponent<FireLampShadows>()) gameObject.AddComponent<FireLampShadows>(); // fix 4: fire light blocked by the wall, body, trunks
        }

        void Update()
        {
            if (Done || !one || !one.Ready || !rig || !rig.Ready || rig.W == null) return;
            var snow = one.Snow;
            // the snow rig's own test wall (OneRig turns OwnWall off): placed through its private PlaceWall, a test-scene shortcut until a
            // real wind wall (a board, a lean-to) is a thing the player builds
            if (!snow.WallCollider) typeof(SnowRig).GetMethod("PlaceWall", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(snow, null);
            if (!snow.WallCollider) { Done = true; Debug.LogError("COLD-1: the wind wall could not be placed"); return; }
            Done = true;
            var g = one.Valley.Ground; var t2 = snow.WindToward; var t = new Vector3(t2.x, 0f, t2.y).normalized; WindToward3 = t;
            var wallC = snow.WallCollider.transform.position; wallC.y = 0f;
            var camp = wallC + t * campBehindWallM;
            var stand = camp + t * rig.layAhead; stand.y = g.SurfaceHeight(stand.x, stand.z);
            one.Move.Place(stand, Mathf.Atan2(-t.x, -t.z) * Mathf.Rad2Deg); one.Valley.Camera.Yaw = Mathf.Atan2(-t.x, -t.z) * Mathf.Rad2Deg;
            rig.Setup();

            // the store's heaps (not the trunk, not the tinder) 40 m off to the side
            var side = Vector3.Cross(Vector3.up, t); var to = rig.StoreAt + side * storeM;
            if (!g.Contains(to.x, to.z)) { side = -side; to = rig.StoreAt + side * storeM; }
            var move = to - rig.StoreAt; move.y = 0f;
            foreach (var p in rig.W.Pieces.ToArray())
            {
                if (p.Kind == "trunk" || Flat(p.Mid - rig.StoreAt).magnitude > 2.6f || Flat(p.Mid - rig.CampAt).magnitude < 0.6f) continue;
                var at = p.Mid + move; at.y = g.SurfaceHeight(at.x, at.z); rig.PlaceAt(p, at, (p.B - p.A).normalized);
            }
            StoreAt = rig.StoreAt + move;

            // a fire: two branches and two logs over the tinder, a twig lit
            float wet = rig.startWet * 0.5f; var c = rig.CampAt;
            void Put(string kind, float yaw, float up)
            {
                float len = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == kind) len = kd.len;
                var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (len * 0.5f); var pc = rig.W.Make(kind, wet, c - d, c + d); rig.W.Pieces.Add(pc); rig.PlaceAt(pc, c + Vector3.up * up, d.normalized);
            }
            Put("branch", 20f, 0.05f); Put("branch", 110f, 0.08f); Put("log", 60f, 0.12f); Put("log", 150f, 0.16f);
            foreach (var p in rig.W.Pieces) if (p.Kind == "twig" && Flat(p.Mid - c).magnitude < 0.3f) { rig.W.Light(p, p.Mid, true); }

            var ds = one.DaySettings.clock; one.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + nightMin * 60f);
            snow.SetWeatherNow(WeatherKind.Calm);
            rig.Say("night: the fire is lit, the wood is 40 m off; keep warm");
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
    }
}
