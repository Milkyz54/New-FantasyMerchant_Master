"""Journal reflections. Same character rig as the walkable city, three poses per plate."""
from pathlib import Path
from PIL import Image, ImageDraw
from random import Random
import hollow_folk as town
import kit

town.burrow("corin", hair="283045", robe="294d68", trim="f8bc64", sash="964343", shadow=False)
town.burrow("visitor", hair="683b32", robe="ad4241", trim="e8b355", shadow=False)
atlas = Image.new("RGBA",(768,320))
for shop in range(2):
    for frame in range(3):
        rng = Random(7351)
        img = Image.new("RGBA",(256,160),"#17122c")
        d = ImageDraw.Draw(img)
        def bar(x,y,w,h,c):
            d.rectangle((x,y,x+w-1,y+h-1),"#"+c)
        def oval(x,y,w,h,c):
            d.ellipse((x-w,y-h,x+w,y+h),"#"+c)
        def shine(x,y,r,c):
            for size in range(r,0,-1):
                oval(x,y,size,size,kit.mix("352849",c,(1-size/r)**2))
        def actor(name,x,y):
            ink = kit.parts["hf_"+name+"-0"][0]
            img.alpha_composite(ink,(x-town.OX-17,y-town.OY-44))
        for y in range(160):
            bar(0,y,256,1,kit.mix("181d46","a97094",y/90) if y<90 else kit.mix("435f87","212342",(y-90)/70))
        for i in range(100):
            bar(rng.randrange(255),rng.randrange(70),1,1,rng.choice(["cec1ce","ffdfaa","8f7296"]))
        shine(163,41,32,"ffc899")
        oval(163,41,12,12,"ffedbb")
        for rise,c in [(50,"5a5078"),(65,"3e3c68"),(76,"242644")]:
            for x in range(-15,285,9):
                y=rise+rng.randrange(14)
                oval(x,y+17,21,19,c)
                bar(x,y+17,12,20,c)
        for x in range(0,256,11):
            y=rng.randrange(76,87)
            bar(x,y,10,15,"212043")
            for n in range(4):
                bar(x-3+n,y-1-n,16-2*n,1,"2a2749")
            bar(x,y+1,10,1,"97475d")
            for z in [1,5,8]:
                bar(x+z,y+3,1,3,rng.choice(["ff9e62","5d4360","f6c26e"]))
        for y in range(96,160):
            for n in range(5):
                bar(rng.randrange(256),y,rng.randrange(2,19),1,rng.choice(["384f77","3c577d","4e648c","293558"]))
            bar(163+rng.randrange(-13,14),y,rng.randrange(2,14),1,kit.mix("f9bc98","304067",(y-96)/64))
        if shop:
            for x in range(0,256,12):
                bar(x,0,12,160,"21192d")
                bar(x+1,0,10,160,"392036")
                bar(x+1,0,1,160,"50283b")
            for y in [15,58,102]:
                for x in range(2,256,10):
                    if rng.randrange(2):
                        bar(x,y-8,8,8,rng.choice(["604455","455779","6b4244"]))
                        bar(x+2,y-10,4,2,"ad7b58")
                        bar(x+2,y-6,2,3,"c68d69")
                bar(0,y,256,5,"25152c")
                bar(0,y,256,1,"b57654")
            for r,c in [(60,"130f23"),(57,"974943"),(55,"efb869"),(53,"642e3c"),(49,"a66048"),(47,"282747")]:
                oval(130,66,r,r,c)
            for y in range(30,103):
                w=int((46**2-(66-y)**2)**.5)
                bar(130-w,y,2*w,1,kit.mix("292845","655379",(y-30)/73))
            for x in [30,225]:
                shine(x,47,26,"e29854")
                bar(x,0,1,35,"ca7953")
                oval(x,47,10,14,"b74839")
                oval(x,47,7,13,"ed7940")
                oval(x,47,4,11,"ffcc66")
                bar(x-5,32,11,3,"f5c56b")
                bar(x-4,61,9,3,"e2a557")
                bar(x-1,64,3,10,"be4746")
            actor("corin",130,103)
            bar(0,111,256,49,"25132a")
            for y in range(112,156,8):
                bar(0,y,256,7,"713842")
                bar(0,y,256,1,"995147")
                for i in range(25):
                    bar(rng.randrange(256),y+rng.randrange(2,6),rng.randrange(2,11),1,"5d3140")
            actor("visitor",94-frame*15,143)
        else:
            for x in range(0,94,16):
                bar(x,122,14,38,"5d3944")
                bar(x,122,14,2,"c87d59")
                bar(x+1,127,1,29,"925152")
            actor("visitor",74,125)
            actor("corin",133+frame*2,147)
            for j in range(8):
                bar(113+rng.randrange(10),144+j*2,rng.randrange(16,31),1,"6994ab")
            for edge in (0,255):
                for i in range(58):
                    x=edge+rng.randrange(-41,42)
                    y=rng.randrange(0,29)
                    oval(x,y,10,7,"392545")
                    oval(x,y-3,8,5,rng.choice(["86365a","a34d68","be5478"]))
                    bar(x,y-7,3,1,"f297a2")
        if frame==2:
            bar(130 if shop else 137,93 if shop else 137,5,2,"ffd57b")
        atlas.paste(img,(256*frame,160*shop))
atlas.save(Path(__file__).resolve().parents[3]/"Assets/Resources/PixelArt/DebtMirrors.png")
