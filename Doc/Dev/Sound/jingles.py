"""The short pieces: they belong to one moment and end by themselves. Where a scene has its own clock, the notes are written down in seconds
(a tempo of 60), and the numbers are the ones of that scene.
"""
import random
from band import Tune, KIT, AT

JINGLES = {}
P = dict(c=0, d=2, e=4, f=5, g=7, a=9, b=11)


def jingle(f): JINGLES[f.__name__] = f; return f


def n(name):
    """'eb4' -> 63"""
    return 12 * (int(name[-1]) + 1) + P[name[0]] + name[1:-1].count('#') - name[1:-1].count('b')


def clock(name, seconds, **k):
    t = Tune(name, 60, **k); t.now, t.here, t.at, t.book, t.plan = [], 0.0, seconds, [(0, seconds, 'C')], [(0, seconds, 'C')]; return t


def put(t, voice, at, long, names, loud=.6, pan=0.0, roll=0.0, main=False):
    """These notes together, or one shortly after the other."""
    for i, name in enumerate(names.split()):
        t.add(voice, at + i * roll, max(.03, long - i * roll), n(name), loud, pan + (.12 * (i % 3 - 1) if roll else 0), loose=0)
        if main: t.sung.append((at + i * roll, long, n(name)))
    return t


def run(t, voice, at, step, names, loud=.6, long=None, pan=0.0, grow=0.0, main=False):
    """One after the other."""
    got = names.split()
    for i, name in enumerate(got):
        if name == '.': continue
        for one in name.split('+'): t.add(voice, at + i * step, long or step, n(one), loud * (1 + grow * i / len(got)), pan, loose=0)
        if main: t.sung.append((at + i * step, step, n(name.split('+')[-1])))
    return t


def beat(t, what, at, loud=.6): t.add('drums', at, .5, KIT[what], loud, AT[what], loose=0); return t


@jingle
def opening():
    """Before a boss: the floor hums, something draws breath, it roars (1.62), it is given a title (2.45), and the fight may begin (4.6)."""
    t = clock('opening', 4.6, hall=(1.9, 1.1, 4600, .34), lufs=-16.5)
    for i in range(14): t.add('bows', i * .116, .13, n('e2') + 12 * (i % 2), .26 + .03 * i, -.2, loose=0); t.add('bows', i * .116, .13, n('b2') + 12 * (i % 2), .22 + .025 * i, .2, loose=0)
    put(t, 'horn', .45, .62, 'e3 b3', .46); put(t, 'horn', 1.05, .5, 'f3 c4', .52)
    for i, d in enumerate((0, .45, .80, 1.05, 1.2, 1.3, 1.4, 1.48, 1.55)): beat(t, 'skin', d, .26 + .05 * i)
    run(t, 'bows', 1.20, .0525, 'b3 c4 d#4 e4 f#4 g4 a4 b4', .46, .07, grow=.5)
    beat(t, 'cymbal', 1.62, .5); beat(t, 'kick', 1.62, .8); beat(t, 'skin', 1.62, .8); put(t, 'brass', 1.62, .30, 'e3 b3 e4 g4 b4', .56); put(t, 'horn', 1.62, .75, 'e2 b2 e3', .50); put(t, 'strings', 1.7, .8, 'e3 b3 g4', .26)
    beat(t, 'kick', 2.45, .8); beat(t, 'skin', 2.45, .7); put(t, 'brass', 2.45, .52, 'c3 g3 c4 e4 g4', .62); put(t, 'deep', 2.45, .6, 'c2', .7); put(t, 'pulse', 2.45, .5, 'g4 e5', .28)
    beat(t, 'skin', 3.08, .55); put(t, 'brass', 3.08, .52, 'd3 a3 d4 f#4 a4', .62); put(t, 'deep', 3.08, .6, 'd2', .7); put(t, 'pulse', 3.08, .5, 'a4 f#5', .30)
    beat(t, 'kick', 3.71, .7); put(t, 'brass', 3.71, .8, 'b2 f#3 b3 d#4 a4', .62); put(t, 'deep', 3.71, .85, 'b1', .7); put(t, 'pulse', 3.71, .8, 'b4 a5', .30); put(t, 'strings', 3.0, 1.6, 'a3 d4 f#4', .26)
    for i in range(6): beat(t, 'snare', 3.985 + i * .1025, .26 + .055 * i)
    return t


@jingle
def victory():
    """A boss has fallen: the first bars of the town's tune, quick and proud."""
    t = Tune('victory', 152, key='G', hall=(1.8, 1.1, 5000, .32), lufs=-16.5)
    with t.part('G | C D | G D/F# | Em C D | G | G'):
        a = "l8 o4 b16 b16 b b a b4 >d4 | e4 g4 a4 f4 | b4. a b4 >d4 | <b4 g4 e4 a4 | g2. r4 | r1"
        t.sing('brass', a, loud=.62, double=('pulse', 12, .52)); t.pad('horn', near=55, loud=.42); t.pad('strings', near=60, count=4, loud=.26); t.bass('wave', '1.1.1.1.|1.1.1.1.|1.1.1.1.|1.1.1.1.|1-------|........', near=40, loud=.66)
        t.drum('snare', 'o.ooo.o.|o.ooo.o.|o.ooo.o.|o.ooo.oo|x.......|........', .34); t.drum('kick', 'x...x...|x...x...|x...x...|x...x...|x.......|........', .5); t.drum('cymbal', '........|........|........|........|x.......|........', .34); t.arp('chimes', '........|........|........|........|3.4.5...|........', near=72, loud=.34)
    return t


@jingle
def joy():
    """The dance of a hero who has got a boss's heart: a jig, an eighth to every .14 of a second."""
    t = Tune('joy', 60 / .28, key='G', hall=(1.2, .8, 5200, .24), lufs=-17)
    with t.part('G | C D | G | D7 | G'):
        a = "l8 o5 b' a' b4 d4 e4 | g4 a4 f4 d4 | b' a' b4 >d4 <b4 | a' b' a' f' d4 f4 | g2 r2"
        t.sing('whistle', a, loud=.60, double=('square', -12, .62)); t.strum('uke', '..x...x.|..x...x.|..x...x.|..x...x.|x.......', near=60, loud=.42); t.bass('wave', '1...5...|1...5...|1...5...|1...5...|1.......', loud=.66)
        t.drum('kick', 'x...x...|x...x...|x...x...|x...x...|x.......', .44); t.drum('clap', '..o...o.|..o...o.|..o...o.|..o...oo|........', .30); t.drum('shaker', 'oioioioi|oioioioi|oioioioi|oioioioi|........', .26); t.arp('celesta', '........|........|........|........|2.3.4...', near=74, loud=.40)
    return t


@jingle
def levelup():
    t = clock('levelup', 1.5, hall=(1.3, .9, 5600, .30), lufs=-17)
    run(t, 'pulse', 0, .072, 'g4 b4 d5 g5 b5 d6', .50, .10, main=True); run(t, 'celesta', .036, .072, 'g5 b5 d6 g6 b6 d7', .36, .3)
    put(t, 'pulse', .47, .62, 'b4 d5 g5', .36); put(t, 'square', .47, .62, 'g3 d4', .34); put(t, 'celesta', .47, .9, 'g5 b5 d6 g6', .34, roll=.03); put(t, 'wave', .47, .5, 'g2', .6); beat(t, 'triangle', .47, .3); return t


@jingle
def skillup():
    """The hand has learned something: the same climb in small, on a music box, home on .36."""
    t = clock('skillup', 1.15, hall=(1.5, 1.0, 5000, .34), lufs=-19)
    run(t, 'ocarina', 0, .12, 'd5 g5 b5', .42, .14, main=True); run(t, 'musicbox', 0, .12, 'd5 g5 b5', .44, .5)
    put(t, 'ocarina', .36, .5, 'd6', .40, main=True); put(t, 'musicbox', .36, .7, 'b5 d6 g6', .36, roll=.035); put(t, 'harp', .36, .7, 'g3 d4 b4', .42, roll=.02); put(t, 'round', .36, .45, 'g2', .4); return t


@jingle
def faint():
    """A hero falls: down the stairs of the town's tune, and it stays open."""
    t = clock('faint', 2.6, hall=(2.2, 1.1, 3600, .42), lufs=-18)
    for at, long, name in ((0, .26, 'b4'), (.26, .26, 'a4'), (.52, .30, 'g4'), (.84, .34, 'e4'), (1.2, .40, 'd4'), (1.62, .95, 'c4')): put(t, 'square', at, long, name, .52, main=True); put(t, 'ocarina', at, long, name, .30)
    put(t, 'strings', 0, 1.15, 'e3 g3 b3', .30); put(t, 'strings', 1.2, 1.35, 'c3 f3 ab3', .32); put(t, 'wave', 0, .5, 'e2', .5); put(t, 'wave', 1.62, .9, 'f2', .55); beat(t, 'skin', 1.62, .5); return t


@jingle
def goodnight():
    """Going to bed. The music box runs down."""
    t = clock('goodnight', 3.4, hall=(2.8, 1.3, 4000, .46), lufs=-19)
    for at, name in ((0, 'd5'), (.34, 'c5'), (.70, 'b4'), (1.10, 'g4'), (1.56, 'a4'), (2.12, 'g4')): put(t, 'musicbox', at, 1.2, name, .56, main=True)
    put(t, 'glass', 0, 1.1, 'g3 b3 e4', .34); put(t, 'glass', 1.05, 1.0, 'c4 e4 g4', .34); put(t, 'glass', 2.1, 1.2, 'g3 b3 d4', .36); put(t, 'round', 0, 1.0, 'e2', .4); put(t, 'round', 1.1, .9, 'c2', .4); put(t, 'round', 2.12, 1.1, 'g2', .42); return t


@jingle
def morning():
    """The shutters open: the same notes the other way up."""
    t = clock('morning', 3.6, hall=(1.7, 1.0, 5200, .32), lufs=-18.5)
    run(t, 'harp', 0, .11, 'g3 d4 g4 b4 d5 g5', .46, .9)
    for at, long, name in ((.66, .30, 'd5'), (.96, .30, 'g5'), (1.26, .30, 'a5'), (1.56, .62, 'b5'), (2.18, .30, 'a5'), (2.48, .9, 'g5')): put(t, 'ocarina', at, long, name, .56, main=True)
    put(t, 'strings', .2, 1.3, 'g3 b3 d4', .24); put(t, 'strings', 1.5, .75, 'c4 e4 g4', .24); put(t, 'strings', 2.2, 1.2, 'g3 b3 d4', .26); put(t, 'wave', 1.56, .55, 'c3', .5); put(t, 'wave', 2.18, .28, 'd3', .5); put(t, 'wave', 2.48, .8, 'g2', .55); run(t, 'celesta', 2.5, .09, 'd6 g6 b6', .30, .5); return t


@jingle
def logo():
    """While the name of the studio is written: star .95, circle 1.10, moon 2.15, pour 2.55, write 2.95, lights 3.55, games 4.6, motto 5.25, settled 7.2."""
    t = clock('logo', 9.0, hall=(3.0, 1.35, 5200, .46), echo=(.375, .38, 3000, .5), lufs=-19)
    put(t, 'glass', 0, 2.3, 'bb2 f3', .34); put(t, 'chimes', .95, 1.5, 'f6', .40); put(t, 'celesta', .95, 1.0, 'f6 c7', .34, roll=.05)
    run(t, 'harp', 1.10, .075, 'bb3 c4 d4 f4 g4 bb4 c5 d5 f5 g5 bb5 c6 d6', .40, .8, grow=.25); put(t, 'glass', 2.1, 1.6, 'bb3 d4 a4', .40); put(t, 'deep', 2.15, 1.35, 'bb1', .5); put(t, 'chimes', 2.15, 1.5, 'd5 a5', .30)
    run(t, 'harp', 2.55, .05, 'a5 g5 f5 d5 c5 bb4 g4 f4', .34, .6)
    for at, long, name in ((2.95, .2, 'd5'), (3.15, .2, 'c5'), (3.35, .4, 'd5'), (3.75, .4, 'f4'), (4.15, .4, 'g4'), (4.60, .4, 'bb4'), (5.00, 1.2, 'c5'), (6.35, .28, 'd5'), (6.63, .28, 'c5'), (6.91, .29, 'f5'), (7.2, 1.5, 'bb5')): put(t, 'ocarina', at, long, name, .56, main=True); put(t, 'square', at, long, name, .16)
    put(t, 'strings', 3.5, 1.05, 'g3 bb3 eb4', .32); put(t, 'strings', 4.55, .7, 'f3 bb3 d4', .32); put(t, 'strings', 5.2, 1.15, 'f3 a3 c4', .34); put(t, 'strings', 6.3, .9, 'eb3 g3 bb3', .34); put(t, 'strings', 7.15, 1.7, 'f3 bb3 d4 f4', .36)
    for at, long, name in ((3.55, 1.0, 'eb2'), (4.6, .6, 'bb1'), (5.25, 1.0, 'f2'), (6.35, .8, 'eb2'), (7.2, 1.5, 'bb1')): put(t, 'deep', at, long, name, .55)
    run(t, 'celesta', 4.6, .12, 'bb5 d6 f6 bb6 f6', .30, .6); run(t, 'harp', 5.25, .11, 'f3 a3 c4 f4 a4 c5 f5', .34, .8); run(t, 'harp', 7.2, .07, 'bb2 f3 bb3 d4 f4 bb4 d5 f5 bb5', .40, 1.4); put(t, 'chimes', 7.2, 1.7, 'd6 f6', .28); return t


@jingle
def summon_call():
    """The heart rises (1.1), bursts, and shapes run past, slower and slower (4.4), until one stays (.7)."""
    t = clock('summon_call', 6.2, hall=(2.2, 1.2, 4600, .36), echo=(.22, .34, 2600, .4), lufs=-18)
    run(t, 'harp', 0, .078, 'a3 c4 e4 a4 b4 c5 e5 a5 b5 c6 e6 a6 b6 c7', .36, .5, grow=.6); put(t, 'choir', 0, 1.15, 'a3 e4', .30); beat(t, 'swell', .1, .4); beat(t, 'cymbal', 1.1, .36); beat(t, 'skin', 1.1, .7)
    steps, cycle = 21, 'a4 e5 c5 a5 e5 b5 g4 d5 b4 g5 d5 b5 f4 c5 a4 f5 c5 a5 g#4 e5 b4 g#5'.split()
    for i in range(steps):
        at = 1.1 + 4.4 * (1 - (1 - i / steps) ** (1 / 2.7)); after = 1.1 + 4.4 * (1 - (1 - min(1, (i + 1) / steps)) ** (1 / 2.7)); t.add('pulse', at, max(.05, min(.5, (after - at) * .8)), n(cycle[i]), .40 + .01 * i, .3 * (-1) ** i, loose=0); t.add('wave', at, .09, n(cycle[i]) - 24, .34, 0, loose=0); t.sung.append((at, .1, n(cycle[i])))
    put(t, 'strings', 1.1, 2.0, 'a3 c4 e4', .26); put(t, 'strings', 3.05, 1.4, 'f3 a3 c4', .28); put(t, 'strings', 4.4, 1.75, 'e3 a3 b3', .30); put(t, 'deep', 1.1, 1.9, 'a1', .5); put(t, 'deep', 3.05, 1.35, 'f1', .5); put(t, 'deep', 4.4, 1.75, 'e2', .52)
    for i in range(9): beat(t, 'skin', 5.45 + i * .085, .18 + .045 * i)
    return t


@jingle
def summon_eyes():
    """Two eyes in the dark."""
    t = clock('summon_eyes', 1.4, hall=(1.8, 1.1, 4200, .36), lufs=-17.5)
    beat(t, 'skin', 0, .8); beat(t, 'kick', 0, .7); put(t, 'horn', 0, 1.2, 'e2 b2 e3', .55); put(t, 'choir', .05, 1.2, 'e4 b4', .30); put(t, 'chimes', .16, 1.0, 'b5 e6', .34, roll=.09)
    for i in range(10): t.add('bows', .3 + i * .095, .10, n('g#4') + (i % 2) * 3, .16 + .035 * i, .15, loose=0)
    return t


@jingle
def summon_come():
    """Somebody has come."""
    t = Tune('summon_come', 116, key='A', hall=(2.0, 1.1, 5200, .34), lufs=-16.5)
    with t.part('A | D E | F#m D | A | A'):
        a = "l8 o5 c8. c16 c <b >c4 <e4 | f4 a4 b4 g4 | >c4. <b a4 b4 | >c2. r4 | r1"
        t.sing('brass', a, loud=.60, double=('pulse', 12, .46)); t.pad('strings', near=57, count=4, loud=.34); t.pad('horn', near=52, loud=.36); t.arp('harp', '01234567|01232123|01234321|01234567|........', near=57, loud=.36, wide=.3); t.bass('wave', '1.1.5.1.|1.1.1.1.|1.1.1.1.|1-------|........', near=40, loud=.62)
        t.drum('cymbal', 'x.......|........|........|x.......|........', .36); t.drum('skin', 'x.....oo|x...x...|x...x.oo|x.......|........', .46); t.arp('chimes', '4.......|........|........|3.4.5...|........', near=71, loud=.34)
    return t


@jingle
def summon_quiet():
    """Nobody has."""
    t = clock('summon_quiet', 2.6, hall=(2.6, 1.2, 3800, .44), lufs=-20)
    for at, long, name in ((0, .45, 'e5'), (.5, .45, 'd5'), (1.0, 1.3, 'b4')): put(t, 'ocarina', at, long, name, .50, main=True)
    put(t, 'glass', 0, 1.0, 'g3 c4 e4', .34); put(t, 'glass', 1.0, 1.5, 'e3 g3 b3', .34); put(t, 'round', 0, .9, 'c2', .4); put(t, 'round', 1.0, 1.3, 'e2', .42); return t


@jingle
def found():
    """A chest is open."""
    t = clock('found', 1.5, hall=(1.4, 1.0, 5600, .30), lufs=-17.5)
    run(t, 'square', 0, .09, 'd4 g4 b4', .44, .10, main=True); put(t, 'square', .27, .20, 'd5', .46, main=True); put(t, 'square', .47, .72, 'g5', .46, main=True); put(t, 'pulse', .27, .20, 'f#4 a4', .26); put(t, 'pulse', .47, .72, 'b4 d5', .26); put(t, 'wave', .27, .18, 'd3', .55); put(t, 'wave', .47, .6, 'g2', .55); run(t, 'celesta', .50, .07, 'g6 b6 d7 g7', .30, .5); return t
