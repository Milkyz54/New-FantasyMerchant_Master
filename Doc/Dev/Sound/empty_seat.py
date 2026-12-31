"""The noises of The Empty Seat. Dry, small and near: a wheel that goes away, a board that gives, a pen that stops. Nothing here is a tune.
    python3 empty_seat.py [names]      writes Assets/Resources/Sound/Noises/<name>.wav and prints their rows for Assets/Resources/Data/Sounds.csv"""
import random, sys
from pathlib import Path
from noises import Din, fall, flat, ping

HOME = Path(__file__).resolve().parents[3] / 'Assets/Resources/Sound/Noises'
ALL = {}


def noise(loud, what):
    def put(f): ALL[f.__name__] = (f, loud, what); return f
    return put


def knock(p, f=310, long=.10, seed=1, at=0.0, dark=1500):
    """Wood on wood."""
    d = Din(at + long + .06); d.tone('sine', [(at, f * 1.16), (at + .02, f)], fall(p, .001, long, at)).tone('sine', [(at, f * 2.7), (at + .012, f * 2.42)], fall(p * .34, .001, long * .5, at)); return d.hiss(fall(p * .5, .0006, .020, at), 'brown', seed=seed).low(dark)


@noise(.44, 'A wagon goes away over the cobbles')
def seat_wheels():
    d = Din(2.1); r = random.Random(5); d.hiss([(0, 0), (.10, .34), (.7, .22), (1.5, .09), (2.05, 0)], 'brown', seed=3).low([(0, 620), (2, 240)]); at = .02; i = 0
    while at < 1.9: k = (1 - at / 2.05) ** 1.5; d.add(knock(.62 * k * (1 if i % 2 else .72), 240 - 26 * (i % 3), .07, 11 + i, dark=1700 - 560 * at), at); at += .118 + r.uniform(-.012, .016) + (.05 if i % 4 == 3 else 0); i += 1
    for t in (.31, .93, 1.52): d.tone('tri', [(t, 690), (t + .10, 742), (t + .2, 706)], fall(.045 * (1 - t / 2.2), .03, .18, t), wobble=9, often=17)
    return d


@noise(.40, 'Wind in the leaves of the forest road')
def seat_leaves():
    d = Din(2.2).hiss([(0, 0), (.34, .30), (.72, .17), (1.12, .38), (1.6, .17), (2.15, 0)], 'pink', seed=8).band([(0, 1900), (.5, 2700), (1.2, 3100), (2.1, 1700)], .7); r = random.Random(4)
    for i in range(46): t = .12 + r.random() * 1.8; d.add(Din(.05).hiss(fall(r.uniform(.05, .20), .001, r.uniform(.008, .028)), seed=50 + i).band(r.uniform(2400, 5200), 1.4), t)
    return d


if __name__ == '__main__':
    for name in sys.argv[1:] or ALL:
        f, loud, what = ALL[name]; d = f(); d.level(.8, 40, 8500); d.save(str(HOME / (name + '.wav')), half=True)
        import wave
        with wave.open(str(HOME / (name + '.wav'))) as w: long = w.getnframes() / w.getframerate()
        print(f'{name},noise,{loud:.2f},{long:.4f},{what}')
