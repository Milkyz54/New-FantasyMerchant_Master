"""Door on oak and a seal pressed onto paper. No music."""
from plum_sfx import Din,fall,ping,render
d=Din(1.48)
for i,t in enumerate([0,.28,.76]):
    d.hiss(fall(.43,.001,.045,t),'brown',seed=34+i)
    ping(d,164,.42,.17,t,((1,1),(2.37,.47),(4.13,.16)))
render('seal_knock',d)
d=Din(.87)
d.hiss(fall(.18,.14,.34),'pink',seed=404)
d.hiss(fall(.7,.001,.12,.25),'brown')
ping(d,97,.67,.21,.25,((1,1),(2.62,.32),(5.03,.2)))
render('seal_stamp',d)
