# Two-tier rail idea v01 (Lead, 5 Dec, ideation): main line on the arms + player-drawn feed lines
import sys
OUT = sys.argv[1]
W, H = 1400, 860
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">',
     f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>',
     '<text x="20" y="30" font-size="17" font-weight="bold" fill="#2C2C2A">Two kinds of rail (ideation, not locked) - Lead, 5 Dec. One quarter of the map (south-east), not to scale.</text>']
# land
o.append('<rect x="20" y="50" width="860" height="790" rx="12" fill="#E9E4D6"/>')
o.append('<path d="M20 50 L330 50 Q300 210 160 300 Q90 340 20 330 Z" fill="#D7E3CF" stroke="#BA7517" stroke-width="4"/>')  # crater corner
o.append('<path d="M640 840 Q800 700 880 520 L880 840 Z" fill="#C7CED6"/>')  # seized lands corner
# biome patches
o.append('<ellipse cx="560" cy="300" rx="120" ry="80" fill="#A9D9CF" stroke="#0F6E56"/><text x="560" y="262" font-size="12" text-anchor="middle" fill="#0F6E56" font-weight="bold">Radiator</text>')
o.append('<circle cx="300" cy="560" r="62" fill="#D9BE94" stroke="#8A6B3A" stroke-width="3" stroke-dasharray="3 2"/><text x="300" y="520" font-size="12" text-anchor="middle" fill="#5C3D0E" font-weight="bold">Flywheel Hill</text>')
o.append('<circle cx="640" cy="620" r="48" fill="#BFB7A6" stroke="#BA7517" stroke-width="2.5"/><text x="640" y="688" font-size="12" text-anchor="middle" fill="#854F0B" font-weight="bold">burst crater</text>')
# arms (main line beds)
o.append('<rect x="20" y="110" width="860" height="34" fill="#CFCABB" stroke="#8A867B" stroke-dasharray="5 3"/>')
o.append('<rect x="60" y="50" width="34" height="790" fill="#CFCABB" stroke="#8A867B" stroke-dasharray="5 3"/>')
# main line: heavy double track
for x1, y1, x2, y2 in ((20, 127, 880, 127), (77, 50, 77, 840)):
    o.append(f'<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="#2C2C2A" stroke-width="7"/><line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="#FFFFFF" stroke-width="2.5" stroke-dasharray="8 6"/>')
# home corner
o.append('<rect x="56" y="106" width="42" height="42" fill="#EF9F27" stroke="#854F0B" stroke-width="1.5"/><text x="104" y="98" font-size="12" font-weight="bold" fill="#2C2C2A">Home</text>')
# head stations (transfer yards)
for cx, cy in ((400, 127), (760, 127), (77, 450), (77, 760)):
    o.append(f'<circle cx="{cx}" cy="{cy}" r="30" fill="#D3CFC2" stroke="#3F3E3A" stroke-width="1.2"/><rect x="{cx-11}" y="{cy-11}" width="22" height="22" fill="#FFFFFF" stroke="#2C2C2A" stroke-width="2"/>')
o.append('<text x="400" y="82" font-size="12" text-anchor="middle" fill="#2C2C2A" font-weight="bold">Head 2 yard</text><text x="760" y="82" font-size="12" text-anchor="middle" fill="#2C2C2A" font-weight="bold">Head 3 yard</text>')
o.append('<text x="118" y="455" font-size="12" fill="#2C2C2A" font-weight="bold">Head 2 yard</text><text x="118" y="738" font-size="12" fill="#2C2C2A" font-weight="bold">Head 3 yard</text>')
# feed lines (player drawn, light, curvy)
FEED = ["M400 157 C420 220 470 260 520 290", "M760 157 C740 220 700 260 655 290", "M107 450 C170 470 220 520 245 545",
        "M400 157 C430 300 520 470 610 590", "M107 760 C250 760 420 700 600 640"]
for d in FEED:
    o.append(f'<path d="{d}" fill="none" stroke="#378ADD" stroke-width="3" stroke-linecap="round"/><path d="{d}" fill="none" stroke="#FFFFFF" stroke-width="1" stroke-dasharray="3 5"/>')
# outposts
for cx, cy in ((530, 295), (645, 293), (252, 552), (612, 596)):
    o.append(f'<rect x="{cx-9}" y="{cy-9}" width="18" height="18" fill="#1D9E75" stroke="#085041" stroke-width="1.2"/>')
# trains
o.append('<rect x="210" y="118" width="70" height="18" rx="3" fill="#993C1D"/><text x="245" y="131" font-size="11" text-anchor="middle" fill="#FFFFFF" font-weight="bold">heavy train</text>')
o.append('<rect x="465" y="376" width="34" height="13" rx="3" fill="#1F4E79" transform="rotate(62 482 382)"/><text x="500" y="372" font-size="11" fill="#1F4E79" font-weight="bold">tram</text>')
# legend panel
kx = 910
def t(y, s, sz=12.5, c="#2C2C2A", b=False):
    o.append(f'<text x="{kx}" y="{y}" font-size="{sz}" fill="{c}" {"font-weight=" + chr(34) + "bold" + chr(34) if b else ""}>{s}</text>')
t(70, "MAIN LINE (on the arms)", 14, "#2C2C2A", True)
for i, s in enumerate(["Heavy track on the arm causeway: flat, solid, already graded.",
                       "Big, slow trains carry a lot of ore. Cheap to lay here.",
                       "Stops only at the Head yards. One train per arm, so no",
                       "signals to manage (keeps the factory 4x lighter)."]):
    t(92 + i*18, s)
t(184, "FEED LINES (anywhere you draw them)", 14, "#378ADD", True)
for i, s in enumerate(["Light track the player draws freely from a Head yard",
                       "out to an outpost. Small trams, one per line, there and",
                       "back. Curves and slopes are fine; long ones cost more.",
                       "Each land gives its own ore, so each outpost is a reason",
                       "to build a line out into it."]):
    t(206 + i*18, s)
t(316, "HEAD YARDS (the link)", 14, "#2C2C2A", True)
for i, s in enumerate(["Trams unload, the heavy train loads. The yard is a small",
                       "base to build and to defend."]):
    t(338 + i*18, s)
t(394, "WHY IT FITS THE GAME", 14, "#1D9E75", True)
for i, s in enumerate(["- Not rigid: the arms are the spine, your lines are the ribs.",
                       "- Feed lines and outposts sit out in the open: raids hit",
                       "  them, so the fighting half has places to defend.",
                       "- Grows with the Sides: Side 2 a hand-crank trolley,",
                       "  Side 3 trams and the main line to Heads 2-3,",
                       "  Side 4 main line to Head 4 and the arm ends.",
                       "- The heavy line could also leave the arms, but only",
                       "  with costly bridges and cuttings (a late upgrade)."]):
    t(416 + i*18, s)
t(580, "FOR CODER 1 (later, after Milestone 1)", 14, "#7F77DD", True)
for i, s in enumerate(["Feed lines = player-drawn curves; one tram per line means",
                       "no signals. Main line = fixed path per arm. Works with",
                       "the sim/view split and host-run co-op."]):
    t(602 + i*18, s)
o.append('<g font-size="12" fill="#2C2C2A">'
         '<line x1="910" y1="700" x2="950" y2="700" stroke="#2C2C2A" stroke-width="7"/><line x1="910" y1="700" x2="950" y2="700" stroke="#FFFFFF" stroke-width="2.5" stroke-dasharray="8 6"/><text x="960" y="704">main line</text>'
         '<line x1="910" y1="724" x2="950" y2="724" stroke="#378ADD" stroke-width="3"/><text x="960" y="728">feed line</text>'
         '<rect x="921" y="738" width="18" height="18" fill="#1D9E75" stroke="#085041"/><text x="960" y="752">outpost (mine)</text>'
         '<rect x="919" y="766" width="22" height="22" fill="#FFFFFF" stroke="#2C2C2A" stroke-width="2"/><text x="960" y="782">Head yard</text></g>')
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
