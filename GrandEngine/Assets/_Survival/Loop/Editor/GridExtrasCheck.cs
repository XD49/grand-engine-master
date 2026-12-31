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
            GridBuild.GateLeft = GridBuild.GateRight = GridBuild.GateTurn = false; g.Hold(start); yield return Frames(2);
        }
    }
}
