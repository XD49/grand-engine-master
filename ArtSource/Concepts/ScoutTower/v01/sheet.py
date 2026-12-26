import sys, glob
from PIL import Image
T=sys.argv[1]; fs=[f for a in sys.argv[3:] for f in sorted(glob.glob(f'{T}/{a}*/out.png'))]; im=Image.new('RGB',(1920,546*-(-len(fs)//2)))
for i,f in enumerate(fs): a=Image.open(f).convert('RGB'); a.thumbnail((956,540)); im.paste(a,(i%2*960,i//2*546)); print(i, f)
im.save(sys.argv[2])
