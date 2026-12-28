"""Farlight market goods. Draw separate atlas with the same light direction as kit.py."""
from pathlib import Path
from PIL import Image,ImageDraw
import kit, random, math
out=Path(kit.OUT)
atlas=Image.new('RGBA',(512,512))
rows=[]
def put(name,im,base=None):
    x=len(rows)%8*64+1; y=len(rows)//8*64+1
    assert y+im.height<512
    atlas.paste(im,(x,y))
    rows.append(f'{name} {x} {y} {im.width} {im.height} {im.width//2} {base or im.height-2}')
def make(w,h):
    global im,d
    im=Image.new('RGBA',(w,h));d=ImageDraw.Draw(im)
def box(x,y,w,h,c):
    d.rectangle((x,y,x+w-1,y+h-1),'#'+c)
def ball(x,y,r,c):
    d.ellipse((x-r,y-r,x+r,y+r),'#'+c)
def line(points,c,width=1):
    d.line(points,'#'+c,width)
ink='382435'; brown='7c4329';gold='e3a449';cream='fff0b4'
def fruit(i,x,y,r):
    tint=['e99b28','4e92de','d13c35'][i]
    if i==2:
        for dx,dy in ((0,-1),(1,0),(-1,0),(0,1)):
            ball(x+dx*r,y+dy*r,r,ink);ball(x+dx*r,y+dy*r,r-1,tint)
        ball(x,y,1,gold);box(x,y,1,1,cream)
    else:
        ball(x,y,r,ink);ball(x,y,r-1,tint);ball(x-1,y-1,max(1,r-2),['ffda52','98d2f9'][i])
        if i==0:line([(x,y-r),(x+1,y),(x,y+r-1)],'bc7432')
        box(x-1,y-2,1,1,cream)
        box(x,y-r,3,1,'5f9633')
for i,crop in enumerate(('StarMelon','Frostberry','SaffronLily')):
    for stage in range(4):
        for tag in ('','a','b'):
            make(30,36)
            for x in (7,15,22):
                stem=6+stage*5+i
                box(x+3,29-i*2,2,2,['d4d44f','5ba4db','cf5d39'][i])
                line([(x,31),(x-2,31-stem//2),(x+i-1,31-stem)],'385227',2)
                for j in range(2+stage):
                    y=29-j*4
                    s=(-1)**(j+x)
                    line([(x-1,y),(x+4*s,y-3)],'25412a',4)
                    line([(x-1,y-1),(x+4*s,y-4)],'689f32',2)
                    box(x+4*s,y-4,2,1,'badc59')
                if stage>1:fruit(i,x,31-stem,2 if stage==2 else 4-i)
                if tag:
                    for k in range(1 if tag=='a' else 3):
                        ball(x-1,29-4*k,2,'723a56');box(x-2,28-4*k,2,1,'ffc888')
            put(f'crop_{crop}_{stage}{tag}',im,32)
    make(30,36)
    for k in range(4):
        x=5+k*6
        line([(x,31),(x+i,21),(x+4,27)],'76462e',2);box(x,22,3,2,'cf933d')
    put('crop_'+crop+'_dry',im,32)
    make(24,24);fruit(i,12,12,9-i*2);put('i_'+crop,im)
    make(24,24);box(4,3,16,19,ink);box(5,4,14,16,gold);box(6,5,11,14,cream);box(4,5,16,2,brown)
    fruit(i,12,13,4-i);put('i_'+crop+'Seed',im)
for i,item in enumerate(('SunSpice','SmokedPepper','MoonSugar','SunspiceFish','HollowStew','MoonmilkTea','AurethianTile','TideLure')):
    make(24,24)
    tint=('f4ba2d','b32919','fbf6db','f1894c','b34c27','7fd9b2','70b2b5','459fc3')[i]
    if i<3:
        ball(12,14,9,ink);ball(12,14,8,brown);ball(11,13,7,tint)
        box(8,2,9,4,ink);box(9,2,7,3,gold);box(7,6,11,2,ink);box(7,6,10,1,cream)
        box(7,10,2,5,cream);box(10,13,6,4,brown);box(11,14,4,2,cream)
    elif i==7:
        line([(14,11),(14,19),(11,21),(7,20),(6,16),(8,17)],ink,2)
        ball(13,8,6,ink);ball(13,8,5,tint);box(10,5,3,2,cream);box(10,10,8,2,gold)
    elif i==6:
        box(3,2,18,21,ink);box(4,3,16,18,gold);box(6,5,12,14,tint)
        line([(7,15),(7,10),(12,6),(16,10),(16,15)],ink,2);box(10,12,4,4,cream)
    else:
        d.ellipse((1,4,22,21),'#'+ink);d.ellipse((2,5,21,18),'#efca88');d.ellipse((3,5,20,14),'#'+tint)
        box(6,8,5,2,cream);box(12,10,4,2,'68a747');box(8,2,1,4,cream);box(13,1,1,3,cream)
    put('i_'+item,im)
for i,name in enumerate(('FEST_09','RUG_21','FEST_10','FIG_01')):
    make(40,36)
    if i==0:
        box(19,1,2,35,brown);ball(20,16,14,ink);ball(20,16,13,'ab2430');ball(19,15,10,'e64f36')
        for x in (13,18,23):box(x,6,2,20,gold)
        box(12,3,16,3,brown);box(12,27,16,3,brown);ball(18,15,4,cream)
    elif i==1:
        for k,c in enumerate((ink,gold,'294c64','527886')):box(1+k,6+k,38-k*2,25-k*2,c)
        for x in range(7,34,9):
            for y in (12,21):line([(x-2,y+2),(x,y),(x+3,y),(x+4,y+2),(x+1,y+2)],cream)
    elif i==2:
        box(1,2,38,3,brown);box(5,5,30,27,ink);box(6,5,28,26,'294e60')
        for x,y in ((13,13),(23,22)):
            ball(x,y,5,'de5231');box(x-3,y-3,3,2,cream);box(x-2,y+3,4,3,gold)
    else:
        for x in (17,33):ball(x,29,5,ink);ball(x,29,3,gold);ball(x,29,1,brown)
        box(12,12,26,15,brown);box(11,8,28,6,'ba3837');box(12,14,25,2,gold);box(14,21,21,3,gold)
        ball(7,21,6,ink);box(3,19,2,2,cream);box(8,19,2,2,cream);box(2,14,3,4,ink);box(9,14,3,4,ink)
    put('furn_'+name,im)
atlas.save(out/'Farlight.png')
(out/'Farlight.txt').write_text(chr(10).join(rows)+chr(10),encoding='utf8',newline=chr(10))
