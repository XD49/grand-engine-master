using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // v7.2 building windows, Factorio-style: click a chest, the engine, a drill or an inserter.
    //   See what is inside, take it (click: all of a kind, right-click: 10), put from what you carry,
    //   and set filters and limits. Taking and putting need you within reach.
    public partial class Hud
    {
        public static Building Open;
        public static bool Openable(Building b) => b is Chest || b is Drill || b is Inserter || b is EngineCore || b is Lab;
        public static void OpenWindow(Building b)
        {
            Open = b; InvOpen = TechOpen = false; Book = null;
            Telemetry.Log("window", "name", b.kind == BKind.Chest ? "chest" : b is EngineCore ? "engine" : b.kind.ToString().ToLower());
        }

        const float Reach = 8f;
        static bool InReachOf(Building b)
        {
            var en = Engineer.I; if (!en || !b) return false;
            var p = en.transform.position;
            if (b is EngineCore) return Layout.MouthsOn ? Layout.NearMouth(p, 6f, false) : Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.z)) - EngineCore.Half <= 6f;
            return Vector3.Distance(new Vector3(p.x, 0, p.z), new Vector3(b.transform.position.x, 0, b.transform.position.z)) <= Reach;
        }

        static string KindName(Building b) => b is EngineCore ? "THE GRAND ENGINE" : b.kind == BKind.BigDrill ? "BIG DRILL" : GameState.BNames[(int)b.kind].Replace(" x10", "").ToUpper();

        void BuildingWindow(float s, float W, float H)
        {
            var b = Open; var en = Engineer.I;
            if (!b || !en) { Open = null; return; }
            float pw = 700 * s, ph = 470 * s;
            var p = Panel(new Rect(W - pw - 24 * s, H / 2 - ph / 2 + 30 * s, pw, ph));
            Fill(p, new Color(0.06f, 0.07f, 0.09f, 0.9f));
            GUI.Label(new Rect(p.x + 14 * s, p.y + 8 * s, pw, 30 * s), KindName(b), mid);
            if (GUI.Button(new Rect(p.xMax - 44 * s, p.y + 8 * s, 32 * s, 30 * s), "X")) { Open = null; return; }
            bool reach = InReachOf(b);
            float x = p.x + 14 * s, y = p.y + 44 * s, w = pw - 28 * s;
            if (!reach) { var ws = new GUIStyle(small); ws.normal.textColor = new Color(1f, 0.7f, 0.4f); GUI.Label(new Rect(x, y, w, 24 * s), "Too far: walk closer to take or put items.", ws); }
            y += 26 * s;

            if (b is Chest ch) ChestWindow(ch, en, reach, s, x, ref y, w);
            else if (b is EngineCore e) EngineWindow(e, en, reach, s, x, ref y, w);
            else if (b is Drill d) DrillWindow(d, en, reach, s, x, ref y, w);
            else if (b is Inserter ins) InserterWindow(ins, s, x, ref y, w);
            else if (b is Lab lab) LabWindow(lab, en, reach, s, x, ref y, w);
            GUI.Label(new Rect(x, p.yMax - 30 * s, w, 24 * s), "Click: all of a kind   Right-click: 10   ESC close", small);
        }

        // A row of item slots. Returns the clicked item and how many (all or 10), or null.
        OreType? ItemRow(List<OreType> items, float s, float x, ref float y, float w, string empty, string verb)
        {
            float slot = 58 * s, gap = 4 * s;
            int per = Mathf.Max(1, Mathf.FloorToInt(w / (slot + gap)));
            var kinds = new List<OreType>(); foreach (var t in Ore.All) if (items.Contains(t)) kinds.Add(t);
            if (kinds.Count == 0) { GUI.Label(new Rect(x, y, w, 24 * s), empty, small); y += 30 * s; lastCount = 0; return null; }
            OreType? got = null;
            for (int i = 0; i < kinds.Count; i++)
            {
                var r = new Rect(x + (i % per) * (slot + gap), y + (i / per) * (slot + gap), slot, slot);
                int c = 0; foreach (var o in items) if (o == kinds[i]) c++;
                Slot(r, Ore.Color(kinds[i]), Short(kinds[i]), c.ToString(), false);
                Hover(r, $"{Ore.Name(kinds[i])} x{c}\nClick: {verb} all   Right-click: {verb} 10");
                int k = Clicked(r);
                if (k >= 0) { got = kinds[i]; lastCount = k == 0 ? c : Mathf.Min(10, c); }
            }
            y += ((kinds.Count - 1) / per + 1) * (slot + gap) + 6 * s;
            return got;
        }
        int lastCount;

        // Toggle row over item kinds (filters). Returns true if something changed.
        bool ToggleRow(bool[] on, OreType[] kinds, float s, float x, ref float y)
        {
            float bw = 70 * s; bool changed = false;
            for (int i = 0; i < kinds.Length; i++)
            {
                var t = kinds[i]; var r = new Rect(x + i % 9 * (bw + 4 * s), y + i / 9 * 34 * s, bw, 30 * s);
                bool v = on[(int)t];
                Fill(r, v ? Ore.Color(t) : new Color(0.18f, 0.18f, 0.2f));
                var st = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, fontSize = Mathf.RoundToInt(13 * s) };
                st.normal.textColor = v ? new Color(0, 0, 0, 0.85f) : new Color(0.7f, 0.7f, 0.74f);
                GUI.Label(r, Short(t), st);
                Hover(r, Ore.Name(t));
                if (Clicked(r) >= 0) { on[(int)t] = !v; changed = true; }
            }
            y += ((kinds.Length - 1) / 9 + 1) * 34 * s + 6 * s;
            return changed;
        }

        void PutFromCarry(Engineer en, System.Func<OreType, bool> accepts, System.Action<OreType> put, bool reach, float s, float x, ref float y, float w, string label)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), label, small); y += 26 * s;
            var mine = new List<OreType>(); foreach (var t in en.carry) if (accepts(t)) mine.Add(t);
            var pick = ItemRow(mine, s, x, ref y, w, "Nothing you carry fits here.", "put");
            if (pick != null && reach)
            {
                int n = 0;
                for (int k = 0; k < lastCount; k++) { int j = en.carry.LastIndexOf(pick.Value); if (j < 0 || !accepts(pick.Value)) break; put(pick.Value); en.RemoveAt(j); n++; }
                Telemetry.Log("window_put", "item", pick.Value.ToString(), "n", n, "into", Open ? Open.kind.ToString() : "");
            }
        }

        void ChestWindow(Chest ch, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Inside {ch.items.Count}/{ch.Limit}" + (ch.Filtered ? "   (filtered)" : ""), small); y += 26 * s;
            var pick = ItemRow(ch.items, s, x, ref y, w, "Empty.", "take");
            if (pick != null && reach)
            {
                int n = 0;
                for (int k = ch.items.Count - 1; k >= 0 && n < lastCount; k--) if (ch.items[k] == pick.Value) { en.Add(ch.TakeAt(k)); n++; }
                Telemetry.Log("chest_take", "item", pick.Value.ToString(), "n", n);
            }
            PutFromCarry(en, t => ch.Accepts(t), t => ch.Take(t, ch.origin), reach, s, x, ref y, w, "You carry (click to put in)");
            GUI.Label(new Rect(x, y, w, 24 * s), "Accepts (none lit = anything). Inserters and your hand obey this:", small); y += 26 * s;
            if (ToggleRow(ch.Filter, Ore.All, s, x, ref y)) { ch.Touch(); Telemetry.Log("chest_filter", "filter", FilterText(ch.Filter)); }
            LimitRow($"Limit {ch.Limit}", s, x, ref y, d => { ch.Limit = Mathf.Clamp(ch.Limit + d, 10, Chest.Cap); Telemetry.Log("chest_limit", "limit", ch.Limit); });
        }

        // v7.5 lab window: stock, research speed, what the next research needs
        void LabWindow(Lab lab, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Research speed x{Tech.Speed:0.0}  ({Lab.Working} lab{(Lab.Working == 1 ? "" : "s")}, +{Tech.LabBoost * 100:0}% each)", small); y += 26 * s;
            var now = Tech.Active; var next = Tech.Waiting;
            string st = now != null ? $"Researching {now.name}  {Tech.ActiveProgress * 100:0}%" : "Not researching.";
            if (next != null) st += $"   Next: {next.name} needs {Tech.CostText(next, true)}";
            else if (now == null) st += "   Queue research in the tech tree (T); it starts when the labs hold its parts.";
            GUI.Label(new Rect(x, y, w, 44 * s), st, small); y += 48 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), "Inside (click to take back)", small); y += 26 * s;
            var pick = ItemRow(lab.items, s, x, ref y, w, "Empty.", "take");
            if (pick != null && reach)
            {
                int n = 0;
                for (int k = lab.items.Count - 1; k >= 0 && n < lastCount; k--) if (lab.items[k] == pick.Value) { en.Add(lab.TakeAt(k)); n++; }
            }
            PutFromCarry(en, t => lab.Accepts(t), t => lab.Take(t, lab.origin), reach, s, x, ref y, w, "You carry (click to put in; 10 of each kind)");
        }

        void LimitRow(string label, float s, float x, ref float y, System.Action<int> step)
        {
            GUI.Label(new Rect(x, y + 4 * s, 200 * s, 24 * s), label, small);
            int[] d = { -50, -10, 10, 50 };
            for (int i = 0; i < d.Length; i++)
                if (GUI.Button(new Rect(x + 200 * s + i * 64 * s, y, 60 * s, 30 * s), (d[i] > 0 ? "+" : "") + d[i])) step(d[i]);
            y += 36 * s;
        }

        static string FilterText(bool[] f) { var sb = new System.Text.StringBuilder(); for (int i = 0; i < f.Length; i++) if (f[i]) sb.Append((OreType)i).Append(' '); return sb.ToString().Trim(); }

        static readonly OreType[] RawOres = { OreType.Iron, OreType.Copper, OreType.Aurite };

        void EngineWindow(EngineCore e, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Coal {e.Count}/{GameState.Capacity}    Ore hopper {e.ForgeIn}/{GameState.Hopper}    yield x{GameState.ForgeYield:0.0#} per ore", small); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Bars waiting on the shelf: {e.output.Count}", small); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 48 * s), QueueText(e), small); y += 48 * s;
            if (GUI.Button(new Rect(x, y, w, 30 * s), $"Engine tree (G)   level {EngineTree.Level}, {EngineTree.Points} point{(EngineTree.Points == 1 ? "" : "s")}")) ToggleTree();
            y += 36 * s;
            var pick = ItemRow(new List<OreType>(e.Dock.Bars), s, x, ref y, w, "No bars waiting.", "take"); // day 9: a copy, the dock is read-only here
            if (pick != null && reach && !e.Running)
            {
                var got = new List<OreType>();
                int n = e.Dock.TakeAll(pick.Value, lastCount, got);
                foreach (var g in got) en.Add(g);
                Telemetry.Log("engine_take", "item", pick.Value.ToString(), "n", n);
            }
            if (e.Running) { GUI.Label(new Rect(x, y, w, 24 * s), "During a burn, hold E at a fuel mouth to add your coal.", small); y += 30 * s; }
            else PutFromCarry(en, t => e.HandAccepts(t) && (t == OreType.Coal || Ore.Raw(t)), t => e.HandFeed(t), reach, s, x, ref y, w, "You carry (click to load coal and ore)");
            GUI.Label(new Rect(x, y, w, 24 * s), "Inserters: which ore may go in (lit = yes)", small); y += 26 * s;
            var allow = new bool[Ore.All.Length]; foreach (var t in RawOres) allow[(int)t] = !e.OreOff[(int)t];
            if (ToggleRow(allow, RawOres, s, x, ref y)) { foreach (var t in RawOres) e.OreOff[(int)t] = !allow[(int)t]; Telemetry.Log("engine_filter", "allow", FilterText(allow)); }
            int lim = e.CoalLimit < 0 ? GameState.Capacity : Mathf.Min(e.CoalLimit, GameState.Capacity);
            GUI.Label(new Rect(x, y + 4 * s, 220 * s, 24 * s), $"Inserter coal limit {lim}" + (e.CoalLimit < 0 ? " (full)" : ""), small);
            int[] d = { -6, -1, 1, 6 };
            for (int i = 0; i < d.Length; i++)
                if (GUI.Button(new Rect(x + 230 * s + i * 56 * s, y, 52 * s, 30 * s), (d[i] > 0 ? "+" : "") + d[i]))
                {
                    int v = Mathf.Clamp(lim + d[i], 0, GameState.Capacity);
                    e.CoalLimit = v >= GameState.Capacity ? -1 : v;
                    Telemetry.Log("engine_coal_limit", "limit", e.CoalLimit);
                }
            y += 36 * s;
        }

        void DrillWindow(Drill d, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Mining {(d.deposit ? Ore.Name(d.deposit.type) : "?")}    buffer {d.buffer.Count}", small); y += 26 * s;
            var items = new List<OreType>(d.buffer);
            var pick = ItemRow(items, s, x, ref y, w, "The buffer is empty.", "take");
            if (pick != null && reach) { int n = 0; while (d.buffer.Count > 0 && n < lastCount) { en.Add(d.buffer.Dequeue()); n++; } Telemetry.Log("drill_take", "n", n); }
            GUI.Label(new Rect(x, y, w, 40 * s), "The drill stops when its buffer is full. Put an inserter on it to move ore out.", small); y += 40 * s;
            // v8: every drill strike can surge; its odds are always shown
            GUI.Label(new Rect(x, y, w, 46 * s), $"Every strike can surge.   Twin: {Surges.OneIn(Surges.TwinOdds)}   SURGE ({Surges.PileLo(d.deposit ? d.deposit.Rich : 1f)}-{Surges.PileHi(d.deposit ? d.deposit.Rich : 1f)} ore{(d.deposit ? d.deposit.RingName : "")}): {Surges.OneIn(Surges.SurgeNow)}   DEEP SURGE (the Swell, {Surges.Swell:0} ore now): {Surges.OneIn(Surges.DeepNow)}   (odds per strike, every drill strikes on its own)" + (Surges.Resonant ? $"   RESONANCE x{Surges.ResonanceMult:0.0} for {Surges.ResonanceLeft:0}s" : "   (a good ship makes the ground resonate)"), new GUIStyle(small) { wordWrap = true });
        }

        void InserterWindow(Inserter ins, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), ins.Filtered ? $"Filter: only {FilterText(ins.Filter).Replace(' ', ',')}" : "No filter: it moves anything the front accepts.", small); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), "Lift only these (none lit = anything). Good for starting a bus from a mixed chest:", small); y += 26 * s;
            var f = (bool[])ins.Filter.Clone();
            if (ToggleRow(f, Ore.All, s, x, ref y)) { for (int i = 0; i < f.Length; i++) if (f[i] != ins.Filter[i]) Cmds.Send(new Cmd { kind = CmdKind.SetFilter, id = ins.id, a = i, b = f[i] ? 1 : 0 }); Telemetry.Log("inserter_filter", "filter", FilterText(f)); }
        }
    }
}
