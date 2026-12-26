using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Camp;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GE.Survival.Hud.EditorTools
{
    // UI-MEND-1 and PROMPT-TAKE-1: each row of the UI Designer's table, in the sleeper world as the director starts it.
    // It reads what is drawn, presses the real key, and compares. It uses nothing that the mend added, so it also runs on the code before.
    // What is put into the world to save walking is written down as FORCED. Env: HUD_SEED (1), HUD_TO (the name of the results)
    public static partial class HudGate
    {
        static LoopInventory bagM;
        static LoopCraft craftM;
        static string mendTo;

        public static void Mend()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            if (!int.TryParse(Environment.GetEnvironmentVariable("HUD_SEED"), out rifleSeed)) rifleSeed = 1;
            mendTo = Environment.GetEnvironmentVariable("HUD_TO");
            if (string.IsNullOrEmpty(mendTo)) mendTo = $"mend_s{rifleSeed}";
            AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = rifleSeed;
            Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin(mendTo + ".txt", RunMend());
        }
        // ---- what is drawn ----
        static string DrawnIn(string part)
        {
            foreach (var t in H.GetComponentsInChildren<Text>())
            {
                if (!t.isActiveAndEnabled || t.text == "") continue;
                if (t.name == part || t.transform.parent.name == part) return t.text;
            }
            return "";
        }
        static string KeyDrawn => DrawnIn("prompt key");
        static string WordDrawn => DrawnIn("prompt word");
        static string LineDrawn => DrawnIn("message");
        // the hold's bar, as drawn
        static bool BarDrawn => H.GetComponentsInChildren<Graphic>().Any(g => g.isActiveAndEnabled && (g.name == HudParts.PromptHold || g.transform.parent.name == HudParts.PromptHold));
        static string Drawn => $"[{KeyDrawn}] {WordDrawn} / line '{LineDrawn}'";
        static bool Plate(string key, string word) => KeyDrawn == key && WordDrawn == word;
        static IEnumerator MendStill(string name)
        {
            NoWalkers();
            yield return Kept(0.3);
            yield return Shot();
            System.IO.File.WriteAllBytes(sleeperTo + name + ".png", shot.EncodeToPNG());
            Log($"   still {name}: {Drawn}");
        }
        // ---- the world ----
        static Vector3 On(Vector3 p)
        {
            p.y = CrashWatchRig.I.StandY(p.x, p.z);
            return p;
        }
        static Vector3 Him => O.Valley.Player.transform.position;
        // FORCED: walkers that come within 14 m fall, so that none stands in a still or hurts him
        static int fallen;
        static void NoWalkers()
        {
            var patrol = CrashWatchPatrol.I;
            if (!patrol || !patrol.Swarm) return;
            for (int k = 0; k < patrol.Swarm.Count; k++)
            {
                if (!patrol.Swarm.IsAlive(k) || (patrol.Swarm.Pos[k] - Him).magnitude > 14f) continue;
                patrol.Swarm.HitAgent(k, 999f, patrol.Swarm.Pos[k], false);
                fallen++;
            }
        }
        static IEnumerator StandAt(Vector3 at, Vector3 look)
        {
            var way = look - at;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            NoWalkers();
            O.Move.Place(On(at) + Vector3.up * 0.05f, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Kept(0.6);
            yield return LookAt(look);
        }
        // flat ground with nothing on it, the nearest to where he woke
        static Vector3 Open(Vector3 from, float clear)
        {
            var search = CrashWatchSearch.I;
            var axe = Object.FindAnyObjectByType<WoodAxe>();
            int uneven = 0, wood = 0, tree = 0, find = 0, thing = 0;
            // smaller each time round; the snow over the ground is asked first, then let go
            foreach (bool snow in new[] { true, false })
            foreach (float room in new[] { clear, clear * 0.7f })
            for (float r = 14f; r < 90f; r += 3f)
            for (int k = 0; k < 24; k++)
            {
                var p = On(from + Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward * r);
                bool flat = true;
                for (int j = 0; j < 16 && flat; j++)
                {
                    var q = On(p + Quaternion.Euler(0f, j * 45f, 0f) * Vector3.forward * (j < 8 ? room * 0.5f : room));
                    flat = Mathf.Abs(q.y - p.y) < 0.35f && (!snow || Mathf.Abs(O.Valley.Ground.SurfaceHeight(q.x, q.z) - q.y) < 0.2f);
                }
                bool Far(Vector3 q) => new Vector2(q.x - p.x, q.z - p.z).magnitude > room + 2f;
                if (!flat) uneven++;
                else if (!Wood.W.Pieces.All(w => Far(w.Mid))) wood++;
                else if (!axe.Trees.All(t => t == null || Far(t.At))) tree++;
                else if (search && !search.Spots.All(s => Far(s.At)) || FrozenDead.I && !FrozenDead.I.Bodies.All(b => Far(b.At))) find++;
                else if (Physics.CheckSphere(p + Vector3.up * 2.2f, 1.5f)) thing++;
                else
                {
                    Log($"   open ground: {room:0.0} m of room, by the snow's own height {snow}");
                    return p;
                }
            }
            Log($"   no open ground found, he stays where he is (uneven {uneven}, wood {wood}, trees {tree}, finds {find}, other things {thing})");
            return from;
        }
        static WoodPiece Piece(string kind, float cm, float len, Vector3 at, Vector3 dir)
        {
            var p = Wood.W.MakeOf(kind, cm, len, 0.1f, at, at + dir * len);
            Wood.W.Pieces.Add(p);
            Wood.PlaceAt(p, at, dir, false);
            return p;
        }
        static IEnumerator EmptyHands()
        {
            if (Wood.Dragged != null || Wood.Hands.Count > 0)
            {
                yield return GateInput.HoldFor(Key.Q, 0.8f);
                yield return Kept(0.3);
            }
        }
        static int Refused => LoopSound.Count(LoopSound.Refused);

        static IEnumerator RunMend()
        {
            sleeperTo = Out + mendTo + "/";
            System.IO.Directory.CreateDirectory(sleeperTo);
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                bagM = Object.FindAnyObjectByType<LoopInventory>();
                craftM = Object.FindAnyObjectByType<LoopCraft>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Top != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && bagM && bagM.Inv != null && craftM && CrashWatchSearch.I && CrashWatchSearch.I.Laid && ClothesTeach.I && FrozenDead.I;
            }, 300);
            TerrainOne.DebugHud = false;
            keepWell = true;
            GateInput.Begin();
            yield return Kept(10);
            yield return GateInput.Click();
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            var woke = Him;
            Log($"   seed {rifleSeed}; FORCED: noon; the bench takes {(craftM.SticksBench ? "sticks" : "thin dead wood")}");
            yield return RowRifle();
            var open = Open(woke, 5f);
            Log($"   FORCED: open ground at ({open.x:0.0}, {open.z:0.0}), {(open - woke).magnitude:0} m from where he woke");
            yield return RowClick(open);
            yield return RowDrag(open);
            yield return RowReach(open);
            yield return RowStone(open);
            yield return RowSoldier();
            yield return RowBench(open);
            yield return RowCase();
            Log($"   FORCED: {fallen} walkers made to fall when they came within 14 m");
            keepWell = false;
        }

        // rows 1, 2 and 7: the rifle's plate, no word over it, the beam alive, the colour
        static IEnumerator RowRifle()
        {
            Log("-- rows 1, 2, 7: the rifle");
            var patrol = Object.FindAnyObjectByType<CrashWatchPatrol>();
            var way = Vector3.ProjectOnPlane(CrashWatchRig.I.SpawnAt - patrol.RifleAt, Vector3.up).normalized;
            for (int k = 0; k < 8; k++)
            {
                yield return StandAt(patrol.RifleAt + Quaternion.Euler(0f, k * 45f, 0f) * way, patrol.RifleAt);
                if (patrol.RifleInReach()) break;
            }
            Say(patrol.RifleInReach() && Plate("F", "take the rifle"), $"row 1: beside the rifle: {Drawn}");
            bool word = Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).Any(t => t.text == "RIFLE" && t.gameObject.activeInHierarchy && t.GetComponent<MeshRenderer>().enabled);
            Say(!word, "row 2: the word RIFLE is not drawn over it");
            var beam = GameObject.Find("drop beam (stand-in)")?.GetComponent<LineRenderer>();
            float lo = 9f, hi = 0f;
            yield return MendStill("1_rifle_a");
            double to = EditorApplication.timeSinceStartup + 4;
            while (beam && EditorApplication.timeSinceStartup < to)
            {
                float a = beam.startColor.a;
                lo = Mathf.Min(lo, a);
                hi = Mathf.Max(hi, a);
                Keep();
                yield return null;
            }
            Say(beam && beam.enabled && beam.startWidth > 0.05f && hi - lo > 0.05f, $"row 2: the beam stands and pulses (its strength from {lo:0.00} to {hi:0.00})");
            yield return Kept(0.6);
            yield return MendStill("1_rifle_b");
            var white = new Color(0.89411765f, 0.91764706f, 0.9411765f, 1f);
            foreach (var n in new[] { "prompt key", "prompt hold" })
            {
                var p = H.look.parts.First(q => q.name == n);
                Say(Same(p.color, white) && Same(p.warn, white), $"row 7: {n} is white: {p.color}, {p.warn}");
            }
            var letter = H.GetComponentsInChildren<Text>().FirstOrDefault(t => t.isActiveAndEnabled && t.text == "F");
            Say(letter && Same(letter.color, white), $"row 7: the letter as drawn: {(letter ? letter.color.ToString() : "none")}");
        }
        static bool Same(Color a, Color b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) < 0.02f;

        // row 3: a click with nothing near
        static IEnumerator RowClick(Vector3 open)
        {
            Log("-- row 3: a click with nothing near");
            yield return StandAt(open, open + Vector3.forward * 6f + Vector3.up);
            yield return Kept(5);
            int r0 = Refused;
            var loop = Object.FindAnyObjectByType<LoopRig>();
            Log($"   the editor has the focus: {Application.isFocused}; the hold is given to the hands by the test, the game drops a click without the focus; a tree seen {(loop.Seen == null ? "none" : $"{loop.SeenM:0.0} m off")}");
            loop.GateHold = true;
            yield return Kept(0.1);
            loop.GateHold = false;
            yield return Kept(0.3);
            Say(LineDrawn == "", $"row 3: no line: '{LineDrawn}'");
            Say(Refused > r0, $"row 3: the refusing sound stays ({Refused - r0})");
            yield return MendStill("9_click");
        }

        // rows 4, 5 and 6: a thin tree dragged and let go
        static IEnumerator RowDrag(Vector3 open)
        {
            Log("-- rows 4, 5, 6: a thin tree (FORCED: laid there)");
            var dir = Vector3.forward;
            var tree = Piece("log", 6f, 5f, On(open + dir * 3.2f), dir);
            var end = tree.A;
            yield return StandAt(end - dir * 0.6f, end + dir * 0.3f);
            Log($"   before F: {Drawn}; the tree is a '{tree.Name}', {tree.Kg:0.0} kg");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.4);
            bool has = Wood.Dragged == tree;
            Say(has, $"he drags it: {Drawn}");
            if (!has) yield break;
            Say(Plate("Q", "let go"), $"row 4: the first seconds: {Drawn}");
            Say(!LineDrawn.Contains("Q let go"), $"row 4: the take line has no key in it: '{LineDrawn}'");
            yield return MendStill("2_drag_first");
            GateInput.Hold(Key.S, true);
            yield return Kept(1.5);
            GateInput.Hold(Key.S, false);
            yield return Kept(4.5);
            Say(KeyDrawn == "", $"row 4: later no plate: {Drawn}");
            // a stick and a stone under the aim while he drags
            var side = On(Him - dir * 1.1f);
            var stick = Piece("stick", 2f, 0.7f, side, Vector3.right);
            yield return LookAt(stick.Mid);
            yield return Kept(0.5);
            Log($"   the aim is on {(Wood.Aimed == null ? "nothing" : Wood.Aimed.Name)}");
            Say(KeyDrawn == "" && WordDrawn == "", $"row 5: a stick under the aim while he drags: {Drawn}");
            yield return MendStill("2_drag_stick");
            int r0 = Refused;
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.3);
            Say(Wood.Dragged == tree && Plate("Q", "let go"), $"row 4: F while he drags brings the plate back: {Drawn}");
            Say(LineDrawn == "", $"row 4: and no line: '{LineDrawn}'");
            Say(Refused > r0, $"row 4: and the refusing sound ({Refused - r0})");
            yield return MendStill("3_drag_F");
            yield return Kept(4.5);
            yield return GateInput.Tap(Key.Q);
            yield return Kept(0.2);
            Say(Wood.Dragged == null, "Q lets it go");
            Say(LineDrawn == "", $"row 6: and no line: '{LineDrawn}'");
            yield return MendStill("9_let_go");
            Wood.W.Pieces.Remove(stick);
            Wood.W.Pieces.Remove(tree);
            yield return Kept(0.5);
        }

        // PROMPT-TAKE-1: at each distance the plate, then the key; both must say the same
        static IEnumerator RowReach(Vector3 open)
        {
            Log("-- row 5, PROMPT-TAKE-1: the plate against the key (FORCED: the wood laid there each time)");
            var dir = Vector3.forward;
            int wrong = 0, took = 0, not = 0;
            foreach (bool log in new[] { false, true })
            foreach (float d in log ? new[] { 0.7f, 1.1f, 1.4f, 1.6f, 1.9f, 2.3f } : new[] { 0.3f, 0.6f, 0.85f, 1.05f, 1.1f, 1.3f, 1.8f })
            {
                var w = log ? Piece("log", 14f, 0.9f, On(open + dir * 3f), Vector3.right) : Piece("log", 6f, 5f, On(open + dir * 3.2f), dir);
                var aim = log ? w.Mid : w.A + dir * 0.2f;
                var from = log ? w.Mid : w.A;
                yield return StandAt(from - dir * d, aim);
                yield return Kept(4.2);
                bool aimed = Wood.Aimed == w;
                bool plate = KeyDrawn == "F" && WordDrawn.StartsWith("take ");
                string said = Drawn;
                float off = new Vector2(from.x - Him.x, from.z - Him.z).magnitude;
                if (!log && d == 1.1f) yield return MendStill("7_thin_tree_out_of_reach");
                yield return GateInput.Tap(Key.F);
                yield return Kept(0.2);
                bool got = Wood.Dragged == w || Wood.Hands.Contains(w);
                if (got) took++;
                else not++;
                if (got != plate) wrong++;
                Log($"   {(log ? "log" : "tree")} {off:0.00} m off, under the aim {aimed}: plate {plate}, F took it {got}{(got != plate ? "   <-- NOT THE SAME" : "")}; {said}; after F '{LineDrawn}'");
                yield return EmptyHands();
                Wood.W.Pieces.Remove(w);
                yield return Kept(0.2);
            }
            Say(took > 2 && not > 2, $"both happened: F took it {took} times and refused {not} times");
            Say(wrong == 0, $"row 5: the plate and the key agree: {wrong} times not");
        }

        // row 9
        static IEnumerator RowStone(Vector3 open)
        {
            Log("-- row 9: a stone (FORCED: laid there)");
            var items = Object.FindAnyObjectByType<ItemsRig>();
            var at = On(open + Vector3.forward * 1.2f);
            at.y = Mathf.Max(at.y, O.Valley.Ground.SurfaceHeight(at.x, at.z)) + 0.05f;
            string id = items.Table.rows.Select(r => r.id).FirstOrDefault(q => q.Contains("cobble"));
            var stone = items.SetByHand(id, at, 20f, 1);
            yield return StandAt(open, at);
            yield return Kept(4.5);
            Say(Plate("F", "take stone"), $"row 9: {Drawn}");
            yield return MendStill("4_stone");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.3);
            Say(LineDrawn.Contains("stone") && !LineDrawn.Contains("cobble"), $"row 9: once taken: '{LineDrawn}'");
            if (stone) Log("   the stone still lies there");
        }

        // row 15
        static IEnumerator RowSoldier()
        {
            Log("-- row 15: a frozen soldier");
            var fd = FrozenDead.I;
            FrozenDead.Body body = null;
            foreach (var b in fd.Bodies.Where(q => !q.Searched).OrderBy(q => (q.At - Him).sqrMagnitude).Take(12))
            {
                for (int k = 0; k < 8 && body == null; k++)
                {
                    yield return StandAt(b.At + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 1.3f, b.At + Vector3.up * 0.3f);
                    if (fd.Aimed == b && CrashWatchSearch.I.Aimed == null) body = b;
                }
                if (body != null) break;
            }
            Say(body != null, "he stands at one with nothing else to search");
            if (body == null) yield break;
            yield return Kept(4.5);
            Say(Plate("F", "hold to search"), $"row 15: before the hold: {Drawn}");
            Say(LineDrawn == "", $"row 15: no line: '{LineDrawn}'");
            yield return MendStill("5_soldier_before");
            GateInput.Hold(Key.F, true);
            float half = fd.settings.frozen.searchHoldS * 0.6f;
            string lines = "";
            double to = EditorApplication.timeSinceStartup + 6;
            while (fd.SearchT < half && EditorApplication.timeSinceStartup < to)
            {
                yield return null;
                if (LineDrawn != "" && !lines.Contains(LineDrawn)) lines += $"'{LineDrawn}' ";
            }
            Say(fd.SearchT >= half, $"F held: the search runs ({fd.SearchT:0.00} s)");
            Say(Plate("F", "searching") && BarDrawn, $"row 15: in the middle of it: {Drawn}, the bar drawn {BarDrawn}");
            Say(lines == "", $"row 15: no line during the hold: {lines}");
            yield return MendStill("5_soldier_middle");
            yield return Until(() => fd.SearchT == 0f, 5);
            GateInput.Hold(Key.F, false);
            yield return Kept(0.3);
            Log($"   what he found: '{LineDrawn}'");
        }

        // row 16
        static IEnumerator BenchTry(string what, string word, bool wants)
        {
            var b = craftM.TheBench;
            yield return LookAt(b.At + Vector3.up * 0.35f);
            yield return Kept(4.5);
            Log($"   aimed at the bench {craftM.BenchAimed()}, wood under the aim {(Wood.Aimed == null ? "none" : Wood.Aimed.Name)}, sticks in the pack {bagM.Inv.CountOf("stick")}, in the arms {Wood.Hands.Count}");
            bool plate = Plate("F", word);
            Say(plate == wants, $"{what}: the plate {(plate ? "shows" : "does not show")}: {Drawn}");
            Say(!LineDrawn.Contains("F:") && !LineDrawn.Contains("F lays"), $"{what}: the line has no key: '{LineDrawn}'");
        }
        static IEnumerator RowBench(Vector3 open)
        {
            Log("-- row 16: the bench");
            for (int i = 0; i < FrozenDead.I.ClothPrice; i++) bagM.Inv.Add("scrap", "scrap");
            Log($"   FORCED: {bagM.Inv.CountOf("scrap")} cloth in the pack; the bench's ghost then stands by itself");
            yield return Until(() => craftM.TheBench != null, 15);
            var b = craftM.TheBench;
            Say(b != null, $"the ghost stands: {ClothesTeach.I.OfferNote}");
            if (b == null) yield break;
            // out of the way of the wreck's own things
            b.At = open;
            if (b.Root) b.Root.position = open;
            Log("   FORCED: the ghost moved to the open ground");
            var by = open - Vector3.forward * 1.4f;
            yield return StandAt(by, open);
            yield return BenchTry("row 16a, nothing with him", "lay the wood", false);

            // wood that it refuses
            var bad = Piece("log", 10f, 0.45f, On(by + Vector3.right * 1.1f), Vector3.forward);
            yield return LookAt(bad.Mid);
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.4);
            Log($"   a log in the arms: {Wood.Hands.Contains(bad)}; the bench would take it: {craftM.BenchPiece(bad, out var why)} ({why})");
            Say(Wood.Hands.Contains(bad) && !craftM.BenchPiece(bad, out _), "he has wood in the arms that the bench refuses");
            int f0 = b.Filled;
            yield return BenchTry("row 16a, wood it refuses in the arms", "lay the wood", false);
            yield return MendStill("6_bench_refused_wood");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.3);
            Say(b.Filled == f0, $"and F lays nothing ({f0} -> {b.Filled}): '{LineDrawn}'");
            yield return EmptyHands();
            Wood.W.Pieces.Remove(bad);

            // 16c while the ghost wants wood
            yield return RowFelled(open);
            yield return StandAt(by, open);

            // good wood
            for (int guard = 0; guard < 40 && !b.Built; guard++)
            {
                if (craftM.SticksBench) bagM.Inv.Add("stick", Wood.W.MakeOf("stick", 2f, 0.7f, 0.1f, by, by + Vector3.right * 0.7f));
                else
                {
                    var cm = craftM.settings.benchPieceCm;
                    var good = Piece(WoodFire.KindOf((cm.x + cm.y) * 0.5f), (cm.x + cm.y) * 0.5f, craftM.settings.benchPieceMinLenM + 0.2f, On(by + Vector3.right * 1.0f), Vector3.forward);
                    yield return LookAt(good.Mid);
                    yield return GateInput.Tap(Key.F);
                    yield return Kept(0.4);
                    if (guard == 0) Log($"   good wood: a {good.Name}, in the arms {Wood.Hands.Contains(good)}, fits {craftM.BenchPiece(good, out var no)} {no}");
                    for (int i = 0; i < bagM.Inv.BarSlots && Wood.Hands.Count == 0; i++)
                    {
                        if (bagM.Inv.Slots[i].Empty || !bagM.Inv.Slots[i].Things.Contains(good)) continue;
                        yield return GateInput.Tap(GateInput.Digit(i));
                        yield return Kept(0.6);
                    }
                }
                if (guard == 0)
                {
                    yield return BenchTry("row 16a, good wood with him", "lay the wood", true);
                    yield return MendStill("6_bench_good_wood");
                }
                else yield return LookAt(b.At + Vector3.up * 0.35f);
                f0 = b.Filled;
                yield return GateInput.Tap(Key.F);
                yield return Kept(0.3);
                if (guard == 0) Say(b.Filled > f0 || b.Built, $"and F lays it ({f0} -> {b.Filled}): '{LineDrawn}'");
            }
            Say(b.Built, $"the bench is built ({b.Filled}): '{LineDrawn}'");
            if (!b.Built) yield break;
            Say(!LineDrawn.Contains("F on it"), "row 16b: the line at the end of the building has no key");
            yield return EmptyHands();
            yield return Kept(4);
            yield return BenchTry("row 16b, built with enough cloth", "make the warm clothes", true);
            yield return MendStill("6_bench_built");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.4);
            Say(FrozenDead.ClothesOn, $"and F makes them: '{LineDrawn}'");
        }
        // row 16c: the marked tree, felled
        static IEnumerator RowFelled(Vector3 open)
        {
            if (craftM.SticksBench)
            {
                Log("   row 16c cannot come up in this world: its bench takes sticks, so no tree is marked");
                yield break;
            }
            var teach = ClothesTeach.I;
            var axe = Object.FindAnyObjectByType<WoodAxe>();
            int gone = 0;
            for (int i = 0; i < 40 && teach.Tree == null; i++)
            {
                if (teach.Lying != null)
                {
                    Wood.W.Pieces.Remove(teach.Lying);
                    gone++;
                }
                yield return Kept(0.5);
            }
            Say(teach.Tree != null, $"a standing tree is marked for the bench (FORCED: {gone} lying trees taken away)");
            if (teach.Tree == null) yield break;
            var t = teach.Tree;
            var at = t.At;
            axe.Trees.Remove(t);
            if (t.Go) Object.Destroy(t.Go.gameObject);
            Log("   FORCED: the marked tree is felled without the axe, and its wood laid on the open ground 4 m from there or less");
            var dir = Vector3.forward;
            float best = 99f;
            for (int k = 0; k < 24; k++)
            {
                var way = Quaternion.Euler(0f, k * 15f, 0f) * Vector3.forward;
                float rise = Mathf.Abs(On(at + way * 5f).y - On(at).y) + Mathf.Abs(On(at + way * 2.5f).y - On(at).y);
                if (rise >= best) continue;
                best = rise;
                dir = way;
            }
            var stem = Piece("log", 7f, 5f, On(at + dir * 2.6f), dir);
            yield return Kept(5);
            yield return StandAt(stem.A - dir * 0.6f, stem.A + dir * 0.3f);
            yield return Kept(4.5);
            Say(Plate("F", "drag it to the bench"), $"row 16c, at its end: {Drawn}");
            Say(LineDrawn == "", $"row 16c: and no line: '{LineDrawn}'");
            yield return MendStill("7_felled_end");
            var across = Vector3.Cross(Vector3.up, dir);
            yield return StandAt(stem.Mid + across * 1.2f, stem.Mid);
            yield return Kept(4.5);
            Say(KeyDrawn != "F" || !WordDrawn.Contains("tree") && !WordDrawn.Contains("bench"), $"row 16c, at its middle, out of the hand's reach: {Drawn}");
            Say(!LineDrawn.StartsWith("F "), $"row 16c: the line has no key: '{LineDrawn}'");
            yield return MendStill("7_felled_middle");
            yield return StandAt(stem.A - dir * 0.6f, stem.A + dir * 0.3f);
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.4);
            Say(Wood.Dragged == stem, $"F takes it by the end: {Drawn}");
            yield return EmptyHands();
            Wood.W.Pieces.Remove(stem);
        }

        // the order: a press takes the case at once, so it stands before the hold
        static IEnumerator RowCase()
        {
            Log("-- the ammo case before a body to search");
            var patrol = Object.FindAnyObjectByType<CrashWatchPatrol>();
            var way = Vector3.ProjectOnPlane(CrashWatchRig.I.SpawnAt - patrol.RifleAt, Vector3.up).normalized;
            for (int k = 0; k < 8 && !patrol.HasRifle; k++)
            {
                yield return StandAt(patrol.RifleAt + Quaternion.Euler(0f, k * 45f, 0f) * way, patrol.RifleAt);
                if (patrol.RifleInReach()) yield return GateInput.Tap(Key.F);
            }
            yield return Until(() => patrol.Armed, 10);
            Say(patrol.HasRifle && patrol.Armed, "he has the rifle");
            var fd = FrozenDead.I;
            var box = patrol.Cases.FirstOrDefault(c => !c.Empty);
            foreach (var b in fd.Bodies.Where(q => !q.Searched).OrderBy(q => (q.At - Him).sqrMagnitude).Take(12))
            {
                for (int k = 0; k < 8 && fd.Aimed != b; k++) yield return StandAt(b.At + Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 1.3f, b.At + Vector3.up * 0.3f);
                if (fd.Aimed == b) break;
            }
            Say(fd.Aimed != null && box != null, "he aims at a body, and there is a full case");
            if (fd.Aimed == null || box == null) yield break;
            var by = On(Vector3.Lerp(fd.Aimed.At, Him, 0.5f) + Vector3.Cross(Vector3.up, (fd.Aimed.At - Him).normalized) * 0.7f);
            box.At = by;
            if (box.Root) box.Root.position = by;
            Log("   FORCED: a full case set beside the body");
            yield return Kept(4.5);
            Say(fd.Aimed != null && Plate("F", "take the ammo case"), $"both in reach (body {fd.Aimed != null}, case {patrol.CaseInReach() != null}): {Drawn}");
            yield return MendStill("8_case_first");
            yield return GateInput.Tap(Key.F);
            yield return Kept(0.3);
            Log($"   and F: '{LineDrawn}'");
        }
    }
}
