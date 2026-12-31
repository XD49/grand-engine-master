using System.Collections;
using System.Collections.Generic;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-1 step 3, the hook part: the builder against two pieces of "another file" that exist only in this check (one that stands
    // where he aims, one that aims by its own rule). Part of the grid-frame gate; the hammer is in the hand when it runs.
    public static partial class LoopTools
    {
        sealed class CheckExtraAt : IBuildExtraAt
        {
            public string Id => "check_bench"; public string Name => "CHECK BENCH"; public string Cost => "2 planks (a check's piece)";
            public Vector3 Size => new Vector3(1.6f, 0.9f, 0.7f);
            public bool Allow = true; public int OkAts, SetAts, BackAts, Plain; public Vector3 LastFoot; public float LastYaw; public readonly List<GameObject> Made = new List<GameObject>();
            public bool OkAt(Vector3 foot, float yaw, out string why) { OkAts++; LastFoot = foot; LastYaw = yaw; why = Allow ? "" : "the check says no"; return Allow; }
            public void SetAt(Vector3 foot, float yaw, out string why)
            {
                SetAts++; if (!Allow) { why = "the check says no"; return; }
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = "check bench"; g.transform.localScale = Size;
                g.transform.SetPositionAndRotation(foot + Vector3.up * (Size.y * 0.5f), Quaternion.Euler(0f, yaw, 0f)); Made.Add(g); Physics.SyncTransforms(); why = "";
            }
            public bool BackAt(Collider aimed, out string why)
            {
                BackAts++; why = ""; if (!aimed) return false; int i = Made.IndexOf(aimed.gameObject); if (i < 0) return false;
                var at = aimed.transform.position - Vector3.up * (Size.y * 0.5f); Made.RemoveAt(i); Object.Destroy(aimed.gameObject); BuildExtras.SayGone(Id, at); return true;
            }
            public bool Ok(out string why) { Plain++; why = ""; return true; }
            public void Set(out string why) { Plain++; why = ""; }
            public bool Back(out string why) { Plain++; why = ""; return false; }
        }
        sealed class CheckExtraPlain : IBuildExtra
        {
            public string Id => "check_hearth"; public string Name => "CHECK HEARTH"; public string Cost => "8 stones (a check's piece)";
            public bool Allow = true, BackMine; public int Oks, Sets, Backs;
            public bool Ok(out string why) { Oks++; why = Allow ? "" : "look at a fire"; return Allow; }
            public void Set(out string why) { Sets++; why = Allow ? "" : "look at a fire"; }
            public bool Back(out string why) { Backs++; why = ""; return BackMine; }
        }

        static IEnumerator GridExtrasChecks(GridBuild g, OneRig o)
        {
            var cam = o.Valley.Camera; var pl = o.Valley.Player.transform; int own = 0;
            // nothing in the list: the wheel walks the builder's own pieces only
            var start = g.Holding; var seen = new List<string>();
            for (int i = 0; i < 12; i++) { GridBuild.GateNext = true; yield return Frames(2); seen.Add(g.Holding.ToString()); if (g.Holding == start) { own = i + 1; break; } }
            Check(own > 0 && !seen.Contains("Extra") && BuildExtras.All.Count == 0 && g.MenuExtras("camp").Count == 0, $"X: the list empty: the wheel walks the builder's {own} pieces and nothing else");
            var bench = new CheckExtraAt(); var hearth = new CheckExtraPlain(); BuildExtras.All.Add(bench); BuildExtras.All.Add(hearth);
            int placed = 0, gone = 0; string pId = ""; Vector3 pAt = default; float pYaw = 0f;
            System.Action<string, Vector3, float> onPlaced = (id, at, yaw) => { placed++; pId = id; pAt = at; pYaw = yaw; }; System.Action<string, Vector3> onGone = (id, at) => gone++;
            BuildExtras.Placed += onPlaced; BuildExtras.Gone += onGone;
            // the wheel and the menu offer them after his own
            seen.Clear(); int round = 0; for (int i = 0; i < 16; i++) { GridBuild.GateNext = true; yield return Frames(2); seen.Add(g.Holding == GridBuild.Piece.Extra ? g.HeldExtra.Name : g.Holding.ToString()); if (g.Holding == start) { round = i + 1; break; } }
            int ib = seen.IndexOf("CHECK BENCH"); Check(round == own + 2 && ib >= 1 && seen[ib - 1] == "BigSlab" && seen[ib + 1] == "CHECK HEARTH" && seen[(ib + 2) % seen.Count] == "Slab", $"X: two in the list: the wheel walks {round} pieces, the two others after his own ({string.Join(", ", seen)})");
            var camp = g.MenuExtras("camp"); Check(camp.Count == 2 && camp[0] == bench && camp[1] == hearth && g.MenuExtras("walls").Count == 0, $"X: the menu lists both in the camp column (no row in pieces.csv: camp)");
            g.OpenMenu(); bool picked = g.MenuPick(bench); yield return Frames(2);
            Check(picked && g.HeldExtra == bench && !g.MenuOpen && g.LastLine.Contains("CHECK BENCH") && g.LastLine.Contains("2 planks"), $"X: picked in the menu it is the piece in the hammer ('{g.LastLine}')");
            // he aims at the ground 4 m ahead: the owner is asked every frame, the ghost is its box
            var fwd = Vector3.ProjectOnPlane(pl.forward, Vector3.up).normalized; var spot = pl.position + fwd * 4f; spot.y = o.Valley.Ground.SurfaceHeight(spot.x, spot.z); if (float.IsNaN(spot.y)) spot.y = pl.position.y;
            yield return GateInput.LookAt(cam, spot, 1f, 240); int ok0 = bench.OkAts; yield return Frames(5);
            float footOver = g.ExtraFoot.y - o.Valley.Ground.SurfaceHeight(g.ExtraFoot.x, g.ExtraFoot.z), footFar = Vector3.Distance(new Vector3(g.ExtraFoot.x, 0f, g.ExtraFoot.z), new Vector3(pl.position.x, 0f, pl.position.z));
            Check(bench.OkAts >= ok0 + 4 && bench.Plain == 0 && g.AimOk && g.ExtraGhost && Mathf.Abs(footOver) < 0.15f && footFar <= g.reachM && bench.LastFoot == g.ExtraFoot,
                $"X: aimed at the ground: OkAt asked each frame ({bench.OkAts - ok0} in 5), never the plain three ({bench.Plain}); the ghost box stands at the foot, on the ground ({footOver:0.00} m over it) {footFar:0.0} m from him ({(g.ExtraFoot - spot).magnitude:0.0} m from the spot the check looked for), yaw {g.ExtraYaw:0}");
            float yaw0 = g.ExtraYaw; GridBuild.GateTurn = true; yield return Frames(3);
            Check(Mathf.Abs(Mathf.DeltaAngle(yaw0 + 90f, g.ExtraYaw)) < 2f, $"X: R turns it a quarter ({yaw0:0} -> {g.ExtraYaw:0})");
            bench.Allow = false; yield return Frames(3); int set0 = g.ExtrasSet; GridBuild.GateLeft = true; yield return Frames(3);
            Check(!g.AimOk && g.AimWhy == "the check says no" && bench.SetAts == 0 && g.ExtrasSet == set0 && placed == 0 && g.LastLine.Contains("the check says no"), $"X: the owner says no: its word is shown and the left mouse sets nothing ('{g.LastLine}')");
            bench.Allow = true; yield return Frames(3); var foot = g.ExtraFoot; float yawSet = g.ExtraYaw; int builderPlaced = g.Placed; GridBuild.GateLeft = true; yield return Frames(3);
            Check(bench.SetAts == 1 && bench.Made.Count == 1 && g.ExtrasSet == set0 + 1 && placed == 1 && pId == "check_bench" && (pAt - foot).magnitude < 0.01f && Mathf.Abs(Mathf.DeltaAngle(pYaw, yawSet)) < 0.01f && g.Placed == builderPlaced,
                $"X: the left mouse: SetAt once, then Placed said once with its id, foot and yaw ('{pId}', yaw {pYaw:0}); no piece of the builder's was set");
            // the right mouse on it, with a piece of the builder's in the hammer
            g.Hold(GridBuild.Piece.Wall); yield return Frames(2);
            if (bench.Made.Count == 1) { yield return GateInput.LookAt(cam, bench.Made[0].transform.position, 1f, 240); yield return Frames(3); }
            int back0 = g.ExtrasBack, tb0 = g.TakenBack; GridBuild.GateRight = true; yield return Frames(3);
            Check(bench.BackAts >= 1 && bench.Made.Count == 0 && gone == 1 && g.ExtrasBack == back0 + 1 && g.TakenBack == tb0 && bench.Plain == 0, $"X: the right mouse on it (a wall in the hammer): BackAt took it back, Gone said once ('{g.LastLine}')");
            // the one that aims by its own rule
            g.OpenMenu(); g.MenuPick(hearth); yield return Frames(5);
            Check(g.HeldExtra == hearth && hearth.Oks >= 4 && g.AimOk && !g.ExtraGhost, $"X: the other kind: Ok asked each frame ({hearth.Oks}), no ghost from the builder");
            GridBuild.GateLeft = true; yield return Frames(3);
            Check(hearth.Sets == 1 && placed == 1, $"X: the left mouse: Set once; Placed is not said by the builder for this kind ({placed})");
            hearth.Allow = false; yield return Frames(3); GridBuild.GateLeft = true; yield return Frames(3);
            Check(!g.AimOk && g.AimWhy == "look at a fire" && hearth.Sets == 2 && g.LastLine.Contains("look at a fire"), $"X: its no and its word ('{g.LastLine}')");
            hearth.Allow = true; hearth.BackMine = true; back0 = g.ExtrasBack; GridBuild.GateRight = true; yield return Frames(3);
            Check(hearth.Backs >= 1 && g.ExtrasBack == back0 + 1, $"X: the right mouse: Back says it was one of its own ('{g.LastLine}')");
            hearth.BackMine = false;
            // its owner's switch goes off while it is held
            BuildExtras.All.Remove(hearth); yield return Frames(3);
            Check(g.Holding != GridBuild.Piece.Extra && g.Holding != GridBuild.Piece.None && g.HeldExtra == null, $"X: it leaves the list while held: the hammer holds a piece of the builder's again ({g.Holding})");
            BuildExtras.All.Remove(bench); BuildExtras.Placed -= onPlaced; BuildExtras.Gone -= onGone; foreach (var m in bench.Made) if (m) Object.Destroy(m);
            // ---- the two lines in the pack (home's yes): the hold of Q, and the by-hand BENCH row ----
            {
                bool hooked = LoopInventory.QClaimed != null && LoopInventory.HandBenchHidden != null; bool idle = hooked && LoopInventory.QClaimed();
                g.OpenMenu(); yield return Frames(2); bool open = hooked && LoopInventory.QClaimed(); GridBuild.GateMenu = true; yield return Frames(2); bool shut = hooked && LoopInventory.QClaimed();
                Check(hooked && !idle && open && !shut, $"Q: the hammer in the hand: Q is the pack's until the menu is up (claimed: idle {idle}, menu up {open}, menu shut {shut})");
                var bagQ = g.GetComponent<LoopInventory>(); bool h0 = hooked && LoopInventory.HandBenchHidden(); string id0 = GridBuild.BenchId;
                var xb = new CheckExtraAt(); BuildExtras.All.Add(xb); GridBuild.BenchId = xb.Id; bool h1 = hooked && LoopInventory.HandBenchHidden() && bagQ.HandHidden(1) && !bagQ.HandCan(1) && !bagQ.HandHidden(0);
                BuildExtras.All.Remove(xb); GridBuild.BenchId = id0; bool h2 = hooked && LoopInventory.HandBenchHidden();
                Check(!h0 && h1 && !h2, $"Q: the by-hand BENCH row is hidden only while a bench piece is in the hammer's list (before {h0}, in the list {h1}, out again {h2})");
            }
            // ---- the one place for costs (BuildPay): by count and by weight, the pack first, then what lies near ----
            var wallCost = BuildPay.CostOf("wall"); Check(wallCost.Count == 1 && wallCost[0].Id == "stick" && wallCost[0].Count == g.CostOf(GridBuild.Piece.Wall) && wallCost[0].Kg == 0f && BuildPay.CostOf("no such row").Count == 0, $"P: the wall's row costs {(wallCost.Count > 0 ? wallCost[0].ToString() : "?")}; a row that is not there costs nothing");
            // ---- a cost by material: anything of that material pays, by weight (the hearth's rock) ----
            {
                var hc = BuildPay.CostOf("hearth"); var packM = g.GetComponent<LoopInventory>().Inv; int c0 = packM.CountOf("cobble"); float own0 = g.KgOwnOf("rock");
                var bc = BuildPay.CostOf("bench"); var wc = BuildPay.CostOf("wall");
                Check(hc.Count == 1 && hc[0].Tag && hc[0].Id == "rock" && Mathf.Abs(hc[0].Kg - 40f) < 0.01f && bc.Count == 2 && !bc[0].Tag && bc[1].Tag && bc[1].Id == "metal" && Mathf.Abs(bc[1].Kg - 5f) < 0.01f && !wc[0].Tag,
                    $"M: the row names what is paid by material: the hearth costs {(hc.Count > 0 ? hc[0].ToString() : "?")}, the bench {(bc.Count > 1 ? bc[0] + " and " + bc[1] : "?")}, the wall {wc[0]}");
                for (int i = 0; i < 3; i++) packM.Add("cobble", null); int c1 = packM.CountOf("cobble"); float oneC = GridBuild.KgOfOne("cobble"), own1 = g.KgOwnOf("rock");
                Check(c1 == c0 + 3 && oneC > 0f && Mathf.Abs(own1 - own0 - 3f * oneC) < 0.01f, $"M: three cobbles more in the pack are {own1 - own0:0.0} kg of rock more ({oneC:0.0} kg each)");
                var part = new List<BuildPay.Part> { new BuildPay.Part { Id = "rock", Kg = oneC * 2f, Tag = true } }; var tookM = new List<object>(); bool okM = own1 + 1e-3f >= oneC * 2f && BuildPay.Take(part, out string whyM, tookM);
                Check(okM && packM.CountOf("cobble") == c1 - 2, $"M: {oneC * 2f:0.0} kg of rock: two cobbles leave the pack ({c1} -> {packM.CountOf("cobble")})");
                // metal by material: scrap pays first, the 20 kg piece is not eaten for 5 kg
                {
                    int s0 = packM.CountOf("scrap"), m0 = packM.CountOf("metal"); for (int i = 0; i < 6; i++) packM.Add("scrap", null); packM.Add("metal", null);
                    var five = new List<BuildPay.Part> { new BuildPay.Part { Id = "metal", Kg = 5f, Tag = true } };
                    bool ok5 = BuildPay.Take(five, out _);
                    Check(ok5 && packM.CountOf("scrap") == s0 + 1 && packM.CountOf("metal") == m0 + 1, $"M: 5 kg of metal with six scraps and a 20 kg piece in the pack: five scraps go, the piece stays (scrap {s0 + 6} -> {packM.CountOf("scrap")}, metal pieces {m0 + 1} -> {packM.CountOf("metal")})");
                    while (packM.CountOf("scrap") > s0) g.GetComponent<LoopInventory>().TakeOne("scrap");
                    float near0 = g.KgNearOf("metal"); bool ok5b = BuildPay.Take(five, out _);
                    Check(ok5b && packM.CountOf("metal") == m0 && (Mathf.Abs(g.RestLooseKg - 15f) < 0.1f || g.RestBack == 15), $"M: 5 kg of metal with only the 20 kg piece: the piece goes and the rest comes back ({g.RestLooseKg:0.#} kg loose at his feet, {g.KgNearOf("metal") - near0:0.#} kg more near; {g.RestBack} scraps into the pack; {g.RestLostKg:0.#} kg gone)");
                    while (packM.CountOf("scrap") > s0) g.GetComponent<LoopInventory>().TakeOne("scrap");
                    if (g.RestLooseKg > 0f) HaulStock.TakeKg("metal", g.RestLooseKg, pl.position, 6f);
                }
                while (packM.CountOf("cobble") > c0) g.GetComponent<LoopInventory>().TakeOne("cobble");
            }
            var me = pl.position; var logs = new List<GE.Survival.Fire.WoodPiece>();
            for (int i = 0; i < 3; i++)
            {
                var a = new Vector3(me.x - 2f - (i == 2 ? 9f : 0f), me.y + 0.12f, me.z + i * 0.5f);
                var q = W.W.MakeOf("log", 18f, 1.2f, 0f, a - Vector3.forward * 0.6f, a + Vector3.forward * 0.6f); W.W.Pieces.Add(q); logs.Add(q); // no body: see the sticks of the near check
            }
            yield return Frames(3); g.NearForget(); float oneLog = logs[0].Kg, nearKg = g.KgNear("log");
            Check(oneLog > 0f && Mathf.Abs(nearKg - 2f * oneLog) < 0.05f, $"P: two logs of {oneLog:0.0} kg lie 2 m from him, a third 11 m away: {nearKg:0.0} kg near");
            var costKg = new List<BuildPay.Part> { new BuildPay.Part { Id = "log", Kg = oneLog * 1.5f }, new BuildPay.Part { Id = "stick", Count = 2 } };
            int sticks0 = g.HaveOf("stick"), wp0 = W.W.Pieces.Count; bool can = BuildPay.Can(costKg, out string whyP); string line = BuildPay.Line(costKg);
            var tookP = new List<object>(); bool paid = BuildPay.Take(costKg, out whyP, tookP); g.NearForget();
            Check(can && paid && whyP == "" && tookP.Count == 4 && W.W.Pieces.Count == wp0 - 2 && g.HaveOf("stick") == sticks0 - 2 && g.KgNear("log") < 0.01f, $"P: {oneLog * 1.5f:0.0} kg of log and 2 sticks: taken whole (2 logs, 2 sticks: {tookP.Count} things) ('{line}')");
            int sticks1 = g.HaveOf("stick"); bool again = BuildPay.Take(costKg, out whyP);
            Check(!again && whyP.Contains("kg log") && g.HaveOf("stick") == sticks1, $"P: no log left near: nothing is taken, not the sticks either ('{whyP}')");
            foreach (var q in logs) W.W.Pieces.Remove(q); foreach (var x in tookP) if (x is GE.Survival.Fire.WoodPiece wpz && wpz.Kind == "stick") I.Inv.Add("stick", wpz);
            g.NearForget();
            // ---- R: REAL INPUT (the mouse and held keys through the input system, not the builder's own calls) ----
            {
                var lock0 = Cursor.lockState; GridBuild.GateLocked = true; bool driven0 = GE.Survival.Core.CursorGate.Driven; GE.Survival.Core.CursorGate.Driven = true; /* the camera turns by the mouse only with a locked cursor */ bool inOn = GateInput.On; if (!inOn) { GateInput.Begin(); yield return null; yield return null; } var home0 = pl.position; var bagR = g.GetComponent<LoopInventory>(); var fwdR = Vector3.ProjectOnPlane(pl.forward, Vector3.up).normalized;
                // a column set by the left mouse, with its ghost, paid with logs lying near
                GridBuild.Slab sR = null; Vector2Int kR = default; var pR = GridBuild.Piece.Column;
                foreach (var s in g.Slabs)
                {
                    if (!s.Frame || sR != null) continue;
                    foreach (var kv in s.Cells)
                    {
                        var c = g.CellWorld(s, kv.Key);                         foreach (var p in new[] { GridBuild.Piece.Column, GridBuild.Piece.ColumnTall }) if (sR == null && g.ColumnOk(s, kv.Key, p, out _, out _, out _)) { sR = s; kR = kv.Key; pR = p; }
                        if (sR != null) break;
                    }
                }
                Check(sR != null, $"R: a free square for a column ({(sR != null ? pR + " at " + kR : "none")}); the cursor is {lock0} in batch mode (no window), so the check tells the builder to read the mouse and keys as if it were locked");
                if (sR != null)
                {
                    var at = g.CellWorld(sR, kR); at.y = o.Valley.Ground.SurfaceHeight(at.x, at.z); if (float.IsNaN(at.y)) at.y = pl.position.y;
                    { var back = (g.CellWorld(sR, Vector2.zero) - at); back.y = 0f; if (back.sqrMagnitude < 0.01f) back = Vector3.back; var stand = at + back.normalized * 3f; stand.y = pl.position.y; o.Valley.Player.Place(stand, 0f); yield return Frames(20); }
                    fwdR = Vector3.ProjectOnPlane(at - pl.position, Vector3.up).normalized; g.Hold(pR); int need = g.CostOf(pR);
                    for (int i = 0; i < need; i++) { var a = pl.position - fwdR * 2f + Vector3.right * (i * 0.5f) + Vector3.up * 0.12f; var q = W.W.MakeOf("log", 18f, 1.2f, 0f, a - Vector3.forward * 0.6f, a + Vector3.forward * 0.6f); W.W.Pieces.Add(q); }
                    yield return Frames(3); g.NearForget();
                    yield return GateInput.LookAt(cam, at, 1f, 240); yield return Frames(4);
                    var kA = g.AimK; bool aim = g.AimOk, ghost = g.GhostColumn; /* the square under the crosshair is the one that counts: from 3 m the ray may meet the ground one square nearer */ int setR0 = g.ColumnsSet, wpR0 = W.W.Pieces.Count, walls0 = sR.Walls.Count; string lineAim = g.LastLine;
                    yield return GateInput.Click(); yield return Frames(3);
                    Check(aim && ghost && g.ColumnsSet == setR0 + 1 && W.W.Pieces.Count == wpR0 - need && sR.Walls.Count == walls0 + 1,
                        $"R: the crosshair on a free square ({kA}, looked for {kR}): the column's ghost shows ({ghost}, ok {aim}); the left mouse sets it ({g.ColumnsSet - setR0} column) and {wpR0 - W.W.Pieces.Count} of {need} logs lying near are gone (in the hammer {g.Holding}, aimed at {g.AimK}: '{g.AimWhy}'; '{g.LastLine}')");
                    if (sR.Walls.Count == walls0 + 1) { var cw = sR.Walls[sR.Walls.Count - 1]; sR.Walls.Remove(cw); Object.Destroy(cw.gameObject); yield return Frames(2); }
                    else for (int i = W.W.Pieces.Count - 1; i >= 0 && W.W.Pieces.Count > wpR0 - need; i--) if (W.W.Pieces[i].Kind == "log") W.W.Pieces.RemoveAt(i);
                }
                // hold Q with the hammer in the hand and an armful in the hands: the menu, and the armful stays
                {
                    var st = W.W.MakeOf("stick", 3f, 0.9f, 0f, pl.position + Vector3.up, pl.position + Vector3.up + Vector3.right * 0.9f); W.W.Pieces.Add(st); st.Held = true; W.Hands.Add(st);
                    yield return Frames(2); bool hammer = g.HammerInHand; int opens0 = g.MenuOpens, sel = bagR.Inv.Selected;
                    GateInput.Hold(UnityEngine.InputSystem.Key.Q, true); float t = Time.time + 0.9f, tu = Time.unscaledTime + 0.9f; int fr0 = Time.frameCount; float gs0 = Time.time, rs0 = Time.unscaledTime; while (Time.time < t || Time.unscaledTime < tu) yield return null; /* the game's clock runs ahead of the real one here: the armful's hold is long over before the menu's */ string clocks = $"{Time.frameCount - fr0} frames, {Time.time - gs0:0.0} game s, {Time.unscaledTime - rs0:0.0} real s";
                    bool qDown = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.qKey.isPressed; bool menu = g.MenuOpen; int hands = W.Hands.Count; GateInput.Hold(UnityEngine.InputSystem.Key.Q, false); yield return Frames(4);
                    Check(hammer && menu && g.MenuOpens == opens0 + 1 && hands == 1 && W.Hands.Count == 1 && !g.MenuOpen, $"R: Q held ({clocks}), the hammer in the hand: the menu comes up ({menu}; hammer {hammer}) and the armful stays in the hands ({hands} piece; after letting go {W.Hands.Count}, menu shut {!g.MenuOpen})");
                    // the hammer away (its number key): the same hold puts the armful down, as today
                    if (sel >= 0 && g.HammerInHand) { bagR.Select(sel); yield return Frames(3); } bool away = !g.HammerInHand; // the number keys are the gun frames' on this pad: the pack's own call
                    if (!W.Hands.Contains(st)) { st.Held = true; W.Hands.Add(st); yield return Frames(2); }
                    int opens1 = g.MenuOpens; GateInput.Hold(UnityEngine.InputSystem.Key.Q, true); t = Time.time + 0.9f; tu = Time.unscaledTime + 0.9f; while (Time.time < t || Time.unscaledTime < tu) yield return null;
                    bool qDown2 = UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.qKey.isPressed; int handsAway = W.Hands.Count; bool menuAway = g.MenuOpen; GateInput.Hold(UnityEngine.InputSystem.Key.Q, false); yield return Frames(4);
                    Check(!g.HammerInHand && handsAway == 0 && !menuAway && g.MenuOpens == opens1, $"R: Q held 0.9 s, the hammer away ({away}): the armful goes down as today ({handsAway} left in the hands) and no menu ({menuAway})");
                    W.Hands.Remove(st); st.Held = false; HaulStock.TakeCount("stick", 1, st.Mid, 1.5f); if (W.W.Pieces.Contains(st)) W.W.Pieces.Remove(st);
                    if (sel >= 0 && !g.HammerInHand) { bagR.Select(sel); yield return Frames(3); }
                }
                // rock by material from what lies near, and from the sledge
                {
                    var packR = bagR.Inv; int cob0 = packR.CountOf("cobble"); while (packR.CountOf("cobble") > 0) { int c = packR.CountOf("cobble"); bagR.TakeOne("cobble"); if (packR.CountOf("cobble") >= c) break; }
                    var eight = new List<BuildPay.Part> { new BuildPay.Part { Id = "rock", Kg = 8f, Tag = true } }; float reach = HammerSettings.Live.nearM;
                    float stray = g.KgNearOf("rock"); { float dR = Mathf.Pow(10f * 4f / (Mathf.PI * 1.2f * W.W.DensityOf("rock")), 1f / 3f); var a = pl.position + fwdR * 2f + Vector3.up * 0.1f; var q = W.W.MakeOf("rock", dR * 100f, dR * 1.2f, 0f, a - Vector3.right * dR * 0.6f, a + Vector3.right * dR * 0.6f); W.W.Pieces.Add(q); } yield return Frames(3); // no body: the far pad gives the rig no height
                    float near1 = g.KgNearOf("rock"); bool okN = BuildPay.Take(eight, out string whyN); yield return Frames(2); float near2 = g.KgNearOf("rock");
                    Check(Mathf.Abs(near1 - stray - 10f) < 0.1f && okN && near1 - near2 > 7.9f,
                        $"R: a 10 kg rock 2 m from him, none in the pack: 8 kg of rock is paid from near ({near1:0.0} -> {near2:0.0} kg near; of the lump's rest {g.RestLooseKg:0.0} kg laid back, {g.RestLostKg:0.0} kg gone: the pad gives no height to lay it on) '{whyN}'");
                    if (near2 - stray > 0.05f) HaulStock.TakeKg("rock", near2 - stray, pl.position, reach + 2f);
                    var hl = Object.FindAnyObjectByType<LoopHaul>();
                    if (!hl) Check(false, "R: no hauling in this scene: rock from a sledge is not checked");
                    else
                    {
                        bool hOn0 = hl.On; if (!hl.On) { HaulRules.Live.byWeight = true; yield return Frames(10); } /* home's HaulStock counts a sledge's load only with hauling by weight (haul.by_weight) on */
                        if (!hl.On) { Check(false, "R: hauling by weight (haul.by_weight) could not be turned on on this pad: rock from a sledge is NOT checked here"); }
                        else {
                        bool had = hl.TheSledge != null; var sl = had ? hl.TheSledge : hl.MakeSledge(pl.position + fwdR * 2.5f, 0f); GE.Survival.Fire.WoodPiece lump; { float dL = Mathf.Pow(12f * 4f / (Mathf.PI * 1.2f * W.W.DensityOf("rock")), 1f / 3f); var a = sl.At + new Vector3(1.5f, 0.2f, 0f); lump = W.W.MakeOf("rock", dL * 100f, dL * 1.2f, 0f, a - Vector3.right * dL * 0.6f, a + Vector3.right * dL * 0.6f); W.W.Pieces.Add(lump); }
                        yield return null; bool loaded = hl.LoadPiece(lump, out string whyL); yield return Frames(2);
                        float nearS = g.KgNearOf("rock"); bool okS = BuildPay.Take(eight, out string whyS); yield return Frames(2); float nearS2 = g.KgNearOf("rock");
                        Check(hl.On ? loaded && nearS - stray > 11.9f && okS && nearS - nearS2 > 7.9f : !okS,
                            $"R: {(hl.On ? "" : "HAULING BY WEIGHT IS OFF HERE: home's HaulStock counts a sledge's load only with it on, so nothing is paid off it. ")}a 12 kg rock on the sledge 2.5 m from him (loaded {loaded} '{whyL}'; hauling by weight on: {hl.On}): 8 kg of rock is paid off it ({nearS:0.0} -> {nearS2:0.0} kg near or on the sledge; of the lump's rest {g.RestLooseKg:0.0} kg laid back, {packR.CountOf("cobble")} cobbles into the pack: the pad gives no height to lay it on; {sl.Load.Count} on the sledge) '{whyS}'");
                        float left = g.KgNearOf("rock") - stray; if (left > 0.05f) HaulStock.TakeKg("rock", left, pl.position, reach + 2f);
                        if (!had && sl.Root) { foreach (var p in new List<GE.Survival.Fire.WoodPiece>(sl.Load)) W.W.Pieces.Remove(p); }
                        }
                        if (!hOn0) { HaulRules.Live.byWeight = false; yield return Frames(10); }
                    }
                    while (packR.CountOf("cobble") > 0) { int c = packR.CountOf("cobble"); bagR.TakeOne("cobble"); if (packR.CountOf("cobble") >= c) break; } for (int i = 0; i < cob0; i++) packR.Add("cobble", null);
                }
                GridBuild.GateLocked = false; GE.Survival.Core.CursorGate.Driven = driven0; if (!inOn) GateInput.End(); o.Valley.Player.Place(home0, 0f); yield return Frames(10);
            }
            GridBuild.GateLeft = GridBuild.GateRight = GridBuild.GateTurn = false; g.Hold(start); yield return Frames(2);
        }
    }
}
