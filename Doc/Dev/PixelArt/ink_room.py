"""Ledger guests use the folds and silk highlights of the Plumhollow kit."""
import kit as k
import hollow_folk as town
from random import Random

def guest(witch):
    name='isolde' if witch else 'valerian'
    town.burrow(name,skin=1,hair='c7b3ef' if witch else 'ded1c7',
                style='',base='long' if witch else 'swept',ears=.78,
                robe='754694' if witch else '352a48',trim='ffc362' if witch else 'a8bfdf',
                lady=witch,sash='ad394f',frames=(0,))
    return k.parts['hf_'+name+'-0'][0]

def desk():
    r=Random(28)
    for i in range(43):
        k.b(r.randrange(16,164),r.randrange(94,112),r.randrange(1,9),1,r.choice(['87464a','6d3846','492438']))
    for x in (18,158):
        for j in range(5):
            k.b(x+j,101-j,1,2,'c07944')
            k.b(x+8-j,101-j,1,2,'ffd580')
            k.b(x+j,101+j,1,2,'c07944')
            k.b(x+8-j,101+j,1,2,'ffd580')
    k.b(18,111,156,1,'b8764e')

def shore(height):
    r=Random(53)
    for x in range(144):
        y=height-1
        for j in range(4):
            if r.random()<.55:
                k.b(x,y+j,1,1,['241834','384165','427796','376278'][j])
    for j in range(52):
        x=r.randrange(144)
        y=r.randrange(height+4,height*2-1)
        if x<24 or x>118:
            k.d.ellipse((x-4,y-2,x+4,y+1),'#183556')
            k.d.ellipse((x-3,y-2,x+3,y),'#39888b')
            k.b(x-2,y-2,3,1,'88cec0')
            if j%3==0:
                k.b(x-1,y-4,3,2,'f69cad')
                k.b(x,y-5,1,2,'ffe4d4')
