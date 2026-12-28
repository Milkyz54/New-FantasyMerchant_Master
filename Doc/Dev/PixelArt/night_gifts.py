# Small floor pieces for the night stalls. Foot anchors match the room sprites.
def keepsakes(k,pack):
    b=k.b
    ink,wood,red,gold,cream='301932','804038','bf4932','ed9e45','ffdf92'
    def box(x,y,w,h,c,edge=gold):
        b(x,y,w,h,ink); b(x+1,y+1,w-2,h-2,c); b(x+1,y+1,w-3,1,edge)
        b(x+1,y+2,1,h-4,edge)
    def oval(x,y,a,r,c):
        k.d.ellipse((x-a,y-r,x+a,y+r),'#'+c)
    def lamp(x,y):
        for r,c in enumerate((ink,red,'fc7029','ffe875')):
            oval(x,y,5-r,6-r,c)
        for j in [-6,5]:b(x-3,y+j,7,2,wood);b(x-2,y+j,5,1,gold)
        b(x,y+7,1,3,red)
    def roof(x,y,w):
        for j in range(7):
            a=w-6+j
            b(x-a,y+j,2*a+1,1,('301932','eeaa48','275063','458483','336977','24445d','301932')[j])
            if 2<=j<=5:
                for u in range(x-a+1,x+a,4): b(u,y+j,1,1,'659d91')
        for a in (-w,w):b(x+a,y+3,2,3,gold)
    for i,w in enumerate([32,26,32,26,34,40,36,26,42,40,42]):
        k.begin(w,46)
        x=w//2
        oval(x,43,x-1,2,ink)
        if i==0:
            for j in range(15):
                a=11-j//4; b(x-a,28+j,a*2,1,ink); b(x-a+1,28+j,a*2-2,1,red); b(x-a+2,28+j,3,1,gold)
            for j in range(7):
                u=4+j*4; v=14+(j*7)%11
                k.l([(x,30),(u,v)],'377751',2)
                oval(u,v,3,3,'225541');oval(u-1,v-1,2,2,'9cc754')
                if j%2:oval(u,v-2,2,2,'f47583');b(u,v-3,1,2,cream)
            box(2,26,28,5,wood)
            for j in range(3):box(7+j*5,29+j,7,8,cream if j==2 else gold)
        elif i in (1,3):
            oval(x,14,7,8,ink);oval(x,14,5,6,'965634')
            oval(x,14,4,5,ink)
            box(4,18,18,22,wood)
            box(6,19,14,18,'fa932d',cream)
            oval(x,28,4,7,'fff48e')
            for j in (15,37,40):box(2,j,22,4,wood)
            if i==3:
                for a in range(-12,17,6):
                    for j in range(17):
                        for u in (a+j,a-j):
                            if -7<=u<=7:b(x+u,20+j,1,1,wood)
                b(9,25,1,5,cream);b(11,25,1,5,cream);b(9,25,3,1,cream);b(9,27,3,1,cream)
                b(14,25,1,5,cream);b(16,25,1,5,cream);b(14,29,3,1,cream)
        elif i==2:
            box(0,25,32,7,wood)
            for a,c in enumerate((ink,wood,red,gold)):oval(x,31-a,12-a,12-a,c)
            oval(x,24,13,5,ink);oval(x,24,11,3,'a83227')
            for u in [10,16,19]:oval(u,23,2,2,cream)
            k.l([(21,24),(28,10)],ink,3);k.l([(21,24),(28,10)],gold,1)
        elif i in (4,6):
            box(1,5,w-2,39,wood)
            for y in (8,24):
                box(3,y,w-6,16,ink)
                if i==4:
                    for j,c in enumerate(('42a29c','a962ad','da5252')):
                        u=8+j*9;oval(u,y+10,3,4,c);b(u-1,y+5,3,4,c);b(u-2,y+4,5,2,gold);b(u-1,y+9,1,3,cream)
                else:
                    for j in range(2):
                        u=4+14*j;box(u,y+1,14,14,red);b(u+5,y+7,4,2,gold)
            if i==6:
                box(17,26,16,16,wood);oval(25,33,4,3,gold);oval(25,33,3,2,wood)
        elif i in (5,9):
            box(2,38,36,6,wood)
            for u,y,a in ([(20,12,10),(11,23,9),(28,21,9)] if i==5 else [(20,10,18)]):
                box(u-a+3,y+6,a*2-6,38-y-5,red)
                box(u-a+5,y+8,a*2-10,28-y,ink)
                for j in range(u-a+6,u+a-5,4): b(j,y+10,2,23-y,gold)
                roof(u,y,a)
            if i==9:lamp(9,24);lamp(30,24);box(4,31,32,8,wood)
        elif i==7:
            box(6,17,14,9,wood)
            for a,c in enumerate((ink,'572039','a73645','dd5148')):oval(x,33-a,12-a,11-a,c)
            b(5,22,16,3,gold);b(8,25,2,10,cream);oval(14,32,4,4,gold);b(13,31,3,3,red)
        else:
            for u in [2,35]:box(u,11,5,33,red);box(u-2,39,9,5,wood)
            if i==8:
                for j in range(36):b(3+j,12+int(5*(1-((j-18)/18)**2)),1,2,ink)
                for u in [10,21,32]:lamp(u,26 if u==21 else 23)
            else:
                for a,c in [(18,ink),(17,gold),(16,red),(14,ink)]:oval(21,25,a,a,c)
                k.d.ellipse((8,12,34,38),fill=(0,0,0,0));roof(21,1,19);box(4,39,34,5,wood)
        pack('furn_FAIR_%02d'%(i+1),i*60,350)
