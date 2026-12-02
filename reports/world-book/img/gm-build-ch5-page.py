# Build the World Book ch5 phone page (linked images). Reuses build() from gm-build-ch3-ch4-pages.py.
import os
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, "build_ch34.py") if os.path.exists(os.path.join(HERE, "build_ch34.py"))
           else os.path.join(HERE, "gm-build-ch3-ch4-pages.py"), encoding="utf8").read()
exec(src.split("THRONE = ")[0])  # imports, img(), chip(), build()

CH5 = A + "Art - Ch5 creatures v02.png"
FINAL = (0.0, 0.1, 0.575, 0.42)
build("ch5", 5, "Creatures and Raiders", "05 - Creatures and raiders",
      (A + "Art - WB ch5 size ladder B v01.png", (0.0, 0.0, 1.0, 1.0), "Size ladder B: Master, Siphon, Glowplug, Knocker, the Seizer"),
      "Siphons want your fuel. Glowplugs want your heat.",
      "Siphon 1.3 m · Master 1.8 m · Glowplug ~3 m long · Knocker ~5 m · the Seizer 8-10 m.",
      [("Locked", "Sizes B Locked")],
      [
        ("They come from the smoke", A + "Art - Smoke front looks v0.png", (0.01, 0.12, 0.33, 0.30),
         "They walk out of the Blow-by, toward the only warm, loud thing left.", "Locked", None),
        ("One light each", A + "Art - WB ch5 four lights v01.png", (0.0, 0.0, 1.0, 1.0),
         "Each one carries a single light. At night, an amber lantern always means a Siphon.", "Locked", "The Seizer's violet is PROPOSED."),
        ("Siphon", A + "Art - Siphon final look v01.png", FINAL,
         "The swarm. Sucks fuel from belts and tanks, steals bars off the shelf; fights back within 8 m.", "Locked", "1.3 m · hp 3 · hit 25"),
        ("Glowplug", A + "Art - Glowplug final look v03.png", (0.0, 0.09, 0.58, 0.46),
         "The hunter. It wants you, the warmest thing outside the engine.", "Locked", "~3 m long · hp 6 · 0.5 s glow tell · pounce 25 from 10 m"),
        ("Knocker", A + "Art - Knocker final look v03.png", FINAL,
         "Built round stolen pistons. Every step is a knock; you hear it before you see it.", "Locked", "~5 m · hp 12 · hit 35 · charge 6 m/s. Model: the director's Tripo Knocker is in a production test (rig, animations, Unity); the pick is not final."),
        ("The Seizer", ROOT + "/wt-art/reports/board/img/Art - Seizer v1 refined v01.png", (0.015, 0.39, 0.62, 0.945),
         "A dead Ancient engine block, fed stolen fire. It crawls low; its claws seize. Hit the firebox door.", "DECIDED",
         "Look DECIDED 12-03: v1, the low crawler. Art's refined sheet is on the board (of-art-seizer-v1-refined, open). Name DECIDED (of-gm-names-4); violet PROPOSED. ~9 m long, claws to 8-10 m · from the 2nd nest"),
        ("Yes / no: silhouettes", CH5, (0.0, 0.06, 1.0, 0.215),
         "Yes: hunch, arrow, block, hump. No: two creatures with the same shape.", "Locked",
         "The old four-legged Siphon read as a Glowplug, so it changed."),
        ("The nest: the Sump", CH5, (0.0, 0.725, 0.85, 0.97),
         "A fire kept for generations. Clear it, and the warm ground stays.", "Locked",
         "Name DECIDED 12-03: the Sump, where the drained fuel runs down. On screen “Sump cleared”. By day, by night, and the Warm Crater once cleared. Fight Locked; lore PROPOSED. The look waits for the Frostpunk fix: a crooked scrap line, not a ring."),
        ("How they sound", None, None,
         "Metal only, no open roar. A pitched-down breath may hide inside the metal, felt and never heard.", "DECIDED",
         "Rule DECIDED 12-03; hooks DRAFT. The nest sounds like an engine missing beats. Hear it here: Sound's 14 s sketch, metal only."),
      ],
      [("D17", "The Seizer's violet firebox", "Waiting on Art's colours card."),
       ("GAP", "The Seizer's height", "Was 8-10 m tall with a hump; with v1 that is the claws, the back is ~3.5 m. Art and Systems confirm."),
       ("D4", "Who the Siphons are", "GM pick (PROPOSED): the Ancients' last tenders, who kept only one rite: stealing fire."),
       ("Lore", "More nest lore", "New PROPOSED ideas (lantern climb, glass heap, totem line) on the More like this page."),
       ("D15", "Enemy rust and the value floor", "DECIDED 12-02: the floor is lowered to #383838; raiders stay #6A2E28.")],
      "Pictures are Art's existing sheets, cropped.")

# card 9: Sound's 14 s sketch as a play button (snd/ next to the page)
OUT = WB + "WB ch5 - phone page (linked).html"
h = open(OUT, encoding="utf8").read()
NOTE = "Hear it here: Sound&#x27;s 14 s sketch, metal only.</p>"
assert NOTE in h, "card 9 note not found"
AUD = ('<audio controls preload="none" style="width:100%;margin-top:10px" '
       'src="snd/snd-wb5_card9_how_they_sound.mp3">This browser can not play the sound.</audio>')
h = h.replace(NOTE, NOTE + AUD, 1)
open(OUT, "w", encoding="utf8").write(h); print("ch5 audio added")
