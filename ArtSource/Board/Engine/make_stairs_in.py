# Systems: P2 shelf + stairs into the face, deck choice D-balcony vs D-in. Renders stairs_in_deck.html
S=40  # px per metre
def sec(ox,oy,title,deck,grate,sub):
    # section at x=0; o from -8 to +4 -> px; y 0..6
    X=lambda o: ox+(o+8)*S
    Y=lambda y: oy+ (6.2-y)*S
    g=[f'<text x="{ox}" y="{oy-30}" font-size="20" font-weight="700" fill="#222">{title}</text>',
       f'<text x="{ox}" y="{oy-10}" font-size="14" fill="#444">{sub}</text>']
    g.append(f'<rect x="{X(-8)}" y="{Y(0)}" width="{12*S}" height="4" fill="#776"/>')
    # engine body steps (behind face), cut by the wheel slot (x=0 section shows slot open from y1)
    g.append(f'<rect x="{X(-8)}" y="{Y(1.0)}" width="{(8-0)*S}" height="{1.0*S}" fill="#9a958c"/>')
    g.append(f'<text x="{X(-7.8)}" y="{Y(0.4)}" font-size="13" fill="#333">engine (slot open above 1 m)</text>')
    # casting wheel
    g.append(f'<circle cx="{X(-4.2)}" cy="{Y(3.0)}" r="{1.75*S}" fill="none" stroke="#b5651d" stroke-width="5"/>')
    g.append(f'<text x="{X(-5.3)}" y="{Y(3.05)}" font-size="13" fill="#b5651d">Casting Wheel</text>')
    # shelf
    g.append(f'<rect x="{X(0)}" y="{Y(0.5)}" width="{2*S}" height="{0.5*S}" fill="#c9a227" stroke="#7a5c00"/>')
    g.append(f'<text x="{X(0.05)}" y="{Y(0.6)}" font-size="13" fill="#222">shelf</text>')
    # pick inserter row 2
    g.append(f'<rect x="{X(2.2)}" y="{Y(1.0)}" width="{0.6*S}" height="{1.0*S}" fill="#5b7fa6"/>')
    # face line
    g.append(f'<line x1="{X(0)}" y1="{Y(0)}" x2="{X(0)}" y2="{Y(6)}" stroke="#333" stroke-dasharray="5,4"/>')
    g.append(f'<text x="{X(0.05)}" y="{Y(0.2)+30}" font-size="13" fill="#333">face (o 0)</text>')
    # stair band behind (drawn faint: flights at x 2.75..7.5, o -1.55..-0.35)
    g.append(f'<rect x="{X(-1.55)}" y="{Y(3.9)}" width="{1.2*S}" height="{3.9*S}" fill="#2e8b57" opacity="0.18"/>')
    g.append(f'<text x="{X(-1.5)}" y="{Y(1.6)}" font-size="12" fill="#1d5e3a" transform="rotate(-90 {X(-1.5)+10} {Y(1.6)})">stairs (beside)</text>')
    d0,d1=deck
    g.append(f'<rect x="{X(d0)}" y="{Y(3.9)}" width="{(d1-d0)*S}" height="{0.3*S}" fill="#555"/>')
    if grate:
        g.append(f'<rect x="{X(d0)}" y="{Y(3.9)}" width="{(d1-d0)*S}" height="{0.3*S}" fill="url(#gr)"/>')
    # lever
    lo=(d0+d1)/2
    g.append(f'<line x1="{X(lo)}" y1="{Y(3.9)}" x2="{X(lo)}" y2="{Y(5.0)}" stroke="#b22" stroke-width="5"/>')
    g.append(f'<text x="{X(lo)+6}" y="{Y(4.9)}" font-size="13" fill="#b22">lever</text>')
    # iso rays (1 m up per 1 m out) to camera, from the shelf and from wheel front
    for (o,y,c) in [(1.0,0.6,'#c9a227'),(-2.6,2.2,'#b5651d')]:
        g.append(f'<line x1="{X(o)}" y1="{Y(y)}" x2="{X(o+3.9)}" y2="{Y(y+3.9)}" stroke="{c}" stroke-width="2" stroke-dasharray="6,3"/>')
    g.append(f'<text x="{X(1.6)}" y="{Y(5.6)}" font-size="12" fill="#555">→ iso camera rays</text>')
    return '\n'.join(g)
body=[]
body.append(sec(20,100,'D-balcony (fallback)',(-0.6,1.65),False,'deck stays over the shelf centre (x ±2); the stairs are in the face'))
body.append(sec(560,100,'D-in (team pick)',(-2.25,0),True,'deck moves into the face: nothing over the shelf; iron grate x ±1.2'))
notes=[
('D-balcony','+ the Casting Wheel ray clears the deck; the lever, F and the view stay as they are','− the deck (4 m wide) is still over the middle of the shelf, 3.6 m up; the iso camera still sees the bars under it'),
('D-in','+ nothing is over the shelf at all (the director: "not on top of the bar plate")','− the deck hides the wheel\'s lower front from iso → fix: a see-through iron grate in the deck centre; the lever moves 1.65 m in'),
]
y=420
for n,a,b in notes:
    body.append(f'<text x="20" y="{y}" font-size="15" font-weight="700">{n}</text><text x="130" y="{y}" font-size="14" fill="#1d5e3a">{a}</text><text x="130" y="{y+20}" font-size="14" fill="#8b1a1a">{b}</text>'); y+=50
body.append('<text x="20" y="530" font-size="14" fill="#333">Both: the flights go into a slot in the face (o −1.55..−0.35, foot ±7.5 → top ±2.75), clear of the shelf and all 13 picks (14.3 bars/s).</text>')
html=f'''<html><body style="margin:0;background:#f4f1ea;font-family:Segoe UI,Arial"><svg width="1100" height="560" xmlns="http://www.w3.org/2000/svg">
<defs><pattern id="gr" width="8" height="8" patternUnits="userSpaceOnUse"><rect width="8" height="8" fill="#555"/><rect x="2" y="0" width="4" height="8" fill="#f4f1ea"/></pattern></defs>
<text x="20" y="28" font-size="22" font-weight="700">P2 shelf, stairs moved into the face: where does the Pulpit deck go?</text>
{chr(10).join(body)}</svg></body></html>'''
open('stairs_in_deck.html','w',encoding='utf-8').write(html)
