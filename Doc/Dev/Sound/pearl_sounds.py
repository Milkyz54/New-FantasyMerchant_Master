"""The music and the noises of Pearlmere, made with the game's own band. All of it was written for this game, and nearly all of it grows out
of five notes: the lullaby Nerissa sings to the whale under the city (A C E D C). By night one hears it whole, by day it hides in a waltz, in
the throne hall it is in a hurry, and once the blue is gone the waltz has lost its strings and some of its notes.

    python3 pearl_sounds.py              makes everything: Tunes, Pieces and Airs as .mp3, Noises as .wav, below Assets/Resources/Sound
    python3 pearl_sounds.py NAME...      only these
    python3 pearl_sounds.py judge        says what an ear would mind in the tunes, and draws each of them if S is set

What goes into Assets/Resources/Data/Sounds.csv is printed at the end; how loud each one is stays as it stands there.
"""
import ctypes, math, os, random, subprocess, sys, tempfile, wave
from pathlib import Path
from band import Tune, shift
from chip import Din, Mix, RATE
from jingles import beat, clock, n, put, run
from noises import breathing, fall, flat, key, ping, round_, throat

OUT = Path(__file__).resolve().parents[3] / 'Assets/Resources/Sound'
FOLDER = dict(tune='Tunes', air='Airs', piece='Pieces', noise='Noises')
ALL = {}


def made(kind, loud, what):
    def put_(f): ALL[f.__name__] = (kind, f, loud, what); return f
    return put_


# ---- what is sung ---------------------------------------------------------------------------------------------------------------------------
LULL = 'l4 o4 a >c e | d c2 | <a >c g | e2. | f e d | e c <a | a b >d | c2.'
LULL_CHORDS = 'Am | F | Am7 | C | Dm7 | Am | G | C'
LULL_ON = 'l4 o5 e g a | g4. e8 d4 | f a >c | <b2. | >c4. <b8 a4 | g4 e4 c4 | d4 e4 <b4 | a2.'
LULL_ON_CHORDS = 'C | Em7 | F | G | F | C/E | Em7 | Am'
PEARL = 'l8 o5 c4 e4 g4 | f4 e2 | c4 e4 a4 | g2. | a4. g f4 | e4 g4 c4 | d4 e4 f4 | d2. | c4 e4 g4 | f4 e2 | c4 e4 b4 | a2. | a4 >c4 <b4 | g4 e4 a4 | g4. f d4 | c2.'
PEARL_CHORDS = 'C | Fmaj7 | Am | Em7 | F | C/E | Dm7 | G | C | Fmaj7 | Cmaj7 | F | F | C/G | G7 | C'
CURRENT = 'l8 o5 e f g4 >c4 | <b a g2 | a b >c4 <e4 | g2. | f g a4 >c4 | <b4 a4 g4 | a g f4 d4 | g2.'
CURRENT_CHORDS = 'C | Em7 | Am | C/G | F | G | Dm7 | G7sus4 G7'
UP = 3                                                          # the city sings in E flat


@made('tune', .58, 'Pearlmere by day')
def pearl_day():
    """Lanterns, shells and somebody selling something: a waltz that rocks like the weed in the streets."""
    t = Tune('pearl_day', 126, beats=3, key='C', hall=(2.4, 1.2, 5400, .38), echo=(.48, .36, 2800, .5), lufs=-18.5)
    def rock(full): t.drum('shaker', 'o.io.i', .26); t.drum('conga', '...o.i' if full else '...i..', .24); t.drum('triangle', 'i.....|......', .16)
    with t.part(shift('C | Fmaj7 | C | G7sus4', UP), 'tide'):
        t.arp('harp', '012345|543210', near=60, loud=.46, wide=.4); t.pad('glass', near=60, loud=.30); t.bass('round', '1-----', loud=.46); t.arp('celesta', '......|...4.5|......|..6.4.', near=74, loud=.26, pan=.3)
    with t.part(shift(PEARL_CHORDS, UP), 'street'):
        t.sing('ocarina', PEARL, up=UP, loud=.70); t.arp('harp', '0.1.2.|0.2.1.', near=58, loud=.38, wide=.35); t.arp('marimba', '..1.2.', near=58, loud=.30, pan=-.3); t.pad('glass', near=60, loud=.20); t.bass('round', '1-----|1---5-', loud=.54); rock(False)
    with t.part(shift(CURRENT_CHORDS, UP), 'lanterns'):
        t.sing('flute', CURRENT, up=UP, loud=.62, double=('celesta', 12, .34)); t.arp('harp', '012343', near=58, loud=.36, wide=.4); t.pad('strings', near=58, loud=.24); t.bass('round', '1--5--', loud=.52); rock(True)
    with t.part(shift(PEARL_CHORDS, UP), 'street again'):
        t.sing('flute', PEARL, up=UP, loud=.60, double=('bows', -12, .44)); t.arp('harp', '012321', near=58, loud=.34, wide=.4); t.pad('choir', near=62, loud=.24); t.pad('strings', near=58, loud=.22); t.bass('round', '1-----|1---5-', loud=.56); t.arp('celesta', '......|...3.4', near=74, loud=.22, pan=.35); rock(True)
    with t.part(shift(LULL_CHORDS, UP), 'what sleeps below'):
        t.sing('musicbox', LULL, up=UP, loud=.52); t.sing('choir', LULL, up=UP - 12, loud=.36, main=False); t.arp('harp', '0.1.2.', near=58, loud=.30, wide=.35); t.pad('glass', near=58, loud=.24); t.bass('round', '1-----', loud=.46); t.drum('shaker', 'i..i..', .18)
    return t


@made('tune', .60, 'Pearlmere by night')
def pearl_night():
    """The lullaby itself, as it has been sung every evening for four hundred years."""
    t = Tune('pearl_night', 66, beats=3, key='C', hall=(3.4, 1.4, 4400, .50), echo=(.68, .40, 2400, .6), lufs=-19.5, roof=9500)
    with t.part('Am | Fmaj7 | C/G | G', 'lamps'):
        t.arp('harp', '012321', near=57, loud=.42, wide=.4); t.pad('glass', near=57, loud=.34); t.bass('round', '1-----', loud=.42); t.arp('celesta', '......|...4..|......|..5...', near=74, loud=.24, pan=.3)
    with t.part(LULL_CHORDS, 'lullaby'):
        t.sing('musicbox', LULL, up=12, loud=.56); t.arp('harp', '0.1.2.', near=57, loud=.36, wide=.35); t.pad('glass', near=57, loud=.32); t.bass('round', '1-----', loud=.46)
    with t.part(LULL_ON_CHORDS, 'and on'):
        t.sing('ocarina', LULL_ON, up=-12, loud=.52); t.sing('celesta', LULL_ON, loud=.24, main=False, pan=.3); t.arp('harp', '012321', near=57, loud=.34, wide=.4); t.pad('choir', near=57, loud=.24); t.bass('round', '1--5--', loud=.46)
    with t.part(LULL_CHORDS, 'everybody softly'):
        t.sing('choir', LULL, loud=.56); t.sing('flute', LULL, up=12, loud=.26, main=False, pan=-.2); t.sing('musicbox', LULL, up=24, loud=.16, main=False, pan=.35); t.arp('harp', '012321', near=57, loud=.32, wide=.4); t.pad('strings', near=57, loud=.20); t.bass('round', '1-----', loud=.48)
    return t


@made('tune', .55, 'Tide Palace')
def pearl_hall():
    """The queen is kind, and has eleven things to do before noon: the lullaby in quick steps, and a clock that will not stop."""
    t = Tune('pearl_hall', 76, beats=3, key='C', hall=(3.0, 1.4, 4800, .46), echo=(.59, .34, 2400, .5), lufs=-19)
    a = 'l8 o4 a >c e4. d | c4 <b4 a4 | f a >c4. <b | a4 g2 | e g b4. a | g4 e4 c4 | d f a4 g+4 | a2.'
    ac = 'Am | Am/G | Fmaj7 | C | Em7 | C | Dm7 E7 | Am'
    b = 'l8 o5 c4. d e4 | g4 e4 c4 | d4. e f4 | a4 f4 d4 | e4. f g4 | b4 g4 e4 | a4 a4 g+4 | e2.'
    bc = 'C | C/E | Dm7 | F | Em7 | G | Dm7 E7 | Am'
    def clockwork(): t.drum('wood', 'oioioi', .20, .3); t.drum('triangle', '......|....i.', .14)
    with t.part('Am | Fmaj7 | Am | E7sus4 E7', 'doors'):
        t.arp('harp', '012343', near=57, loud=.40, wide=.4); t.pad('choir', near=57, loud=.26); t.bass('deep', '1-----', loud=.46); clockwork()
    with t.part(ac, 'petitions'):
        t.sing('lute', a, loud=.74, legato=1.2); t.arp('pizz', '0.1.2.', near=55, loud=.30, pan=-.25); t.pad('strings', near=57, loud=.22); t.bass('round', '1---5-', loud=.46); clockwork()
    with t.part(bc, 'two chairs'):
        t.sing('horn', b, up=-12, loud=.56); t.sing('flute', b, loud=.34, main=False, pan=.2); t.arp('harp', '012321', near=57, loud=.34, wide=.4); t.pad('strings', near=57, loud=.26); t.pad('choir', near=60, count=2, loud=.18); t.bass('deep', '1--5--', loud=.48); t.drum('wood', 'oioioi', .14, .3)
    with t.part(ac, 'petitions again'):
        t.sing('lute', a, loud=.60, double=('celesta', 12, .44), legato=1.2); t.arp('harp', '0.1.2.', near=55, loud=.32, wide=.35); t.pad('strings', near=57, loud=.24); t.pad('horn', near=50, count=2, loud=.18); t.bass('round', '1---5-', loud=.48); clockwork()
    return t


@made('tune', .55, 'The drowned street of Aurethia')
def pearl_old():
    """Four hundred years of dust, and somebody who still knows which door was the bakery's."""
    t = Tune('pearl_old', 60, beats=3, key='C', hall=(4.2, 1.5, 3600, .56), echo=(.75, .44, 2000, .6), lufs=-20.5, roof=8000)
    with t.part('Am | Fmaj7 | Am | Em7', 'dust'):
        t.arp('glass', '0-----', near=60, loud=.30); t.arp('chimes', '3.....|......|..4...|......', near=70, loud=.20); t.bass('deep', '1-----', loud=.36); t.pad('glass', near=57, loud=.24)
    with t.part(LULL_CHORDS, 'doors'):
        t.sing('piano', LULL, loud=.58, legato=1.4); t.arp('piano', '0-2-1-', near=52, loud=.26, pan=-.2); t.pad('glass', near=57, loud=.24); t.bass('deep', '1-----', loud=.36)
    with t.part('F | C/E | Dm7 | Em7', 'a name over a door'):
        t.arp('harp', '0...1.|..2...', near=60, loud=.30, wide=.4); t.pad('choir', near=57, loud=.18); t.arp('chimes', '......|4.....|......|3.....', near=70, loud=.18); t.bass('deep', '1-----', loud=.34)
    with t.part(LULL_CHORDS, 'flour'):
        t.sing('musicbox', LULL, up=12, loud=.40); t.arp('piano', '0---1-', near=52, loud=.26); t.pad('glass', near=57, loud=.26); t.bass('deep', '1-----', loud=.36)
    return t


@made('tune', .52, 'Pearlmere without its blue')
def pearl_grey():
    """The same waltz. The strings have been bought, and with them every note that fell on them."""
    t = Tune('pearl_grey', 108, beats=3, key='C', hall=(1.4, .9, 3600, .26), lufs=-20, roof=8000)
    a = 'l8 o5 c4 e4 g4 | f4 r2 | c4 e4 a4 | g4 r2 | a4. g f4 | e4 r2 | d4 e4 f4 | d4 r2 | c4 e4 g4 | f4 r2 | c4 e4 r4 | a4 r2 | a4 >c4 <b4 | g4 r4 a4 | g4. f d4 | c4 r2'
    with t.part(shift('C5 | F5 | C5 | G5', UP), 'street'):
        t.bass('round', '1-----|1---5-', loud=.46); t.arp('marimba', '..1.2.', near=58, loud=.30); t.drum('wood', 'o.....', .16)
    with t.part(shift('C5 | F5 | A5 | E5 | F5 | C5 | D5 | G5 | C5 | F5 | C5 | F5 | F5 | C5 | G5 | C5', UP), 'what is left'):
        t.sing('thin', a, up=UP, loud=.50); t.arp('marimba', '..1.2.|......', near=58, loud=.26, pan=-.3); t.bass('round', '1-----', loud=.46); t.drum('wood', 'o.....|...i..', .16)
    with t.part(shift('Am | Dm7 | Am | Em7 | F | Dm7 | G5 | G5', UP), 'nobody notices'):
        t.sing('reed', 'l4 o4 a >c e | d r2 | <a >c r | e r2 | f e d | r2. | <a b >d | r2.', up=UP, loud=.40); t.arp('marimba', '0...1.', near=58, loud=.24, pan=-.3); t.bass('round', '1-----', loud=.42)
    return t


# ---- pieces: they belong to one scene, and the numbers are the seconds of that scene -----------------------------------------------------
def lay(t, at, tune):
    """A few bars at their own pace, laid into a piece that counts in seconds."""
    for note in tune.notes: note.start += at; t.notes.append(note)
    t.sung += [((at + tune.when(b)), l * 60 / tune.tempo, p) for b, l, p in tune.sung]; return t


def bars(chords, long, key='C', beats=3):
    """So many bars of this many seconds each."""
    t = Tune('bars', 60 * beats / long, beats=beats, key=key); t.part(chords); return t


@made('piece', .80, 'She sings, and somebody at the rail sings the other part')
def pearl_song():
    t = clock('pearl_song', 11, hall=(3.2, 1.4, 4800, .48), echo=(.72, .38, 2600, .5), lufs=-18.5)
    for i, name in enumerate('a4 c5 e5 d5 c5 e5 g5 e5 d5 c5 b4 a4'.split()):
        at, hers = .4 + i * .72, not (i > 3 and i % 2 == 1); long = 1.9 if i in (4, 11) else .80
        put(t, 'choir' if hers else 'ocarina', at, long, name, .62 if hers else .52, -.15 if hers else .25, main=True); put(t, 'celesta', at, .9, name.replace('5', '6').replace('4', '5'), .20, .2)
    for at, chord_ in ((.1, 'a2 e3 a3 c4'), (2.4, 'f2 c3 f3 a3'), (4.0, 'c3 g3 c4 e4'), (5.6, 'g2 d3 g3 b3'), (7.6, 'f2 c3 f3 a3'), (8.9, 'a2 e3 a3 c4')): put(t, 'harp', at, 2.2, chord_, .36, roll=.09); put(t, 'glass', at, 1.9, chord_, .24); put(t, 'deep', at, 1.6, chord_.split()[0], .40)
    return t


@made('piece', .85, 'Down, hand in hand, to the drowned street')
def pearl_dive():
    t = clock('pearl_dive', 22.5, hall=(3.6, 1.5, 4600, .52), echo=(.65, .42, 2400, .55), lufs=-18.5)
    run(t, 'harp', .15, .055, 'e6 d6 c6 a5 g5 e5 d5 c5 a4 g4 e4 d4 c4 a3', .42, .9); put(t, 'deep', .3, 2.6, 'a1', .5)
    a = bars('Am7 | Fmaj7 | Am7 | Cmaj7', 2.62)                 # the light goes, and it is not dark
    a.sing('flute', 'l4 o5 a >c e | d c2 | <a >c g | e2.', up=-12, loud=.60, double=('celesta', 12, .30)); a.arp('harp', '543210 432101', near=57, loud=.34, wide=.45); a.pad('glass', near=57, loud=.30); a.pad('choir', near=60, loud=.24); a.pad('strings', near=52, loud=.22); a.bass('deep', '1-----', loud=.50); a.arp('chimes', '......|..3...|......|4.....', near=74, loud=.20); lay(t, .9, a)
    b = bars('Dm7 | Am | G | Fmaj7', 2.55)                       # and there is a street
    b.sing('piano', 'l4 o5 f e d | e c <a | a b >d | c2.', loud=.56, legato=1.5); b.arp('piano', '0-2-1-', near=52, loud=.24, pan=-.2); b.pad('glass', near=57, loud=.28); b.bass('deep', '1-----', loud=.42); b.arp('chimes', '......|......|4.....|......', near=70, loud=.16); lay(t, 11.7, b)
    return t


@made('piece', .90, 'The Sea Gate opens and the city lights its windows')
def pearl_gate():
    """The gate moves at 1.7, the near windows come on at 5, those further back at 6.6 and 7.6, the palace at 9, and the name stands there at 12.4."""
    t = clock('pearl_gate', 20, hall=(3.4, 1.5, 5200, .48), echo=(.6, .36, 2600, .45), lufs=-16.5)
    put(t, 'deep', .1, 2.4, 'bb1', .60); put(t, 'choir', .3, 2.4, 'bb2 f3', .34); [beat(t, 'skin', at, p) for at, p in ((.2, .30), (.95, .36), (1.7, .7), (2.3, .5))]
    put(t, 'horn', 1.7, 1.1, 'bb2 f3 bb3', .50); put(t, 'strings', 2.2, 2.8, 'bb2 f3 c4 eb4', .32); beat(t, 'swell', 2.2, .4)
    for at, names, base in ((5.0, 'eb4 g4 bb4 eb5 g5', 'eb2'), (6.6, 'f4 ab4 c5 f5 ab5', 'ab2'), (7.7, 'g4 bb4 d5 g5 bb5', 'g2'), (9.0, 'ab4 c5 eb5 ab5 c6 eb6 g6', 'bb2')):
        run(t, 'celesta', at, .11, names, .40, .9, .2); run(t, 'harp', at, .11, names, .46, .9, -.2); put(t, 'deep', at, 1.5, base, .52); put(t, 'glass', at, 1.5, ' '.join(names.split()[:3]), .30); put(t, 'choir', at, 1.4, ' '.join(names.split()[:3]), .30)
    run(t, 'bows', 9.35, .105, 'bb3 c4 d4 eb4 f4 g4 ab4 bb4', .34, .12, grow=.8); [beat(t, 'skin', 9.5 + i * .11, .22 + .06 * i) for i in range(6)]
    a = bars(shift('C | Fmaj7 | Am | G | C', UP), 1.7)
    a.sing('brass', 'l8 o5 c4 e4 g4 | f4 e2 | c4 e4 a4 | g4 b4 >d4 | c2.', up=UP - 12, loud=.66, double=('bows', 12, .66)); a.sing('flute', 'l8 o5 c4 e4 g4 | f4 e2 | c4 e4 a4 | g4 b4 >d4 | c2.', up=UP + 12, loud=.28, main=False, pan=.25)
    a.arp('harp', '012345 543210', near=58, loud=.36, wide=.45); a.pad('choir', near=60, count=4, loud=.40); a.pad('strings', near=56, count=4, loud=.34); a.pad('horn', near=50, count=2, loud=.34); a.bass('deep', '1-----', loud=.66); a.bass('round', '1---5-', loud=.40); a.drum('skin', 'x...o.|x...o.|x...o.|x.o.oo|x.....', .56); a.drum('cymbal', 'x.....|......|x.....|......|x.....', .40); a.arp('chimes', '3..4..|5.....|3..4..|5.....|6.....', near=72, loud=.30); lay(t, 10.2, a)
    return t


@made('piece', .85, 'What lies under the city opens one eye')
def pearl_eye():
    t = clock('pearl_eye', 12, hall=(4.0, 1.5, 3800, .56), echo=(.7, .42, 2200, .5), lufs=-18.5)
    put(t, 'deep', .1, 3.6, 'f1 c2', .62); [beat(t, 'skin', at, .34) for at in (.4, .72, 1.7, 2.02, 3.0, 3.32)]; put(t, 'bows', .6, 1.6, 'f3 gb3', .16)
    for i, name in enumerate('c4 db4 e4 g4 bb4 c5 e5 g5'.split()): put(t, 'glass', 1.9 + i * .25, 2.4 - i * .2, name, .22 + .02 * i, -.4 + .11 * i)
    beat(t, 'swell', 2.6, .5); put(t, 'choir', 4.0, 4.4, 'f3 c4 a4 e5', .44); put(t, 'strings', 4.0, 4.4, 'f2 c3 a3 e4', .30); put(t, 'chimes', 4.0, 3, 'f4 c5 a5 e6', .34, roll=.05); put(t, 'deep', 4.0, 3.4, 'f1', .6); beat(t, 'cymbal', 4.0, .26)
    for i, name in enumerate('a5 c6 e6 d6 c6'.split()): put(t, 'musicbox', 5.5 + i * .62, 1.8, name, .46, main=True)
    put(t, 'choir', 8.5, 3.2, 'c3 g3 c4 e4', .34); put(t, 'glass', 8.6, 3.2, 'g4 c5 e5', .24); put(t, 'deep', 8.5, 2.8, 'c2', .46); return t


@made('piece', .80, 'The page writes, and nobody holds the pen')
def pearl_page():
    t = clock('pearl_page', 11, hall=(3.0, 1.3, 3400, .46), echo=(.6, .42, 2000, .5), lufs=-19)
    put(t, 'strings', .1, 2.6, 'a2 e3 c4', .30); put(t, 'deep', .1, 2.6, 'a1', .44); [beat(t, 'wood', .3 + i * .5, .13) for i in range(5)]
    run(t, 'lute', .5, .5, 'a4 c5 e5 d5', .32, .7, main=True)
    for k, at in enumerate((2.4, 3.7)): run(t, 'thin', at, .13, 'a4 bb4 a4 g#4 a4 f4 e4', .22, .16, .3 - .6 * k); run(t, 'pizz', at + .06, .26, 'a3 f3 d3 e3', .34, .3); put(t, 'bows', at, 1.25, 'a2 bb2' if k else 'a2 e3', .20)
    put(t, 'choir', 5.5, 3.0, 'f2 c3 ab3 eb4', .36); put(t, 'horn', 5.5, 1.8, 'f2 c3', .40); put(t, 'deep', 5.5, 3.0, 'f1', .58); beat(t, 'skin', 5.5, .55); put(t, 'chimes', 5.5, 3, 'c5 ab5', .26)
    for i, name in enumerate('a4 c5 e5 d5'.split()): put(t, 'piano', 6.9 + i * .62, 1.6, name, .40, main=True)
    put(t, 'strings', 8.6, 2.3, 'e3 a3 b3 e4', .26); put(t, 'deep', 8.6, 2.2, 'e2', .36); return t


@made('piece', .88, 'The night on which the lake stood up')
def pearl_rise():
    """Something stirs at 1.6, rises from 3 to 9.4, and from 10 on an old man thinks about it."""
    t = clock('pearl_rise', 17, hall=(2.8, 1.4, 5000, .42), echo=(.5, .34, 2600, .4), lufs=-17)
    run(t, 'nylon', .15, .30, 'g4 b4 d5 b4 a4', .44, .5, main=True); put(t, 'accordion', .15, 1.3, 'g3 d4', .20)
    put(t, 'deep', 1.7, 2.4, 'c1 c2', .62); [beat(t, 'skin', 1.8 + i * .2, .16 + .04 * i) for i in range(7)]; beat(t, 'swell', 1.9, .5)
    steps = 'c4 d4 eb4 f4 g4 ab4 bb4 c5 d5 eb5 f5 g5 ab5 bb5'.split()
    for i in range(46): name = steps[min(13, i * 14 // 46)]; t.add('bows', 3.0 + i * .13, .14, n(name) - (12 if i % 2 else 0), .20 + .006 * i, .3 if i % 2 else -.3, loose=0)
    for at, names in ((3.0, 'c3 g3'), (4.6, 'eb3 bb3'), (6.2, 'f3 c4'), (7.8, 'g3 d4 g4')): put(t, 'horn', at, 1.4, names, .52); put(t, 'choir', at, 1.5, names, .34); put(t, 'deep', at, 1.5, names.split()[0].replace('3', '2'), .58); beat(t, 'skin', at, .7); beat(t, 'skin', at + .8, .4)
    [beat(t, 'skin', 8.6 + i * .1, .22 + .06 * i) for i in range(8)]
    put(t, 'brass', 9.4, 1.5, 'c3 g3 c4 e4 g4', .62); put(t, 'choir', 9.4, 1.9, 'c4 e4 g4 c5', .44); put(t, 'strings', 9.4, 1.9, 'c3 g3 e4 c5', .36); put(t, 'deep', 9.4, 1.6, 'c2', .7); put(t, 'chimes', 9.4, 2, 'c5 e5 g5 c6', .34, roll=.05); beat(t, 'cymbal', 9.4, .55); beat(t, 'kick', 9.4, .8)
    a = bars('G | C | D7 | G', 1.24, beats=4, key='G')               # he scratches his head
    a.sing('reed', "l8 o4 b' r b' a g4 d4 | e' r e' g' b4 a4 | f' r f' a' >c4 <b4 | g4 r4 g4 r4", loud=.42, double=('pizz', 12, .8)); a.strum('uke', '..x...x.|..x...x.|..x...x.|x...x...', near=57, loud=.34); a.bass('plucked', '1...5...|1...5...|1...5...|1...1...', loud=.62); a.drum('wood', '..o...o.|..o...o.|..o...oo|o...x...', .24); lay(t, 11.4, a)
    return t


@made('piece', .90, 'The gate stands open, and Fathom goes home')
def pearl_home():
    """The bell at .4; she comes at 1 and is gone at 15. Everybody waves."""
    t = clock('pearl_home', 18, hall=(3.4, 1.5, 5200, .48), echo=(.58, .36, 2600, .45), lufs=-16.8)
    put(t, 'chimes', .4, 3, 'eb4 bb4 g5', .36, roll=.03); put(t, 'deep', .4, 1.0, 'eb2', .5)
    a = bars(shift('C | Fmaj7 | Am | Em7 | F | C/G | G7 | C', UP), 1.76); song = 'l8 o5 c4 e4 g4 | f4 e2 | c4 e4 a4 | g2. | a4 >c4 <b4 | g4 e4 a4 | g4. f d4 | c2.'
    a.sing('bows', song, up=UP, loud=.62, double=('horn', -12, .74)); a.sing('choir', song, up=UP, loud=.40, main=False); a.sing('flute', song, up=UP + 12, loud=.24, main=False, pan=.25)
    a.arp('harp', '012345 543210', near=58, loud=.38, wide=.45); a.pad('strings', near=58, count=4, loud=.34); a.pad('choir', near=55, count=3, loud=.24); a.bass('deep', '1-----', loud=.62); a.bass('round', '1---5-', loud=.38); a.drum('skin', 'o.....|o.....|o.....|o...o.|x.....|o.....|o...oo|x.....', .46); a.drum('cymbal', '......|......|......|......|x.....|......|......|x.....', .34); a.arp('chimes', '3.....|......|4.....|......|5.....|......|......|6.....', near=72, loud=.26); lay(t, 1.2, a)
    put(t, 'celesta', 15.4, 2, 'bb5 eb6 g6', .28, roll=.16); put(t, 'choir', 15.2, 2.6, 'eb3 bb3 eb4 g4', .30); put(t, 'deep', 15.2, 2.4, 'eb2', .44); return t


@made('piece', .88, 'Everybody sings, and she sleeps because she wants to')
def pearl_lull():
    """The town sings until 10.6; then it is heard from below, and an eye closes by itself."""
    t = clock('pearl_lull', 18, hall=(3.8, 1.5, 4600, .52), echo=(.58, .40, 2400, .5), lufs=-17.8)
    a = bars('Am | F | Am7 | C | G | C', 1.75); song = 'l4 o4 a >c e | d c2 | <a >c g | e2. | <a b >d | c2.'
    a.sing('choir', song, loud=.72, double=('ocarina', 12, .36)); a.sing('bows', song, up=12, loud=.28, main=False, pan=-.2); a.arp('harp', '012321', near=57, loud=.40, wide=.45); a.pad('strings', near=55, count=4, loud=.30); a.pad('horn', near=48, count=2, loud=.24); a.bass('deep', '1-----', loud=.54); a.arp('celesta', '......|...4..|......|..5...|......|..4.5.', near=74, loud=.24, pan=.3); a.drum('triangle', 'i.....', .18); lay(t, .1, a)
    b = bars('Am | Fmaj7 | C', 2.1); b.sing('musicbox', 'l4 o5 a >c e | d c2 | c2.', loud=.46); b.pad('glass', near=55, loud=.32); b.bass('deep', '1-----', loud=.46); b.arp('chimes', '......|......|3.....', near=70, loud=.14); lay(t, 11.0, b); return t


@made('piece', .85, 'One loaf, please')
def pearl_loaf():
    t = Tune('pearl_loaf', 120, beats=3, key='C', hall=(1.4, .9, 5200, .28), lufs=-18)
    with t.part(shift('C | Fmaj7 | Am | Em7 | F | C/E | F | C/G | G7 | C', UP)):
        t.sing('ocarina', 'l8 o5 c4 e4 g4 | f4 e2 | c4 e4 a4 | g2. | a4. g f4 | e4 g4 r4 | a4 >c4 <b4 | g4 e4 a4 | g4. f d4 | c2.', up=UP, loud=.66, double=('celesta', 12, .30)); t.strum('uke', '..o.o.', near=58, loud=.36); t.bass('plucked', '1-----|1---5-', loud=.60); t.arp('marimba', '......|...2.1', near=58, loud=.30, pan=-.3)
        t.pad('accordion', near=58, loud=.14); t.drum('shaker', 'o.io.i', .22); t.arp('chimes', '......|......|......|......|......|......|4.....|......|......|3..5..', near=72, loud=.26)
    t.at += 1; return t


@made('piece', .85, 'What was sold comes back')
def pearl_back():
    t = clock('pearl_back', 4.2, hall=(2.8, 1.4, 5600, .46), echo=(.3, .36, 3000, .5), lufs=-17.5)
    run(t, 'harp', .05, .075, 'eb3 g3 bb3 eb4 f4 g4 bb4 c5 eb5 f5 g5 bb5 c6 eb6', .46, .9, grow=.4); run(t, 'glass', .05, .15, 'eb4 g4 bb4 eb5 g5 bb5 eb6', .24, 1.2, grow=.5); beat(t, 'swell', .1, .4)
    put(t, 'strings', 1.15, 2.4, 'eb3 bb3 g4 eb5', .40); put(t, 'choir', 1.15, 2.4, 'eb4 g4 bb4', .40); put(t, 'horn', 1.15, 1.8, 'eb3 bb3', .36); put(t, 'deep', 1.15, 2.2, 'eb2', .6); put(t, 'chimes', 1.15, 2, 'eb5 g5 bb5 eb6', .34, roll=.04); beat(t, 'cymbal', 1.15, .34)
    for i, name in enumerate('eb5 g5 bb5 ab5 g5'.split()): put(t, 'ocarina', 1.55 + i * .30, .34 if i < 4 else 1.1, name, .46, main=True); put(t, 'celesta', 1.55 + i * .30, 1.0, name.replace('5', '6'), .26, .25)
    return t


@made('piece', .85, 'A good fish, held up high')
def joy_catch():
    """A hornpipe of four bars for whoever has just pulled something remarkable over the rail."""
    t = Tune('joy_catch', 176, key='F', hall=(1.1, .8, 5400, .22), lufs=-17)
    with t.part('F | Bb C | F | C7 | F'):
        t.sing('whistle', "l8 o5 c16 d16 e16 f16 f' a' >c' <a' f4 | b' >d' c' <b' g' >c4. | <a' >c' f' c' <a g f a | g' b' e' g' c4 r4 | f2 r2", loud=.56, double=('accordion', -12, .74)); t.strum('uke', 'x.xox.xo|x.xox.xo|x.xox.xo|x.xox...|x.......', near=58, loud=.42); t.bass('wave', '1...5...|1...1...|1...5...|1...5...|1.......', loud=.66)
        t.drum('kick', 'x...x...|x...x...|x...x...|x...x...|x.......', .46); t.drum('clap', '..o...o.|..o...o.|..o...o.|..o...oo|........', .32); t.drum('shaker', 'oioioioi|oioioioi|oioioioi|oioi....|........', .24); t.arp('celesta', '........|........|........|........|2.3.4...', near=74, loud=.42); t.drum('cymbal', '........|........|........|........|x.......', .30)
    return t


# ---- what goes on in the background ------------------------------------------------------------------------------------------------------
@made('air', .34, 'Deep water, slowly breathing')
def deep_air(side):
    d = Din(28).hiss(breathing(28, .35, .75, 4.2, 613 + side), 'brown', seed=621 + side).low(breathing(28, 130, 300, 4.0, 631 + side), .8)
    d.add(Din(28).hiss(breathing(28, .02, .10, 3.1, 641 + side), 'pink', seed=651 + side).band(breathing(28, 480, 900, 3.6, 661 + side), 2.4))
    r = random.Random(671 + side)
    for i in range(16):
        t, f = r.uniform(0, 26.5), r.uniform(360, 820)
        for k in range(r.randint(1, 4)): d.add(Din(.16).tone('sine', [(0, f * (1 + .12 * k)), (.11, f * (1.5 + .16 * k))], fall(r.uniform(.05, .13), .012, .10)), t + k * r.uniform(.09, .17))
    return round_(d.high(38).low(2400))


# ---- noises ------------------------------------------------------------------------------------------------------------------------------
def room(d, hall):
    """The same with a hall round it, for one ear."""
    m = d.stereo(hall=hall)
    for i in range(d.n): d.o[i] = (m.l[i] + m.r[i]) * .5
    return d


@made('noise', .55, 'One note of the lullaby')
def pearl_note(): return room(ping(Din(1.5), 440, .55, 1.0, 0, ((1, 1), (2, .42), (3, .16), (4.02, .10), (6.3, .04))).tone('tri', 440, flat(.20, .03, .28, .5), wobble=8, often=5), (1.4, 1.1, 4200, .30))


@made('noise', .60, 'A crust that cracks as it should')
def crust():
    d = Din(.95); r = random.Random(5)
    for i in range(70): t = r.triangular(0, .74, .12); d.add(Din(.03).hiss(fall(r.uniform(.12, .85) * (1 if t < .4 else .55), .0004, .009), seed=i + 1).band(r.uniform(1300, 5200), 1.7), t)
    return d.add(Din(.3).tone('tri', [(0, 260), (.05, 150)], fall(.5, .001, .10)).hiss(fall(.35, .002, .12), 'pink', seed=8).low(1500), .02).add(Din(.5).hiss(flat(.12, .05, .2, .2), 'pink', seed=4).band([(0, 1200), (.4, 2600)], 1.2), .1)


@made('noise', .72, 'The song of somebody very large')
def whale():
    d = Din(5.0); f = [(0, 104), (.7, 196), (1.5, 233), (2.3, 185), (3.2, 116), (4.2, 87)]; a = [(0, 0), (.5, .5), (1.4, .62), (2.4, .46), (3.4, .34), (4.4, 0)]
    for k, p in ((1, 1), (2, .42), (3, .22), (4.02, .10)): d.tone('sine', [(t, x * k) for t, x in f], [(t, v * p) for t, v in a], wobble=16, often=4.2)
    d.add(Din(5.0).hiss([(t, v * .16) for t, v in a], 'pink', seed=6).band([(t, x * 3) for t, x in f], 3.0)); d.tone('sine', [(0, 52), (4.4, 44)], [(0, 0), (.8, .30), (3, .24), (4.6, 0)]); return room(d.low(1500), (2.6, 1.5, 1800, .50))


@made('noise', .50, 'A pen that nobody holds')
def ink():
    d = Din(1.5); r = random.Random(9); t = .02
    while t < 1.05: l = r.uniform(.05, .13); d.add(Din(l + .02).hiss(flat(r.uniform(.25, .6), .012, l * .4, l * .5), seed=int(t * 900) + 1).band([(0, r.uniform(2300, 3400)), (l, r.uniform(3400, 5200))], 1.6), t); t += l + r.uniform(.0, .04)
    return d.add(Din(1.5).tone('sine', [(0, 180), (1.1, 262)], flat(.16, .4, .5, .5), wobble=14, often=6).tone('sine', [(0, 191), (1.1, 277)], flat(.12, .4, .5, .5))).low(6000)


@made('noise', .62, 'The bell of the city')
def pearl_bell(): return room(ping(Din(5.0), 311.1, .55, 3.6, 0, ((.5, .55), (1, 1), (1.19, .34), (1.5, .28), (2.0, .52), (2.74, .22), (3.76, .14), (5.1, .06))).hiss(fall(.16, .0008, .03), seed=3).low(5200), (2.8, 1.5, 3600, .36))


@made('noise', .70, 'All lamps go out')
def hush():
    d = Din(3.0).hiss([(0, 0), (.9, .16), (1.5, .55), (1.62, .10), (1.75, 0)], 'pink', seed=12).band([(0, 420), (1.55, 2100)], 1.1)
    for i, name in enumerate('E6 C6 A5 G5 E5 C5 A4'.split()): ping(d, key(name), .20, .30, .15 + i * .20, ((1, 1), (2, .3)))
    d.tone('sine', [(0, 220), (1.55, 220), (2.4, 58)], flat(.55, .02, .25, .8, 1.56)); return room(d.low(4200), (2.2, 1.4, 1800, .34))


@made('noise', .60, 'Far away somebody sings')
def song_far():
    t = clock('song_far', 5.4, hall=(3.8, 1.5, 2600, .70), echo=(.7, .42, 1800, .6), lufs=-20, roof=4200)
    for at, long, name in ((.1, .75, 'a4'), (.85, .75, 'c5'), (1.6, 1.0, 'e5'), (2.6, .75, 'd5'), (3.35, 1.7, 'c5')): put(t, 'choir', at, long, name, .60); put(t, 'glass', at, long, name, .24)
    m = t.render(1.0); d = Din(6.4)
    for i in range(min(d.n, m.n)): d.o[i] = (m.l[i] + m.r[i]) * .5
    return d


# ---- into files -----------------------------------------------------------------------------------------------------------------------------
def lame():
    """An encoder that is there anyway: the one Unity brings along (Mac), or the system's."""
    for path in ['/Applications/Unity-6000.3.12f1/Unity.app/Contents/Helpers/FSBTool/arm64/libmp3lame.dylib', 'libmp3lame.so.0', 'libmp3lame.dylib']:
        try: return ctypes.CDLL(path)
        except OSError: pass
    return None


def mp3(wav, out):
    L = lame()
    if not L: subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', wav, '-b:a', '128k', out], check=True); return
    with wave.open(wav) as w: ears, rate, many = w.getnchannels(), w.getframerate(), w.getnframes(); data = w.readframes(many)
    L.lame_init.restype = ctypes.c_void_p; g = ctypes.c_void_p(L.lame_init())
    for name, v in (('num_channels', ears), ('in_samplerate', rate), ('out_samplerate', rate), ('brate', 128), ('quality', 2), ('bWriteVbrTag', 0)): getattr(L, 'lame_set_' + name)(g, v)
    assert L.lame_init_params(g) >= 0; room_ = int(1.25 * many) + 7200; buffer = (ctypes.c_ubyte * room_)(); got = bytearray(); step = 44100
    for i in range(0, many, step):
        k = min(step, many - i); part = (ctypes.c_short * (k * ears)).from_buffer_copy(data[i * 2 * ears:(i + k) * 2 * ears]); size = L.lame_encode_buffer_interleaved(g, part, k, buffer, room_); assert size >= 0; got += bytes(buffer[:size])
    size = L.lame_encode_flush(g, buffer, room_); got += bytes(buffer[:size]); L.lame_close(g); open(out, 'wb').write(bytes(got))


def make(name):
    """One of them, into its file; gives back how long its body is."""
    kind, f, _, _ = ALL[name]; there = OUT / FOLDER[kind]
    if kind == 'noise': d = f(); d.level(.8, 40, 8500); path = there / f'{name}.wav'; d.save(str(path), half=True); return wave.open(str(path)).getnframes() / (RATE // 2)
    with tempfile.TemporaryDirectory() as tmp:
        wav = os.path.join(tmp, name + '.wav')
        if kind in ('tune', 'piece'): t = f(); t.render(3.0 if kind == 'tune' else 2.5).save(wav); seconds = t.seconds
        else:                                                     # an air fades out over its own beginning, which fades in
            a, b = f(0), f(1); m = Mix(a.seconds); m.l[:] = a.o[:m.n]; m.r[:] = b.o[:m.n]; m.finish(-24, 40, 8000); k = int(2.0 * RATE); whole = Mix(a.seconds + 2.0)
            for ear, own in ((whole.l, m.l), (whole.r, m.r)):
                ear[:m.n] = own[:m.n]
                for i in range(k): ear[m.n + i] = own[i] * (1 - i / k); ear[i] = own[i] * i / k
            whole.save(wav); seconds = m.n / RATE
        mp3(wav, str(there / f'{name}.mp3')); return seconds


def judge(names):
    for name in names:
        kind, f, _, _ = ALL[name]
        if kind not in ('tune', 'piece'): continue
        t = f(); print(name, f'{t.seconds:.1f} s', *(t.judge() if kind == 'tune' else []), sep='\n   ')
        if os.environ.get('S'): t.roll(os.path.join(os.environ['S'], 'p', f'roll_{name}.png'))


if __name__ == '__main__':
    asked = sys.argv[1:]
    if asked[:1] == ['judge']: judge(asked[1:] or ALL)
    elif asked[:1] == ['--hand']:
        for name in asked[1:]: print(name, f'{make(name):.4f}', flush=True)
    else:
        todo = asked or list(ALL); hands = min(4, len(todo)); busy = [subprocess.Popen([sys.executable, os.path.abspath(__file__), '--hand'] + todo[i::hands], stdout=subprocess.PIPE, text=True) for i in range(hands)]; long = {}
        for p in busy: long.update(x.split() for x in p.communicate()[0].splitlines()); assert p.returncode == 0
        for name in todo: kind, _, loud, what = ALL[name]; print(f'{name},{kind},{loud:.2f},{long[name]},{what}')
