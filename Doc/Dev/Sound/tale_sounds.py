"""The music and the noises of the open sea's own stories: the Overdue Fleet, Ink, and the five told scenes (SeaTales.cs). Made with the game's own band;
nothing in it is recorded and nobody speaks. The numbers in the pieces are the seconds of their scenes.

    python3 tale_sounds.py              makes everything: Tunes and Pieces as .mp3, Noises as .wav, below Assets/Resources/Sound
    python3 tale_sounds.py NAME...      only these
    python3 tale_sounds.py judge        says what an ear would mind in the tunes, and draws each of them if S is set

What goes into Assets/Resources/Data/Sounds.csv is printed at the end; how loud each one is stays as it stands there.
"""
import os, random, subprocess, sys
import pearl_sounds as P
from band import Tune
from chip import Din
from jingles import beat, clock, n, put, run
from noises import fall, flat, key, ping, thump, throat

P.ALL.clear(); made, bars, lay, room = P.made, P.bars, P.lay, P.room

# ---- the Overdue Fleet ----------------------------------------------------------------------------------------------------------------------
HORNPIPE = "l8 o5 d' d' d e f g a4 | b a g f a4 d4 | c' c' c d e f g4 | a g f e d4 r4 | d' d' d e f g a4 | >c <b a g a4 f4 | g f e d c+4 e4 | d2. r4"
HORNPIPE_CHORDS = 'Dm | Gm Dm | C | A7 Dm | Dm | F | Gm A7 | Dm'
OFFICE = "l8 o5 f4 a4 >c4 <a4 | b a g f g4 r4 | e4 g4 b4 g4 | a g f e f4 r4 | d4 f4 a4 >d4 | c <b a g a4 r4 | g f e d c+4 e4 | d4 d' d' d4 r4"
OFFICE_CHORDS = 'F | Gm | C7 | F | Dm | F | Gm A7 | Dm'


@made('tune', .62, 'The Overdue Fleet')
def fleet():
    """An accordion one hears before one sees anybody; a hornpipe for people who are late, played by people who count."""
    t = Tune('fleet', 148, key='Dm', hall=(1.6, .9, 4600, .28), echo=(.2, .22, 2400, .4), lufs=-17)
    def crew(full):
        t.drum('kick', 'x...x...', .56); t.drum('skin', '..o...oo' if full else '..o...o.', .50); t.drum('clap', '..x...x.' if full else '........', .34); t.drum('wood', 'i.i.i.i.', .22, .3); t.drum('hat', '.o.o.o.o' if full else '........', .16)
    with t.part('Dm | Gm Dm | C | A7 Dm', 'in the fog'):
        t.sing('accordion', "l8 o4 d' d' d e f g a4 | b a g f a4 d4 | c' c' c d e f g4 | a g f e d4 r4", loud=.78, double=('accordion', 12, .5)); t.bass('deep', '1-------', loud=.44); t.drum('skin', 'x...o...|x...o...|x...o...|x.o.oooo', .56); t.drum('wood', 'i...i...', .20, .3)
    with t.part(HORNPIPE_CHORDS, 'red sails'):
        t.sing('accordion', HORNPIPE, loud=.74, double=('reed', -12, .62)); t.strum('uke', '..x...x.', near=57, loud=.36, short=.5); t.bass('wave', '1.5.1.5.', loud=.70); crew(False)
    with t.part(OFFICE_CHORDS, 'a tax office that floats'):
        t.sing('brass', OFFICE, up=-12, loud=.60, double=('accordion', 12, .66)); t.strum('accordion', '..v...v.', near=57, loud=.30); t.strum('uke', '.x.x.x.x', near=60, loud=.24, short=.5); t.pad('horn', near=50, count=2, loud=.24); t.bass('wave', '1.5.1.8.', loud=.72); crew(True); t.arp('celesta', '......4.|......5.', near=76, loud=.30, pan=.35)
    with t.part(HORNPIPE_CHORDS, 'overdue'):
        t.sing('accordion', HORNPIPE, loud=.72, double=('whistle', 12, .62)); t.sing('bows', "l4 o4 d a f d | b g a f | c e g e | c+ e d2 | d f a f | f a >c <a | g e c+ e | d2. r4", loud=.42, main=False, pan=-.25); t.strum('uke', '..x...x.', near=57, loud=.34, short=.5); t.pad('horn', near=50, count=2, loud=.22); t.bass('wave', '1.5.1.5.', loud=.74); crew(True)
    with t.part('Bb | C | Dm | A7', 'and counting'):
        t.sing('reed', "l8 o4 b' b' b' b' >d4 <b4 | c' c' c' c' e4 g4 | f' f' f' f' a4 f4 | e4 c+4 a2", loud=.60, double=('pizz', 12, .7)); t.arp('accordion', '0.1.2.1.', near=57, loud=.30); t.bass('wave', '1.1.5.1.', loud=.72); t.drum('kick', 'x...x...', .54); t.drum('wood', 'xoioxoio', .34, .3); t.drum('skin', '........|........|..o...o.|o.o.oooo', .50); t.drum('triangle', 'i...i...', .22)
    return t


@made('piece', .86, 'The Overdue Fleet comes out of the fog')
def tale_fleet():
    """The accordion alone; red sails from 1; the flagship slides in from 3 to 4.9; her gun at 5 and its ball at 5.8; at 5.9 she says it."""
    t = clock('tale_fleet', 9.6, hall=(2.2, 1.0, 4200, .36), echo=(.4, .30, 2200, .4), lufs=-16.5)
    a = bars('Dm | Gm Dm', 1.62, key='Dm', beats=4); a.sing('accordion', "l8 o4 d' d' d e f g a4 | b a g f a4 d4", loud=.72); a.bass('deep', '....----|1-------', loud=.34); a.drum('skin', '........|x...o...', .44); lay(t, .1, a)
    put(t, 'strings', 1.0, 2.6, 'd3 a3', .22); put(t, 'bows', 1.6, 1.8, 'd4 eb4', .12); beat(t, 'swell', 2.0, .5)
    b_ = bars('C | A7 Dm', 1.20, key='Dm', beats=4); b_.sing('accordion', "l8 o4 c' c' c d e f g4 | a g f e d4 d4", loud=.74, double=('brass', 0, .78)); b_.pad('horn', near=48, count=3, loud=.40); b_.bass('deep', '1---1---', loud=.62); b_.drum('skin', 'x.o.x.o.|x.x.xxxx', .64); b_.drum('kick', 'x...x...', .56); lay(t, 3.32, b_)
    beat(t, 'swell', 3.3, .4); put(t, 'choir', 3.3, 1.6, 'd3 a3 d4', .36)
    put(t, 'deep', 5.0, .8, 'd1', .70); [put(t, 'bows', 5.06 + i * .09, .10, x, .24 + .03 * i) for i, x in enumerate('d4 eb4 e4 f4 f#4 g4 ab4 a4'.split())]
    put(t, 'brass', 5.95, .22, 'd3 a3 d4 f4', .66); put(t, 'brass', 6.22, .22, 'd3 a3 d4 f4', .62); put(t, 'brass', 6.5, .9, 'c#3 a3 e4 g4', .70); put(t, 'choir', 5.95, 1.5, 'd3 a3 f4', .34); [beat(t, 'skin', x, y) for x, y in ((5.95, .8), (6.22, .7), (6.5, .9))]; beat(t, 'cymbal', 6.5, .44); beat(t, 'kick', 5.95, .7)
    c = bars('Dm | A7', 1.02, key='Dm', beats=4); c.sing('accordion', "l8 o4 d' d' d e f g a4 | g f e d c+4 r4", loud=.62); c.bass('wave', '1.5.1.5.', loud=.62); c.drum('wood', 'xoioxoio', .30); c.drum('kick', 'x...x...', .46); lay(t, 7.45, c); return t


# ---- the other four scenes ------------------------------------------------------------------------------------------------------------------
@made('piece', .80, 'The boat has come')
def tale_arrive():
    """It glides in until 3.5 and bumps; the crab runs; then a liar says something that may be true."""
    t = clock('tale_arrive', 8.4, hall=(1.9, 1.0, 5400, .32), echo=(.36, .30, 2800, .45), lufs=-18)
    a = bars('F | Bb', 1.70, key='F', beats=4); a.sing('whistle', "l8 o5 c4 f4 a4. g | b a g f d4 e f", loud=.56, double=('accordion', -12, .42)); a.strum('uke', 'x.o.x.o.', near=58, loud=.34); a.bass('plucked', '1...5...', loud=.60); a.pad('strings', near=58, loud=.20); a.arp('harp', '0.1.2.3.', near=60, loud=.24, pan=.25); a.drum('shaker', 'i.o.i.o.', .20); lay(t, .1, a)
    run(t, 'harp', 2.75, .055, 'c4 d4 e4 f4 g4 a4 bb4 c5 d5 e5 f5 g5', .36, .6, grow=.3); beat(t, 'skin', 3.5, .8); beat(t, 'kick', 3.5, .7); put(t, 'plucked', 3.5, .8, 'f2', .8); put(t, 'accordion', 3.52, .5, 'f3 a3 c4', .34)
    run(t, 'marimba', 3.86, .085, 'c5 d5 c5 d5 e5 d5 e5 f5 e5 f5 g5 f5 a5', .40, .1, .2); run(t, 'pizz', 3.86, .17, 'c4 b3 c4 b3 c4 d4 e4', .42, .14, -.2)
    b_ = bars('Bb | C7 | F', 1.05, key='F', beats=4); b_.sing('ocarina', "l8 o5 d4 f4 b4 a g | g4 e4 c4 e4 | f1", loud=.50, double=('celesta', 12, .34)); b_.strum('uke', 'x.o.x.o.|x.o.x.o.|x-------', near=58, loud=.30); b_.bass('plucked', '1...5...|1...1...|1-------', loud=.56); b_.pad('glass', near=60, loud=.22); lay(t, 5.0, b_)
    put(t, 'celesta', 7.5, .8, 'a5 c6 f6', .26, roll=.09); return t


@made('piece', .86, 'A mountain of water goes under the boat')
def tale_storm():
    """Light at 1.5 and 5.1, thunder a second after each. She climbs until 3.7, stands on top, and goes down the other side. He sleeps."""
    t = clock('tale_storm', 7.4, hall=(2.6, 1.3, 4400, .42), echo=(.4, .30, 2200, .4), lufs=-16.5)
    for i in range(34): t.add('bows', .1 + i * .106, .12, n('d3') + (12 if i % 2 else 0), .20 + .010 * i, -.3 if i % 2 else .3, loose=0); t.add('bows', .1 + i * .106, .12, n('a3') + (0 if i % 2 else 12), .16 + .009 * i, .2, loose=0)
    put(t, 'deep', .1, 1.4, 'd1 d2', .56); put(t, 'deep', 1.5, 2.1, 'bb1', .58); put(t, 'horn', .5, .9, 'd3 a3', .40); put(t, 'horn', 1.5, .9, 'bb2 f3 d4', .56); put(t, 'horn', 2.5, 1.1, 'g2 d3 bb3', .58); [beat(t, 'skin', x, y) for x, y in ((.1, .4), (.8, .4), (1.5, .8), (2.5, .9), (2.9, .4), (3.1, .5), (3.3, .6), (3.5, .7))]
    run(t, 'strings', 2.2, .19, 'd4 e4 f4 g4 a4 bb4 c5 c#5', .34, .3, grow=.6); run(t, 'brass', 2.2, .19, 'd3 e3 f3 g3 a3 bb3 c4 c#4', .34, .2, grow=.8); beat(t, 'swell', 2.2, .6)
    put(t, 'brass', 3.72, 1.0, 'bb2 f3 bb3 d4', .62); put(t, 'choir', 3.72, 1.6, 'bb3 d4 f4 bb4', .54); put(t, 'strings', 3.72, 1.5, 'bb2 f3 d4 d5', .40); put(t, 'deep', 3.72, 1.3, 'bb1', .66); beat(t, 'cymbal', 3.72, .60); beat(t, 'kick', 3.72, .8)
    run(t, 'bows', 4.45, .085, 'd5 c5 bb4 a4 g4 f4 e4 d4 c4 bb3 a3 g3', .36, .12, grow=-.2); put(t, 'brass', 5.1, .5, 'g2 d3 g3 bb3', .48); put(t, 'deep', 5.1, 1.0, 'g1', .56); beat(t, 'skin', 5.1, .7)
    put(t, 'choir', 5.6, 1.6, 'a2 e3 a3', .22); put(t, 'deep', 6.1, 1.2, 'd1', .5)
    for i, x in enumerate('a4 f4 d4'.split()): put(t, 'musicbox', 5.75 + i * .42, 1.2, x, .44, main=True)
    return t


@made('piece', .80, 'Morning, a bandage, and every fish')
def tale_waking():
    t = clock('tale_waking', 8.4, hall=(2.0, 1.1, 4800, .34), echo=(.5, .34, 2600, .5), lufs=-19)
    put(t, 'glass', .1, 2.4, 'g3 d4 b4', .30); put(t, 'choir', .1, 1.8, 'g3 d4', .16)
    a = bars('G | Em7 | C | D7', 1.5, key='G', beats=3); a.sing('nylon', 'l8 o4 b4 >d4 g4 | f4 e2 | e4 g4 e4 | d2 r4'.replace('f4 e2', 'e4 d2'), loud=.62, legato=1.4, double=('celesta', 12, .28)); a.arp('nylon', '0.1.2.', near=55, loud=.32, pan=-.2); a.bass('round', '1-----', loud=.40); a.pad('strings', near=55, loud=.16); lay(t, .5, a)
    put(t, 'pizz', 3.75, .14, 'g3', .5); put(t, 'pizz', 3.95, .14, 'b3', .42); put(t, 'reed', 4.2, .3, 'd3', .26)
    put(t, 'nylon', 6.6, 1.6, 'g2 d3 b3 d4 g4', .40, roll=.08); put(t, 'glass', 6.6, 1.6, 'g3 b3 d4', .22); put(t, 'celesta', 7.0, 1.2, 'd6 g6', .24, roll=.12); return t


@made('piece', .78, 'Morning again')
def tale_again():
    t = clock('tale_again', 2.2, hall=(1.8, 1.0, 4800, .32), lufs=-19.5)
    put(t, 'nylon', .1, 1.0, 'g2 d3 b3 d4', .44, roll=.07); put(t, 'glass', .1, 1.9, 'g3 d4 b4', .24); run(t, 'nylon', .62, .24, 'g4 b4 d5', .50, .9, main=True); put(t, 'celesta', 1.35, .8, 'g5 d6', .24, roll=.08); return t


RIDE = 'l8 o5 d4 e8 f4 a8 | b4 a8 f4 e8 | f4 e8 d4 <b8 | >d4. e4.'                   # five notes, as they are played where he was first drawn


@made('piece', .92, 'Ink comes over the water')
def tale_ink():
    """Bells; a wave from .4 to 1.7; before the moon until 2.9; round the boat from 3.4 to 6.5; and at 7.5 he stands there."""
    t = clock('tale_ink', 11, hall=(3.0, 1.4, 5400, .44), echo=(.42, .34, 2800, .5), lufs=-16.8)
    put(t, 'deep', .1, 1.7, 'd2', .46); put(t, 'glass', .1, 1.9, 'd4 a4 e5', .26); [put(t, 'chimes', x, 1.2, y, .22 + .03 * i, -.4 + .2 * i) for i, (x, y) in enumerate(((.15, 'a5'), (.48, 'd6'), (.86, 'a5'), (1.16, 'e6'), (1.42, 'f#6')))]
    run(t, 'harp', .45, .072, 'd3 e3 f#3 a3 b3 d4 e4 f#4 a4 b4 d5 e5 f#5 a5 b5 d6', .36, .9, grow=.6); beat(t, 'swell', .5, .6); [beat(t, 'skin', 1.0 + i * .1, .18 + .06 * i) for i in range(8)]
    put(t, 'horn', 1.8, 1.2, 'd3 a3 d4 f#4', .62); put(t, 'choir', 1.8, 1.3, 'd4 f#4 a4 d5', .56); put(t, 'strings', 1.8, 1.3, 'd3 a3 f#4 d5', .40); put(t, 'deep', 1.8, 1.1, 'd2', .68); put(t, 'chimes', 1.8, 1.6, 'd5 f#5 a5 d6', .34, roll=.05); beat(t, 'cymbal', 1.8, .56); beat(t, 'kick', 1.8, .7)
    run(t, 'flute', 2.55, .085, 'a4 b4 d5 e5 f#5 a5 b5 d6', .46, .12, grow=.3)
    a = bars('D | Bm7 | Bm7 | D', .775, key='D', beats=3); a.sing('ocarina', RIDE, loud=.66, double=('marimba', 12, .80)); a.arp('marimba', '012012', near=57, loud=.42, pan=-.3); a.strum('lute', 'x..o..', near=57, loud=.30); a.bass('plucked', '1..5..', loud=.74); a.pad('strings', near=57, loud=.26); a.pad('choir', near=60, count=2, loud=.22)
    a.drum('skin', 'x.ox.o', .52); a.drum('conga', '.oi.oi', .34); a.drum('wood', 'o.io.i', .30, .3); a.drum('bells', 'i..i..', .30); lay(t, 3.4, a)
    run(t, 'harp', 6.5, .062, 'd4 e4 f#4 a4 b4 d5 e5 f#5 a5 b5 d6 e6 f#6 a6', .38, .8, grow=.4); beat(t, 'swell', 6.55, .5); [beat(t, 'skin', 6.75 + i * .1, .25 + .07 * i) for i in range(7)]
    put(t, 'brass', 7.5, 1.1, 'g2 d3 g3 b3', .54); put(t, 'choir', 7.5, 1.9, 'g3 b3 d4 f#4', .46); put(t, 'strings', 7.5, 1.7, 'g2 d3 b3 f#4', .36); put(t, 'deep', 7.5, 1.4, 'g1', .66); beat(t, 'cymbal', 7.5, .44); beat(t, 'kick', 7.5, .7)
    for i, (x, l) in enumerate((('b4', .30), ('a4', .30), ('f#4', .62), ('e4', .30), ('f#4', .30), ('d4', 1.3))): at = 8.35 + (0, .32, .64, 1.28, 1.6, 1.92)[i]; put(t, 'flute', at, l, x.replace('4', '5'), .46, main=True); put(t, 'marimba', at, l, x, .40)
    put(t, 'harp', 9.0, 1.6, 'a2 e3 c#4 e4', .30, roll=.06); put(t, 'glass', 9.0, 1.2, 'a3 c#4 e4', .22); put(t, 'harp', 10.27, 1.6, 'd3 a3 d4 f#4 a4', .38, roll=.06); put(t, 'glass', 10.2, 1.6, 'd4 f#4 a4', .26); put(t, 'chimes', 10.3, 1.6, 'd6 a6', .20, roll=.1); return t


# ---- noises ---------------------------------------------------------------------------------------------------------------------------------
def hoof(seed, wet=1.0):
    """A hoof that comes down on water and does not go in: a knock, a small ring of drops, and a bell."""
    d = Din(.7).add(thump(.12, 210, 92, .55, seed, 1200)); d.add(Din(.35).hiss(fall(.30 * wet, .004, .16), 'pink', seed=seed + 3).band([(0, 1500), (.2, 700)], .9), .012)
    for i in range(3): d.add(Din(.12).tone('sine', [(0, 620 + 170 * i), (.08, 1050 + 210 * i)], fall(.16 * wet, .004, .07)), .05 + i * .035)
    return d


@made('noise', .42, 'A hoof on the water, with its bell')
def hoof_bell(): return ping(hoof(4), key('A6'), .24, .5, .01, ((1, 1), (2.41, .42), (3.9, .16)))


@made('noise', .46, 'Hooves and bells, far out')
def hoof_far():
    d = Din(2.0); r = random.Random(6)
    for i, at in enumerate((0, .17, .30, .62, .79, .92, 1.24, 1.41, 1.54)): d.add(hoof(10 + i, .7), at, .30 + .05 * (i // 3)); ping(d, key('A6' if i % 3 else 'E6'), .10 + .012 * i, .5, at + .01, ((1, 1), (2.41, .4)))
    return room(d.low(3600), (2.0, 1.3, 3000, .45))


@made('noise', .62, 'Ink says something')
def ink_call():
    """Half a neigh and half something one hears in a shell."""
    f = [(0, 330), (.16, 640), (.42, 520), (.8, 590), (1.5, 210)]; d = throat(1.7, f, flat(1, .05, .9, .7), ((900, 1.6, 1), (2100, 2.6, .45), (430, 1.6, .5)), .5, [(0, 13), (1.4, 8)], .14, 'saw', 6, 3000)
    d.add(Din(1.7).tone('sine', [(t, v * 1.5) for t, v in f], flat(.26, .08, .9, .7), wobble=24, often=9)); ping(d, key('D6'), .10, .9, .1, ((1, 1), (2.7, .3))); return room(d, (1.8, 1.2, 3200, .30))


@made('noise', .60, 'Ink sneezes')
def ink_sneeze():
    d = Din(1.5)
    for i, at in enumerate((0, .24)): d.add(throat(.24, [(0, 420 + 90 * i), (.2, 640 + 120 * i)], flat(.45, .06, .08, .08), ((900, 1.6, 1), (2100, 2.4, .4)), .3, 20, .5, 'saw', 3 + i, 2600), at)
    d.add(Din(.5).hiss(fall(.95, .004, .30, deep=5), 'white', seed=5).band([(0, 3400), (.3, 900)], .8), .54).add(throat(.4, [(0, 760), (.3, 240)], fall(.9, .005, .32, deep=4), ((1000, 1.5, 1), (420, 1.8, .6)), .4, 22, .3, 'saw', 4, 2800), .54)
    r = random.Random(7)
    for i in range(12): f = r.uniform(500, 1200); d.add(Din(.14).tone('sine', [(0, f), (.1, f * 1.7)], fall(.22, .004, .09)), .66 + i * .045 + r.uniform(0, .02))
    return d


@made('noise', .56, 'Ink eats a shell and thinks about it')
def ink_munch():
    d = Din(1.5); r = random.Random(3)
    for at, loud in ((0, .9), (.30, .7), (.56, .6), (.98, .4)):
        for i in range(9): d.add(Din(.04).hiss(fall(r.uniform(.3, .9) * loud, .0005, .016), seed=r.randrange(999)).band(r.uniform(1400, 4600), 1.8), at + r.uniform(0, .10))
        d.add(thump(.10, 170, 90, .4 * loud), at)
    return d.add(ping(Din(.6), key('E6'), .16, .4, 0, ((1, 1), (2.7, .3))), .98)


@made('noise', .50, 'Ink sighs, at length')
def ink_sigh():
    d = Din(1.7).hiss([(0, 0), (.25, .30), (.6, .42), (1.5, 0)], 'pink', seed=9).band([(0, 700), (.4, 980), (1.5, 320)], 1.0)
    return d.add(throat(1.5, [(0, 190), (.3, 220), (1.4, 104)], flat(.55, .2, .5, .7), ((480, 1.6, 1), (1000, 2.4, .3)), .3, 14, .2, 'saw', 5, 1500), .06).low(2600)


@made('noise', .78, 'A gun that has been fired by the book')
def fleet_gun():
    d = Din(1.9).add(thump(.7, 150, 34, 1.0, 3, 900)).add(Din(.6).hiss(fall(.95, .001, .34, deep=5), 'white', seed=8).low([(0, 5200), (.35, 500)])).add(Din(1.8).hiss(fall(.42, .02, 1.5, .08, deep=4), 'brown', seed=9).low(420))
    return room(d.press(1.4), (1.9, 1.2, 1500, .28))


@made('noise', .74, 'Overdue: the rest of the day is stamped')
def fleet_hit():
    """A heavy stamp comes down on a wooden deck, and a till opens somewhere."""
    d = Din(1.9).add(thump(.5, 190, 40, 1.0, 4, 1100)).add(Din(.3).hiss(fall(.9, .0006, .12), 'white', seed=3).band([(0, 2600), (.1, 900)], .8)); r = random.Random(4)
    for i in range(10): d.add(Din(.06).tone('tri', r.uniform(240, 620), fall(.5, .001, .04)), .03 + i * .045 + r.uniform(0, .02))
    ping(d, key('E6'), .30, .7, .52, ((1, 1), (2.76, .4), (5.4, .2))); ping(d, key('B6'), .24, .8, .62, ((1, 1), (2.76, .4), (5.4, .2))); return room(d, (1.4, 1.1, 2600, .20))


@made('noise', .60, 'Different district')
def fleet_off():
    """An accordion that has lost interest."""
    d = Din(1.4)
    for i, (at, f, long) in enumerate(((0, 330, .20), (.26, 311, .20), (.52, 294, .72))):
        line = [(0, f), (long * .5, f), (long, f * (.80 if i == 2 else .98))]
        for k, p in ((1, .30), (1.5, .20), (2.01, .14)): d.add(Din(long + .1).tone('pulse', [(t, v * k) for t, v in line], flat(p, .02, long * .6, long * .36), duty=.42, wobble=10, often=6), at)
    return d.low(2600)


if __name__ == '__main__':
    asked = sys.argv[1:]
    if asked[:1] == ['judge']: P.judge(asked[1:] or list(P.ALL))
    elif asked[:1] == ['--hand']:
        for name in asked[1:]: print(name, f'{P.make(name):.4f}', flush=True)
    else:
        todo = asked or list(P.ALL); hands = min(4, len(todo)); long = {}
        busy = [subprocess.Popen([sys.executable, os.path.abspath(__file__), '--hand'] + todo[i::hands], stdout=subprocess.PIPE, text=True) for i in range(hands)]
        for p in busy: long.update(x.split() for x in p.communicate()[0].splitlines()); assert p.returncode == 0
        for name in todo: kind, _, loud, what = P.ALL[name]; print(f'{name},{kind},{loud:.2f},{long[name]},' + (f'"{what}"' if ',' in what else what))
