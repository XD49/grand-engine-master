using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;

namespace GE.Survival.Craft
{
    // CRAFT-WEIGHT-1 (Lead 12-29). Crafting by weight: bulk (log, rock, ore, metal, plank, plate) in kilos, loot (stick, cloth, coat, powder) in counts.
    // Crafting ASKS the stock and never reads a piece: hauling (Coder 6) answers these calls for the ground, piles and the sledge.
    public interface ICraftStock
    {
        float KgNear(string material, Vector3 at, float r);
        int PiecesNear(string material, Vector3 at, float r);
        int CountNear(string item, Vector3 at, float r);
        float TakeKg(string material, float kg, Vector3 at, float r);   // whole pieces, nearest first, at least kg; too little there = takes nothing, 0
        int TakeCount(string item, int n, Vector3 at, float r);          // all or nothing
        void Put(string material, float kg, Vector3 at);                 // one bulk piece of that weight lying there
        void PutItem(string item, int n, Vector3 at);                    // n counted items lying there, picked up like any loot
    }

    public sealed class CraftLine
    {
        public string Id, Word; public bool Bulk, Tool; public float Need; // Tool: must be there, is not used up
        public CraftLine(string id, string word, bool bulk, float need, bool tool = false) { Id = id; Word = word; Bulk = bulk; Need = need; Tool = tool; }
    }

    // Elsewhere: on the approved list, but made by another owner's mechanic; only its costs and its key live here, and no list of mine offers it
    public enum CraftWhere { Hand, Bench, Elsewhere }

    public sealed class CraftRecipe
    {
        // Key: what must first have lain within the bench's reach for the recipe to appear: a material, a counted item, or a big hauled THING (a stolen machine)
        // Out: a bench recipe gives a counted item at the bench's output point, which he (or later a machine) picks up; null = the world makes the thing (axe, bench, a place, a level)
        public string Id, Name, Key, Out; public int OutN = 1; public CraftWhere Where; public int Level = 1, Ring = 1; public readonly List<CraftLine> Lines = new List<CraftLine>();
        public CraftRecipe Line(string id, string word, bool bulk, float need) { if (need > 0f) Lines.Add(new CraftLine(id, word, bulk, need)); return this; }
        public CraftRecipe InRing(int ring) { Ring = ring; return this; }
        public CraftRecipe Needs(string id, string word) { Lines.Add(new CraftLine(id, word, false, 1f, true)); return this; }
        public CraftRecipe Gives(string item, int n = 1) { Out = item; OutN = n; return this; }
    }

    [System.Serializable] public sealed class CraftSaved { public int level = 1; public List<string> seen = new List<string>(); public List<string> made = new List<string>(); }

    public sealed class CraftBook
    {
        public readonly List<CraftRecipe> Recipes = new List<CraftRecipe>(); public readonly ICraftStock Stock;
        public int BenchLevel { get; private set; } = 1; readonly HashSet<string> seen = new HashSet<string>(), made = new HashSet<string>();
        public float Reach => CraftNumbers.Get("craftw.reach_m");
        public System.Action<CraftRecipe> Shown;         // a hidden recipe has just appeared: the sign, seen and heard
        public System.Action<int> LevelRaised;           // the bench has a new level
        public System.Action<CraftRecipe, Vector3> Made; // what the thing is and does is the world's business (the axe in the pack, the bench standing)

        public CraftBook(ICraftStock stock) { Stock = stock; Build(); }

        static float N(string n) => CraftNumbers.Get(n);
        public void Build()
        {
            // the approved tier 1 list (director 12-29): ring 1 at the wreck, ring 2 the forest by day, ring 3 beyond. Costs are stand-ins in numbers.csv
            Recipes.Clear();
            Add("fire", "Fire", CraftWhere.Elsewhere, 1, null); // its cost is the fire rule's own
            Add("axe", "Axe", CraftWhere.Hand, 1, null).Line("stick", "stick", false, N("craftw.axe.stick_n")).Line("cobble", "hand rock", false, N("craftw.axe.hand_rock_n"));
            Add("bench", "Bench", CraftWhere.Hand, 1, null).Line("log", "logs", true, N("craftw.bench.log_kg")).Line("metal", "scrap metal", true, N("craftw.bench.metal_kg"));
            Add("saw", "Sawing place", CraftWhere.Hand, 1, null).Needs("axe", "axe").Line("log", "logs", true, N("craftw.saw.log_kg")).Line("metal", "scrap metal", true, N("craftw.saw.metal_kg")).InRing(2);
            Add("clothes", "Warm clothes", CraftWhere.Bench, 1, "cloth").Line("coat", "the dead man's coat", false, N("craftw.clothes.coat_n")).Line("cloth", "cloth", false, N("craftw.clothes.cloth_n")).Gives("clothes");
            Add("ammo", "Rifle ammo", CraftWhere.Bench, 1, "powder").Line("powder", "powder tin", false, N("craftw.ammo.powder_n")).Line("plate", "plate", true, N("craftw.ammo.plate_kg")).Gives("ammo_box").InRing(2);
            Add("bench2", "Bench, level 2", CraftWhere.Bench, 1, "plank").Line("plank", "planks", true, N("craftw.bench2.plank_kg")).InRing(2);
            Add("flashbang", "Flashbang", CraftWhere.Bench, 2, "core").Line("core", "core", false, N("craftw.flashbang.core_n")).Gives("flashbang", Mathf.RoundToInt(N("craftw.flashbang.gives_n"))).InRing(3);
            Add("pickaxe", "Pickaxe", CraftWhere.Bench, 2, "machine_part").Line("machine_part", "machine part", false, N("craftw.pickaxe.part_n")).Gives("pickaxe").InRing(3);
            Add("binoculars", "Binoculars", CraftWhere.Bench, 2, "glass").Line("glass", "glass", false, N("craftw.binoculars.glass_n")).Line("plate", "plate", true, N("craftw.binoculars.plate_kg")).Gives("binoculars").InRing(3);
            Add("rockring", "Rock ring", CraftWhere.Elsewhere, 1, "rock").Line("rock", "rock", true, N("craftw.rockring.rock_kg"));
            Add("hotfood", "Hot food", CraftWhere.Elsewhere, 1, "tin_can").Line("tin_can", "tin can", false, N("craftw.hotfood.can_n"));
            Add("sledge", "Sledge", CraftWhere.Elsewhere, 1, "log").Line("log", "logs", true, N("craftw.sledge.log_kg")).Line("stick", "sticks", false, N("craftw.sledge.stick_n")).InRing(2);
            Add("shelter", "Shelter", CraftWhere.Elsewhere, 1, "plank").Line("log", "logs", true, N("craftw.shelter.log_kg")).Line("stick", "sticks", false, N("craftw.shelter.stick_n")).Line("plank", "planks", true, N("craftw.shelter.plank_kg")).InRing(2);
        }
        public CraftRecipe Add(string id, string name, CraftWhere w, int level, string key) { var r = new CraftRecipe { Id = id, Name = name, Where = w, Level = level, Key = key }; Recipes.Add(r); return r; }
        public CraftRecipe Find(string id) => Recipes.Find(r => r.Id == id);

        // ---- what he has: within reach of the point, on the ground or on the sledge; counted loot in the pack counts too (the world adds it in the stock)
        public float Have(CraftLine l, Vector3 at) => l.Bulk ? Stock.KgNear(l.Id, at, Reach) : Stock.CountNear(l.Id, at, Reach);
        public bool Enough(CraftLine l, Vector3 at) => Have(l, at) + 1e-4f >= l.Need;
        // "22 / 30 kg logs", "3 / 4 cloth"
        public string Text(CraftLine l, Vector3 at) { float h = Have(l, at); if (l.Tool) return h >= 1f ? $"has the {l.Word}" : $"no {l.Word}"; return l.Bulk ? $"{Kg(h)} / {Kg(l.Need)} kg {l.Word}" : $"{Mathf.RoundToInt(h)} / {Mathf.RoundToInt(l.Need)} {l.Word}"; }
        public static string Kg(float kg) => Mathf.Abs(kg - Mathf.Round(kg)) < 0.05f ? Mathf.RoundToInt(kg).ToString() : kg.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);

        // ---- unlocks: a bench recipe is hidden until its key material has first lain within the bench's reach
        public bool IsShown(CraftRecipe r) => r.Where == CraftWhere.Hand || (r.Level <= BenchLevel && (r.Key == null || seen.Contains(r.Key))) ;
        public bool IsDone(CraftRecipe r) => made.Contains(r.Id);
        public bool SeenMaterial(string id) => seen.Contains(id);
        // called about once a second with the bench's place: returns how many recipes appeared
        public int Look(Vector3 bench)
        {
            int n = 0;
            foreach (var r in Recipes)
            {
                if (r.Where != CraftWhere.Bench || r.Key == null || seen.Contains(r.Key)) continue;
                bool here = Stock.KgNear(r.Key, bench, Reach) > 0f || Stock.CountNear(r.Key, bench, Reach) > 0; if (!here) continue;
                seen.Add(r.Key); foreach (var q in Recipes) if (q.Where == CraftWhere.Bench && q.Key == r.Key && q.Level <= BenchLevel) { n++; Shown?.Invoke(q); }
            }
            return n;
        }

        // ---- making: enough of every line, then take every line, then the thing is made
        public bool CanMake(CraftRecipe r, Vector3 at, out string why)
        {
            why = "";
            if (r.Where == CraftWhere.Elsewhere) { why = "not made here"; return false; }
            if (r.Where == CraftWhere.Bench && !IsShown(r)) { why = "not known yet"; return false; }
            if (OneTime(r) && made.Contains(r.Id)) { why = "made"; return false; }
            foreach (var l in r.Lines) if (!Enough(l, at)) { why = "needs " + Text(l, at); return false; }
            return true;
        }
        static bool OneTime(CraftRecipe r) => r.Id == "bench" || r.Id == "bench2" || r.Id == "saw";
        // at: where the materials are taken from (the bench's input point, or where he stands for a hand recipe); outAt: where a made item is set down.
        // worker: who did it ("hands" today; a machine later calls the same thing). Nothing here is an act only hands can do
        public bool Make(CraftRecipe r, Vector3 at, Vector3 outAt, string worker, out string said)
        {
            if (!CanMake(r, at, out said)) return false; string took = "";
            foreach (var l in r.Lines)
            {
                if (l.Tool) continue;
                if (l.Bulk) { float kg = Stock.TakeKg(l.Id, l.Need, at, Reach); if (kg + 1e-4f < l.Need) { said = "could not take " + l.Word; return false; }
                    // whole pieces come off the pile; what the recipe does not need is set down again as one off-cut, so 2 kg of plate never eats a 7 kg piece
                    if (kg - l.Need > 0.05f) Stock.Put(l.Id, kg - l.Need, at);
                    took += $"{(took.Length > 0 ? ", " : "")}{Kg(l.Need)} kg {l.Word}"; }
                else { int n = Stock.TakeCount(l.Id, Mathf.RoundToInt(l.Need), at, Reach); if (n < Mathf.RoundToInt(l.Need)) { said = "could not take " + l.Word; return false; } took += $"{(took.Length > 0 ? ", " : "")}{n} {l.Word}"; }
            }
            made.Add(r.Id); said = $"made: {r.Name} (used {took})";
            if (r.Id == "bench2") { BenchLevel = 2; LevelRaised?.Invoke(2); foreach (var q in Recipes) if (q.Level == 2 && (q.Key == null || seen.Contains(q.Key))) Shown?.Invoke(q); }
            if (r.Out != null) { Stock.PutItem(r.Out, r.OutN, outAt); said += $": pick up the {r.Name.ToLowerInvariant()}"; }
            Made?.Invoke(r, at); return true;
        }

        // ---- saved: what he has unlocked stays unlocked
        public string Save() { var s = new CraftSaved { level = BenchLevel }; s.seen.AddRange(seen); s.made.AddRange(made); s.seen.Sort(); s.made.Sort(); return JsonUtility.ToJson(s); }
        public void Load(string json)
        {
            seen.Clear(); made.Clear(); BenchLevel = 1; if (string.IsNullOrEmpty(json)) return; var s = JsonUtility.FromJson<CraftSaved>(json); if (s == null) return;
            BenchLevel = Mathf.Clamp(s.level, 1, 2); foreach (var x in s.seen) seen.Add(x); foreach (var x in s.made) made.Add(x);
        }
    }
}
