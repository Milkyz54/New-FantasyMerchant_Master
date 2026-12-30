"""Water behind the press. Mineral floor drawn at a quarter of the journal's canvas."""
from pathlib import Path
from PIL import Image, ImageDraw
from random import Random
from kit import mix
import math

out=Path(__file__).resolve().parents[3]/'Assets/Resources/PixelArt'
r=Random(4352)
def start(w,h):
    global im,d
    im=Image.new("RGBA",(w,h))
    d=ImageDraw.Draw(im)
def box(x,y,w,h,c):
    d.rectangle((x,y,x+w-1,y+h-1),"#"+c)
def oval(x,y,w,h,c):
    d.ellipse((x-w,y-h,x+w,y+h),"#"+c)
def poly(p,c):
    d.polygon(p,"#"+c)
def rock(x,y,w,h,a,b,c):
    poly([(x-w,y),(x-w+3,y-h//2),(x-w//3,y-h),(x+w//2,y-h+1),(x+w,y-h//3),(x+w-3,y+2),(x-w//2,y+3)],a)
    poly([(x-w+1,y),(x-w+4,y-h//2),(x-w//3,y-h),(x+w//2,y-h+1),(x+1,y-1)],b)
    poly([(x-w+4,y-h//2),(x-w//3,y-h),(x+w//2,y-h+1),(x+1,y-h//2)],c)
    for i in range(w//3):
        box(x+r.randint(-w//3,w//3),y-r.randint(1,h//2),1,1,a)
def crystal(x,y,h):
    poly([(x-3,y),(x-5,y-h+5),(x,y-h),(x+3,y-h+5),(x+2,y)],"11a1bc")
    poly([(x-3,y),(x-5,y-h+5),(x,y-h),(x-1,y-4)],"83fcee")
    box(x-3,y-h+4,2,3,"f1ffff")
def lamp(x,y):
    box(x,y-23,1,22,"945044")
    for i in range(12,0,-1):
        oval(x,y,i,i,mix("402e39","ffba4e",(1-i/12)**2))
    box(x-4,y-7,9,14,"a04d2f")
    box(x-3,y-5,7,10,"ff913e")
    box(x-1,y-4,3,7,"fff2a3")
    for a in [-7,6]:box(x-5,y+a,11,2,"4a2830")
start(480,270)
box(0,0,480,270,"151830")
for y in range(7,109,17):
    for x in range(0,500,24):
        rock(x+r.randint(-6,6),y,17,r.randint(14,31),"151831","273157","384973")
for y in range(86,270):
    box(0,y,480,1,mix("243052","14142b",(y-86)/184))
for k in range(850):
    x,y=r.randrange(480),r.randrange(90,270)
    box(x,y,r.randrange(1,7),1,r.choice(["2b3550","323655","20314b","191932"]))
for x in [63,342]:
    for i in range(48):
        y=r.randint(20,38)
        box(x+i,y,1,95-y,r.choice(["3b91b9","256098","316ba1","3b79ac","5197bc"]))
        box(x+i,r.randrange(45,82),1,r.randint(1,12),"71bace")
    for i in range(63):
        oval(x+r.randrange(48),93+r.randint(-4,4),r.randrange(1,6),2,r.choice(["55bace","b3f9ec","317aaf"]))
    for i in range(35):box(x+r.randrange(46),98+r.randrange(9),r.randrange(2,8),1,"6acade")
for x in [40,129,179,292,328,403]:
    box(x-6,17,13,83,"221a30")
    box(x-5,21,9,78,"6b3941")
    box(x-5,21,2,76,"a65b44")
    for y in [22,41,85,96]:
        box(x-8,y,17,5,"492739")
        box(x-8,y+1,17,1,"c48056")
    lamp(x,62)
for x in range(0,514,21):
    rock(x,17,15,r.randrange(11,28),"1a1631","292744","534465")
for edge in [9,472]:
    for y in range(27,284,15):
        rock(edge+r.randrange(-6,6),y,r.randint(11,29),r.randrange(14,32),"1b1732","383458","5f5272")
        if r.randrange(3)==0:crystal(edge+r.randint(-8,8),y,r.randint(9,22))
# brass screw press
for y in range(39,72,3):
    box(232,y,16,3,"42253a")
    box(233,y,12,1,"d6894c")
    box(234,y,4,1,"ffdc81")
for x in (211,260):
    box(x,35,9,61,"572c36")
    box(x,35,2,55,"e08c49")
for y,w in [(36,38),(91,39),(96,43)]:
    box(240-w,y,w*2,6,"45263a")
    box(240-w,y,w*2,2,"ce7746")
    box(241-w,y,8,1,"ffdc88")
for radius,color in [(13,"673341"),(11,"faac51"),(9,"a45135"),(8,"f6c560")]:
    oval(240,33,radius,radius,color)
box(237,30,7,7,"43253b")
for x in (62,404):
    for i in range(8):
        oval(x+i*2,106-i,7,3,"ab5837")
        oval(x+i*2,105-i,7,2,"ffcd77")
for i in range(90):
    x,y=r.randrange(480),r.randrange(110,251)
    for j in range(r.randrange(3,10)):
        x+=r.randrange(2,8)
        y+=r.randrange(-2,3)
        box(x,y,4,1,"151831")
        box(x,y+1,3,1,"344164")
        if j%3==0: rock(x,y,4,3,"151831","273157","384973")
im.save(out/"MintHall.png")
start(36,23)
oval(18,19,17,3,"15172a")
rock(19,17,14,14,"2c2b52","4d5585","84a8be")
rock(8,18,8,9,"373059","696181","9390ad")
for x,y in [(11,13),(16,10),(25,12),(23,16)]:
    box(x,y,3,2,"efa65c")
    box(x,y,2,1,"fff6be")
im.save(out/"MintOre.png")
for k in range(1,8):
    start(39,24)
    oval(19,20,18,3,"11152a")
    for j in range(4):
        rock(r.randint(8,30),r.randint(16,20),6,6,"212440","34345e","535479")
    if k==7:
        for x,h in [(13,15),(24,18),(18,20)]: crystal(x,20,h)
    else:
        for j in range(2+k%2):
            x=r.randint(10,28)
            y=16+j
            h=r.randint(8,16)
            rock(x,y,r.randint(7,10),h,"292d50","505779","91a9c2")
            for a in range(3):
                xx=x+r.randint(-4,3)
                yy=y-r.randint(1,h//2)
                box(xx,yy,2,2,"c37546")
                box(xx,yy,1,1,"ffde87")
    im.save(out/f"MintOre{k}.png")
start(96,48)
for i in range(100):
    x=r.randrange(96)
    y=int(40-22*math.sin(x*math.pi/96))+r.randrange(6)
    box(x,y,1,r.randint(2,14),"5ecbff93")
    box(x,y+1,1,1,"c5ffffeb")
im.save(out/"MintSpray.png")
