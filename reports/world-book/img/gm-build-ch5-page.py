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
         "The swarm. Sucks fuel from belts and tanks; fights back within 8 m.", "Locked", "1.3 m · hp 3 · hit 25"),
        ("Glowplug", A + "Art - Glowplug final look v03.png", (0.0, 0.09, 0.58, 0.46),
         "The hunter. It wants you, the warmest thing outside the engine.", "Locked", "~3 m long · hp 6 · 0.5 s glow tell · pounce 25 from 10 m"),
        ("Knocker", A + "Art - Knocker final look v03.png", FINAL,
         "Built round stolen pistons. Every step is a knock; you hear it before you see it.", "Locked", "~5 m · hp 12 · hit 35 · charge 6 m/s"),
        ("The Seizer", A + "Art - Seizer final look v01.png", FINAL,
         "A dead Ancient engine block, fed stolen fire. What it grabs stops turning. Hit the firebox door.", "DECIDED",
         "Name DECIDED (of-gm-names-4); violet PROPOSED. 8-10 m · from the 2nd nest"),
        ("Yes / no: silhouettes", CH5, (0.0, 0.06, 1.0, 0.215),
         "Yes: hunch, arrow, block, hump. No: two creatures with the same shape.", "Locked",
         "The old four-legged Siphon read as a Glowplug, so it changed."),
        ("The nest", CH5, (0.0, 0.725, 0.85, 0.97),
         "A fire kept for generations. Clear it, and the warm ground stays.", "Locked",
         "By day, by night, and the Warm Crater once cleared. Fight Locked; lore PROPOSED. The look waits for the Frostpunk fix: a crooked scrap line, not a ring."),
        ("How they sound", None, None,
         "Metal only, no open roar. A pitched-down breath may hide inside the metal, felt and never heard.", "DECIDED",
         "Rule DECIDED 12-03; hooks DRAFT. The nest sounds like an engine missing beats. A play button comes later."),
      ],
      [("D17", "The Seizer's violet firebox", "Waiting on Art's colours card."),
       ("D4", "Who the Siphons are", "GM pick (PROPOSED): the Ancients' last tenders, who kept only one rite: stealing fire."),
       ("Name", "The nest's name", "Still to make (ch6)."),
       ("D15", "Enemy rust below the value floor", "GM agrees with Art: lift the base to #7A3A30.")],
      "Pictures are Art's existing sheets, cropped.")
