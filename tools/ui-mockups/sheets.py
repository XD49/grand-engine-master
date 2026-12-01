from mock import *

ROW = 'display:grid;grid-template-columns:150px 760px 1fr;gap:26px;align-items:center;padding:20px 0;border-top:1px solid #8E919944'

def hierarchy():
    rows = [
        ("Level 0", "Moment word", '<div class="L0" style="font-size:96px;line-height:1">GUSHER!</div>',
         "96–120 px, condensed bold, white-heat <b>#FFD98A</b> with an ember glow. Big moments only, one at a time, at most 2 words. <b>0.9–1.6 s</b>, then it lifts and fades."),
        ("Level 1", "The objective line", '<div class="L1"><span class="tick"></span>Lay a belt from the coal to the fuel tray&nbsp;&nbsp;<span style="color:#FFD98A">0 / 1</span></div>',
         "30 px semibold, bone <b>#E6DDC8</b>, brass mark. Read first in build mode. <b>Stays until done</b>; on done it turns gold, ticks, and slides out (0.6 s). 55% in fight mode."),
        ("Level 2", "Numbers you act on", '<div style="display:flex;gap:40px;align-items:baseline"><span class="L2" style="font-size:40px">0:42</span><span class="L2" style="font-size:40px;color:#FFD98A">×2.75</span><span class="L2" style="font-size:40px">1,240</span><span class="L2" style="font-size:40px;color:#E8553C">FULL</span></div>',
         "28–40 px bold, even-width figures. Bone when fine, <b>amber</b> when it wants you, <b>red #E8553C</b> for danger. <b>Live</b>, never more than 5 on screen. In a burn: 92 px for the two you shift by."),
        ("Level 2b", "Prompt with its key", '<div><span class="key">E</span><span class="L2" style="font-size:26px;font-weight:600">Pour 18 ore into the tray</span></div>',
         "26 px semibold + a brass key cap. Exactly one at a time, bottom centre. Shows <b>while you stand there</b>, fades 0.3 s after."),
        ("Level 3", "Labels and states", '<div style="display:flex;gap:30px;align-items:center"><span class="lab">Wake the next stage</span><span class="L3">until cold</span><span class="L3">Researching Inserters 62%</span></div>',
         "15 px caps (+2 px tracking) or 18–20 px medium, bone at 70–80%. Sits next to a level 2 number. <b>Context only.</b>"),
        ("Level 4", "Tooltips and windows", '<div class="plate" style="padding:10px 14px;width:560px"><div style="font:600 19px Bahnschrift">Drill</div><div class="L4">Mines the ore under it. Stops when its buffer is full: put an inserter on it.</div></div>',
         "17–18 px regular, <b>#C9CBD1</b> on a haze plate. Only on hover (after 0.35 s) or inside a window. Sentences live here and nowhere else."),
        ("Debug", "F12, team only", '<div style="font:13px Consolas,monospace;color:#9fe8a0;background:#000a;padding:8px 12px;width:560px">DEBUG  surge 1/300  swell 25  value/min 0  yield x0.3  variety x1.0</div>',
         "14 px mono, green on black, top-left corner. Looks <b>not</b> like the game on purpose, so nobody mistakes it for HUD. Off in player builds."),
    ]
    body = '<div style="padding:34px 44px">'
    body += '<div style="font:700 38px Bahnschrift;color:#E6DDC8">Text hierarchy v1: what you read first, second, third</div>'
    body += '<div style="font:400 21px Bahnschrift;color:#C9CBD1;margin:8px 0 18px">Sizes at 1080p (scale with screen height; floor 16 px, so the PC1 laptop stays readable). Font: Bahnschrift as the stand-in; Art picks the final face. Colours from the Style Guide (brass, bone, white-heat, haze).</div>'
    for lv, name, sample, rule in rows:
        body += (f'<div style="{ROW}"><div><div style="font:700 24px Bahnschrift;color:#D8A24A">{lv}</div><div style="font:500 18px Bahnschrift;color:#C9CBD1">{name}</div></div>'
                 f'<div style="background:#4E4A46;padding:16px 20px;border-radius:6px">{sample}</div><div style="font:400 19px Bahnschrift;line-height:1.4;color:#D9D3C4">{rule}</div></div>')
    body += ('<div style="font:400 19px Bahnschrift;color:#D9D3C4;margin-top:16px;line-height:1.5"><b style="color:#D8A24A">Timing rules.</b> Hint text: 1.5 s + 0.3 s per word, never under 3 s. '
             'Only one message per slot: a new one replaces, it does not stack. Level 0 and level 2b never show together with a hint in the centre. '
             '<b style="color:#D8A24A">Wording.</b> Verb first, engine words (Lexicon), at most 8 words on screen, never a sentence above level 4.</div></div>')
    render("Text hierarchy v1", page(body, h=1130), h=1130)

def moments():
    S = '<span style="display:inline-block;padding:3px 12px;border-radius:4px;font:700 20px Bahnschrift;background:{c};color:#111">{t}</span>'
    tiers = [("S", "#B9B3A6"), ("M", "#D8A24A"), ("L", "#FF7A26"), ("XL", "#FFD98A")]
    head = ('<div style="display:grid;grid-template-columns:380px 90px 1fr 170px 170px;gap:14px;padding:10px 0;font:700 17px Bahnschrift;letter-spacing:1px;color:#D8A24A">'
            '<div>MOMENT</div><div>SIZE</div><div>WHAT THE SCREEN DOES</div><div>SHAKE (kick)</div><div>FLASH</div></div>')
    rows = [
        ("Ore picked by hand", 0, "small +1 rises off the player (0.5 s)", "0.03", "none"),
        ("Bars land on the tray", 0, "+N float at the tray, merged every 0.3 s; the stage number counts up", "none", "none"),
        ("Belt / building placed", 0, "the ghost snaps solid with a 1.1x pop (0.12 s)", "none", "none"),
        ("New item unlocked", 1, "its hotbar slot glows and bounces in (0.4 s), name above the hotbar", "none", "slot glow"),
        ("Clean shift", 1, "CLEAN tag (level 2), needle flashes, ratio pops 1.15x, one shift light blinks", "0.12", "none"),
        ("Perfect shift", 1, "PERFECT (level 2, gold) + a gold ring bursts on the dial", "0.2", "dial only"),
        ("Drill twin strike", 1, "TWIN over the drill in the world, double ore puff", "0.1", "none"),
        ("Siphon / Glowplug killed", 1, "kill X at the crosshair (0.2 s), corpse burst", "0.05", "none"),
        ("Objective done", 1, "the line turns gold, ticks, slides out; the next one slides in", "none", "none"),
        ("Ship", 2, "bars fly from the dial to the stage number, which counts up; the ratio shatters into sparks", "0.4", "ember edge 0.3 s"),
        ("Drill SURGE", 2, "SURGE! (level 0) over the drill, ore fountain, the tray pile grows", "0.5", "white-heat 15%"),
        ("GUSHER! (a full tank)", 2, "GUSHER! (level 0), the pillar and the burst", "0.25 in fight", "white-heat 12%"),
        ("Milestone (iron x2...)", 2, "IRON x2 (level 0), then a level 3 line with what it now scores", "0.25", "gold edge"),
        ("Power Stroke lands", 2, "a beat of hit-stop (60 ms), the beam, a ring of kill X marks", "0.6", "white-heat 25%"),
        ("Deep Surge", 3, "DEEP SURGE (level 0, 120 px), 120 ms hit-stop, ore rain, the Swell number pours into the tray", "1.0", "white-heat 35%"),
        ("The engine wakes a stage", 3, "everything else fades out, the camera rises, THE ENGINE WAKES fills the screen (2.5 s)", "1.2", "full white-heat 40%"),
        ("A side opens (breach won)", 3, "the seal breaks in the world, the side's rings light in firing order 1-3-4-2", "0.8", "white-heat 30%"),
        ("Flame-out / streak broken", -1, "small grey word at level 2, the gauge dims. Losses stay quiet.", "0.05", "none"),
        ("Meltdown", -2, "red edge pulse, MELTDOWN (level 0, red), the HUD flickers once, then the blackout dim", "1.2", "red 30%"),
    ]
    neg = {-1: ("loss S", "#8E9199"), -2: ("loss XL", "#E8553C")}
    body = '<div style="padding:34px 44px"><div style="font:700 38px Bahnschrift;color:#E6DDC8">Moments list v1: small stays small, big feels big</div>'
    body += ('<div style="font:400 20px Bahnschrift;color:#C9CBD1;margin:8px 0 16px">Systems decides when each moment lands and how big it is; Art owns the world effects, Sound the sounds. This list is what the <b>screen</b> does. Shake = today\'s IsoCamera.Kick scale. '
             'Fight mode caps shake at 0.25 so aim stays true. Settings get a shake slider and a flash slider.</div>')
    body += ('<div style="display:flex;gap:18px;margin-bottom:14px">' + "".join(
        f'<div style="flex:1;background:#2E3238;border-left:6px solid {c};padding:10px 14px"><div style="font:700 26px Bahnschrift;color:{c}">{t}</div><div style="font:400 17px Bahnschrift;color:#C9CBD1">{d}</div></div>'
        for (t, c), d in zip(tiers, ["many per minute: a tick, never words", "a few per minute: a word at level 2, a pop", "a few per burn: level 0 word, small flash", "a few per hour: the screen belongs to it"])) + '</div>')
    body += head
    for name, t, what, sh, fl in rows:
        tag = S.format(c=tiers[t][1], t=tiers[t][0]) if t >= 0 else S.format(c=neg[t][1], t=neg[t][0])
        body += (f'<div style="display:grid;grid-template-columns:380px 90px 1fr 170px 170px;gap:14px;padding:8px 0;border-top:1px solid #8E919933;font:400 19px Bahnschrift;color:#D9D3C4;align-items:center">'
                 f'<div style="font-weight:600;color:#E6DDC8">{name}</div><div>{tag}</div><div>{what}</div><div>{sh}</div><div>{fl}</div></div>')
    body += ('<div style="font:400 19px Bahnschrift;color:#D9D3C4;margin-top:14px;line-height:1.5"><b style="color:#D8A24A">Rules.</b> One level 0 word at a time (a bigger one replaces a smaller one, never the other way). '
             'A level 0 word never covers the crosshair in fight mode (it sits at 25% height). Two XL moments within 3 s merge into one. Long text from today\'s flashes moves to hints or the tooltip.</div></div>')
    render("Moments list v1", page(body, h=1330), h=1330)

if __name__ == "__main__":
    hierarchy(); moments()
