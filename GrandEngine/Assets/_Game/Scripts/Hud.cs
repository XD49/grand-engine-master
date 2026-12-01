using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Graybox HUD (IMGUI on purpose: throwaway until the fun gate passes).
    // Heat and the ceiling are never shown during a burn; only the black box shows them afterwards.
    public partial class Hud : MonoBehaviour
    {
        string flash = "";
        Color flashColor;
        float flashT;
        string pop = "", popSub = ""; Color popColor; float popT;
        GUIStyle big, huge, mid, small, center;
        static readonly List<Rect> uiRects = new List<Rect>();

        // True when the mouse is over a HUD panel (so clicks don't build through it).
        public static bool OverUI(Vector2 mouse)
        {
            if (In.FakeMouseWorld.HasValue) return false; // the bot clicks the world
            var p = new Vector2(mouse.x, Screen.height - mouse.y);
            foreach (var r in uiRects) if (r.Contains(p)) return true;
            return false;
        }

        void Start()
        {
            System.Action<string, Color> f = (s, c) => { flash = s; flashColor = c; flashT = 2.6f; };
            EngineCore.I.Flash = f;
            EngineCore.I.OnBar = p => { Shift.I?.Shipped(p); AddFloat(p); }; // v7.3: the quota counts smelted bars (coal is fuel only)
            EngineCore.I.OnMilestone = (bar, m) =>
            {
                int fi = (int)bar - 3; int nx = GameState.NextMilestone(fi);
                pop = $"{BarName(bar)} x{m}!"; popSub = $"{GameState.Smelted[fi]} smelted this run: each now scores {GameState.BarScore(bar):N0}" + (nx > 0 ? $"   next x{m * 2} at {nx}" : "");
                popColor = new Color(1f, 0.85f, 0.3f); popT = 2.2f; Sfx.Milestone(); IsoCamera.Kick(0.25f);
                flash = $"MILESTONE   {BarName(bar)} x{m}"; flashColor = new Color(1f, 0.85f, 0.3f); flashT = 2.6f;
            };
            if (Shift.I) Shift.I.Flash = f;
            EngineTree.OnLevel = OnEngineLevel;
            var cl = EngineCore.I.Combos;
            var prevC = cl.OnCombo; var prevB = cl.OnBreak;
            cl.OnCombo = (d, m, bonus, disc) =>
            {
                prevC?.Invoke(d, m, bonus, disc);
                Telemetry.Log("combo", "name", d.name, "mult", m, "bonus", bonus, "discovered", disc, "streak", cl.Streak, "in_red", EngineCore.I.InRed);
                pop = (disc ? "DISCOVERED: " : "") + d.name.ToUpper() + $"  x{m:0.0#}";
                popSub = $"+{bonus:0} fuel    streak {cl.Streak}" + (cl.Tier > 0 ? "  " + ComboLine.TierName(cl.Tier) : "");
                popColor = TierColor(cl.Tier, disc);
                popT = 1.6f;
                ComboBurst();
            };
            cl.OnBreak = () => { prevB?.Invoke(); Telemetry.Log("streak_break", "streak", cl.Streak); pop = "STREAK BROKEN"; popSub = "the line overflowed"; popColor = new Color(0.65f, 0.65f, 0.68f); popT = 1.2f; };
        }

        void Update()
        {
            var e = EngineCore.I;
            if (In.Down(K.Confirm)) e.CloseReport();
            // any key or click closes the black box (after a short beat, so the last push doesn't skip it)
            if (e.State == EngineState.Report && e.ReportAge > 0.6f)
            {
                var kb = UnityEngine.InputSystem.Keyboard.current; var ms = UnityEngine.InputSystem.Mouse.current;
                if ((kb != null && kb.anyKey.wasPressedThisFrame) || (ms != null && (ms.leftButton.wasPressedThisFrame || ms.rightButton.wasPressedThisFrame))) e.CloseReport();
            }
            WindowsUpdate();
            flashT -= Time.unscaledDeltaTime;
            popT -= Time.unscaledDeltaTime;
            BurnFxUpdate(Time.unscaledDeltaTime);
        }

        void Styles()
        {
            if (big != null) return;
            float s = Screen.height / 1080f;
            huge = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(84 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(44 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            mid = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * s), fontStyle = FontStyle.Bold };
            small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18 * s), wordWrap = true };
            center = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
            GUI.skin.button.fontSize = Mathf.RoundToInt(18 * s);
        }

        Rect Panel(Rect r) { uiRects.Add(r); Fill(r, new Color(0, 0, 0, 0.45f)); return r; }

        void OnGUI()
        {
            if (Event.current.type == EventType.Layout) uiRects.Clear();
            Styles();
            var e = EngineCore.I;
            var en = Engineer.I;
            var sh = Shift.I;
            var b = Builder.I;
            float s = Screen.height / 1080f;
            float W = Screen.width, H = Screen.height;

            // ---- Top left: shift, quota, omen, streak, wallet
            var tl = Panel(new Rect(12 * s, 12 * s, 430 * s, 246 * s));
            float x = tl.x + 12 * s, y = tl.y + 8 * s, w = tl.width - 24 * s;
            float integ = GameState.Integrity / EngineTree.IntegrityCap;
            GUI.Label(new Rect(x, y, w, 30 * s), $"ENGINE STAGE {sh.index + 1}", mid); y += 30 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), $"Integrity {GameState.Integrity:0}/{EngineTree.IntegrityCap:0}  (meltdowns, bites crack it)", small); y += 22 * s;
            Bar(new Rect(x, y, w, 8 * s), integ, integ > 0.5f ? new Color(0.55f, 0.85f, 1f) : integ > 0.25f ? new Color(1f, 0.7f, 0.25f) : new Color(1f, 0.3f, 0.2f)); y += 12 * s;
            // v7.4 C: the score rolls up instead of jumping
            if (sh.shipped < shownShipped || sh.index != shownStage) { shownShipped = sh.shipped; shownStage = sh.index; }
            shownShipped = Mathf.MoveTowards(shownShipped, sh.shipped, Mathf.Max(20f, (sh.shipped - shownShipped) * 4f) * Time.unscaledDeltaTime);
            float shownK = sh.quota <= 0 ? 1 : Mathf.Clamp01(shownShipped / sh.quota);
            GUI.Label(new Rect(x, y, w, 24 * s), $"Wake the next stage: smelt {sh.quota:N0}   score {shownShipped:N0}", small); y += 24 * s;
            Bar(new Rect(x, y, w, 10 * s), shownK, sh.Progress >= 1 ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.6f, 0.2f));
            DrawFloats(new Vector2(x + w + 70 * s, y), s); y += 14 * s; // v7.4.1: floaters rise beside the panel, not over the next line
            GUI.Label(new Rect(x, y, w, 46 * s), $"Omen: {Omens.Name}. {Omens.Text}", small); y += 42 * s;
            if (Tune.Combos)
            {
                GUI.Label(new Rect(x, y, w, 24 * s), ArmStatus(), small); y += 24 * s;
                int rackN = 0; foreach (var rk in Rack.All) rackN += rk.items.Count;
                GUI.Label(new Rect(x, y, w, 24 * s), Rack.All.Count == 0 ? $"No stoking rack placed yet ({Quick.KeyFor(BKind.Rack)})" : $"Racks {Rack.All.Count}: {rackN} cards ready", small);
                y += 24 * s;
            }
            GUI.Label(new Rect(x, y, w, 30 * s), (Power.Blackout > 0 ? $"BLACKOUT {Power.Blackout:0}s" : $"Power x{Power.Level:0.##}  field {Power.Radius:0}m" + EngineWord()) + $"    Embers {GameState.Embers}" + (GameState.Catalysts > 0 ? $"    Charges {GameState.Catalysts} (C)" : "") + $"    Carry {en.carry.Count}", small);
            if (Tech.Active != null) { y += 26 * s; GUI.Label(new Rect(x, y, w, 26 * s), $"Researching {Tech.Active.name}: {Tech.ActiveProgress * 100:0}%  ({Tech.ResearchTime(Tech.Active) - Tech.ActiveT:0}s left)" + (Tech.Queue.Count > 0 ? $"   +{Tech.Queue.Count} queued" : ""), small); }
            else if (Tech.Queue.Count > 0) { y += 26 * s; GUI.Label(new Rect(x, y, w, 26 * s), $"Research queue: {Tech.Waiting.name} waits for {Tech.CostText(Tech.Waiting, true)}", small); }

            // ---- Top right: the engine
            float bw = 400 * s;
            var tr = Panel(new Rect(W - bw - 12 * s, 12 * s, bw, 266 * s));
            x = tr.x + 12 * s; y = tr.y + 8 * s; w = tr.width - 24 * s;
            GUI.Label(new Rect(x, y, w, 28 * s), $"ENGINE  coal {e.Count}/{GameState.Capacity}   ore {e.ForgeIn}/{GameState.Hopper}", mid); y += 30 * s;
            Bar(new Rect(x, y, w, 14 * s), e.Fill, e.Fill >= 1f ? new Color(1f, 0.35f, 0.2f) : new Color(0.25f, 0.8f, 0.85f)); y += 20 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), $"Factory {GameState.ValuePerMinute:N0}/min  (best {GameState.BestPerMinute:N0})", small); y += 24 * s;
            if (e.Sockets > 0 || GameState.Catalysts > 0) { GUI.Label(new Rect(x, y, w, 24 * s), $"Charges socketed {e.Sockets}/{Tech.SocketCap}  x{e.CatalystMult:0.00}   blast {e.BlastRadius:0} m", small); y += 26 * s; }
            GUI.Label(new Rect(x, y, w, 24 * s), $"Ore hopper {e.ForgeIn}/{GameState.Hopper}   yield x{GameState.ForgeYield:0.0#}   variety x{e.Variety:0.0}", small); y += 24 * s;
            GUI.Label(new Rect(x, y, w, 22 * s), $"Bar tray {e.output.Count}/{Tune.TrayCap}" + (e.TrayFull ? "  FULL: no ore goes in" : ""), small); y += 24 * s;
            GUI.Label(new Rect(x, y, w, 24 * s), MilestoneText(), small); y += 26 * s;
            GUI.Label(new Rect(x, y, w, 50 * s), QueueText(e), small);
            XpStrip(tr.x, tr.yMax + 6 * s, tr.width, s);
            FloorStrip(tr.x, tr.yMax + 46 * s, tr.width, s);
            FightStrip(tr.x, tr.yMax + 82 * s, tr.width, s);
            PileLabels(s);

            // ---- Centre: the burn panel (toy-style), card hand, combo table
            if (e.Running) BurnUI(e, en, s, W, H);

            // ---- Bottom: hotbar, hint, controls
            if (!e.Running && !Fight.On) Quickbar(s, W, H);
            FightHud(s, W, H);
            if (!b.on && Ruin.Hover != null) GUI.Label(new Rect(0, H - 282 * s, W, 28 * s), Ruin.Hover.HintText, new GUIStyle(center) { fontStyle = FontStyle.Bold });
            if (b.on) GUI.Label(new Rect(0, H - 282 * s, W, 28 * s), $"BUILD: {GameState.BNames[(int)b.sel].Replace(" x10", "")}  facing {"NESW"[b.dir]}   {b.Status}", new GUIStyle(center) { fontStyle = FontStyle.Bold });

            if (en.MineProgress > 0) Bar(new Rect(W / 2 - 100 * s, H - 124 * s, 200 * s, 10 * s), en.MineProgress, new Color(1f, 0.6f, 0.2f));
            GUI.Label(new Rect(0, H - 110 * s, W, 34 * s), en.Hint, new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter });
            if (!e.Running && en.ShipHold > 0) Bar(new Rect(W / 2 - 100 * s, H - 80 * s, 200 * s, 10 * s), en.ShipHold, new Color(1f, 0.55f, 0.15f));
            string ctrl = Fight.On && !e.Running ? "WASD move    SHIFT run    MOUSE look    LEFT fire    RIGHT aim    " + (StrikeCall.Unlocked ? "Q hold + E: Power Stroke    " : "") + "E gather / mine / take    H build mode"
                : e.Running
                ? "HOLD Q rev, E shift (or hold SPACE, let go)    Click cards (1-6) to feed" + (Tune.Combos ? "    RIGHT-CLICK combo arm" : "") + "    HOLD F ship    V vent"
                : b.on ? "Left-drag lay belts (straight; draw across a belt to cross it)    Right-click pick up    R rotate    1-0 pick    B exit build"
                : "WASD walk    E hand work    1-0 / B build    TAB inventory    T tech tree    HOLD F ignite" + (GameState.Catalysts > 0 ? "    C charge" : "") + "    Z/X camera    Y burn cam    H fight mode    F9 note";
            GUI.Label(new Rect(0, H - 70 * s, W, 30 * s), ctrl, center);

            // Hover info for splitters
            if (!b.on && In.MouseGround(out var mp) && Grid.At(Grid.ToTile(mp)) is Splitter so)
            {
                var m = Event.current.mousePosition;
                GUI.Label(new Rect(m.x + 16, m.y, 420 * s, 26 * s), $"Splitter: {so.FilterName}  (click to change)", mid);
            }
            else if (!b.on && !WindowOpen && In.MouseGround(out var mp3) && Grid.At(Grid.ToTile(mp3)) is Forge fg)
            {
                var m = Event.current.mousePosition;
                GUI.Label(new Rect(m.x + 16, m.y, 900 * s, 26 * s), fg.Info, mid);
            }
            else if (!b.on && !WindowOpen && In.MouseGround(out var mp2) && Grid.At(Grid.ToTile(mp2)) is Assembler asm)
            {
                var m = Event.current.mousePosition;
                GUI.Label(new Rect(m.x + 16, m.y, 900 * s, 26 * s), asm.Info, mid);
            }

            if (popT > 0 && !e.Running)
            {
                float k = Mathf.Clamp01(popT / 0.4f), grow = 1f + 0.25f * Mathf.Clamp01((popT - 1.3f) / 0.3f);
                var c = popColor; c.a = k;
                var st = new GUIStyle(big) { fontSize = Mathf.RoundToInt(52 * s * grow) }; st.normal.textColor = c;
                GUI.Label(new Rect(0, H * 0.4f - (1.6f - popT) * 30 * s, W, 70 * s), pop, st);
                var st2 = new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter }; st2.normal.textColor = new Color(1, 1, 1, k);
                GUI.Label(new Rect(0, H * 0.4f + 60 * s - (1.6f - popT) * 30 * s, W, 34 * s), popSub, st2);
            }

            if (flashT > 0)
            {
                var c = flashColor; c.a = Mathf.Clamp01(flashT);
                var st = new GUIStyle(big); st.normal.textColor = c;
                GUI.Label(new Rect(0, e.Running ? H * 0.5f : H * 0.26f, W, 70 * s), flash, st);
            }

            if (e.State == EngineState.Report && e.Last != null) BlackBox(e.Last, s, W, H);
            if (!sh.Modal) { CraftQueue(s, W, H); Windows(s, W, H); }
            Modals(sh, s, W, H);
        }

        void Modals(Shift sh, float s, float W, float H)
        {
            if (sh.pendingOffer != null)
            {
                var r = Panel(new Rect(W / 2 - 300 * s, H / 2 - 120 * s, 600 * s, 220 * s));
                Fill(r, new Color(0.1f, 0.03f, 0.15f, 0.8f));
                GUI.Label(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), "OMEN: " + sh.pendingOffer.name.ToUpper(), big);
                GUI.Label(new Rect(r.x + 20 * s, r.y + 74 * s, r.width - 40 * s, 50 * s), sh.pendingOffer.text, center);
                if (GUI.Button(new Rect(r.x + 40 * s, r.y + 140 * s, 240 * s, 50 * s), "Accept")) sh.AnswerOffer(true);
                if (GUI.Button(new Rect(r.xMax - 280 * s, r.y + 140 * s, 240 * s, 50 * s), "Refuse")) sh.AnswerOffer(false);
            }
            else if (sh.picks != null)
            {
                var r = Panel(new Rect(W / 2 - 420 * s, H / 2 - 140 * s, 840 * s, 260 * s));
                Fill(r, new Color(0.03f, 0.12f, 0.06f, 0.8f));
                GUI.Label(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), $"THE ENGINE WAKES  -  STAGE {sh.index + 2}", big);
                GUI.Label(new Rect(r.x, r.y + 66 * s, r.width, 30 * s), $"Next stage wants {(long)(Tune.FirstQuota * Pacing.Quota * Mathf.Pow(Tune.QuotaGrowth, sh.index + 1)):N0} shipped. Pick a gift from the relic:", center);
                for (int i = 0; i < sh.picks.Count; i++)
                    if (GUI.Button(new Rect(r.x + 30 * s + i * 265 * s, r.y + 120 * s, 250 * s, 100 * s), sh.picks[i].name)) { sh.Pick(i); break; }
            }
            else if (sh.over)
            {
                var r = Panel(new Rect(W / 2 - 340 * s, H / 2 - 120 * s, 680 * s, 220 * s));
                Fill(r, new Color(0.15f, 0.03f, 0.02f, 0.85f));
                GUI.Label(new Rect(r.x, r.y + 14 * s, r.width, 50 * s), "THE ENGINE GOES DARK", big);
                GUI.Label(new Rect(r.x + 20 * s, r.y + 74 * s, r.width - 40 * s, 60 * s), $"Its integrity broke at stage {sh.index + 1}.  Burns {GameState.Runs}, meltdowns {GameState.Meltdowns}, redlines {GameState.Redlines}, research {Tech.Done.Count}.\nEngine level {EngineTree.Level}: it leaves {EngineTree.CoresThisRun} cores (you have {EngineTree.Cores}). Spend them on relics (G) once it wakes.", center);
                if (GUI.Button(new Rect(r.x + r.width / 2 - 150 * s, r.y + 150 * s, 300 * s, 50 * s), "Wake it again (ENTER)")) Shift.Restart();
            }
        }

        void BlackBox(RunReport r, float s, float W, float H)
        {
            var rect = Panel(new Rect(W / 2 - 340 * s, H / 2 - 180 * s, 680 * s, 380 * s));
            Fill(rect, new Color(0, 0, 0, 0.5f));
            float x = rect.x + 20 * s, y = rect.y + 14 * s;
            GUI.Label(new Rect(x, y, 640 * s, 34 * s), r.melted ? "BLACK BOX  -  MELTDOWN" : r.redline ? "BLACK BOX  -  REDLINE SHIP" : "BLACK BOX  -  SHIPPED", mid);
            y += 40 * s;
            var g = new Rect(x, y, 640 * s, 150 * s);
            Fill(g, new Color(0, 0, 0, 0.5f));
            float top = 0; foreach (var h0 in r.heatTrace) top = Mathf.Max(top, h0);
            float max = Mathf.Max(r.ceiling * 1.3f, top * 1.1f, 1f);
            int n = r.heatTrace.Count;
            for (int i = 0; i < n; i++)
            {
                float h = Mathf.Min(r.heatTrace[i], max);
                float bwid = g.width / Mathf.Max(n, 1);
                Fill(new Rect(g.x + i * bwid, g.y + g.height * (1 - h / max), Mathf.Max(bwid - 1, 1), g.height * h / max), Color.Lerp(new Color(1f, 0.5f, 0.1f), Color.white, h / r.ceiling * 0.6f));
            }
            Fill(new Rect(g.x, g.y + g.height * (1 - r.ceiling / max), g.width, 2 * s), new Color(1f, 0.3f, 0.2f));
            GUI.Label(new Rect(g.x + 6 * s, g.y + g.height * (1 - r.ceiling / max) - 22 * s, 300 * s, 22 * s), "red zone starts", small);
            float gy = g.y + g.height * (1 - Mathf.Min(r.grace, max) / max), ly = g.y + g.height * (1 - Mathf.Min(r.limit, max) / max);
            Fill(new Rect(g.x, gy, g.width, 2 * s), new Color(1f, 0.75f, 0.3f, 0.8f));
            Fill(new Rect(g.x, ly, g.width, 3 * s), Color.white);
            GUI.Label(new Rect(g.xMax - 300 * s, ly - 22 * s, 300 * s, 22 * s), "the real limit this run", new GUIStyle(small) { alignment = TextAnchor.UpperRight });
            GUI.Label(new Rect(x, rect.yMax - 60 * s, 640 * s, 22 * s), $"Red zone at {r.ceiling:0}. Safe margin to {r.grace:0}, then the limit hid at {r.limit:0}.   Shifts: {ShiftWord(r)}", small);
            y += 160 * s;
            if (r.melted)
            {
                GUI.Label(new Rect(x, y, 640 * s, 50 * s), $"The chamber is lost and the factory blacks out.   The engine cracked -{r.crack:0}% (integrity {GameState.Integrity:0}%).", small); y += 28 * s;
                GUI.Label(new Rect(x, y, 640 * s, 50 * s), r.catalysts > 0 ? $"{r.catalysts} charge(s) burned. Blast {r.blast:0} m wrecked {r.wrecked} building(s)." : $"Small blast ({r.blast:0} m), {r.wrecked} wrecked.", small);
            }
            else
            {
                if (Tune.Combos) GUI.Label(new Rect(x, y, 640 * s, 50 * s), $"Fuel {r.fuel:0} x variety {r.variety:0.0} x overdrive {r.mult:0.#}" + (r.catMult != 1f ? $" x charges {r.catMult:0.00}" : "") + (r.redline ? " x REDLINE 1.3" : "") + $" = {r.payout:N0}", small);
                else GUI.Label(new Rect(x, y, 640 * s, 50 * s), r.forged > 0
                    ? $"{r.oreIn} ore x overdrive {r.mult:0.##} x yield {GameState.ForgeYield:0.0#}" + (r.fireTier > 0 ? $" x {ComboLine.TierName(r.fireTier).ToLower()} {Tune.FireYield[r.fireTier]:0.##}" : "") + (r.hot > 0 ? $" x hot {1f + EngineTree.HotStep * r.hot:0.00}" : "") + $" = {r.forged} bars (+{r.batchValue:N0} to the stage), smelting in ~{r.batchSecs:0}s\nBest perfect streak {r.bestPerfect}"
                    : "No ore in the hopper: the coal burned for nothing. Load ore to smelt bars (bars fill the quota).", small);
                y += 50 * s;
                if (Tune.Combos) GUI.Label(new Rect(x, y - 24 * s, 640 * s, 26 * s), $"Combos {r.combos}, best fire streak {r.bestStreak}, combo bonus +{r.comboBonus:0} fuel (inside the fuel above)", small);
                GUI.Label(new Rect(x, y, 640 * s, 26 * s), $"Pushes {r.steps.Count}.   {r.endOdds * 100:0}% of the way to the limit" + (r.redline ? "  (60%+ = Redline)" : "") + (r.embers > 0 ? $"   Ember shards +{r.embers}" : "   No embers (clean shifts in the red give them)") + (r.mended > 0 ? $"   mended +{r.mended:0.#}%" : ""), small);
            }
            GUI.Label(new Rect(x, rect.yMax - 34 * s, 640 * s, 26 * s), $"Vents {r.vents}.   Press any key to continue", small);
        }

        static string ShiftWord(RunReport r)
        {
            int[] c = new int[4]; foreach (var x in r.shifts) c[x]++;
            return $"{c[2]} perfect, {c[1]} clean, {c[0]} short, {c[3]} over-rev";
        }

        // v8.1: the engine state next to power, so tending it is never a guess.
        static string EngineWord()
        {
            var e = EngineCore.I;
            if (!e || !e.EverLit || e.Running || e.Smelting) return "";
            if (e.Cold) return "  (ENGINE COLD: ignite it)";
            return e.ColdIn < 20f ? $"  (engine cold in {e.ColdIn:0}s)" : "";
        }

        static string ArmStatus()
        {
            if (ComboArm.All.Count == 0) return "No combo arm placed yet (craft one: TAB)";
            var a = ComboArm.NextReady();
            if (a != null) return $"Combo arm READY: {a.Loaded.name}  (Q)";
            int most = 0; foreach (var x in ComboArm.All) most = Mathf.Max(most, x.held.Count);
            return $"Combo arms {ComboArm.All.Count}: loading {most}/3";
        }

        static Color TierColor(int t, bool disc = false)
        {
            if (disc) return new Color(0.6f, 1f, 0.7f);
            if (t >= 4) return new Color(0.95f, 0.97f, 1f);
            return t >= 3 ? new Color(0.45f, 0.75f, 1f) : t == 2 ? new Color(1f, 0.55f, 0.15f) : t == 1 ? new Color(1f, 0.72f, 0.3f) : new Color(1f, 0.9f, 0.6f);
        }

        static string Short(OreType t) => t == OreType.Iron ? "Fe" : t == OreType.Copper ? "Cu" : t == OreType.Aurite ? "Au" : t == OreType.IronBar ? "Fe+" : t == OreType.CopperBar ? "Cu+" : t == OreType.AuriteCut ? "Au+" : t.ToString();

        static void Bar(Rect r, float v, Color c)
        {
            Fill(r, new Color(0, 0, 0, 0.55f));
            Fill(new Rect(r.x, r.y, r.width * Mathf.Clamp01(v), r.height), c);
        }

        static void Fill(Rect r, Color c)
        {
            var old = GUI.color; GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
