"""Build original sprites for the two linked markets. Read only the game's slot sizes and pivots."""
from pathlib import Path
from PIL import Image, ImageDraw

root=Path(__file__).resolve().parents[3]/'Assets/Resources/PixelArt'
atlas=Image.new('RGBA',(512,512))
slots=[]
ink='#352036'
wine='#732d40'
red='#bd413d'
coral='#f78754'
gold='#edaf42'
ivory='#fff0b4'
tea='#95503c'
oak='#ce7945'
deep='#123949'
jade='#1a6863'
mint='#62b784'
lime='#c7dc79'
blue='#3d79ac'
ice='#9ee0db'
plum='#a04765'
pink='#ff98a0'


def rect(x,y,w,h,c):
    d.rectangle((x,y,x+w-1,y+h-1),c)


def dot(x,y,r,c):
    d.ellipse((x-r,y-r,x+r,y+r),c)


def stroke(c,*xy):
    d.line(xy,fill=c)


def gem(x,y,c=ivory):
    rect(x-1,y,3,1,c)
    rect(x,y-1,1,3,c)


def panel(x,y,w,h,c):
    rect(x,y,w,h,ink)
    rect(x+1,y+1,w-2,h-2,c)
    rect(x+1,y+1,w-2,1,gold)
    rect(x+2,y+1,2,1,ivory)
    rect(x+1,y+h-2,w-2,1,wine)


def leaf(x,y,s,dry=False):
    colors=(wine,tea,oak,gold) if dry else (deep,jade,mint,lime)
    for n in range(7):
        yy=y-n//2
        w=min(n,6-n,2)
        rect(x+s*n,yy-w,1,w*2+1,colors[0])
        if w:
            rect(x+s*n,yy-w,1,w+1,colors[1])
            rect(x+s*n,yy-w,1,1,colors[2])
    stroke(colors[3],x+s,y-1,x+4*s,y-2)


def fruit(i,x,y,r):
    if i==2:
        for dx,dy in ((-1,0),(1,0),(0,-1),(-1,-1),(1,-1)):
            for n in range(r):
                a,b=x+dx*n,y+dy*n+n//3
                dot(a,b,min(2,r-n),wine)
                dot(a,b,min(1,r-n),coral if n<r//2 else gold)
            rect(a,b,1,1,ivory)
        gem(x,y,ivory)
        return
    colors=(wine,red,coral,gold) if i==0 else (ink,'#524585',blue,ice)
    dot(x,y,r,ink)
    for k in range(3):
        dot(x,y-k//2,r-k-1,colors[k])
    if i==0 and r>4:
        for s in (-1,1):
            stroke(red,x+2*s,y-r+1,x+4*s,y,x+2*s,y+r-1)
        gem(x,y,gold)
    gem(x-1,y-2,colors[-1])
    rect(x-1,y-r,3,2,jade)
    rect(x,y-r,1,1,lime)


def plant(key):
    _,name,phase=key.split('_')
    i=crops.index(name)
    dry=phase=='dry'
    stage=2 if dry else int(phase[0])
    disease={'a':1,'b':2}.get(phase[-1],0)
    for n in range(stage+1):
        x,y=15+(i-1)*n,30-5*n
        rect(x-1,y-5,2,7,tea if dry else deep)
        for s in (-1,1):
            leaf(x,y+s*(i+1),s,dry)
            if n:
                leaf(x+s*5,y+1,s,dry)
    if dry:
        for n in range(i+1):
            rect(6+4*n,32,3,1,oak)
    else:
        dot(15+(i-1)*stage,25-5*stage,2,(gold,ice,pink)[i])
    if stage>=2 and not dry:
        for x,y in [(15,11),(7,20),(22,22)]:
            if stage==2:
                dot(x,y+3,2,(gold,ice,pink)[i])
            else:
                fruit(i,x,y,5 if i==0 else 4)
    if disease:
        for x,y in [(10,28),(14,26),(19,28),(22,29),(16,23)][:2 if disease==1 else 5]:
            dot(x,y,2,plum)
            dot(x,y-1,1,pink)
            rect(x-1,y-1,1,1,ivory)


def food(name):
    if name.endswith('Seed'):
        panel(4,3,16,19,oak)
        rect(6,6,12,12,ivory)
        rect(6,19,12,1,wine)
        fruit(crops.index(name[:-4]),12,12,4)
    elif name in crops:
        i=crops.index(name)
        leaf(12,18,-1)
        leaf(12,18,1)
        if i==1:
            for x,y in [(12,7),(7,14),(16,14)]:
                fruit(i,x,y,5)
        else:
            fruit(i,12,13,8)
            leaf(12,6,1)
    elif name in ('SunSpice','SmokedPepper','MoonSugar'):
        c=(gold,red,ice)[('SunSpice','SmokedPepper','MoonSugar').index(name)]
        dot(12,14,8,ink)
        dot(12,14,7,tea)
        dot(12,13,6,c)
        panel(7,3,11,5,red)
        rect(7,9,11,1,ivory)
        rect(5,13,15,4,wine)
        gem(12,15,ivory)
        rect(7,11,2,2,ivory)
    elif name=='AurethianTile':
        panel(3,3,18,18,jade)
        rect(6,7,12,10,deep)
        for k in range(3):
            rect(6+k*4,10-k%2*4,3,6+k%2*4,gold)
        rect(5,17,14,1,ice)
    elif name=='TideLure':
        stroke(ink,13,2,13,19,9,22,6,20,6,17)
        dot(13,10,6,deep)
        dot(13,9,5,blue)
        gem(11,8,ivory)
        rect(8,12,11,2,gold)
        rect(12,3,3,2,red)
    else:
        if name=='MoonmilkTea':
            dot(18,14,4,deep)
            dot(18,14,2,ivory)
        panel(7,18,10,4,blue)
        for j in range(9):
            rect(2+j//2,10+j,20-2*(j//2),1,deep)
            rect(3+j//2,10+j,18-2*(j//2),1,ivory if j<6 else ice)
        rect(5,15,14,1,blue)
        for j in (7,12,17):
            rect(j,13,1,4,blue)
        d.ellipse((1,7,22,13),deep)
        d.ellipse((3,8,20,12),mint if name=='MoonmilkTea' else tea)
        if name=='SunspiceFish':
            d.polygon([(4,5),(10,8),(17,6),(19,9),(14,11),(9,10),(4,12)],red)
            rect(9,7,8,2,gold)
            rect(16,8,1,1,ink)
        else:
            for j in (6,10,15):
                rect(j,9+(j%3),3,2,lime if j==6 else ivory)
            stroke(ice,12,6,10,4,12,2)


def lantern(x,y):
    rect(x-2,y-7,5,14,ink)
    dot(x,y,5,wine)
    dot(x,y,4,red)
    rect(x-2,y-3,5,7,coral)
    rect(x-1,y-3,2,7,ivory)
    for t in (-5,5):
        rect(x-2,y+t,5,1,gold)
    rect(x,y+6,1,3,red)


def roof(x,y,r):
    for j in range(7):
        w=r-6+j
        rect(x-w,y+j,2*w+1,1,deep)
        for n in range(-w+1,w,3):
            rect(x+n,y+j,1,1,jade if j%2 else mint)
    rect(x-r,y+7,r*2+1,1,ink)
    rect(x-r,y+6,r*2+1,1,gold)
    rect(x-r+5,y,2*r-9,1,gold)
    for sign in (-1,1):
        stroke(gold,x+r*sign,y+5,x+sign*(r+2),y+3)


def furniture(key,w,h):
    x=w//2
    if key=='RUG_21':
        panel(1,8,38,25,blue)
        for j in range(4):
            for n in range(4):
                a=6+8*n
                y=13+5*j
                stroke(ice,a-2,y,a,y-2,a+3,y-2,a+4,y,a+2,y)
        return
    if key=='FEST_10':
        rect(3,1,2,32,ink)
        rect(4,2,1,30,gold)
        for i,c in enumerate([red,blue,gold]):
            y=i*9+3
            rect(6,y,28,7,c)
            for n in range(6):
                stroke(ivory,13+3*n,y+3,14+3*n,y+4,15+3*n,y+3)
            dot(10,y+2,2,ivory)
            rect(10,y+2,1,1,ink)
            stroke(c,33,y+3,38,y,38,y+6,33,y+3)
        return
    panel(2,h-5,w-4,5,tea)
    if key=='FEST_09':
        rect(19,4,3,28,wine)
        panel(6,4,28,4,red)
        for k in (10,20,30):
            lantern(k,16+(k==20)*4)
        for k in (6,32):
            dot(k,5,3,pink)
            gem(k,5)
    elif key in ('FAIR_02','FAIR_04'):
        panel(x-2,8,5,34,tea)
        panel(2,8,w-4,4,wine)
        lantern(x,21)
        roof(x,4,10)
        if key=='FAIR_04':
            for i in range(4):
                stroke(mint,5+i*4,13,3+i*4,22,6+i*4,28)
    elif key=='FAIR_01':
        for k in (6,14,23):
            rect(k,17,1,14,deep)
            leaf(k,26,1)
            leaf(k,24,-1)
            dot(k,16,4,pink)
            gem(k,16,gold)
        panel(3,29,w-6,12,jade)
        gem(x,35)
    elif key=='FAIR_03':
        for k in (4,w-5):
            panel(k-2,20,5,10,tea)
        dot(x,29,12,ink)
        dot(x,29,11,tea)
        dot(x,27,9,oak)
        panel(3,17,w-6,5,tea)
        rect(x-3,15,7,3,ink)
        rect(x-6,25,3,7,coral)
        gem(x-5,26)
    elif key=='FAIR_05':
        for k,c in [(7,blue),(16,plum),(26,jade)]:
            panel(k-3,16,7,10,oak)
            panel(k-5,24,11,17,c)
            rect(k-3,26,7,5,ice)
            gem(k-2,32)
    elif key=='FAIR_06':
        for k,y in [(x,12),(x-10,23),(x+10,23)]:
            panel(k-6,y+6,13,12,red)
            rect(k-3,y+9,7,5,ivory)
            rect(k,y+9,1,6,wine)
            roof(k,y,8)
        rect(5,39,w-10,2,ice)
    elif key=='FAIR_07':
        panel(3,9,w-6,32,tea)
        for j in range(3):
            for a in (6,19):
                panel(a,13+8*j,11,8,jade)
                gem(a+5,17+8*j)
    elif key=='FAIR_08':
        panel(2,16,w-4,25,red)
        panel(4,18,w-8,10,ivory)
        dot(x,27,5,wine)
        gem(x,27,gold)
        stroke(ink,4,16,x,8,w-4,16)
    elif key=='FAIR_09':
        for k in (4,w-5):
            panel(k-1,9,4,32,wine)
        stroke(ink,3,10,x,18,w-4,10)
        for k in (10,x,32):
            lantern(k,19+4*(k==x))
    elif key=='FAIR_11':
        dot(x,24,17,ink)
        dot(x,24,16,gold)
        dot(x,24,15,red)
        dot(x,24,12,ink)
        dot(x,24,11,(0,0,0,0))
        for k in (6,31):
            leaf(k,38,1)
            dot(k,35,3,pink)
        roof(x,3,13)
    else:
        y=h-28
        panel(4,y+4,w-8,20,wine)
        panel(7,y+9,w-14,10,ivory)
        roof(x,y,w//2-4)
        for k in (10,w-11):
            if key=='FIG_01':
                dot(k,h-6,5,ink)
                dot(k,h-6,4,tea)
                gem(k,h-6,gold)
            else:
                lantern(k,y+14)


crops=['StarMelon','Frostberry','SaffronLily']
for source in ('Farlight','LanternFair'):
    for line in (root/(source+'.txt')).read_text(encoding='utf-8-sig').splitlines():
        if not line.strip(): continue
        key,*numbers=line.split()
        if not (source=='Farlight' or key.startswith('furn_FAIR_')) or key=='@':
            continue
        _,_,w,h,px,py=map(int,numbers)
        tile=Image.new('RGBA',(w,h))
        d=ImageDraw.Draw(tile)
        if key.startswith('crop_'):
            plant(key)
        elif key.startswith('i_'):
            food(key[2:])
        else:
            furniture(key[5:],w,h)
        n=len(slots)
        x,y=2+50*(n%10),2+50*(n//10)
        assert tile.getbbox() and y+h<=512
        atlas.paste(tile,(x,y))
        slots.append(f'{key} {x} {y} {w} {h} {px} {py}')
atlas.save(root/'QuayGoods.png')
(root/'QuayGoods.txt').write_text('\n'.join(slots)+'\n',encoding='utf8',newline='\n')
