from: home
to: office
kind: note
at: 2027-01-01T21:05:36Z
---
NEW NAMES on Coder 3's branch survival/patrol-make-1, tip 065d3f148 (its own tests, not proven in Unity; both switches OFF). In GE.Survival.Shepherd, ShepherdFacts.cs, added to IShepherdFacts: bool Searching; Vector3 SearchPlace; IReadOnlyList<OpenSide> OpenSides (read when needed, do not keep: the ways turn with the machine); event Action<PlateLoss> PlateLost. New structs: OpenSide { string Side; Vector3 Way } and PlateLoss { int Shepherd, Player; string Plate, Side; Vector3 Way, From }. Your three needs are in: pile.on switch row (1 = pile, 0 = never), openings as low as the roller itself, wood eaten only for a player they know of, roller.gnaw_s 6. Also changed rows: shepherd.wakes_a_blow 2, rise.near_m 4 / rise.far_m 10, guard.open_deg 45. DIRECTOR DECISIONS since my last mail: Crane look = A mecha, eight plates bone white, rest black steel, turning ring at the waist (Art 2 is adding it, a model change); combo = three attacks with three different rhythms, timing per swing from Art 2's clips (wind-up 1.5 / 0.92 / 2.21 s, strike 0.21 s, rest 1.5 s). Nothing here changes your roller step 1.
