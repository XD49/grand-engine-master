using System.Collections.Generic;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop
{
    // LOOP-E (first loop, step E; Lead 12-17). Sits beside LoopRig and LoopInventory on the fire rig object.
    //   the stones: a frozen stream stand-in (a grey ice band) streamFromM from the fire, crosswind, with edge rocks on its water line,
    //     cobbles on its bar and reed tufts beside it, set by hand through ItemsRig (this land is not TerrainOne);
    //   the flake: F on an edge rock with a cobble in the inventory strikes one flake off (flakesPerRock a rock; the cobble is kept);
    //   by hand (the B pack screen): the AXE (axeSticks sticks + axeFlakes flakes, no binding: it lands on the first free bar place) and
    //     the BENCH (a ghost at the aim point, F sets it; benchPieces pieces of thin dead wood carried to it in the hands, F on it with
    //     one in the hand sets each; fixed where built);
    //   the axe in the kit: the axe is an inventory thing; while it is in the inventory the kit has "axe" (a per-run copy of the night
    //     settings, never the asset). The dig rig keeps its keys off (they clash with the bar); with the axe the thing in the hand, the
    //     left mouse is passed to it and WoodAxe chops by its own numbers. A burnt tree with the axe falls in burntAxeStrikes;
    //   F on the built bench: the next tier only, the SLEDGE (logs + cord): a sign, it cannot be made in E;
    //   death drops the rest of the inventory as a grey bundle (F takes it back); R resets the stones, the bench and the bundles.
    [DefaultExecutionOrder(9500)]
    public sealed class LoopCraft : MonoBehaviour, ICutGuide
    {
        // the bench ghost guides the axe's cut ring (CUT-1b's ghost hook): pieces benchPieceLenM long, thick enough
        void OnEnable() { if (!WoodAxe.Guides.Contains(this)) WoodAxe.Guides.Add(this); }
        void OnDisable() => WoodAxe.Guides.Remove(this);
        public void Needed(Vector3 near, float radiusM, List<NeededPiece> into)
        {
            var b = TheBench; if (b == null || b.Built || PlacingBench || !settings) return;
            if (Vector3.Distance(Flat(near), Flat(b.At)) > radiusM) return;
            into.Add(new NeededPiece(settings.benchPieceLenM, settings.benchPieceCm.x));
        }
        public LoopSettings settings;
        public ItemsRig Items { get; private set; }
        public Transform Stream { get; private set; }
        public Vector3 StreamAt { get; private set; }
        public int FlakesStruck, AxesMade, BenchFills;
        public bool AxeInHand => inv && inv.Inv != null && inv.Inv.Selected >= 0 && inv.Inv.Slots[inv.Inv.Selected].Id == "axe";
        [System.NonSerialized] public bool GateChop;          // the gate holds the chop instead of the mouse
        public string Hint { get; private set; } = "";         // a help-line note (Lead: "needs a hammer stone" in the help line, no popup)
        public readonly Dictionary<string, int> RockLeft = new Dictionary<string, int>();

        WoodFireRig rig; LoopRig loop; LoopInventory inv; NightScene ns; OneRig one; WoodAxe axe;
        int plantedFor = int.MinValue; bool copied; float hintUntil;

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); loop = GetComponent<LoopRig>(); inv = GetComponent<LoopInventory>(); ns = GetComponent<NightScene>(); axe = GetComponent<WoodAxe>(); one = FindAnyObjectByType<OneRig>(); }
            if (!settings || !rig || !rig.Ready || !inv || inv.Inv == null || !ns || !axe || one == null || one.Valley == null || one.Valley.Player == null) return;
            if (!copied && ns.settings) { ns.settings = Instantiate(ns.settings); ns.settings.name += " (this run)"; copied = true; } // the kit changes in play: never the asset
            if (!Items) Items = FindAnyObjectByType<ItemsRig>();
            Plant();
            Kit();
            Chop();
            if (Time.time > hintUntil) Hint = "";
            FreeForList();
            if (ListShown && (TheBench == null || Vector3.Distance(Flat(one.Valley.Player.transform.position), Flat(TheBench.At)) > settings.benchReachM + 1.5f)) ListShown = false; // walked off: the list goes
            Placing();
        }

        // ---------------- the stones ----------------
        // the start and each R, after the run's state is reset (and, with streamStandIn on, the stand-in stones laid). With
        // streamStandIn off a host that lays its own by-hand stones hooks here: a stone picked up was destroyed (ItemsRig.Pick), so
        // the host lays its set again (its own ClearByHand-and-SetByHand of what it owns, or SetByHand of the missing ones). The edge
        // rocks are back at flakesPerRock by themselves (RockLeft is cleared, keyed on the rock's Key: same id and member = same key).
        public event System.Action<LoopCraft> Replanted;
        void Plant()
        {
            if (!Items || axe.Trees.Count == 0 || ns.Restarts == plantedFor) return;
            plantedFor = ns.Restarts; // the start and each R: the stones laid again (not keyed on the forest's trees: felling one changes that list)
            // streamStandIn off (Coder 4's river-land camp lays its stones on the real bank by SetByHand): the run's state is reset
            // (taken, the rocks' flakes, the bench, the bundles) but the by-hand stones are the host's: not cleared, none laid here.
            // Replanted fires after the reset, at the start and on each R: the host lays its stones again there (see Replanted).
            if (!settings.streamStandIn)
            {
                Items.Taken.Clear(); RockLeft.Clear(); ClearBench(); inv.ClearBundles(); if (Stream) Destroy(Stream.gameObject);
                Replanted?.Invoke(this); return;
            }
            Items.ClearByHand(); Items.Taken.Clear(); RockLeft.Clear(); ClearBench(); inv.ClearBundles();
            if (Stream) Destroy(Stream.gameObject);
            var up = ns.Upwind.sqrMagnitude > 0.01f ? ns.Upwind.normalized : Vector3.forward; var across = Vector3.Cross(Vector3.up, up).normalized;
            var g = one.Valley.Ground; var c = ns.Camp + across * settings.streamFromM; c.y = g.SurfaceHeight(c.x, c.z); StreamAt = c;
            // the ice: a thin grey-blue band along the wind (no art: a stand-in for Coder 4's water)
            var ice = GameObject.CreatePrimitive(PrimitiveType.Cube); ice.name = "Frozen stream (LOOP-E stand-in)"; Destroy(ice.GetComponent<Collider>());
            ice.transform.position = c + Vector3.up * 0.03f; ice.transform.rotation = Quaternion.LookRotation(up, Vector3.up);
            ice.transform.localScale = new Vector3(settings.streamSize.y, 0.06f, settings.streamSize.x);
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "ice (stand-in)" }; m.SetColor("_BaseColor", new Color(0.55f, 0.62f, 0.68f)); m.SetFloat("_Smoothness", 0.7f);
            ice.GetComponent<MeshRenderer>().sharedMaterial = m; Stream = ice.transform;
            var rng = new System.Random(ns.Settings ? ns.Settings.seed * 13 + 5 : 13);
            float R() => (float)rng.NextDouble() * 2f - 1f;
            float half = settings.streamSize.y * 0.5f, len = settings.streamSize.x;
            Vector3 On(float along, float off) { var p = c + up * along + across * off; p.y = g.SurfaceHeight(p.x, p.z); return p; }
            // the near bank (the fire's side) is -across: the bar and the rocks on it, the reeds a little back
            for (int i = 0; i < settings.edgeRocks; i++) Items.SetByHand("edge_rock", On((i + 0.5f) / settings.edgeRocks * len * 0.6f - len * 0.3f, -half + 0.2f), 360f * (float)rng.NextDouble(), i);
            for (int i = 0; i < settings.cobbles; i++) Items.SetByHand("cobble", On(R() * len * 0.2f, -half - 0.8f - 1.2f * (float)rng.NextDouble()), 360f * (float)rng.NextDouble(), i);
            for (int i = 0; i < settings.reedTufts; i++) Items.SetByHand("reeds", On(R() * len * 0.3f, -half - 3.5f - 2f * (float)rng.NextDouble()), 360f * (float)rng.NextDouble(), i);
            Debug.Log($"LOOP-E the stream: {Vector3.Distance(Flat(c), Flat(ns.Camp)):0} m from the fire, {settings.edgeRocks} edge rocks, {settings.cobbles} cobbles, {settings.reedTufts} reed tufts");
            Replanted?.Invoke(this);
        }

        // F on an edge rock: aimed, in reach (the items' own reach)
        public ItemThing RockAimed(out float cost)
        {
            cost = float.MaxValue; if (!Items) return null;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return null;
            var f = cam.transform.forward;
            return Items.Aimed("edge_rock", new Vector2(f.x, f.z).normalized, Flat2(cam.transform.position), Flat2(one.Valley.Player.transform.position), Items.reachM + 0.6f, out cost);
        }
        public int LeftOn(ItemThing rock) => RockLeft.TryGetValue(rock.Key, out var n) ? n : settings.flakesPerRock;
        public bool Strike(ItemThing rock)
        {
            if (!rock) return false;
            if (inv.Inv.CountOf("cobble") <= 0) { Note("edge rock: needs a hammer stone (a cobble from the bar)"); return false; }
            int left = LeftOn(rock); if (left <= 0) { Note("edge rock: no good edge left"); return false; }
            if (!inv.Inv.HasRoom("flake")) { Note("the inventory is full"); return false; }
            inv.Inv.Add("flake", "flake"); RockLeft[rock.Key] = left - 1; FlakesStruck++;
            Note($"struck a flake ({left - 1} more on this rock)"); Debug.Log($"LOOP-E flake struck: {inv.Inv.CountOf("flake")} flakes, {left - 1} left on the rock");
            return true;
        }
        public void Note(string s, float sec = 4f) { if (s != Hint && rig) rig.Say(s, 2.5f); Hint = s; hintUntil = Time.time + sec; } // AUDIT 12-17 (Lead): the note on the top line too, not only the help line

        // ---------------- by hand ----------------
        public bool CanAxe => inv.Inv.CountOf("stick") >= settings.axeSticks && inv.Inv.CountOf("flake") >= settings.axeFlakes;
        public string AxeNeeds => $"{settings.axeSticks} stick ({inv.Inv.CountOf("stick")})  +  {settings.axeFlakes} flake ({inv.Inv.CountOf("flake")})";
        public bool MakeAxe()
        {
            if (!CanAxe) { Note("the axe needs " + AxeNeeds); return false; }
            for (int i = 0; i < settings.axeSticks; i++) inv.TakeOne("stick");
            for (int i = 0; i < settings.axeFlakes; i++) inv.TakeOne("flake");
            int at = inv.Inv.Add("axe", "axe"); // the first free bar place (the bar fills first)
            if (at < 0) { Note("no place for the axe"); return false; }
            AxesMade++; Note($"made an axe: place {(at < inv.Inv.BarSlots ? ((at + 1) % 10).ToString() : "in the pack")}"); Debug.Log($"LOOP-E axe made, place {at + 1}");
            return true;
        }

        void Kit()
        {
            var kit = ns.settings.startKit; bool has = inv.Inv.CountOf("axe") > 0;
            if (has && !kit.Contains("axe")) kit.Add("axe"); else if (!has && kit.Contains("axe")) kit.Remove("axe");
        }

        // the axe in the hand: the left mouse to the dig rig (its own keys stay off: they clash with the bar and the pack)
        readonly Dictionary<WoodAxe.Standing, int> burntHits = new Dictionary<WoodAxe.Standing, int>();
        readonly Dictionary<WoodAxe.Standing, int> burntSeen = new Dictionary<WoodAxe.Standing, int>();
        void Chop()
        {
            var dig = one.Dig; if (!dig) return;
            dig.UseInput = false;
            if (AxeInHand)
            {
                if (dig.Tool != Dig2Tool.Axe) dig.SelectTool(Dig2Tool.Axe);
                bool mouse = Mouse.current != null && Mouse.current.leftButton.isPressed && Cursor.lockState == CursorLockMode.Locked && !inv.PackShown && !PlacingBench;
                dig.Hold = (GateChop || mouse) && !dig.Stowed;
            }
            else { dig.Hold = false; dig.Stowed = true; }
            // a burnt tree with the axe: burntAxeStrikes (the axe's own count is for sound wood)
            foreach (var t in axe.Trees)
            {
                if (!t.Burnt || t.Falling) continue;
                if (!burntSeen.TryGetValue(t, out var seen)) seen = 0;
                if (t.Swings > seen)
                {
                    int h = (burntHits.TryGetValue(t, out var k) ? k : 0) + 1; burntHits[t] = h;
                    int n = Mathf.Max(1, settings.burntAxeStrikes);
                    t.Swings = h >= n ? t.Need : Mathf.Min(t.Need - 1, Mathf.FloorToInt((float)h * (t.Need - 1) / Mathf.Max(1, n - 1)));
                    if (h >= n && !t.Falling) { axe.GateTree = t; t.Swings = t.Need - 1; axe.Hit(t.At + Vector3.up); axe.GateTree = null; }
                }
                burntSeen[t] = t.Swings;
            }
        }

        // ---------------- the bench ----------------
        public sealed class Bench { public Vector3 At; public float Yaw; public int Filled; public bool Built; public Transform Root, Ghost, Seat; public readonly List<Transform> Laid = new List<Transform>(); }
        public Bench TheBench { get; private set; }
        public bool PlacingBench { get; private set; }
        const string PlaceNote = "left mouse or F: set the bench here"; int placedFrom;
        public bool ListShown;
        Material ghostMat, woodMat;

        public void StartBench()
        {
            if (TheBench != null && TheBench.Built) { Note("the bench is built"); return; }
            if (TheBench != null) { Note("the bench ghost is set: carry thin dead wood to it"); return; }
            PlacingBench = true; placedFrom = Time.frameCount; Note(PlaceNote, 1f);
        }
        void Placing()
        {
            if (!PlacingBench) return;
            Note(PlaceNote, 0.5f); // on screen the whole time the ghost is up (Lead 12-17)
            // a left click sets it too (director 12-17), not the click on the BENCH row that started it
            if (TheBench != null && Time.frameCount > placedFrom + 1 && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !inv.PackShown) { SetBench(); return; }
            var pl = one.Valley.Player.transform; var fwd = Flat(pl.forward).normalized; if (fwd.sqrMagnitude < 0.5f) fwd = Vector3.forward;
            var at = pl.position + fwd * settings.benchPlaceM; at.y = one.Valley.Ground.SurfaceHeight(at.x, at.z);
            if (TheBench == null) TheBench = MakeBench();
            TheBench.At = at; TheBench.Yaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg; Pose(TheBench);
        }
        public void SetBench() { if (!PlacingBench) return; PlacingBench = false; Note($"the bench: carry {settings.benchPieces} pieces of thin dead wood to it (F on it)", 6f); Debug.Log($"LOOP-E bench ghost set at {TheBench.At}"); }

        Bench MakeBench()
        {
            if (!ghostMat)
            {
                ghostMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "bench ghost" };
                ghostMat.SetFloat("_Surface", 1f); ghostMat.SetFloat("_Blend", 0f); ghostMat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); ghostMat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                ghostMat.SetInt("_ZWrite", 0); ghostMat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); ghostMat.renderQueue = 3000; ghostMat.SetColor("_BaseColor", new Color(0.85f, 0.85f, 0.85f, 0.3f));
                woodMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "bench wood (grey)" }; woodMat.SetColor("_BaseColor", new Color(0.36f, 0.33f, 0.3f)); woodMat.SetFloat("_Smoothness", 0.1f);
            }
            var b = new Bench { Root = new GameObject("Bench (LOOP-E)").transform };
            b.Ghost = Part(b.Root, PrimitiveType.Cube, new Vector3(0f, 0.25f, 0f), new Vector3(1.6f, 0.5f, 0.55f), ghostMat).transform;
            return b;
        }
        static GameObject Part(Transform parent, PrimitiveType t, Vector3 local, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); var col = g.GetComponent<Collider>(); if (col) Destroy(col);
            g.transform.SetParent(parent, false); g.transform.localPosition = local; g.transform.localScale = scale; g.GetComponent<MeshRenderer>().sharedMaterial = m; return g;
        }
        void Pose(Bench b) { b.Root.SetPositionAndRotation(b.At, Quaternion.Euler(0f, b.Yaw, 0f)); }

        // F on the bench: in reach and looked at (a cone round its middle)
        public bool BenchAimed()
        {
            if (TheBench == null || PlacingBench) return false;
            var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return false;
            var me = one.Valley.Player.transform.position; var mid = TheBench.At + Vector3.up * 0.35f;
            if (Vector3.Distance(Flat(me), Flat(mid)) > settings.benchReachM) return false;
            return Vector3.Angle(cam.transform.forward, mid - cam.transform.position) < 22f;
        }
        public bool BenchPiece(WoodPiece p, out string why)
        {
            why = "";
            if (p == null) { why = $"the bench needs thin dead wood carried to it ({TheBench.Filled} / {settings.benchPieces})"; return false; }
            if (p.AnyHot) { why = "not burning wood"; return false; }
            if (loop && loop.BurntIds.Contains(p.Id)) { why = "burnt wood is too brittle for the bench: thin DEAD wood"; return false; }
            if (p.Cm < settings.benchPieceCm.x || p.Cm > settings.benchPieceCm.y) { why = $"the bench takes wood {settings.benchPieceCm.x:0}-{settings.benchPieceCm.y:0} cm thick (this: {p.Cm:0} cm)"; return false; }
            if (p.Len < settings.benchPieceMinLenM) { why = $"too short for the bench (at least {settings.benchPieceMinLenM:0.0} m)"; return false; }
            return true;
        }
        // F on the bench: a piece from the hands into it; built: the list
        public void UseBench()
        {
            var b = TheBench;
            if (ListShown) { ListShown = false; return; }
            if (b.Built) { ListShown = !ListShown; return; }
            WoodPiece p = rig.Live ?? (rig.Hands.Count > 0 ? rig.Hands[rig.Hands.Count - 1] : null);
            if (!BenchPiece(p, out var why)) { Note(why); return; }
            if (p == rig.Live) rig.PutAway(p); else { rig.Hands.Remove(p); p.Held = false; }
            rig.W.Pieces.Remove(p);
            // laid on it: a grey rod across the seat, one a piece
            float x = Mathf.Lerp(-0.6f, 0.6f, settings.benchPieces > 1 ? b.Filled / (settings.benchPieces - 1f) : 0.5f);
            var rod = Part(b.Root, PrimitiveType.Cylinder, new Vector3(x * 0.95f, 0.06f + 0.1f * (b.Filled % 2), 0f), new Vector3(Mathf.Clamp(p.Cm * 0.01f, 0.05f, 0.14f), 0.28f, Mathf.Clamp(p.Cm * 0.01f, 0.05f, 0.14f)), woodMat);
            rod.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); b.Laid.Add(rod.transform);
            b.Filled++; BenchFills++;
            if (b.Filled >= settings.benchPieces) { Build(b); return; }
            Note($"the bench: {b.Filled} / {settings.benchPieces}");
        }
        void Build(Bench b)
        {
            b.Built = true; foreach (var t in b.Laid) if (t) Destroy(t.gameObject); b.Laid.Clear(); if (b.Ghost) Destroy(b.Ghost.gameObject);
            b.Seat = Part(b.Root, PrimitiveType.Cube, new Vector3(0f, 0.45f, 0f), new Vector3(1.6f, 0.1f, 0.5f), woodMat).transform;
            Part(b.Root, PrimitiveType.Cube, new Vector3(-0.65f, 0.2f, 0f), new Vector3(0.12f, 0.4f, 0.45f), woodMat); Part(b.Root, PrimitiveType.Cube, new Vector3(0.65f, 0.2f, 0f), new Vector3(0.12f, 0.4f, 0.45f), woodMat);
            Note("the bench is built: F on it shows what it can make next", 6f); Debug.Log("LOOP-E bench built");
        }
        void ClearBench() { if (TheBench != null && TheBench.Root) Destroy(TheBench.Root.gameObject); TheBench = null; PlacingBench = false; ListShown = false; SledgeMade = false; if (Haul) Haul.ClearSledge(); }

        // the bench's list: the next tier only. LOOP-F: the sledge turns live with its logs by the bench and the cord; then nothing more yet
        public bool SledgeMade;
        LoopHaul Haul => haulC ? haulC : (haulC = GetComponent<LoopHaul>()); LoopHaul haulC;
        public List<WoodPiece> LogsByBench()
        {
            var l = new List<WoodPiece>(); if (TheBench == null || !Haul) return l;
            foreach (var p in rig.W.Pieces) if (!p.Held && !p.Carried && Haul.IsLog(p) && Vector3.Distance(Flat(p.Mid), Flat(TheBench.At)) <= settings.benchLogReachM) l.Add(p);
            l.Sort((a, b) => Vector3.Distance(a.Mid, TheBench.At).CompareTo(Vector3.Distance(b.Mid, TheBench.At))); return l;
        }
        public bool SledgeReady => TheBench != null && TheBench.Built && !SledgeMade && Haul && LogsByBench().Count >= settings.sledgeLogs && inv.Inv.CountOf("reeds") >= settings.sledgeCord;
        public string BenchList()
        {
            if (SledgeMade) return "THE BENCH: next\n\nnothing more yet\n\nF closes";
            int logs = LogsByBench().Count, cord = inv.Inv.CountOf("reeds");
            return $"THE BENCH: next\n\nSLEDGE\n   big-wood logs by the bench   {logs} / {settings.sledgeLogs}\n   cord (reeds)   {cord} / {settings.sledgeCord}\n\n" +
                (SledgeReady ? "READY: click here to make it" : "fell a big tree with the axe, cut logs, bring them here") + "\n\nF closes";
        }
        public bool MakeSledge()
        {
            if (!SledgeReady) { Note("the sledge needs " + settings.sledgeLogs + " logs by the bench and " + settings.sledgeCord + " reeds"); return false; }
            var logs = LogsByBench(); for (int i = 0; i < settings.sledgeLogs; i++) rig.W.Pieces.Remove(logs[i]); // used up
            for (int i = 0; i < settings.sledgeCord; i++) inv.TakeOne("reeds");
            var side = Quaternion.Euler(0f, TheBench.Yaw, 0f) * Vector3.right; var at = TheBench.At + side * 1.8f;
            Haul.MakeSledge(at, TheBench.Yaw); SledgeMade = true;
            Note("made the sledge: beside the bench. F on its front: the rope", 6f); Debug.Log($"LOOP-F sledge made at {at}");
            return true;
        }
        bool listFreed;
        void FreeForList()
        {
            bool want = ListShown && SledgeReady;
            if (want && !listFreed) { listFreed = true; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
            else if (!want && listFreed) { listFreed = false; if (!inv.PackShown) { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; } }
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector2 Flat2(Vector3 v) => new Vector2(v.x, v.z);
    }
}
