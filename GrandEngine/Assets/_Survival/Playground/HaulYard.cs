using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Playground
{
    // HAUL-WEIGHT-1: the playground runs the weight rule ON and has what it takes to try it, all near the camp:
    // a sledge by the log pile, a thin and a thick tree, a rock and an ore boulder. The numbers come from the same sheet as the game's.
    public sealed class HaulYard : MonoBehaviour
    {
        /// <summary>The gates written before the weight rule play the yard without it (GE_HAUL=off)</summary>
        public const string OffKey = "GE_HAUL";
        const float ParkM = 32f;
        PlaygroundWorld world;
        [Tooltip("SMALL-DROPS-LOOK-1, in play: 0 the thin look, 1 fat, 2 fatter")] [Range(0, 2)] public int fat = 1;
        int fatSet = -1;
        [Tooltip("HAUL-WEIGHT-1, in play: the look back at the load, middle mouse button held")] public bool lookBack;
        bool lookSet;
        LoopHaul haul;
        WoodAxe axe;
        float waited;
        int build;
        public bool Laid { get; private set; }
        public WoodAxe.Standing ThinTree { get; private set; }
        public WoodAxe.Standing ThickTree { get; private set; }
        public HaulSource Rock { get; private set; }
        public HaulSource Ore { get; private set; }

        void Start()
        {
            world = GetComponent<PlaygroundWorld>();
            haul = GetComponent<LoopHaul>();
            if (System.Environment.GetEnvironmentVariable(OffKey) == "off") enabled = false;
        }
        void Update()
        {
            if (!world || !world.Started || !haul) return;
            if (!axe) axe = world.Rig.GetComponent<WoodAxe>();
            if (!axe || axe.Builds == 0) return;
            // the stand is built anew at a start and at a restart, and the haul rule then clears its sledge and its big trees:
            // the yard is laid again after that
            if (axe.Builds != build)
            {
                build = axe.Builds;
                waited = 0f;
                Laid = false;
                var pack = FindAnyObjectByType<PlaygroundPack>();
                if (pack) pack.Quiet = false;
                var c = world.Rig.CampAt;
                ThinTree = axe.PlantAt(On(c + new Vector3(9f, 0f, 7f)), 14f, 6f, 7f, "yard tree, thin");
                ThickTree = axe.PlantAt(On(c + new Vector3(14f, 0f, 7f)), 32f, 12f, 12f, "yard tree, thick");
            }
            // the slider speaks only when it is moved, so a gate can set the rule itself
            if (Laid && fat != fatSet)
            {
                fatSet = fat;
                HaulRules.Live.dropStep = fat;
            }
            if (Laid && lookBack != lookSet)
            {
                lookSet = lookBack;
                HaulRules.Live.lookBack = lookBack;
            }
            if (Laid) return;
            waited += Time.deltaTime;
            if (waited < 5f && !haul.Big.Exists(t => t.Build == build)) return;
            Lay();
        }
        void Lay()
        {
            Laid = true;
            // the pack sits on the host, not on this object
            var pack = FindAnyObjectByType<PlaygroundPack>();
            if (pack) pack.Quiet = true;
            var path = System.IO.Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv");
            var rules = HaulRules.Live;
            int n = System.IO.File.Exists(path) ? rules.Read(System.IO.File.ReadAllText(path)) : 0;
            if (n != HaulRules.Rows.Length) Debug.LogWarning($"HAUL yard: {n} of {HaulRules.Rows.Length} haul rows in the sheet; the rest are the code's own");
            rules.byWeight = true;
            if (rules.parkM <= 0f) rules.parkM = ParkM;
            if (rules.dropStep >= 1f) fat = Mathf.RoundToInt(rules.dropStep);
            fatSet = -1;
            lookBack |= rules.lookBack;
            lookSet = !lookBack;
            var c = world.Rig.CampAt;
            haul.MakeSledge(On(c + new Vector3(7.5f, 0f, 1f)), 0f);
            haul.Big.Add(ThickTree);
            if (Rock) Destroy(Rock.gameObject);
            if (Ore) Destroy(Ore.gameObject);
            Rock = HaulSource.Make("rock", On(c + new Vector3(12f, 0f, -3f)), new Vector3(1.8f, 1.3f, 1.6f), 8, new Color(0.33f, 0.34f, 0.36f));
            // the river's rock: a piece of it fills both arms and never goes in the pack
            Rock.PieceCm = 24.5f;
            Rock.PieceLenM = 0.3f;
            Scatter(c + new Vector3(28f, 0f, 3f));
            Ore = HaulSource.Make("ore", On(c + new Vector3(16f, 0f, -3f)), new Vector3(1.6f, 1.2f, 1.5f), 6, new Color(0.40f, 0.22f, 0.13f));
            Debug.Log($"HAUL yard laid at the camp {c}, stand {build}: sledge, two trees, rock, ore; {n} rows read");
        }
        /// <summary>The middle of the patch where sticks, kindling and hand rocks lie about as they do in the forest</summary>
        public Vector3 Patch { get; private set; }
        void Scatter(Vector3 mid)
        {
            Patch = On(mid);
            var rig = world.Rig.GetComponent<WoodFireRig>();
            var dice = new System.Random(29);
            // after a restart the stones of the last time may still lie there
            bool stones = HaulStock.CountNear("cobble", Patch, 9f) == 0;
            float R(float a, float b) => Mathf.Lerp(a, b, (float)dice.NextDouble());
            for (int i = 0; i < 44; i++)
            {
                var at = On(mid + new Vector3(R(-7f, 7f), 0f, R(-5f, 5f)));
                if (i % 4 == 3)
                {
                    if (stones) HaulStock.PutItem("cobble", 1, at);
                    continue;
                }
                bool twig = i % 4 == 1;
                float len = (twig ? 0.5f : 0.7f) * R(0.8f, 1.2f);
                var dir = Quaternion.Euler(0f, R(0f, 360f), 0f) * Vector3.forward;
                var p = rig.W.Make(twig ? "twig" : "stick", 0.12f, at - dir * len * 0.5f, at + dir * len * 0.5f);
                rig.W.Pieces.Add(p);
                rig.PlaceAt(p, at, dir);
            }
        }
        Vector3 On(Vector3 p)
        {
            p.y = world.One.Valley.Ground.SurfaceHeight(p.x, p.z);
            return p;
        }
    }
}
