"""Every short noise of the game and everything that goes on in the background, made out of tones and hiss. Nothing is a recording, and
nobody speaks: the beasts are throats of saw waves, the birds are whistled sines, the sea is brown noise that breathes.
"""
import math, random
from chip import Din, Mix, RATE, C, buf

NOISES, LOOPS, LEVEL = {}, {}, {}


def noise(level=.6):
    def put(f): NOISES[f.__name__] = f; LEVEL[f.__name__] = level; return f
    return put


def loop(level=.3):
    def put(f): LOOPS[f.__name__] = f; LEVEL[f.__name__] = level; return f
    return put


def fall(p, a, d, at=0.0, n=9, deep=6.0): return ([(0, 0)] if at > 0 else []) + [(at, 0), (at + a, p)] + [(at + a + d * i / n, p * math.exp(-deep * i / n)) for i in range(1, n)] + [(at + a + d, 0)]
def flat(p, a, hold, r, at=0.0): return ([(0, 0)] if at > 0 else []) + [(at, 0), (at + a, p), (at + a + hold, p), (at + a + hold + r, 0)]
def key(name): return 440 * 2 ** ((('C C# D D# E F F# G G# A A# B'.split().index(name[:-1]) + 12 * int(name[-1]) + 12) - 69) / 12)


def ping(d, f, p, long, at=0.0, parts=((1, 1), (2.76, .35), (5.4, .14))):
    """A small bell."""
    for r, g in parts:
        if f * r < 15000: d.tone('sine', f * r, fall(p * g, .001, long / math.sqrt(r), at))
    return d


# ---- windows, words and money ---------------------------------------------------------------------------------------------------------
@noise(.34)
def blip(): return Din(.05).tone('pulse', [(0, 660), (.03, 620)], fall(.5, .002, .034), duty=.25).tone('tri', 660, fall(.5, .002, .040)).low(3600)
@noise(.36)
def press(): return Din(.09).tone('pulse', [(0, 740), (.022, 740), (.023, 988), (.08, 988)], fall(.5, .002, .075, deep=4), duty=.5).tone('tri', [(0, 740), (.022, 740), (.023, 988)], fall(.5, .002, .08)).hiss(fall(.35, .0005, .006), seed=3).low(4200)
@noise(.26)
def tick(): return Din(.03).tone('tri', [(0, 1500), (.02, 1100)], fall(.6, .001, .018)).hiss(fall(.3, .0005, .006), seed=5).low(5200)
@noise(.32)
def window_open():
    d = Din(.22)
    for i, n in enumerate(('G4', 'C5', 'E5')): d.tone('pulse', key(n), fall(.42, .003, .11, i * .035), duty=.25).tone('tri', key(n), fall(.42, .003, .12, i * .035))
    return d.low(3400)
@noise(.30)
def window_close():
    d = Din(.2)
    for i, n in enumerate(('E5', 'B4')): d.tone('pulse', key(n), fall(.42, .003, .10, i * .04), duty=.25).tone('tri', key(n), fall(.42, .003, .11, i * .04))
    return d.low(3000)
@noise(.34)
def deny():
    d = Din(.2)
    for i in (0, 1): d.tone('pulse', 175 - 20 * i, flat(.5, .004, .05, .02, i * .085), duty=.5)
    return d.low(1300)
@noise(.40)
def coins_in():
    d = Din(.55)
    for t, f, p in ((0, 1661, .5), (.05, 2217, .6), (.085, 1865, .35), (.13, 2489, .55)): ping(d, f, p, .32, t, ((1, 1), (1.51, .5), (2.72, .3)))
    return d.low(7000)
@noise(.36)
def coins_out():
    d = Din(.42)
    for t, f, p in ((0, 1976, .5), (.06, 1480, .5), (.11, 1319, .4)): ping(d, f, p, .20, t, ((1, 1), (1.51, .5), (2.72, .25)))
    return d.add(d.new().hiss(fall(.35, .01, .10, .12), seed=9).band(1500, .8)).low(6000)
@noise(.36)
def paper():
    d = Din(.36); r = random.Random(3)
    d.hiss([(0, 0)] + [(.01 + i * .012, r.uniform(.05, .8) * math.exp(-i * .06)) for i in range(26)] + [(.34, 0)], seed=4); return d.band([(0, 3200), (.2, 4600), (.35, 3000)], .8)
@noise(.60)
def stamp(): return Din(.3).tone('sine', [(0, 150), (.05, 72)], fall(1, .001, .13)).hiss(fall(.5, .0005, .03), seed=6).low(1700).add(Din(.12).hiss(fall(.3, .002, .06), seed=8).band(2400, .8), .02)
@noise(.32)
def note():
    d = Din(.75); ping(d, key('E6'), .5, .38); return ping(d, key('B6'), .5, .5, .09).low(7000)
@noise(.42)
def sold():
    d = Din(.8)
    for i, n in enumerate(('G5', 'B5', 'D6', 'G6')): ping(d, key(n), .4, .34, i * .055, ((1, 1), (2, .3), (3.01, .12)))
    return d.low(7000)
@noise(.40)
def gift():
    d = Din(1.0)
    for i, n in enumerate(('C5', 'E5', 'G5', 'C6', 'E6')): d.tone('pulse', key(n), fall(.3, .004, .24, i * .07), duty=.25).tone('tri', key(n), fall(.4, .004, .30, i * .07))
    return d.low(4600)


# ---- the light of a new level: under its tune, in the same key --------------------------------------------------------------------------
def sprinkle(d, many, start, end, names, loud, seed, long=.34):
    """Little bells that come one after the other; between start and end they get rarer and softer."""
    dice = random.Random(seed)
    for i in range(many):
        w = (i / many) ** 1.35; ping(d, key(dice.choice(names)) * dice.uniform(.997, 1.003), loud * (1 - .8 * w) * dice.uniform(.6, 1), long, start + (end - start) * w + dice.uniform(0, .02), ((1, 1), (2.76, .22)))
    return d


@noise(.34)
def shine():
    """Light is drawn up out of the ground, bursts on .47, and glitter comes down."""
    d = Din(2.1).hiss([(0, 0), (.08, .08), (.44, .40), (.47, .24), (.60, .11), (1.1, .04), (1.9, 0)], seed=12).band([(0, 700), (.44, 4600), (.6, 6200), (1.9, 7000)], .9)
    d.tone('sine', [(0, 196), (.45, 784), (.47, 784)], [(0, 0), (.1, .10), (.42, .26), (.475, 0)], wobble=26, often=13).tone('tri', [(0, 392), (.45, 1568), (.47, 1568)], [(0, 0), (.12, .04), (.42, .12), (.475, 0)], wobble=26, often=13)
    for i, name in enumerate(('G5', 'B5', 'D6', 'G6', 'B6', 'D7', 'G7')): ping(d, key(name), .10 + .015 * i, .20, .03 + i * .062, ((1, 1), (2.76, .2)))
    d.add(thump(.5, 116, 46, .62, 9, 420), .47).add(Din(.7).hiss([(0, 0), (.02, .32), (.16, .12), (.62, 0)], 'pink', seed=5).band([(0, 3000), (.5, 900)], .6), .47)
    return sprinkle(d, 26, .52, 1.75, ('G6', 'B6', 'D7', 'G7', 'A6', 'E7'), .24, 7)


@noise(.24)
def twinkle():
    """The same in small, for a skill."""
    d = Din(1.3).hiss([(0, 0), (.1, .04), (.33, .16), (.4, .08), (1.1, 0)], seed=12).band([(0, 900), (.34, 4600), (1.1, 6400)], 1.0)
    for i, name in enumerate(('D6', 'G6', 'B6', 'D7')): ping(d, key(name), .16, .22, .02 + i * .085, ((1, 1), (2.76, .2)))
    return sprinkle(d, 12, .38, 1.0, ('G6', 'B6', 'D7', 'E7'), .24, 11, .28)


# ---- doors, stairs and things to pick up ---------------------------------------------------------------------------------------------------
@noise(.46)
def door():
    d = Din(.42).tone('saw', [(0, 210), (.10, 260), (.2, 190)], flat(.16, .02, .12, .08)).ring([(0, 34), (.2, 58)], .8).band(900, .9)
    return d.add(Din(.2).tone('sine', [(0, 130), (.05, 82)], fall(.9, .001, .12)).hiss(fall(.4, .0005, .025), seed=2).low(1500), .2)
@noise(.40)
def shop_bell():
    d = Din(1.3)
    for t, p in ((0, .6), (.11, .4), (.2, .25)): ping(d, 1760, p, .8, t, ((1, 1), (2.41, .45), (4.1, .2)))
    return d.low(7500)
@noise(.42)
def stairs():
    d = Din(.7)
    for i, n in enumerate(('A4', 'F4', 'D4', 'A3')): d.tone('tri', key(n), fall(.6, .004, .12, i * .13)).add(Din(.06).hiss(fall(.35, .001, .03), seed=i + 2).low(900), i * .13)
    return d.low(2600)
@noise(.60)
def gate():
    d = Din(1.5).hiss([(0, 0), (.08, .7), (.9, .8), (1.0, .2), (1.3, 0)], 'brown', seed=5).ring(23, .55).low([(0, 340), (.9, 620), (1.4, 200)])
    return d.add(Din(.5).tone('sine', [(0, 95), (.1, 46)], fall(1.0, .002, .32)).hiss(fall(.5, .001, .08), 'brown', seed=9).low(700), 1.0)
@noise(.46)
def chest():
    d = Din(1.25).tone('saw', [(0, 170), (.16, 290), (.26, 240)], flat(.15, .03, .14, .08)).ring([(0, 26), (.25, 52)], .8).band(1000, .9)
    for i, n in enumerate(('D5', 'G5', 'B5', 'D6', 'G6')): d.tone('pulse', key(n), fall(.18, .003, .20, .28 + i * .06), duty=.25).tone('tri', key(n), fall(.34, .003, .34, .28 + i * .06))
    return d.low(5600)
@noise(.36)
def pickup(): return Din(.16).tone('pulse', [(0, 587), (.045, 587), (.046, 880), (.15, 880)], fall(.5, .003, .13, deep=4), duty=.25).tone('tri', [(0, 587), (.045, 587), (.046, 880)], fall(.5, .003, .14)).low(4000)
@noise(.50)
def trap():
    d = Din(.4).hiss(fall(.6, .001, .07), seed=4).band([(0, 5200), (.08, 2800)], 1.2)
    return d.add(ping(Din(.35), 1245, .4, .25, 0, ((1, 1), (1.47, .7), (2.09, .5), (3.3, .3)))).low(7000)
@noise(.42)
def warp(): return Din(.9).tone('tri', [(0, 220), (.45, 880), (.85, 1320)], flat(.4, .12, .4, .3), wobble=60, often=9).tone('sine', [(0, 330), (.45, 1320), (.85, 1980)], flat(.25, .12, .4, .3), wobble=60, often=7).add(Din(.9).hiss(flat(.25, .3, .2, .35), 'pink', seed=3).band([(0, 500), (.8, 3200)], 1.4)).low(5000)


# ---- work in the fields ----------------------------------------------------------------------------------------------------------------------
@noise(.52)
def hoe(): return Din(.24).tone('sine', [(0, 170), (.05, 80)], fall(.8, .001, .09)).hiss(fall(.6, .001, .05), 'pink', seed=3).low(1500).add(Din(.2).hiss(fall(.35, .02, .12), 'pink', seed=7).band(2300, .7), .03)
@noise(.42)
def sickle(): return Din(.22).hiss([(0, 0), (.06, .6), (.13, .25), (.2, 0)], seed=8).band([(0, 1800), (.08, 5200), (.18, 3000)], 1.1)
@noise(.50)
def chop(): return Din(.3).tone('tri', [(0, 330), (.03, 190)], fall(.8, .0008, .07)).tone('sine', 118, fall(.6, .001, .12)).hiss(fall(.6, .0005, .02), seed=2).low(2600)
@noise(.50)
def mine():
    d = Din(.42).tone('tri', [(0, 900), (.01, 520)], fall(.5, .0005, .05)).hiss(fall(.6, .0004, .02), seed=9)
    ping(d, 1870, .42, .16, 0, ((1, 1), (1.42, .7), (2.17, .4), (3.6, .2)))
    for t, p in ((.09, .22), (.15, .16), (.24, .10)): d.add(Din(.05).hiss(fall(p * 2, .0006, .02), seed=int(t * 100)).band(2300, 1.3), t)
    return d.low(5600)
@noise(.40)
def pour():
    d = Din(1.0).hiss(flat(.5, .1, .6, .25), 'pink', seed=6).band([(0, 1500), (.5, 2300), (.95, 1700)], .7); r = random.Random(5)
    for i in range(16): f = r.uniform(520, 1250); d.tone('sine', [(0, f), (1, f * 1.5)], fall(.16, .004, .045, .08 + i * .048 + r.uniform(0, .02)))
    return d.low(5200)
@noise(.40)
def sow():
    d = Din(.42)
    for i in range(3): d.add(Din(.09).hiss(fall(.6, .002, .05), 'pink', seed=i + 3).tone('sine', [(0, 160), (.04, 100)], fall(.5, .002, .05)).low(1300), i * .12)
    return d
@noise(.42)
def harvest(): return Din(.36).tone('sine', [(0, 260), (.05, 620), (.09, 780)], fall(.8, .003, .09)).hiss(fall(.3, .001, .05), seed=4).low(3600).add(ping(Din(.28), key('D6'), .30, .22), .08)
@noise(.40)
def eat():
    d = Din(.42)
    for i in range(3): d.add(Din(.1).hiss(fall(.8, .002, .045), 'pink', seed=11 + i).band(1250 - 160 * i, .9), i * .115)
    return d
@noise(.44)
def cast(): return Din(.5).hiss([(0, 0), (.1, .5), (.2, .12), (.45, 0)], seed=6).band([(0, 900), (.12, 3400), (.4, 1500)], 1.3).add(Din(.35).hiss(flat(.16, .02, .2, .1), seed=4).ring(46, 1).band(2600, 1.4), .12)
@noise(.48)
def plop(): return Din(.34).tone('sine', [(0, 760), (.05, 260), (.09, 420), (.16, 300)], fall(.8, .002, .15)).hiss(fall(.22, .004, .12), 'pink', seed=3).low(2600)
@noise(.50)
def bite():
    d = Din(.4)
    for i in range(3): d.tone('pulse', 988, fall(.35, .002, .05, i * .075), duty=.25).tone('tri', 988, fall(.4, .002, .06, i * .075))
    return d.add(Din(.3).hiss(fall(.35, .01, .2), 'pink', seed=8).band(1500, .7), .05).low(4200)
@noise(.36)
def reel():
    d = Din(.36)
    for i in range(9): d.add(Din(.02).hiss(fall(.8, .0004, .008), seed=i + 1).band(2700, 1.6), i * .036)
    return d
@noise(.52)
def splash(): return Din(.8).hiss([(0, 0), (.02, .8), (.12, .5), (.4, .16), (.75, 0)], 'pink', seed=9).band([(0, 2600), (.2, 1500), (.7, 900)], .55).tone('sine', [(0, 340), (.1, 150)], fall(.4, .003, .14)).low(4800)
@noise(.40)
def lost(): return Din(.5).tone('tri', [(0, 523), (.16, 494), (.17, 415), (.42, 330)], fall(.7, .005, .44, deep=3.2)).tone('pulse', [(0, 523), (.16, 494), (.17, 415), (.42, 330)], fall(.2, .005, .4), duty=.5).low(2600)
@noise(.42)
def drink():
    d = Din(.62)
    for i in range(3): d.add(Din(.16).tone('sine', [(0, 300 - 30 * i), (.06, 620 - 50 * i), (.12, 380)], fall(.8, .012, .11, deep=4)).hiss(fall(.12, .01, .08), 'pink', seed=i + 4).low(1700), i * .19)
    return d
@noise(.42)
def swap():
    d = Din(.5).add(swish(.26, 900, 4200, .5, 5))
    for i, k in enumerate(('E5', 'B5', 'E6')): d.tone('pulse', key(k), fall(.22, .003, .16, .06 + i * .05), duty=.25).tone('tri', key(k), fall(.3, .003, .2, .06 + i * .05))
    return d.low(5200)
@noise(.44)
def set_down(): return Din(.24).tone('sine', [(0, 190), (.05, 92)], fall(.9, .001, .11)).tone('tri', 260, fall(.35, .0008, .05)).hiss(fall(.35, .0006, .02), seed=8).low(1900)
@noise(.56)
def anvil(): return ping(Din(.9), 932, .7, .55, 0, ((1, 1), (2.32, .6), (3.77, .4), (5.9, .2))).hiss(fall(.4, .0005, .012), seed=2).low(6500)
@noise(.56)
def hammer(): return Din(.2).tone('tri', [(0, 420), (.02, 240)], fall(.8, .0006, .06)).hiss(fall(.7, .0004, .015), seed=7).low(3200)
@noise(.40)
def bubbles():
    d = Din(.8); r = random.Random(8)
    for i in range(9): f = r.uniform(300, 720); d.tone('sine', [(0, f), (.8, f * 2.2)], fall(.5, .006, .07, i * .075 + r.uniform(0, .03)))
    return d.low(2600)


@noise(.55)
def heart():
    """A strong beat, and a weak one a quarter of a second after it."""
    return Din(.62).add(thump(.26, 124, 54, .9, 2, 420)).add(thump(.22, 112, 50, .55, 3, 380), .253).tone('tri', [(0, 196), (.07, 110)], fall(.3, .003, .12)).tone('tri', [(0, 175), (.253, 175), (.32, 98)], fall(.18, .003, .11, .253)).low(900)


# ---- feet: just loud enough to be missed when they stop ------------------------------------------------------------------------------------------
@noise(.13)
def step_grass(): return Din(.12).hiss(fall(.6, .008, .06), 'pink', seed=21).band(1700, .6).add(Din(.1).tone('sine', [(0, 128), (.05, 74)], fall(.55, .003, .07)).low(420))
@noise(.13)
def step_sand(): return Din(.15).hiss(flat(.5, .014, .03, .08), 'pink', seed=22).band([(0, 2600), (.1, 1500)], .6).add(Din(.1).tone('sine', [(0, 104), (.05, 66)], fall(.4, .004, .07)).low(340))
@noise(.15)
def step_wood(): return Din(.13).tone('tri', [(0, 236), (.02, 164)], fall(.7, .001, .055)).tone('sine', [(0, 122), (.04, 96)], fall(.6, .001, .09)).hiss(fall(.3, .0006, .012), seed=23).low(1500)
@noise(.13)
def step_stone(): return Din(.09).tone('tri', [(0, 470), (.012, 300)], fall(.5, .0006, .034)).hiss(fall(.6, .0005, .02), seed=24).tone('sine', 140, fall(.35, .001, .05)).low(2500)
@noise(.15)
def step_snow():
    d = Din(.17)
    for i in range(5): d.hiss(fall(.5 - .06 * i, .002, .03, .004 + i * .022), 'pink', seed=25 + i)
    return d.band(1250, .8).add(Din(.1).tone('sine', [(0, 110), (.05, 70)], fall(.4, .004, .07)).low(400))


# ---- fights: what the heroes do ------------------------------------------------------------------------------------------------------------------
def swish(long, low, high, p=.6, seed=3, q=1.0): return Din(long).hiss([(0, 0), (long * .42, p), (long * .7, p * .4), (long, 0)], seed=seed).band([(0, low), (long * .45, high), (long, low * 1.2)], q)
def thump(long=.22, f=130, to=58, p=.9, seed=2, roof=1500): return Din(long).tone('sine', [(0, f), (long * .3, to)], fall(p, .001, long * .8)).hiss(fall(p * .6, .0006, .03), seed=seed).low(roof)


@noise(.42)
def swing_HR000(): return swish(.20, 900, 3200)
@noise(.46)
def swing_HR001(): return swish(.26, 500, 2100, .7).add(Din(.26).hiss(flat(.16, .05, .1, .1), 'chip', 4200, 5).low(1800))
@noise(.44)
def swing_HR002(): return Din(.3).strum(330, .16, .7, .8, 4).add(swish(.2, 1600, 4600, .35), .03).low(5200)
@noise(.40)
def swing_HR003():
    d = Din(.42)
    for i, n in enumerate(('E5', 'A5', 'C#6', 'E6')): d.tone('tri', key(n), fall(.42, .004, .16, i * .04)).tone('sine', 2 * key(n), fall(.14, .004, .12, i * .04))
    return d.low(6000)
@noise(.42)
def swing_HR004(): return swish(.28, 700, 2600, .5).add(ping(Din(.45), key('A5'), .32, .35, .06, ((1, 1), (2, .5), (3, .25))))
@noise(.40)
def swing_HR005(): return Din(.24).add(swish(.10, 2200, 6400, .6, 4)).add(swish(.10, 2600, 7000, .6, 6), .085)
@noise(.48)
def swing_HR006(): return Din(.42).hiss([(0, 0), (.08, .7), (.2, .5), (.4, 0)], 'brown', seed=6).low([(0, 500), (.12, 1800), (.4, 400)]).add(swish(.3, 400, 1500, .4, 9))
@noise(.56)
def hit_HR000(): return Din(.34).add(thump(.18, 170, 80, .7)).add(ping(Din(.32), 1568, .42, .26, 0, ((1, 1), (1.51, .6), (2.72, .3)))).low(6000)
@noise(.62)
def hit_HR001(): return Din(.34).add(thump(.26, 140, 52, 1.0, 5, 1300)).add(Din(.3).hiss(fall(.4, .004, .2), 'chip', [(0, 5200), (.25, 900)], 3).low(2200))
@noise(.56)
def hit_HR002(): return Din(.24).tone('tri', [(0, 420), (.02, 210)], fall(.8, .0006, .06)).hiss(fall(.7, .0005, .018), seed=6).low(3000).add(thump(.14, 150, 80, .5))
@noise(.52)
def hit_HR003():
    d = Din(.5).tone('sine', [(0, 1400), (.1, 380)], fall(.6, .002, .16)).hiss(fall(.3, .002, .12), 'pink', seed=5).low(4200)
    for i, n in enumerate(('E6', 'B6', 'G#6')): ping(d, key(n), .2, .24, .03 + i * .045)
    return d
@noise(.58)
def hit_HR004(): return Din(.7).add(thump(.2, 150, 66, .8)).add(ping(Din(.68), key('E5'), .42, .55, 0, ((1, 1), (2, .55), (3, .3), (4.2, .16)))).low(5600)
@noise(.54)
def hit_HR005(): return Din(.26).add(Din(.1).hiss(fall(.8, .0006, .03), seed=3).band(3400, 1.1)).add(Din(.12).hiss(fall(.8, .0006, .035), seed=7).band(2700, 1.1), .055).add(thump(.12, 190, 100, .45)).low(6000)
@noise(.64)
def hit_HR006(): return Din(.5).add(thump(.3, 120, 44, 1.0, 4, 1100)).add(Din(.48).hiss([(0, 0), (.03, .6), (.2, .3), (.46, 0)], 'brown', seed=8).low([(0, 2200), (.4, 500)])).add(Din(.4).tone('saw', [(0, 120), (.3, 70)], fall(.25, .01, .3)).ring(31, .6).low(900))
@noise(.66)
def great(): return Din(.8).add(thump(.5, 110, 36, 1.0, 3, 900)).add(Din(.7).hiss(fall(.45, .004, .6), 'brown', seed=4).low([(0, 1500), (.6, 240)])).tone('tri', [(0, 330), (.08, 160)], fall(.4, .002, .12)).low(3000)
@noise(.62)
def hurt(): return Din(.26).tone('pulse', [(0, 330), (.05, 220), (.2, 147)], fall(.42, .002, .2, deep=4), duty=.5).tone('tri', [(0, 330), (.05, 220), (.2, 147)], fall(.5, .002, .22)).hiss(fall(.3, .0006, .03), seed=5).low(2000)


# ---- fights: what the beasts say to it ------------------------------------------------------------------------------------------------------------
def throat(long, f, a, bands, rough=0.0, often=30, breath=0.0, wave='saw', seed=3, roof=3000, duty=.35):
    """A beast's voice: a buzz, shaken by its own weight, in a mouth that opens and shuts. bands: (line of the place, how sharp, how strong)."""
    raw = Din(long).tone(wave, f, a, duty=duty, wobble=18, often=7)
    if breath: raw.hiss([(t, v * breath) for t, v in a], 'pink', seed=seed)
    if rough: raw.ring(often, rough)
    out = Din(long)
    for place, sharp, strong in bands:
        b = Din(long).add(raw).band(place, sharp); out.add(b, 0, strong)
    return out.press(1.3).low(roof)


@noise(.50)
def ouch_MS001(): return Din(.2).tone('sine', [(0, 420), (.05, 210), (.1, 330), (.18, 170)], fall(.8, .003, .16)).hiss(fall(.25, .002, .06), 'pink', seed=3).low(1600)
@noise(.48)
def ouch_MS002(): return throat(.2, [(0, 420), (.05, 560), (.18, 300)], fall(1, .005, .18, deep=4), ((900, 2, 1), (2100, 3, .5)), .3, 38, .1, 'pulse', 4)
@noise(.50)
def ouch_MS003(): return throat(.24, [(0, 480), (.05, 700), (.2, 360)], fall(1, .006, .2, deep=4), ((850, 1.6, 1), (1700, 2, .4)), .35, 34, .15)
@noise(.48)
def ouch_MS004():
    d = Din(.26); r = random.Random(4)
    for i in range(5): f = r.uniform(900, 1500); d.tone('tri', [(0, f), (.3, f * .8)], fall(.6, .0008, .035, i * .032)); d.add(Din(.02).hiss(fall(.4, .0004, .008), seed=i + 2).band(2600, 1.2), i * .032)
    return d.low(3800)
@noise(.54)
def ouch_MS005(): return throat(.26, [(0, 150), (.06, 190), (.24, 100)], fall(1, .006, .24, deep=4), ((520, 1.6, 1), (1200, 2.4, .4)), .5, 28, .2)
@noise(.48)
def ouch_MS006(): return ping(Din(.4), 1175, .5, .3, 0, ((1, 1), (1.62, .7), (2.44, .5), (3.9, .25))).hiss(fall(.5, .0006, .04), 'brown', seed=5).low(5000)
@noise(.46)
def ouch_MS007(): return Din(.36).tone('tri', [(0, 392), (.1, 466), (.34, 277)], fall(.6, .02, .32, deep=3.5), wobble=70, often=13).tone('sine', [(0, 397), (.1, 474), (.34, 283)], fall(.4, .02, .32, deep=3.5)).hiss(fall(.2, .02, .2), 'pink', seed=4).low(2000)
@noise(.52)
def gone_MS001():
    d = Din(.55); r = random.Random(6)
    for i in range(7): f = r.uniform(240, 520); d.tone('sine', [(0, f), (.55, f * 1.9)], fall(.6 * .9 ** i, .004, .07, i * .05))
    return d.hiss(fall(.3, .003, .2), 'pink', seed=7).low(1800)
@noise(.50)
def gone_MS002(): return throat(.5, [(0, 520), (.1, 640), (.45, 210)], fall(1, .008, .46, deep=3.4), ((950, 2, 1), (2200, 3, .4)), .35, 30, .12, 'pulse', 5)
@noise(.52)
def gone_MS003(): return throat(.6, [(0, 620), (.12, 820), (.55, 300)], fall(1, .01, .55, deep=3.4), ((800, 1.8, 1), (1600, 2, .4)), .2, 26, .2)
@noise(.50)
def gone_MS004():
    d = Din(.8); r = random.Random(9); t = 0.0
    for i in range(14): f = r.uniform(700, 1500) * (1 - i * .03); d.tone('tri', [(0, f), (.8, f * .8)], fall(.55 * .92 ** i, .0008, .04, t)); d.add(Din(.02).hiss(fall(.35, .0004, .01), seed=i + 2).band(2300, 1.2), t); t += .03 + i * .0042
    return d.low(3600)
@noise(.56)
def gone_MS005(): return throat(.75, [(0, 170), (.15, 200), (.7, 62)], fall(1, .01, .7, deep=3.2), ((480, 1.5, 1), (1050, 2.4, .35)), .5, 24, .25).add(thump(.3, 100, 44, .7), .42)
@noise(.52)
def gone_MS006():
    d = Din(.9).hiss(fall(.5, .002, .5), 'brown', seed=8).ring(19, .4).low(1600); r = random.Random(3)
    for i in range(6): ping(d, r.uniform(900, 2400), .26, .3, i * .055, ((1, 1), (1.62, .5), (2.44, .3)))
    return d.low(5200)
@noise(.48)
def gone_MS007(): return Din(1.0).tone('tri', [(0, 440), (.2, 523), (.95, 175)], [(0, 0), (.06, .55), (.5, .35), (1, 0)], wobble=80, often=8).tone('sine', [(0, 446), (.2, 532), (.95, 180)], [(0, 0), (.06, .4), (.5, .3), (1, 0)]).add(Din(1.0).hiss([(0, 0), (.2, .2), (1, 0)], 'pink', seed=4).band([(0, 1800), (1, 500)], 1.2)).low(2000)
@noise(.40)
def puff(): return Din(.4).hiss([(0, 0), (.02, .6), (.12, .3), (.38, 0)], 'pink', seed=6).band([(0, 1700), (.3, 600)], .6)
@noise(.60)
def ouch_boss(): return Din(.34).add(thump(.24, 120, 50, .8)).add(throat(.32, [(0, 105), (.08, 130), (.3, 74)], fall(.9, .008, .3, deep=4), ((430, 1.4, 1), (980, 2, .4)), .55, 25, .25))


# ---- fifteen throats ---------------------------------------------------------------------------------------------------------------------------------
@noise(.80)
def roar_SLIME_KING():
    d = Din(1.9).tone('tri', [(0, 80), (.35, 150), (1.0, 110), (1.7, 58)], flat(.7, .12, 1.0, .6), wobble=240, often=5.5).tone('sine', [(0, 160), (.35, 300), (1.0, 220), (1.7, 110)], flat(.4, .12, 1.0, .6), wobble=240, often=5.5).ring(9, .35); r = random.Random(2)
    for i in range(16): f = r.uniform(190, 460); d.tone('sine', [(0, f), (1.9, f * 2.4)], fall(.28, .006, .09, .1 + i * .095 + r.uniform(0, .04)))
    return d.press(1.2).low(1500)
@noise(.74)
def roar_GOBLIN_CHIEF(): return throat(1.5, [(0, 210), (.2, 350), (.6, 300), (.75, 390), (1.4, 170)], flat(1, .05, .95, .45), (([(0, 700), (.3, 1150), (1.4, 650)], 1.8, 1), (2300, 3, .45)), .4, 33, .15, 'pulse', 6, 3400)
@noise(.74)
def roar_ALPHA_WOLF(): return throat(2.3, [(0, 196), (.45, 415), (1.3, 440), (1.7, 392), (2.25, 262)], flat(1, .18, 1.35, .7), (([(0, 420), (.5, 760), (2.2, 460)], 1.7, 1), (1500, 2.4, .22)), .08, 27, .12, 'tri', 5, 2600)
@noise(.74)
def roar_SKELETON_LORD():
    d = throat(1.9, [(0, 98), (.4, 131), (1.2, 110), (1.8, 73)], flat(.8, .2, 1.0, .65), (([(0, 380), (.6, 700), (1.8, 360)], 2.2, 1), (1900, 3, .25)), .3, 21, .5); r = random.Random(7)
    for i in range(22): f = r.uniform(800, 1500); d.tone('tri', [(0, f), (1.9, f * .8)], fall(.30, .0008, .04, .05 + i * .075 * (1 - i * .012)))
    return d.low(3600)
@noise(.82)
def roar_ORC_WARLORD(): return throat(1.9, [(0, 82), (.25, 139), (1.0, 123), (1.8, 62)], flat(1, .06, 1.2, .6), (([(0, 380), (.35, 720), (1.8, 340)], 1.4, 1), (1250, 2.2, .45), (2500, 3, .15)), .55, 29, .35, roof=3200)
@noise(.78)
def roar_ELDER_ELEMENTAL():
    d = Din(2.1).hiss(flat(.9, .25, 1.1, .7), 'brown', seed=9).ring([(0, 17), (1, 29), (2, 12)], .7).low([(0, 300), (.7, 1100), (2, 240)]).tone('tri', [(0, 65), (.7, 98), (2, 49)], flat(.5, .2, 1.1, .7))
    for t, f in ((.15, 1175), (.42, 1480), (.7, 988), (1.05, 1318)): ping(d, f, .22, .7, t, ((1, 1), (1.62, .6), (2.44, .35)))
    return d.press(1.2).low(4600)
@noise(.72)
def roar_LICH():
    d = Din(2.1)
    for f, g in ((220, .3), (233, .28), (330, .2), (349, .16)): d.tone('tri', [(0, f * .9), (.7, f), (2, f * .8)], [(0, 0), (.9, g), (1.3, g), (2.1, 0)], wobble=26, often=4 + f / 100)
    return d.add(Din(2.1).hiss([(0, 0), (.95, .55), (1.1, .2), (2.0, 0)], 'pink', seed=6).band([(0, 700), (.95, 2600), (2, 900)], 1.6)).low(3400)
@noise(.76)
def roar_CURSED_ALPHA(): return throat(2.3, [(0, 165), (.4, 330), (1.2, 349), (2.2, 147)], flat(.8, .12, 1.4, .7), (([(0, 420), (.5, 820), (2.2, 420)], 1.6, 1), (1650, 2.4, .3)), .5, 31, .25).add(throat(2.3, [(0, 233), (.5, 466), (1.3, 494), (2.2, 208)], flat(.5, .3, 1.2, .7), ((700, 1.8, 1),), .1, 27, .1, 'tri'))
@noise(.72)
def roar_PHANTOM_KNIGHT():
    d = Din(2.0).tone('saw', [(0, 147), (.5, 196), (1.9, 110)], flat(.5, .3, .9, .7)).ring([(0, 311), (.6, 415), (1.9, 233)], .8).band([(0, 700), (.6, 1500), (1.9, 600)], .9)
    for t in (.0, .16, .30): d.add(ping(Din(.6), 622, .3, .4, 0, ((1, 1), (2.32, .6), (3.77, .4))), t)
    return d.add(Din(2.0).hiss([(0, 0), (.6, .3), (2, 0)], 'pink', seed=3).band(900, 1.0)).low(4000)
@noise(.86)
def roar_ABYSS_LORD(): return throat(2.5, [(0, 49), (.5, 73), (1.4, 65), (2.4, 37)], flat(1, .25, 1.4, .8), (([(0, 240), (.6, 560), (1.5, 380), (2.4, 220)], 1.4, 1), (980, 2.2, .5), (2100, 3, .15)), .6, 23, .45, roof=2800).tone('sine', [(0, 41), (.5, 55), (2.4, 31)], flat(.5, .3, 1.3, .8))
@noise(.74)
def roar_BS001():
    d = Din(1.8)
    for i, (f, l) in enumerate(((294, .22), (330, .22), (370, .24), (415, .75))): d.add(throat(l + .1, [(0, f * .8), (l * .3, f), (l, f * .6)], flat(1, .02, l * .5, l * .45), ((950, 1.8, 1), (2200, 3, .45)), .4, 34, .12, 'pulse', 3 + i, 3400), i * .23)
    return d
@noise(.84)
def roar_BS002(): return throat(2.1, [(0, 69), (.3, 110), (1.1, 98), (2.0, 52)], flat(1, .1, 1.3, .65), (([(0, 320), (.4, 640), (1.2, 480), (2, 280)], 1.3, 1), (1150, 2.2, .4)), .65, 19, .4)
@noise(.84)
def roar_BS003(): return throat(2.2, [(0, 98), (.3, 196), (1.1, 165), (2.1, 69)], flat(.9, .08, 1.4, .65), (([(0, 420), (.35, 980), (2.1, 380)], 1.3, 1), (1900, 2.2, .45)), .5, 36, .35, roof=3600).add(Din(2.2).hiss([(0, 0), (.5, .15), (1.0, .7), (1.5, .5), (2.2, 0)], 'brown', seed=5).low([(0, 500), (1.1, 2400), (2.1, 500)]))
@noise(.78)
def roar_BS004(): return Din(2.2).add(Din(1.3).hiss([(0, 0), (1.1, .8), (1.2, 0)], 'pink', seed=8).band([(0, 260), (1.1, 1900)], 1.8)).add(throat(1.2, [(0, 110), (.2, 82), (1.1, 41)], flat(1, .02, .5, .6), ((300, 1.3, 1), (760, 2, .4)), .5, 17, .3), 1.05).low(3000)
@noise(.86)
def roar_BS005():
    d = Din(2.4).hiss(flat(.9, .3, 1.3, .8), 'brown', seed=4).ring([(0, 11), (1, 19), (2.3, 9)], .6).low([(0, 220), (.8, 700), (2.3, 180)]).tone('tri', [(0, 55), (.6, 82), (2.3, 41)], flat(.7, .3, 1.2, .8)); r = random.Random(5)
    for i in range(12): d.add(thump(.16, r.uniform(120, 220), 60, .5, i + 2, 900), .1 + i * .16)
    return d.press(1.2)


@noise(.84)
def roar_APE():
    d = throat(1.9, [(0, 92), (.22, 165), (.7, 147), (1.1, 175), (1.8, 74)], flat(1, .06, 1.2, .6), (([(0, 360), (.3, 760), (1.0, 560), (1.8, 320)], 1.4, 1), (1200, 2.2, .45)), .55, 26, .35, roof=2800)
    for i in range(6): d.add(thump(.14, 150, 74, .55, i + 3, 700), .12 + i * .13)
    return d
@noise(.70)
def slam(): return Din(.9).add(thump(.7, 95, 30, 1.0, 5, 700)).add(Din(.85).hiss(fall(.6, .004, .8), 'brown', seed=6).low([(0, 1300), (.8, 180)]))
@noise(.74)
def crumble():
    d = Din(1.9).hiss([(0, 0), (.02, .9), (.5, .5), (1.8, 0)], 'brown', seed=7).low([(0, 1700), (1.6, 260)]); r = random.Random(11); t = 0
    for i in range(16): d.add(thump(.14, r.uniform(140, 380), 80, .55 * .93 ** i, i + 3, 1600), t); t += r.uniform(.04, .14)
    return d
@noise(.46)
def alarm():
    d = Din(2.6)
    for i in range(4): ping(d, 523, .5, 1.1, i * .55, ((1, 1), (2.0, .6), (2.76, .4), (4.1, .2)))
    return d.low(4800)


# ---- those who live here -----------------------------------------------------------------------------------------------------------------------------------
@noise(.42)
def hen():
    d = Din(.95)
    for i, t in enumerate((0, .16, .30)): d.add(throat(.12, [(0, 430), (.03, 520), (.11, 330)], fall(1, .006, .1, deep=4), ((1050, 2.2, 1), (2300, 3, .5)), .2, 40, .05, 'pulse', 3 + i), t)
    return d.add(throat(.42, [(0, 420), (.12, 760), (.2, 700), (.4, 440)], flat(1, .03, .2, .16), ((1150, 2, 1), (2400, 3, .5)), .25, 38, .05, 'pulse', 9), .46)
@noise(.50)
def cow(): return throat(1.7, [(0, 118), (.3, 156), (1.1, 147), (1.65, 98)], flat(1, .2, 1.0, .45), (([(0, 260), (.5, 560), (1.6, 300)], 1.8, 1), (900, 2.6, .25)), .12, 24, .06, roof=1900)
@noise(.44)
def sheep(): return throat(.9, [(0, 330), (.1, 392), (.85, 311)], flat(1, .05, .5, .3), ((900, 2, 1), (1900, 3, .5)), .55, 12.5, .06, 'pulse', 4, 3000)
@noise(.44)
def goat(): return throat(.8, [(0, 440), (.1, 494), (.75, 392)], flat(1, .04, .45, .28), ((1150, 2.2, 1), (2300, 3, .5)), .6, 16, .06, 'pulse', 5, 3200)
@noise(.46)
def pig():
    d = Din(.75)
    for i, t in enumerate((0, .34)): d.add(throat(.3, [(0, 160), (.09, 270), (.28, 130)], flat(1, .03, .12, .13), ((650, 1.8, 1), (1500, 2.6, .5)), .7, 31, .35, 'saw', 3 + i), t)
    return d
@noise(.44)
def horse(): return throat(1.4, [(0, 520), (.15, 880), (.7, 660), (1.3, 300)], flat(1, .05, .7, .6), ((1200, 1.6, 1), (2500, 3, .4)), .6, [(0, 15), (1.3, 10)], .2, 'saw', 6, 3400)
@noise(.48)
def buffalo(): return throat(1.5, [(0, 88), (.3, 117), (1.4, 73)], flat(1, .15, .85, .45), (([(0, 240), (.4, 480), (1.4, 260)], 1.7, 1), (820, 2.6, .25)), .3, 21, .1, roof=1700)
@noise(.40)
def cat(): return throat(.7, [(0, 520), (.2, 740), (.65, 440)], flat(1, .08, .3, .28), (([(0, 700), (.25, 1500), (.65, 800)], 2.4, 1), (2600, 3, .3)), 0, 20, .03, 'pulse', 3, 3600)
@noise(.42)
def yip():
    d = Din(.42)
    for i, t in enumerate((0, .2)): d.add(throat(.14, [(0, 420), (.035, 780), (.12, 400)], fall(1, .005, .12, deep=4), ((900, 1.8, 1), (1900, 2.6, .5)), .2, 36, .15, 'saw', 5 + i), t)
    return d
@noise(.38)
def duck():
    d = Din(.62)
    for i, (t, g) in enumerate(((0, 1), (.2, .85), (.38, .7))): d.add(throat(.17, [(0, 290), (.03, 330), (.15, 230)], fall(g, .008, .15, deep=3.6), ((900, 2.4, 1), (1900, 3, .6)), .35, 41, .1, 'pulse', 3 + i, 3000, .3), t)
    return d
@noise(.40)
def deer(): return throat(.6, [(0, 330), (.15, 523), (.55, 294)], flat(1, .05, .25, .28), ((820, 1.8, 1), (1700, 2.6, .3)), .15, 23, .12, 'tri', 6, 2600)
@noise(.26)
def bees(): return Din(1.2).tone('saw', [(0, 196), (.4, 233), (.8, 208), (1.2, 185)], flat(.5, .3, .4, .5), wobble=40, often=11).tone('saw', [(0, 201), (.5, 226), (1.2, 191)], flat(.4, .3, .4, .5)).band(700, .9).low(2200)
@noise(.40)
def rooster():
    d = Din(1.7); a = ((0, .14, 520, 620), (.18, .14, 620, 700), (.36, .22, 700, 880), (.62, .85, 830, 520))
    for t, l, f, g in a: d.add(throat(l + .06, [(0, f), (l * .3, g), (l, min(f, g) * .82)], flat(1, .02, l * .6, l * .35), ((1100, 1.8, 1), (2300, 2.6, .5)), .25, 34, .06, 'pulse', 3, 3400), t)
    return d
@noise(.40)
def seal():
    d = Din(1.1)
    for i, (t, l) in enumerate(((0, .22), (.30, .22), (.62, .34))): d.add(throat(l + .06, [(0, 185), (l * .3, 262), (l, 165)], flat(1, .02, l * .55, l * .4), ((560, 1.8, 1), (1250, 2.6, .5)), .45, 33, .2, 'saw', 3 + i, 2400), t)
    return d
@noise(.40)
def seal_low(): return throat(.9, [(0, 139), (.2, 185), (.8, 117)], flat(1, .08, .45, .3), ((480, 1.8, 1), (1050, 2.6, .4)), .5, 26, .2, 'saw', 8, 2000)
@noise(.30)
def gull():
    d = Din(1.7)
    for i, (t, l) in enumerate(((0, .34), (.42, .30), (.78, .26), (1.08, .40))): d.tone('tri', [(0, 1250), (t, 1250), (t + l * .25, 2050), (t + l, 1180)], flat(.5, .03, l * .4, l * .5, t), wobble=45, often=17).tone('pulse', [(0, 1250), (t, 1250), (t + l * .25, 2050), (t + l, 1180)], flat(.14, .03, l * .4, l * .5, t), duty=.3)
    return d.low(4200)
@noise(.28)
def gull_far():
    d = Din(1.2)
    for t, l in ((0, .42), (.55, .5)): d.tone('tri', [(0, 1500), (t, 1500), (t + l * .3, 1900), (t + l, 1300)], flat(.5, .06, l * .3, l * .55, t), wobble=30, often=12)
    return d.low(3000)
@noise(.24)
def bird_1():
    d = Din(.8)
    for i in range(4): d.tone('sine', [(0, 3100), (i * .15, 3100), (i * .15 + .06, 4150), (i * .15 + .1, 3500)], fall(.6, .01, .085, i * .15, deep=3))
    return d
@noise(.22)
def bird_2(): return Din(.9).tone('sine', [(0, 3730), (.22, 3700), (.30, 3140), (.75, 3100)], [(0, 0), (.03, .5), (.2, .45), (.25, .04), (.31, .5), (.6, .35), (.75, 0)], wobble=12, often=22)
@noise(.20)
def bird_3(): return Din(1.0).tone('sine', [(0, 4700), (.9, 3900)], flat(.6, .05, .6, .25)).ring(19, .95)
@noise(.30)
def bird_4():
    d = Din(1.1)
    for t, f in ((0, 784), (.36, 622)): d.tone('sine', [(0, f), (1.1, f)], flat(.6, .03, .13, .12, t)).tone('tri', [(0, f), (1.1, f)], flat(.12, .03, .13, .12, t))
    return d.add(Din(1.1).hiss(flat(.03, .03, .5, .2), 'pink').band(1200, 1)).low(2600)
@noise(.22)
def bird_5():
    d = Din(1.3); r = random.Random(12); t = 0.0
    while t < 1.1: f, g, l = r.uniform(2500, 4200), r.uniform(2500, 4400), r.uniform(.05, .13); d.tone('sine', [(0, f), (t, f), (t + l, g)], flat(.5, .01, l * .5, l * .4, t)); t += l + r.uniform(.02, .07)
    return d
@noise(.24)
def bird_6(): return Din(.7).tone('sine', [(0, 2650), (.12, 3500), (.2, 2900), (.34, 4100), (.6, 3300)], [(0, 0), (.03, .5), (.18, .2), (.3, .55), (.62, 0)], wobble=20, often=26)
@noise(.36)
def owl():
    d = Din(1.7)
    for t, l in ((0, .34), (.62, .14), (.84, .5)): d.tone('sine', [(0, 370), (t, 370), (t + l * .4, 392), (t + l, 349)], flat(.6, .06, l * .45, l * .4, t))
    return d.add(Din(1.7).hiss(flat(.05, .05, 1.2, .3), 'pink', seed=2).band(500, 1.2)).low(1200)
@noise(.30)
def frog(): return Din(.5).tone('saw', [(0, 260), (.4, 310)], flat(.6, .02, .3, .1)).ring(31, .9).band(900, 1.4)
@noise(.30)
def drip(): return Din(.5).tone('sine', [(0, 1250), (.03, 1900), (.07, 1700)], fall(.7, .002, .12)).stereo and Din(.5).tone('sine', [(0, 1250), (.03, 1900), (.07, 1700)], fall(.7, .002, .14)).tone('sine', [(0, 1900), (.5, 1700)], fall(.14, .01, .2, .16))
@noise(.30)
def drip_low(): return Din(.5).tone('sine', [(0, 720), (.03, 1150), (.08, 980)], fall(.7, .002, .16)).tone('sine', [(0, 1150), (.5, 980)], fall(.14, .01, .2, .18))


# ---- a wedding -------------------------------------------------------------------------------------------------------------------------------------------
@noise(.46)
def wedding_bells():
    d = Din(6.5)
    for i, k in enumerate('G5 E5 C5 G4 G5 E5 C5 G4 E5 G5 C5 G4'.split()): ping(d, key(k), .42 - .012 * i, 1.8, i * .36, ((1, 1), (.5, .35), (2.0, .55), (2.42, .35), (3.0, .3), (4.2, .16)))
    return d.low(5200)
@noise(.40)
def applause():
    d = Din(3.6); r = random.Random(17)
    for i in range(420): t = r.triangular(0, 3.4, .9); d.add(Din(.03).hiss(fall(r.uniform(.15, .6) * min(1, t * 3 + .2) * min(1, (3.6 - t) * .7), .0008, .014), seed=i + 1).band(r.uniform(900, 2100), 1.5), t)
    return d.low(4200)


# ---- the sky ---------------------------------------------------------------------------------------------------------------------------------------------------
@noise(.72)
def thunder(): return Din(4.2).hiss([(0, 0), (.02, .8), (.18, .35), (.3, .75), (.9, .4), (1.3, .55), (2.4, .22), (4.1, 0)], 'brown', seed=21).low([(0, 1500), (.4, 520), (2, 220), (4, 90)]).press(1.4)
@noise(.60)
def thunder_far(): return Din(4.6).hiss([(0, 0), (.5, .5), (1.0, .3), (1.7, .55), (2.6, .25), (4.5, 0)], 'brown', seed=27).low([(0, 260), (1.6, 340), (4, 90)]).press(1.3)


def round_(d, fade=2.0):
    """Its end is laid over its beginning, so that it can go round for ever."""
    k = int(fade * RATE); n = d.n - k; out = Din(n / RATE); o, s = out.o, d.o
    for i in range(min(n, out.n)): o[i] = s[i] if i >= k else s[i] * math.sin(i / k * math.pi / 2) + s[n + i] * math.cos(i / k * math.pi / 2)
    return out


def breathing(seconds, low, high, every, seed, power=1.0):
    """A line that rises and falls and is never twice the same."""
    r = random.Random(seed); t, p = 0.0, []
    while t < seconds + every: p.append((t, low + (high - low) * r.random() ** power)); t += every * r.uniform(.6, 1.4)
    return p


@loop(.29)
def mist_air(side):
    # Air spilling through a cool valley, with a slow moving hollow resonance.
    air = Din(22).hiss(breathing(22, .14, .45, 3.7, 430 + side), 'pink', seed=440 + side)
    air.band(breathing(22, 260, 510, 4.2, 450 + side), 1.8)
    veil = Din(22).hiss(breathing(22, .02, .12, 2.3, 460 + side), 'white', seed=470 + side)
    return round_(air.add(veil.band(1250, .8)).low(1850).high(115))

@loop(.68)
def flood_street(side):
    # Water moving along the cobbles, breaking in small surges at the kerb.
    rush = Din(18).hiss(breathing(18, .32, .9, 1.7, 510), 'brown', seed=520 + side).band(290, .7)
    foam = Din(18).hiss(breathing(18, .06, .35, .28, 530 + side), 'pink', seed=540 + side)
    rush.add(foam.band(breathing(18, 710, 1610, .52, 550 + side), .9))
    r = random.Random(560 + side)
    for i in range(65):
        splash = Din(.23).hiss(fall(r.uniform(.05, .26), .012, .19), 'white', seed=650 + i + side)
        rush.add(splash.band(r.uniform(480, 2150), 2.1), r.uniform(0, 17.7))
    return round_(rush.high(95).low(3500))

@loop(.20)
def wind(side):
    d = Din(26); a = breathing(26, .10, .55, 2.6, 5 + side); g = breathing(26, 240, 620, 2.6, 5 + side)
    return round_(d.hiss(a, 'pink', seed=31 + side).band(g, .9).add(Din(26).hiss([(t, v * .5) for t, v in a], 'pink', seed=41 + side).band([(t, f * 2.6) for t, f in g], 2.2)))
@loop(.16)
def leaves(side): return round_(Din(24).hiss(breathing(24, .05, .5, 1.4, 15 + side, 1.6), 'white', seed=51 + side).band(breathing(24, 2400, 4200, 1.7, 25 + side), .6).low(5200))
@loop(.26)
def falls(side):
    d = Din(18).hiss(breathing(18, .75, .95, .5, 7 + side), 'pink', seed=61 + side).low(2600, .6).high(180)
    return round_(d.add(Din(18).hiss(breathing(18, .4, .7, .35, 17 + side), 'brown', seed=63 + side).low(420)))
@loop(.18)
def brook(side):
    d = Din(18).hiss(breathing(18, .2, .4, .3, 9 + side), 'pink', seed=71 + side).band(breathing(18, 700, 1500, .4, 19 + side), .8); r = random.Random(33 + side)
    for i in range(150): t, f = r.uniform(0, 17.8), r.uniform(420, 1300); c = Din(.12).tone('sine', [(0, f), (.1, f * r.uniform(1.15, 1.7))], fall(r.uniform(.05, .2), .006, .08)); d.add(c, t)
    return round_(d.low(3600))
@loop(.28)
def waves(side):
    d = Din(30); t, k = 0.0, 0; r = random.Random(3)
    while t < 29:
        l = r.uniform(5.2, 7.4); big = r.uniform(.6, 1.0); lag = .18 * side
        a = [(0, 0), (t + lag, 0), (t + lag + l * .32, .55 * big), (t + lag + l * .40, .95 * big), (t + lag + l * .62, .38 * big), (t + lag + l * 1.05, 0)]
        f = [(0, 260), (t + lag, 260), (t + lag + l * .36, 900), (t + lag + l * .44, 1900), (t + lag + l, 700)]
        d.add(Din(30).hiss(a, 'pink', seed=81 + k * 2 + side).low(f, .6).high(110)); t += l * .82; k += 1
    return round_(d.add(Din(30).hiss(.16, 'brown', seed=91 + side).low(300)), 3)
@loop(.24)
def rain(side):
    d = Din(18).hiss(breathing(18, .6, .75, .6, 5 + side), 'pink', seed=101 + side).high(500).low(4600, .6); r = random.Random(44 + side)
    for i in range(260): d.add(Din(.03).hiss(fall(r.uniform(.05, .3), .0008, .012), seed=i + 1).band(r.uniform(1500, 4200), 2.0), r.uniform(0, 17.9))
    return round_(d)
@loop(.30)
def rain_hard(side): return round_(Din(18).hiss(breathing(18, .7, 1.0, .5, 6 + side), 'pink', seed=111 + side).high(220).low(5200, .6).add(Din(18).hiss(breathing(18, .3, .6, .7, 16 + side), 'brown', seed=121 + side).low(500)))
@loop(.26)
def storm(side):
    a = breathing(26, .25, .95, 1.8, 8 + side); g = breathing(26, 260, 900, 1.8, 8 + side)
    return round_(Din(26).hiss(a, 'pink', seed=131 + side).band(g, .8).add(Din(26).hiss([(t, v * .35) for t, v in a], 'pink', seed=141 + side).band([(t, f * 2.2) for t, f in g], 3.0)))
@loop(.15)
def snow(side): return round_(Din(24).hiss(breathing(24, .12, .5, 3.2, 12 + side), 'pink', seed=151 + side).band(breathing(24, 300, 560, 3.0, 22 + side), 1.2).low(900))
@loop(.11)
def crickets(side):
    d = Din(16); r = random.Random(61 + side); f = 4300 + 210 * side; t = r.uniform(.1, .5)
    while t < 15.4:
        for k in range(3): d.add(Din(.05).tone('sine', f, flat(.5, .008, .016, .012)), t + k * .046)
        t += r.uniform(.48, .74)
    t = r.uniform(.2, 1.4)
    while t < 14:
        d.add(Din(1.1).tone('sine', f * .83, flat(.2, .2, .5, .3)).ring(27, .9), t); t += r.uniform(2.2, 4.4)
    return round_(d, 1.0)
@loop(.20)
def cave(side): return round_(Din(26).hiss(breathing(26, .3, .7, 3.4, 13 + side), 'brown', seed=161 + side).low(breathing(26, 120, 260, 3.0, 23 + side), .8).tone('sine', 55 + side * .4, breathing(26, .02, .09, 4, 33 + side)))
@loop(.22)
def fire(side):
    d = Din(16).hiss(breathing(16, .3, .55, .4, 14 + side), 'brown', seed=171 + side).low(700); r = random.Random(71 + side)
    for i in range(90): d.add(Din(.03).hiss(fall(r.uniform(.1, .6) ** 1.5, .0006, .01), seed=i + 5).band(r.uniform(1200, 3600), 1.4), r.uniform(0, 15.8))
    return round_(d, 1.5)
def demolish():
    r = random.Random(24); d = Din(1.75)
    for at, loud in ((0, .75), (.24, 1.0)): d.add(Din(.2).tone('tri', [(0, 400), (.02, 220)], fall(.7 * loud, .0008, .06)).tone('sine', [(0, 150), (.05, 74)], fall(.7 * loud, .001, .12)).hiss(fall(.45 * loud, .0006, .02), seed=7).low(2800), at)
    d.add(Din(.16).tone('saw', [(0, 210), (.1, 120)], fall(.25, .002, .1)).hiss(fall(.35, .001, .05), 'chip', 2600, 5).low(1900), .34); t = .42
    for i in range(11): d.add(thump(.14, r.uniform(150, 360), 84, .46 * .90 ** i, i + 3, 1500), t); t += r.uniform(.035, .11)
    return d.add(Din(1.3).hiss([(0, 0), (.05, .42), (.4, .24), (1.25, 0)], 'brown', seed=9).low([(0, 1500), (1.1, 300)]), .40)
