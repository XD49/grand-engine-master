from icons import *

# Card picture: hotbar icon set for M1. Q1 slot finish A vs B side by side; Q2 Rack + Combo arm keep or out (asked, no default).
M1 = ["Belt", "Splitter", "Inserter", "Chest", "Drill", "Big drill", "Smelter", "Forge", "Assembler", "Lab", "Wall"]
ASK_M1 = [("Rack", "it fed the burn card hand, which is gone"), ("Combo arm", "combos are parked (Combos = false)")]

def plate(inner, w=68, sel=False, count="", key="1", dim=False):
    # option B: the same art on a bolted brass-rimmed plate (PS2 hardware feel)
    bd = "#D8A24A" if sel else "#8E9199"
    bolts = "".join(f'<div style="position:absolute;{v}:3px;{h}:3px;width:5px;height:5px;border-radius:3px;background:#8E9199;box-shadow:inset 0 -1px 0 #3A3F46"></div>'
                    for v in ("top", "bottom") for h in ("left", "right"))
    c = f'<div style="position:absolute;right:8px;bottom:3px;font:700 18px Bahnschrift;color:{"#8E9199" if dim else "#E6DDC8"};text-shadow:0 1px 2px #000">{count}</div>' if count != "" else ""
    return (f'<div style="position:relative;width:{w}px;height:{w}px;border:{3 if sel else 2}px solid {bd};border-radius:3px;'
            f'background:linear-gradient(#5A5D66,#4C4F57 55%,#42454D);box-shadow:inset 0 2px 0 #8E919955,inset 0 -2px 0 #2E3138;{"transform:translateY(-6px);" if sel else ""}">'
            f'{bolts}<div style="position:absolute;left:12px;top:1px;font:600 13px Bahnschrift;color:#B8BAC0">{key}</div>'
            f'<div style="position:absolute;left:{(w-44)//2 - 2}px;top:{(w-44)//2}px">{inner}</div>{c}</div>')

def bar(fn):
    counts = ["30", "4", "12", "2", "6", "1", "3", "0", "2", ""]
    cells = ""
    for i, n in enumerate(M1[:10]):
        body = IC[n][1]
        dim = counts[i] == "0"
        locked = counts[i] == ""
        if locked:
            cells += cell("", locked=True, key=str((i + 1) % 10))
        else:
            cells += fn(svg(body, 44, .35 if dim else 1), sel=(i == 2), count=counts[i], key=str((i + 1) % 10), dim=dim)
    return f'<div style="display:flex;gap:8px;align-items:flex-end">{cells}</div>'

def scene(fn, label, rec):
    # a 1920-wide strip of the bottom of the screen at 1080p, scaled 0.5 to sit two side by side
    return (f'<div style="width:900px"><div style="font:700 24px Bahnschrift;color:#D8A24A;margin-bottom:8px">{label}'
            f'{" <span style=&quot;color:#FFD98A&quot;>(recommended)</span>" if rec else ""}</div>'
            '<div style="position:relative;width:900px;height:250px;border-radius:8px;overflow:hidden;'
            'background:linear-gradient(#6F6A5E,#5E5A50 60%,#4E4B44);box-shadow:inset 0 0 0 2px #8E919944">'
            '<div style="position:absolute;left:0;right:0;top:40px;text-align:center"><span class="key">E</span>'
            '<span style="font:600 26px Bahnschrift;color:#E6DDC8;text-shadow:0 1px 3px #000">Pour 18 ore into the tray</span></div>'
            '<div style="position:absolute;left:0;right:0;top:104px;text-align:center;font:500 18px Bahnschrift;color:#E6DDC8cc;text-shadow:0 1px 2px #000">Inserter</div>'
            f'<div style="position:absolute;left:74px;bottom:8px">{bar(fn)}</div></div></div>')

def sheet():
    grid = ""
    for n in M1:
        acc, body = IC[n]
        grid += (f'<div style="text-align:center;width:104px"><div style="background:#4C4F57;width:80px;height:80px;margin:0 auto;display:flex;align-items:center;justify-content:center;border-radius:6px">{svg(body, 64)}</div>'
                 f'<div style="font:600 16px Bahnschrift;color:#E6DDC8;margin-top:6px">{n}</div>'
                 f'<div style="font:600 12px Bahnschrift;letter-spacing:1px;color:{FCOL[FAM[n]]}">{FAM[n].upper()}</div>'
                 f'<div style="background:#4C4F57;width:40px;height:40px;margin:6px auto 0;display:flex;align-items:center;justify-content:center;border-radius:4px">{svg(body, 32)}</div></div>')
    asked = "".join(f'<div style="text-align:center;width:150px"><div style="background:#4C4F57;width:80px;height:80px;margin:0 auto;display:flex;align-items:center;justify-content:center;border-radius:6px;border:2px dashed #D8A24A">{svg(IC[n][1], 64)}</div>'
                    f'<div style="font:600 16px Bahnschrift;color:#E6DDC8;margin-top:6px">{n}</div><div style="font:600 12px Bahnschrift;letter-spacing:1px;color:#D8A24A">QUESTION 2</div><div style="font:400 13px Bahnschrift;color:#C9CBD1">{why}</div></div>' for n, why in ASK_M1)
    def menu(names, label, note):
        tiles = "".join(f'<div style="background:#4C4F57;width:52px;height:52px;display:flex;align-items:center;justify-content:center;border-radius:5px;{"border:2px dashed #D8A24A;" if n in dict(ASK_M1) else "border:2px solid #8E919966;"}">{svg(IC[n][1], 40)}</div>' for n in names)
        return (f'<div style="width:900px"><div style="font:700 22px Bahnschrift;color:#D8A24A;margin-bottom:8px">{label}</div>'
                f'<div style="display:flex;gap:6px;flex-wrap:wrap;background:#3A3F46;padding:12px;border-radius:8px">{tiles}</div>'
                f'<div style="font:400 17px Bahnschrift;color:#D9D3C4;margin-top:8px;line-height:1.45">{note}</div></div>')
    q2 = (menu(M1, "Out for M1: 11 kinds", "The build menu and hotbar show only what M1 uses. Both come back when their feature returns (a new job for the Rack, combos unparked).")
          + menu(M1[:4] + ["Rack"] + M1[4:] + ["Combo arm"], "Keep: 13 kinds", "Both stay in the build menu and can be put on the hotbar. The Rack has no job in M1 until it gets a new one; the Combo arm stays locked while combos are parked."))
    body = ('<div style="padding:28px 40px"><div style="font:700 36px Bahnschrift;color:#E6DDC8">Hotbar icons for M1: how the slots are finished, and two icons to decide</div>'
            '<div style="font:400 19px Bahnschrift;color:#C9CBD1;margin:6px 0 18px">Bone line art, one family colour each. Drawn at 64, shown at 44, checked at 32 (bottom row). '
            'The two dashed icons are question 2.</div>'
            f'<div style="display:flex;gap:6px;align-items:flex-start">{grid}<div style="width:30px"></div>{asked}</div>'
            '<div style="font:700 26px Bahnschrift;color:#E6DDC8;margin:34px 0 14px">Question 1. How should the slots look? (hotbar on the bottom edge, 8 px margin, as locked)</div>'
            f'<div style="display:flex;gap:40px">{scene(cell, "A. Flat steel slots, as in HUD v1", True)}{scene(plate, "B. Bolted brass-rim plates (PS2 hardware)", False)}</div>'
            '<div style="display:flex;gap:40px;margin-top:14px;font:400 17px Bahnschrift;color:#D9D3C4;line-height:1.45">'
            '<div style="width:900px">A: the locked HUD v1 slot. Quietest; icons carry the read. The Coder can ship it today with these drafts as 64 px PNGs; Art redraws the art in the PS2 look later without changing slots.</div>'
            '<div style="width:900px">B: same icons on a bevelled plate with four bolts, closer to the forged-steel world. More noise at the screen edge, and the bolts eat corner room for the key number and count.</div></div>'
            '<div style="margin-top:14px;font:400 17px Bahnschrift;color:#C9CBD1">In both: slot 3 picked (brass, lifted 6 px); slot 8 ran out (35%, steel "0", press = "TAB  Craft more"); slot 10 locked. Red is never used in hotbar icons.</div>'
            '<div style="font:700 26px Bahnschrift;color:#E6DDC8;margin:34px 0 14px">Question 2. The Rack and the Combo arm in M1: keep them or take them out? (your call, no default)</div>'
            f'<div style="display:flex;gap:40px">{q2}</div></div>')
    render("Hotbar icons M1 card", page(body, h=1020), h=1020)

if __name__ == "__main__":
    sheet()
