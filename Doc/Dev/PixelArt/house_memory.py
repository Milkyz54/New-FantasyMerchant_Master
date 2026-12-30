"""A visitor just inside the locked house, and a watch stamped with a hollow coin."""
from pathlib import Path
from PIL import Image, ImageDraw
import math

out=Path(__file__).resolve().parents[3]/"Assets/Resources/PixelArt"
def oval(x,y,w,h,c):
    d.ellipse((x-w,y-h,x+w,y+h),"#"+c)

im=Image.new("RGBA",(32,32))
d=ImageDraw.Draw(im)
for r,c in [(4,"562e32"),(3,"dd8932"),(2,"ffda7a"),(1,"5c3031")]:
    oval(16,5,r,r,c)
for r,c in [(13,"442539"),(12,"af6638"),(11,"ffdc76"),(10,"a75d36"),(9,"693d41"),(8,"ffefba")]:
    oval(16,18,r,r,c)
for j in range(12):
    a=j*math.pi/6
    oval(16+round(7*math.sin(a)),18+round(7*math.cos(a)),0 if j%3 else 1,1,"ad6734")
d.line([(12,15),(16,18),(16,12)],"#563146",2)
oval(16,18,1,1,"b6343c")
im.save(out/"DebtWatch.png")

im=Image.new("RGBA",(72,56))
d=ImageDraw.Draw(im)
for j,(x,y) in enumerate([(6,49),(21,43),(20,31),(35,26),(35,16)]):
    s=1 if j%2 else -1
    oval(x,y,3,2,"44293494")
    oval(x+s,y-5,3,3,"442934ab")
    d.line((x-2,y-6,x+1,y-7),"#82553e90")
    for i in range(3):
        d.point((x+s*4+i,y+i),"#66393cc0")
oval(56,21,15,5,"341e32a0")
for y,w,c in [(18,14,"53273b"),(17,14,"ce7736"),(16,13,"ffce72"),(16,11,"933841")]:
    oval(56,y,w,4,c)
for y,w,c in [(14,8,"331d2c"),(13,7,"39708b"),(12,7,"83bcbc"),(10,8,"ddfff1"),(9,9,"48344a"),(9,8,"fff1bb"),(9,6,"983a26"),(10,5,"d5722d")]:
    oval(56,y,w,3,c)
d.line((52,10,55,9),"#ffce60")
d.line((50,13,53,15),"#eafffd")
d.line((58,8,61,10),"#608445")
im.save(out/"DebtVisitor.png")
