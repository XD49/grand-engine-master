import sys
o=[]; P=62
def R(x,y,w,h,f,s="none",e=""): o.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{w:.1f}" height="{h:.1f}" fill="{f}" stroke="{s}" {e}/>')
def T(x,y,t,c="#dfe6ea",z=17,a="start",b=400): o.append(f'<text x="{x:.1f}" y="{y:.1f}" fill="{c}" font-size="{z}" text-anchor="{a}" font-weight="{b}">{t}</text>')
def A(x1,y1,x2,y2,c="#9fb0ba",w=3,d=""): o.append(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{c}" stroke-width="{w}" marker-end="url(#m)" {d}/>')
W="#7a5a3c"; SM="#8d979d"
def man(x,g,c="#e8edf0"):
    o.append(f'<circle cx="{x}" cy="{g-1.62*P}" r="{.13*P}" fill="{c}"/>'); R(x-.17*P,g-1.45*P,.34*P,.75*P,c,e='rx="6"'); R(x-.15*P,g-.72*P,.12*P,.72*P,c); R(x+.03*P,g-.72*P,.12*P,.72*P,c)
def fire(x,g): 
    o.append(f'<circle cx="{x}" cy="{g-20}" r="70" fill="url(#g)"/>'); R(x-22,g-7,44,7,"#4b3626"); o.append(f'<path d="M{x-15} {g-6} Q{x-18} {g-30} {x-2} {g-52} Q{x+18} {g-28} {x+14} {g-6}Z" fill="#ff9a3c"/>')
def ground(x,g,w): R(x,g,w,16,"#cfd8dd"); R(x,g+16,w,10,"#5b534b")
def smoke(x,y,w,h): R(x,y,w,h,SM,e='opacity=".78"')
def card(i,t,sub,good):
    x=30+(i%3)*620; y=110+(i//3)*470; R(x,y,600,450,"#1d2429","#33404a",'rx="8"'); T(x+20,y+34,t,"#ffffff",21,b=600); 
    for k,s in enumerate(sub): T(x+20,y+398+k*26,s,good if k==0 else "#b9c5cc",16.5)
    return x,y+345
def room(x,g,high,w,hole=False,cap=False,door=None):
    top=g-high*P
    if door is None: R(x-10,top,10,high*P,W)
    R(x+w*P,top,10,high*P,W)
    if hole: hx=x+(w-1.6)*P; R(x-10,top-8,hx-x+10,8,W); R(hx+P,top-8,x+w*P+10-hx-P,8,W)
    else: R(x-10,top-8,w*P+20,8,W); hx=0
    if cap: R(hx-.15*P,top-.75*P,1.9*P,7,W); R(x+w*P,top-.75*P,10,.75*P,W)
    return top,hx
GO="#8fd694"; BAD="#ff8d7a"; MID="#ffd27a"
# 1
x,g=card(0,"1  Shut room, no way out",["Smoke reaches his face after about half a minute.","It goes on down to the floor. The flame sinks to embers."],BAD); ground(x+20,g,560); rx=x+170
top,_=room(rx,g,3,4); smoke(rx,top,4*P,2.55*P); fire(rx+3*P,g); man(rx+P,g); 
# 2
x,g=card(1,"2  Open doorway, room higher than the door",["Smoke hangs at 1.3 m. He coughs unless he crouches.","It must sink under the door's top before it gets out."],MID); ground(x+20,g,560); rx=x+190
top,_=room(rx,g,3,4,door=1); R(rx-10,top,10,P,W); smoke(rx,top,4*P,1.68*P); fire(rx+3*P,g); man(rx+1.4*P,g); A(rx+4,top+1.2*P,rx-70,top+.75*P,SM,6)
# 3
x,g=card(2,"3  A smoke hole with a raised cap",["Clean air. The smoke is 0.3 m deep under the roof.","The cap keeps snow off the fire, its open sides let smoke go."],GO); ground(x+20,g,560); rx=x+150
top,hx=room(rx,g,3,4,True,True); smoke(rx,top,4*P,.32*P); fire(rx+3*P-6,g); man(rx+P,g); A(hx+.35*P,top-14,hx-.6*P,top-.45*P,SM,6)
for k in range(5): A(hx+k*26,top-1.25*P,hx+k*26-6,top-.9*P,"#e8f0f4",2)
# 4
x,g=card(3,"4  The wreck: a tall mouth, then a back room",["Back room, thin wood, storm, if the slit over the inner wall does not count.","If it counts (my pick), the smoke stays over 3 m up. In front: clean."],MID); ground(x+20,g,560); k=.78; 
hx=x+110; k=.72; h=3.7*P*k; 
o.append(f'<path d="M{hx} {g-h} L{hx+6*P*k} {g-h} Q{hx+9.6*P*k} {g-h*.93} {hx+9.8*P*k} {g-.3*h} L{hx+9.4*P*k} {g}" fill="none" stroke="#6d7880" stroke-width="11"/>')
bx=hx+4.5*P*k; smoke(hx,g-h+5,4.5*P*k,.15*P*k); smoke(bx,g-h+7,4.2*P*k,1.76*P*k); R(bx-4,g-h,8,(3.7-2.1)*P*k,"#6d7880"); fire(hx+7.6*P*k,g); P0=P; P=P*k; man(hx+6*P,g); P=P0; A(hx+20,g-h+14,hx-70,g-h-22,SM,6); A(hx-90,g-95,hx+50,g-80,"#8fc7ff",5); A(hx-90,g-55,hx+50,g-45,"#8fc7ff",5); T(hx-92,g-112,"wind","#8fc7ff",16); T(bx-6,g-h-14,"inner wall","#dfe6ea",15,"middle")
# 5
x,g=card(4,"5  Wind blowing into the only opening",["The smoke is pushed back in and hangs at 0.9 m.","He learns to put the opening on the side away from the wind."],BAD); ground(x+20,g,560); rx=x+210
top,_=room(rx,g,3,4,door=1); R(rx-10,top,10,P,W); smoke(rx,top,4*P,2.08*P); fire(rx+3*P,g); man(rx+1.4*P,g); 
for q in (.7,1.2,1.7): A(rx-170,g-q*P,rx-24,g-q*P,"#8fc7ff",5)
T(rx-170,g-2*P,"storm","#8fc7ff",16)
# 6
x,g=card(5,"6  Home, seen from outside at night",["A thin line of smoke and a lit gap: someone lives here.","It does not raise the tower's attention (decided for the camp)."],GO); R(x+20,x*0+g-225,560,225,"#10161c"); ground(x+20,g,560); rx=x+190; 
R(rx,g-2.4*P,3.6*P,2.4*P,"#3a2c20",W); R(rx-8,g-2.4*P-8,3.6*P+16,9,"#cfd8dd"); R(rx+2.1*P,g-2.4*P-30,1.3*P,7,"#cfd8dd"); R(rx+3.2*P,g-2.4*P-26,7,20,W)
for q in range(1,4): R(rx+q*.9*P,g-2.2*P,3,2*P,"#ff9a3c",e='opacity=".75"')
R(rx+2.2*P,g-2.4*P-20,.9*P,12,"#ff9a3c",e='opacity=".7"')
o.append(f'<path d="M{rx+2.5*P} {g-2.4*P-30} q-14 -22 6 -36 q24 -14 46 -10 q40 6 70 -8" stroke="{SM}" stroke-width="9" fill="none" opacity=".55" stroke-linecap="round"/>')
open(sys.argv[1],"w",encoding="utf8").write('<html><body style="margin:0;background:#151a1e"><svg xmlns="http://www.w3.org/2000/svg" width="1900" height="1060" font-family="Segoe UI"><defs><marker id="m" viewBox="0 0 10 10" refX="6" refY="5" markerWidth="4" markerHeight="4" orient="auto"><path d="M0 0L10 5L0 10z" fill="context-stroke"/></marker><radialGradient id="g"><stop offset="0" stop-color="#ffb35c" stop-opacity=".6"/><stop offset="1" stop-color="#ffb35c" stop-opacity="0"/></radialGradient></defs>'
 +'<text x="30" y="46" fill="#fff" font-size="29" font-weight="600">SYS-SMOKE-1: smoke gathers under the roof and leaves by the highest opening</text><text x="30" y="80" fill="#b9c5cc" font-size="18">Side views with a fire of two logs (45 kW), except 4. Fire sizes come from the game logs. The smoke numbers are stand-ins of the Systems Designer, by hand.</text>'+"".join(o)+'</svg></body></html>')
