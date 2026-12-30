"""Small-scale roof tiles, lamplight and story props for the ledger plates."""
import math
from random import Random
import kit as k
from kit import b, mix

def dot(x,y,w,h,c):
    k.d.ellipse((x-w,y-h,x+w,y+h),'#'+c)

def waterfront(n):
    r=Random(84)
    for y in range(58):
        b(0,y,192,1,mix("24244e","fc9183",(y/58)**1.6))
    for _ in range(55):
        b(r.randrange(192),r.randrange(32),1,1,"fff3c7")
    for i in range(23,0,-1):
        dot(123,24,i,i,mix("724b78","fff4c5",min(1,(23-i)/10)))
    for j in range(2):
        for x in range(192):
            y=int(34+6*j+6*math.sin(x/17+j)+4*math.sin(x/8+j)+r.random()*2)
            b(x,y,1,58-y,["74507a","39355a"][j])
    for i in range(8):
        x=i*25-4
        h=[43,39,46,41,44,45,36,42][i]
        b(x,h,24,59-h,"562e43")
        b(x,h+2,24,1,"b96c51")
        for a in (2,12):
            lit=i<=n and i!=3
            b(x+a,h+4,9,54-h,"281f38")
            for t in range(6):
                b(x+a+1,h+5+t,7,1,mix("ff973b","fff0a1",t/6) if lit else "3e3754")
            for z in (3,6): b(x+a+z,h+5,1,6,"8d4339" if lit else "291f38")
            b(x+a,h+7,9,1,"914534" if lit else "291f38")
            for j in range(9):
                b(x+a+r.randrange(-2,5),60+j*2,r.randint(1,5),1,("ee9455" if j%2 else "ffe594") if lit else "193554")
        for dx in range(-2,27):
            bend=int((abs(dx-12)/14)**4*5)
            y=h-bend
            b(x+dx,y-6,1,7,"193044")
            b(x+dx,y-6,1,5,["3f6480","2e495e","294257"][dx%3])
            b(x+dx,y-7,1,1,"8392a2")
            b(x+dx,y,1,1,"d88b5c")
        b(x,57,24,2,"211e38")
    for _ in range(70):
        y=r.randrange(59,115)
        b(124+r.randrange(-13,14),y,r.randrange(1,6),1,"ffeeb8")

def pier():
    r=Random(75)
    for i in range(6):
        y=75+i*9
        for j in range(11):
            x=r.randrange(45-i*6,108+i*6)
            b(x,y+r.randint(1,6),r.randint(2,9),1,r.choice(["814451","42283b"]))
        for x in (45-i*6,120+i*6): b(x,y+3,2,1,"e5955a")
    for x in (25,141):
        b(x,91,10,22,"381f36")
        b(x+2,92,3,19,"8d4445")
        dot(x+5,91,5,2,"d7875a")
        dot(x+5,91,3,1,"875352")
        b(x,97,10,2,"d89656")

def boughs():
    r=Random(127)
    for side in (0,191):
        for j in range(125):
            x=side+r.randint(-33,33)
            y=r.randint(-4,19)-abs(x-side)//4
            dot(x,y,3,2,"a23960")
            dot(x-1,y-1,2,1,"e46486")
            b(x-1,y-2,1,1,"ffb097")

def window(key):
    for x in range(30,162):
        if key=="Curtain":
            b(x,0,1,85,mix("461f40","a64555",(.5+.5*math.sin(x*.39))**2))
            b(x,72+int(4*math.sin(x*.39)),1,2,"f4b669")
        elif x%16<=1:
            b(x,0,1,66,"603141")
        else:
            for y in range(65):
                b(x,y,1,1,mix("d3676a","fff2a5",y/65))
            y=int(54+6*math.sin(x/10))
            b(x,y,1,65-y,"945466")
    for y in [12,18,63,66]:
        b(30,y,132,2,"603141")
        b(30,y,132,1,"d58b50")

def accents(key):
    r=Random(49)
    if not key.startswith(("Lake","Clerk","Vow")):
        for j in range(60):
            b(r.randrange(6,39),r.randrange(87,118),5,1,"774251")
        for x in (40,147):
            for dx in (-5,-3,3,5): b(x+dx,20,1,21,"d54d38")
            b(x-4,17,9,1,"ffbd55")
            b(x-2,43,5,2,"ffc35f")
            for j in (-2,0,2): b(x+j,47,1,8,"ff8644")
    if key=="End2":
        for x in range(65,122,10):
            dot(x,100,3,4,"bd4840")
            b(x,98,1,4,"ffcf85")
    if key=="Slip":
        for x in range(58,131,4): b(x,104,2,1,"b27b5b")
        b(64,94,56,3,"f2cd96")
    if key=="Ink":
        for j in range(8):
            x=43+int(9*math.cos(j*.785))
            y=97+int(8*math.sin(j*.785))
            dot(x,y,3,4,"dac9fd")
            b(x,y,1,2,"fff4eb")
    if key.startswith("Face") or key=="Mask":
        i=int(key[-1]) if key!="Mask" else 0
        if i<3:
            x,y=97+i*7,64+i*5
            for dx in (-5,5): b(x+dx,y-2,2,2,"ffd777")
            b(x-2,y-8,4,1,"a37964")
