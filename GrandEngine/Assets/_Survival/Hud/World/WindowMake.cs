using System.Collections.Generic;
using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.Inventory;
using GE.Survival.Inventory.Make;
using GE.Survival.Loop;
using UnityEngine;

namespace GE.Survival.Hud
{
    // PACK-WINDOW-1 step 5: the game's side of the window's MAKE pane, play.one_window only. It tells Reach what stands in the world (the
    // bench, once built), what lies by it (the crash site's loose metal, cloth and powder), and gives the thing when a make is done, through
    // the game's own calls: the axe into the first free place (as LoopCraft), the head light worn (HeadLamp.Wear), the warm clothes worn
    // (FrozenDead.SetClothes), magazines into the pack (CrashWatchPatrol.AddMags). The window paid at the start; a give that finds no room
    // hands everything back. The bench is not made here: it is built by hand at the hull, as today (building is not in this job).
    public sealed class WindowMake : IWorldNear
    {
        readonly LoopInventory bag;
        readonly System.Func<Transform> him;
        public WindowMake(LoopInventory bag, System.Func<Transform> him) { this.bag = bag; this.him = him; MakersKnown(); LoopCraft.SledgeInWindow = () => MakeBook.ForestRows; Reach.InPack = id => id == "powder_tin" ? CraftSlice.Powder : id; Reach.PartsOf = PartsNow; }

        // today's rule (FrozenDead.ClothPrice): without the coat worn the warm clothes take the no-coat price; the sheet holds both
        static bool NoCoat { get { var fd = FrozenDead.I; return fd && fd.settings && fd.settings.frozen != null && fd.ClothPrice != fd.settings.frozen.scrapsForClothes; } }
        static System.Collections.Generic.List<Part> PartsNow(Recipe k) => k.PartsNoCoat.Count > 0 && NoCoat ? k.PartsNoCoat : WithCoat(k);
        // WORN-BY-HAND-1: the lower price is for a coat in the pack, and that coat is a part like the others
        static System.Collections.Generic.List<Part> WithCoat(Recipe k)
        {
            if (!GE.Survival.Core.WearRule.ByHand || k.Maker != "crash_clothes" || !FrozenDead.CoatForBench || k.Parts.Exists(p => p.Id == FrozenDead.CoatId)) return k.Parts;
            return new System.Collections.Generic.List<Part>(k.Parts) { new Part { Id = FrozenDead.CoatId, N = 1 } };
        }

        // the crash site's three loose kinds, by the row's id
        static int KindOf(string id) => id == CraftSlice.Metal ? 0 : id == CraftSlice.Cloth ? 1 : id == "powder_tin" || id == CraftSlice.Powder ? 2 : -1;
        static readonly string[] Carried = { CraftSlice.Metal, CraftSlice.Cloth, CraftSlice.Powder };

        public IEnumerable<StationAt> Stations()
        {
            var cs = CraftSlice.I;
            if (cs && cs.BenchBuilt) yield return new StationAt { Id = "bench", At = cs.BenchAt };
            // WINDOW-ROWS-1: the loop's built bench is a bench too, so F on it opens the window with its rows in reach (answer 5)
            if (!loopCraft && Time.frameCount >= nextLook) { loopCraft = Object.FindAnyObjectByType<LoopCraft>(); nextLook = Time.frameCount + 60; }
            if (loopCraft && loopCraft.TheBench != null && loopCraft.TheBench.Built) yield return new StationAt { Id = "bench", At = loopCraft.TheBench.At };
        }
        LoopCraft loopCraft; int nextLook;
        public IEnumerable<object> LyingNear(string id, Vector3 at, float r)
        {
            var cs = CraftSlice.I; int kind = KindOf(id); if (!cs || kind < 0) yield break;
            for (int i = 0; i < cs.Pieces.Count; i++) { var p = cs.Pieces[i]; if (!p.Gone && p.Kind == kind && (p.At - at).sqrMagnitude <= r * r) yield return i; }
        }
        public object TakeLying(object piece)
        {
            var cs = CraftSlice.I; if (!cs || !(piece is int i) || i < 0 || i >= cs.Pieces.Count) return null;
            int kind = cs.Pieces[i].Kind; return cs.TakePiece(i) ? Carried[kind] : null; // the pack carries a loose piece as its id, as CraftSlice's own pick-up
        }
        public void DropAtFeet(string id, object thing) => bag.DropThings(new List<object> { thing });

        Vector3 Me { get { var t = him != null ? him() : null; return t ? t.position : Vector3.zero; } } // the walker: WorldPlayer sits on the terrain's root, not on him
        public Reach Ask(MakeBook book) => Reach.Ask(book, bag.Inv, this, Me);

        // FOREST-ROWS-1: the BenchMakes row a recipe's maker cell names, while that row is shown (its switch on); null: none
        static readonly List<GE.Survival.Core.BenchMakes.Row> benchRows = new List<GE.Survival.Core.BenchMakes.Row>();
        // FOREST-ROWS-1: the makers this window knows (its own cases below) and every BenchMakes row shown now; any other row is not listed
        static readonly System.Collections.Generic.HashSet<string> BuiltIn = new System.Collections.Generic.HashSet<string> { "loop_axe", "crash_head_light", "crash_clothes", "crash_ammo", "crash_bench", "pack", "loop_sledge" };
        static void MakersKnown() => MakeBook.MakerKnown = m => !string.IsNullOrEmpty(m) && (BuiltIn.Contains(m) || Bench(m) != null);
        static GE.Survival.Core.BenchMakes.Row Bench(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            GE.Survival.Core.BenchMakes.Shown(benchRows); return benchRows.Find(x => x.Id == id);
        }

        // JOB 3a (forest.rows): the hauler is the one sledge of the haul (LoopHaul), the same he pulls and loads today; made from its row, it
        // stands 1.8 m to his right, turned as he faces, and the old bench's sledge line counts it made
        bool MakeSledge(Vector3 me)
        {
            var h = Object.FindAnyObjectByType<LoopHaul>(); if (!h || h.TheSledge != null) return false;
            var t = him != null ? him() : null; float yaw = t ? t.eulerAngles.y : 0f;
            var at = me + Quaternion.Euler(0f, yaw, 0f) * Vector3.right * 1.8f;
            h.MakeSledge(at, yaw); var c = Object.FindAnyObjectByType<LoopCraft>(); if (c) c.SledgeMade = true;
            LoopSound.Play(LoopSound.SledgeMade, at); return h.TheSledge != null;
        }

        /// <summary>Why the game holds a recipe back though its parts are there, or ""</summary>
        public string HeldBack(Recipe k)
        {
            if (bag.Worn != null && (k.Maker == "crash_head_light" && GE.Survival.Rig.HeadLamp.SwitchOn && GE.Survival.Rig.HeadLamp.I || k.Maker == "crash_clothes" && FrozenDead.I)) return bag.Worn.Has(k.Gives) ? "made already" : ""; // WORN-BY-HAND-1
            switch (k.Maker)
            {
                case "loop_axe": return "";
                case "crash_head_light": { var l = GE.Survival.Rig.HeadLamp.I; return !GE.Survival.Rig.HeadLamp.SwitchOn || !l ? "not in this world" : l.Worn ? "worn already" : ""; }
                case "crash_clothes": return !FrozenDead.I ? "not in this world" : FrozenDead.ClothesOn ? "worn already" : "";
                case "crash_ammo": return CrashWatchPatrol.I ? "" : "not in this world";
                case "crash_bench": return CraftSlice.I && CraftSlice.I.BenchBuilt ? "built already" : "built by hand at the hull, as today";
                case "pack": return ""; // FOREST-ROWS-1: a thing that only goes into the pack (no room: Give hands everything back)
                case "loop_sledge": { var h = Object.FindAnyObjectByType<LoopHaul>(); return !h ? "not in this world" : h.TheSledge != null ? "made already" : ""; } // JOB 3a: the one sledge
                default: { var b = Bench(k.Maker); return b == null ? "no maker for it yet" : b.Done() ? "made already" : b.Blocked() ?? ""; } // a BenchMakes row (home's code)
            }
        }

        /// <summary>A make is done: the game gives the thing. False: it could not (everything was handed back)</summary>
        public bool Give(MakeQueue.Job j)
        {
            var k = j.Recipe; bool ok = false; var me = Me;
            bool toPack = bag.Worn != null && (k.Maker == "crash_head_light" || k.Maker == "crash_clothes"); // WORN-BY-HAND-1: into the pack; no room: handed back, as the other makes
            if (toPack) ok = !bag.Worn.Has(k.Gives) && (k.Maker == "crash_head_light" ? bag.Worn.Gear.IntoBar(k.Gives, k.Gives) : bag.Worn.Gear.IntoPack(k.Gives, k.Gives)) >= 0; // WEAR-BAR-FIRST: the head light to the bar first
            else switch (k.Maker)
            {
                case "loop_axe":
                    for (int n = 0; n < Mathf.Max(1, k.GivesN); n++) ok = bag.Inv.Add("axe", LoopCraft.NewAxe()) >= 0 || ok;
                    if (ok) { var c = Object.FindAnyObjectByType<LoopCraft>(); if (c) c.AxesMade++; LoopSound.Play(LoopSound.CraftAxe, me); }
                    break;
                case "crash_head_light": { var l = GE.Survival.Rig.HeadLamp.I; if (l && !l.Worn) { l.Wear(); ok = true; } break; }
                case "crash_clothes": if (FrozenDead.I && !FrozenDead.ClothesOn) { FrozenDead.I.SetClothes(true); ok = true; } break;
                case "crash_ammo": ok = CrashWatchPatrol.I && CrashWatchPatrol.I.AddMags(Mathf.Max(1, k.GivesN)) > 0; break;
                case "pack":
                {
                    var added = new List<object>();
                    for (int n = 0; n < Mathf.Max(1, k.GivesN); n++) { object t = k.Gives; if (bag.Inv.Add(k.Gives, t) < 0) break; added.Add(t); }
                    ok = added.Count == Mathf.Max(1, k.GivesN); if (!ok) foreach (var t in added) bag.Inv.Remove(t); // all or nothing
                    break;
                }
                case "loop_sledge": ok = MakeSledge(me); break;
                default: { var b = Bench(k.Maker); if (b != null && !b.Done() && string.IsNullOrEmpty(b.Blocked()) && b.Made != null) { b.Made(); ok = true; } break; }
            }
            if (!ok) { j.Paid.GiveBack(bag.Inv, this); return false; }
            j.Paid.Things.Clear(); // spent
            PlayLog.Note($"{k.Id} made in the window"); return true;
        }
    }
}
