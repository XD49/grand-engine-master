# Build the "More like this: lore" phone page from the md (original concept pictures). Reuses build() from the ch3/ch4 builder.
import os, re
HERE = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(HERE, "gm-build-ch3-ch4-pages.py"), encoding="utf8").read().split("THRONE = ")[0]
src = src.replace("GM, 2026-12-03. Nothing new is decided on this page.", "GM, 2026-12-03. All PROPOSED. Nothing new is decided on this page.")
exec(src)
CON = ROOT + "/wt-art/reports/art/codex/concepts/codex_concept_"
FILES = {"01": "01_sleepers_breath", "04": "04_bore_temple", "05": "05_burnout_craters", "06": "06_salt_river",
         "07": "07_boiling_river", "09": "09_unfinished_works", "10": "10_casting_wheel", "13": "13_feeding_the_seizer",
         "14": "14_lantern_makers", "15": "15_slagback", "17": "17_master_heat_states", "33": "33_first_ignition",
         "34": "34_raid_at_night", "35": "35_great_burnout", "38": "38_raider_totems"}
md = open(WB + "More like this - lore v01.md", encoding="utf8").read()
cards = []
for m in re.finditer(r"^### (\d\d)\. (.+?)\n((?:- .+\n?)+)", md, re.M):
    n, title, body = m.groups()
    ideas, gap = [], None
    for line in body.strip().split("\n"):
        line = line[2:].replace("**", "")
        if line.startswith("GAP"): gap = line
        else: ideas.append(line)
    cards.append((f"{title} (concept {n})", f"{CON}{FILES[n]}_v01.png", (0.0, 0.0, 1.0, 1.0),
                  " ◆ ".join(ideas), "PROPOSED", gap or f"Original concept {n} (Art). New ideas in the same vein."))
assert len(cards) == 15, len(cards)
build("more", "More", "More Like This: Lore", "More like this - lore v01",
      (CON + "33_first_ignition_v01.png", (0.0, 0.0, 1.0, 1.0), "The first ignition, concept 33"),
      "More like this: new lore from the pictures you flagged.",
      "15 concepts, 2-3 new ideas each: places, events, creatures and objects. The original pictures stay.",
      [("PROPOSED", "All PROPOSED")],
      cards,
      [("D19", "The boiling river", "Still a local exception; needs a yes."),
       ("D17", "The Seizer's firebox colour", "Waits for Art's colour card."),
       ("Names", "The Slagback and its slag cousin", "DRAFT; named later with the tier enemies."),
       ("Pick", "Which ideas to keep", "Star the ones you like; GM works them into the chapters.")],
      "Pictures: Art's original concept sheets (not the more-like-this versions).")
