using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Camp
{
    // BOX-LOOT-1: the boxes out in the world. The places are worked out once on a worker thread (BoxSites); a box has a body only while he is within its kind's near_m.
    // What it holds, its open state and its things are LootBoxes'. Made only while the switch box.loot is on
    public sealed class WorldBoxes : MonoBehaviour
    {
        sealed class Body { public BoxSite Site; public LootBox Box; public Transform Root, T, Lid; public ParticleSystem Steam; public Light Slit, Inner; public float OpenAt = -1f, Hold; public int Begun; }
        Expedition ex; LootBoxes boxes; OneRig one; TerrainOne T; WoodFireRig rig; Task<List<BoxSite>> work; readonly List<Body> all = new List<Body>(); Material mat; float nextLook, scoopT; int reloads; Body aimed;
        public readonly List<string> Note = new List<string>(); public readonly List<BoxSite> Sites = new List<BoxSite>(); public bool Laid { get; private set; } public int Bodies { get; private set; }
        public LootBox BoxOf(int id) => all.Find(b => b.Site.Id == id)?.Box;
        public bool HasBody(int id) => all.Find(b => b.Site.Id == id)?.Root;

        public void Begin(Expedition e, LootBoxes b, OneRig o, TerrainOne t, WoodFireRig r) { ex = e; boxes = b; one = o; T = t; rig = r; FKey.CrossHas.Add(OnCross); fPrev = GE.Survival.Loop.LoopInventory.FClaimed; claim = () => (fPrev != null && fPrev()) || !FPick.On && FKey.Owned; GE.Survival.Loop.LoopInventory.FClaimed = claim;
            // LOOK-AT-1: every shut box in his reach is offered to the one arbiter of F
            FPick.Register(this, to => { if (!Laid || one.Valley == null || !one.Valley.Player) return; var pp = one.Valley.Player.transform.position; foreach (var x in all) if (x.Root && x.OpenAt < 0f && Flat(pp - x.Box.At) <= ex.settings.boxReachM) to.Add(new FPick.Offer { Kind = "buried_box", What = x, Root = x.T }); });
            FPick.Lays["buried_box"] = at =>
            {
                var row = TableReader.Get("box_biomes").Rows[0]; var site = new BoxSite { Id = 990000 + laidForCheck++, Kind = row.Text("box"), Pool = row.Text("pool"), Biome = "laid for the check", At = at };
                var x = new Body { Site = site, Box = Add(site) }; all.Add(x); Make(x);
                return new FPick.Laid { What = x, LookAt = () => x.T ? x.T.position : at, State = () => $"{(x.OpenAt >= 0f ? "open" : "shut")}, {(T.Ground.SnowDepth(at.x, at.z) - ex.settings.boxSize.y >= -0.1f ? "buried" : "dug out")}, begun {x.Begun} | land: snow {T.Ground.SnowDepth(at.x, at.z):0.000}" /* AIM-OUTLINE-2: after " | land" the land's change, not the box's own */, Away = () => { if (x.Root) Drop(x); all.Remove(x); boxes.All.Remove(x.Box); } };
            };
        }
        static int laidForCheck;
        System.Func<bool> fPrev, claim; // ONE-F-1: while a box owns F the bag takes nothing with it
        void OnDestroy() { FKey.CrossHas.Remove(OnCross); if (claim != null && GE.Survival.Loop.LoopInventory.FClaimed == claim) GE.Survival.Loop.LoopInventory.FClaimed = fPrev; Clear(); if (mat) Destroy(mat); }
        bool OnCross(Ray ray, float pad) => aimed != null && FKey.Passes(ray, aimed.Box.At + Vector3.up * ex.settings.boxSize.y * 0.5f, ex.settings.boxSize.x * 0.5f + pad);
        public void Clear() { KeptOld = Renumbered = 0; seenAt = -1; work = null; Laid = false; Sites.Clear(); Note.Clear(); aimed = null; foreach (var b in all) if (b.Root) Destroy(b.Root.gameObject); all.Clear(); Bodies = 0; }
        public void Lay(Vector3 crash)
        {
            System.Func<Vector2, bool> wreck = null;
            if (BoxSites.WorldRules)
            { // BOX-RULES-1: the wreck's own ground and the ground other placing rules hold, in place of the distance from the crash
                var own = Expedition.WreckGround?.Invoke(ex.settings.boxWreckOffM); var others = BoxSites.KeepOff.ToArray();
                wreck = p => { if (own != null && own(p)) return true; foreach (var o in others) if (o(p)) return true; return false; };
            }
            Clear(); var gen = T.Gen; int seed = T.Seed; var at = new Vector2(crash.x, crash.z); IReadOnlyList<TableRow> bi = TableReader.Get("box_biomes").Rows, ki = TableReader.Get("box_kinds").Rows; var note = new List<string>();
            work = Task.Run(() => { var w = System.Diagnostics.Stopwatch.StartNew(); var l = BoxSites.Pick(gen, seed, at, bi, ki, note, wreck); note.Add($"{l.Count} boxes, worked out in {w.ElapsedMilliseconds} ms"); return l; });
            pending = note;
        }
        List<string> pending; int seenAt = -1;
        /// <summary>BOX-RULES-1: boxes of an older save that the land's rules do not lay and that stand again where he knew them</summary>
        public int KeptOld { get; private set; }
        /// <summary>BOX-RULES-1: boxes the land's rules lay at the very place of one he knew: it took the old number, so its open state and its things are the save's</summary>
        public int Renumbered { get; private set; }
        // BOX-RULES-1: the save names every box he has been near or opened, by number and place (LootBoxes). One that the land's rules do not lay stays as the save has it: nothing he has seen goes away or moves.
        // Asked whenever the save brings a page in, so before a body can be made on that ground
        void KeepSeen()
        {
            foreach (var kv in boxes.Seen())
            {
                int id = kv.Key; var at = kv.Value; if (all.Exists(b => b.Site.Id == id)) continue;
                var near = all.Find(b => (new Vector2(b.Site.At.x, b.Site.At.z) - at).sqrMagnitude < 2.25f);
                if (near != null)
                { // the same place under another number: the number of the rule before wins, the save's things hang on it
                    if (id >= BoxSites.LandIdBase || near.Site.Id < BoxSites.LandIdBase) continue;
                    if (near.Root) Drop(near); boxes.Remove(near.Box); var s = near.Site; Debug.Log($"BOXES: box {s.Id} is the save's box {id}: it takes that number"); s.Id = id; near.Site = s; near.Box = Add(s); int i = Sites.FindIndex(q => q.At == s.At); if (i >= 0) Sites[i] = s; Renumbered++; continue;
                }
                if (!BoxSites.Kept(T.Gen, id, at, TableReader.Get("box_biomes").Rows, out var site)) { Debug.LogWarning($"BOXES: the save's box {id} at ({at.x:0}, {at.y:0}) lies on ground with no row in box_biomes.csv: it is not laid"); continue; }
                Sites.Add(site); all.Add(new Body { Site = site, Box = Add(site) }); KeptOld++; Debug.Log($"BOXES: the save's box {id} at ({at.x:0}, {at.y:0}) is not one of the land's rules: it stays where he knew it");
            }
            nextLook = 0f;
        }

        void Update()
        {
            if (!T || !T.Ready || T.Ground == null || one.Valley == null || !one.Valley.Player) return;
            if (work != null && work.IsCompleted)
            {
                var w = work; work = null; if (w.IsFaulted) { Debug.LogError("BOXES: the world's boxes could not be laid: " + w.Exception); return; }
                Note.AddRange(pending); Sites.AddRange(w.Result); foreach (var s in Sites) all.Add(new Body { Site = s, Box = Add(s) }); Laid = true; reloads = boxes.Reloads; Debug.Log("BOXES: in the world: " + string.Join("; ", Note));
            }
            if (!Laid) return;
            if (BoxSites.WorldRules && boxes.SeenChanges != seenAt) { seenAt = boxes.SeenChanges; KeepSeen(); }
            if (boxes.Reloads != reloads) { reloads = boxes.Reloads; foreach (var b in all) if (b.Root) Drop(b); nextLook = Time.time + 0.5f; } // a load: the ground is the save's now, each body is made anew on it
            var p = one.Valley.Player.transform;
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + 0.5f;
                foreach (var b in all)
                {
                    float d = Flat(p.position - b.Site.At), near = TableReader.Get("box_kinds")[b.Site.Kind].Number("near_m"); bool ground = T.Ground.Contains(b.Site.At.x - 5f, b.Site.At.z - 5f) && T.Ground.Contains(b.Site.At.x + 5f, b.Site.At.z + 5f);
                    if (b.Root ? d > near + 20f || !ground : d <= near && ground) { if (b.Root) Drop(b); else Make(b); }
                }
            }
            Keys(p); if (Bodies > 0) BoxParts.LightSteam(one, ex.settings); foreach (var b in all) if (b.Root) Tick(b);
        }
        LootBox Add(BoxSite s) { var z = ex.settings.boxSize; var b = boxes.Add(s.Id, s.Kind, s.Pool, s.At, Mathf.Max(z.x, z.z) * 0.5f + 0.7f, open => Show(s.Id, open)); b.Here = false; return b; }
        /// <summary>Does its body stand with the lid up? (gate: the looks, beside what the save says)</summary>
        public bool LooksOpen(int id) { var b = all.Find(x => x.Site.Id == id); return b != null && b.Root && b.OpenAt >= 0f && b.Lid; }
        void Show(int id, bool open) { var b = all.Find(x => x.Site.Id == id); if (b == null || !b.Root) return; if (open) { b.OpenAt = Mathf.Max(0f, Time.time - 60f); if (!b.Lid) b.Lid = BoxParts.Lid(b.T, mat, out b.Inner); } else { Drop(b); Make(b); } }
        void Drop(Body b) { boxes.Near(b.Box, false); Destroy(b.Root.gameObject); b.Root = null; b.Lid = null; b.OpenAt = -1f; b.Hold = 0f; if (aimed == b) aimed = null; Bodies--; }
        void Make(Body b)
        {
            var s = ex.settings; var g = T.Ground; var at = b.Site.At; at.y = g.SurfaceHeight(at.x, at.z) - g.SnowDepth(at.x, at.z); b.Box.At = at; b.Root = new GameObject($"World box {b.Site.Id} ({b.Site.Biome})").transform; b.Root.SetParent(transform, false); Bodies++;
            if (boxes.HumpDue(b.Box)) BoxParts.Hump(g, at, s); float yaw = LootBoxes.Mix((ulong)(uint)T.Seed << 32 | (uint)b.Site.Id) % 360UL;
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube); box.name = "Buried box"; b.T = box.transform; b.T.SetParent(b.Root, false); b.T.localScale = s.boxSize; b.T.SetPositionAndRotation(at + Vector3.up * (s.boxSize.y * 0.5f - 0.05f), Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(0f, 0f, s.boxTiltDeg));
            if (!mat) { var c = new Color(0.46f, 0.465f, 0.47f); mat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "world box" }; mat.SetColor("_BaseColor", c); mat.SetFloat("_Smoothness", 0.3f); mat.SetFloat("_Metallic", 0.1f); mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor", c * s.boulderLift); }
            box.GetComponent<MeshRenderer>().sharedMaterial = mat; var tip = b.T.TransformPoint(new Vector3(0.5f, 0.5f, 0f)); b.T.position += Vector3.up * (at.y + s.boxSize.y + s.buryM + s.boxOutM - tip.y); // its end out of the hump, dug or not
            b.Steam = BoxParts.Steam(b.Root, b.T.TransformPoint(new Vector3(0.3f, 0.6f, 0f)), s, Mathf.Max(1f, TableReader.Get("box_kinds")[b.Site.Kind].Number("steam_m") / 50f), out b.Slit, s.steamFoot); // 50 m: the first box's wisp is seen from 30 to 60
            boxes.Near(b.Box, true); if (b.Box.Open) Show(b.Site.Id, true);
        }
        void Tick(Body b)
        {
            bool open = b.OpenAt >= 0f; if (open == b.Steam.isEmitting) { if (open) b.Steam.Stop(true, ParticleSystemStopBehavior.StopEmitting); else b.Steam.Play(); }
            var w = one.Snow ? one.Snow.WindToward * (one.Snow.Weather != null ? one.Snow.Weather.WindMs : 0f) : Vector2.zero; BoxParts.Lean(b.Steam, w * ex.settings.steamWindShare); b.Slit.intensity = open ? 0f : ex.settings.slitNightLight * (one.Clock != null ? 1f - one.Clock.Light : 0f);
            if (!open || !b.Lid) return; float t = Time.time - b.OpenAt; b.Lid.parent.localRotation = Quaternion.Euler(0f, 0f, 110f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.4f)));
            if (b.Inner) { b.Inner.intensity = 3f * Mathf.Clamp01(1f - (t - 0.3f) / 2.5f); if (b.Inner.intensity <= 0f) { Destroy(b.Inner.gameObject); b.Inner = null; } }
        }
        // the old buried box's own keys and words (Expedition.OpenBox): F held digs it out, then opens it
        void Keys(Transform p)
        {
            aimed = null; var s = ex.settings; var cam = one.Valley.Camera ? one.Valley.Camera.Cam : Camera.main; if (!cam) return; var cf = cam.transform.forward; cf.y = 0f;
            if (FPick.On && !FKey.CoreOwns) // while a core owns F the arbiter gives nobody the press: the box he aims at, found the old way, says the core's word
            {
                // LOOK-AT-1: the box with the outline is the one F is for; who wins is the arbiter's to say
                var won = FPick.Wins(this) ? FPick.What as Body : null; foreach (var b in all) if (b != won) b.Hold = 0f;
                if (won != null && won.Root && won.OpenAt < 0f) aimed = won;
            }
            else
            {
                foreach (var b in all) { if (!b.Root || b.OpenAt >= 0f || Flat(p.position - b.Box.At) > s.boxReachM) continue; var tc = b.Box.At - cam.transform.position; tc.y = 0f; if (Vector3.Angle(cf, tc) <= s.boxAimDeg) aimed = b; else b.Hold = 0f; }
                if (aimed != null && !FKey.CoreOwns && !BoxParts.OwnsF(cam, p, aimed.Box.At, rig, FPick.Held(this))) { aimed.Hold = 0f; aimed = null; } // ONE-F-1
            }
            if (aimed == null) return; var a = aimed; bool hold = FPick.Held(this) && !FKey.CoreOwns; if (FKey.CoreOwns) { a.Hold = 0f; rig.Say(FKey.CoreWord, 0.3f); return; }
            if (FPick.On && FPick.Down(this)) a.Begun++;
            if (T.Ground.SnowDepth(a.Box.At.x, a.Box.At.z) - s.boxSize.y >= -0.1f)
            {
                a.Hold = 0f; rig.Say(hold ? "digging..." : "a buried box: hold F to dig it out", 0.3f); if (!hold || Time.time < scoopT) return;
                scoopT = Time.time + s.scoopS; FKey.Acted(); WillAct.Did(WillAct.Key.F, this, a); var side = Vector3.Cross(Vector3.up, (a.Box.At - p.position).normalized); ex.ScoopAt(a.Box.At, Random.value < 0.5f ? side : -side); return;
            }
            if (!hold) { a.Hold = 0f; rig.Say("the box: hold F to open it", 0.3f); return; }
            a.Hold += Time.deltaTime; rig.Say("opening...", 0.3f); if (a.Hold < s.boxOpenHoldS) return;
            FKey.Acted(); WillAct.Did(WillAct.Key.F, this, a); a.OpenAt = Time.time; a.Lid = BoxParts.Lid(a.T, mat, out a.Inner); Sfx.Play("stone_clack", a.T.position, 1f, 0.55f); boxes.OpenBox(a.Box);
        }
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    }
}
