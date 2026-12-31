using System;
using System.Collections.Generic;
using GE.Survival.Inventory.Make;
using UnityEngine;
using UnityEngine.UI;

namespace GE.Survival.Inventory
{
    // PACK-WINDOW-1 step 5: the MAKE side of the one window. Station marks (HAND always lit, BENCH lit in reach), the tabs from the
    // craft_tabs rows, the recipe tiles three to a row (lit: can make now; dim: short of a part or held back by the game; dashed: needs a
    // station not in reach), the parts box for the tile pointed at (have / need, a missing part in red, and the part it can make first),
    // and the MAKING queue (one at a time, waits out of the station's reach, cancel gives everything back). Every number comes from Reach.
    public sealed partial class OneWindowView
    {
        /// <summary>What is in reach now (the game asks Reach.Ask with its world and his place); null: the make side shows nothing to make</summary>
        public Func<Reach> ReachNow;
        /// <summary>The game's world, for a cancel's give-back (the rest at his feet)</summary>
        public IWorldNear World;
        /// <summary>The queue: the game ticks it (it runs with the window shut too) and gives the thing when a make is done (Queue.Done)</summary>
        public readonly MakeQueue Queue = new MakeQueue();
        /// <summary>A reason the game holds a recipe back though its parts are there (already worn, no place for it), or ""</summary>
        public Func<Recipe, string> HeldBack = _ => "";
        /// <summary>A make was started (for the gate and the log)</summary>
        public event Action<Recipe> Started;

        int tab, pointedTile = -1, pointedCancel = -1;
        Text partsText, queueTitle; readonly List<Text> markText = new List<Text>(); readonly List<Image> markBack = new List<Image>();
        readonly List<(Image back, Text name)> tabs = new List<(Image, Text)>();
        sealed class Tile { public RectTransform Rt; public Image Back; public Image[] Solid, Dashed; public Text Name, Note; }
        readonly List<Tile> tiles = new List<Tile>();
        sealed class Row { public RectTransform Rt; public Text Name; public RectTransform Bar, Fill; public Image Cancel; public Text X; }
        readonly List<Row> rows = new List<Row>();
        List<Tab> TabsInOrder { get { var l = new List<Tab>(Book.Tabs); l.Sort((a, b) => a.Order.CompareTo(b.Order)); return l; } }
        int TilesShown => 3 * Look.TileRows;
        const int QueueRows = 4;

        /// <summary>The recipes of the tab shown, in row order (only rows marked shown)</summary>
        public List<Recipe> InTab()
        {
            var t = TabsInOrder; if (t.Count == 0) return new List<Recipe>();
            string id = t[Mathf.Clamp(tab, 0, t.Count - 1)].Id; return Book.Listed().FindAll(r => r.Tab == id);
        }
        public int TabShown => tab;
        public void ShowTab(int i) { tab = Mathf.Clamp(i, 0, Mathf.Max(0, Book.Tabs.Count - 1)); pointedTile = -1; }

        void MakeSide()
        {
            var st = Book.Stations;
            for (int i = 0; i < st.Count; i++) { var r = Look.Mark(i, st.Count); var b = Box(win, "station " + st[i].Id, C(0, 0, 0, 0.3f)); Put(b.rectTransform, r); Dashes(b.rectTransform, edge, false); markBack.Add(b); var t = Write(b.rectTransform, 14, TextAnchor.MiddleCenter, dimInk, default); Stretch(t.rectTransform, 2f); t.text = st[i].Name; markText.Add(t); }
            var ts = TabsInOrder;
            for (int i = 0; i < ts.Count; i++) { var r = Look.TabAt(i, ts.Count); var b = Box(win, "tab " + ts[i].Id, C(0, 0, 0, 0.3f)); Put(b.rectTransform, r); var t = Write(b.rectTransform, 16, TextAnchor.MiddleCenter, pale, default); Stretch(t.rectTransform, 2f); t.text = ts[i].Name; tabs.Add((b, t)); }
            for (int i = 0; i < TilesShown; i++)
            {
                var r = Look.Tile(i); var o = new Tile(); o.Back = Box(win, "recipe", C(0, 0, 0, 0.3f)); o.Rt = o.Back.rectTransform; Put(o.Rt, r);
                o.Solid = Dashes(o.Rt, edge, false); o.Dashed = Dashes(o.Rt, edge, true);
                o.Name = Write(o.Rt, 17, TextAnchor.UpperCenter, ink, default); Stretch(o.Name.rectTransform, 8f); o.Name.horizontalOverflow = HorizontalWrapMode.Wrap;
                o.Note = Write(o.Rt, 13, TextAnchor.LowerCenter, dimInk, default); Stretch(o.Note.rectTransform, 6f); o.Note.horizontalOverflow = HorizontalWrapMode.Wrap;
                tiles.Add(o);
            }
            var pb = Box(win, "parts", C(24, 27, 31, 0.9f)); Put(pb.rectTransform, Look.Parts);
            partsText = Write(win, 17, TextAnchor.UpperLeft, ink, new Rect(Look.Parts.x + 14f, Look.Parts.y + 10f, Look.Parts.width - 28f, Look.Parts.height - 20f));
            partsText.horizontalOverflow = HorizontalWrapMode.Wrap; partsText.supportRichText = true;
            var q = Look.Queue; var qb = Box(win, "making", C(24, 27, 31, 0.9f)); Put(qb.rectTransform, q);
            queueTitle = Write(win, 16, TextAnchor.MiddleLeft, pale, new Rect(q.x + 12f, q.y + 4f, q.width - 24f, 20f));
            for (int i = 0; i < QueueRows; i++)
            {
                var rr = QueueRow(i); var o = new Row();
                o.Rt = Group(win, "making " + i); Put(o.Rt, rr);
                o.Name = Write(win, 15, TextAnchor.MiddleLeft, ink, default); Put(o.Name.rectTransform, new Rect(rr.x, rr.y, 190f, rr.height)); // the window's own coordinates, as the bar and the cancel (inside the row it sat off the panel)
                o.Bar = Box(win, "time", C(20, 20, 20, 0.9f)).rectTransform; Put(o.Bar, new Rect(rr.x + 196f, rr.y + 8f, rr.width - 196f - 34f, 6f));
                o.Fill = Box(win, "time done", ink).rectTransform; Put(o.Fill, new Rect(rr.x + 196f, rr.y + 8f, 0f, 6f));
                o.Cancel = Box(win, "cancel", C(60, 30, 28, 0.9f)); Put(o.Cancel.rectTransform, CancelRect(i));
                o.X = Write(o.Cancel.rectTransform, 15, TextAnchor.MiddleCenter, ink, default); Stretch(o.X.rectTransform, 0f); o.X.text = "x";
                rows.Add(o);
            }
        }
        Rect QueueRow(int i) { var q = Look.Queue; return new Rect(q.x + 12f, q.y + 26f + i * 23f, q.width - 24f, 22f); }
        Rect CancelRect(int i) { var r = QueueRow(i); return new Rect(r.xMax - 22f, r.y, 22f, 20f); }

        /// <summary>A recipe's state as the tile shows it: Yes (lit), Short or held back (dim), NoStation (dashed)</summary>
        public Reach.Can StateOf(Reach reach, Recipe k)
        {
            if (reach == null) return Reach.Can.NoStation;
            var s = reach.State(k); if (s == Reach.Can.Yes && HeldBack(k).Length > 0) return Reach.Can.Short; return s;
        }

        // a click on the make side; true: it was there (the pack logic does not see it)
        bool MakeClick(Vector2 p, Pointer m)
        {
            if (!OnScreen(Look.Right).Contains(p)) { pointedTile = -1; pointedCancel = -1; return false; }
            var ts = TabsInOrder; pointedTile = -1; pointedCancel = -1;
            var list = InTab();
            for (int i = 0; i < tiles.Count && i < list.Count; i++) if (OnScreen(Look.Tile(i)).Contains(p)) pointedTile = i;
            for (int i = 0; i < QueueRows && i < Queue.Jobs.Count; i++) if (OnScreen(CancelRect(i)).Contains(p)) pointedCancel = i;
            if (!m.LeftDown) return true;
            for (int i = 0; i < ts.Count; i++) if (OnScreen(Look.TabAt(i, ts.Count)).Contains(p)) { ShowTab(i); return true; }
            if (pointedCancel >= 0) { var j = Queue.Jobs[pointedCancel]; Queue.Cancel(j, Inv, World); pointedCancel = -1; return true; }
            if (pointedTile >= 0) StartMake(list[pointedTile]);
            return true;
        }
        /// <summary>Start a make as a click on its tile does: paid now, in the queue; refused (and said) when it cannot be made now</summary>
        public bool StartMake(Recipe k)
        {
            var reach = ReachNow != null ? ReachNow() : null;
            if (reach == null) { No("nothing can be made here"); return false; }
            var s = StateOf(reach, k);
            if (s == Reach.Can.NoStation) { No($"{k.Name} needs the {Book.StationOf(k.Station)?.Name ?? k.Station} in reach"); return false; }
            string held = HeldBack(k); if (held.Length > 0) { No($"{k.Name}: {held}"); return false; }
            if (s == Reach.Can.Short) { No($"{k.Name}: still needs {Missing(reach, k)}"); return false; }
            var j = Queue.Start(reach, k, true); if (j == null) { No($"{k.Name}: something went missing"); return false; }
            Started?.Invoke(k); return true;
        }
        string Missing(Reach reach, Recipe k)
        {
            var l = new List<string>(); foreach (var (id, have, need) in reach.Needs(k)) if (have < need) l.Add($"{NameOf(id)} {have} / {need}"); return string.Join(", ", l);
        }

        void DrawMake()
        {
            var reach = ReachNow != null ? ReachNow() : null;
            var st = Book.Stations;
            for (int i = 0; i < st.Count; i++) { bool lit = reach != null && reach.StationNear(st[i].Id); markText[i].color = lit ? ink : dimInk; markBack[i].color = lit ? C(46, 70, 52, 0.9f) : C(0, 0, 0, 0.3f); }
            for (int i = 0; i < tabs.Count; i++) { bool on = i == tab; tabs[i].back.color = on ? C(52, 58, 66, 0.95f) : C(0, 0, 0, 0.3f); tabs[i].name.color = on ? ink : dimInk; }
            var list = InTab();
            for (int i = 0; i < tiles.Count; i++)
            {
                var o = tiles[i]; bool has = i < list.Count; o.Rt.gameObject.SetActive(has); if (!has) continue;
                var k = list[i]; var s = StateOf(reach, k); bool on = i == pointedTile;
                o.Name.text = k.Name; string held = HeldBack(k);
                o.Note.text = s == Reach.Can.NoStation ? $"needs {Book.StationOf(k.Station)?.Name ?? k.Station}" : held.Length > 0 ? held : s == Reach.Can.Short ? "short of a part" : "click to make";
                var c = s == Reach.Can.Yes ? (on ? ink : pale) : on ? pale : C(96, 104, 114, 0.55f);
                foreach (var e in o.Solid) { e.enabled = s != Reach.Can.NoStation; e.color = c; }
                foreach (var e in o.Dashed) { e.enabled = s == Reach.Can.NoStation; e.color = c; }
                o.Back.color = s == Reach.Can.Yes ? C(34, 44, 38, 0.9f) : C(0, 0, 0, 0.25f);
                o.Name.color = s == Reach.Can.Yes ? ink : dimInk;
            }
            partsText.text = pointedTile >= 0 && pointedTile < list.Count ? Parts(reach, list[pointedTile]) : "Point at a recipe to see its parts.";
            queueTitle.text = Queue.Jobs.Count == 0 ? "MAKING: nothing" : Queue.Waiting ? $"MAKING: waiting, the {Book.StationOf(Queue.Jobs[0].Recipe.Station)?.Name ?? "station"} is out of reach" : "MAKING";
            for (int i = 0; i < rows.Count; i++)
            {
                var o = rows[i]; bool has = i < Queue.Jobs.Count; o.Rt.gameObject.SetActive(has); o.Name.gameObject.SetActive(has); o.Bar.gameObject.SetActive(has); o.Fill.gameObject.SetActive(has); o.Cancel.gameObject.SetActive(has);
                if (!has) continue;
                var j = Queue.Jobs[i]; o.Name.text = j.Recipe.Name + (i > 0 ? "  (next)" : ""); o.Name.color = i == 0 && Queue.Waiting ? moving : ink;
                float done = j.Total > 0f ? Mathf.Clamp01(1f - j.Left / j.Total) : 1f; o.Fill.sizeDelta = new Vector2(o.Bar.sizeDelta.x * done, 6f);
                o.Cancel.color = i == pointedCancel ? red : C(60, 30, 28, 0.9f);
            }
        }
        string Parts(Reach reach, Recipe k)
        {
            var sb = new System.Text.StringBuilder(); sb.Append(k.Name).Append(k.GivesN > 1 ? $"  (makes {k.GivesN})" : "").Append('\n');
            if (reach == null) return sb.ToString();
            foreach (var (id, have, need) in reach.Needs(k))
            {
                string line = $"{NameOf(id)}  {have} / {need}";
                sb.Append(have >= need ? line : $"<color=#E05C50>{line}</color>").Append('\n');
            }
            var st = Book.StationOf(k.Station); if (st != null && !st.Always) sb.Append(reach.StationNear(st.Id) ? $"at the {st.Name}: in reach\n" : $"<color=#E05C50>needs the {st.Name} in reach</color>\n");
            var sub = reach.SubPart(k); if (sub != null) sb.Append($"{sub.Name} can be made first, from what is here");
            string held = HeldBack(k); if (held.Length > 0) sb.Append($"\n{held}");
            return sb.ToString();
        }

        // ---- for the gates ----
        public string PartsWritten => partsText ? partsText.text : "";
        public string QueueWritten => queueTitle ? queueTitle.text : "";
        public Rect TileRect(int i) => OnScreen(Look.Tile(i));
        public Rect TabRect(int i) => OnScreen(Look.TabAt(i, Book.Tabs.Count));
        public Rect CancelRectOnScreen(int i) => OnScreen(CancelRect(i));
        public bool StationLit(int i) => i >= 0 && i < markText.Count && markText[i].color == ink;
        public int TileOf(string recipe) => InTab().FindIndex(r => r.Id == recipe);
        public int TabOf(string recipe) { var k = Book.RecipeOf(recipe); return k == null ? -1 : TabsInOrder.FindIndex(t => t.Id == k.Tab); }
    }
}
