"""Short, non-musical shop cues made with the same chip and gain as noises.py."""
from pathlib import Path
from noises import Din, fall, ping
dest=Path(__file__).resolve().parents[3]/'Assets/Resources/Sound/Noises'

def render(name,sound):
    sound.level(.8,40,8500)
    sound.save(str(dest/(name+'.wav')),half=True)

# Unequal bronze bells under a tiled roof, knocked together by a gust.
def eaves():
    d=Din(2.0)
    d.hiss(fall(.085,.14,1.45),'pink',seed=332)
    for t,hz,a in ((0,825,.5),(.047,1263,.21),(.223,833,.19),(.61,1263,.13)):
        ping(d,hz,a,1.27,t,((1,1),(1.012,.54),(2.65,.22),(4.23,.13),(6.8,.06)))
    return d

# Muyu-shaped hollow wood with a soft felt strike.
def block():
    d=Din(.46)
    d.hiss(fall(.32,.0007,.024),'brown',seed=71)
    for f,a in ((536,.7),(1078,.23),(1674,.12)):
        d.tone('sine',[(0,f*1.09),(.022,f)],fall(a,.001,.28))
    return d

# A small rising opera gong on arrival.
def gong():
    d=Din(2.4)
    d.hiss(fall(.19,.002,.25),'pink',seed=74)
    for f,a in ((285,.48),(288,.26),(397,.15),(593,.23),(929,.15),(1470,.1),(2040,.05)):
        d.tone('sine',[(0,f*.83),(.16,f*.98),(.43,f)],fall(a,.009,2.3))
    return d

if __name__=='__main__':
    for name,f in [('plum_eaves',eaves),('plum_block',block),('plum_gong',gong)]:
        render(name,f())
