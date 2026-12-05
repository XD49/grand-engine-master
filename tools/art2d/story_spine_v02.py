# GM Storyline v02 (but/therefore) spine, drawn (Lead, 6 Dec, PROPOSED)
import sys
OUT = sys.argv[1]
W, H = 1400, 1000
INK, GREY = "#2C2C2A", "#5F5E5A"
o = [f'<svg xmlns="http://www.w3.org/2000/svg" width="{W*2}" height="{H*2}" viewBox="0 0 {W} {H}" font-family="Arial, Helvetica, sans-serif">', f'<rect width="{W}" height="{H}" fill="#FFFFFF"/>']
def t(x, y, s, sz=15, c=INK, b=False, a="start"):
    fw = 'font-weight="bold"' if b else ""
    o.append(f'<text x="{x}" y="{y}" font-size="{sz}" fill="{c}" text-anchor="{a}" {fw}>{s.replace("&","&amp;")}</text>')
t(20, 36, "Storyline v02, the spine: each better fuel pushes the shafts out to the next ring of the map (GM, PROPOSED)", 21, b=True)
t(20, 60, "59 beats, each joined by BUT or THEREFORE. Here is one line per part; the full beats are in the GM's file.", 15, GREY)
ROWS = [
 ("PROLOGUE", "~20 min", "no engine", "#E8E6E0", "beyond the Cold Smoke", [
   "The Rule forbids engines. THEREFORE the town trades: a yearly haul over the uncle's pass.",
   "BUT his brother hides a sealed ancient flask in his pack.  BUT heat-hunters hit the camp; his father dies.",
   "THEREFORE he runs into a whiteout, lost.  BUT the snow is a cornice: the Fall-in. No way back."]),
 ("SIDE 1  The Waking", "0-5 h", "coal -> pressed coal", "#FFF3DE", "Home + the Skirt (to 550 m)", [
   "THEREFORE he crawls into a frozen forest.  BUT the 'trees' are the Stems, around a gigantic dead engine.",
   "THEREFORE he pours in the flask: it roars.  BUT it burns out; the warmth pulls back to a small ring.",
   "THEREFORE coal and cranking to live.  BUT the ring is too small: THEREFORE shafts, Flywheel, pressed coal."]),
 ("SIDE 2  The Bowl", "5-11 h", "Pitch -> Spirit", "#FBE7CF", "the crater floor, to the rim", [
   "Pitch seeps far out, the frozen Pan, the Blowout with the Deep's door (seen now, opened in Side 4).",
   "Outposts, the Deadblock run; lost people come down the Overflow; the Firewall and warding stones.",
   "Spirit wakes the third face, which powers the Head lift: THEREFORE the Climb-out of the crater."]),
 ("SIDE 3  The Settlement", "11-17 h", "Spirit", "#F6DCC0", "outside the rim, to 1.6 km", [
   "The Hands, Flywheel Hills, the Radiator, the burst craters.  THEREFORE the Line: trains and the gun wagon.",
   "BUT the uncle's camps refuse to trade.  BUT the brother arrives with the Primer recipe.",
   "THEREFORE the Deadblock hunt."]),
 ("SIDE 4  The Arm Ends", "17-24 h", "the Primer (made)", "#F1CBAA", "1.6-2.2 km, the four ends", [
   "He makes the Primer himself: shaft reach 2.5 km.  BUT the uncle leads the town in.",
   "The four arm ends (N Intake, E Squeeze, S Power, W Exhaust): vaults hold the Turnover parts.",
   "BUT the last seal is in the Deep."]),
 ("THE END", "", "", "#E4D7EE", "", [
   "The Vigil -> the Last Carving -> the Turnover -> the twist (the 'Stacks' are Heads, the 'causeways' are arms)",
   "-> the Far Gods: the open road."])]
y = 82
for nm, hrs, fuel, col, place, lines in ROWS:
    h = 40 + len(lines) * 26
    o.append(f'<rect x="20" y="{y}" width="1360" height="{h}" rx="10" fill="{col}"/>')
    t(36, y + 28, nm, 17, b=True); t(320, y + 28, hrs, 15, GREY, True); t(440, y + 28, fuel, 15, "#8A4A1E", True); t(740, y + 28, place, 15, "#3C6E91", True)
    for j, l in enumerate(lines): t(36, y + 56 + j * 26, l, 14.5)
    y += h + 10
t(20, y + 20, "Also in the file: 36 concept-art places in story order (no enemies), 13 cut/rewritten beats, PROPOSED renames.", 14, GREY)
o.append('</svg>')
open(OUT, "w", encoding="utf-8").write("\n".join(o))
