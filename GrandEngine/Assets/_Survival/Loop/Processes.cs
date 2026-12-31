using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[assembly: TablesFrom(typeof(GE.Survival.Loop.ProcessTables))]
[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.ProcessSheetRows))]

namespace GE.Survival.Loop
{
    // JOB 3b (home's order 30 Dec: "each as kg in, time, kg out, ready for a machine later"): THE PROCESSING SHEET, Tables/processes.csv.
    // One row is one process: at a station (`at`), with a thing in the hand (`hold`, empty: none), so much in (`in`, `in_amount`, `by` kg
    // or n), so many seconds, so much out (`out`, `out_amount`). Today's two rows, stand-ins:
    //   - planks: at the sawing place (a hammer piece; its cost row and its placing are the builder's), from hauled logs lying near it, by weight.
    //     A log is taken whole, so the planks are its kg times out/in (HaulStock.TakeKg, the crafting contract): logs give the first planks
    //   - plate: at a burning fire with the hammer in hand, wreck metal from the pack into a plate in the pack (heat and hammer, 29 Dec)
    // He aims at the station and holds F (FKey's one rule); the time fills while he holds and waits when he lets go. A machine later runs
    // the same row with no hand. A station is a sawing place the build mode says is placed (BuildExtras.Placed / Gone, id sawing_place)
    // or a burning piece of the fire rig. Behind make.processes, OFF: this object does not exist.
    static class ProcessTables
    {
        static void Tables() => TableReader.Define(new TableSpec("processes").OptionalWord("at", Process.SawingPlace, Process.Fire).OptionalText("hold", 40)
            .Text("in", 40).OptionalWord("by", "kg", "n").Number("in_amount", 0.01f, 10000f).Number("seconds", 0f, 3600f).Text("out", 40).Number("out_amount", 0f, 10000f)
            .OptionalText("note", 300));
    }

    public sealed class ProcessSettings
    {
        public static readonly ProcessSettings Live = new ProcessSettings();
        // stand-ins for the director to tune
        public float workM = 2.5f, reachM = 1.5f, aimDeg = 25f;
    }

    static class ProcessSheetRows
    {
        static void Rows()
        {
            SheetRows.SwStatic("make.processes", () => LoopProcesses.SwitchOn, v => LoopProcesses.SwitchOn = v); // off: no process anywhere
            SheetRows.Where<ProcessSettings>(() => new[] { ProcessSettings.Live });
            SheetRows.H<ProcessSettings>("process.work_m", s => s.workM, (s, v) => s.workM = v);
            SheetRows.H<ProcessSettings>("process.reach_m", s => s.reachM, (s, v) => s.reachM = v);
        }
    }

    /// <summary>One row of processes.csv</summary>
    public sealed class Process
    {
        public const string SawingPlace = "sawing_place", Fire = "fire";
        public string Id, At, Hold, In, Out, Note; public bool ByKg; public float InAmount, Seconds, OutAmount;

        /// <summary>The rows; a row with no station or no by is left out and named in the log once</summary>
        public static List<Process> From(Table t)
        {
            var l = new List<Process>(); if (t == null) return l;
            foreach (var r in t.Rows)
            {
                if (!r.Has("at") || !r.Has("by")) { Debug.Log($"processes.csv: {r.Id} has no {(r.Has("at") ? "by" : "at")}, not used"); continue; }
                l.Add(new Process
                {
                    Id = r.Id, At = r.Text("at"), Hold = r.Has("hold") ? r.Text("hold") : "", In = r.Text("in"), ByKg = r.Text("by") == "kg",
                    InAmount = r.Number("in_amount"), Seconds = r.Number("seconds"), Out = r.Text("out"), OutAmount = r.Number("out_amount"), Note = r.Has("note") ? r.Text("note") : ""
                });
            }
            return l;
        }
        static List<Process> live;
        public static List<Process> Live => live ??= From(TableReader.Get("processes"));
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() => live = null;

        /// <summary>Seconds of one go</summary>
        public float SecondsOfOne => Seconds;
        /// <summary>What comes out of what went in: by kg, as the kg taken (a whole log may weigh more than in_amount); by n, out_amount</summary>
        public float OutFor(float taken) => ByKg ? OutAmount * taken / InAmount : OutAmount;
        /// <summary>Enough in for one go; else why not</summary>
        public bool Enough(float have, out string why)
        {
            why = have + 0.001f >= InAmount ? "" : ByKg ? $"needs {InAmount:0.#} kg of {In} within reach (has {have:0.#})" : $"needs {InAmount:0} {In} in the pack (has {have:0})";
            return why.Length == 0;
        }
        public string Says => ByKg ? $"{InAmount:0.#} kg {In} into {OutAmount:0.#} kg {Out}" : $"{InAmount:0} {In} into {OutAmount:0} {Out}";
        /// <summary>The first row of a station whose hand rule is met (hand: the thing in his hand, "" none)</summary>
        public static Process Of(List<Process> rows, string at, string hand)
        {
            foreach (var p in rows) if (p.At == at && (p.Hold.Length == 0 || p.Hold == hand)) return p;
            return null;
        }
    }

    [DefaultExecutionOrder(8900)] // before LoopInventory (9000), so an F used here is marked before the pack looks
    public sealed class LoopProcesses : MonoBehaviour
    {
        /// <summary>make.processes</summary>
        public static bool SwitchOn;
        public static LoopProcesses I { get; private set; }
        /// <summary>The sawing places that stand (their feet)</summary>
        public readonly List<Vector3> SawingPlaces = new List<Vector3>();
        /// <summary>What he aims at: the station's kind ("" none), its point, the row it runs, and how far one go is (0..1)</summary>
        public string AimedAt { get; private set; } = "";
        public Vector3 AimedPoint { get; private set; }
        public Process Running { get; private set; }
        public float Done { get; private set; }
        public int Gone { get; private set; }

        LoopInventory inv;
        WoodFireRig fire;
        OneRig one;

        void Awake()
        {
            I = this;
            inv = GetComponent<LoopInventory>();
            fire = GetComponent<WoodFireRig>();
            BuildExtras.Placed += OnPlaced;
            BuildExtras.Gone += OnGone;
            FKey.CrossHas.Add(OnCross);
            // LOOK-AT-1: the station he aims at is offered to the one arbiter of F. It has no mesh of its own here (the sawing place is the builder's piece,
            // the fire is the fire's wood), so it is offered by its ends with no radius: it can win the press, and no line is drawn round it yet
            FPick.Register(this, to => { if (Running == null || !inv || inv.PackShown) return; var st = StationAt(); if (st != null) to.Add(new FPick.Offer { Kind = "station", What = st, A = Foot, B = Foot + Vector3.up * 0.8f }); });
            FPick.Lays["station"] = at => { SawingPlaces.Add(at); var st = new Station { At = at }; sawn.Add(st); return new FPick.Laid { What = st, LookAt = () => at + Vector3.up * 0.4f, State = () => $"{st.Presses} {st.Goes}", Away = () => { int i = sawn.IndexOf(st); if (i >= 0) { sawn.RemoveAt(i); SawingPlaces.RemoveAt(i); } } }; };
        }
        /// <summary>LOOK-AT-1: a station as a thing F can be pressed on. Presses and Goes: what F did at it</summary>
        public sealed class Station { public Vector3 At; public int Presses, Goes; }
        readonly List<Station> sawn = new List<Station>(); readonly Station fireStation = new Station();
        Station StationAt()
        {
            if (AimedAt == Process.Fire) return fireStation; if (AimedAt != Process.SawingPlace) return null;
            while (sawn.Count < SawingPlaces.Count) sawn.Add(new Station { At = SawingPlaces[sawn.Count] });
            int best = -1; float bd = 0.5f; for (int i = 0; i < SawingPlaces.Count; i++) { float d = Vector3.Distance(SawingPlaces[i], Foot); if (d < bd) { bd = d; best = i; } }
            return best >= 0 ? sawn[best] : null;
        }
        void OnDestroy()
        {
            if (I == this) I = null;
            BuildExtras.Placed -= OnPlaced;
            BuildExtras.Gone -= OnGone;
            FKey.CrossHas.Remove(OnCross);
        }
        void OnPlaced(string id, Vector3 at, float yaw) { if (id == Process.SawingPlace) { while (sawn.Count < SawingPlaces.Count) sawn.Add(new Station { At = SawingPlaces[sawn.Count] }); SawingPlaces.Add(at); sawn.Add(new Station { At = at }); } }
        void OnGone(string id, Vector3 at)
        {
            if (id != Process.SawingPlace) return;
            int best = -1; float bd = 0.5f;
            for (int i = 0; i < SawingPlaces.Count; i++) { float d = Vector3.Distance(SawingPlaces[i], at); if (d < bd) { bd = d; best = i; } }
            if (best >= 0) { SawingPlaces.RemoveAt(best); if (best < sawn.Count) sawn.RemoveAt(best); }
        }

        bool OnCross(Ray ray, float pad) => Running != null && FKey.Passes(ray, AimedPoint, 0.6f + pad);

        string Hand => inv && inv.Inv != null && inv.Inv.Selected >= 0 && inv.Inv.Selected < inv.Inv.Slots.Length && !inv.Inv.Slots[inv.Inv.Selected].Empty ? inv.Inv.Slots[inv.Inv.Selected].Id : "";

        void Update()
        {
            if (!inv || inv.Inv == null || !fire) return;
            if (!one) one = FindAnyObjectByType<OneRig>();
            if (!one || one.Valley == null || !one.Valley.Player) return;
            var me = one.Valley.Player.transform;
            string was = AimedAt; Vector3 wasAt = AimedPoint;
            Aim(me);
            Running = AimedAt.Length == 0 ? null : Process.Of(Process.Live, AimedAt, Hand);
            if (AimedAt != was || Vector3.Distance(AimedPoint, wasAt) > 0.5f) Done = 0f; // another station: start again
            if (Running == null || inv.PackShown) return;
            if (FKey.CoreOwns) return;
            var won = FPick.On ? FPick.Wins(this) ? FPick.What as Station : null : null; if (FPick.On && won == null) { Done = 0f; return; } // LOOK-AT-1: another thing has F
            FKey.Own(); if (won != null && FPick.Down(this)) won.Presses++;
            float have = Have(Running);
            if (!Running.Enough(have, out string why)) { Done = 0f; Say($"{Name(AimedAt)}: {why}"); return; }
            if (!Running.ByKg && !inv.Inv.HasRoom(Running.Out)) { Say($"{Name(AimedAt)}: no room in the pack"); return; }
            if (FPick.Held(this))
            {
                FKey.Acted();
                Done += Running.SecondsOfOne <= 0f ? 1f : Time.deltaTime / Running.SecondsOfOne;
                if (Done >= 1f) { Done = 0f; if (won != null) { won.Goes++; WillAct.Did(WillAct.Key.F, this, won); } Run(Running); return; }
                Say($"{Name(AimedAt)}: {Running.Says}  {Mathf.FloorToInt(Done * 100f)} %");
                return;
            }
            Say($"{Name(AimedAt)}: hold F: {Running.Says}{(Done > 0f ? $"  ({Mathf.FloorToInt(Done * 100f)} %)" : "")}");
        }

        static string Name(string at) => at == Process.SawingPlace ? "sawing place" : "fire";

        /// <summary>The nearest station in his reach that the camera looks most toward (flat, as the storage box)</summary>
        void Aim(Transform me)
        {
            AimedAt = ""; var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return;
            float best = ProcessSettings.Live.aimDeg, work = ProcessSettings.Live.workM;
            void Try(string kind, Vector3 at)
            {
                if (Flat(at - me.position).magnitude > work) return;
                float off = Vector3.Angle(Flat(cam.transform.forward), Flat(at - cam.transform.position));
                if (off < best) { best = off; AimedAt = kind; AimedPoint = at; }
            }
            foreach (var s in SawingPlaces) Try(Process.SawingPlace, s + Vector3.up * 0.4f);
            if (fire.W != null) foreach (var p in fire.W.Pieces) if (p != null && !p.Held && p.AnyBurning) Try(Process.Fire, p.Mid);
        }

        /// <summary>How much of the row's in there is: by kg, lying within reach of the station; by n, in the pack</summary>
        float Have(Process p) => p.ByKg ? HaulStock.KgNear(p.In, Foot, ProcessSettings.Live.reachM) : inv.Inv.CountOf(p.In);
        Vector3 Foot => AimedAt == Process.SawingPlace ? AimedPoint - Vector3.up * 0.4f : AimedPoint;

        /// <summary>One go: take what goes in, put what comes out (by kg beside the station; by n into the pack)</summary>
        void Run(Process p)
        {
            if (p.ByKg)
            {
                float took = HaulStock.TakeKg(p.In, p.InAmount, Foot, ProcessSettings.Live.reachM);
                if (took <= 0f) return;
                float made = p.OutFor(took);
                HaulStock.Put(p.Out, made, Foot + Vector3.right * 1f);
                Gone++; Say($"{Name(AimedAt)}: {took:0.#} kg {p.In} into {made:0.#} kg {p.Out}", 3f);
                return;
            }
            int n = Mathf.RoundToInt(p.InAmount);
            for (int k = 0; k < n; k++) for (int i = 0; i < inv.Inv.Slots.Length; i++) if (inv.Inv.Slots[i].Id == p.In && !inv.Inv.Slots[i].Empty) { inv.Inv.TakeFrom(i); break; }
            for (int k = 0; k < Mathf.RoundToInt(p.OutAmount); k++) inv.Inv.Add(p.Out, p.Out);
            Gone++; Say($"{Name(AimedAt)}: {p.Says}", 3f);
        }

        void Say(string s, float sec = 0.3f) { if (fire) fire.Say(s, sec); }
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }
    }

    /// <summary>With make.processes on, the processes come beside the pack of every world that has one; off, nothing is added</summary>
    public sealed class LoopProcessesHome : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Hook() { SceneManager.sceneLoaded -= OnScene; SceneManager.sceneLoaded += OnScene; }
        static void OnScene(Scene sc, LoadSceneMode mode)
        {
            var go = new GameObject("LoopProcessesHome") { hideFlags = HideFlags.HideAndDontSave };
            SceneManager.MoveGameObjectToScene(go, sc); go.AddComponent<LoopProcessesHome>();
        }
        float t0 = -1f;
        void Update()
        {
            if (t0 < 0f) t0 = Time.realtimeSinceStartup;
            var bag = FindAnyObjectByType<LoopInventory>();
            if (!bag || !bag.GetComponent<WoodFireRig>()) { if (Time.realtimeSinceStartup - t0 > 120f) Destroy(gameObject); return; }
            if (LoopProcesses.SwitchOn && !bag.GetComponent<LoopProcesses>()) bag.gameObject.AddComponent<LoopProcesses>(); // the switches are read by now
            Destroy(gameObject);
        }
    }
}
