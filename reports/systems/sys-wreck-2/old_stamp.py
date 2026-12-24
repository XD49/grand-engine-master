# Marks the old sheet as old. Run once: python -B old_stamp.py
from PIL import Image,ImageDraw,ImageFont
p='SYS-WRECK-2_sheet.png'; a=Image.open(p).convert('RGB'); b=Image.new('RGB',(a.width,a.height+150),(120,40,36)); b.paste(a,(0,150)); d=ImageDraw.Draw(b)
d.text((40,18),"OLD. Do not build from this sheet.",font=ImageFont.truetype('segoeuib.ttf',44),fill=(240,240,240)); d.text((40,86),"SYS-WRECK-4 and 5 replace it. The Watcher is not a place he walks to.",font=ImageFont.truetype('segoeui.ttf',29),fill=(240,240,240)); b.save(p)
