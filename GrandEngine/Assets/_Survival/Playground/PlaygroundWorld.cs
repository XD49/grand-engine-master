using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Playground
{
    // ONE-1 sha 3: the playground's rules for the world's rigs that stand in it (as BuildPlayRules gives the build pad):
    // the day held at noon, the cold held, an axe and five matches given, and piles of logs, sticks and kindling by the camp that
    // fill up again. It adds no rule of the game. Its place is the wood fire rig's object.
    [DefaultExecutionOrder(-300)]
    public sealed class PlaygroundWorld : MonoBehaviour, GE.Survival.Loop.BuildPlay.IPlayPiles
    {
        LoopSettings GE.Survival.Loop.BuildPlay.IPlayPiles.Asset => settings; float GE.Survival.Loop.BuildPlay.IPlayPiles.PileEveryS => pileEveryS;
        public LoopSettings settings;
        public float pileEveryS = 3f;
        public int logsKept = 3, sticksKept = 12, kindlingKept = 12;
        public float logLenM = 2f, logCm = 18f;
        /// <summary>False: the day runs and the cold bites, as in the world (a gate's switch)</summary>
        public bool Held = true;
        public LoopSettings Copy { get; private set; }
        public int Relaid { get; private set; }
        public Vector3 LogPile { get; private set; }
        public Vector3 StickPile { get; private set; }
        public Vector3 KindlingPile { get; private set; }
        public bool Started { get; private set; }
        public WoodFireRig Rig { get; private set; }
        public LoopInventory Inv { get; private set; }
        public OneRig One { get; private set; }
        ColdBody cold; PlaygroundHost host; float pileT; NightScene night; bool stood; int waited; LoopCraft craft; LoopHaul haul;
        /// <summary>His hands hold something of the world's (wood, the axe, a dragged log, the sledge's rope): the rifle is on his back meanwhile</summary>
        public bool HandsBusy { get; private set; }
        public float HandsBusyS { get; private set; }
        Collider keepOut;
        public int Refusals { get; private set; }
        bool said;
        /// <summary>The camp's ground: the yard's bare floor behind the lane Play begins on (clear of the lanes' snow, the jump blocks and the climb shapes). The night scene lays the camp 2 m upwind of where he stands at its start</summary>
        public Vector3 CampStand { get { int k = host.Course.Lanes.FindIndex(l => l.Name == PlaygroundHost.FirstLane); float x = k >= 0 ? host.Course.Lanes[k].X : 20f; return new Vector3(x, 0f, -PlaygroundCourse.RunUpM - 8f - campBackM); } }
        [Tooltip("The camp lies this far into the yard, behind the run-up of the lane Play begins on, m")] public float campBackM = 9f;

        void Awake()
        {
            if (!settings) { Debug.LogError("PlaygroundWorld: no LoopSettings"); enabled = false; return; }
            Copy = Instantiate(settings); Copy.name = settings.name + " (Play copy)";
            var lr = GetComponent<LoopRig>(); if (lr) { lr.settings = Copy; lr.buildPlayRules = true; }
            var li = GetComponent<LoopInventory>(); if (li) li.settings = Copy;
            var lc = GetComponent<LoopCraft>(); if (lc) lc.settings = Copy;
            var lh = GetComponent<LoopHaul>(); if (lh) lh.settings = Copy;
            gameObject.AddComponent<HaulYard>(); // HAUL-WEIGHT-1
            gameObject.AddComponent<CraftYard>(); // CRAFT-WEIGHT-1 (in batch only with GE_CRAFT=on)
        }

        bool Ready()
        {
            if (!Rig) { Rig = GetComponent<WoodFireRig>(); Inv = GetComponent<LoopInventory>(); cold = GetComponent<ColdBody>(); One = FindAnyObjectByType<OneRig>(); host = FindAnyObjectByType<PlaygroundHost>(); }
            return Rig && Rig.Ready && Inv && Inv.Inv != null && One != null && One.Valley != null && One.Valley.Player && host && host.Ready;
        }
        void Begin()
        {
            Started = true;
            var c = Rig.CampAt; var right = Vector3.right; var fwd = Vector3.forward;
            LogPile = Flat(c + right * 5f + fwd * 1f); StickPile = Flat(c + right * 5f - fwd * 2.5f); KindlingPile = Flat(c + right * 3f - fwd * 4.5f);
            if (Inv.Inv.CountOf("axe") == 0) Inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", Copy.axeDurability));
            Inv.GiveMatches(Mathf.Max(0, 5 - Inv.Inv.CountOf(LoopInventory.Match)));
            for (int i = 0; i < 8; i++) Relay();
            Debug.Log($"PLAYWORLD start: camp {c}, piles: logs {LogPile}, sticks {StickPile}, kindling {KindlingPile}; axe and matches given; day held at noon, cold held");
        }
        Vector3 Flat(Vector3 p) => new Vector3(p.x, host.Ground.SurfaceHeight(p.x, p.z), p.z);

        bool packOpen;
        // His pack is open: the walk, look and climb keys rest, as they did with the playground's own pack; Esc, Tab or ` closes it once.
        // The keys follow the pack's state every frame, so whatever closes it (the Bench button too) gives them back.
        void PackKeys()
        {
            if (!Inv || !host || !host.Input || !host.Player) return;
            if (!Inv.PackShown)
            {
                if (!packOpen) return;
                packOpen = false;
                host.Input.enabled = true;
                if (Application.isBatchMode) return;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                return;
            }
            if (!packOpen)
            {
                packOpen = true;
                // the test panel and the pack do not stand on the screen together
                host.ShowReadout = false;
                host.Player.Move = Vector2.zero;
                host.Player.Sprint = false;
            }
            if (host.Input.enabled) host.Input.enabled = false;
            var kb = Keyboard.current;
            if (kb == null) return;
            bool panel = kb.backquoteKey.wasPressedThisFrame;
            if (!panel && !kb.escapeKey.wasPressedThisFrame) return;
            // his keys come back a frame later: the walker's input would read the same Esc and free the mouse
            Inv.PackShown = false;
            if (panel) host.ShowReadout = true;
        }

        void Update()
        {
            PackKeys();
            if (host || (host = FindAnyObjectByType<PlaygroundHost>())) host.WorldKeys = true;
            if (!keepOut && host && host.Rig && Time.frameCount % 15 == 0) foreach (var c in FindObjectsByType<CapsuleCollider>(FindObjectsSortMode.None)) if (c.name == "body keep-out") { keepOut = c; host.Rig.NotTheWorld(c); } // the hold's capsule round him is not a wall to climb
            if (!Started && host && host.Ready)
            {   // he stands on the camp's ground until the night scene has laid the camp there; then he is back at the lane foot, facing the slope
                if (!night) night = GetComponent<NightScene>();
                bool laid = Ready() && (!night || (stood && (night.StartAt - CampStand).sqrMagnitude < 4f)); if (!laid && Ready() && ++waited > 600) { laid = true; Debug.LogWarning("PLAYWORLD: the night scene did not lay the camp on the camp's ground; the piles go by the camp as it is"); }
                if (!laid) { host.Player.Place(CampStand, 0f); stood = true; return; }
                Begin(); host.GoToLane(host.LaneAt, -3f); return;
            }
            if (!Ready()) return;
            if (Held)
            {
                if (One.Clock != null) { One.Clock.Paused = true; float noon = DayClock.DayS(One.Clock.S) * 0.5f; if (Mathf.Abs(One.Clock.T - noon) > 1f) One.Clock.Set(noon); }
                if (cold) cold.Hold = true;
            }
            if (!craft) { craft = GetComponent<LoopCraft>(); haul = GetComponent<LoopHaul>(); }
            HandsBusy = Rig.Live != null || Rig.Dragged != null || Rig.Hands.Count > 0 || (craft && craft.AxeInHand) || (haul && haul.Roped);
            if (HandsBusy) { HandsBusyS += Time.deltaTime; if (host.Mix) host.Mix.StowKeepUntil = Mathf.Max(host.Mix.StowKeepUntil, Time.time + 0.15f); }
            // the Lead's rule (12-24): with wood in his arms, a log dragged or the sledge's rope in his hand no climb begins; one short line says so (the axe or nothing in the hand: he climbs)
            bool rope = haul && haul.Roped; bool wood = Rig.Dragged != null; foreach (var p in Rig.Hands) if (!Inv.OneHand(p, out _)) wood = true; // a stick or kindling in one hand goes with him (it is the bar's)
            if (!said) { said = true; host.Rig.Refused += line => { Refusals++; Rig.Say(line, 3f); }; }
            host.Rig.HandsFull = rope ? "let go of the rope to climb" : wood ? Rig.Hands.Count > 0 && Rig.Hands[Rig.Hands.Count - 1].Stone ? "put it down to climb" : "put the wood down to climb" : null;
            pileT += Time.deltaTime; if (pileT >= pileEveryS) { pileT = 0f; Relay(); }
        }

        // one piece back on each pile that is short (pieces that lie there, not held, not carried, not burning)
        LoopHaul haulOf;
        void Relay()
        {
            int Near(Vector3 at, string kind) { int n = 0; foreach (var p in Rig.W.Pieces) if (p.Kind == kind && !p.Held && !p.Carried && !p.AnyHot && (p.Mid - at).sqrMagnitude < 2.2f * 2.2f) n++; if (haulOf || TryGetComponent(out haulOf)) n += haulOf.ParkedNear(at, kind, 2.2f); return n; }
            bool Hot(Vector3 at) { foreach (var p in Rig.W.Pieces) if (p.AnyHot && (p.Mid - at).sqrMagnitude < 3f * 3f) return true; return false; } // no new wood onto a pile that burns
            float twigCm = 1f, twigLen = 0.5f; foreach (var kd in WoodFire.Kinds) if (kd.kind == "twig") { twigCm = kd.cm; twigLen = kd.len; }
            if (!Hot(LogPile) && Near(LogPile, "trunk") < logsKept) Lay("trunk", logCm, logLenM, LogPile, 0.5f);
            if (!Hot(StickPile) && Near(StickPile, "stick") < sticksKept) Lay("stick", Copy.stickCm, Copy.stickLenM, StickPile, 0.3f);
            if (!Hot(KindlingPile) && Near(KindlingPile, "twig") < kindlingKept) Lay("twig", twigCm, twigLen, KindlingPile, 0.25f);
        }
        void Lay(string kind, float cm, float len, Vector3 at, float spread)
        {
            var dir = Quaternion.Euler(0f, Random.Range(-12f, 12f), 0f) * Vector3.right;
            var p0 = at + new Vector3(Random.Range(-spread, spread), 0.15f, Random.Range(-spread, spread));
            var p = Rig.W.MakeOf(kind, cm, len, 0f, p0 - dir * (len * 0.5f), p0 + dir * (len * 0.5f));
            Rig.W.Pieces.Add(p); Rig.PlaceAt(p, p0, dir); Relaid++;
        }
    }
}
