"""Third page. Native world scale with wide memory vignettes."""
from pathlib import Path
from PIL import Image
import random,math
import kit as k, folk, finish, ink_room
rng=random.Random(384)
sheet=Image.new('RGBA',(864,512))
rows=[]
def save(name,x,y,pivot=None):
    w,h=k.im.size
    sheet.paste(k.im,(x,y))
    rows.append(f'{name} {x} {y} {w} {h} {w//2} {pivot or h}')
ink='241831';gold='ffba51';ice='a6fff4';cream='fff1bd';red='bb4052';jade='338d91'
b=k.b
def oval(x,y,r,s,c): k.d.ellipse((x-r,y-s,x+r,y+s),'#'+c)
def poly(p,c): k.d.polygon(p,'#'+c)
def line(p,c,w=1): k.d.line(p,'#'+c,w)
def star(x,y,c):
    b(x-2,y,5,1,c);b(x,y-2,1,5,c);b(x,y,1,1,cream)
def lamp(x,y,sea=False):
    line([(x,y-20),(x,y+16)],gold)
    for j,c in enumerate([ink,'34648b' if sea else red,jade if sea else 'ff703b',ice if sea else gold,cream]):
        oval(x,y,10-j*2,11-j,c)
    for n in [-12,10]:
        b(x-6,y+n,13,3,ink);b(x-5,y+n,10,1,gold)
    b(x-1,y+15,3,5,red)
def pot(x,y):
    for s in [-1,1]:line([(x+6*s,y),(x+9*s,y+9)],ink,2)
    oval(x,y,11,8,ink);oval(x-1,y,9,6,'47375d');oval(x-5,y,3,4,'766084')
    oval(x,y-5,12,4,ink);oval(x,y-5,10,2,'5ce39c');b(x-6,y-6,6,1,cream)
    for u in [-5,0,5]:b(x+u,y+7,3,2,'ff6c3d')
people=[]
for i,name in enumerate(['debtWitch','debtSinger']):
    folk.figure(name,skin=i,style=['half','pony'][i],top=['7546a0','168694'][i],hair=['bcb1e5','223f65'][i],kind='robe',lady=True,hat=None,scarf='eab343')
    pic=finish.finish(k.parts[name+'-0'][0],name) if i else ink_room.guest(True)
    for f in range(3):
        k.begin(56,56)
        k.im.alpha_composite(pic,(18-pic.width//2,54-pic.height-f%2))
        y=62-pic.height-f%2 if i else 18-f%2
        if i==0:
            oval(18,y,16,4,ink)
            poly([(6,y),(16,y-16),(28,y-17),(23,y-13),(29,y)],ink)
            poly([(9,y-2),(17,y-14),(24,y-16),(20,y-12),(26,y-2)],'643e8c')
            b(10,y-4,16,2,gold);star(21,y-4,cream);pot(42,44)
            for a in range(3): oval(38+(a*5+f)%10,35-(f*3+a*5)%15,1,1,ice)
        else:
            for n in range(3):oval(18,51+n*2,17-n*4,1,[jade,'649bcc',ice][n])
            for x in [8,12,22,25]:star(x,y+1,ice)
            star(33,27+f,cream)
        save(name+str(f),i*174+58*f,395,54)
        if f==0:people.append(k.im.copy())
for f in range(3):
    k.begin(32,30)
    oval(15,20,8,7,ink);oval(20,14,6,6,ink);b(21,12,2,2,gold)
    poly([(25,13),(31,16),(24,16)],'6b4a58')
    poly([(17,19),(3,4+f*9),(6,20+f*3),(13,22)],'473761')
    line([(5,9+f*8),(12,18)],'866197');b(11,27,2,3,ink);b(17,27,2,3,ink)
    save('debtCrow'+str(f),360+34*f,396)
for i in range(2):
    k.begin(32,40);b(4,37,24,3,ink);b(15,4,3,34,ink);b(8,34,16,3,gold)
    lamp(16,15,i==0);save(['furn_PEARL_01','furn_TWIN_01'][i],470+35*i,396)
def flower(x,y):
    for u,v in [(-4,0),(-2,-4),(3,-4),(4,1),(0,4)]:
        oval(x+u,y+v,3,3,'636bc5');oval(x+u,y+v,2,2,ice)
    star(x,y,gold)
for n in range(13):
    k.begin(30,36);x=15+n%3-1;y=28-n//3*6
    oval(15,30,9,2,'473644')
    if n==12:line([(15,31),(11,22),(16,21),(18,25)],'b16b45',3)
    else:
        line([(15,30),(x,y)],'245651',2)
        for j in range(n//3+1):
            s=1 if j%2 else -1
            oval(x+4*s,27-j*4,4,2,'226259');b(x+4*s,25-j*4,3,2,'9ad35b')
        if n>=9:flower(x,y)
        elif n>=6:oval(x,y,3,4,'81b0e4')
    save('crop_Moonflower_'+(str(n//3)+['','a','b'][n%3] if n<12 else 'dry'),n*34,462,32)
for i in range(2):
    k.begin(24,24)
    if i:line([(12,21),(12,11)],jade,3);flower(12,9)
    else:
        oval(12,13,8,9,ink);oval(12,13,6,7,'505497');b(5,3,14,3,gold);star(12,12,ice)
    save(['i_Moonseed','i_Moonflower'][i],458+i*28,465)
def cup(x,y):
    oval(x,y+13,24,5,ink);oval(x,y+12,22,4,'88bfd4')
    oval(x,y,17,14,'46859e');oval(x-2,y,14,12,cream)
    for j,c in enumerate([ink,ice,'85403e','d48138']):oval(x,y-3,18-j,6-j,c)
    for s in [-7,3]:line([(x+s,y-9),(x+s+3,y-16),(x+s,y-21)],cream)
def town(x,y,h):
    for j in range(h):
        v=y-j*11
        b(x-10,v-12,21,13,ink)
        for a in [-7,-2,3]:b(x+a,v-7,3,6,ice if j%2 else gold)
        poly([(x-16,v-13),(x-10,v-11),(x,v-20),(x+10,v-11),(x+16,v-13),(x+12,v-8),(x-12,v-8)],ink)
        line([(x-15,v-13),(x-10,v-11),(x,v-19),(x+10,v-11),(x+15,v-13)],jade)
for n,key in enumerate(['Pot','Lake','Cuff','City','Tea','Letter','Bell']+list(range(12))):
    h=90 if n<7 else 58
    k.begin(144,h);m=h//2
    for j,c in enumerate([ink,'423565','775285','b56b86','e39276','ffcb8f'] if n in [0,7,8,9,11,17] else [ink,'25325b','304977','306a91','3b91a0','80d2cb']):
        b(0,j*m//6,144,h,c)
    oval(105,17,10,10,cream)
    for x in range(0,159,9):
        y=rng.randrange(9,m)
        poly([(x-18,m),(x,y),(x+18,m)],'423656')
        poly([(x,y),(x+12,m),(x+6,m-3)],'5e5075')
    b(0,m,144,h-m,'214564')
    for j in range(96):
        x=rng.randrange(144);y=rng.randrange(m,h)
        b(x,y,rng.randrange(2,10),1,gold if abs(x-105)<9 else rng.choice(['347698','1d3052',jade]))
    for j in range(34):b(rng.randrange(144),rng.randrange(m),1,1,ice)
    if n!=1:ink_room.shore(m)
    if n in [0,1]:
        if n==0:
            oval(72,76,42,8,'181b36')
            oval(72,74,41,6,'467975')
            for x in range(37,106,3):b(x,73+(x%5),2,1,'85b67d')
        k.im.alpha_composite(people[n],(43,24))
        for x in [6,136,123,22]:
            for y in range(87,14,-12):
                line([(x,y),(x+2,y-12)],ink,3)
                poly([(x,y),(x-9,y-9),(x-4,y-8)],jade)
        for a in range(12):star(rng.randrange(28,116),rng.randrange(16,82),ice)
    if n in [2,5,12]:
        b(28,9,90,h-14,ink);b(31,11,84,h-19,cream if n!=2 else '477ca4')
        for x in range(32,115,6):b(x,13,3,2,gold)
        if n==2:
            k.d.text((49,29),'CO',fill='#ffdd95')
            line([(70,37),(52,47),(71,58),(85,44)],cream,3)
            line([(89,41),(97,32),(94,46)],cream,2)
            star(63,60,ice)
        else:
            for y in range(21,h-18,6):b(40,y,rng.randrange(32,62),1,'a46751')
            oval(94,h-24,9,9,red);star(94,h-24,gold)
            if n==5:
                line([(32,12),(73,33),(114,12)],'c78358')
                for a in range(7):
                    b(44+a,46,1,3,'b27456')
                    b(46+a,45,1,1,gold)
                k.d.text((40,55),'Tuesday',fill='#702b34')
                for x in range(32,115,5):b(x,76,5,rng.randrange(2,7),'214564')
            else:
                for x in range(18,57,8):
                    b(x,18,1,34,ink)
                    for y in [19,25,39,45]:oval(x,y,3,2,red)
    if n in [3,11,17]:
        for x in range(6,155,22):town(x,m+10,rng.randrange(1,4))
        poly([(67,m+10),(77,m+10),(119,h),(27,h)],'bca695' if n!=17 else ice)
        if n==3:
            for j in range(125):b(rng.randrange(144),rng.randrange(h),rng.randrange(3,13),1,jade)
        if n==11:lamp(89,23)
        if n==17:
            for j in range(100):b(rng.randrange(144),rng.randrange(h),2,2,cream)
    if n in [4,13,16,18]:
        b(0,h-15,144,15,'65394b');cup(69,m+3)
        if n==18:cup(110,m+3)
        else:lamp(18,13,n==4)
    if n==6:
        oval(72,62,7,7,gold);oval(72,22,6,7,gold);oval(72,45,17,22,'ae5a35')
        poly([(57,36),(86,36),(94,60),(50,60)],gold);b(48,59,48,4,ink);b(60,34,4,21,cream);star(85,36,ice)
    if n in [7,8,9]:
        for x in [13,44,76,109,139]:
            if n==7 and x==76:continue
            lamp(x,18,x!=76)
            if n==9 or x!=76:oval(x,48,9,3,ink)
        if n==8:
            oval(59,47,7,6,ink);poly([(53,46),(52,38),(60,43),(66,38),(65,47)],ink);b(57,46,2,1,gold)
    if n==10:
        for x in range(50,96,5):
            line([(72,45),(x,17+abs(x-72)//2)],cream,6);line([(72,45),(x,17+abs(x-72)//2)],'dd8193',2)
        oval(72,35,6,6,ice);star(71,34,cream)
    if n in [14,15]:
        line([(0,55),(62,13),(109,6)],ink,4)
        for x in ([62,83,108] if n==14 else [108]):
            line([(x,14),(x,43)],cream)
            if n==14:line([(x,43),(x-3,47),(x-7,43),(x-7,39)],gold,2)
    for j in range(3):k.d.rectangle((j,j,143-j,h-1-j),outline='#'+[ink,gold,ink][j])
    save('third'+key if n<7 else 'heartScene'+str(key),n%6*144,n//6*94)
    if n==6:
        poly([(73,20),(93,22),(97,64),(76,66),(73,57),(76,50),(69,43),(73,37)],'214564')
        line([(73,21),(73,37),(69,43),(76,50),(73,57),(76,66)],cream)
        save('thirdHalf',151,282)
for i,word in enumerate(['Yellow','Yesterday']):
    k.begin(72,24)
    k.d.text((17,4),word[1:],fill='#462337')
    line([(6,6),(8,12),(11,12),(15,6),(11,18),(7,20),(4,18),(9,15),(21,15)],'462337',2)
    save('third'+word,306+i*76,285)
k.begin(20,20)
oval(9,8,7,6,ink);oval(9,8,5,4,'51426b');b(10,8,6,11,ink);b(11,8,4,9,'f3af69')
b(11,10,2,6,cream);b(3,3,13,2,gold)
save('thirdHand',482,282)
sheet.save(Path(k.OUT)/'ThirdPage.png')
(Path(k.OUT)/'ThirdPage.txt').write_text(chr(10).join(rows)+chr(10),newline=chr(10))
