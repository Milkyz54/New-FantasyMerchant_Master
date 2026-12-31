"""The music and the noises of Pawprint Harbor, made with the game's own band. All of it was written for this game. The harbor has eight bells
and none of them is an F, although everything here is in F: the town's tune walks up to its last note and leaves it out, again and again, until
the ninth bell rings and it is there.

    python3 paw_sounds.py              makes everything: Tunes, Pieces and Airs as .mp3, Noises as .wav, below Assets/Resources/Sound
    python3 paw_sounds.py NAME...      only these
    python3 paw_sounds.py judge        says what an ear would mind in the tunes, and draws each of them if S is set

What goes into Assets/Resources/Data/Sounds.csv is printed at the end; how loud each one is stays as it stands there.
"""
import math, os, random, subprocess, sys
from pathlib import Path
import pearl_sounds as sea
from band import Tune
from chip import Din
from jingles import beat, clock, put, run
from noises import breathing, fall, flat, key, ping, round_, throat

ALL = sea.ALL; ALL.clear(); made, room = sea.made, sea.room
by_lame = sea.mp3


def mp3(wav, out):
    """Windows brings its own encoder, see mp3.ps1; everywhere else as for Pearlmere."""
    if os.name != 'nt': by_lame(wav, out); return
    subprocess.run(['powershell', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', str(Path(__file__).with_name('mp3.ps1')), os.path.dirname(wav), os.path.dirname(out)], check=True, stdout=subprocess.DEVNULL)


sea.mp3 = mp3

# ---- what is sung ---------------------------------------------------------------------------------------------------------------------------
CAT = "l8 o5 a4 >c <a f4 c4 | d f a4 g4 f4 | b4 a g d4 f4 | g4 e c g2 | a4 >c <a f4 c4 | d f b4 a4 g4 | b4 a g e4 g4 | r4 c' c' r2"
CAT_CHORDS = 'F | Dm7 | Gm7 | C7 | F/A | Bb | Gm7 C7 | F5'
QUAY = 'l4 o5 d2 f b | g2. e | c2 e a | f2. d | <b2 >d g | f2 e c | a2 g e | g2 r2'
QUAY_CHORDS = 'Bb | C/Bb | Am7 | Dm7 | Gm7 | C7sus4 C7 | F | C7'
SNEAK = "l8 o5 d' r e' f' r f+' g4 | b' r a' g' r4 d4 | e' r f' f+' g' r b4 | a2 r2 | d' r e' f' r f+' g4 | b' a' b' >d' <r b4 g | e' e' g' g' b' b' >c4 | r2 <g' g' r4"
SNEAK_CHORDS = 'Dm | Gm | C7 | F/A | Dm | Bb | C7 | C7'
ROUND = "l8 o5 a4 >c4 <a4 | f4 c2 | d4 f4 a4 | g2. | b4 a4 g4 | d4 f4 b4 | a4 g4 e4 | c2. | a4 >c4 <a4 | f4 c4 f4 | d4 f4 b4 | a4 g4 f4 | b4 a4 g4 | e4 g4 b4 | a4 g4 e4 | g2."
ROUND_CHORDS = 'F | F | Dm7 | C7 | Gm7 | Bb | C7 | C7 | F | F/A | Bb | Dm7 | Gm7 | C7 | C7 | C7'
UPWARD = 'l4 o5 d f b | g2 e | c e a | f2 d | d g b | >c2 <b | a >c <a | g2.'
UPWARD_CHORDS = 'Bb | C | Am7 | Dm7 | Gm7 | C7 | F/A | C'
CHASE = "l8 o5 d d f f e e d4 | g g b b a a g4 | e e g g f e c4 | d f a b g' g' r4"
CHASE_CHORDS = 'Dm | Gm | C7 | Bb C7'
SLEEP = 'l4 o5 a >c <a | f2 c | d f a | g2. | b a g | d2 f | e g b | a2 r'
SLEEP_CHORDS = 'F/A | Dm7 | Bb | C | Gm7 | Bb/D | C7 | Dm'
BELLS = 'C5 D5 E5 G5 A5 A#5 C6 E6'.split()                       # no F among them


@made('tune', .58, 'Pawprint Harbor')
def paw_town():
    """Paws on planks, a kettle somewhere, and a tune that always stops one note short. In between somebody is up to no good on tiptoe."""
    t = Tune('paw_town', 104, key='F', swing=.34, hall=(1.7, 1.0, 4800, .30), echo=(.52, .34, 2600, .5), lufs=-18.5)
    def paws(full): t.drum('wood', '..o...o.' if full else '......o.', .20); t.drum('shaker', 'i.o.i.o.', .26); t.drum('skin', 'o...o..i' if full else 'o.......', .24)
    with t.part('F | Dm7 | Gm7 | C7', 'planks'):
        t.arp('pizz', '0.2.1.2.', near=53, loud=.46, pan=-.2); t.bass('round', '1---5---', loud=.50); t.pad('glass', near=60, loud=.24); t.arp('celesta', '........|....4.3.|........|..2.3.4.', near=74, loud=.24, pan=.3); paws(False)
    with t.part(CAT_CHORDS, 'on tiptoe'):
        t.sing('ocarina', CAT, loud=.72); t.arp('pizz', '0.2.1.2.', near=53, loud=.44, pan=-.2); t.arp('marimba', '..1...2.', near=57, loud=.30, pan=.25); t.bass('round', '1--.5--.', loud=.54); t.pad('accordion', near=57, loud=.15); paws(True)
        t.arp('celesta', '........|........|........|........|........|........|........|....2.4.', near=70, loud=.26, pan=.3)
    with t.part(QUAY_CHORDS, 'over the water'):
        t.sing('flute', QUAY, loud=.60, double=('celesta', 12, .26)); t.arp('harp', '01232123', near=57, loud=.36, wide=.4); t.pad('strings', near=57, loud=.26); t.bass('round', '1---5---', loud=.52); t.drum('shaker', 'i.o.i.o.', .24)
    with t.part(CAT_CHORDS, 'everybody is out'):
        t.sing('ocarina', CAT, loud=.62, double=('pizz', -12, .60)); t.sing('reed', CAT, up=-12, loud=.24, main=False, pan=-.25); t.strum('uke', '..o...o.', near=58, loud=.32); t.arp('marimba', '0.2.1.2.', near=55, loud=.28, pan=.25)
        t.pad('accordion', near=57, loud=.17); t.bass('round', '1--.5-.1', loud=.56); paws(True); t.arp('chimes', '........|........|........|4.......|........|........|........|..2.3.4.', near=72, loud=.22)
    with t.part(SNEAK_CHORDS, 'up to no good'):
        t.sing('reed', SNEAK, up=-12, loud=.52, double=('pizz', 0, .85)); t.arp('marimba', '........|....4.2.|........|..4.2.0.|........|....2.4.|........|........', near=62, loud=.38, pan=.3); t.bass('plucked', '1...5...|1...5...|1...5...|1.5.1...|1...5...|1...5...|1...5...|1.......', loud=.50)
        t.drum('wood', 'o..o..o.|o..o..o.|o..o..o.|o.......|o..o..o.|o..o..o.|o.o.o.o.|x.......', .22); t.drum('shaker', '..i...i.', .20); t.arp('whistle', '........|........|........|....4-2-|........|........|........|........', near=72, loud=.26, pan=-.3); t.hit('triangle', 28.5, .20); t.hit('bells', 30.0, .16)
    with t.part(CAT_CHORDS, 'and nobody saw it'):
        t.sing('whistle', CAT, loud=.46, double=('marimba', -12, .60)); t.strum('uke', '.o.o.o.o', near=60, loud=.34); t.arp('pizz', '0.2.1.2.', near=53, loud=.40, pan=-.2); t.bass('round', '1--.5-.1', loud=.56); t.drum('clap', '........|......o.', .16); paws(True)
    with t.part('Bb | F/A | Gm7 | C7', 'eight bells'):
        t.arp('celesta', '0.1.2.3.|........|0.1.2.3.|........', near=70, loud=.36, pan=.2); t.arp('chimes', '........|4...3...|........|4.......', near=68, loud=.26); t.arp('harp', '01232123', near=57, loud=.32, wide=.4); t.pad('glass', near=58, loud=.28); t.bass('round', '1---5---', loud=.48)
    return t


@made('tune', .58, 'The dream under the harbor')
def paw_dream():
    """The same tune, asleep: it has forgotten its feet and still remembers where it stops."""
    t = Tune('paw_dream', 60, beats=3, key='F', hall=(3.8, 1.5, 4000, .54), echo=(.75, .42, 2200, .6), lufs=-19.5, roof=9000)
    with t.part('Dm7 | Bbmaj7 | Gm7 | A7sus4', 'down'):
        t.arp('glass', '0--1--', near=60, loud=.30); t.arp('chimes', '3.....|......|..4...|......', near=70, loud=.20); t.bass('deep', '1-----', loud=.40); t.pad('choir', near=57, loud=.20)
    with t.part(SLEEP_CHORDS, 'asleep'):
        t.sing('musicbox', SLEEP, loud=.54); t.arp('harp', '0.1.2.', near=57, loud=.32, wide=.4); t.pad('glass', near=57, loud=.30); t.bass('deep', '1-----', loud=.42)
    with t.part(SLEEP_CHORDS, 'and somebody purrs'):
        t.sing('flute', SLEEP, up=-12, loud=.44); t.sing('celesta', SLEEP, up=12, loud=.22, main=False, pan=.3); t.arp('harp', '012321', near=57, loud=.30, wide=.4); t.pad('choir', near=57, loud=.26); t.pad('glass', near=60, loud=.22); t.bass('deep', '1-----', loud=.42)
    return t


@made('piece', .85, 'The names come home and the ninth bell rings')
def paw_names():
    """The scene rings bell after bell from 2.4 on, three quarters of a second each, and the ninth at 9.6. The band only holds the ladder."""
    t = clock('paw_names', 12, hall=(3.2, 1.4, 5000, .46), echo=(.6, .36, 2600, .45), lufs=-17)
    put(t, 'deep', .1, 2.2, 'd2', .46); put(t, 'glass', .1, 2.3, 'd4 f4 a4', .28); run(t, 'harp', .3, .24, 'd4 f4 a4 c5 a4 f4', .30, .8)
    for at, names, base in ((2.4, 'bb3 d4 f4', 'bb1'), (3.9, 'c4 e4 g4', 'c2'), (5.4, 'bb3 d4 g4', 'g1'), (6.9, 'c4 f4 g4', 'c2'), (8.4, 'c4 e4 bb4', 'c2')):
        long = 1.6 if at < 8 else 1.1; loud = .22 + .03 * (at - 2.4)
        put(t, 'strings', at, long, names, loud); put(t, 'choir', at, long, names, loud * .8); put(t, 'deep', at, long, base, .44); run(t, 'harp', at, .19, ' '.join(names.split() + [names.split()[0].replace('4', '5').replace('3', '4')] + names.split()[1:]), .34, .7)
    for i, name in enumerate(BELLS): put(t, 'celesta', 2.4 + i * .75, 1.2, name.lower().replace('a#', 'bb'), .24, .25, main=True)
    beat(t, 'swell', 8.2, .5); [beat(t, 'skin', 8.7 + i * .11, .16 + .05 * i) for i in range(8)]
    put(t, 'brass', 9.6, 1.9, 'f3 c4 f4 a4', .50); put(t, 'strings', 9.6, 2.3, 'f3 a3 c4 f4 a4', .42); put(t, 'choir', 9.6, 2.3, 'f4 a4 c5 f5', .46); put(t, 'deep', 9.6, 2.2, 'f1', .66); beat(t, 'cymbal', 9.6, .36)
    run(t, 'celesta', 9.6, .10, 'f4 a4 c5 f5 a5 c6 f6', .44, 1.0, .2); run(t, 'harp', 9.6, .07, 'f3 a3 c4 f4 a4 c5 f5 a5 c6', .44, .9, -.2); run(t, 'ocarina', 10.4, .3, 'a5 c6 a5 f5', .40, .34, main=True)
    return t


@made('piece', .85, 'The fog opens')
def paw_sight():
    """Oars in the fog until 3.2; the lamps go up from 3.4 to 6.5, and from 6.9 on the harbor has a name."""
    t = clock('paw_sight', 11.5, hall=(3.4, 1.5, 5000, .48), echo=(.58, .38, 2600, .5), lufs=-17)
    put(t, 'deep', .1, 3.1, 'd2', .46); put(t, 'glass', .3, 3.0, 'd4 a4 c5', .26); put(t, 'choir', .8, 2.6, 'd3 a3', .22); put(t, 'chimes', 1.1, 3, 'a5', .16); put(t, 'chimes', 2.2, 3, 'c6', .16)
    for at, long, names, base in ((3.2, 1.3, 'bb3 d4 f4', 'bb1'), (4.4, 1.3, 'c4 e4 g4', 'c2'), (5.6, 1.4, 'd4 g4 bb4', 'g1')):
        put(t, 'strings', at, long, names, .22 + .05 * (at - 3)); put(t, 'choir', at, long, names, .24 + .03 * (at - 3)); put(t, 'deep', at, long, base, .5)
        run(t, 'harp', at, .10, ' '.join(names.split() + [x[:-1] + str(int(x[-1]) + 1) for x in names.split()]), .42, .8, -.2); run(t, 'celesta', at + .3, .15, ' '.join(x[:-1] + str(int(x[-1]) + 1) for x in names.split()), .28, .9, .25)
    beat(t, 'swell', 5.7, .5); run(t, 'bows', 6.2, .1, 'c4 d4 e4 g4 a4 bb4 c5', .30, .12, grow=.7)
    put(t, 'brass', 6.9, 2.0, 'f3 c4 f4 a4', .42); put(t, 'strings', 6.9, 2.2, 'f3 a3 c4 f4', .40); put(t, 'choir', 6.9, 2.2, 'c4 f4 a4 c5', .40); put(t, 'deep', 6.9, 2.0, 'f1', .62); beat(t, 'cymbal', 6.9, .30); run(t, 'harp', 6.9, .07, 'f3 a3 c4 f4 a4 c5 f5 a5 c6', .42, .9)
    for at, long, name in ((6.95, .55, 'a5'), (7.5, .27, 'c6'), (7.78, .27, 'a5'), (8.05, .55, 'f5'), (8.6, .55, 'c5'), (9.15, .27, 'd5'), (9.42, .27, 'f5'), (9.7, 1.5, 'g5')): put(t, 'ocarina', at, long, name, .52, main=True); put(t, 'pizz', at, long, name.replace('5', '4').replace('6', '5'), .34, -.2)
    put(t, 'strings', 9.0, 2.4, 'bb3 d4 f4', .30); put(t, 'choir', 9.7, 1.8, 'c4 e4 g4', .30); put(t, 'deep', 9.0, .8, 'bb1', .46); put(t, 'deep', 9.7, 1.7, 'c2', .46); put(t, 'chimes', 9.7, 2, 'g5 c6', .22, roll=.06)
    return t


@made('piece', .80, 'The Merry-Meow-Round')
def paw_carousel():
    """A fairground organ with paws: the tune of the town as a waltz, and it stops one note short here as well."""
    t = Tune('paw_carousel', 168, beats=3, key='F', hall=(1.8, 1.0, 5200, .32), echo=(.36, .30, 2800, .4), lufs=-17.5)
    with t.part(ROUND_CHORDS, 'round and round'):
        t.sing('whistle', ROUND, loud=.52, double=('organ', -12, .62)); t.sing('musicbox', ROUND, up=12, loud=.22, main=False, pan=.3); t.strum('accordion', '..v.v.', near=60, loud=.40); t.bass('round', '1-----|5-----', loud=.60); t.drum('triangle', 'o.....', .20); t.drum('skin', 'x.....', .30); t.drum('snare', '..i.i.', .14); t.arp('celesta', '......|......|......|0.2.4.|......|......|......|4.2.4.', near=72, loud=.30, pan=-.3)
    return t


@made('piece', .78, 'Up with the Whisker Wheel')
def paw_ride():
    """One turn of the wheel: up out of the lamps, a held breath over the harbor, and down again."""
    t = Tune('paw_ride', 104, beats=3, key='F', hall=(2.6, 1.3, 5200, .42), echo=(.58, .36, 2600, .5), lufs=-18)
    with t.part(UPWARD_CHORDS, 'up'):
        t.sing('ocarina', UPWARD, loud=.56, double=('celesta', 12, .40)); t.arp('harp', '012345|543210', near=57, loud=.42, wide=.45); t.pad('strings', near=58, loud=.30); t.pad('glass', near=60, loud=.24); t.bass('round', '1-----', loud=.50); t.drum('triangle', 'i.....|......', .16)
    return t


@made('piece', .80, 'The Tail Dance')
def paw_dance():
    """In a ring, faster than one meant to, and whoever has a tail holds it up."""
    t = Tune('paw_dance', 138, key='F', hall=(1.3, .9, 4800, .24), echo=(.33, .24, 2600, .3), lufs=-17)
    with t.part(CHASE_CHORDS, 'in a ring'):
        t.sing('lute', CHASE, loud=.74, double=('whistle', 12, .34)); t.strum('uke', '.x.x.x.x', near=60, loud=.42); t.bass('plucked', '1.5.1.5.', loud=.62); t.drum('clap', '..x...x.|..x...x.|..x...x.|..x.x.x.', .34); t.drum('conga', 'x..o..o.', .30); t.drum('shaker', 'oioioioi', .22); t.arp('marimba', '0.2.1.2.', near=62, loud=.30, pan=.3)
    return t


# ---- what goes on in the background ------------------------------------------------------------------------------------------------------
@made('air', .42, 'Still water under old planks')
def paw_still(side):
    d = Din(32).hiss(breathing(32, .10, .42, 2.6, 713 + side), 'pink', seed=721 + side).band(breathing(32, 360, 900, 2.2, 731 + side), 1.1)
    r = random.Random(741 + side)
    for i in range(34): t, f = r.uniform(0, 30.5), r.uniform(420, 980); d.add(Din(.14).tone('sine', [(0, f), (.10, f * r.uniform(1.2, 1.7))], fall(r.uniform(.05, .13), .006, .08)), t)
    for at in (4.6, 13.2, 21.5, 27.1): d.add(creak(random.Random(int(at * 10)), .55 + .2 * (at > 20)), at + .012 * side, .16)
    return round_(d.high(60).low(3200))


# ---- noises ------------------------------------------------------------------------------------------------------------------------------
BRONZE = ((.5, .30), (1, 1), (1.19, .22), (1.5, .14), (2.0, .46), (2.74, .20), (3.76, .12), (5.1, .05))


def bell(f, seconds, long, dull=5200): return room(ping(Din(seconds), f, .5, long, 0, BRONZE).hiss(fall(.14, .0008, .02), seed=3).low(dull), (1.3, 1.0, 4200, .24))


def ringing(i):
    @made('noise', .62, f'Bell {i + 1} of the harbor')
    def f(): return bell(key(BELLS[i]), 1.35, .85)
    ALL[f'paw_bell_{i + 1}'] = ALL.pop('f')


for i in range(8): ringing(i)


@made('noise', .74, 'The ninth bell')
def paw_bell_9():
    d = ping(Din(2.8), key('F4'), .5, 1.7, 0, BRONZE); ping(d, key('F3'), .34, 1.9, 0, BRONZE); return room(d.hiss(fall(.16, .0008, .03), seed=5).low(4600), (2.4, 1.4, 3600, .34))


@made('noise', .62, 'The bell on the pier')
def paw_bell_harbor():
    d = ping(Din(1.9), key('C5'), .5, .9, 0, BRONZE); ping(d, key('C5'), .42, 1.0, .34, BRONZE); return room(d.hiss(fall(.14, .0008, .02), seed=4).low(5000), (1.3, 1.0, 4200, .24))


def creak(r, long):
    """A board that thinks about it: many small slips, faster and slower."""
    d = Din(long + .1); t = 0.0
    while t < long:
        x = t / long; d.add(Din(.03).hiss(fall(r.uniform(.5, 1) * (1 - abs(2 * x - 1) ** 3), .0006, .010), seed=1 + int(t * 9000)), t); t += 1 / (38 + 74 * (x if x < .6 else 1.2 - x) + r.uniform(-7, 7))
    out = d.new()
    for f, p in ((540, 1.0), (980, .7), (1650, .35)): e = d.new(); e.add(d); out.add(e.band([(0, f * .86), (long * .6, f * 1.16), (long, f * .94)], 7), 0, p)
    return out


@made('noise', .50, 'A plank gives a little')
def paw_creak(): return creak(random.Random(4), .62).add(Din(.3).tone('sine', [(0, 128), (.1, 84)], fall(.12, .004, .16)), .05)


@made('noise', .46, 'A drop forms in the fog')
def paw_dew_born(): return room(ping(Din(.6).tone('sine', [(0, 430), (.12, 1180)], fall(.5, .012, .14)), key('A6'), .16, .22, .11, ((1, 1), (2, .2))), (.7, .8, 5200, .22))


@made('noise', .52, 'A drop is caught')
def paw_dew_pick(): return room(ping(ping(Din(.6), key('E6'), .4, .16, 0, ((1, 1), (2, .3))), key('A6'), .42, .28, .075, ((1, 1), (2, .3), (3, .1))), (.7, .8, 5600, .20))


@made('noise', .56, 'Two drops belong together')
def paw_dew_truth():
    d = Din(.95)
    for i, name in enumerate('D5 G5 A#5 D6'.split()): ping(d, key(name), .34, .42, i * .075, ((1, 1), (2, .3), (3.01, .12)))
    return room(d, (1.0, .9, 5200, .28))


@made('noise', .46, 'Two drops do not')
def paw_dew_bounce(): return Din(.36).tone('sine', [(0, 420), (.05, 250), (.13, 330), (.26, 210)], fall(.7, .003, .18)).tone('tri', [(0, 210), (.13, 165)], fall(.25, .003, .14)).low(2200)


@made('noise', .60, 'A cat is content')
def paw_purr():
    shape = [(0, 0), (.12, .8), (.85, .7), (.98, .12), (1.08, .7), (1.75, .62), (2.0, 0)]
    d = Din(2.0).hiss(shape, 'pink', seed=8).tone('saw', [(0, 54), (.95, 50), (1.05, 46), (2, 48)], [(t, v * .5) for t, v in shape]); return d.ring([(0, 26), (.95, 25), (1.05, 22), (2, 23)], .9).band([(0, 270), (.95, 240), (1.05, 200), (2, 215)], .8).low(900)


@made('noise', .66, 'A paw is put on paper')
def paw_stamp(): return Din(.3).tone('sine', [(0, 190), (.05, 88)], fall(1, .001, .11)).hiss(fall(.4, .0008, .03), 'pink', seed=6).low(1900).add(Din(.1).hiss(fall(.22, .001, .04), seed=7).band(900, 1.2), .07)


@made('noise', .72, 'The stamp breaks in two')
def paw_stamp_breaks():
    d = Din(1.3).hiss(fall(.9, .0005, .05), seed=9).tone('tri', [(0, 420), (.04, 160)], fall(.8, .0008, .10)); r = random.Random(12)
    for i in range(15): t = r.triangular(.02, .55, .06); d.add(Din(.05).hiss(fall(r.uniform(.15, .5), .0006, .014), seed=20 + i).band(r.uniform(900, 3200), 3), t)
    for i, name in enumerate('E6 C6 A5 E5'.split()): ping(d, key(name), .14, .4, .10 + .09 * i, ((1, 1), (2.76, .3)))
    return room(d.low(6500), (1.2, 1.0, 4200, .25))


@made('noise', .58, 'Knuckles, or paws, on wood')
def paw_knock():
    d = Din(.75)
    for i, at in enumerate((0, .16, .32)): d.add(Din(.2).tone('tri', [(0, 300 - 14 * i), (.03, 175)], fall(.7, .0008, .055)).tone('sine', 122, fall(.5, .001, .08)).hiss(fall(.3, .0005, .012), seed=5 + i).low(2400), at)
    return d


@made('noise', .42, 'Up on a crate, down again')
def paw_jump(): return Din(.4).hiss([(0, 0), (.05, .22), (.14, 0)], 'pink', seed=5).band([(0, 700), (.12, 1900)], 1.2).tone('sine', [(0, 260), (.09, 520)], fall(.26, .008, .08)).add(Din(.15).tone('sine', [(0, 210), (.03, 120)], fall(.5, .001, .05)).hiss(fall(.2, .0008, .02), 'pink', seed=6).low(1500), .22)


def meow(long, low, high, seed=3):
    """m, i, a, u: the mouth opens and shuts while the voice goes over its hill."""
    f = [(0, low), (long * .25, high), (long * .55, high * .92), (long, low * .86)]; a = [(0, 0), (long * .10, .35), (long * .32, .9), (long * .7, .6), (long, 0)]
    return throat(long, f, a, (([(0, 520), (long * .3, 900), (long * .6, 1250), (long, 600)], 2.4, 1.0), ([(0, 1200), (long * .3, 2500), (long * .6, 1900), (long, 1000)], 4.0, .7), (3300, 4.0, .22)), breath=.10, seed=seed, roof=5200)


@made('noise', .52, 'Small, brave, and it has to sneeze')
def paw_guide():
    d = Din(1.35).add(meow(.46, 560, 830)); d.add(Din(.14).hiss([(0, 0), (.10, .20), (.14, 0)], seed=4).high(3200), .70)
    return d.add(Din(.26).hiss(fall(.8, .004, .09), seed=5).band([(0, 3000), (.2, 1300)], 1.0).tone('pulse', [(0, 900), (.12, 520)], fall(.20, .004, .08), duty=.4), .86)


def mew(i, long, low, high):
    @made('noise', .44, ('A kitten wants something', 'Another one wants it as well', 'It was not me', 'Somebody is very pleased with themselves')[i])
    def f(): return meow(long, low, high, 30 + i)
    ALL[f'paw_mew{i}'] = ALL.pop('f')


for i, one in enumerate(((.30, 700, 1010), (.24, 860, 1260), (.44, 610, 880), (.34, 760, 1180))): mew(i, *one)


@made('noise', .46, 'Mrrp?')
def paw_mrrp(): return throat(.34, [(0, 430), (.14, 540), (.34, 800)], [(0, 0), (.04, .7), (.24, .8), (.34, 0)], ((820, 2.2, 1), (1900, 3.2, .6), (3100, 4, .2)), rough=.62, often=27, breath=.12, seed=41, roof=4800)


@made('noise', .46, 'Kittens giggle')
def paw_giggle():
    d = Din(.86)
    for i, (at, low) in enumerate(((0, 980), (.12, 1100), (.24, 1020), (.36, 1180), (.53, 900))): d.add(meow(.11 if i < 4 else .24, low, low * 1.22, 50 + i), at, 1 - .10 * i)
    return d


@made('noise', .46, 'Something has fallen over. Nobody has been near it')
def paw_tumble():
    d = Din(1.75); at = .0
    for i, gap in enumerate((.17, .15, .13, .11, .095, .08, .07, .06, .05)): d.add(Din(.12).tone('tri', [(0, 620 - 14 * i), (.03, 470 - 10 * i)], fall(.62 - .055 * i, .0008, .04)).hiss(fall(.14, .0005, .010), seed=60 + i).low(3000), at); at += gap
    return d.add(throat(.30, [(0, 470), (.10, 640), (.30, 560)], [(0, 0), (.04, .6), (.2, .5), (.30, 0)], ((860, 2.2, 1), (2000, 3.2, .5)), rough=.5, often=26, breath=.1, seed=70, roof=4400), 1.24, .8)


@made('noise', .44, 'One string of the lyre')
def paw_lyre(): return room(Din(1.1).strum(key('C5'), 1.0, .60, .9, 80).strum(key('C6'), .5, .5, .22, 81).low(5200), (1.1, .9, 4600, .24))


@made('noise', .46, 'Soft paws clap')
def paw_clap():
    d = Din(1.7); r = random.Random(23)
    for i in range(46): t = .02 + 1.45 * (i / 46) ** .92 + r.uniform(0, .03); loud = math.sin(min(1, t / .25) * math.pi / 2) * (1 - max(0, t - .8) / .9); d.add(Din(.09).hiss(fall(r.uniform(.16, .42) * loud, .0012, .018), 'pink', seed=200 + i).band(r.uniform(520, 1500), 1.3).tone('tri', [(0, r.uniform(190, 280)), (.03, 130)], fall(.22 * loud, .001, .025)), t)
    d.add(meow(.26, 800, 1150, 61), .34, .13); d.add(meow(.30, 640, 930, 62), .78, .10); return d.low(5200)


@made('noise', .50, 'Sugar goes up, and somebody is gone')
def paw_poof():
    d = Din(1.1).hiss([(0, 0), (.02, .8), (.16, .3), (.5, 0)], 'pink', seed=24).band([(0, 2400), (.12, 900), (.5, 420)], .8).tone('sine', [(0, 180), (.12, 90)], fall(.4, .002, .09))
    for i, n in enumerate('C6 E6 G6 B6 E7'.split()): ping(d, key(n), .10 + .055 * i, .26, .13 - .014 * i, ((1, 1), (2.76, .25)))
    return room(d.low(7000), (1.0, .8, 5000, .24))


@made('noise', .60, 'Something without a face')
def paw_shadow():
    d = Din(1.4).hiss([(0, 0), (.62, .7), (.78, .12), (1.3, 0)], 'brown', seed=14).band([(0, 130), (.65, 460), (1.2, 160)], 1.2); ping(d, key('C#4'), .16, .6, .62, ((1, 1), (1.06, .8), (2.1, .3)))
    return room(d.tone('sine', [(0, 58), (.65, 82), (1.3, 49)], [(0, 0), (.6, .4), (1.3, 0)]).low(1500), (1.8, 1.3, 1800, .36))


@made('noise', .50, 'Water closes over something small')
def paw_water():
    d = Din(.95).hiss([(0, 0), (.03, .5), (.16, .16), (.5, .10), (.9, 0)], 'pink', seed=16).band([(0, 1500), (.2, 700), (.9, 460)], .9); r = random.Random(17)
    for i in range(9): f = r.uniform(420, 900); d.add(Din(.12).tone('sine', [(0, f), (.08, f * 1.6)], fall(r.uniform(.12, .3), .004, .06)), .05 + r.random() * .6)
    return d.low(3600)


@made('noise', .52, 'A cardboard box is pushed')
def paw_box():
    d = Din(.55).hiss([(0, 0), (.04, .45), (.2, .28), (.34, .36), (.42, 0)], 'pink', seed=18).band([(0, 700), (.2, 1300), (.4, 850)], 1.0); return d.add(Din(.2).tone('tri', [(0, 170), (.05, 96)], fall(.7, .001, .08)).hiss(fall(.3, .001, .03), 'pink', seed=19).low(900), .36)


@made('noise', .52, 'Sprat tokens on the scale')
def paw_token():
    d = Din(.5)
    for at, f, p in ((0, 1880, .4), (.07, 2350, .34), (.16, 2110, .26)): ping(d, f, p, .13, at, ((1, 1), (1.52, .5), (2.41, .25)))
    return d.add(Din(.1).tone('sine', [(0, 240), (.04, 150)], fall(.3, .001, .05))).low(6500)


@made('noise', .50, 'The lamp on the pier goes out')
def paw_lamp(): return ping(Din(.8).hiss([(0, 0), (.05, .5), (.22, .08), (.5, 0)], 'pink', seed=21).band([(0, 1700), (.3, 500)], .9), key('E6'), .16, .30, .0, ((1, 1), (2.76, .3))).add(Din(.2).tone('tri', [(0, 330), (.03, 210)], fall(.3, .001, .05)), .30)


@made('noise', .50, 'One stroke of the oars')
def paw_oars():
    d = Din(1.1).hiss([(0, 0), (.12, .12), (.34, .5), (.6, .14), (1.0, 0)], 'pink', seed=22).band([(0, 500), (.34, 1200), (.9, 420)], .9)
    for at, f in ((.02, 250), (.10, 205)): d.add(Din(.15).tone('tri', [(0, f), (.03, f * .7)], fall(.4, .001, .05)).low(1600), at)
    r = random.Random(23)
    for i in range(6): f = r.uniform(480, 1000); d.add(Din(.1).tone('sine', [(0, f), (.07, f * 1.5)], fall(.14, .004, .05)), .5 + r.random() * .45)
    return d.low(3400)


@made('noise', .40, 'A wet paw on a plank')
def paw_step(): return Din(.2).tone('sine', [(0, 260), (.03, 130)], fall(.55, .001, .05)).hiss(fall(.28, .001, .025), 'pink', seed=24).low(2000).add(Din(.08).tone('sine', [(0, 720), (.05, 1100)], fall(.10, .004, .03)), .05)


if __name__ == '__main__':
    asked = sys.argv[1:]
    if asked[:1] == ['judge']: sea.judge(asked[1:] or list(ALL))
    elif asked[:1] == ['--hand']:
        for name in asked[1:]: print(name, f'{sea.make(name):.4f}', flush=True)
    else:
        todo = asked or list(ALL); hands = min(4, len(todo)); busy = [subprocess.Popen([sys.executable, os.path.abspath(__file__), '--hand'] + todo[i::hands], stdout=subprocess.PIPE, text=True) for i in range(hands)]; long = {}
        for p in busy: long.update(x.split() for x in p.communicate()[0].splitlines()); assert p.returncode == 0
        for name in todo: kind, _, loud, what = ALL[name]; print(f'{name},{kind},{loud:.2f},{long[name]},' + (f'"{what}"' if ',' in what else what))
