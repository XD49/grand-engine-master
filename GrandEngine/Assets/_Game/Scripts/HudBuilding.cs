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
        public static bool Openable(Building b) => b is Chest || b is Drill || b is Inserter || b is EngineDock || b is Lab || b is Smelter || b is BurnerDrill || b is Tap || b is GroundShaft; // C1-4: + Tap, Ground Shaft
        public static void OpenWindow(Building b)
        {
            Open = b; InvOpen = TechOpen = false; Book = null;
            Telemetry.Log("window", "name", b.kind == BKind.Chest ? "chest" : b is EngineDock ? "engine" : b.kind.ToString().ToLower());
        }

        // review item 7: the same rule the host checks (Cmds.InReachOf)
        static bool InReachOf(Building b) { var en = Engineer.I; return en && Cmds.InReachOf(b, en.transform.position); }

        static string KindName(Building b) => b is EngineDock ? "THE GRAND ENGINE" : b.kind == BKind.BigDrill ? "BIG DRILL" : GameState.BNames[(int)b.kind].Replace(" x2", "").ToUpper();

        // C4 P3 (D3): windows you put into open split, Factorio-style: your pack on the left, the building's slots on the right
        static bool Splits(Building b) => b is Chest || b is Lab || b is EngineDock || b is Smelter || b is BurnerDrill || b is Tap;

        void BuildingWindow(float s, float W, float H)
        {
            var b = Open; var en = Engineer.I;
            if (!Building.Live(b) || !en) { Open = null; return; }
            bool split = Splits(b);
            float lw = split ? 476 * s : 0f, pw = 700 * s + lw, ph = 470 * s;
            var all = Panel(split ? new Rect(W / 2 - pw / 2, H / 2 - ph / 2 - 40 * s, pw, ph) : new Rect(W - pw - 24 * s, H / 2 - ph / 2 + 30 * s, pw, ph));
            Fill(all, new Color(0.06f, 0.07f, 0.09f, 0.9f));
            bool reach = InReachOf(b);
            if (split) { PackSide(b, reach, s, new Rect(all.x, all.y, lw, ph)); Fill(new Rect(all.x + lw - 1 * s, all.y + 10 * s, 2 * s, ph - 20 * s), new Color(1f, 1f, 1f, 0.08f)); }
            var p = new Rect(all.x + lw, all.y, pw - lw, ph);
            GUI.Label(new Rect(p.x + 14 * s, p.y + 8 * s, p.width, 30 * s), KindName(b), mid);
            if (GUI.Button(new Rect(p.xMax - 44 * s, p.y + 8 * s, 32 * s, 30 * s), "X")) { Open = null; return; }
            float x = p.x + 14 * s, y = p.y + 44 * s, w = p.width - 28 * s;
            if (!reach) { var ws = GS(small); ws.normal.textColor = new Color(1f, 0.7f, 0.4f); GUI.Label(new Rect(x, y, w, 24 * s), "Too far: walk closer to take or put items.", ws); }
            y += 26 * s;

            if (b is Chest ch) ChestWindow(ch, en, reach, s, x, ref y, w);
            else if (Building.EngineOf(b) is EngineCore e) EngineWindow(e, en, reach, s, x, ref y, w);
            else if (b is Drill d) DrillWindow(d, en, reach, s, x, ref y, w);
            else if (b is Inserter ins) InserterWindow(ins, s, x, ref y, w);
            else if (b is Lab lab) LabWindow(lab, en, reach, s, x, ref y, w);
            else if (b is Smelter sm) SmelterWindow(sm, reach, s, x, ref y, w);
            else if (b is BurnerDrill bd) BurnerDrillWindow(bd, reach, s, x, ref y, w);
            else if (b is Tap tp) TapWindow(tp, s, x, ref y, w);
            HeatLine(b, s, x, ref y, w);
            GUI.Label(new Rect(x, p.yMax - 30 * s, w, 24 * s), split ? "Click a slot: take all of it back   Right-click: 10   ESC close" : "Click: all of a kind   Right-click: 10   ESC close", small);
        }

        // M1 v2 C1-4: the Tap window (heat given / most, its coal) and, for a Shaft or any building that needs heat, its network
        void TapWindow(Tap t, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 26 * s), $"Heat given {t.Given:0} / {Heat.TapHeat:0}", mid); y += 32 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Coal {t.coalN}" + (t.BurnLeft > 0f ? $"   burning {t.BurnLeft * 100f:0}%" : t.coalN == 0 ? "   no coal: it gives no heat" : ""), Tag); y += 28 * s;
        }
        void HeatLine(Building b, float s, float x, ref float y, float w)
        {
            if (!Heat.On || !(b is GroundShaft || b is Tap || Heat.NeedOf(b) > 0f)) return;
            var n = Heat.NetOf(b);
            string t = n == null ? (b is GroundShaft ? "Heat: links to nothing that makes heat" : "No heat: no network reaches it (a Ground Shaft near it, or the Engine's ring)")
                : $"Heat network: made {n.made:0}   asked {n.asked:0}   runs at {n.share * 100f:0}%" + (Heat.NeedOf(b) > 0f ? $"   (needs {Heat.NeedOf(b):0.#})" : "");
            var st = GS(small); if (n == null || n.share < 0.999f) st.normal.textColor = new Color(1f, 0.7f, 0.4f);
            GUI.Label(new Rect(x, y, w, 24 * s), t, st); y += 28 * s;
        }

        // D3's left side: your pack, one slot per stack. What this building takes is lit; click = put that stack in,
        // right-click = half of it, Shift + click = every one you carry.
        void PackSide(Building b, bool reach, float s, Rect a)
        {
            var stacks = Pack.Stacks();
            GUI.Label(new Rect(a.x + 14 * s, a.y + 8 * s, a.width, 30 * s), $"YOUR PACK  {stacks.Count} / {Pack.SlotsMax}", mid);
            float slot = 40 * s, gap = 4 * s, x0 = a.x + 14 * s, y0 = a.y + 50 * s;
            var ev = Event.current;
            int shown = Mathf.Max(Pack.SlotsMax, Mathf.Min(stacks.Count, Pack.SlotsMax + 10));
            for (int n = 0; n < shown; n++)
            {
                var r = new Rect(x0 + (n % 10) * (slot + gap), y0 + (n / 10) * (slot + gap), slot, slot);
                if (n >= stacks.Count) { Fill(r, new Color(0.14f, 0.14f, 0.16f, 0.9f)); continue; }
                var st = stacks[n]; int id = st.id;
                bool fits = Item.IsOre(id) && Cmds.PutFits(b, Item.OreOf(id));
                Slot(r, Item.ColorOf(id), ItemLabel(id), Num(st.n), !fits, false, Item.IsBuilding(id) ? Icon((BKind)id) : null);
                if (n >= Pack.SlotsMax) Border(r, 2 * s, CDanger);
                if (!r.Contains(ev.mousePosition)) continue;
                Hover(r, fits ? $"{Item.Name(id)} x{st.n}\nClick: put this stack in   Right-click: half   Shift + click: all {Item.Count(id)}" : $"{Item.Name(id)}: the {KindName(b).ToLower()} doesn't take it");
                if (ev.type != EventType.MouseDown) continue;
                ev.Use();
                if (!fits) continue;
                if (!reach) { Say("Too far: walk closer"); continue; }
                int m = ev.shift ? Item.Count(id) : ev.button == 1 ? (st.n + 1) / 2 : st.n;
                Cmds.Put(b.id, Item.OreOf(id), m, Via.Window); // window_put is logged when it applies
            }
            GUI.Label(new Rect(x0, a.yMax - 54 * s, a.width - 28 * s, 48 * s), "Click: put the stack in   Right-click: half\nShift + click: all of that kind", small);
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
                var st = GS(small, alignment: TextAnchor.MiddleCenter, fontStyle: FontStyle.Bold, fontSize: Mathf.RoundToInt(13 * s));
                st.normal.textColor = v ? new Color(0, 0, 0, 0.85f) : new Color(0.7f, 0.7f, 0.74f);
                GUI.Label(r, Short(t), st);
                Hover(r, Ore.Name(t));
                if (Clicked(r) >= 0) { on[(int)t] = !v; changed = true; }
            }
            y += ((kinds.Length - 1) / 9 + 1) * 34 * s + 6 * s;
            return changed;
        }

        void ChestWindow(Chest ch, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Inside {ch.items.Count}/{ch.Limit}" + (ch.Filtered ? "   (filtered)" : ""), small); y += 26 * s;
            var pick = ItemRow(ch.items, s, x, ref y, w, "Empty.", "take");
            if (pick != null && reach) Cmds.TakeOut(ch.id, pick.Value, lastCount, Via.Window); // C4 P3: putting in is the pack side (left)
            GUI.Label(new Rect(x, y, w, 24 * s), "Accepts (none lit = anything). Inserters and your hand obey this:", small); y += 26 * s;
            var cf = (bool[])ch.Filter.Clone();
            if (ToggleRow(cf, Ore.All, s, x, ref y)) { for (int i = 0; i < cf.Length; i++) if (cf[i] != ch.Filter[i]) Cmds.Send(new Cmd { kind = CmdKind.SetFilter, id = ch.id, a = i, b = cf[i] ? 1 : 0 }); Telemetry.Log("chest_filter", "filter", FilterText(cf)); }
            LimitRow($"Limit {ch.Limit}", s, x, ref y, d => Cmds.SetLimit(ch.id, ch.Limit + d)); // chest_limit is logged when it applies
        }

        // v7.5 lab window: stock, research speed, what the next research needs
        void LabWindow(Lab lab, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Research: {Tech.Speed:0} unit{(Tech.Speed == 1 ? "" : "s")} at a time  ({Lab.Working} lab{(Lab.Working == 1 ? "" : "s")}, {Tech.UnitsPerLab} each)", small); y += 26 * s;
            var now = Tech.Active; var next = Tech.Waiting;
            string st = now != null ? $"Researching {now.name}  {Tech.ActiveProgress * 100:0}%" : "Not researching.";
            if (next != null) st += $"   Next: {next.name} needs {Tech.CostText(next, true)}";
            else if (now == null) st += "   Pick research in the tech tree (T). Each unit eats its plugs (and cams) from a lab as it starts.";
            GUI.Label(new Rect(x, y, w, 44 * s), st, small); y += 48 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), "Inside (click to take back)", small); y += 26 * s;
            var pick = ItemRow(lab.items, s, x, ref y, w, "Empty.", "take");
            if (pick != null && reach) Cmds.TakeOut(lab.id, pick.Value, lastCount, Via.Window);
        }

        // M1 v2 C1-1 play note: the smelter window shows what can go in. Ore and fuel slots with ghost icons of what each takes when
        // empty, the output slot, the smelt progress and the coal burning. Click a slot: take it all back; right-click: 10.
        GUIStyle tag; // C1-3 review (PC1): slot names and ghost labels on one line, never clipped
        GUIStyle Tag { get { if (tag == null || tag.fontSize != small.fontSize) tag = new GUIStyle(small) { wordWrap = false, clipping = TextClipping.Overflow }; return tag; } }
        void SmelterWindow(Smelter sm, bool reach, float s, float x, ref float y, float w)
        {
            var ev = Event.current;
            float slot = 64 * s, gap = 18 * s;
            string[] names = { "ORE", "FUEL", "OUTPUT" };
            for (int i = 0; i < 3; i++)
            {
                var r = new Rect(x + i * (slot + gap + 40 * s), y + 28 * s, slot, slot);
                GUI.Label(new Rect(r.x, y, slot + 40 * s, 26 * s), names[i], Tag);
                var have = sm.PeekSlot(i); int n = i == 0 ? sm.oreN : i == 1 ? sm.fuelN : sm.outN;
                if (have.HasValue) Slot(r, Ore.Color(have.Value), ItemLabel(Item.Of(have.Value)), Num(n), false);
                else
                {
                    Fill(r, new Color(0.14f, 0.14f, 0.16f, 0.9f));
                    var ghosts = i == 0 ? Smelter.OreTakes : i == 1 ? new[] { OreType.Coal } : null; // ghost icons: what this slot takes
                    if (ghosts != null)
                    {
                        for (int g = 0; g < ghosts.Length; g++)
                        {
                            float gs = 18 * s, gx = r.x + 4 * s + g * (gs + 3 * s);
                            Fill(new Rect(gx, r.y + 4 * s, gs, gs), A(Ore.Color(ghosts[g]), 0.45f));
                        }
                        GUI.Label(new Rect(r.x + 4 * s, r.yMax - 26 * s, r.width, 24 * s), i == 0 ? "Fe Cu St" : "Coal", Tag);
                    }
                }
                if (!r.Contains(ev.mousePosition)) continue;
                Hover(r, i == 0 ? "Ore slot: iron ore, copper ore or stone (one kind at a time)" : i == 1 ? "Fuel slot: coal" : "Output: iron bars, copper bars or bricks");
                if (ev.type != EventType.MouseDown || !have.HasValue) continue;
                ev.Use();
                if (!reach) { Say("Too far: walk closer"); continue; }
                Cmds.TakeOut(sm.id, have.Value, ev.button == 1 ? 10 : n, Via.Window, i);
            }
            y += 28 * s + slot + 10 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), sm.Making.HasValue ? $"Making {Ore.Name(sm.Making.Value).ToLower()}" : "Idle: needs ore and coal", small); y += 24 * s;
            Fill(new Rect(x, y, w, 8 * s), new Color(0.14f, 0.14f, 0.16f, 0.9f)); Fill(new Rect(x, y, w * sm.Progress, 8 * s), CAccent); y += 14 * s;
            Fill(new Rect(x, y, w, 6 * s), new Color(0.14f, 0.14f, 0.16f, 0.9f)); Fill(new Rect(x, y, w * sm.BurnLeft, 6 * s), new Color(1f, 0.45f, 0.1f)); y += 14 * s;
        }

        // M1 v2 C1-2: FUEL (ghost: coal) and ORE (what it holds when nothing takes it); what it mines and how much is left under it
        void BurnerDrillWindow(BurnerDrill bd, bool reach, float s, float x, ref float y, float w)
        {
            var ev = Event.current;
            float slot = 64 * s, gap = 18 * s;
            string[] names = { "FUEL", "ORE" };
            for (int i = 0; i < 2; i++)
            {
                var r = new Rect(x + i * (slot + gap + 40 * s), y + 28 * s, slot, slot);
                GUI.Label(new Rect(r.x, y, slot + 40 * s, 26 * s), names[i], Tag);
                var have = bd.PeekSlot(i); int n = i == 0 ? bd.fuelN : bd.outN;
                if (have.HasValue) Slot(r, Ore.Color(have.Value), ItemLabel(Item.Of(have.Value)), Num(n), false);
                else
                {
                    Fill(r, new Color(0.14f, 0.14f, 0.16f, 0.9f));
                    if (i == 0) { float gs = 18 * s; Fill(new Rect(r.x + 4 * s, r.y + 4 * s, gs, gs), A(Ore.Color(OreType.Coal), 0.45f)); GUI.Label(new Rect(r.x + 4 * s, r.yMax - 26 * s, r.width, 24 * s), "Coal", Tag); } // ghost icon
                }
                if (!r.Contains(ev.mousePosition)) continue;
                Hover(r, i == 0 ? "Fuel slot: coal" : "Mined ore waiting (a belt, smelter or chest on the orange lip takes it)");
                if (ev.type != EventType.MouseDown || !have.HasValue) continue;
                ev.Use();
                if (!reach) { Say("Too far: walk closer"); continue; }
                Cmds.TakeOut(bd.id, have.Value, ev.button == 1 ? 10 : n, Via.Window, i);
            }
            y += 28 * s + slot + 10 * s;
            var m = bd.Mining;
            GUI.Label(new Rect(x, y, w, 22 * s), m.HasValue ? $"Mining {Ore.Name(m.Value).ToLower()}: {bd.OreLeft} left under it" : "No ore left under it", small); y += 24 * s;
            Fill(new Rect(x, y, w, 8 * s), new Color(0.14f, 0.14f, 0.16f, 0.9f)); Fill(new Rect(x, y, w * bd.Progress, 8 * s), CAccent); y += 14 * s;
            Fill(new Rect(x, y, w, 6 * s), new Color(0.14f, 0.14f, 0.16f, 0.9f)); Fill(new Rect(x, y, w * bd.BurnLeft, 6 * s), new Color(1f, 0.45f, 0.1f)); y += 14 * s;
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

        void EngineWindow(EngineCore e, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Coal {e.Count}/{GameState.Capacity}    Ore hopper {e.ForgeIn}/{GameState.Hopper}    yield x{GameState.ForgeYield:0.0#} per ore", small); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Bars waiting on the shelf: {e.output.Count}", small); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 48 * s), QueueText(e), small); y += 48 * s;
            if (GUI.Button(new Rect(x, y, w, 30 * s), $"Engine tree (G)   level {EngineTree.Level}, {EngineTree.Points} point{(EngineTree.Points == 1 ? "" : "s")}")) ToggleTree();
            y += 36 * s;
            // C4 P3 (D3): the trays, what is in them and how much; click = take it back (the filter row is gone)
            GUI.Label(new Rect(x, y, w, 24 * s), "In the trays (not smelted yet)", small); y += 26 * s;
            TrayRow(e, reach, s, x, ref y);
            GUI.Label(new Rect(x, y, w, 24 * s), "Bars on the shelf", small); y += 26 * s;
            var pick = ItemRow(new List<OreType>(e.Dock.Bars), s, x, ref y, w, "No bars waiting.", "take"); // day 9: a copy, the dock is read-only here
            if (pick != null && reach && !e.Running) Cmds.TakeOut(e.id, pick.Value, lastCount, Via.Window); // engine_take is logged when it applies
            int lim = e.CoalLimit < 0 ? GameState.Capacity : Mathf.Min(e.CoalLimit, GameState.Capacity);
            GUI.Label(new Rect(x, y + 4 * s, 220 * s, 24 * s), $"Inserter coal limit {lim}" + (e.CoalLimit < 0 ? " (full)" : ""), small);
            int[] d = { -6, -1, 1, 6 };
            for (int i = 0; i < d.Length; i++)
                if (GUI.Button(new Rect(x + 230 * s + i * 56 * s, y, 52 * s, 30 * s), (d[i] > 0 ? "+" : "") + d[i]))
                {
                    int v = Mathf.Clamp(lim + d[i], 0, GameState.Capacity);
                    Cmds.SetLimit(e.id, v >= GameState.Capacity ? -1 : v); // recode sign-off: through the sim (engine_coal_limit is logged when it applies)
                }
            y += 36 * s;
        }

        // the trays' slots: coal (the chamber) and the three raw ores (the hopper), empty ones dim
        static readonly OreType[] TrayKinds = { OreType.Coal, OreType.Iron, OreType.Copper, OreType.Aurite };
        void TrayRow(EngineCore e, bool reach, float s, float x, ref float y)
        {
            float slot = 58 * s, gap = 4 * s;
            for (int i = 0; i < TrayKinds.Length; i++)
            {
                var t = TrayKinds[i]; int c = t == OreType.Coal ? e.Count : e.ForgeInOf(t);
                var r = new Rect(x + i * (slot + gap), y, slot, slot);
                Slot(r, Ore.Color(t), Short(t), Num(c), c == 0);
                Hover(r, t == OreType.Coal ? $"Coal in the chamber: {c} / {GameState.Capacity}\nClick: take it back   Right-click: 10" : $"{Ore.Name(t)} on the hopper: {c}  ({e.ForgeIn} / {GameState.Hopper} ore)\nClick: take it back   Right-click: 10");
                int k = Clicked(r);
                if (k < 0 || c == 0) continue;
                if (!reach) { Say("Too far: walk closer"); continue; }
                Cmds.TakeBack(e.id, t, k == 0 ? c : Mathf.Min(10, c));
            }
            y += slot + gap + 6 * s;
        }

        void DrillWindow(Drill d, Engineer en, bool reach, float s, float x, ref float y, float w)
        {
            GUI.Label(new Rect(x, y, w, 24 * s), $"Mining {(d.deposit ? Ore.Name(d.deposit.type) : "?")}    buffer {d.buffer.Count}", small); y += 26 * s;
            var items = new List<OreType>(d.buffer);
            var pick = ItemRow(items, s, x, ref y, w, "The buffer is empty.", "take");
            if (pick != null && reach) Cmds.TakeOut(d.id, null, lastCount, Via.Window); // recode sign-off: through the sim (drill_take is logged when it applies)
            GUI.Label(new Rect(x, y, w, 40 * s), "The drill stops when its buffer is full. Put an inserter on it to move ore out.", small); y += 40 * s;
            // v8: every drill strike can surge; its odds are always shown
            GUI.Label(new Rect(x, y, w, 46 * s), $"Every strike can surge.   Twin: {Surges.OneIn(Surges.TwinOdds)}   SURGE ({Surges.PileLo(d.deposit ? d.deposit.Rich : 1f)}-{Surges.PileHi(d.deposit ? d.deposit.Rich : 1f)} ore{(d.deposit ? d.deposit.RingName : "")}): {Surges.OneIn(Surges.SurgeNow)}   DEEP SURGE (the Swell, {Surges.Swell:0} ore now): {Surges.OneIn(Surges.DeepNow)}   (odds per strike, every drill strikes on its own)" + (Surges.Resonant ? $"   RESONANCE x{Surges.ResonanceMult:0.0} for {Surges.ResonanceLeft:0}s" : "   (a good ship makes the ground resonate)"), GS(small, wordWrap: true));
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
