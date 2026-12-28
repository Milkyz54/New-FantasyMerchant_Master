# One non-musical foley cue for each trader, rendered with the project's noise engine.
from plum_sfx import Din,fall,ping,render
for i in range(8):
    d=Din(1.1)
    if i==0:
        for n,t in enumerate([0,.11,.15,.34,.52,.57]):
            d.hiss(fall(.33,.001,.07,t),'brown',seed=81+n)
            ping(d,780+157*n,.13,.036,t)
    elif i==1:
        for t,f in [(0,324),(.19,315),(.69,289)]:
            ping(d,f,.6,.26,t)
            d.hiss(fall(.4,.001,.06,t),'brown',seed=12)
    elif i==2:
        ping(d,831,.5,.94,0,((1,1),(1.043,.48),(2.42,.33),(4.61,.19)))
        d.hiss(fall(.28,.002,.14),'pink')
    elif i==3:
        for t,h in [(0,671),(.44,922),(.73,1301)]:
            d.tone('sine',[(0,h),(t+.045,h*1.8)],fall(.65,.006,.14,t))
    elif i==4:
        for t,f in [(0,1245),(.115,648)]:
            ping(d,f,.55,.15,t)
            d.hiss(fall(.26,.001,.08,t),'pink')
    elif i==5:
        d.hiss(fall(.32,.16,.45),'pink')
        ping(d,580,.36,.24,.34)
    elif i==6:
        d.hiss(fall(.4,.15,.8),'brown')
        d.tone('sine',[(0,247),(.19,306),(.36,187),(.54,280)],fall(.3,.15,.7),wobble=.06,often=21)
    else:
        d.hiss(fall(.3,.18,.43),'pink')
        d.hiss(fall(.48,.066,.4,.31),'brown')
    render('keepsake_'+str(i),d)
