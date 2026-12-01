# Systems: radial heat = the power field. 3 panels: stage 0 south, stage 2 south, stage 3 south+east (east warming up).
import math
K=1.5; W=360
def P(x,z,ox): return ox+W/2+x*K, 76+W/2+z*K   # south (z<0) drawn at the bottom: flip z
def pt(x,z,ox): X,Y=P(x,-z,ox); return f"{X:.1f},{Y:.1f}"
def wedge(face,r,ox,col,op):
    # face: 0 N,1 E,2 S,3 W; bearings in maths angle; sector of 90 deg centred on the face normal
    c={0:90,1:0,2:-90,3:180}[face]; pts=[pt(0,0,ox)]
    for i in range(0,31):
        a=math.radians(c-45+3*i); pts.append(pt(r*math.cos(a),r*math.sin(a),ox))
    return f'<polygon points="{" ".join(pts)}" fill="{col}" opacity="{op}"/>'
def band(dmin,dmax,spread,ox):
    # ring band (rounded-square distance) sampled as points within the spread around south
    out=[]
    for i in range(0,61):
        b=math.radians(-spread/2+spread*i/60)
        for d in (dmin,dmax):
            # find radius on bearing b where RefDist = d
            lo,hi=0,200
            for _ in range(40):
                m=(lo+hi)/2; x=m*math.sin(b); z=-m*math.cos(b)
                rd=math.hypot(max(abs(x)-23.5,0),max(abs(z)-23.5,0))
                lo,hi=(m,hi) if rd<d else (lo,m)
            X,Y=P(lo*math.sin(b),lo*math.cos(b),ox); out.append(f'<circle cx="{X:.1f}" cy="{Y:.1f}" r="1.3" fill="#7a4b12"/>')
    return ''.join(out)
def panel(ox,title,sub,wedges):
    g=[f'<text x="{ox+8}" y="48" font-size="17" font-weight="700">{title}</text><text x="{ox+8}" y="64" font-size="12.5" fill="#444">{sub}</text>']
    g.append(f'<rect x="{ox}" y="76" width="{W}" height="{W}" fill="#dfe9f2"/>')  # frost
    for f,r,col,op in wedges: g.append(wedge(f,r,ox,col,op))
    g.append(band(14.5,16.5,60,ox)); g.append(band(32,38,90,ox))
    X0,Y0=P(-23.5,-23.5,ox); g.append(f'<rect x="{X0}" y="{Y0}" width="{47*K}" height="{47*K}" fill="#6b6257"/>')
    X0,Y0=P(-72.5,-72.5,ox); g.append(f'<rect x="{X0}" y="{Y0}" width="{145*K}" height="{145*K}" fill="none" stroke="#555" stroke-dasharray="4,3"/>')
    cx,cy=P(0,0,ox); g.append(f'<text x="{cx}" y="{cy+4}" font-size="11" fill="#fff" text-anchor="middle">engine</text>')
    return ''.join(g)
warm='#f2a541'
body=[panel(10,'Stage 0: south face only','heat 46 m from the centre; frost everywhere else',[(2,46,warm,0.85)]),
      panel(390,'Stage 2: heat grows +10 a stage','66 m: ring 1 within ±45° is warm',[(2,66,warm,0.85)]),
      panel(770,'East face opened (stage 3)','a 2nd front rolls out of the east face, then joins',[(2,76,warm,0.85),(1,76,warm,0.25),(1,40,warm,0.85)])]
key='<text x="10" y="466" font-size="13">orange = heat (machines run, no frost) · blue-white = frost · brown dots = ore rings 0 and 1 · dashed = the Gasket wall (row 73) · south is down</text>'
html=f'<html><body style="margin:0;background:#f4f1ea;font-family:Segoe UI,Arial"><svg width="1140" height="480" xmlns="http://www.w3.org/2000/svg"><text x="10" y="20" font-size="20" font-weight="700">Radial heat from the engine: the frost line is the power line</text>{"".join(body)}{key}</svg></body></html>'
open('heat_radial.html','w',encoding='utf-8').write(html)
