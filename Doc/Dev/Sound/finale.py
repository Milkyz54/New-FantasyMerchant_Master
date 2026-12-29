"""Nonmusical ink scratches, loose change and neighbours pushing back chairs."""
from plum_sfx import Din,fall,ping,render
d=Din(1.45)
for i,t in enumerate([0,.19,.31,.56,.74]):
    d.hiss(fall(.22,.012,.115,t),'pink',seed=201+i)
for i,t in enumerate([.61,.78,.86]):
    ping(d,1950+87*i,.2,.34,t,((1,1),(1.63,.35),(2.31,.23)))
render('last_pen',d)
d=Din(1.55)
for i,t in enumerate([0,.16,.38,.73]):
    d.hiss(fall(.23,.04,.27,t),'brown',seed=410+i)
    ping(d,106+i*13,.35,.14,t+.09,((1,1),(2.78,.47),(4.13,.16)))
render('last_town',d)
