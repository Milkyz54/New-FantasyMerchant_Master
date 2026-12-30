"""Lantern Fair evening stalls. Same 24 px scale, character rig and palette as Amberlake."""
import random, math
from pathlib import Path
from PIL import Image,ImageDraw
import kit as k, hollow_folk as town

out=Path(k.OUT)
random.seed(801)
atlas=Image.new('RGBA',(768,480))
rows=[]
def pack(id,x,y):
    atlas.paste(k.im,(x,y))
    w,h=k.im.size
    rows.append(f'{id} {x} {y} {w} {h} {w//2} {h}')
art={}
for sheet in ('World','Rooms','Farlight'):
    tex=Image.open(out/(sheet+'.png')).convert('RGBA')
    for row in (out/(sheet+'.txt')).read_text().splitlines():
        if not row or row.startswith(('@','#')):continue
        name,x,y,w,h,*_=row.split()
        x,y,w,h=map(int,(x,y,w,h))
        art[name]=tex.crop((x,y,x+w,y+h))
def stamp(name,x,y,w):
    pic=art[name]
    pic=pic.resize((w,round(pic.height*w/pic.width)),0)
    k.im.alpha_composite(pic,(x-w//2,y-pic.height))
b=k.b
def light(x,y,r):
    g=Image.new('RGBA',(r*2+1,r*2+1))
    d=ImageDraw.Draw(g)
    for i in range(r,0,-1):d.ellipse((r-i,r-i,r+i,r+i),(255,158,43,int(102*(1-i/r)**2)))
    k.im.alpha_composite(g,(x-r,y-r))
def lantern(x,y):
    b(x-1,y-9,2,18,'4b2231')
    for j,c in enumerate(('4b1b28','db4b20','ffac26','fff597')):
        b(x-4+j,y-5+j//2,9-j*2,11-j,c)
    b(x-3,y-6,7,2,'9c5827');b(x-3,y+5,7,2,'9c5827')
    light(x,y,29)

k.begin(432,162)
for y in range(162):
    b(0,y,432,1,k.light('211c3e',.25*y/162))
for i in range(145):b(random.randrange(432),random.randrange(70),1,1,random.choice(('fbeab8','907a9f','ffc8a6')))
for i,c in enumerate(('f4c18b','ffebb4','fffdcc')):k.d.ellipse((316+i,10+i,349-i,43-i),'#'+c)
for j,c in enumerate(('443957','2f2b49','231f39')):
    for x in range(432):
        y=int(54+14*j+10*math.cos(x*.048+j)+13*math.sin(x*.023+j))
        b(x,y,1,90,c)
for x in range(0,432,35):
    y=random.randrange(54,76)
    b(x,y,34,52,'301e32')
    for i in range(14):b(x+i,y-i,33-i*2,2,'191932')
    for i in range(6):b(x+4+4*i,y+4,3,8,random.choice(('ffc267','c37442','4a3043')))
for y in range(88,162,7):
    for x in range(-9 if y%2 else 0,432,18):
        b(x,y,17,6,random.choice(('56404c','473649','513e4c')))
        b(x+1,y,15,1,'73535b')
petals=random.Random(201)
for i in range(120):
    x,y=petals.randrange(432),petals.randrange(90,159)
    b(x,y,2,1,'9c5960' if i%2 else 'b07469')
    if i%4==0:b(x+2,y-1,1,1,'efb487')
for x in range(432):
    y=round(9+14*abs(math.sin(math.pi*x/108)))
    b(x,y,1,2,'251c2a')
    if x%24==6:lantern(x,y+10)
pack('lanternRow',0,0)
for i,c in enumerate(('498550','495892','ad4332','2a8492','764e9c','c5813e','633b68','404f67','353248')):
    name='fairKeeper'+str(i)
    town.burrow(name,skin=i%4,base=['long','short','bun','swept','long','short','bob','bald','short'][i],
                style=['loops','topknot','highbun','','loops','topknot','','',''][i],
                robe=c,hair=['763821','4d2b23','35223a','593439','d7b681','984c25','c9abc1','977768','221935'][i],
                lady=i in (0,2,4,6),hat=['plum',None,'pin','dou','plum','pin',None,None,None][i],
                hatc='8b5433',beard='86452d' if i==1 else 'c8bfac' if i==7 else None,
                trim='ffd28a',sash='964262',ears=.77,frames=(0,))
    pic=k.parts['hf_'+name+'-0'][0]
    k.begin(80,90)
    for x in (9,67):
        b(x,19,5,68,'361d2a');b(x+1,19,2,66,'9c4f2c')
    k.im.alpha_composite(pic,(40-pic.width//2,66-pic.height))
    if i==8:
        for j,col in enumerate(('161125','26203e','44395e')):
            k.d.ellipse((25+j,28+j,55-j,55-j),'#'+col)
        k.d.polygon([(28,38),(39,41),(52,38),(47,48),(40,51),(33,48)],'#f7d69d')
        for x in (33,43):b(x,42,5,2,'331b2e')
    for y in range(22):
        w=30+y//3
        b(40-w,y+3,2*w,1,k.dark(c,(y%6)*.043))
        for x in range(40-w,40+w,10):b(x,y+3,3,1,k.light(c,.25))
    for x in range(4,76,9):
        k.d.ellipse((x,20,x+9,29),'#'+k.dark(c,.32))
        b(x,24,9,2,'efbd56')
    b(4,60,72,24,'3b2028')
    for y in (62,69,76):
        b(6,y,68,6,'81402c');b(6,y,68,1,'be7341')
    b(2,59,76,4,'582632');b(2,59,76,1,'f1ba63')
    for x in range(6,75,7):
        for y in (8,14,20):
            b(x,y,4,1,k.light(c,.12))
            b(x+2,y-2,1,2,k.dark(c,.32))
        b(x,61,1,18,'4c2a31')
    for x in (11,69):
        b(x-3,29,7,2,'ffcd69')
        b(x-1,40,3,9,'ae3234')
        b(x,42,1,6,'f58442')
        lantern(x,36)
        for z in range(3):
            b(x-3+z,70-z,1,1,'ffc879')
            b(x+3-z,70-z,1,1,'ffc879')
            b(x-3+z,70+z,1,1,'b5703d')
            b(x+3-z,70+z,1,1,'b5703d')
        b(x,69,1,3,'f98848')
    stamp('i_'+['Grape','IronOre','HoneyBread','fish_carp','Catnip','BrassGear','Crystal','Apple','RareWood'][i],20,62,18)
    stamp('i_'+['Lettuce','SilverOre','MeatStew','IceFish','Honey','Clay','MT009','GrapeJuice','GoldenMushroom'][i],60,62,18)
    pack('fairStand'+str(i),84*i,180)
k.begin(144,96)
for y in range(96):b(0,y,144,1,k.light('201931',.15*y/96))
for y in range(67,96,6):b(0,y,144,5,'65332e');b(0,y,144,1,'a25931')
for x in (12,132):lantern(x,22)
for x in (41,100):
    for u in (-17,17):k.l([(x,30),(x+u,57)],'d79244',1)
    for j in range(6):b(x-18+j*2,57+j,36-j*4,1,['ffe295','be7239','925329','aa6631','d59346','753526'][j])
b(68,13,6,58,'b46c3b');b(69,14,2,55,'ffda74')
b(35,26,72,4,'a15b32');b(35,26,72,1,'ffd774')
for x in (57,60,63):b(x,24,1,8,'eee1ad')
for i in range(4):b(56-i*2,70+i,30+4*i,1,'e59d48')
for x in (24,119):
    b(x,0,3,66,'442338')
    b(x,0,1,66,'7b4446')
for x in range(32,116,8):b(x,78,5,1,'af6544')
light(41,44,24)
pack('barterScale',450,0)
# Keepsakes for W01, the repair slip and the covered signature.
for i in range(8):
    k.begin(92,46)
    for y in range(46):b(0,y,92,1,k.light('251c36',y/210))
    if i==0:
        b(13,9,66,31,'ab6032');b(16,12,60,24,'582739')
        for x,w in [(27,5),(44,7),(64,10)]:
            b(x-w,32-w,w*2,w,'e79532');b(x-2,28-w,4,5,'fff39b')
            b(x-w+1,33-w,2,w-3,'ffdd63')
    elif i==1:
        b(15,33,61,4,'f3cd91')
        for y,c in [(28,'94411e'),(25,'ffde86'),(19,'dc7735'),(14,'fff1bc'),(11,'44222e')]:b(25,y,43,6,c)
        for x in (28,39,56):b(x,14,6,6,'3d2124')
        b(44,6,7,7,'df3231')
    elif i==2:
        for y in range(27,46):b(0,y,92,1,random.choice(('2f5268','376678','437c81')))
        for x in (33,58):
            k.d.ellipse((x-5,6,x+5,16),'#131126')
            b(x-6,17,13,10,'131126')
        k.l([(33,27),(25,44)],'1a2037',7)
    elif i==4:
        for x in (14,40,65):stamp('i_fish_carp',x,34,24)
    elif i==5:
        for x in (20,46,72):lantern(x,22)
    else:
        b(12,5,68,36,'ae7048');b(13,5,65,33,'ffe5a3')
        for y in (12,18,24,30):b(19,y,random.randrange(23,40),2,'a67045')
        if i==3:
            b(16,7,58,7,'be5234');b(36,20,21,10,'8b4c30')
        if i==6:lantern(66,24)
        if i==7:
            for x,y,r in [(45,26,10),(58,24,6),(61,15,2),(34,17,3)]:k.d.ellipse((x-r,y-r,x+r,y+r),'#30182a')
    pack('fairMemory'+str(i),i*96,285)
from night_gifts import keepsakes
keepsakes(k,pack)
from night_goods import goods
goods(k,pack,rows)
atlas.save(out/'LanternFair.png')
(out/'LanternFair.txt').write_text(chr(10).join(rows)+chr(10),encoding='utf8',newline=chr(10))
