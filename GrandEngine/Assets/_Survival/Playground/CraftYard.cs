using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Craft;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.GunPlay;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GE.Survival.Playground
{
    // CRAFT-WEIGHT-1: crafting by weight in the playground (craft on). The rules are CraftBook and CraftProcess; this is only their place in the world:
    //   Tab, BENCH: the by-hand list (the bench, the sawing place); the thing rises in front of him from what lies within reach;
    //   the crosshair on the bench or the sawing place and a left click: its list, each line "22 / 30 kg logs";
    //   a recipe is hidden until its key has lain within the bench's reach; then a sign (seen and heard);
    //   scrap by a burning fire heats by itself; at the bench it is hammered into plate; the saw gives planks at its output point.
    // Hauling is only asked (HaulStock); the fire is only asked (does one burn here). All looks and sounds are stand-ins.
    // In batch it is off unless GE_CRAFT=on, so the gates written before it play the yard as they did.
    public sealed class CraftYard : MonoBehaviour
    {
        public const string Key = "GE_CRAFT";
        sealed class WorldStock : ICraftStock
        {
            public LoopInventory Inv; public System.Func<Vector3> Me;
            // the pack counts while he stands within reach of the point
            int Pack(string item, Vector3 at, float r) { if (!Inv || Inv.Inv == null) return 0; var d = Me() - at; d.y = 0f; return d.magnitude <= r ? Inv.Inv.CountOf(item) : 0; }
            public float KgNear(string m, Vector3 at, float r) => HaulStock.KgNear(m, at, r);
            public int PiecesNear(string m, Vector3 at, float r) => HaulStock.PiecesNear(m, at, r);
            public int CountNear(string i, Vector3 at, float r) => HaulStock.CountNear(i, at, r) + Pack(i, at, r);
            public float TakeKg(string m, float kg, Vector3 at, float r) => HaulStock.TakeKg(m, kg, at, r);
            public int TakeCount(string i, int n, Vector3 at, float r)
            {
                int lying = HaulStock.CountNear(i, at, r), pack = Pack(i, at, r); if (lying + pack < n) return 0;
                int a = Mathf.Min(n, lying); if (a > 0 && HaulStock.TakeCount(i, a, at, r) < a) return 0; // what lies there first, then the pack
                for (int k = a; k < n; k++) Inv.TakeOne(i); return n;
            }
            public void Put(string m, float kg, Vector3 at) => HaulStock.Put(m, kg, at);
            public void PutItem(string i, int n, Vector3 at) => HaulStock.PutItem(i, n, at);
        }
        [System.Serializable] sealed class Saved { public string book = ""; public bool bench, saw; public Vector3 benchAt, sawAt; public float benchYaw, sawYaw; }

        PlaygroundWorld world; WoodAxe axe; int build; float waited; WorldStock stock;
        public CraftBook Book { get; private set; }
        public CraftProcess Proc { get; private set; }
        public Transform Bench { get; private set; }
        public Transform Saw { get; private set; }
        public ProcessPlace SawPlace { get; private set; }
        public ProcessPlace HammerPlace { get; private set; }
        public Vector3 BenchAt => Bench ? Bench.position : default;
        public Vector3 BenchOut => Bench ? Bench.position + Bench.right * 1.5f : default;
        public bool Laid { get; private set; }
        public Vector3 ScrapAt { get; private set; }
        public Vector3 FindsAt { get; private set; }
        public int Signs { get; private set; }
        public string LastSign { get; private set; } = "";
        public enum ListOf { None, Hand, Bench, Saw }
        public ListOf Open { get; private set; }
        public bool Aimed { get; private set; }
        readonly List<ProcessPlace> fires = new List<ProcessPlace>(); float lookT, tickT, fireT; System.Func<bool> trigMine, trigPrev;
        Material steel, wood, mark, amber; string SavePath => System.IO.Path.Combine(Application.persistentDataPath, "craft_weight_1.json");
        Vector3 Me => world.One.Valley.Player.transform.position;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        void Start()
        {
            world = GetComponent<PlaygroundWorld>(); string k = System.Environment.GetEnvironmentVariable(Key);
            if (k == "off" || (Application.isBatchMode && k != "on")) { enabled = false; return; }
            LoopCraft.ByHandBench = () => { OpenList(ListOf.Hand); return true; };
            LoopCraft.ByHandBenchCan = () => true;
            LoopCraft.ByHandBenchNeeds = () => "open: axe, bench, sawing place";
        }
        void OnDestroy() { if (LoopGun.TriggerTaken == trigMine) LoopGun.TriggerTaken = trigPrev; }

        void NewBook(bool load)
        {
            var path = System.IO.Path.Combine(Application.streamingAssetsPath, "Balance", "numbers.csv"); var faults = new List<string>();
            int n = System.IO.File.Exists(path) ? CraftNumbers.ReadCsv(System.IO.File.ReadAllText(path), faults) : 0;
            if (n != CraftNumbers.Names.Count || faults.Count > 0) Debug.LogWarning($"CRAFT yard: {n} of {CraftNumbers.Names.Count} crafting rows read from the sheet, {faults.Count} faults; the rest are the code's own");
            if (Bench) Destroy(Bench.gameObject); if (Saw) Destroy(Saw.gameObject); Bench = Saw = null; fires.Clear(); CloseList();
            stock = new WorldStock { Inv = world.Inv, Me = () => Me };
            Book = new CraftBook(stock); Proc = new CraftProcess(stock); SawPlace = HammerPlace = null;
            Proc.FireBurnsNear = (at, r) => { foreach (var g in world.Rig.W.Groups) if (g.Burning > 0 && Flat(g.At - at).magnitude <= r) return true; return false; };
            Book.Shown = r => Sign("NEW AT THE BENCH", r.Name);
            Book.LevelRaised = l => { Sign("THE BENCH", "level " + l); if (Bench) Dress(l); };
            Proc.Done = (run, kg) => { LoopSound.Play(LoopSound.SledgeMade, run.Place.OutAt); world.Rig.Say($"{CraftBook.Kg(kg)} kg of {run.Place.Row.OutWord}" + (run.Place.Row.Out == "glow_scrap" ? ": hammer it at the bench" : ""), 5f); Save(); };
            Proc.Stopped = run => world.Rig.Say(run.Place.Row.NeedsFire ? "the scrap cools: the fire is out or the scrap is gone" : "stopped", 4f);
            if (!load) { if (System.IO.File.Exists(SavePath)) System.IO.File.Delete(SavePath); return; }
            if (!System.IO.File.Exists(SavePath)) return;
            var s = JsonUtility.FromJson<Saved>(System.IO.File.ReadAllText(SavePath)); if (s == null) return;
            var shown = Book.Shown; var raised = Book.LevelRaised; Book.Shown = null; Book.LevelRaised = null; Book.Load(s.book); Book.Shown = shown; Book.LevelRaised = raised;
            if (s.bench) RaiseBench(s.benchAt, s.benchYaw, false); if (s.saw) RaiseSaw(s.sawAt, s.sawYaw, false);
            Debug.Log($"CRAFT yard: loaded what he had unlocked (bench level {Book.BenchLevel}, bench {s.bench}, sawing place {s.saw})");
        }
        void Save()
        {
            var s = new Saved { book = Book.Save(), bench = Bench, saw = Saw }; if (Bench) { s.benchAt = Bench.position; s.benchYaw = Bench.eulerAngles.y; } if (Saw) { s.sawAt = Saw.position; s.sawYaw = Saw.eulerAngles.y; }
            System.IO.File.WriteAllText(SavePath, JsonUtility.ToJson(s));
        }

        void Update()
        {
            if (!world || !world.Started) return;
            if (!axe) axe = world.Rig.GetComponent<WoodAxe>(); if (!axe || axe.Builds == 0) return;
            if (axe.Builds != build) { bool first = build == 0; build = axe.Builds; waited = 0f; Laid = false; NewBook(first); } // a restart is a fresh start: nothing known, nothing built
            if (!Laid) { waited += Time.deltaTime; if (waited < 6f) return; Lay(); }
            if (trigMine == null) trigMine = () => Open != ListOf.None || Aimed || (trigPrev != null && trigPrev());
            if (LoopGun.TriggerTaken != trigMine) { trigPrev = LoopGun.TriggerTaken; LoopGun.TriggerTaken = trigMine; } // a click on the bench is not a shot
            var me = Me;
            // slow looks, and only near: has a key come home; does scrap lie by a burning fire. Nothing runs each frame over all places
            if (Bench && Time.time >= lookT) { lookT = Time.time + 0.5f; if (Flat(me - BenchAt).magnitude < 40f && Book.Look(BenchAt) > 0) Save(); }
            if (Time.time >= fireT) { fireT = Time.time + 1f; FireLook(); }
            if (Proc.Running > 0 && Time.time >= tickT) { tickT = Time.time + 0.25f; Proc.Tick(Time.time); }
            Aim(me); Keys(me);
            if (Open != ListOf.None) { ShowList(); if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }
            SignShow();
        }

        // the yard's own finds, a walk from the camp, so bringing them home is a haul: wreck scrap, loose rock, a dead man's bundle
        void Lay()
        {
            Laid = true; var c = world.Rig.CampAt;
            ScrapAt = On(c + new Vector3(-9f, 0f, 9f)); FindsAt = On(c + new Vector3(-9f, 0f, -7f));
            float[] kg = { 3f, 4f, 5f, 6f, 4f, 5f, 3f, 6f };
            for (int i = 0; i < kg.Length; i++) HaulStock.Put("metal", kg[i], On(ScrapAt + Quaternion.Euler(0f, i * 47f, 0f) * Vector3.forward * (0.5f + 0.22f * i)) + Vector3.up * 0.15f);
            for (int i = 0; i < 3; i++) HaulStock.PutItem("cobble", 1, On(ScrapAt + new Vector3(3f + i * 0.6f, 0f, 1f)));
            HaulStock.PutItem("cloth", 5, FindsAt); HaulStock.PutItem("coat", 1, FindsAt + Vector3.right * 1.4f); HaulStock.PutItem("powder", 1, FindsAt + Vector3.left * 1.4f);
            HaulStock.PutItem("glass", 1, FindsAt + new Vector3(-0.8f, 0f, -1.4f)); HaulStock.PutItem("machine_part", 1, FindsAt + new Vector3(0.8f, 0f, -1.4f));
            // the order of making starts at the axe (stick + rock), so the axe the playground gives is taken back, unless he has made one already
            if (!Book.Save().Contains("\"axe\"")) while (world.Inv.Inv.CountOf("axe") > 0) world.Inv.TakeOne("axe");
            Debug.Log($"CRAFT yard laid, stand {build}: 36 kg of wreck scrap and rock at {ScrapAt}, 5 cloth, the coat, a powder tin, glass and a machine part at {FindsAt}");
        }
        void GiveAxe() { world.Inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", world.Copy.axeDurability)); LoopSound.Play(LoopSound.CraftAxe, Me); }
        Vector3 On(Vector3 p) { p.y = world.One.Valley.Ground.SurfaceHeight(p.x, p.z); return p; }

        // ---- the things ----
        Material Mat(Color c, float smooth) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth); return m; }
        Transform Part(Transform parent, PrimitiveType t, Vector3 at, Vector3 size, Material m, Vector3 euler = default, bool solid = false)
        {
            var go = GameObject.CreatePrimitive(t); go.transform.SetParent(parent, false); go.transform.localPosition = at; go.transform.localScale = size; go.transform.localEulerAngles = euler;
            go.GetComponent<Renderer>().sharedMaterial = m; if (!solid) Destroy(go.GetComponent<Collider>()); return go.transform;
        }
        Transform Root(string name, Vector3 at, float yaw)
        {
            if (!steel) { steel = Mat(new Color(0.17f, 0.18f, 0.2f), 0.35f); wood = Mat(new Color(0.3f, 0.25f, 0.2f), 0.08f); mark = Mat(new Color(0.1f, 0.1f, 0.11f), 0.1f); amber = Mat(new Color(0.75f, 0.5f, 0.16f), 0.2f); }
            var t = new GameObject(name).transform; t.SetPositionAndRotation(On(at), Quaternion.Euler(0f, yaw, 0f)); return t;
        }
        // a dark plate on the ground where pieces are taken from, an amber-edged one where they are set down: the place's fixed points
        void Points(Transform root, Vector3 inAt, Vector3 outAt)
        {
            Part(root, PrimitiveType.Cube, inAt + Vector3.up * 0.02f, new Vector3(0.9f, 0.03f, 0.9f), mark);
            Part(root, PrimitiveType.Cube, outAt + Vector3.up * 0.02f, new Vector3(0.9f, 0.03f, 0.9f), mark); Part(root, PrimitiveType.Cube, outAt + new Vector3(0f, 0.035f, 0.42f), new Vector3(0.9f, 0.04f, 0.06f), amber);
        }
        Transform level2;
        void RaiseBench(Vector3 at, float yaw, bool sound)
        {
            Bench = Root("craft bench (CRAFT-WEIGHT-1)", at, yaw);
            Part(Bench, PrimitiveType.Cube, new Vector3(0f, 0.86f, 0f), new Vector3(1.9f, 0.06f, 0.8f), steel, default, true);
            Part(Bench, PrimitiveType.Cube, new Vector3(0f, 0.78f, 0f), new Vector3(1.8f, 0.1f, 0.7f), wood);
            foreach (float x in new[] { -0.8f, 0.8f }) foreach (float z in new[] { -0.28f, 0.28f }) Part(Bench, PrimitiveType.Cylinder, new Vector3(x, 0.37f, z), new Vector3(0.14f, 0.37f, 0.14f), wood);
            Part(Bench, PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f), new Vector3(1.6f, 0.05f, 0.5f), wood);
            Part(Bench, PrimitiveType.Cube, new Vector3(-0.55f, 0.95f, 0.05f), new Vector3(0.34f, 0.12f, 0.2f), steel); // the anvil block the plate is hammered on
            Points(Bench, new Vector3(0f, 0f, -1.1f), new Vector3(1.5f, 0f, 0f));
            HammerPlace = Proc.AddPlace(Proc.Find("hammering"), "the bench", BenchAt, BenchOut); Dress(Book.BenchLevel);
            if (sound) { LoopSound.Play(LoopSound.BenchBuilt, BenchAt); world.Rig.Say("the bench stands: left click on it to craft", 6f); }
        }
        void Dress(int level)
        {   // level 2 is seen: a plank back wall with a tool rail
            if (level < 2 || level2 || !Bench) return; level2 = new GameObject("level 2").transform; level2.SetParent(Bench, false);
            for (int i = 0; i < 5; i++) Part(level2, PrimitiveType.Cube, new Vector3(-0.76f + i * 0.38f, 1.3f, 0.36f), new Vector3(0.34f, 0.9f, 0.04f), wood);
            Part(level2, PrimitiveType.Cube, new Vector3(0f, 1.55f, 0.33f), new Vector3(1.7f, 0.05f, 0.04f), steel);
        }
        void RaiseSaw(Vector3 at, float yaw, bool sound)
        {
            Saw = Root("sawing place (CRAFT-WEIGHT-1)", at, yaw);
            foreach (float x in new[] { -0.7f, 0.7f })
            {
                Part(Saw, PrimitiveType.Cube, new Vector3(x, 0.4f, 0f), new Vector3(0.1f, 1.1f, 0.1f), wood, new Vector3(35f, 0f, 0f)); Part(Saw, PrimitiveType.Cube, new Vector3(x, 0.4f, 0f), new Vector3(0.1f, 1.1f, 0.1f), wood, new Vector3(-35f, 0f, 0f));
            }
            Part(Saw, PrimitiveType.Cube, new Vector3(0f, 0.62f, 0f), new Vector3(1.9f, 0.5f, 0.6f), wood, default, true).GetComponent<Renderer>().enabled = false; // the solid, unseen
            Part(Saw, PrimitiveType.Cylinder, new Vector3(0f, 0.8f, 0f), new Vector3(0.2f, 0.95f, 0.2f), wood, new Vector3(0f, 0f, 90f));
            Part(Saw, PrimitiveType.Cube, new Vector3(0.1f, 1.1f, 0f), new Vector3(0.02f, 0.7f, 0.16f), steel); Part(Saw, PrimitiveType.Cube, new Vector3(0.1f, 1.47f, 0f), new Vector3(0.05f, 0.05f, 0.4f), wood); // the blade and its grip
            Points(Saw, new Vector3(-1.4f, 0f, 0f), new Vector3(1.4f, 0f, 0f));
            SawPlace = Proc.AddPlace(Proc.Find("sawing"), "the sawing place", Saw.position - Saw.right * 1.4f, Saw.position + Saw.right * 1.4f);
            if (sound) { LoopSound.Play(LoopSound.BenchBuilt, Saw.position); world.Rig.Say("the sawing place stands: logs on its dark plate, left click on it to saw", 6f); }
        }

        // ---- a fire is a place that works by itself: scrap lying by it heats ----
        void FireLook()
        {
            var me = Me;
            for (int i = fires.Count - 1; i >= 0; i--) if (fires[i].Idle && !Proc.FireBurnsNear(fires[i].InAt, 1f)) { Proc.RemovePlace(fires[i]); fires.RemoveAt(i); }
            foreach (var g in world.Rig.W.Groups)
            {
                if (g.Burning <= 0 || Flat(g.At - me).magnitude > 40f) continue;
                var p = fires.Find(f => Flat(f.InAt - g.At).magnitude < 1.5f); if (p == null) { p = Proc.AddPlace(Proc.Find("heating"), "the fire", g.At, g.At); fires.Add(p); }
                if (Proc.SelfLook(p, Time.time)) { LoopSound.Play(LoopSound.FireCatches, g.At); world.Rig.Say("the scrap heats by the fire", 4f); }
            }
        }
        /// <summary>How far the scrap by the nearest fire has heated, 0 to 1; -1: none heats</summary>
        public float Heating { get { foreach (var f in fires) if (f.Run != null) return f.Run.Share(Time.time); return -1f; } }

        // ---- the sign: seen (a plate at the top, a light on the bench) and heard ----
        float signAt = -99f; Canvas signCanvas; Text signSmall, signBig; CanvasGroup signGroup; Light signLight;
        void Sign(string small, string big)
        {
            Signs++; LastSign = small + ": " + big; signAt = Time.time; LoopSound.Play(LoopSound.CraftAxe, Bench ? BenchAt : Me);
            if (!signCanvas)
            {
                signCanvas = NewCanvas("Craft sign (CRAFT-WEIGHT-1)", 480); signGroup = signCanvas.gameObject.AddComponent<CanvasGroup>();
                var plate = Tile(signCanvas.transform, "plate", Vector2.zero, new Vector2(520f, 92f), new Color(0.05f, 0.06f, 0.075f, 0.92f), out _); plate.anchorMin = plate.anchorMax = new Vector2(0.5f, 1f); plate.pivot = new Vector2(0.5f, 1f); plate.anchoredPosition = new Vector2(0f, -120f);
                Tile(plate, "line", Vector2.zero, new Vector2(520f, 3f), Amber, out _);
                signSmall = Words(plate, new Vector2(0f, 14f), new Vector2(520f, 22f), 15, true, Amber, TextAnchor.UpperCenter); signBig = Words(plate, new Vector2(0f, 40f), new Vector2(520f, 40f), 28, true, Ink, TextAnchor.UpperCenter);
            }
            signSmall.text = small; signBig.text = big;
            if (Bench && !signLight) { var go = new GameObject("sign light"); go.transform.SetParent(Bench, false); go.transform.localPosition = new Vector3(0f, 1.5f, -0.3f); signLight = go.AddComponent<Light>(); signLight.type = LightType.Point; signLight.color = new Color(1f, 0.72f, 0.36f); signLight.range = 5f; signLight.intensity = 0f; }
        }
        void SignShow()
        {
            float t = Time.time - signAt; bool on = t < 5f; if (signCanvas && signCanvas.gameObject.activeSelf != on) signCanvas.gameObject.SetActive(on);
            if (on && signGroup) signGroup.alpha = Mathf.Clamp01(t / 0.25f) * Mathf.Clamp01((5f - t) / 0.8f);
            if (signLight) signLight.intensity = t < 2.5f ? 9f * Mathf.Abs(Mathf.Sin(t * 3.6f)) * (1f - t / 2.5f) : 0f;
        }

        // ---- the crosshair and the keys ----
        Transform aimedAt;
        bool Under(Transform t, Vector3 me)
        {
            if (!t || Flat(me - t.position).magnitude > 3.2f) return false;
            var fc = world.One.Valley.Camera; var ray = fc ? fc.AimRay : new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            foreach (var c in t.GetComponentsInChildren<Collider>()) if (c.Raycast(ray, out _, 9f)) return true; return false;
        }
        void Aim(Vector3 me)
        {
            aimedAt = null; if (Open == ListOf.None && !world.Inv.PackShown) aimedAt = Under(Bench, me) ? Bench : Under(Saw, me) ? Saw : null; Aimed = aimedAt;
            if (Aimed && world.Rig.SayNow.Length == 0) world.Rig.Say(aimedAt == Bench ? "the bench: left click to craft" : "the sawing place: left click to saw", 0.3f);
            var open = Open == ListOf.Bench ? Bench : Open == ListOf.Saw ? Saw : null; if (open && Flat(me - open.position).magnitude > 5f) CloseList();
        }
        int openedFrame = -9;
        void Keys(Vector3 me)
        {
            var kb = Keyboard.current; var mouse = Mouse.current; if (kb == null) return;
            if (Open != ListOf.None)
            {
                if (kb.escapeKey.wasPressedThisFrame || kb.fKey.wasPressedThisFrame || kb.tabKey.wasPressedThisFrame || (mouse != null && mouse.rightButton.wasPressedThisFrame)) { if (kb.fKey.wasPressedThisFrame) FKey.Acted(); CloseList(); return; }
                if (mouse != null && mouse.leftButton.wasPressedThisFrame && Time.frameCount > openedFrame + 1)
                {
                    Vector2 m = mouse.position.ReadValue(); bool hit = false;
                    for (int i = 0; i < rows.Count && i < MaxRows; i++) if (Over(btn[i], m)) { hit = true; Press(i); break; }
                    if (!hit && !Over(panel, m)) CloseList();
                }
                return;
            }
            if (Aimed && mouse != null && mouse.leftButton.wasPressedThisFrame && CursorGate.Locked) OpenList(aimedAt == Bench ? ListOf.Bench : ListOf.Saw);
        }

        // ---- the list: the slice's plate and rows; one row a recipe or a processing step ----
        sealed class Row { public string Name, Gives, Button; public bool Ready, Done; public readonly List<(string word, string have, bool met)> Lines = new List<(string, string, bool)>(); public System.Action Act; }
        readonly List<Row> rows = new List<Row>(); const int MaxRows = 6;
        static readonly Color Ink = new Color(0.86f, 0.88f, 0.9f), Dim = new Color(0.55f, 0.58f, 0.62f), Ok = new Color(0.62f, 0.8f, 0.62f), Miss = new Color(0.86f, 0.52f, 0.36f), Amber = new Color(0.92f, 0.7f, 0.3f);
        public Canvas ListCanvas { get; private set; }
        RectTransform panel; readonly RectTransform[] rowRt = new RectTransform[MaxRows], btn = new RectTransform[MaxRows]; readonly Image[] btnBg = new Image[MaxRows];
        readonly Text[] rName = new Text[MaxRows], rGives = new Text[MaxRows], rCost = new Text[MaxRows], rHave = new Text[MaxRows], rBtn = new Text[MaxRows]; Text title, note, foot;
        public void OpenList(ListOf what)
        {
            if (what == ListOf.Bench && !Bench) return; if (what == ListOf.Saw && !Saw) return;
            Open = what; openedFrame = Time.frameCount; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; LoopSound.Play(LoopSound.PickUp, Me); ShowList();
        }
        public void CloseList() { if (Open == ListOf.None) return; Open = ListOf.None; if (ListCanvas) ListCanvas.gameObject.SetActive(false); if (!world.Inv || !world.Inv.PackShown) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; } }
        /// <summary>The row's button is pressed (the mouse does this; a gate may)</summary>
        public void Press(int i) { if (i < 0 || i >= rows.Count) return; var r = rows[i]; if (r.Ready && r.Act != null) r.Act(); else if (!r.Done) LoopSound.Play(LoopSound.Refused, Me); }
        public int RowCount => rows.Count; public string RowText(int i) { var r = rows[i]; string s = r.Name + " [" + r.Button + "]"; foreach (var l in r.Lines) s += " | " + l.have + " " + l.word; return s; }
        public RectTransform ButtonRt(int i) => btn[i]; public Canvas SignCanvas => signCanvas;
        public Vector2 ButtonAt(int i) => RectTransformUtility.WorldToScreenPoint(null, btn[i].position) + new Vector2(77f, -26f) * ListCanvas.scaleFactor;

        Row RecipeRow(CraftRecipe r, Vector3 at, Vector3 outAt, System.Action<CraftRecipe, Vector3> made)
        {
            var row = new Row { Name = r.Name.ToUpperInvariant(), Gives = r.Out != null ? "set down at the bench's amber plate: pick it up" : r.Where == CraftWhere.Hand ? "rises in front of you" : "the bench grows" };
            bool can = Book.CanMake(r, at, out string why); row.Done = why == "made"; row.Ready = can; row.Button = row.Done ? "MADE" : can ? "MAKE" : "NOT YET";
            foreach (var l in r.Lines) { bool met = Book.Enough(l, at); row.Lines.Add((l.Tool ? "the " + l.Word : l.Bulk ? "kg " + l.Word : l.Word, l.Tool ? (met ? "yes" : "no") : $"{(l.Bulk ? CraftBook.Kg(Book.Have(l, at)) : Book.Have(l, at).ToString("0"))} / {(l.Bulk ? CraftBook.Kg(l.Need) : l.Need.ToString("0"))}", met)); }
            row.Act = () => { if (Book.Make(r, at, outAt, "hands", out string said)) { world.Rig.Say(said, 5f); made?.Invoke(r, at); Save(); } else { world.Rig.Say(said, 4f); LoopSound.Play(LoopSound.Refused, Me); } };
            return row;
        }
        Row ProcessRow(ProcessPlace p)
        {
            var row = new Row { Name = p.Row.Name.ToUpperInvariant(), Gives = $"{CraftBook.Kg(p.Row.BatchKg)} kg gives {CraftBook.Kg(p.Row.OutKg(p.Row.BatchKg))} kg of {p.Row.OutWord}, set down at the amber plate" };
            bool can = Proc.CanStart(p, out string why); row.Ready = can; row.Button = !p.Idle ? $"{p.Run.Share(Time.time) * 100f:0} %" : can ? "START" : "NOT YET";
            row.Lines.Add(("kg " + p.Row.InWord, $"{CraftBook.Kg(Proc.Have(p))} / {CraftBook.Kg(p.Row.BatchKg)}", Proc.Have(p) + 1e-4f >= p.Row.BatchKg));
            row.Act = () => { if (Proc.Start(p, "hands", Time.time, out string said)) { tickT = 0f; LoopSound.Play(p.Row.Id == "sawing" ? LoopSound.LogSplit : LoopSound.SplitStrike, p.InAt); } world.Rig.Say(said, 4f); };
            return row;
        }
        void Fill()
        {
            rows.Clear(); var me = Me;
            if (Open == ListOf.Hand)
            {   // by hand: made where he stands, from what lies within reach of him; the thing rises 1.8 m in front of him
                var pl = world.One.Valley.Player.transform; var fwd = Flat(pl.forward).normalized; var at = me + fwd * 1.8f; float yaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg + 180f;
                var ax = RecipeRow(Book.Find("axe"), me, me, (r, p) => GiveAxe()); ax.Gives = "goes into your pack"; if (stock.CountNear("axe", me, 0.5f) > 0) { ax.Ready = false; ax.Done = true; ax.Button = "YOU HAVE IT"; } rows.Add(ax);
                rows.Add(RecipeRow(Book.Find("bench"), me, me, (r, p) => { RaiseBench(at, yaw, true); CloseList(); }));
                rows.Add(RecipeRow(Book.Find("saw"), me, me, (r, p) => { RaiseSaw(at, yaw + 90f, true); CloseList(); }));
            }
            else if (Open == ListOf.Bench)
            {
                foreach (var r in Book.Recipes) if (r.Where == CraftWhere.Bench && Book.IsShown(r) && !(r.Id == "bench2" && Book.IsDone(r)) && rows.Count < MaxRows - 1) rows.Add(RecipeRow(r, BenchAt, BenchOut, null));
                rows.Add(ProcessRow(HammerPlace));
            }
            else if (Open == ListOf.Saw) rows.Add(ProcessRow(SawPlace));
        }

        Canvas NewCanvas(string name, int order)
        {
            var go = new GameObject(name); go.transform.SetParent(transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
            var sc = go.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920f, 1080f); sc.matchWidthOrHeight = 1f; return c;
        }
        bool Over(RectTransform rt, Vector2 screen) => rt && rt.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(rt, screen, null);
        static string Hex(Color c) => ColorUtility.ToHtmlStringRGB(c);
        static RectTransform Tile(Transform parent, string name, Vector2 at, Vector2 size, Color c, out Image img)
        {
            var go = new GameObject(name, typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f); rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(at.x, -at.y); rt.sizeDelta = size; img = go.AddComponent<Image>(); img.color = c; img.raycastTarget = false; return rt;
        }
        static Text Words(Transform parent, Vector2 at, Vector2 size, int px, bool bold, Color c, TextAnchor a = TextAnchor.UpperLeft)
        {
            var go = new GameObject("words", typeof(RectTransform)); var rt = (RectTransform)go.transform; rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f); rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(at.x, -at.y); rt.sizeDelta = size; var t = go.AddComponent<Text>(); t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.fontSize = px; t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.color = c; t.alignment = a; t.supportRichText = true; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; return t;
        }
        const float W = 660f, RowH = 132f;
        void BuildList()
        {
            ListCanvas = NewCanvas("Craft list (CRAFT-WEIGHT-1)", 500);
            var pgo = new GameObject("plate", typeof(RectTransform)); panel = (RectTransform)pgo.transform; panel.SetParent(ListCanvas.transform, false); panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            var bg = pgo.AddComponent<Image>(); bg.color = new Color(0.05f, 0.06f, 0.075f, 0.94f); bg.raycastTarget = false;
            Tile(panel, "top line", Vector2.zero, new Vector2(W, 3f), Amber, out _);
            title = Words(panel, new Vector2(24f, 18f), new Vector2(300f, 34f), 24, true, Ink); note = Words(panel, new Vector2(W - 444f, 24f), new Vector2(420f, 26f), 16, false, Dim, TextAnchor.UpperRight);
            for (int i = 0; i < MaxRows; i++)
            {
                rowRt[i] = Tile(panel, "row", new Vector2(16f, 70f + i * RowH), new Vector2(W - 32f, RowH - 10f), new Color(1f, 1f, 1f, 0.045f), out _);
                rName[i] = Words(rowRt[i], new Vector2(14f, 8f), new Vector2(380f, 28f), 20, true, Ink); rGives[i] = Words(rowRt[i], new Vector2(14f, 34f), new Vector2(430f, 22f), 14, false, Dim);
                rHave[i] = Words(rowRt[i], new Vector2(14f, 58f), new Vector2(110f, 66f), 16, false, Ink, TextAnchor.UpperRight); rCost[i] = Words(rowRt[i], new Vector2(134f, 58f), new Vector2(300f, 66f), 16, false, Ink);
                btn[i] = Tile(rowRt[i], "make", new Vector2(W - 32f - 170f, (RowH - 10f) * 0.5f - 26f), new Vector2(154f, 52f), Amber, out btnBg[i]); rBtn[i] = Words(btn[i], Vector2.zero, new Vector2(154f, 52f), 18, true, Ink, TextAnchor.MiddleCenter);
            }
            foot = Words(panel, Vector2.zero, new Vector2(W, 24f), 15, false, Dim, TextAnchor.UpperCenter); foot.text = "F, Esc or right click closes";
        }
        void ShowList()
        {
            if (!ListCanvas) BuildList(); if (!ListCanvas.gameObject.activeSelf) ListCanvas.gameObject.SetActive(true);
            Fill(); float reach = Book.Reach;
            title.text = Open == ListOf.Hand ? "BY HAND" : Open == ListOf.Bench ? (Book.BenchLevel > 1 ? "THE BENCH, LEVEL " + Book.BenchLevel : "THE BENCH") : "THE SAWING PLACE";
            note.text = Open == ListOf.Hand ? $"uses what lies within {reach:0} m of you" : Open == ListOf.Bench ? $"uses what lies within {reach:0} m, on the ground or the sledge" : $"uses the logs within {SawPlace.Row.Reach(reach):0} m of its dark plate";
            float H = 70f + rows.Count * RowH + 44f; panel.sizeDelta = new Vector2(W, H); ((RectTransform)foot.transform).anchoredPosition = new Vector2(0f, -(H - 34f));
            Vector2 m = Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
            for (int i = 0; i < MaxRows; i++)
            {
                bool on = i < rows.Count; if (rowRt[i].gameObject.activeSelf != on) rowRt[i].gameObject.SetActive(on); if (!on) continue;
                var r = rows[i]; rName[i].text = r.Name; rGives[i].text = r.Gives; string cost = "", have = "";
                foreach (var l in r.Lines) { cost += l.word + "\n"; have += $"<color=#{Hex(r.Done ? Dim : l.met ? Ok : Miss)}>{l.have}</color>\n"; }
                rCost[i].text = cost; rHave[i].text = have;
                btnBg[i].color = r.Ready ? (Over(btn[i], m) ? new Color(0.98f, 0.78f, 0.36f) : Amber) : new Color(1f, 1f, 1f, 0.07f); rBtn[i].color = r.Ready ? new Color(0.08f, 0.07f, 0.05f) : Dim; rBtn[i].text = r.Button;
            }
        }
    }
}
