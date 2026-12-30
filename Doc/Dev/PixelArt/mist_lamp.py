"""A quarry light and a flake of shale, in forest pixels."""
from pathlib import Path
import kit as k
from PIL import Image,ImageDraw

out=Path(k.OUT)
def oval(x,y,w,h,c):
    d.ellipse((x-w,y-h,x+w,y+h),'#'+c)
def box(x,y,w,h,c):
    d.rectangle((x,y,x+w-1,y+h-1),'#'+c)
im=Image.new("RGBA",(64,72))
d=ImageDraw.Draw(im)
for r in range(30,10,-1):
    oval(32,32,r,r,"ffca66"+format(2+(30-r)**2//5,"02x"))
box(31,1,2,17,"523445")
for j,c in enumerate(["392538","902c38","d34930","ff792e","ffaf45","ffdf83"]):
    oval(32,32,13-2*j,16-j,c)
for x in [25,38]: box(x,21,1,23,"ec6931")
for y in (15,46):
    box(24,y,17,5,"402732")
    box(25,y+1,15,2,"aa6336")
    box(26,y+1,10,1,"ffde82")
box(28,29,9,8,"9f3929")
box(30,31,5,4,"ffed87")
box(31,51,3,4,"feaf4e")
oval(32,56,3,3,"a42d38")
for x in range(30,35):box(x,58,1,9-x%3,"ed693f" if x%2 else "ae3337")
im.save(out/"QuarryGlow.png")
im=Image.new("RGBA",(6,5))
d=ImageDraw.Draw(im)
oval(3,2,2,2,"574455");box(1,1,4,2,"a09ba4");box(2,0,3,1,"ffe6bd")
im.save(out/"QuarryChip.png")
