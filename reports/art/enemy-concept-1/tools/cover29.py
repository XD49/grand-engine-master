"""SHEPHERD-29: does the neck or the lamp hide the core or the head plate? cover28.py with the neck parts counted as the lamp, and a ninth eye: the close player (env EYE=x,y,z, default 0,-4.8,1.65).
  blender -b <neck29 .blend> -P cover29.py -- 790 811 904 957      prints per target and frame: percent seen with the neck, without it, and lost (8 sides at 10 m, then the close player)"""
import os
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'cover28.py'), encoding='utf-8').read()
for a, b in (("LAMP = [n for n in MESH if n == 'Censer' or n.startswith('Lamp_')]", "MESH = [n for n in MESH if n != 'Lamp_Cone']; LAMP = [n for n in MESH if n.startswith(('Neck_', 'Lamp_'))]; NEAR = Vector([float(x) for x in os.environ.get('EYE', '0,-4.8,1.65').split(',')])"),
             ("for k in range(8):", "for k in range(9):"), ("eye = Vector((10 * math.sin(az), -10 * math.cos(az), 1.65))", "eye = Vector((10 * math.sin(az), -10 * math.cos(az), 1.65)) if k < 8 else NEAR"), ("import bpy, sys, math", "import bpy, sys, math, os")):
    assert src.count(a) == 1, a; src = src.replace(a, b)
exec(compile(src, 'cover28.py', 'exec'))
