"""Empty Seal, original night interiors in the world's native pixel grid."""
from pathlib import Path
from PIL import Image
import random
import kit as k,folk,finish
r=random.Random(714)
atlas=Image.new('RGBA',(768,480))
rows=[]
def put(name,x,y):
    w,h=k.im.size
    atlas.paste(k.im,(x,y))
    rows.append(f'{name} {x} {y} {w} {h} {w//2} {h}')
b=k.b
ink='20182e';red='912947';ruby='d74a55';gold='f5ae52';paper='ffe8ae';wood='583041';dark='110e25'
def oval(x,y,w,h,c):k.d.ellipse((x-w,y-h,x+w,y+h),'#'+c)
def line(p,c,w=1):k.d.line(p,'#'+c,w)
def poly(p,c):k.d.polygon(p,'#'+c)
def box(x,y,w,h,c,d):
    b(x,y,w,h,c);b(x+1,y+1,w-2,h-2,d)
def gleam(x,y):
    b(x-2,y,5,1,paper);b(x,y-2,1,5,paper)
def mail(x,y):
    box(x,y,20,12,ink,red);line([(x+1,y+1),(x+10,y+7),(x+18,y+1)],ruby,2)
    oval(x+10,y+7,2,2,gold);b(x+10,y+6,1,1,paper)
def juice(x,y):
    box(x-5,y-13,11,14,ink,'752248');box(x-2,y-19,5,7,ink,'a74a61')
    b(x-3,y-19,7,3,gold);b(x-3,y-11,1,8,'ff9d84');oval(x,y-6,3,3,paper);b(x-1,y-7,3,3,ruby)
def quill(x,y):
    poly([(x,y),(x+13,y-26),(x+27,y-31),(x+20,y-16),(x+12,y-15),(x+17,y-14)],paper)
    line([(x,y),(x+24,y-28)],gold)
def bat(x,y,f):
    for a in (-1,1):
        poly([(x,y),(x+a*8,y-5),(x+a*15,y-10+f*16),(x+a*9,y+4),(x+a*7,y+1),(x+a*5,y+6)],ink)
        line([(x,y),(x+a*8,y-5),(x+a*15,y-10+f*16)],'726598')
        oval(x+3*a,y+6,3,2,ruby)
    oval(x,y,5,5,dark);b(x-3,y,2,1,gold);b(x+2,y,2,1,gold);b(x-1,y+6,3,2,gold)
folk.figure('valerian',skin=0,style='swept',top='352a48',hair='ded1c7',kind='robe',lady=False,hat=None,scarf='ac2948')
pic=finish.finish(k.parts['valerian-0'][0],'valerian')
k.begin(42,50)
poly([(3,48),(9,25),(4,14),(20,20),(37,14),(32,25),(40,48)],dark)
poly([(5,46),(11,25),(7,17),(22,24),(34,17),(30,28),(37,46)],red)
k.im.alpha_composite(pic,(21-pic.width//2,50-pic.height));gleam(23,32)
count=k.im.copy();put('sealCount',0,398)
for i in range(2):
    k.begin(34,24);bat(17,12,i);put('sealBat'+str(i),50+i*36,399)
k.begin(24,18);mail(2,4);put('sealMail',126,399)
k.begin(24,24);juice(12,22);put('i_CrimsonJuice',154,399)
k.begin(36,30);juice(12,20);juice(23,20);box(1,15,34,15,ink,wood);mail(8,16);put('sealDelivery',186,399)
k.begin(50,32)
for y in [4,18]:box(4,y,42,13,ink,red)
for x in range(8,45,7):b(x,11,2,2,gold)
for x in [1,41]:box(x,14,8,16,ink,wood);b(x,15,7,3,gold)
b(8,19,34,2,ruby);put('furn_SEAL_01',230,400)
k.begin(110,20);k.d.text((12,4),'CO',fill='#402340');k.d.text((81,4),'RIN',fill='#402340')
line([(26,3),(47,16),(53,8),(59,15),(78,4)],wood,2);b(54,1,1,18,gold);put('sealFold',300,400)
def shelf(x):
    box(x,5,36,94,dark,wood)
    for y in [10,32,54,76]:
        b(x+3,y,30,18,ink)
        for j in range(5):
            a=x+4+j*6;h=r.randint(10,17)
            b(a,y+18-h,5,h,r.choice([red,'346177','815351','605486']));b(a,y+15,5,1,gold)
        b(x+1,y+18,34,1,'bd7353')
def window(x,dawn):
    box(x-40,2,80,90,ink,'825151')
    cols=['1b1c40','222e57','364b78','556994','7e93b6','94bed4'] if not dawn else ['693758','a45256','de6555','ff9353','ffbc66','ffe597']
    for i,c in enumerate(cols):b(x-36,6+12*i,72,12,c)
    for i in range(37):b(r.randrange(x-33,x+34),r.randrange(9,63),1,1,paper)
    for j,c in enumerate([cols[3],cols[4],paper,'fffbe8']):oval(x+14,29 if not dawn else 51,19-j*3,19-j*3,c)
    for i in range(9):
        yy=r.randint(30,54);b(r.randrange(x-32,x+11),yy,r.randint(10,25),1,cols[4])
    for a in range(x-36,x+35,6):
        y=r.randint(52,69);b(a,y,7,78-y,'252640');b(a+3,y+3,1,2,gold)
    for a in [-35,-13,13,34]:b(x+a,6,3,82,wood);b(x+a,6,1,82,'a26a56')
    b(x-35,40,71,3,wood)
for i,name in enumerate(['sealDoor','sealFile','sealMirror','sealReply','sealCellar']+['lesson'+str(a) for a in range(1,7)]):
    k.begin(192,120);b(0,0,192,120,ink)
    for a in range(0,192,12):b(a,0,10,100,'372037');b(a,0,1,100,wood)
    shelf(7);shelf(149);window(96,i==10)
    for a in range(0,39,3):
        b(a,0,3,93-a*2,red if a%6 else wood);b(189-a,0,3,93-a*2,red if a%6 else wood)
    for y in range(89,120,6):b(0,y,192,5,wood);b(0,y,192,1,'a55b4c')
    if i in [2,3]:
        for j,c in enumerate([dark,gold,wood,'ac7854','263354']):oval(96,54,51-j*2,55-j*2,c)
        oval(96,43,15,17,ink);oval(96,77,25,21,ink)
        line([(83,59),(96,71+i*2),(107,59)],'82adc6',2)
        for a in [57,66,100]:line([(a,69),(a+34,25)],'43547b',2)
        box(54,82,84,14,ink,wood);b(66,80,57,4,paper);quill(106,81)
    elif i==1:
        box(39,11,113,96,ink,wood);box(44,13,103,89,gold,paper)
        for y in range(25,78,6):b(53,y,r.randint(25,81),1,'b07e62')
        oval(121,72,14,14,red);line([(111,67),(119,78),(125,70),(129,74)],gold,2)
        k.d.text((59,74),'...RIN',fill='#542544');b(59,87,38,1,wood);b(60,89,38,1,wood);quill(141,95)
    else:
        if i==0:bat(108,23,0)
        if i==4:
            for a in range(47,151,17):juice(a,88)
        else:k.im.alpha_composite(count,(58 if i%2==0 else 105,48))
        box(14,89,164,25,dark,wood);b(15,90,162,2,gold)
        if i in [0,8]:mail(92,87);juice(135,97)
        if i==4:juice(81,102);juice(96,102)
        if i in [6,9]:b(51,90,65,10,paper);quill(82,94)
        if i==5:
            for a in range(28):oval(r.randrange(43,93),r.randrange(91,103),4,2,gold)
        if i in [7,10]:oval(95,96,14,4,paper);oval(95,89,9,7,gold);oval(95,86,8,3,wood)
    for a in [28,165]:
        b(a-2,67,5,22,paper);oval(a,64,3,6,gold);b(a,61,1,6,paper);b(a-5,87,11,3,gold)
    for j,c in enumerate([ink,gold,ink]):k.d.rectangle((j,j,191-j,119-j),outline='#'+c)
    put(name,i%4*192,i//4*122)
out=Path(k.OUT)
atlas.save(out/'EmptySeal.png')
(out/'EmptySeal.txt').write_text(chr(10).join(rows)+chr(10),newline=chr(10))
