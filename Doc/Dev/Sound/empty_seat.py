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


@noise(.40, 'Somebody small breathes in his sleep')
def seat_breath():
    d = Din(2.1); d.hiss([(0, 0), (.35, .20), (.78, .05), (.92, .02), (1.25, .26), (1.95, 0)], 'pink', seed=101).band([(0, 900), (.6, 1500), (.95, 1200), (1.3, 1000), (2.0, 520)], 1.1)
    d.tone('tri', [(0, 58), (2.0, 52)], [(0, 0), (.3, .10), (.8, .05), (1.2, .13), (2.0, 0)], wobble=16, often=22); return d.low([(0, 2600), (2.0, 1200)])


@noise(.40, 'A folded cloth is drawn over wood')
def seat_cloth():
    d = Din(1.05).hiss([(0, 0), (.08, .34), (.36, .22), (.52, .38), (.82, .16), (1.0, 0)], 'pink', seed=104).band([(0, 1500), (.4, 2300), (.6, 1900), (1.0, 1100)], .8); r = random.Random(105)
    for i in range(16): t = .06 + i * .054 + r.uniform(-.01, .01); d.add(Din(.05).hiss(fall(r.uniform(.05, .13), .002, .014), 'brown', seed=106 + i).band(r.uniform(700, 1300), 1.2), t)
    return d.low([(0, 4200), (1, 2400)])


@noise(.42, 'Small waves touch the bank')
def seat_lap():
    d = Din(2.2); r = random.Random(131)
    for at, k in ((.02, 1.0), (.74, .72), (1.36, .5)): d.add(Din(.8).hiss([(0, 0), (.10, .34 * k), (.32, .16 * k), (.75, 0)], 'pink', seed=int(132 + at * 10)).band([(0, 560), (.12, 1300), (.7, 480)], .7), at)
    for i in range(22): t = .06 + r.random() * 1.8; d.add(Din(.09).tone('sine', [(0, r.uniform(380, 760)), (.05, r.uniform(820, 1500))], fall(r.uniform(.05, .15) * (1 - t / 2.5), .003, .028)), t)
    return d.low([(0, 3400), (2.1, 1500)])


@noise(.42, 'A laugh that is no more than a breath')
def seat_laugh():
    d = Din(.80)
    for at, k in ((.02, .9), (.17, .7), (.33, .42)): d.add(Din(.22).hiss([(0, 0), (.018, .46 * k), (.07, .18 * k), (.18, 0)], 'pink', seed=int(150 + at * 100)).band([(0, 1500), (.05, 2500), (.18, 1300)], 1.5).tone('sine', [(0, 610), (.05, 720), (.14, 560)], fall(.09 * k, .010, .05)), at)
    return d.low(5200)


@noise(.42, 'A line is drawn in the sand')
def seat_sand():
    d = Din(1.1).hiss([(0, 0), (.05, .30), (.30, .38), (.62, .26), (.86, .34), (1.05, 0)], 'pink', seed=161).band([(0, 2600), (.3, 3400), (.7, 2700), (1.05, 2100)], .9); r = random.Random(162)
    for i in range(48): t = .03 + r.random() * .98; d.add(Din(.03).hiss(fall(r.uniform(.05, .20), .0008, r.uniform(.003, .009)), seed=163 + i).band(r.uniform(2800, 5600), 1.6), t)
    return d.low(6800)


@noise(.42, 'A sheet of paper is pushed over boards')
def seat_slide():
    d = Din(1.1).hiss([(0, 0), (.06, .26), (.40, .40), (.80, .20), (1.05, 0)], 'pink', seed=171).band([(0, 2200), (.4, 3300), (1.0, 1800)], .8).add(Din(.2).hiss(fall(.24, .002, .05), 'pink', seed=172).band(3600, 1.0), .92)
    for i, t in enumerate((.22, .55, .83)): d.add(Din(.06).hiss(fall(.17, .001, .016), 'brown', seed=173 + i).band(820, 1.2), t)                # the gaps between the boards
    return d


@noise(.46, 'A soft book is closed and laid down')
def seat_book():
    d = Din(.75).hiss([(0, 0), (.05, .22), (.16, .10), (.24, 0)], 'pink', seed=181).band(2400, .8); d.add(knock(.44, 148, .10, 182, dark=820), .22); d.add(Din(.3).hiss(fall(.42, .002, .06), 'brown', seed=183).low(900), .22)
    return d.add(Din(.2).tone('sine', [(0, 1240), (.1, 1230)], fall(.05, .001, .05)), .30)


@noise(.50, 'Soup boils over on to a hot stove')
def seat_boil():
    d = Din(2.2).hiss([(0, 0), (.30, .10), (.62, .56), (.95, .34), (1.4, .20), (2.15, 0)], 'pink', seed=191).band([(0, 1200), (.6, 4200), (1.2, 3500), (2.1, 2400)], .6); r = random.Random(192)
    for i in range(30): t = .02 + r.random() * 1.3; d.add(Din(.10).tone('sine', [(0, r.uniform(180, 330)), (.05, r.uniform(420, 780))], fall(r.uniform(.10, .26), .004, .03)), t)
    for i in range(40): t = .60 + r.random() * 1.2; d.add(Din(.03).hiss(fall(r.uniform(.08, .26), .0006, .006), seed=193 + i).band(r.uniform(3200, 6400), 1.4), t)
    d.tone('tri', [(.4, 92), (1.4, 84)], [(0, 0), (.45, .10), (1.3, .05), (1.5, 0)], wobble=8, often=11); return d.low([(0, 5200), (2.1, 3600)])


if __name__ == '__main__':
    for name in sys.argv[1:] or ALL:
        f, loud, what = ALL[name]; d = f(); d.level(.8, 40, 8500); d.save(str(HOME / (name + '.wav')), half=True)
        import wave
        with wave.open(str(HOME / (name + '.wav'))) as w: long = w.getnframes() / w.getframerate()
        print(f'{name},noise,{loud:.2f},{long:.4f},{what}')
