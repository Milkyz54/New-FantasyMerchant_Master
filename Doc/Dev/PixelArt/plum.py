"""Plumhollow, 24 pixels per unit. Reuse the game's street tiles, furniture and character rig."""
from pathlib import Path
import random, math
import jade_quays as jade
import kit as k, folk, finish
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
people=[
    ('bald','dcd0bb','c42f26',dict(beard='dfd4c2',hat='elder',hatc='b92724',carry='purse')),
    ('bun','754032','e35232',dict(lady=True,hat='flower',apron='edb46a')),
    ('short','ededcf','708032',dict(hat='straw',beard='fbebd3',carry='basket')),
    ('swept','295459','258d85',dict(hat='band',hatc='388cab',scarf='bcdddf')),
    ('half','783934','dc527a',dict(lady=True,hat='flower',trim='ffdf78')),
    ('bald','633931','784091',dict(beard='753e32',trim='ffcf65')),
    ('bun','645259','609956',dict(lady=True,hat='band',hatc='f4c77a',apron='e6cf96')),
    ('bun','75412a','167f75',dict(trim='ffe38c',scarf='fbb157'))]
for i,(style,hair,top,more) in enumerate(people):
    name='plum'+str(i)
    folk.figure(name,skin=[1,0,1,1,2,3,0,0][i],hair=hair,style=style,eyes='804a2e',top=top,
                kind='dress' if i in (1,4,6) else 'robe' if i in (0,2) else 'coat',**more)
    pic=finish.finish(k.parts[name+'-0'][0],name)
    if i==7:pic=pic.resize((28,38),0)
    put(name,pic,16+i*49,900)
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
def window(x,y):
    b(x-16,y-15,33,31,'45201b')
    for i in range(5):
        for j in range(5):
            b(x-14+i*6,y-13+j*5,5,4,random.choice(['f8aa36','ffcf54','ffe577','e8812a']))
    for i in (-9,3):
        b(x+i,y-12,2,25,'703214')
    b(x-17,y+14,35,3,'773512')
    glow(x,y,45)
titles=['TRADE','SPICE','SEEDS','TACKLE','DECOR','RELICS','TEA']
goods=['i_Tomato','i_SunSpice','i_StarMelonSeed','i_CatchFishRare','furn_FEST_09','i_AurethianTile','i_MoonmilkTea']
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
def moon_gate(x,y):
    # Recessed cinnabar doors, carved stone ring and two brass pulls.
    for r,c in [(23,'543339'),(22,'b9996d'),(20,'fff1bc'),(18,'bdad87'),(16,'692429')]:
        k.d.ellipse((x-r,y-23-r,x+r,y-23+r),'#'+c)
    for u in range(-15,16):
        h=round(math.sqrt(240-u*u))
        b(x+u,y-23-h,1,2*h+1,['853126','a53e28','a53e28','c76036'][u%4])
    b(x,y-39,1,32,'581d23')
    for s in (-1,1):
        u=x+5*s
        k.d.ellipse((u-2,y-25,u+2,y-20),outline='#ffcd58')
        b(u-1,y-26,2,2,'fff1a9')
    for j in range(12):
        a=j*math.pi/6
        b(x+round(20*math.cos(a)),y-23+round(20*math.sin(a)),2,2,'a78153')

def counting_frame(x,y):
    b(x-18,y-8,37,17,'eeb34a')
    b(x-17,y-7,35,15,'59291c')
    for u in range(x-14,x+16,5):
        b(u,y-7,1,14,'bf7837')
        for dy in (-5,1,4):
            b(u-1,y+dy,4,2,'eba02e')
            b(u-1,y+dy,3,1,'fff095')
    b(x-17,y-2,35,1,'e7ad49')

def silk(x,y):
    for u in range(-67,68):
        h=6+round(7*math.sin(math.pi*(u+67)/45)**2)
        b(x+u,y,1,h,'bf3230' if u%5 else 'e25337')
        b(x+u,y+h,1,2,'ffc554')
        if u%15==0:b(x+u,y+h+2,1,4,'ffde86')

def shop(x,y,i):
    c=['108473','b64827','c88928','146a74','b53753','68448c','355b98'][i]
    k.shade(x,y,84,10)
    tile('t_darkwood',x-70,y-93,140,90)
    for u in (-67,-19,11,59):post(x+u,y-60,58)
    for u in (-41,40):window(x+u,y-26)
    b(x-11,y-43,22,40,'251921')
    for u in range(-10,11,5):
        b(x+u,y-40,4,36,'814429');b(x+u,y-40,1,36,'ad6933')
    for u in (-5,4):b(x+u,y-23,3,3,'ffcd57')
    for j in range(3):
        b(x-20-j*3,y-6+j*4,40+j*6,5,'433435')
        b(x-19-j*3,y-6+j*4,38+j*6,3,'c4aa87')
    for u in (-38,0,38):window(x+u,y-78)
    if i==1:
        for side in (-1,1):roof(x+side*39,y-122,82,34,c)
    else:
        roof(x,y-122,155,35,c)
    if i==0:
        roof(x,y-147,99,32,c)
        counting_frame(x,y-85)
    if i==6:
        jade.marble(x,y-76,68)
    roof(x,y-74,173,26,c)
    if i in (0,6):moon_gate(x,y)
    if i in (1,4):silk(x,y-49)
    if i==4:
        for u in (-42,-21,21,42):lamp(x+u,y-82)
    jade.marble(x,y,72)
    k.board(x,y-57,titles[i],face='472322',ink_col='ffe594',rim='c9813e')
    for sign in (-1,1):lamp(x+sign*64,y-34)
    for j in range(78):
        u=R(-68,68)
        if abs(u)>25:b(x+u,y+R(0,4),2,1,random.choice(['3e3522','525620','728330']))
    stamp('furn_PLANT_01',x-71,y+4,24)
    stamp('furn_TVTABLE_01',x+46,y+5)
    if i==0:counting_frame(x+46,y-17)
    else:stamp(goods[i],x+46,y-9,20)
    k.board(x-44,y-16,'OPEN',face='434927',small=True)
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
    shop(x,y,doors.index((x,y)))
    for s in (-1,1):
        stamp(random.choice(['tallgrass','rock1']),x+s*83,y+7)
        if 40<x+s*96<920 and y==174:
            stamp('lamp',x+s*93,y+11)
            glow(x+s*93,y-28,48)
for x in range(52,930,66):
    stamp('fence',x,526,70)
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
put('plumTown' ,k.im,0,0)
for i in range(7):
    k.begin(480,270)
    tile('t_darkwood',0,0,480,270)
    tile('t_wood',20,75,440,174)
    for x in (12,108,196,275,367,459):post(x,0,91)
    for x in (63,150,240,324,415):
        window(x,44)
        b(x-34,18,69,4,'ac5624')
    for x in (34,179,299,446):lamp(x,34)
    k.board(240,12,titles[i])
    for x in (61,416):
        stamp('furn_SHELF_01',x,113,64)
        for z in range(3):
            stamp(goods[i],x+z*17-17,73,15)
            stamp(goods[i],x+z*17-17,94,14)
    for x in (118,362):
        stamp('furn_PLANT_01',x,109,29)
        stamp(['furn_WARD_01','furn_OVEN_01','furn_PLANT_01','furn_VASE_01','furn_FLAMP_01','furn_STAT_01','furn_KITCHEN_01'][i],x+(-47 if x<240 else 47),184,43)
    for x in (146,334):
        stamp('furn_DTABLE_01',x,138,53)
        stamp(goods[i],x,118,21)
    color=['14695d','ac3423','ad7521','215883','b42741','693781','284b79'][i]
    for q,c in enumerate(['462126',color,'dea956',color]):
        b(184+q*2,117+q*2,112-q*4,124-q*4,c)
    for y in range(132,232,14):
        for x in (194,285):
            k.l([(x,y),(x+3,y+4),(x,y+8),(x-3,y+4),(x,y)],'ffd383')
    for x in (207,240,273):stamp('furn_TVTABLE_01',x,138)
    for x in (205,275):stamp(goods[i],x,125,18)
    for x in (45,435):
        stamp('furn_FLAMP_01',x,232,28);glow(x,187,65)
    for side in (0,1):
        x=46 if side else 415
        stamp('furn_PLANT_01',x+12,222,30)
        stamp('furn_VASE_01',x-9,227,23)
        stamp('furn_FEST_10',116 if side else 361,73,36)
        lamp(92 if side else 388,49)
        for y in (60,120,165):glow(x+16,y,85)
    for y in (74,120,163):glow(240,y,83)
    jade.salon(i,color,stamp,lamp,glow)
    if i==0:counting_frame(240,118)
    if i==4:
        for u in range(56,450,46):lamp(u,41)
    if i in (1,4):silk(240,21)
    if i==6:
        for u in (99,381):
            stamp('furn_DTABLE_01',u,207,60)
            stamp(goods[i],u,187,20)
    k.board(240,245,'EXIT')
    put('plumRoom'+str(i),k.im,970+(i%2)*490 if i<6 else 0,276*(i//2) if i<6 else 590)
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
atlas.save(out/'Plum.png')
(out/'Plum.txt').write_text(chr(10).join(rows)+chr(10),encoding='utf8',newline=chr(10))
