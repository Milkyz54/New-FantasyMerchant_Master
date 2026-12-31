"""Original illustrated story plates for Plumhollow. Coordinates use the game pixel grid."""
from pathlib import Path
import math
import random
from PIL import Image, ImageDraw

root=Path(__file__).resolve().parents[3]/'Assets/Resources/PixelArt'
atlas=Image.new('RGB',(1024,1024))
slots=[]
ink='#231d36'
wine='#6f2e48'
red='#cb443b'
peach='#ff9567'
gold='#f4b957'
cream='#fff3c4'
blue='#2b5678'
jade='#236265'
aqua='#80cec5'
paper='#ffdf9a'


def box(x,y,w,h,c):
    pen.rectangle((x,y,x+w-1,y+h-1),fill=c)


def oval(x,y,w,h,c):
    pen.ellipse((x-w,y-h,x+w,y+h),fill=c)


def line(c,*pts):
    pen.line(pts,fill=c)


def pin(x,y,c=cream):
    box(x-1,y,3,1,c)
    box(x,y-1,1,3,c)


def lantern(x,y,lit):
    line(wine,x,0,x,y)
    for r,col in enumerate([ink,wine,red if lit else blue,peach if lit else jade]):
        oval(x,y,10-r,13-r,col)
    for k in (-6,-3,0,3,6):
        oval(x+k,y,1,10-abs(k)//2,gold if lit else '#468ea2')
    oval(x,y,2,8,cream if lit else aqua)
    for k in (-12,11):
        box(x-6,y+k,13,3,ink)
        box(x-5,y+k,10,1,gold)
    box(x-1,y+14,3,6,wine)
    box(x,y+14,1,5,red)
    pin(x,y+20,gold)


def roof(x,y,r):
    for j in range(8):
        half=r-9+j
        box(x-half,y+j,2*half,1,ink)
        for k in range(-half,half-1,3):
            box(x+k,y+j,2,1,blue if j%3 else '#458099')
    box(x-r+5,y+7,2*r-10,2,wine)
    box(x-r+5,y+7,2*r-10,1,gold)
    for sign in (-1,1):
        line(gold,x+sign*(r-6),y+7,x+sign*r,y+4,x+sign*(r+1),y+2)
    box(x-r+9,y,2*r-18,1,gold)
    pin(x,y-1)


def shore(seed):
    rng=random.Random(seed)
    for i,c in enumerate(['#242448','#332c5c','#4e426d','#74587a','#ae6d78','#ed9476']):
        box(0,i*10,256,10,c)
    for _ in range(62):
        box(rng.randrange(256),rng.randrange(33),1,1,paper)
    moon=54+seed*43%155
    oval(moon,23,13,13,paper)
    oval(moon,22,12,12,cream)
    for i,c in enumerate(('#544469','#343454',deep)):
        x=-12
        while x<276:
            r=rng.randrange(17,44)
            y=rng.randrange(14,34)+8*i
            pen.polygon([(x-r,64),(x-6,y+6),(x,y),(x+6,y+3),(x+r,64)],fill=c)
            x+=r
    box(0,62,256,108,deep)
    for j in range(9):
        x=j*32
        y=rng.randrange(33,46)
        box(x-13,y,27,62-y,ink)
        for k in range(-11,12,5):
            box(x+k,y+9,3,8,peach if rng.random()>.4 else blue)
            box(x+k,y+10,1,5,cream)
        roof(x,y,17)
        if j in (1,6):
            box(x-8,y-11,17,11,wine)
            for k in (-5,0,5):
                box(x+k,y-8,2,7,gold)
            roof(x,y-14,13)
    for _ in range(320):
        x,y=rng.randrange(256),rng.randrange(63,105)
        c=rng.choice([jade,blue,'#397489',deep])
        if abs(x-moon)<rng.randrange(3,21) or (y<75 and x%32<5):
            c=rng.choice([peach,gold,paper])
        box(x,y,rng.randrange(1,10),1,c)
    for side in (0,255):
        sign=1 if side==0 else -1
        for j in range(6):
            line(ink,side,33+j,side+16*sign,17+j,side+45*sign,j)
        for _ in range(35):
            a=rng.randrange(47)
            x,y=side+sign*a,24-a//2+rng.randrange(-15,10)
            oval(x,y,5,4,wine)
            oval(x,y-2,4,3,'#b94d72')
            pin(x-1,y-3,'#ffa7ab')
    for _ in range(10):
        x,y=rng.randrange(256),rng.randrange(80,105)
        oval(x,y,6,2,ink)
        oval(x,y-1,5,1,jade)
        if rng.random()>.45:
            pin(x,y-3,'#ff99a9')


def cup(x,y,s):
    oval(x,y+12*s,28*s,5*s,ink)
    oval(x,y+11*s,27*s,4*s,aqua)
    oval(x,y+11*s,22*s,3*s,blue)
    box(x-8*s,y+8*s,16*s,4*s,cream)
    for dy in range(16*s):
        r=int(20*s*math.sqrt(1-(dy/(17*s))**2))
        box(x-r,y-5*s+dy,2*r,1,ink)
        box(x-r+2,y-5*s+dy,2*r-4,1,aqua)
        box(x-r+3,y-5*s+dy,int(1.6*r),1,cream)
    for i in range(-2,3):
        pin(x+6*s*i,y+(5-abs(i))*s,blue)
    oval(x,y-6*s,21*s,7*s,ink)
    oval(x,y-6*s,20*s,6*s,gold)
    oval(x,y-6*s,19*s,5*s,tea)
    oval(x-4*s,y-7*s,12*s,2*s,'#cf7541')
    for i in (-7,4):
        for k in range(19):
            box(x+i*s+int(2*math.sin(k*.4+i)),y-(14+k)*s,s,1,cream)


def letter(x,y):
    box(x-47,y-22,94,46,ink)
    box(x-45,y-21,90,42,paper)
    box(x-43,y-19,86,37,cream)
    for j in range(4):
        box(x-34,y-12+6*j,42+j*4,1,tea)
    oval(x+28,y+6,10,10,wine)
    oval(x+28,y+5,9,9,red)
    pin(x+28,y+5,gold)
    box(x+24,y+1,8,1,gold)


deep='#163350'
tea='#8d453a'
for n in range(12):
    tile=Image.new('RGB',(256,104))
    pen=ImageDraw.Draw(tile)
    shore(n)
    if n in (0,1,2):
        for j in range(7):
            if n==0 and j==3:
                continue
            lantern(14+38*j,20+int(15*math.sin(j*.52)),j==3 or n==2)
        if n==2:
            oval(128,85,28,6,ink)
            line(aqua,110,85,128,80,146,85)
    elif n==3:
        for j in range(3):
            pen.arc((80-j*12,78-j*4,176+j*12,94+j*3),0,359,fill=aqua)
    elif n==4:
        for j in range(38):
            box(128-j*2,66+j,4*j+1,1,tea if j%6==0 else '#d29678')
        lantern(99,39,True)
    elif n==5:
        letter(128,58)
    elif 6<=n<=8:
        for j in range(3):
            line(ink,14,104+j,84,47+j,153,25+j)
        for k in range(4):
            box(35+14*k,86-10*k,4,5,gold)
        line(paper,153,25,154,62 if n==8 else 84)
        if n==7:
            line(gold,154,84,152,90,147,90,145,85)
        elif n==6:
            oval(154,83,4,4,red)
            box(151,81,7,2,cream)
        else:
            line(cream,154,62,157,59,159,62)
    elif n==10:
        letter(128,49)
        for j in range(85):
            box(j*71%256,j*11%104,2,2,cream)
    else:
        for x in ([128] if n==9 else [99,157]):
            cup(x,81,1)
    for j,col in enumerate((ink,gold,ink)):
        pen.rectangle((j,j,255-j,103-j),outline=col)
    x,y=n%4*256,n//4*104
    atlas.paste(tile,(x,y))
    slots.append(f'heartScene{n} {x} {y} 256 104 128 104')

for i in range(12):
    tile=Image.new('RGB',(256,160))
    pen=ImageDraw.Draw(tile)
    shore(3 if i<3 else i+3)
    box(0,104,256,56,ink)
    for j in range(6):
        box(0,105+j*10,256,8,'#653244')
        box(0,105+j*10,256,1,'#99504a')
    for x in (6,232):
        box(x,0,18,109,ink)
        box(x+2,0,12,108,wine)
        box(x+4,0,2,109,red)
        for y in (7,11,95,98):
            box(x,y,18,2,gold)
    if i<3:
        lantern(44,34,True)
        lantern(211,34,True)
        cup(128,114,3)
        oval(128,96,54,13,deep)
        oval(128,97,47,11,blue)
        for n in range(8):
            x,y=96+n*10,90+(n*7+i*2)%14
            box(x,y,6,1,aqua)
        if i>0:
            oval(128,96,14,8,ink)
            line(aqua,121,98,128,102,135,98)
        if i==1:
            oval(129,94,4,2,gold)
        key=['thirdTea','teaEcho1','teaEcho2'][i]
    elif i<6:
        box(24,0,208,104,wine)
        for x in (30,178):
            for y in (0,32,64):
                box(x,y,48,31,ink)
                for n in range(6):
                    c=[tea,blue,jade,wine,'#744359',red][n]
                    h=14+(n*17+y)%14
                    box(x+2+7*n,y+28-h,6,h,c)
                    box(x+2+7*n,y+32-h,6,1,gold)
        for r,c in enumerate([ink,tea,gold,wine,gold,ink,blue,deep]):
            oval(128,73,68-r,75-r,c)
        for a in range(0,360,12):
            t=a*math.pi/180
            pin(128+int(65*math.sin(t)),73+int(72*math.cos(t)),cream)
        dx=(0,3,-2)[i-3]
        oval(128+dx,53,19,24,ink)
        oval(128+dx,102,34,32,ink)
        line(aqua,110+dx,73,128+dx,92,146+dx,73)
        for x in (80,90,143):
            line(blue,x,92,x+43,35)
            line('#437793',x+1,92,x+44,35)
        box(70,115,116,16,ink)
        box(88,111,80,7,paper)
        line(cream,145,114,171+dx,78,173+dx,95,145,114)
        line(gold,143,118,168+dx,87)
        for x in (43,212):
            box(x-4,81,9,28,cream)
            box(x+2,81,3,28,gold)
            oval(x,110,13,3,tea)
            oval(x+dx,73,5,10,peach)
            oval(x,76,3,6,cream)
        key=['sealMirror','sealEcho1','sealEcho2'][i-3]
    elif i==6:
        letter(128,107)
        lantern(48,47,True)
        lantern(209,47,False)
        key='postDue'
    elif i==7:
        for radius,c in enumerate((ink,gold,wine,paper,cream)):
            oval(128,82,48-radius,48-radius,c)
        for a in range(12):
            t=a*math.pi/6
            pin(128+int(math.sin(t)*39),82+int(math.cos(t)*39),wine)
        line(ink,105,84,128,82,125,48)
        line(ink,105,85,129,83,126,48)
        oval(128,82,3,3,red)
        key='postMinute'
    elif i==8:
        for x in (56,198):
            lantern(x,39,False)
        box(96,80,64,50,tea)
        box(98,82,60,46,wine)
        box(93,80,70,6,gold)
        box(93,112,70,3,gold)
        box(122,97,12,15,ink)
        pin(128,102,gold)
        key='postTrader'
    elif i==9:
        lantern(41,37,True)
        lantern(214,37,True)
        box(66,112,124,18,ink)
        box(100,52,56,62,deep)
        box(103,55,50,56,jade)
        pen.text((118,63),"CO",fill=cream)
        line(gold,109,86,121,74,130,86,143,71)
        line(cream,109,87,121,75,130,87,143,72)
        box(132,76,4,13,jade)
        box(100,100,56,3,gold)
        key='postCuff'
    else:
        letter(128,100)
        if i==10:
            oval(139,95,10,8,ink)
            oval(126,92,4,5,ink)
            key='postInk'
        else:
            line(wine,104,93,139,93,139,106,104,106,104,93)
            pen.text((106,94),'TUE',fill=wine)
            key='postStamp'
    for j,col in enumerate((ink,gold,ink)):
        pen.rectangle((j,j,255-j,159-j),outline=col)
    x,y=i%4*256,312+i//4*160
    atlas.paste(tile,(x,y))
    slots.append(f'{key} {x} {y} 256 160 128 160')
atlas.save(root/'QuayTales.png')
(root/'QuayTales.txt').write_text('\n'.join(slots)+'\n',encoding='utf8',newline='\n')
