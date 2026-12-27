using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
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
        Collider keepOut; LoopGun gun;
        /// <summary>ONE-PLAYGROUND-1 piece 3: the world's rifle is in his hands (the hands rule put it away for the bar or for wood)</summary>
        public bool RifleOut => gun && gun.Ready && gun.enabled;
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

        void Update()
        {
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
            Hands();
            // the Lead's rule (12-24): with wood in his arms, a log dragged or the sledge's rope in his hand no climb begins; one short line says so (the axe or nothing in the hand: he climbs)
            bool rope = haul && haul.Roped; bool wood = Rig.Dragged != null; foreach (var p in Rig.Hands) if (!Inv.OneHand(p, out _)) wood = true; // a stick or kindling in one hand goes with him (it is the bar's)
            if (!said) { said = true; host.Rig.Refused += line => { Refusals++; Rig.Say(line, 3f); }; }
            host.Rig.HandsFull = rope ? "let go of the rope to climb" : wood ? "put the wood down to climb" : null;
            pileT += Time.deltaTime; if (pileT >= pileEveryS) { pileT = 0f; Relay(); }
        }

        // ONE-PLAYGROUND-1 piece 3: the world's rifle and the world's hands rule (a copy of CrashWatchPatrol.GunTick's, which lives in the crash
        // world): the rifle only; hands empty = the rifle out; a number key, a bar place picked or the hands busy = the rifle away. Its rounds are
        // the gun's own (its magazine and its spare magazines), not the world's pack magazines (CrashWatchMags)
        void Hands()
        {
            if (!gun) gun = GetComponent<LoopGun>(); if (!gun || !gun.Ready || Inv.Inv == null) return;
            LoopGun.RifleOnly = true; // reset each Play (FirstRaid.ResetStatics)
            if (gun.enabled)
            {
                bool digit = false; var kb = Keyboard.current;
                if (kb != null) for (int i = 0; i < Mathf.Min(10, Inv.Inv.BarSlots); i++) if (kb[i == 9 ? Key.Digit0 : Key.Digit1 + i].wasPressedThisFrame) digit = true;
                if (digit || Inv.Inv.Selected >= 0 || HandsBusy) { var held = gun.Held; gun.enabled = false; if (held) held.gameObject.SetActive(false); }
            }
            else if (Inv.Inv.Selected < 0 && !HandsBusy) { gun.enabled = true; gun.SetFrame(GunFrame.Rifle, true); }
        }

        // one piece back on each pile that is short (pieces that lie there, not held, not carried, not burning)
        void Relay()
        {
            int Near(Vector3 at, string kind) { int n = 0; foreach (var p in Rig.W.Pieces) if (p.Kind == kind && !p.Held && !p.Carried && !p.AnyHot && (p.Mid - at).sqrMagnitude < 2.2f * 2.2f) n++; return n; }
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
