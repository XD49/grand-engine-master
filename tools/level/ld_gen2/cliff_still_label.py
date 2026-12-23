# LD-CLIFF-1 still, part 3: slopes in the patch, then crop and label. python cliff_still_label.py <patch.npz> <still.png> <out.png>
import sys,numpy as np; from PIL import Image,ImageDraw,ImageFont; from scipy.ndimage import uniform_filter
P=np.load(sys.argv[1]); Y,sd=P['Y'].astype(float),P['sd']; n=len(Y); st=float(P['st']); Y1=uniform_filter(Y,3); gz,gx=np.gradient(Y1,st); s=np.degrees(np.arctan(np.hypot(gx,gz))); g=np.arange(n)*st-float(P['R']); U=np.repeat(g[None],n,0); b=np.abs(sd)<14
for nm,m in(('hand way',b&(np.abs(U)<5)),('wall',b&(np.abs(U)>25)&(np.abs(U)<90))): q=s[m]; f=q[q>42]; print(nm,'faces: median %.0f, 90%% %.0f, share over 60: %.0f%%'%(np.median(f),np.percentile(f,90),(f>60).mean()*100))
F=lambda n: ImageFont.truetype('C:/Windows/Fonts/segoeuib.ttf',n); im=Image.open(sys.argv[2]).convert('RGB').crop((0,250,1080,970)); d=ImageDraw.Draw(im); I=(28,30,34)
def lab(x,y,t,to):
    w=d.textlength(t,font=F(24)); d.line((x+w/2,y+18,*to),fill=I,width=3); d.rectangle((x,y,x+w+14,y+36),fill=(250,250,250),outline=I); d.text((x+7,y),t,font=F(24),fill=I)
lab(430,560,'Way up with bare hands',(520,430)); lab(700,30,'Steep wall: climbing gear only',(900,230)); lab(40,580,'Man, 1.8 m',(350,525)); lab(60,210,'Top: 22 m higher',(500,262))
im.save(sys.argv[3]); print(im.size)
