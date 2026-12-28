# Paints the quilted-coat back patch into a copy of the A2b atlas. Needs atlas.npy (from probe.py) and cover.png (from cover.py) in this folder.
import numpy as np
from PIL import Image
A=np.load('atlas.npy')[::-1].copy()
X0,Y0,N=1026,466,104   # free atlas square (2048 px, top-down); UV u 0.5010-0.5518, v 0.7217-0.7725
def crop(x,y,s=140): return np.asarray(Image.fromarray((A[y:y+s,x:x+s]*255).astype('uint8')).resize((N,N),Image.LANCZOS)).astype(np.float32)/255
frost=crop(1400,900); dark=crop(480,1264)   # shoulder frost coat, plain dark coat
L=np.array([0.2126,0.7152,0.0722])
yy=np.linspace(0,1,N)[:,None,None]; xx=np.linspace(0,1,N)[None,:,None]
def norm(c,m): return c*(m/(c@L).mean())
g=np.clip((yy-0.25)/0.7,0,1); g=g*g*(3-2*g)
P=norm(frost,0.43)*(1-g)+norm(dark,0.22)*g
ph=(yy*5+0.04*np.sin(xx*9))%1.0
P=np.clip(P*(0.88+0.18*np.sin(np.pi*ph))*(1-0.28*(np.exp(-(ph/0.07)**2)+np.exp(-((ph-1.0)/0.07)**2))),0,1)
out=A.copy(); out[Y0:Y0+N,X0:X0+N]=P
Image.fromarray((out*255+0.5).astype('uint8')).save("BodyB_Color.png")
