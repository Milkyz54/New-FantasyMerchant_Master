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


@noise(.42, 'A wagon seat gives under a hand')
def seat_wood():
    d = Din(1.05); r = random.Random(9)
    for i, t in enumerate((.03, .11, .17, .26, .30, .41, .47, .60)): d.add(knock(.34 * (1 - t * .9), 176 + 13 * (i % 3), .06, 20 + i, dark=900), t + r.uniform(-.008, .008))
    d.tone('tri', [(0, 128), (.22, 151), (.55, 139), (.95, 112)], [(0, 0), (.05, .10), (.4, .07), (.98, 0)], wobble=14, often=23); return d.low([(0, 1500), (1, 700)])


@noise(.36, 'Wind over the roofs from above')
def seat_wind(): return Din(2.4).hiss([(0, 0), (.5, .34), (1.2, .26), (1.7, .33), (2.35, 0)], 'pink', seed=21).band([(0, 420), (.7, 760), (1.4, 560), (2.3, 340)], .8).tone('sine', [(0, 410), (.8, 505), (1.6, 455), (2.3, 380)], [(0, 0), (.6, .035), (1.6, .03), (2.3, 0)], wobble=11, often=.9)


@noise(.50, 'Two taps on dry wood')
def seat_taps(): return Din(.64).add(knock(.80, 520, .10, 31, dark=2600)).add(knock(.72, 505, .10, 32, dark=2500), .42)


@noise(.34, 'A pen writes and stops')
def seat_pen():
    d = Din(1.5); r = random.Random(13); at = .02
    for word in (4, 6, 3):
        for i in range(word): long = r.uniform(.028, .055); d.add(Din(long + .02).hiss(fall(r.uniform(.22, .42), .006, long), 'pink', seed=70 + i + word).band(r.uniform(2600, 4300), 1.5), at); at += long + r.uniform(.008, .02)
        at += .07
    return d.add(Din(.03).hiss(fall(.30, .001, .012), 'brown', seed=3).low(2200), at)


@noise(.46, 'Rain on the cover of a wagon')
def seat_rain():
    d = Din(3.3).hiss([(0, 0), (.4, .20), (2.2, .17), (3.25, 0)], 'pink', seed=17).band(2100, .45); r = random.Random(18)
    for i in range(120): t = .05 + r.random() * 2.9; d.add(Din(.06).tone('sine', [(0, r.uniform(700, 1500)), (.02, r.uniform(380, 640))], fall(r.uniform(.04, .17) * min(1, (3.2 - t) * 1.2), .001, r.uniform(.010, .030))).hiss(fall(.06, .001, .01), seed=200 + i), t)
    return d.low([(0, 3600), (2.4, 3000), (3.3, 1400)])


@noise(.46, 'A long bench is pushed over a window sill')
def seat_scrape():
    d = Din(.95).hiss([(0, 0), (.05, .42), (.28, .30), (.40, .50), (.66, .22), (.74, 0)], 'brown', seed=41).band([(0, 520), (.3, 700), (.45, 610), (.75, 430)], 1.3).tone('tri', [(0, 212), (.2, 236), (.42, 221), (.74, 190)], [(0, 0), (.05, .13), (.6, .09), (.74, 0)], wobble=38, often=31)
    return d.add(knock(.36, 150, .16, 44, dark=1000), .74)


@noise(.44, 'A cup is set down on wood')
def seat_cup():
    d = Din(.60).add(knock(.46, 262, .07, 61, dark=1500)); d.tone('sine', [(0, 1716), (.4, 1708)], fall(.24, .0008, .19, .004)).tone('sine', [(0, 2874), (.3, 2866)], fall(.12, .0008, .10, .004)).tone('sine', [(0, 4410), (.2, 4400)], fall(.05, .0006, .05, .004))
    return d.hiss(fall(.10, .0006, .010, .002), 'pink', seed=62)


@noise(.48, 'A chair leg touches stone')
def seat_stone():
    d = Din(.62).add(knock(.66, 196, .13, 63, dark=1250)); d.hiss(fall(.34, .0006, .030, .001), 'brown', seed=64).tone('sine', [(0, 940), (.03, 820)], fall(.13, .0008, .035, .002))
    return d.add(Din(.10).hiss(fall(.10, .001, .05), 'pink', seed=65).low(1800), .035)


@noise(.40, 'Water creeps through a sheet of paper')
def seat_soak():
    d = Din(2.2).hiss([(0, 0), (.06, .30), (.5, .16), (1.4, .12), (2.15, 0)], 'pink', seed=81).band([(0, 3400), (.6, 2300), (2.1, 1200)], .9); r = random.Random(82)
    d.add(Din(.2).tone('sine', [(0, 620), (.05, 1180), (.16, 900)], fall(.42, .002, .09)), .02)
    for i in range(34): t = .10 + 1.85 * (i / 34) ** .8 + r.uniform(-.02, .02); d.add(Din(.05).tone('sine', [(0, r.uniform(1100, 2300)), (.02, r.uniform(700, 1300))], fall(r.uniform(.04, .13) * (1 - t / 2.4), .001, r.uniform(.006, .016))), t)
    return d.low([(0, 5200), (2.1, 2200)])


@noise(.50, 'A wave comes along the side of a boat')
def seat_hull():
    d = Din(2.3).hiss([(0, 0), (.30, .16), (.62, .52), (.9, .22), (1.35, .30), (2.2, 0)], 'pink', seed=84).band([(0, 420), (.6, 980), (1.0, 620), (1.4, 760), (2.2, 340)], .6); r = random.Random(85)
    d.add(Din(.5).tone('sine', [(0, 118), (.10, 92), (.4, 70)], fall(.50, .006, .24)), .56).add(Din(.4).tone('sine', [(0, 132), (.3, 88)], fall(.26, .006, .18)), 1.30)
    for i in range(20): t = .60 + r.random() * 1.3; d.add(Din(.08).tone('sine', [(0, r.uniform(420, 900)), (.04, r.uniform(700, 1400))], fall(r.uniform(.03, .10), .002, .025)), t)
    return d.low([(0, 1800), (.6, 3000), (2.2, 1000)])


@noise(.42, 'Wind comes in through a door and lifts a cloth')
def seat_draught():
    d = Din(2.5).hiss([(0, 0), (.45, .34), (.9, .20), (1.4, .36), (2.45, 0)], 'pink', seed=87).band([(0, 520), (.5, 900), (1.0, 640), (1.45, 980), (2.4, 460)], 1.0); d.tone('sine', [(0, 330), (.5, 402), (1.0, 356), (1.5, 415), (2.4, 320)], [(0, 0), (.5, .045), (1.5, .05), (2.45, 0)], wobble=10, often=5)
    for i, t in enumerate((.42, .60, .81, 1.38, 1.55, 1.78, 2.02)): d.add(Din(.14).hiss(fall(.30 - .03 * i, .012, .05), 'brown', seed=90 + i).band(620 + 70 * (i % 3), .8), t)
    return d


@noise(.44, 'Old boards move slowly down and up')
def seat_timber():
    d = Din(2.3); r = random.Random(95)
    for i in range(15): t = .06 + i * .125 + r.uniform(-.03, .03); d.add(knock(.30 * (.55 + .45 * abs(1 - i / 7.5)), 128 + 9 * (i % 4), .09, 96 + i, dark=760), t)
    d.tone('tri', [(0, 84), (.5, 101), (1.0, 92), (1.5, 106), (2.2, 80)], [(0, 0), (.15, .13), (1.0, .07), (1.4, .12), (2.25, 0)], wobble=9, often=13); return d.low([(0, 1000), (2.2, 640)])


if __name__ == '__main__':
    for name in sys.argv[1:] or ALL:
        f, loud, what = ALL[name]; d = f(); d.level(.8, 40, 8500); d.save(str(HOME / (name + '.wav')), half=True)
        import wave
        with wave.open(str(HOME / (name + '.wav'))) as w: long = w.getnframes() / w.getframerate()
        print(f'{name},noise,{loud:.2f},{long:.4f},{what}')
