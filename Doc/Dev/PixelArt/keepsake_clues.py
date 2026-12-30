"""The four opening clues, on the same 72 x 44 grid as the field journal."""
from PIL import Image,ImageDraw
from pathlib import Path
import math
import kit

im=Image.new("RGBA",(288,44))
d=ImageDraw.Draw(im)
edge="392137"
oak="813e32"
gold="f7b74c"
cream="ffefbe"
def box(x,y,w,h,c): d.rectangle((x,y,x+w-1,y+h-1),"#"+c)
def oval(x,y,a,b,c): d.ellipse((x-a,y-b,x+a,y+b),"#"+c)
def line(points,c,w=1): d.line(points,"#"+c,w)
def seal(x,y):
    for i,c in enumerate([edge,"8e2438","e04e3b","ac3037"]):oval(x,y,7-i,7-i,c)
    box(x-2,y-2,5,5,gold);box(x,y-2,1,5,"be3a2c")
    for dy in (-4,3):box(x-2,y+dy,5,1,cream)
    box(x,y+5,1,1,gold)
def star(x,y):
    box(x-2,y,5,1,cream);box(x,y-2,1,5,cream)

for x in (36,108,180,252):oval(x,39,21,3,"40233955")
for i,c in enumerate([edge,gold,"ffdc7f","833942"]):oval(36,7,6-i,6-i,c)
for i,c in enumerate([edge,"974633","dc792f","f2a839"]):
    oval(36,24,17-i,16-i,c)
for y in range(11,37):
    w=int(13*math.sqrt(max(0,1-((y-24)/14)**2)))
    box(35-w,y,w*2+1,1,kit.mix("ffdd73","b8582c",abs(y-17)/22))
for y,c in [(23,oak),(24,gold),(25,cream),(26,oak)]:
    box(19,y,35,1,c)
oval(35,30,3,3,edge);box(34,30,3,10,edge)
line([(45,14),(45,20),(41,22),(40,20),(42,19),(44,20)],oak,2)
star(27,17);box(30,13,4,1,cream)
for i,c in enumerate([edge,"823046","da5251","ff9873"]):
    oval(108,21,28-i,14-i,c)
oval(108,19,21,8,edge)
d.ellipse((89,13,127,24),fill=(0,0,0,0))
for x in (87,93,117,123):
    y=int(31-(x-107)**2*.012)
    oval(x,y,1,1,oak);box(x,y-1,1,1,cream)
for i,c in enumerate([edge,gold,cream,oak]):box(98+i,22+i,16-2*i,14-2*i,c)
box(105,24,2,7,gold);box(103,30,7,1,cream)
line([(132,19),(134,27),(130,33),(128,37)],gold,2);star(99,24)
for x,y,w,h in [(148,4,30,36),(180,9,30,30)]:
    box(x,y,w,h,edge);box(x+1,y+1,w-2,h-2,"c0864c");box(x+2,y+2,w-5,h-5,cream)
box(151,7,23,26,"785964");oval(162,17,7,8,"c7ad8f");oval(162,33,10,8,"513743")
box(151,33,24,6,cream);box(154,17,17,2,"9b7b74")
for y in range(13,30,4):box(184,y,18-y%3*3,1,"a96f4a")
line([(185,28),(188,32),(192,28),(186,36),(191,35)],edge)
seal(202,32)
for i,c in enumerate([edge,oak,"de9855",cream]):box(233+i,3+i,37-2*i,36-2*i,c)
for x in range(236,268,4):box(x,37,2,3,cream)
box(239,8,24,3,"b54e39")
for y in range(14,25,3):box(239,y,24-y%3*4,1,"af794c")
box(239,27,9,2,edge);box(239,31,6,1,edge);seal(261,29)
im.save(Path(kit.OUT)/"DebtClues.png")
