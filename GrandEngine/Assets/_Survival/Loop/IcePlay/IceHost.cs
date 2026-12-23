using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.IcePlay
{
    // ENV-1 (Lead 12-23, SYS-ENV-1 7a): the one world with the world taken out: a flat 120 x 80 m pad with one pond, its river mouth
    // and one river. ONLY the ground; the player, pack, axe, gun, wood, fire and swarm are the game's own rigs on top.
    //   pond 40 x 30 m, 0.9 m deep: thin ice at the edge, 30 cm in the middle. Its mouth (south-east) is open water, 0.9 m deep;
    //   from there the ice thickens over 13 m (25 m would leave no 30 cm ice in a 40 m pond). A channel runs from the mouth to the river.
    //   river 12 m wide, 0.6 m deep, along the south: the west half under 15 cm of ice, the east half open.
    //   the camp fire: 40 m north-east of the mouth.
    public sealed class IceHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings; public IceSettings ice;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s, IceSettings i) { settings = s; ice = i; }
#endif
        public const float Cell = 0.5f, SnowM = 0.12f, Level = -0.1f, PondDeep = 0.9f, RiverDeep = 0.6f, MouthOpenM = 4f, MouthRampM = 13f;
        public static readonly Vector2 PondC = new Vector2(-14f, 16f), PondR = new Vector2(20f, 15f), Mouth = new Vector2(1f, 7f), Camp = new Vector2(29f, 35f);
        public const float RiverZ = -26f, RiverHalf = 6f, ChannelHalf = 3f, RiverIceTo = -8f; // the river's ice ends here (x), thinning over 4 m
        static readonly Rect Grid = new Rect(-70f, -52f, 140f, 104f);
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        public IceSettings S { get; private set; } // the Play copy
        event System.Action IGroundHost.WindowMoved { add { } remove { } }
        LookSettings IGroundHost.Look => settings ? settings.look : null;
        Material IGroundHost.GroundMaterial => settings ? settings.groundMaterial : null;

        // metres in from the shore (under 0 = on land)
        public static float PondIn(float x, float z)
        {
            var p = new Vector2(x - PondC.x, z - PondC.y); float r = Mathf.Sqrt(p.x * p.x / (PondR.x * PondR.x) + p.y * p.y / (PondR.y * PondR.y));
            return r < 0.02f ? PondR.y : p.magnitude * (1f / r - 1f);
        }
        static float RiverIn(float z) => RiverHalf - Mathf.Abs(z - RiverZ);
        static float ChannelIn(float x, float z) => z < Mouth.y && z > RiverZ ? ChannelHalf - Mathf.Abs(x - Mouth.x) : -1f;
        // the bed (or the land at 0)
        public static float Firm(float x, float z)
        {
            float a = Mathf.Clamp01(PondIn(x, z) / 2f) * (PondDeep - Level), b = Mathf.Clamp01(RiverIn(z) / 1.5f) * (RiverDeep - Level), c = Mathf.Clamp01(ChannelIn(x, z) / 1.5f) * (RiverDeep - Level);
            float m = 1f - Mathf.Clamp01((Vector2.Distance(new Vector2(x, z), Mouth) - MouthOpenM + 1f) / 2f); // the mouth itself: 0.9 m
            return -Mathf.Max(a, Mathf.Max(b, Mathf.Max(c, m * (PondDeep - Level))));
        }
        public static bool Wet(float x, float z) => Firm(x, z) < Level;
        // the ice here by the settings, cm
        public static float IceCm(IceSettings s, float x, float z)
        {
            if (!Wet(x, z)) return 0f;
            float pin = PondIn(x, z), dm = Vector2.Distance(new Vector2(x, z), Mouth);
            if (dm < MouthOpenM) return 0f;
            if (pin > 0f)
            {
                float t = Mathf.Lerp(s.edgeCm, s.middleCm, Mathf.Clamp01((pin - s.edgeBandM) / Mathf.Max(0.1f, s.edgeRampM)));
                return Mathf.Min(t, Mathf.Lerp(5f, s.middleCm, (dm - MouthOpenM) / MouthRampM));
            }
            if (RiverIn(z) > 0f) return x > RiverIceTo ? 0f : Mathf.Lerp(5f, s.riverCm, (RiverIceTo - x) / 4f);
            return 0f; // the channel runs: open
        }

        void Awake()
        {
            if (!settings || !ice) { Debug.LogError("IceHost: no settings"); enabled = false; return; }
            S = Instantiate(ice); S.name = "ice (Play copy)";
            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = settings.camera; camGo.AddComponent<AudioListener>();
            var look = new GameObject("Look").AddComponent<SurvivalLook>(); look.transform.SetParent(transform, false);
            look.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(settings.look)); look.Cam = cam; look.Sun = SurvivalLook.MakeSun(look.transform); look.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false); body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(settings.walker)); Player.ApplyBody(); // a Play copy: the panel moves its wet number
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, settings.walker.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(settings.walker.radius * 2f, settings.walker.height * 0.5f, settings.walker.radius * 2f);
            if (settings.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = settings.bodyMaterial;
            Camera.Target = Player;
            var input = gameObject.AddComponent<WalkerInput>(); input.Walker = Player; input.Cam = Camera;

            var d = new GroundData(Grid.min, Mathf.RoundToInt(Grid.width / Cell) + 1, Mathf.RoundToInt(Grid.height / Cell) + 1, Cell);
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++) Lay(d, i, j);
            Ground = d;
            var root = new GameObject("World").transform; root.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(root, false);
            Chunks.Build(Ground, settings.generation.chunkSize, settings.look, settings.groundMaterial);
            Player.Ground = Ground;
            // the night scene lays the camp 2 m ahead of him, upwind: he starts so that it lands on the camp's place
            StartPoint = new Vector3(Camp.x, Ground.SurfaceHeight(Camp.x, Camp.y - 2f), Camp.y - 2f);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);
            Ready = true;
            Debug.Log($"ICE pad {Grid.width:0} x {Grid.height:0} m, {d.Nx} x {d.Nz} points; pond {S.edgeCm:0}-{S.middleCm:0} cm, river {S.riverCm:0} cm");
        }
        void Lay(GroundData d, int i, int j)
        {
            float x = d.Origin.x + i * Cell, z = d.Origin.y + j * Cell, cm = IceCm(S, x, z); bool wet = Wet(x, z);
            d.SetGenerated(i, j, Firm(x, z), wet ? 0f : SnowM, cm >= 5f ? GroundKind.Ice : GroundKind.FrozenSoil, cm >= 5f ? cm * 0.01f + 0.0001f : cm * 0.01f); // a hair over: 5 cm must count as ice to walk on
            if (!wet) d.SetGeneratedPacked(i, j, SnowM); else d.SetWater(i, j, Level);
        }
        // new ice all over, by the settings now (every hole closed)
        public void Refreeze()
        {
            var d = Ground;
            for (int j = 0; j < d.Nz; j++) for (int i = 0; i < d.Nx; i++)
                {
                    float x = d.Origin.x + i * Cell, z = d.Origin.y + j * Cell; if (!Wet(x, z)) continue;
                    var e = d.EditAt(i, j); if (e.Ice != 0f) d.ChangeIce(i, j, -e.Ice); Lay(d, i, j);
                }
            d.MarkSnowChanged(0, 0, d.Nx - 1, d.Nz - 1);
        }
    }
}
