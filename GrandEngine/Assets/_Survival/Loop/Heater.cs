using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Hud;
using GE.Survival.One;
using GE.Survival.Rig;
using UnityEngine;
using UnityEngine.InputSystem;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.HeaterSheetRows))]

namespace GE.Survival.Loop
{
    // FOREST-ITEMS-A 4: the heater. A thing he wears with one place for a hot thing. What may go in is any row of Tables/hot_carry.csv (now the tin of
    // embers; later the hot stone and the heat cell), never a name here. How the hot thing cools and warms is HotCarry's, the one heat rule: in the
    // heater he feels all of it, from the pack a part. It burns nothing, drains nothing and never wears out.
    // Behind gear.heater, OFF: nothing of this exists. ON: the bench makes one, and one found whole goes on him by itself.
    // HEATER-2 (gear.heater_2, OFF): it holds several hot things, of any kind. What they give and how long they last is HotCarry's; here is what J
    // does with them, the words, the sign's time and the glow. It sits on the small of his back then, with a ring of lights to be read from
    // behind: full is the most it can hold, dark is no more heat.
    public sealed class HeaterSettings
    {
        public static readonly HeaterSettings Live = new HeaterSettings();
        // stand-ins for the director to tune
        public float costPlate = 1f, costWire = 8f, costMoving = 6f, costChip = 1f;
        // at his left hip, m from his hip bone
        public Vector3 at = new Vector3(-0.2f, 0.03f, 0.02f), size = new Vector3(0.09f, 0.2f, 0.17f);
        // gear.heater_2: on the small of his back, from his hip bone, m, and its ring
        public Vector3 backAt = new Vector3(0f, 0.13f, -0.17f), backSize = new Vector3(0.26f, 0.26f, 0.1f);
        public int ringLights = 12;
        public float ringM = 0.1f, ringGlow = 1.6f;
        // its grille glows from this to this, C
        public float glowFromC = 60f, glowFullC = 600f;
    }

    static class HeaterSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("gear.heater", () => Heater.On, v => Heater.On = v); // off: no heater
            SheetRows.Where<HeaterSettings>(() => new[] { HeaterSettings.Live });
            SheetRows.H<HeaterSettings>("heater.cost_plate", s => s.costPlate, (s, v) => s.costPlate = v);
            SheetRows.H<HeaterSettings>("heater.cost_wire", s => s.costWire, (s, v) => s.costWire = v);
            SheetRows.H<HeaterSettings>("heater.cost_moving_part", s => s.costMoving, (s, v) => s.costMoving = v);
            SheetRows.H<HeaterSettings>("heater.cost_chip", s => s.costChip, (s, v) => s.costChip = v);
            SheetRows.H<HeaterSettings>("heater.share", s => HotCarry.HeaterShare, (s, v) => HotCarry.HeaterShare = v);
        }
    }

    [DefaultExecutionOrder(30210)] // after everything that poses the body
    public sealed class Heater : MonoBehaviour
    {
        public const string ThingId = "heater";
        static bool on;
        /// <summary>gear.heater</summary>
        public static bool On
        {
            get => on;
            set
            {
                on = value;
                HotCarry.Need("gear.heater", value);
            }
        }
        public static Heater I { get; private set; }
        public bool Worn { get; private set; }
        /// <summary>Seconds until the hot thing in it is out, and what that was when it was fresh; 0: nothing in it</summary>
        public float LeftS { get; private set; }
        public float FullS { get; private set; }
        public Transform Box { get; private set; }
        public float Glow { get; private set; }
        /// <summary>gear.heater_2: the ring on its body, 0 to 1, how many of its lights are lit (the last one may be weak), and that it is red</summary>
        public float Ring { get; private set; }
        public int RingLit { get; private set; }
        public bool RingRed { get; private set; }

        LoopInventory inv;
        WoodFireRig fire;
        OneRig one;
        PlayerRig body;
        GameHud hud;
        Transform hip;
        Quaternion bind;
        Material shell, grille;
        Material[] lights;
        float lookT;

        public static void Begin(GameObject go)
        {
            if (on && !go.GetComponent<Heater>()) go.AddComponent<Heater>();
        }

        void Awake() => I = this;

        void Start()
        {
            inv = GetComponent<LoopInventory>();
            fire = GetComponent<WoodFireRig>();
            HotCarry.HeaterOut += WentOut;
            ShovelTool.PlateRow(inv, () => on || ShovelTool.SwitchOn);
            BenchMakes.Row row = null;
            BenchMakes.Add(row = new BenchMakes.Row
            {
                Id = ThingId,
                Name = "Heater",
                Gives = WearRule.ByHand ? "to wear: J puts a hot thing in, and all its heat reaches you" : "worn at once: J puts a hot thing in, and all its heat reaches you",
                Said = "made the heater: worn, and empty (J puts a hot thing in)",
                Shown = () => on && I && inv && inv.Inv != null,
                Done = () => WearRule.ByHand ? WearRule.Has(ThingId) : Worn,
                Parts = () => new[]
                {
                    new BenchMakes.Part(ShovelTool.PlateId, "metal plate", HeaterSettings.Live.costPlate),
                    new BenchMakes.Part("wire", "wire", HeaterSettings.Live.costWire),
                    new BenchMakes.Part("moving_part", "moving parts", HeaterSettings.Live.costMoving),
                    new BenchMakes.Part("chip", "chip", HeaterSettings.Live.costChip),
                },
                Made = () => { if (WearRule.ByHand) row.Said = WearRule.Made(ThingId, "heater"); else Wear(); },
            });
        }

        void OnDestroy()
        {
            HotCarry.HeaterOut -= WentOut;
            HotCarry.Heater = null;
            if (Box) Destroy(Box.gameObject);
            if (shell) Destroy(shell);
            if (grille) Destroy(grille);
            if (lights != null) foreach (var m in lights) Destroy(m);
            if (I == this) I = null;
        }

        public void Wear() => Worn = true;
        /// <summary>PACK-SAVE-1: as the save had it</summary>
        public void WornFromSave(bool worn) => Worn = worn;

        void Update()
        {
            if (!inv || inv.Inv == null) return;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!one || one.Valley == null || !one.Valley.Player || !one.Snow) return;
            if (!Worn)
            {
                if (inv.Inv.CountOf(ThingId) == 0) return;
                if (WearRule.ByHand)
                {
                    var k = Keyboard.current;
                    if (k != null && k.jKey.wasPressedThisFrame && Time.timeScale > 0f && !inv.PackShown) Say($"the heater is not on you: {WearRule.How}");
                    return;
                }
                inv.TakeOne(ThingId); // found whole
                Wear();
                Say("the heater: worn, and empty (J puts a hot thing in)");
            }
            var kb = Keyboard.current;
            if (kb != null && kb.jKey.wasPressedThisFrame && Time.timeScale > 0f && !inv.PackShown) Use();
            Tell();
        }

        /// <summary>J: the hot thing chosen in the bar goes in, and what was in comes back to the pack as hot as it is. With no hot thing chosen, what is in comes out</summary>
        public void Use()
        {
            if (HotCarry.Two || HotCarry.InHeater.Count > 1)
            {
                UseMany();
                return;
            }
            var bag = inv.Inv;
            var was = HotCarry.Heater;
            int place = bag.Selected;
            if (place >= 0 && !bag.Slots[place].Empty && bag.Slots[place].Things[bag.Slots[place].Count - 1] is HotThing hot)
            {
                bag.TakeFrom(place);
                HotCarry.Heater = hot;
                if (was != null) Back(was);
                Say($"the {hot.Kind.Name} is in the heater");
                return;
            }
            if (was == null)
            {
                Say("the heater is empty: choose a hot thing in the bar, then J");
                return;
            }
            if (!bag.HasRoom(was.Kind.Id))
            {
                Say("no room in the pack for it");
                return;
            }
            HotCarry.Heater = null;
            Back(was);
            Say($"the {was.Kind.Name} is out of the heater");
        }
        void Back(HotThing t) => inv.Inv.Add(t.Kind.Id, t);

        // ---------------- HEATER-2: several in it ----------------
        /// <summary>J with several places: the chosen one goes in; full, it changes places with the weakest one if it has more left; with none chosen the weakest one comes out</summary>
        void UseMany()
        {
            var bag = inv.Inv;
            int place = bag.Selected;
            if (place >= 0 && !bag.Slots[place].Empty && bag.Slots[place].Things[bag.Slots[place].Count - 1] is HotThing hot)
            {
                var back = HotCarry.InHeater.Count >= HotCarry.Room ? Weakest() : null;
                if (back != null && Left(hot) <= Left(back))
                {
                    Say($"the heater is full, and all in it last longer than this {hot.Kind.Name}: {About()}");
                    return;
                }
                bag.TakeFrom(place);
                if (back != null) HotCarry.TakeOut(back);
                HotCarry.PutIn(hot);
                if (back != null) Back(back);
                Say($"the {hot.Kind.Name} is in the heater{(back != null ? $", and a {back.Kind.Name} is out" : "")}: {HotCarry.InHeater.Count} of {HotCarry.Room}, {About()}");
                return;
            }
            var was = Weakest();
            if (was == null)
            {
                Say("the heater is empty: choose a hot thing in the bar, then J");
                return;
            }
            if (!bag.HasRoom(was.Kind.Id))
            {
                Say("no room in the pack for it");
                return;
            }
            HotCarry.TakeOut(was);
            Back(was);
            Say($"the {was.Kind.Name} is out of the heater{Still()}");
        }
        // seconds it has left by itself. Not its temperature: a tin nearly spent is still hotter than a full stone
        float Left(HotThing t) => HotClock.AloneS(t, one.Snow.AirC);
        /// <summary>The one in it with the least left</summary>
        public HotThing Weakest()
        {
            HotThing worst = null;
            float least = 0f;
            foreach (var t in HotCarry.InHeater)
            {
                float s = Left(t);
                if (worst != null && s >= least) continue;
                worst = t;
                least = s;
            }
            return worst;
        }
        string About()
        {
            float m = HotCarry.HeaterLeftS(one.Snow.AirC) / 60f;
            return m < 1f ? "less than a minute" : $"about {m:0} min";
        }
        string Still()
        {
            int n = HotCarry.InHeater.Count;
            return n == 0 ? ", and it is empty" : $": {n} still in it, {About()}";
        }
        // HotCarry says it went out: its cold thing (the empty tin) goes back to the pack
        void WentOut(HotThing t)
        {
            LoopEat.Leave(inv, one, t.Kind.Cold);
            Say($"the {t.Kind.Name} in the heater is out{(HotCarry.Two && HotCarry.InHeater.Count > 0 ? Still() : "")}");
        }

        // how long it still gives heat, for the HUD's sign
        void Tell()
        {
            var t = HotCarry.Heater;
            float air = one.Snow.AirC;
            LeftS = t == null ? 0f : Lasts(t, t.C, air);
            FullS = t == null ? 0f : Lasts(t, t.FirstC, air);
            Glow = t == null ? 0f : Mathf.InverseLerp(HeaterSettings.Live.glowFromC, HeaterSettings.Live.glowFullC, t.C);
            if (HotCarry.Two && t != null)
            {
                LeftS = HotCarry.HeaterLeftS(air);
                FullS = HotClock.MostS(HotCarry.Kinds, HotCarry.Room, air); // one scale, as the ring: each thing put in moves the line up
                Glow = 0f; // by the degrees he gets, so the grille agrees with the number
                foreach (var h in HotCarry.InHeater) Glow = Mathf.Max(Glow, HotCarry.FromHeaterC(h, air, fire.W.Set.feltCPerKw) / Mathf.Max(1f, h.Kind.HeaterC));
            }
            if (!hud && Time.unscaledTime >= lookT)
            {
                lookT = Time.unscaledTime + 1f;
                hud = FindAnyObjectByType<GameHud>();
            }
            if (hud && t != null) hud.State.Sign(HudSigns.Heater, LeftS, Mathf.Max(1f, FullS), HotCarry.Two && HotCarry.HeaterEnding(air));
        }
        /// <summary>The seconds from this temperature until it is out, by the one heat rule</summary>
        public static float Lasts(HotThing t, float c, float airC)
        {
            float end = t.Kind.OutC - airC, now = c - airC;
            if (now <= end) return 0f;
            return GE.Survival.Fire.HeatRule.TimeS(t.Kind.Heat, t.Kind.Kg, 0f) * Mathf.Log(now / Mathf.Max(0.5f, end));
        }

        // ---------------- its look: a grey stand-in until Art has a model ----------------
        void LateUpdate()
        {
            if (!Worn || !Fit()) return;
            var turn = hip.rotation * bind;
            Box.SetPositionAndRotation(hip.position + turn * (lights != null ? HeaterSettings.Live.backAt : HeaterSettings.Live.at), turn);
            grille.SetColor("_EmissionColor", new Color(1f, 0.32f, 0.08f) * (1.6f * Glow * Glow));
            if (lights != null) ShowRing(one.Snow.AirC);
        }
        // it runs down against the clock's way, the last light growing weak before it goes, so it can be seen to run
        void ShowRing(float air)
        {
            Ring = HotCarry.HeaterRing(air);
            RingRed = HotCarry.HeaterEnding(air);
            RingLit = 0;
            var c = (RingRed ? new Color(1f, 0.03f, 0.02f) : new Color(1f, 0.5f, 0.12f)) * HeaterSettings.Live.ringGlow;
            for (int i = 0; i < lights.Length; i++)
            {
                float k = Mathf.Clamp01(Ring * lights.Length - i);
                if (k > 0f)
                {
                    RingLit++;
                    k = Mathf.Lerp(0.15f, 1f, k);
                }
                lights[i].SetColor("_EmissionColor", c * k);
            }
        }
        bool Fit()
        {
            if (Box && hip) return true;
            if (!body) body = FindAnyObjectByType<PlayerRig>();
            var a = body && body.Mix ? body.Mix.GetComponentInChildren<Animator>() : null;
            if (!a || !a.isHuman) return false;
            hip = a.GetBoneTransform(HumanBodyBones.Hips);
            var made = body.Settings.mix.body.transform;
            Transform own = null;
            foreach (var t in made.GetComponentsInChildren<Transform>(true)) if (t.name == hip.name) { own = t; break; }
            if (!own) return false;
            bind = Quaternion.Inverse(own.rotation) * made.rotation;
            if (Box) return true;
            var lit = Shader.Find("Universal Render Pipeline/Lit");
            shell = new Material(lit) { name = "heater shell" };
            shell.SetColor("_BaseColor", new Color(0.2f, 0.21f, 0.22f));
            shell.SetFloat("_Smoothness", 0.35f);
            grille = new Material(lit) { name = "heater grille" };
            grille.SetColor("_BaseColor", new Color(0.05f, 0.05f, 0.05f));
            grille.EnableKeyword("_EMISSION");
            grille.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            Box = new GameObject("Heater").transform;
            Box.SetParent(transform, false);
            var z = HotCarry.Two ? HeaterSettings.Live.backSize : HeaterSettings.Live.size;
            Part(Vector3.zero, z, shell);
            Part(new Vector3(0f, z.y * 0.53f, 0f), new Vector3(z.x * 0.7f, z.y * 0.08f, z.z * 0.6f), shell);
            for (int k = -1; k <= 1; k++) Part(new Vector3(-z.x * 0.5f, k * z.y * 0.22f, 0f), new Vector3(0.012f, z.y * 0.1f, z.z * 0.7f), grille);
            if (HotCarry.Two) MakeRing(z);
            return true;
        }
        // the lights go round its back face, the first at the top, the clock's way as seen from behind him
        void MakeRing(Vector3 z)
        {
            var s = HeaterSettings.Live;
            lights = new Material[Mathf.Max(3, s.ringLights)];
            float each = 360f / lights.Length;
            float wide = 2f * Mathf.PI * s.ringM / lights.Length * 0.72f;
            for (int i = 0; i < lights.Length; i++)
            {
                lights[i] = new Material(grille) { name = "heater ring" };
                var turn = Quaternion.Euler(0f, 0f, -each * (i + 0.5f));
                var g = Part(turn * Vector3.up * s.ringM + Vector3.back * (z.z * 0.5f), new Vector3(wide, 0.024f, 0.014f), lights[i]);
                g.localRotation = turn;
            }
        }
        Transform Part(Vector3 at, Vector3 size, Material m)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(Box, false);
            g.transform.localPosition = at;
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = m;
            return g.transform;
        }

        void Say(string s) { if (fire) fire.Say(s, 3f); }
    }
}
