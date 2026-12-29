"""Procedural detail pass for the Jade Quays. Coordinates in source pixels."""
import math, random
from types import SimpleNamespace
from PIL import Image, ImageDraw
import kit as k
from grounds import Ground, GRASS
R=random.randint
b=k.b

def garden(w,h,allowed):
    field=SimpleNamespace(W=w,H=h)
    ok=lambda i: allowed(i%w,i//w)
    Ground.tufts(field,k.im,w*h//115,ok,GRASS)
    # Plum blossoms belong on silk and lanterns, not the market lawn.

def verge(x,y,vertical=False):
    for _ in range(4):
        u,v=R(-5,5),R(-6,6)
        if vertical:u,v=v,u
        b(x+u,y+v,R(2,6),2,random.choice(['695438','ada16d','566631','8d8544']))
        if R(0,2)==1:k.l([(x+u,y+v),(x+u-2,y+v-4)],'a3bf58',1)

def ledge(x,y,stamp):
    # Offset pillars of limestone, fissures, sun-facing planes and moss caps.
    w=R(19,33)
    for v in range(-25,y+1,37):
        z=min(v+35,y)
        a=x+R(-7,8)
        for j,c in enumerate(['302438','54404a','765957','957261','b79172']):
            u=a-w+j*2
            r=a+w-j*7
            t=z-j*3
            k.d.polygon([(u,t-42),(r,t-50),(r+5,t-17),(r-4,t-4),(u+11,t),(u,t-8)],'#'+c)
        for _ in range(14):
            u=a+R(-w+7,4)
            t=z-R(16,39)
            k.l([(u,t),(u+2,t+R(3,12))],random.choice(['c99e7a','846151','70524c']),R(1,3))
        for j,c in enumerate(['483337','826150','c49c73','e7bf86','3c6438','7b9c44']):
            k.l([(a-w,z-37-j),(a-w//2,z-33-j),(a+4,z-35-j),(a+w-4,z-43-j)],c,2)
        for _ in range(6):
            u=a+R(-w,w-5)
            b(u,z-39,R(1,3),R(2,13),'486431')
    for _ in range(4):
        stamp(random.choice(['rock2','bush0','flowers1']),x+R(-20,20),y+R(8,22))
    if R(0,3)==0:stamp('tree1',x,y+18,53)

def crest(x,y,w,h,color):
    # Two gold ribs sweeping into turned finials. A small hip-and-gable dormer.
    for s in (-1,1):
        pts=[(x+s*(w//2-h//2-8),y-1),(x+s*(w//2-14),y+h-19),
             (x+s*(w//2),y+h-25),(x+s*(w//2+3),y+h-31)]
        for j,c,t in [(2,'331826',5),(0,'ad531c',4),(-1,'ffca54',2),(-2,'fff1a1',1)]:
            k.l([(u,v+j) for u,v in pts],c,t)
        for q in range(6):
            u=x+s*(w//2-h//2-9+q)
            b(u,y-2-q,2,4,'c37425');b(u,y-2-q,2,1,'ffe482')
    for j in range(24):
        r=int(3+j*.48+j*j*.023)
        b(x-r,y-7+j,2*r+1,1,'872315')
        for s in (-1,1):
            b(x+s*r-2,y-7+j,5,2,'411c22')
            b(x+s*r-1,y-8+j,3,2,'eba937')
            if j%5==0:b(x+s*(r-5),y-7+j,2,3,'ffda63')
    for j in range(8):
        b(x-j,y+j,1+2*j,1,'ffd575')
        if j>2:b(x-j+2,y+j,2*j-3,1,color)
    for i,c in enumerate(['572121','d67d20','ffdc60']):
        k.d.ellipse((x-4+i,y-14+i,x+4-i,y-6-i),'#'+c)
    b(x,y-18,1,7,'ffdb73')

def marble(x,y,w):
    for side in (-1,1):
        for j,c in enumerate(['5b4144','87655a','c2a088','fce1ae']):
            b(x-w if side<0 else x+26,y-j*2,w-26,2,c)
        for u in range(28,w,12):
            a=x+side*u
            b(a-3,y-18,7,14,'634749')
            b(a-2,y-18,4,13,'d7b998')
            b(a-2,y-18,1,12,'fff2bf')
            b(a-3,y-19,6,3,'f6d599')
        b(x-w if side<0 else x+26,y-15,w-26,3,'a17660')
        b(x-w if side<0 else x+26,y-16,w-26,2,'ffe5b4')

def salon(i,col,stamp,lamp,glow):
    for s in (-1,1):
        x=240+s*193
        for a in range(76):
            h=10+int(34*(1-a/76)**2)
            b(240+s*(237-a),0,1,h,['4a1525',col,'d45330',col,'732030'][a//3%5])
            b(240+s*(237-a),h,1,2,'ffcb52')
        stamp('furn_DTABLE_0'+str(i+1),x,209,66)
        stamp('furn_'+['FEST_03','KITCHEN_02','PLANT_03','VASE_02','FEST_02','STAT_02','PLANT_02'][i],x,191,34)
        lamp(240+s*112,34)
        glow(x,180,62)
        for j in range(12):
            u=240+s*48
            y=128+j*9
            k.d.polygon([(u-4,y),(u,y-4),(u+4,y),(u,y+4)],'#fbd478')
            b(u-1,y-1,3,3,col)
        for j in (1,3):
            stamp('furn_DCHAIR_0'+str(i+1),240+s*(181 if j%2 else 123),158+j//2*73,25)
    for r,c in [(31,'efbd5f'),(29,col),(24,'ce8541'),(23,col)]:
        k.d.ellipse((240-r,178-r,240+r,178+r),'#'+c)
    for j in range(8):
        x=240+round(13*math.cos(j*.7854))
        y=178+round(13*math.sin(j*.7854))
        k.d.ellipse((x-5,y-5,x+5,y+5),outline='#ffdb76')

def residence(i,tile,stamp,lamp,post,window,glow):
    k.begin(480,270)
    tile('t_darkwood',0,0,480,270)
    tile('t_wood',15,78,450,173)
    for x in (14,119,350,456):post(x,0,91)
    for x in (68,177,240,303,412):window(x,41)
    for x in (30,135,343,449):lamp(x,33)
    col=['1f6864','9b3541','404577'][i]
    for j,c in enumerate(['51212a','e3ac52',col,'ffd078',col]):
        k.d.rounded_rectangle((126+j*2,106+j*2,354-j*2,244-j*2),radius=23,fill='#'+c)
    for x in (60,425):
        stamp('furn_PLANT_02',x,102,43)
        stamp('furn_SHELF_04',x,163,60)
        stamp('furn_VASE_02',x,217,35)
        glow(x,118,72)
    for s in (-1,1):
        for j in range(9):
            u=240+93*s
            v=129+12*j
            k.d.polygon([(u-4,v),(u,v-5),(u+4,v),(u,v+5)],'#fcd784')
            b(u-1,v-1,3,3,col)
    for u in (118,360):
        for v in (18,29,40,51,62):
            b(u-6,v,12,4,'9e5225');b(u-5,v,10,2,'ffdb74')
        stamp('furn_FEST_10',u,87,39)
    for u in (180,300):lamp(u,28)
    stamp('furn_BED_0'+str(i+1),98,196,49)
    stamp('furn_'+['OVEN_03','STAT_02','PLANT_02'][i],377,175,45)
    stamp('furn_SOFA_0'+str(i+1),236,106,93)
    stamp('furn_DTABLE_0'+str(i+1),240,144,71)
    stamp('i_MoonmilkTea',232,126,20)
    lamp(182,93);lamp(298,93)
    k.board(240,245,'EXIT')
    return k.im
