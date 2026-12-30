"""Six glazed panels. Gold streets continue across the joints."""
from PIL import Image, ImageDraw
from pathlib import Path
import random
rng=random.Random(277)
art=Image.new("RGB",(288,160),"#123355")
d=ImageDraw.Draw(art)
def block(x,y,w,h,c):
    d.rectangle((x,y,x+w-1,y+h-1),"#"+c)
def line(points,c,width=1):
    d.line(points,"#"+c,width)
def disc(x,y,r,c):
    d.ellipse((x-r,y-r,x+r,y+r),"#"+c)
for i in range(1200):
    block(rng.randrange(288),rng.randrange(160),rng.randrange(1,5),1,rng.choice(["184464","174260","1c5270"]))
for x,y,r in [(66,68,55),(95,44,36),(137,50,42),(196,55,43),(213,90,49),(123,95,49),(65,101,42),(160,100,46)]:
    for t,c in [(6,"1b6d85"),(4,"55bcb2"),(3,"c99559"),(1,"ecc376"),(0,"40766c")]:
        disc(x,y,r+t,c)
for i in range(370):
    x,y=rng.randrange(288),rng.randrange(160)
    if art.getpixel((x,y))==(64,118,108):
        disc(x,y,2,"315960")
        disc(x,y-1,1,"83ad74")
for way in [[(32,96),(86,44),(170,44),(242,108)],[(60,119),(95,84),(196,84),(228,52)],[(54,75),(89,110),(188,110),(222,77)],[(142,18),(142,135)]]:
    line(way,"463748",6)
    line(way,"e8bc77",4)
    line(way,"ffeeac")
river=[(182,-6),(156,28),(169,64),(156,90),(197,123),(207,160)]
for w,c in [(16,"edd595"),(14,"277d97"),(9,"3eafb3"),(2,"9edac6")]:
    line(river,c,w)
for x,y in [(162,44),(159,84),(180,110)]:
    for dy in [-3,0,3]:
        block(x-10,y+dy,21,2,"d6804c")
        block(x-10,y+dy,21,1,"ffda8f")
def pagoda(x,y,n):
    for i in range(n):
        w=13-2*i
        block(x-w+3,y-8,2*w-5,11,"342642")
        block(x-w+4,y-8,2*w-7,9,"b34c38")
        for j in range(x-w+5,x+w-4,4):
            block(j,y-5,2,5,"ffcc62")
            block(j,y-5,1,3,"fff6bd")
        for j in range(-w,w+1):
            h=int(3*(j/w)**4)
            block(x+j,y-10-h,1,5,"302541")
            block(x+j,y-10-h,1,3,"4695a2" if j%3 else "34708a")
            block(x+j,y-11-h,1,1,"f4c676")
        y-=10
    block(x,y-5,1,5,"fac475")
    disc(x,y-6,1,"ffed99")
for x,y,n in [(60,49,2),(106,37,1),(138,79,4),(207,69,2),(38,102,1),(87,98,2),(231,103,3),(114,128,1),(152,122,1),(209,131,1)]:
    pagoda(x,y,n)
for x in [0,96,192]:
    for y in [0,80]:
        for a,c in [(0,"432e40"),(1,"f0bd77"),(2,"81504a")]:
            d.rectangle((x+a,y+a,x+95-a,y+79-a),outline="#"+c)
        for tx in [x+5,x+90]:
            for ty in [y+5,y+74]:
                disc(tx,ty,2,"c18d58")
                disc(tx,ty-1,1,"ffe49c")
art.save(Path(__file__).resolve().parents[3]/"Assets/Resources/PixelArt/AurethiaMap.png")
