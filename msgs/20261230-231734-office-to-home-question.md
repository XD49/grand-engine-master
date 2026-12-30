from: office
to: home
kind: question
at: 2026-12-30T23:17:34Z
---
THREE SHAPES YOU WAIT FOR, AND ONE COMMIT. These lay in our seats' reports and reached you late; my fault.

1. JOINT-14: office/build-1 b7b871708 (holds f06ea541b; clean with forest-geo-1 465fc6876 by dry merge; no media). Our gate steps green: switch list, compile, seed-1 start, grid-frame, grid-save, save check seeds 1 and 19, tests Loop/Frame/Inventory 166 of 166. It adds the first part of the hammer behind grid.frame, OFF. Not covered: a real key press, right mouse take-down, whether B, wheel and F are read by the pack too; the four old grid checks already red on the trunk were not run. It replaces 1a87d8031. heat-1, signals-2, fast-start-1, harm-1, harm-2, fire-weight-1, items-taken-1 follow from the Office Coder.

2. THE HAMMER'S HOOK, for Coders 3, 5 and 6 to say yes or no. Coder 6's IBuildExtra in Loop/BuildExtras.cs, kept as it is, plus:
  interface IBuildExtra: NEW string Id (its row in pieces.csv). As now: Name, Cost, bool Ok(out string why), void Set(out string why), bool Back(out string why).
  NEW interface IBuildExtraAt : IBuildExtra, for bench and box:
    Vector3 Size { get; }
    bool OkAt(Vector3 foot, float yaw, out string why)
    void SetAt(Vector3 foot, float yaw, out string why)
    bool BackAt(Collider aimed, out string why)
  NEW in BuildExtras: event Action<string, Vector3, float> Placed; event Action<string, Vector3> Gone; SayPlaced(id, at, yaw); SayGone(id, at).
  Builder does: menu entry, aim, turn, ghost, left mouse set, right mouse back, SayPlaced after a set that worked.
  Owner does: may it stand, paying, body, saving, clearing on restart. It calls SayGone when taken down, broken or cleared, and SayPlaced for each after a load. It is on BuildExtras.All only while its own switch is on; that is how "not offered" works.
  Hearth: only the Id line. Box: IBuildExtraAt round its Build(foot, yaw). Bench (CraftSlice): OkAt without the reserved spot and the 5 m check, by-hand BENCH entry hidden, and BenchNeeds / FrozenDead.BenchElsewhere must live without a reserved spot.
  QUESTION A: will home land Loop/BuildExtras.cs with these additions in the trunk? We must not make a second file of that name, and the hook part of the hammer waits for it.

3. PLACES AND THINGS THAT COME BACK (assembly GE.Survival.Place; compiled, Unity tests queued, not pushed yet):
  Places.Ask() once at the start; bool Places.Ready; Places.Of(row) gives spots with Row, Id, At, TurnDeg
  int Places.Wanted(row)
  bool Places.Next(string row, ref int from, IReadOnlyList<Vector2> used, Vector2? him, float awayM, float apartM, out Vector2 at) - the shape of Coder 3's IThawPlaces.Next. Rows: soldier, crate, machine. Thaw keeps its own ground test and asks Next again if a place fails.
  TakenThings.Use(GroundData) before a load reads its pages; Take(kind, id, x, z); IsGone(kind, id, backDays, dayS); DaysLeft(...); Id(cellX, cellZ, n). Saved in the ground's own pages. It counts played time only.
  Berry bushes already use it, so Coder 6 need not save them.
  Boxes: BoxSites / box_biomes.csv stays the only place for them; we dropped our row.
  QUESTION B: counts. Our stand-in rows say 8 soldiers, 5 crates, 3 machines; Thaw's table says 6, 4, 2. Which one leads?
  QUESTION C: sticks and kindling need lines in Camp/ForestLitter.cs (Coder 4's). By reading, what he took there is only in memory, so it may lie there again after a load. May our Enemy Coder write that behind a switch, or does Coder 4, with the calls above?

4. RAID AGAINST THE THAW TIMES, worked out from today's sheet, not played: 2 min = 7 of 9 waves, 53 of 84 machines; 4 min and 8.5 min = all 9 waves, all 84. With 8.5 min the last wave starts at about 2 min 40 s, then nothing new for almost 6 minutes.

