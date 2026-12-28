# ART-COLOUR-1: the three directions. sRGB 0..255. human = old paint and cloth, loot = cloth and light, machine = ring and eye
D = dict(A=dict(human=(126, 46, 36), loot=(214, 160, 42), machine=(120, 214, 255)),        # army red / brass / ice blue
         B=dict(human=(188, 140, 34), loot=(58, 186, 176), machine=(255, 26, 34)),         # warning yellow / teal / blood red
         C=dict(human=(80, 86, 54), loot=(228, 118, 28), machine=(176, 84, 255)))          # field green / rescue orange / violet
def lin(c): return tuple((v/255/12.92 if v/255 <= .04 else ((v/255+.055)/1.055)**2.4) for v in c)
