"""Original closing plates in the same grid, folk and palette as Empty Seal."""
from pathlib import Path
from PIL import Image
import random
import kit as k, hollow_folk as town, moon_quay
names=['Lake'+str(i) for i in range(4)]+['End1','End2','End3','Ink','Curtain','Dawn','Slip','Mask','In','Out']+['Face'+str(i) for i in range(4)]+['Clerk1','Clerk2','Clerk3','Vow4','Vow7','Vow3']
atlas=Image.new('RGBA',(768,720))
rows=[]
b=k.b
night='191733'; lake='315684'; edge='151226'; plum='6c2c50'; rose='f47b88'
wood='583041'; amber='ffac4f'; gold='ffdb84'; silk='fff2bf'; jade='45b6b1'
def oval(x,y,w,h,c):k.d.ellipse((x-w,y-h,x+w,y+h),'#'+c)
def line(points,c,w=1):k.d.line(points,'#'+c,w)
def poly(points,c):k.d.polygon(points,'#'+c)
def actor(name,hair,cloth):
    elder=name=='grand'
    town.burrow(name,skin=1,hair=hair,base='swept',style='topknot' if elder else '',
                ears=.78,robe=cloth,trim='f6c876' if elder else 'a8bfdf',sash='ad394f',
                beard=hair if elder else None,hat='pin' if elder else None,
                item='papers' if name=='clerk' else None,frames=(0,))
    return k.parts['hf_'+name+'-0'][0]
grand=actor('grand','e9c693','437c7e')
count=actor('valerian','ded1c7','352a48')
clerk=actor('clerk','2e2846','3e517c')
def place(pic,x,y):
    k.im.alpha_composite(pic,(x-pic.width//2,y-pic.height))
def cup(x,y):
    oval(x,y,10,3,edge);oval(x,y-2,9,2,gold)
    oval(x,y-6,6,5,'9bdada');oval(x,y-9,7,3,silk);oval(x,y-9,5,2,wood)
    line([(x,y-13),(x+2,y-16),(x,y-20)],'daac91')
def bank(n):
    for y,c in enumerate([night,'2e325d','484578','835480','d47a81','ffc477']):b(0,y*10,192,10,c)
    for j in range(53):b(r.randrange(192),r.randrange(38),1,1,silk)
    oval(122,27,16,16,gold);oval(122,27,14,14,silk)
    for i in range(13):
        x=i*18-9
        poly([(x-25,59),(x,r.randrange(21,48)),(x+33,59)],'494166')
    b(0,58,192,62,lake)
    for i in range(8):
        x=i*25-4
        b(x,43,23,16,wood)
        poly([(x-4,34),(x+4,36),(x+10,30),(x+17,36),(x+26,34),(x+21,44),(x,44)],night)
        line([(x-3,36),(x+1,41),(x+19,41),(x+25,36)],'886073')
        for a in [3,12]:
            c=amber if i!=3 and i<=n else night
            b(x+a,47,7,8,c);b(x+a+3,47,1,8,wood)
            for j in range(8):b(x+a+r.randrange(5),61+j*3,r.randrange(2,6),1,c)
    for j in range(160):
        x=r.randrange(191);y=r.randrange(59,120)
        b(x,y,r.randrange(1,10),1,r.choice([jade,lake,'426999',night]) if abs(x-121)>12 else gold)
    moon_quay.waterfront(n)
    for i in range(6):
        y=75+i*9;b(41-i*6,y,84+i*12,9,edge);b(42-i*6,y,82+i*12,7,wood);b(43-i*6,y,79+i*12,1,'bb6654')
    moon_quay.pier()
    for a in [0,190]:
        for j in range(45):
            x=a+r.randrange(-35,36);y=r.randrange(34)-8
            oval(x,y,7,6,plum);oval(x,y-3,6,4,'b74268');oval(x+2,y-5,3,2,rose)
    for j in range(20):b(r.randrange(192),r.randrange(25,116),2,1,rose)
for i,key in enumerate(names):
    r=random.Random(600)
    k.begin(192,120)
    bank(i*2 if i<4 else 8)
    moon_quay.boughs()
    if key.startswith('Vow'):
        if key=='Vow4':
            for a in [18,169]:
                b(a-2,15,5,94,wood);b(a-11,14,24,3,edge)
            for x in range(21,171):
                y=13+int(15*(1-((x-96)/76)**2));b(x,y,1,2,edge)
                if x in (38,65,96,127,154):
                    oval(x,y+11,8,10,plum);oval(x,y+10,6,9,rose)
                    oval(x,y+11,4,7,amber);b(x-3,y+20,7,2,gold);b(x,y+22,1,5,rose)
            for x in (78,110):poly([(x-6,90),(x+6,90),(x+12,119),(x-11,119)],night)
        elif key=='Vow3':
            for x in range(12,190,21):
                b(x,80,6,26,wood);b(x-2,79,10,4,gold)
            b(0,85,192,4,wood);b(0,86,192,1,amber)
            poly([(40,49),(31,44),(31,55)],rose)
            oval(47,49,10,5,amber);oval(50,48,6,3,gold);b(52,47,2,2,night)
            for x,y in [(30,60),(51,61),(60,66)]:oval(x,y,1,2,silk)
        else:
            for j in range(3):k.d.arc((55-j*8,86-j*3,136+j*8,96+j*3),0,180,'#'+jade)
            for x in [89,96,103]:oval(x,33,1,1,silk)
    elif key.startswith(('Lake','Clerk')):
        if key=='Clerk1':
            for x in range(117,159,5): b(x,76,4,3,'815457')
        place(clerk,136 if key=='Clerk1' else 91,80 if key=='Clerk1' else 97)
        if key=='Clerk2':
            for t in range(5):oval(99+t*4,68+t*6,1,2,silk)
        if key=='Clerk3':b(93,67,13,3,night)
    else:
        for x in [6,163]:
            b(x,0,23,120,edge);b(x+3,0,16,120,plum);b(x+6,0,2,120,rose)
            for y in [12,18,83,91]:b(x+1,y,21,2,amber)
        for x in [40,147]:
            line([(x,0),(x,35)],edge);oval(x,30,10,14,'a32e46');oval(x,29,7,13,'f35443')
            oval(x,30,4,10,amber);b(x-5,15,11,3,gold);b(x-5,43,11,3,gold);b(x-1,46,3,9,rose)
        if key in ('Dawn','Curtain'):
            if key=='Curtain':b(30,0,132,91,plum)
            else:
                for j,c in enumerate(['dd6150',amber,gold,silk]):b(30,16*j,132,16,c)
                for x in range(34,163,16):b(x,0,2,69,wood)
            moon_quay.window(key)
            place(count,106,91)
        if key.startswith('Face') or key in ('In','Mask','Out'):
            place(grand,97,90)
            n=int(key[-1]) if key.startswith('Face') else 0 if key=='Mask' else 3
            if n<3:
                oval(97+n*7,64+n*5,10,9,edge);line([(91+n*7,63+n*5),(97+n*7,67+n*5),(103+n*7,63+n*5)],gold,2)
        b(0,84,192,36,night)
        for y in range(85,120,8):b(0,y,192,7,wood);b(0,y,192,1,'95434e')
        if key in ('Mask','In','Out'):
            cup(64,104);cup(145 if key=='Out' else 108,83 if key=='Out' else 104)
        elif key.startswith(('End','Ink','Slip')):
            poly([(58,64),(130,64),(145,110),(44,110)],amber)
            poly([(60,65),(128,65),(142,108),(47,108)],silk)
            for y in range(72,94,5):b(65,y,r.randrange(24,59),1,'bb8056')
            if key=='End3':line([(75,100),(86,95),(89,102),(101,92),(108,98),(118,98)],night,2)
            if key=='End1':oval(119,95,8,8,plum);oval(119,94,6,6,'d34241')
            oval(143,83,10,8,night);b(137,73,13,4,jade)
            poly([(146,67),(149,49),(163,32),(161,51)],silk)
            line([(143,76),(157,44)],amber,2)
            if key=='Ink':
                for x,y in [(41,86),(33,97),(44,106),(53,97)]:oval(x,y,7,7,'a58bee')
                oval(43,97,5,5,silk)
    moon_quay.accents(key)
    for t,c in enumerate([edge,amber,edge]):k.d.rectangle((t,t,191-t,119-t),outline='#'+c)
    x=i%4*192;y=i//4*120
    atlas.paste(k.im,(x,y));rows.append(f'last{key} {x} {y} 192 120 96 120')
out=Path(k.OUT)
atlas.save(out/'Finale.png')
(out/'Finale.txt').write_text(chr(10).join(rows)+chr(10),newline=chr(10))
