"""Single bronze strike, pot bubbles and underwater resonance."""
from plum_sfx import Din, fall, ping, render

d=Din(2.7)
ping(d,987,.65,2.45,0,((1,1),(1.008,.37),(2.67,.23),(4.17,.16)))
d.hiss(fall(.16,.001,.04),'brown')
render('debt_bell',d)
for deep in (False,True):
    d=Din(2.5)
    d.hiss(fall(.17,.28,1.73),'brown' if deep else 'pink',seed=92)
    for i,t in enumerate([.08,.34,.42,.71,1.16,1.34,1.62]):
        f=240+(77*i)%233
        if deep:
            ping(d,410+3*i,.11,.68,t,((1,1),(1.015,.45),(2.16,.12)))
        else:
            d.tone('sine',[(0,f),(t,f),(t+.075,2*f)],fall(.39,.006,.095,t))
    render('debt_water' if deep else 'debt_pot',d)
