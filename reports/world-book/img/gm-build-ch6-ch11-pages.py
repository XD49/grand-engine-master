# Build the World Book ch6 + ch11 phone pages (linked images). Reuses build() from the ch3/ch4 builder.
import os
HERE = os.path.dirname(os.path.abspath(__file__))
p = os.path.join(HERE, "build_ch34.py")
if not os.path.exists(p): p = os.path.join(HERE, "gm-build-ch3-ch4-pages.py")
src = open(p, encoding="utf8").read().split("THRONE = ")[0]
# a card with path "" is a list card: no picture block at all
src = src.replace("""if path else '<div class="missing">Picture missing</div>'""",
                  """if path else ('' if path == "" else '<div class="missing">Picture missing</div>')""")
exec(src)

IMG = WB + "img/"
CON = ROOT + "/wt-art/reports/art/codex/concepts/codex_concept_"
FULL = (0.0, 0.0, 1.0, 1.0)

build("ch6", 6, "Names", "06 - Names",
      (IMG + "gm-name-wall.png", FULL, "The name wall: nine names, each with its picture"),
      "Every name is an engine word: say it, and you know what it does.",
      "Two registers: plain engine words for what you see, mythic names only for the Ancients.",
      [("Locked", "hm-style Locked")],
      [
        ("The family rule", A + "Art - Raider size chart v01.png", (0.0, 0.49, 1.0, 0.87),
         "A siphon drains. A glow plug heats. A knock pounds. An engine seizes.", "PROPOSED",
         "The rule is PROPOSED (P5-1) for future names; the four names are Locked or DECIDED."),
        ("Face, arm, side, gate", IMG + "gm-face-arm-side-gate.png", FULL,
         "Face = the building. Arm = lore. Side = a direction. The wall's openings are gates.", "DECIDED", "names-3."),
        ("Words on screen", IMG + "gm-onscreen-words.png", FULL,
         "To arms · Get to the east seal · Hold the east seal · SEAL CRACKS · Quiet again", "Locked", "UI's raid lines."),
        ("No casino words", ROOT + "/wt-ui/reports/board/img/UI Designer - WB ch6 card 4 no casino words v02.png", FULL,
         "World words only. Nothing from a gambling table.", "Locked",
         "Yes: bars, stage, ship. No: jackpot, bounty, odds, payout. Picture: UI, struck out in steel, never red."),
        ("The engine's parts", A + "Art - Pulpit lever box v01.png", (0.0, 0.47, 0.5, 0.88),
         "The Pulpit, the Lectern, the Inspection Port, the Casting Wheel, the bar shelf.", "Locked", None),
        ("The raiders' names", A + "Art - WB ch5 four lights v01.png", FULL,
         "Siphon, Glowplug, Knocker, the Seizer.", "Locked", "The Seizer DECIDED (of-gm-names-4); its look v1, the low crawler, DECIDED 12-03."),
        ("Names on cards now", G + "Mechanist - Names batch 2 overview.png", FULL,
         "The Offering Table, the Intake Basins, the Pulpit, the Sleeper: waiting on the director.", "PROPOSED", "On a names card."),
        ("Codex only", ROOT + "/wt-ui/reports/board/img/UI Designer - WB ch6 card 8 codex only v03.png", FULL,
         "Lore names live in the codex. The HUD stays plain: “tray”, not “hopper”.", "Locked",
         "Rule Locked; the screen name “the Service Book” and the lore name “the Intake Basins” are PROPOSED. Picture: UI's codex page mock. UI look DECIDED 12-03: D1 Cast plate, final (of-ui-codex-mix); the mix is dropped."),
        ("Tier 3 names", "", None,
         "Clinker and the north: Hot casting, Clinker firing, Steel plate, Refining IV, Heat cores, Bolted plating, Steam lines, Heavy charges, Engine tolerance IV; parts Tempered steel and Heat core.", "DECIDED",
         "Director 12-03 (of-sys-tier3-names), all GM's names. Numbers PROPOSED until the build checks them."),
        ("Call-down names", G + "Mechanist - Call-down names card v01.png", (0.0, 0.0, 1.0, 0.66),
         "Power Stroke, Service Crate, Magneto, Piston Ring, Full Cycle, Long Stroke, the Waking Stroke.", "DECIDED",
         "Director 12-03 (of-gm-calldown-names A). Two renames: Gasket Ring and Firing Order clashed with the Gasket and the 1-3-4-2 order."),
        ("Names batch 3: tiers 0-2", G + "Mechanist - Names batch 3 card v02.png", (0.0, 0.0, 1.0, 0.49),
         "Test bench, Coil, Coil winding, Deeper tray, Charge sockets I and II. Everything else stays.", "PROPOSED",
         "Sent back 12-03: \u201cshould we change the name that is the same as factorio\u201d. GM's answer is card draft v03 (Factorio matches). Screen text only. The Rack waits: out of M1."),
        ("12-03 picks", "", None,
         "The nest: the Sump · regions: Home, the Outskirts, the Wilds, the Deep · the west face: the Drive End.", "DECIDED",
         "Director 12-03, all GM's picks (A)."),
        ("Names still to make", "", None,
         "The Ancients' own name · the barrier · the mend.", "OPEN", None),
      ],
      [("Crown", "The Governor", "OK for the heat-tree branch: it's the crown part, never the Ancient guardians."),
       ("Tree", "The heat-tree renames", "Water jackets, Governor, Running hot, Stoker's pace, Advanced timing (GM picks)."),
       ("Codex", "The codex screen name", "GM pick: the Service Book."),
       ("Build", "DEFEND vs GUARD", "GM pick: DEFEND (GUARD clashes with the Seizer, the nest guard).")],
      "Pictures: GM's flat diagrams and Art's existing sheets.")

build("ch11", 11, "Open Questions", "11 - Open questions",
      (IMG + "gm-decision-tiles.png", FULL, "The top 5 as decision tiles"),
      "Five answers unlock the most work.",
      "Answer these first. The left button on each tile is GM's pick.",
      [("OPEN", "OPEN")],
      [
        ("D1: one engine voice, or four?", A + "Art - Engine v1 side layout.png", FULL,
         "The lore has 4 arms of 4 cylinders; the sound today is one 6-cylinder voice.", "OPEN",
         "Sound's reading: one voice, and each woken arm adds weight."),
        ("D4: who the Siphons are", A + "Art - Siphon final look v01.png", (0.0, 0.1, 0.575, 0.42),
         "The Ancients' last tenders, or born of the blast? It decides their look and the Seizer's lore.", "OPEN", None),
        ("S1: two clocks", IMG + "gm-two-clocks.png", FULL,
         "Heat and faces grow on two clocks. Keep them apart, or tie them?", "OPEN", "Systems' card."),
        ("D15 + D16: enemy colour and lantern amber", A + "Art - World palette v01.png", (0.4, 0.41, 0.8, 0.79),
         "Floor lowered to #383838, raiders stay #6A2E28. Siphon lanterns are amber #FFB04A.", "DECIDED", "Decided on the board, 12-02. Now in Closed."),
        ("C2: the reward line", IMG + "gm-reward-line.png", FULL,
         "Keep the x3 roll, or a flat reward? Odds never on screen.", "PARTLY decided", "“East side open.” is decided."),
        ("D18: the engine marks", "", None,
         "Just black and yellow: the stripe is the mark. Temper band, redline arc and bore row are dropped for now.", "DECIDED",
         "Director 12-03: no new motif needed now."),
        ("D19: the boiling river", CON + "07_boiling_river_v01.png", FULL,
         "A local exception to “the rivers froze or dried”?", "OPEN", "Art's concept 07."),
        ("By owner", "", None,
         "Director · Systems · Art · UI · Home Coder · GM: each has its own list in the chapter.", "OPEN", None),
        ("Closed", "", None,
         "Sizes B · the Seizer · faces and gates · bar openings · night frost · PS2 “sharp” · the Frostpunk line re-worded · stripes allowed again · floor and amber · the metal order · HUD accent #F2B226 · tier 3 names · the hour-3 north seal · the Sump · region names · the Drive End · call-down names · the stripe only · pacing Middle · the Seizer's look v1 · UI look D1 Cast plate · tier 4: shafts now, trains later (tier 5+, far outposts).", "Locked", None),
      ],
      [("D1", "Engine voice", "One voice (Sound's reading)."),
       ("D4", "The Siphons", "PROPOSED: the Ancients' last tenders."),
       ("S1", "Two clocks", "Systems' options card."),
       ("C2", "The x3 roll", "GM agrees with Systems: a flat reward.")],
      "Pictures: GM's flat diagrams, Art's sheets and Art's concept 07.")
