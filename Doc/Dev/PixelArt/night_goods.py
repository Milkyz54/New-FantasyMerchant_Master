def goods(k,pack,rows):
    b=k.b
    ink,gold,cream='301b35','d58a41','ffe5a3'
    def dot(x,y,r,c):
        k.d.ellipse((x-r,y-r,x+r,y+r),'#'+c)
    def bell(x,y):
        for w,h,c in [(4,7,ink),(3,6,'6a419b'),(2,5,'a978da')]:
            b(x-w,y-h,w*2+1,h,c)
        b(x-3,y-1,7,2,'dcaafb');b(x-1,y+1,2,2,gold);b(x-2,y-5,2,3,'fff3ff')
    for i,key in enumerate(('NightbellSeed','Nightbell','RichLoam','Whetstone','MidnightDumplings','LanternCake','DewTonic','IronskinDraught','BottledRain')):
        k.begin(24,24)
        if i==0:
            b(4,2,16,20,ink);b(5,3,14,17,gold);b(6,5,12,14,cream);b(5,6,14,2,'965434')
            bell(12,15)
        if i==1:
            k.l([(5,21),(11,5),(16,6),(18,10)],'254834',3)
            for x,y in [(6,14),(12,16)]:dot(x,y,3,'31805b');b(x-1,y-1,3,1,'8cdc73')
            bell(16,13)
        if i==2:
            for x,y in [(6,15),(12,10),(17,15),(12,17)]:
                for j,c in enumerate((ink,'724036','a55b36')):dot(x,y-j,5-j,c)
                b(x-1,y-3,2,1,'df9f58')
            b(11,4,2,6,'3d893d');b(7,3,5,3,'8ac34a');b(13,2,5,3,'509344')
        if i==3:
            for j,c in enumerate((ink,'455079','7e9bad')):
                k.d.polygon([(2+j,14),(15,5+j),(21-j,8+j),(21-j,14-j),(8,21-j),(2+j,18-j)],'#'+c)
            k.l([(3,14),(8,16),(20,9)],'c1e4db',1);b(6,4,1,6,cream);b(4,6,5,1,cream)
        if i in (4,5):
            dot(12,12,10,ink);dot(12,12,9,'507680');dot(12,11,8,'fff2c9')
            for x,y in ([(8,11),(15,10),(12,15)] if i==4 else [(12,12)]):
                r=4 if i==4 else 8
                dot(x,y,r,ink);dot(x,y-1,r-1,gold);dot(x,y-2,r-2,cream if i==4 else 'df653e')
                b(x-1,y-3,2,3,'fffad3')
                if i==5:
                    for u,v in [(8,10),(16,10),(12,6),(12,14)]:dot(u,v,2,gold)
        if i>5:
            b(8,2,8,9,ink);b(9,3,6,3,gold);b(9,6,6,4,'96d0df')
            dot(12,14,8,ink);dot(12,14,7,'d7f4ec');dot(12,15,6,['309e8f','7854a7','338dcf'][i-6])
            b(8,11,2,5,'ffffff');b(10,9,4,2,'ffffff');b(13,17,3,1,'a4e6fa')
        pack('i_'+key,i*30,408)
    k.begin(24,24)
    for j,c in enumerate((ink,'455478','8eb8bc')):
        k.d.polygon([(4+j,5+j),(15,2+j),(21-j,9),(17-j,19-j),(7+j,22-j)],'#'+c)
    for x,y in [(9,8),(11,12),(9,16)]:
        b(x,y,5,2,'47506d');b(x,y,4,1,cream)
    b(14,5,1,5,gold)
    pack('i_InscriptionShard',270,408)
    for i in range(13):
        k.begin(30,36)
        for x in (6,15,24):
            h=6+(i//3)*5
            if i==12:
                k.l([(x,31),(x-2,21),(x+3,25)],'734631',2);continue
            k.l([(x,31),(x-2,32-h),(x+1,32-h)],'294e41',2)
            for j in range(2+i//3):
                u=x+(-1)**j*3;v=28-j*3
                dot(u,v,3,'215343');dot(u,v-1,2,'509858');b(u-1,v-3,2,1,'bbd957')
            if i>=9:bell(x+1,13)
            elif i>=6:dot(x+1,15,3,'9377df')
            for j in range(i%3):dot(x,29-5*j,2,'963c58')
        tag='dry' if i==12 else str(i//3)+['','a','b'][i%3]
        pack('crop_Nightbell_'+tag,300+i*34,408)
        rows[-1]=rows[-1].rsplit(' ',1)[0]+' 32'
