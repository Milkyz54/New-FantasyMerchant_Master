"""The 160 x 71 trading district, with a central plaza and four river crossings."""
from plum import *
random.seed(1496)
W,H=3840,1704
k.begin(W,H)
# Use the same noise, blade ramp and small flowers as the hero's yard.
from grounds import Ground, MEADOW
def meadow():
    # Work in strips to limit the noise fields held by the compiler.
    for top in range(0,H,288):
        g=Ground('plum',W//24,12,1496+top)
        patch=Image.new('RGB',(W,g.H))
        px=patch.load()
        for y in range(g.H):
            for x in range(W):px[x,y]=g.grass(x,y,y*W+x,MEADOW)
        g.lawn(patch,bytearray([1])*(W*g.H),MEADOW,dense=.69)
        g.daisies(patch,3200,lambda i:True)
        g.blossoms(patch,118,lambda i:True)
        k.im.paste(patch,(0,top))
meadow()
random.seed(1496)
streets=(350,786,1026,1370)
lanes=(240,720,1176,1416,1896,2352,2700,3160,3620)
def landscape(x,y):
    return not (804<x<1788 and 546<y<1140 or min(abs(y-j) for j in streets)<54 or
                min(abs(x-j) for j in lanes)<53 or 432<x<688 or 1510<x<2250 and 445<y<733)

for _ in range(3750):
    x,y=R(0,W),R(0,H)
    if landscape(x,y):stamp(random.choice(['tallgrass','bush0','tallgrass','rock1','bush1','tallgrass']),x,y)
for x in lanes:tile('t_street',x-36,348,72,1023)
for y in streets:tile('t_street',118,y-40,3596,80)
def cliff(x,y):
    jade.ledge(x,y,stamp)
for x in lanes:
    for y in range(349,1370,4):
        if min(abs(v-y) for v in streets)>43:
            for a in (x-36,x+36):jade.verge(a,y,True)
for y in streets:
    for x in range(118,3714,4):
        if min(abs(v-x) for v in lanes)>36:
            for a in (y-40,y+40):jade.verge(x,a)
for x in range(0,W+30,34):
    y=int(179+47*math.sin(x*.014)+21*math.sin(x*.042))
    cliff(x,258+int(20*math.sin(x*.028)) if x<300 else y)
    stamp(random.choice(['grand0','willow']),x,72,72)
# Narrow cascades over mossy steps under the western ridge.
for x,y,w in [(116,151,21),(138,193,13),(163,135,30),(204,174,17)]:
    for j in range(w):
        u=x+j
        bottom=260+int(8*math.sin(u*.08))
        c=random.choice(['408891','66c6be','84d9ce','d0ffea'])
        b(u,y,1,bottom-y,c)
        for _ in range(6):b(u,R(y,bottom),1,R(2,9),'cafcf3')
        k.d.ellipse((u-5,bottom-3,u+6,bottom+4),'#b1eae3')
    stamp('rock2',x+7,275)
    stamp('bush0',x+21,277)
def water(x,y,w):
    for m,col in [(13,'607f49'),(11,'67504a'),(8,'b39671'),(5,'f5d79d'),(2,'95e3c5'),(0,'55bcb6'),(-6,'3699a2'),(-14,'2e7e92')]:
        if w+m>0:b(x-w-m,y,(w+m)*2,1,col)
    for j in range(max(1,w//16)):
        b(x+R(-w,w),y,R(2,13),1,random.choice(['65c8be','3b8da0','86d7cb','26758a']))
for y in range(H):
    water(int(555+math.sin(y/117)*12+math.sin(y/36)*4),y,96+int(5*math.sin(y/51)))
for y in range(460,720):
    water(1970+int(11*math.cos(y/32)),y,round(174*math.sqrt(1-((y-590)/130)**2)))
for _ in range(70):
    x,y=R(1860,2040),R(526,665)
    k.d.ellipse((x-6,y-2,x+6,y+3),'#347148')
    b(x-4,y-2,8,2,'a3ce5c')
    if R(0,3)==1:b(x-2,y-4,5,4,'f8919e');b(x-1,y-4,2,2,'fff7c2')
stamp('rowboat',1970,603)
for y in range(0,H,4):
    for sign in (-1,1):
        x=555+int(math.sin(y/117)*12+math.sin(y/36)*4)+sign*(105+int(5*math.sin(y/51)))
        jade.verge(x,y,True)
        if R(0,4)==0:stamp(random.choice(['rock1','bush0','tallgrass','bush0']),x,y,R(13,30))
for j in range(220):
    a=j*.02856
    y=590+int(140*math.sin(a))
    x=1970+int(184*math.cos(a)+11*math.cos(y/32))
    if y<735:stamp(random.choice(['rock1','tallgrass','bush0']),x,y,R(10,29))
for x in range(4,W,42):
    if abs(x-555)>124:stamp(random.choice(['grand0','willow']),x,1559+R(0,130),85)
for y in range(140,1500,48):
    for x in (43,3796):
        stamp(random.choice(['grand0','willow']),x,y,105)
for y in streets:
    for x in range(140,3690,97):
        if min(abs(x-u) for u in lanes)<100 or not landscape(x,y+68) or x<475 or 1970<x<2352:continue
        stamp('bench',x,y+68)
        stamp('bush1',x-31,y+70)
        lamp(x+34,y+48)
for x in lanes:
    for y in range(442,1360,80):
        if x!=2352 and landscape(x-69,y) and min(abs(y-j) for j in streets)>62:
            stamp('willow',x-96,y,78)
            stamp('bush0',x-59,y+7)
            stamp('lamp',x+51,y)
            glow(x+51,y-38,51)
for x,y in [(180,565),(800,620),(1207,1517),(1456,1503),(135,1230),(2296,546),(2247,880),(1880,1516)]:
    for j in range(6):stamp('willow',x+R(-65,65),y+R(0,30),R(69,100))
for x in range(906,1590,82):stamp('willow',x,516+R(0,19),82)
for x in (240,720,1176,1416,1896,2352,2700,3160,3620):
    for y in (350,1370):
        if x in (240,1416,2352) or x>2400:continue
        for s in (-1,1):
            post(x+s*57-4,y-100,56)
            lamp(x+s*47,y-71)
        roof(x,y-120,165,39,'32475a')
        k.board(x,y-92,'PLUM')
art['square']=atlas.crop((0,0,960,576))
# Only break the planted perimeter. Paving and doors stay opaque.
mask=Image.new('L',(960,576),255)
edge=ImageDraw.Draw(mask)
for i in range(960):
    for y in (0,575):edge.line((i,y,i,y+(1 if y==0 else -1)*R(1,4)),0)
for j in range(576):
    for x in (0,959):edge.line((x,j,x+(1 if x==0 else -1)*R(1,4),j),0)
k.im.paste(art['square'],(816,564),mask)
for x in (822,1766):
    for y in (619,674,727,884,943,982,1124):
        stamp('willow',x,y,57)
        stamp('tallgrass',x-8,y+6)
for y in (786,1026):
    for x in (766,1712):tile('t_street',x,y-40,153,80)
for x in (1176,1416):
    tile('t_street',x-36,476,72,83)
    tile('t_street',x-36,1066,72,166)
    for v in (511,1129):
        for u in (-46,46):stamp('lamp',x+u,v)
for x in range(845,1774,75):
    if min(abs(x-1176),abs(x-1416))>75:stamp('willow',x,1144,81)
# Recess the benches outside the traversable lanes.
for x in (1176,1416):
    stamp('bench',x,552)
    stamp('bush0',x,558)
for y in range(40,173,7):
    length=R(2,14)
    b(R(518,575),y,length,2,'bef4e4')
k.im.save(out/'PlumVale.png')
(out/'PlumVale.txt').write_text(f'plumVale 0 0 {W} {H} {W//2} {H}\n',encoding='utf8',newline='\n')
# Finish the approved sprite sheets after rendering the original rivers and streets.
import subprocess
subprocess.run(['node',str(Path(__file__).with_name('pack_plum.cjs'))],check=True)
