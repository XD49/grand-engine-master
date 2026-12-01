from mock import *

B, BR, EM, BL, ST, SH = "#E6DDC8", "#D8A24A", "#FF7A26", "#73B3FF", "#8E9199", "#6B6E78"
L = f'stroke="{B}" stroke-width="4" stroke-linejoin="round" stroke-linecap="round"'

# 64x64 hotbar icons: bone silhouette + one accent in the family colour
IC = {
 "Belt": (B, f'<rect x="6" y="22" width="52" height="20" rx="3" fill="{SH}" {L}/><path d="M16 26 l7 6 -7 6 M30 26 l7 6 -7 6 M44 26 l7 6 -7 6" stroke="{BR}" stroke-width="4" fill="none" stroke-linecap="round"/>'),
 "Splitter": (B, f'<rect x="6" y="26" width="18" height="14" rx="2" fill="{SH}" {L}/><path d="M24 33 L38 18 H58 M24 33 L38 48 H58" fill="none" {L}/><path d="M46 13 l6 5 -6 5 M46 43 l6 5 -6 5" stroke="{BR}" stroke-width="4" fill="none" stroke-linecap="round"/>'),
 "Inserter": (B, f'<rect x="10" y="48" width="44" height="8" rx="2" fill="{SH}" {L}/><path d="M24 48 V30 L42 16" fill="none" {L}/><circle cx="24" cy="30" r="4" fill="{B}"/><path d="M42 16 l8 -4 M42 16 l4 8" stroke="{BR}" stroke-width="4" stroke-linecap="round"/>'),
 "Combo arm": (B, f'<rect x="10" y="48" width="44" height="8" rx="2" fill="{SH}" {L}/><path d="M20 48 V28 L36 18 L50 26" fill="none" {L}/><circle cx="20" cy="28" r="4" fill="{B}"/><circle cx="36" cy="18" r="4" fill="{B}"/><path d="M50 26 l6 -6 M50 26 l6 6" stroke="{BR}" stroke-width="4" stroke-linecap="round"/>'),
 "Chest": (B, f'<rect x="10" y="20" width="44" height="34" rx="3" fill="{SH}" {L}/><path d="M10 32 H54" {L}/><rect x="28" y="28" width="8" height="10" rx="1" fill="{BR}"/>'),
 "Rack": (B, f'<path d="M12 10 V56 M52 10 V56 M12 24 H52 M12 40 H52" fill="none" {L}/><rect x="18" y="14" width="10" height="8" fill="{BR}"/><rect x="32" y="14" width="10" height="8" fill="{BR}"/><rect x="18" y="30" width="10" height="8" fill="{BR}"/>'),
 "Drill": (B, f'<rect x="14" y="8" width="36" height="22" rx="3" fill="{SH}" {L}/><path d="M24 30 L32 56 L40 30 Z" fill="{ST}" {L}/><path d="M27 38 H37 M29 45 H35" stroke="{BR}" stroke-width="3"/>'),
 "Big drill": (B, f'<rect x="8" y="6" width="48" height="20" rx="3" fill="{SH}" {L}/><path d="M14 26 L22 52 L30 26 Z M34 26 L42 52 L50 26 Z" fill="{ST}" {L}/><path d="M18 34 H26 M38 34 H46" stroke="{BR}" stroke-width="3"/>'),
 "Smelter": (EM, f'<rect x="12" y="14" width="40" height="42" rx="3" fill="{SH}" {L}/><rect x="22" y="32" width="20" height="14" rx="2" fill="{EM}"/><path d="M26 14 V6 M38 14 V8" {L}/>'),
 "Forge": (EM, f'<path d="M8 30 H46 L56 24 V36 L46 40 H20 L16 52 H40" fill="{SH}" {L}/><path d="M26 22 q4 -8 0 -14 M36 22 q4 -8 0 -14" stroke="{EM}" stroke-width="4" fill="none" stroke-linecap="round"/>'),
 "Assembler": (BR, f'<rect x="10" y="10" width="44" height="44" rx="4" fill="{SH}" {L}/><circle cx="32" cy="32" r="11" fill="none" stroke="{BR}" stroke-width="5" stroke-dasharray="5 4"/><circle cx="32" cy="32" r="4" fill="{B}"/>'),
 "Lab": (BL, f'<rect x="10" y="22" width="44" height="34" rx="3" fill="{SH}" {L}/><circle cx="32" cy="22" r="13" fill="{SH}" {L}/><circle cx="32" cy="22" r="6" fill="{BL}"/>'),
 "Wall": (ST, f'<path d="M6 20 H58 V52 H6 Z M6 36 H58 M22 20 V36 M42 20 V36 M14 36 V52 M32 36 V52 M50 36 V52" fill="{SH}" {L}/>'),
}
FAM = {"Belt": "move", "Splitter": "move", "Inserter": "move", "Combo arm": "move", "Chest": "store", "Rack": "store",
       "Drill": "mine", "Big drill": "mine", "Smelter": "heat", "Forge": "heat", "Assembler": "make", "Lab": "learn", "Wall": "guard"}
FCOL = {"move": BR, "store": BR, "mine": ST, "heat": EM, "make": BR, "learn": BL, "guard": ST}

# building state icons (proposal 3, for Art): world icons, worst wins
STATE = [
 ("Damaged", "#E8553C", '<path d="M32 6 L58 54 H6 Z" fill="#3A3F46" stroke="#E8553C" stroke-width="5" stroke-linejoin="round"/><path d="M30 20 L36 32 L28 38 L34 48" stroke="#E6DDC8" stroke-width="4" fill="none"/>'),
 ("No power", BR, f'<circle cx="32" cy="32" r="26" fill="#3A3F46" stroke="{BR}" stroke-width="5"/><path d="M36 12 L24 34 H34 L28 52" stroke="{BR}" stroke-width="5" fill="none" stroke-linejoin="round"/><path d="M14 50 L50 14" stroke="#E6DDC8" stroke-width="4"/>'),
 ("No fuel", "#9CC8F0", '<circle cx="32" cy="32" r="26" fill="#3A3F46" stroke="#9CC8F0" stroke-width="5"/><path d="M32 12 V52 M15 22 L49 42 M15 42 L49 22" stroke="#9CC8F0" stroke-width="5" stroke-linecap="round"/>'),
 ("No input", BR, f'<circle cx="32" cy="32" r="26" fill="#3A3F46" stroke="{BR}" stroke-width="5"/><path d="M18 22 H46 L40 46 H24 Z" fill="none" stroke="#E6DDC8" stroke-width="4" stroke-linejoin="round"/><path d="M32 8 V18" stroke="{BR}" stroke-width="4" stroke-dasharray="3 3"/>'),
 ("Output full", "#FFD98A", '<rect x="6" y="14" width="52" height="36" rx="4" fill="#3A3F46" stroke="#FFD98A" stroke-width="5"/><path d="M16 26 h32 M16 32 h32 M16 38 h32" stroke="#FFD98A" stroke-width="4"/>'),
]

def svg(body, size, op=1.0):
    return f'<svg width="{size}" height="{size}" viewBox="0 0 64 64" style="opacity:{op}">{body}</svg>'

def cell(inner, sel=False, locked=False, count="", key="1", w=68, dim=False):
    bd = "#D8A24A" if sel else "#8E919966"
    bg = "#3A3F46cc" if locked else "#4C4F57e6"
    c = f'<div style="position:absolute;right:5px;bottom:1px;font:700 18px Bahnschrift;color:{"#8E9199" if dim else "#E6DDC8"};text-shadow:0 1px 2px #000">{count}</div>' if count != "" else ""
    return (f'<div style="position:relative;width:{w}px;height:{w}px;border:{3 if sel else 2}px solid {bd};border-radius:6px;background:{bg};{"transform:translateY(-6px);" if sel else ""}">'
            f'<div style="position:absolute;left:5px;top:1px;font:600 13px Bahnschrift;color:#8E9199">{key}</div>'
            f'<div style="position:absolute;left:{(w-44)//2 - 2}px;top:{(w-44)//2}px">{inner}</div>{c}</div>')

def sheet():
    rows = ""
    for name, (acc, body) in IC.items():
        rows += (f'<div style="display:grid;grid-template-columns:150px 80px 80px 60px 120px;align-items:center;gap:10px;padding:6px 0;border-top:1px solid #8E919922">'
                 f'<div><div style="font:600 18px Bahnschrift;color:#E6DDC8">{name}</div><div style="font:600 12px Bahnschrift;letter-spacing:1px;color:{FCOL[FAM[name]]}">{FAM[name].upper()}</div></div>'
                 f'<div style="background:#4C4F57;width:72px;height:72px;display:flex;align-items:center;justify-content:center;border-radius:6px">{svg(body, 64)}</div>'
                 f'<div>{cell(svg(body, 44), count="12")}</div>'
                 f'<div style="background:#4C4F57;width:40px;height:40px;display:flex;align-items:center;justify-content:center;border-radius:4px">{svg(body, 32)}</div>'
                 f'<div style="font:400 14px Bahnschrift;color:#C9CBD1">64 / slot 44 / 32</div></div>')
    left = (f'<div style="width:560px"><div style="font:700 22px Bahnschrift;color:#D8A24A;margin-bottom:6px">A. The 13 hotbar icons (draft line art)</div>{rows}</div>')
    b = IC["Belt"][1]
    states = ('<div style="display:flex;gap:18px;align-items:flex-end;margin:10px 0 6px">'
              + f'<div style="text-align:center">{cell(svg(b, 44), count="30")}<div class="L3" style="font-size:15px;margin-top:6px">normal</div></div>'
              + f'<div style="text-align:center">{cell(svg(b, 44), sel=True, count="30")}<div class="L3" style="font-size:15px;margin-top:6px">picked</div></div>'
              + f'<div style="text-align:center">{cell(svg(b, 44, .35), count="0", dim=True)}<div class="L3" style="font-size:15px;margin-top:6px">ran out (prop. 1)</div></div>'
              + f'<div style="text-align:center">{cell("", locked=True)}<div class="L3" style="font-size:15px;margin-top:6px">locked</div></div>'
              + f'<div style="text-align:center"><div style="box-shadow:0 0 18px #FFD98A;border-radius:6px">{cell(svg(IC["Lab"][1], 44), count="1")}</div><div class="L3" style="font-size:15px;margin-top:6px">new unlock</div></div>'
              + '</div><div style="font:400 16px Bahnschrift;color:#D9D3C4;line-height:1.4;width:760px">Ran out: the slot keeps its item at 35%, count "0" in steel. Press it and the prompt band says <span class="key">TAB</span> Craft more. Your layout never shuffles.</div>')
    st = "".join(f'<div style="text-align:center;width:120px"><div style="width:84px;height:84px;margin:0 auto;display:flex;align-items:center;justify-content:center">{svg(body, 72)}</div>'
                 f'<div style="font:600 16px Bahnschrift;color:{c}">{i+1}. {n}</div></div>' for i, (n, c, body) in enumerate(STATE))
    right = ('<div style="width:1180px">'
             '<div style="font:700 22px Bahnschrift;color:#D8A24A">B. Slot states</div>' + states +
             '<div style="font:700 22px Bahnschrift;color:#D8A24A;margin-top:30px">C. Building state icons, for Art (proposal 3): one over a building, the worst wins (1 beats 5)</div>'
             f'<div style="display:flex;gap:14px;margin:14px 0">{st}</div>'
             '<div style="font:400 16px Bahnschrift;color:#D9D3C4;line-height:1.45;width:1100px">In the world, 1.2 m above the building, about 0.5 m across, a slow pulse (1 s). Only while the problem lasts. '
             'Red only for damage (danger); amber for a missing feed or power; frost-blue for no fuel (cold = starving, like the frost ring); white-heat for output full (like the FULL stamp). '
             'These sit on the player\'s machines, so Art may prefer bolted square plates to circles; the colours and the order are what matter.</div>'
             '<div style="font:700 22px Bahnschrift;color:#D8A24A;margin-top:30px">D. Rules for the set</div>'
             '<div style="font:400 17px Bahnschrift;color:#D9D3C4;line-height:1.5;width:1100px">'
             'Silhouette first: each icon reads at 32 px as a shape before colour. Bone line art (4 px at 64), one accent in the family colour: brass = move and store, steel = mine and guard, ember = heat, top-blue = learn. '
             'Player builds are boxes (Style Guide shape language); circles stay for the engine and the lab\'s lens. No text inside icons. Drawn at 64 px, shown at 44 in the slot, checked at 32 for the laptop. '
             'These are my drafts for shape and order; Art owns the final line and texture.</div></div>')
    body = ('<div style="padding:28px 34px"><div style="font:700 36px Bahnschrift;color:#E6DDC8">Hotbar icon set v1 and building state icons</div>'
            '<div style="font:400 19px Bahnschrift;color:#C9CBD1;margin:6px 0 16px">All 13 placeable kinds in today\'s code (BKind). Families by accent colour so a glance finds the group.</div>'
            f'<div style="display:flex;gap:50px">{left}{right}</div></div>')
    render("Hotbar icon set v1", page(body, h=1300), h=1300)

if __name__ == "__main__":
    sheet()
