"""Plumhollow base terrain and props. Build via plum_vale.py to include all painted sprites."""
from pathlib import Path
import random, math
import jade_quays as jade
import kit as k
from PIL import Image, ImageDraw
out=Path(k.OUT)
random.seed(661)
art={}
for sheet in ['World','Rooms','Farlight']:
    tex=Image.open(out/(sheet+'.png')).convert('RGBA')
    for line in (out/(sheet+'.txt')).read_text().splitlines():
        if not line or line.startswith(('@','#')):continue
        name,x,y,w,h,*_=line.split()
        x,y,w,h=map(int,(x,y,w,h))
        art[name]=tex.crop((x,y,x+w,y+h))
atlas=Image.new('RGBA',(2048,1024))
rows=[]
def put(name,im,x,y):
    atlas.paste(im,(x,y))
    rows.append(f'{name} {x} {y} {im.width} {im.height} {im.width//2} {im.height-2}')
b=k.b
R=random.randint
def stamp(name,x,y,w=0):
    im=art[name]
    if w:im=im.resize((w,round(im.height*w/im.width)),0)
    k.im.alpha_composite(im,(x-im.width//2,y-im.height))
def tile(name,x,y,w,h):
    im=art[name]
    for u in range(0,w,im.width):
        for v in range(0,h,im.height):
            k.im.paste(im.crop((0,0,min(im.width,w-u),min(im.height,h-v))),(x+u,y+v))
def glow(x,y,r):
    g=Image.new('RGBA',(r*2+1,)*2)
    d=ImageDraw.Draw(g)
    for j in range(r,0,-1):d.ellipse((r-j,r-j,r+j,r+j),(255,173,38,int(95*(1-j/r)**2)))
    k.im.alpha_composite(g,(x-r,y-r))
def lamp(x,y):
    b(x-1,y-10,2,26,'57251c')
    b(x-2,y+9,4,6,'c93618')
    b(x-1,y+9,1,5,'ffae39')
    for r,c in [(7,'4a171c'),(6,'ad2319'),(5,'e84c16'),(3,'ffa125')]:
        k.d.ellipse((x-r,y-r-2,x+r,y+r+2),'#'+c)
    for j in (-9,8):
        b(x-4,y+j,9,3,'652116');b(x-3,y+j,6,1,'ffc347')
    b(x-2,y-4,2,8,'fff6a6')
    glow(x,y,35)
def post(x,y,h):
    for u,w,c in [(0,9,'321422'),(1,6,'881e18'),(2,2,'c44623'),(2,1,'e58236')]:b(x+u,y,w,h,c)
    for v in (y+4,y+h-6):
        b(x-1,v,11,4,'552719');b(x,v,9,2,'e49e36')
def roof(x,y,w,h,c):
    for v in range(h):
        width=w//2-(h-v)//2
        for u in range(-width,width):
            bend=int(13*(abs(u)/width)**7*(v/h))
            a=(u+width//2)%7
            t=[-.51,.11,.26,.08,0,-.12,-.26][a]+[-.23,.03,0,0,.05,.14][v%6]+R(-5,6)/100
            col=k.light(c,t) if t>0 else k.dark(c,-t)
            if v>h-5:col=['231921','834322','f5b84f','54251c'][v-h+4]
            b(x+u,y+v-bend,1,1,col)
    for s in (-1,1):
        u=x+s*(w//2-2)
        k.l([(u-s*9,y+h-8),(u,y+h-17),(u+s*2,y+h-23)],'613021',4)
        k.l([(u-s*10,y+h-11),(u,y+h-19),(u+s*2,y+h-24)],'ffc751',2)
    b(x-w//2+h//2,y-2,w-h,4,'372126');b(x-w//2+h//2,y-2,w-h,1,'ffca61')
    jade.crest(x,y,w,h,c)
doors=[(480,174),(240,174),(120,414),(360,414),(600,414),(840,414),(720,174)]
k.begin(960,576)
tile('t_grass',0,0,960,576)
jade.garden(960,576,lambda x,y:True)
for x in (240,480,720):
    tile('t_street',x-36,192,72,312)
for y in (180,420):tile('t_street',48,y,864,84)
for x,y in doors:tile('t_street',x-30,y-4,60,20)
for y in (64,108,155,325,383,558):
    for x in range(14,960,32):
        if 260<y<420 and any(abs(u-x)<54 for u in [240,480,720]):continue
        stamp(random.choice(['grand0','willow','grand0','willow','tallgrass']),x,y+R(-5,5),R(43,75))
for x in (47,911):
    for y in range(276,415,5):jade.verge(x,y,True)
for x,y in doors:
    k.shade(x,y,85,8)
    for s in (-1,1):
        stamp(random.choice(['tallgrass','rock1']),x+s*83,y+7)
        if 40<x+s*96<920 and y==174:
            stamp('lamp',x+s*93,y+11)
            glow(x+s*93,y-28,48)
for j in range(550):
    x,y=R(0,959),R(0,575)
    if y%240>174:b(x,y,2,1,random.choice(['ffd5b6','f89588','b76153']))
for x in range(240,900,240):
    for sign in (-1,1):
        for y in (290,326,370,408):
            stamp(random.choice(['rock1','tallgrass','rock1','tallgrass']),x+sign*49,y,28)
        stamp('lamp',x+sign*43,383)
        glow(x+sign*43,344,48)
for x,y in doors:
    for sign in (-1,1):
        glow(x+sign*54,y-23,65)
for x in range(44,915,4):
    for y in (180,264,420,504):
        if min(abs(x-a) for a in (240,480,720))>36:jade.verge(x,y)
post(842,107,74)
b(841,106,34,4,'832418');b(841,106,34,1,'ffcd65')
lamp(868,130)
k.board(851,161,'ROAD',small=True)
put('plumTown' ,k.im,0,0)
# Bell, lacquered cart, and a dark smoke kitten with white socks.
k.begin(72,44)
def disk(x,y,r,c):
    k.d.ellipse((x-r,y-r,x+r,y+r),'#'+c)
b(24,29,42,3,'4b1f15')
b(25,29,40,1,'c37929')
for x in (41,61):
    for r,c in enumerate(['36202a','6e351c','e4973c','502015']):disk(x,36,6-r,c)
    b(x-4,36,9,1,'b16832');b(x,32,1,9,'b16832');disk(x,36,2,'ffcc5b')
for j in range(4):
    y=18+j*3
    b(35,y,34,4,'43202a');b(36,y,32,2,'924221');b(37,y,28,1,'d98337')
for x in (37,64):
    b(x,11,3,20,'662014');b(x,12,1,18,'ffc45b')
for j in range(7):
    b(34+j,12-j,36-2*j,1,['43212d','8e251a','bd3423','c94221','e45625','fc8a36','ffbd4d'][j])
for x in range(34,70,6):
    b(x,13,5,4,'c02e1c');b(x,16,5,1,'ffc442');b(x,13,1,3,'f0782b')
for x in (34,68):
    b(x,13,1,7,'49202a');disk(x,20,3,'a63318');disk(x,20,2,'ffac1b');b(x-1,19,2,3,'fff6b6')
for j in range(2):
    k.l([(21,35),(30,34),(32,29),(30,25)],['291823','514057'][j],5-2*j)
for r,c in [(10,'251627'),(9,'3d304c'),(7,'534260')]:disk(19,30,r,c)
for x in (10,21):
    b(x,32,5,9,'2b1d34');b(x,34,2,5,'534157');b(x-1,39,6,2,'e5d7b0')
b(6,26,20,3,'9a191e');b(7,26,17,1,'ff552d')
disk(14,30,3,'a96514');disk(14,29,2,'ffdb4a');b(13,28,2,1,'fffad6');b(14,30,1,3,'6b3114')
for x,s in [(3,1),(26,-1)]:
    for j in range(9):
        b(x-j*(s<0),4+j,j+1,1,'312238')
        if j>2:b(x+s*2-(j-3)*(s<0),5+j,j-2,1,'d8756c')
for j,c in enumerate(['251828','34273e','483957','544566']):
    k.d.ellipse((2+j,8+j,27-j,27-j*2),'#'+c)
for x in (7,18):
    b(x,15,5,7,'241529');b(x,16,5,5,'ffbb36');b(x+2,16,2,5,'361b23');b(x,16,2,2,'fff9bd')
for x in (3,21):
    b(x,22,5,1,'90768a');b(x,24,4,1,'75607a')
b(13,21,3,2,'ee8979');b(14,23,1,2,'29182e')
b(10,10,8,1,'746387')
put('plumWagon',k.im,445,896)
k.begin(32,40)
lamp(16,18)
put('furn_LAST_01',k.im,530,899)
for i in range(2):
    k.begin(210,78)
    tile('t_grass',0,0,210,78)
    tile('t_street',0,35,210,34)
    for x in (12,58,104,150,196):
        post(x-3,9,42); lamp(x,19)
    if i:
        for x in range(105,210):
            for y in range(78):
                v=int(27*math.sin(.07*y+.04*x)+13*math.sin(.18*y-.03*x))
                if x>131+v//3:
                    shade=min(5,max(0,(x-125+v//2)//15))
                    b(x,y,1,1,['827b8e','9691a4','acaabd','bfc4d1','d6dbdd','f1eae1'][shade])
    put('plumPath'+str(i),k.im,600,602+82*i)
atlas.save(out/'Plum.png')
(out/'Plum.txt').write_text(chr(10).join(rows)+chr(10),encoding='utf8',newline=chr(10))
