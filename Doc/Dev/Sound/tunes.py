"""The tunes of Amberlake. All of them were written for this game, note by note, in the letters that band.py reads.

The town's own tune (AMBER) is the thread through all of them: ukulele and ocarina by day, a music box by night, a slow air on the title
page, a waltz at the wedding, a few quick bars when somebody has won, and in the minor, slow and far away, behind the last door of the dungeon.
"""
from band import Tune, shift

TUNES = {}


def tune(f): TUNES[f.__name__] = f; return f


# ---- Amberlake, in G ------------------------------------------------------------------------------------------------------------------
AMBER = 'l8 o4 b a b4 d4 e4 | g4 a2. | b a b4 >d4 <b4 | a2. r4 | >c <b >c4 <e4 g4 | b4 a4 g4 e4 | a b >c4 <a4 f4 | g2. r4'
AMBER_CHORDS = 'G | C D | G/B | D | Cmaj7 | G/B Em | Am7 D7 | G'
AMBER_HIGH = 'l8 o4 b a b4 d4 e4 | g4 a2. | b a b4 >d4 <b4 | a2. r4 | >c <b >c4 <e4 g4 | b4 >d4 g4 e4 | d4 <b a g4 a4 | g2. r4'
AMBER_HIGH_CHORDS = 'G | C D | G/B | D | Cmaj7 | Em7 | G/D D7sus4 | G'
HILL = 'l8 o5 e4. d <b4 >d4 | d4. <b a4 f4 | g4 e4 g4 a4 | b2. r4 | >c4. <b a4 >c4 | d4. c <b4 >d4 | e4 d4 c4 e4 | d2. r4'
HILL_CHORDS = 'Em | Bm7 | C | G | Am7 | Bm7 | Cmaj7 | D7sus4 D7'
WALTZ = ('l8 o4 b a b4 d4 | e4 g2 | a2. | a4 b a f4 | b a b4 >d4 | <b4 g2 | a2. | a4 g4 a4 | >c <b >c4 <e4 | g4 b4 >d4 | c4 <b4 a4 | f4 a4 >c4 | <b4. a g4 | e4 g4 b4 | a4. b a4 | g2.')
WALTZ_CHORDS = 'G | C | D | D7 | G/B | Em7 | Am7 | D7sus4 | Cmaj7 | G/B | Am7 | D7 | G | Em7 | D7sus4 D7 | G'


@tune
def title():
    """The first thing anybody hears: a harp, then a flute that takes its time."""
    t = Tune('title', 76, key='G', hall=(2.6, 1.25, 5200, .42), lufs=-18.5)
    with t.part('Eb | F | Gm7 | F7sus4', 'harp'):
        t.arp('harp', '0123 4321', near=58, loud=.55, wide=.35); t.pad('strings', near=58, loud=.30); t.bass('deep', '1-------', loud=.55); t.arp('chimes', '3...|....|4...|....', near=74, loud=.26); t.arp('celesta', '........|....3.4.|........|....4.5.', near=74, loud=.22)
    with t.part(shift(AMBER_CHORDS, 3), 'air'):
        t.sing('flute', AMBER, up=3, loud=.80); t.arp('harp', '0.2.1.2.', near=58, loud=.42, wide=.3, hold=2); t.pad('strings', near=58, loud=.34); t.bass('deep', '1---5---', loud=.55)
    with t.part(shift(AMBER_HIGH_CHORDS, 3), 'air again'):
        t.sing('flute', AMBER_HIGH, up=3, loud=.80, double=('celesta', 12, .30)); t.arp('harp', '0121 2121', near=58, loud=.40, wide=.35); t.pad('strings', near=60, count=4, loud=.32); t.bass('deep', '1---5---', loud=.58); t.pad('horn', near=51, count=2, loud=.26); t.drum('shaker', '..o...o.', .20)
    with t.part(shift(HILL_CHORDS, 3), 'hill'):
        t.sing('horn', HILL, up=3 - 12, loud=.72); t.sing('ocarina', HILL, up=3, loud=.42, main=False, pan=.2); t.arp('harp', '0123 4321', near=58, loud=.44, wide=.35); t.pad('choir', near=60, loud=.30); t.bass('deep', '1---5---', loud=.6); t.drum('shaker', '..o...o.', .22); t.drum('swell', '........|........|........|........|........|........|........|o.......', .28)
    with t.part(shift(AMBER_HIGH_CHORDS, 3), 'home'):
        t.sing('flute', AMBER_HIGH, up=3, loud=.80, double=('bows', 0, .38)); t.arp('harp', '0123 4321', near=58, loud=.44, wide=.35); t.pad('strings', near=60, count=4, loud=.36); t.pad('choir', near=63, count=2, loud=.20); t.bass('deep', '1---5---', loud=.6); t.drum('triangle', 'o...|....|i...|....', .22)
    return t


@tune
def home_day():
    """The farm and the town by day. A ukulele, an ocarina, nothing to hurry for."""
    t = Tune('home_day', 98, key='G', hall=(1.3, .9, 5000, .24))
    with t.part('G | C/G | G | C/G', 'gate'):
        t.arp('uke', '0.21 .2.1', near=60, loud=.5); t.bass('wave', '1--.5--.', loud=.6); t.arp('marimba', '........|..3.4.3.|........|..4.3.2.', near=67, loud=.42); t.drum('shaker', 'o.i.o.i.', .34)
    with t.part(AMBER_CHORDS, 'tune'):
        t.sing('ocarina', AMBER, loud=.74); t.arp('uke', '0.21 .2.1', near=57, loud=.44); t.bass('wave', '1--.5--.', loud=.6); t.drum('shaker', 'o.i.o.i.', .34)
    with t.part(AMBER_HIGH_CHORDS, 'tune again'):
        t.sing('ocarina', AMBER_HIGH, loud=.72, double=('celesta', 12, .26)); t.strum('uke', '..o...o.', near=59, loud=.34); t.arp('marimba', '0.2.1.2.', near=55, loud=.36, pan=-.3); t.bass('wave', '1--.5-.1', loud=.6); t.pad('strings', near=60, loud=.20); t.drum('shaker', 'o.i.o.i.', .34); t.drum('wood', '..o...o.', .22); t.drum('kick', 'o...o...', .34)
    with t.part(HILL_CHORDS, 'hill'):
        t.sing('flute', HILL, loud=.68); t.arp('nylon', '0121 3121', near=55, loud=.38, wide=.2); t.pad('strings', near=59, loud=.28); t.bass('wave', '1---5---', loud=.58); t.drum('shaker', 'oioi oioi', .28); t.drum('kick', 'o.....o.', .30)
    with t.part(AMBER_HIGH_CHORDS, 'home'):
        t.sing('ocarina', AMBER_HIGH, loud=.70, double=('whistle', 12, .30)); t.strum('uke', '..o...oi'.replace('i', 'o'), near=59, loud=.32); t.arp('marimba', '0.2.1.2.', near=55, loud=.36, pan=-.3); t.arp('celesta', '........|....4.3.|........|..2.3.4.', near=72, loud=.24, pan=.35); t.bass('wave', '1--.5-.1', loud=.6); t.pad('strings', near=60, loud=.22)
        t.drum('shaker', 'o.i.o.i.', .34); t.drum('wood', '..o...o.', .22); t.drum('kick', 'o...o...', .34)
    return t


@tune
def home_night():
    """The same place with the lamps lit. A music box that is wound up slowly."""
    t = Tune('home_night', 62, key='G', hall=(3.0, 1.3, 4200, .46), echo=(.72, .4, 2200, .5), lufs=-20, roof=8500)
    with t.part(shift(AMBER_CHORDS, 5), 'box'):
        t.sing('musicbox', AMBER, up=5, loud=.60); t.pad('glass', near=58, loud=.34); t.bass('round', '1-------', near=41, loud=.42); t.arp('harp', '..1.2.3.', near=60, loud=.24, wide=.3)
    with t.part(shift(HILL_CHORDS, 5), 'window'):
        t.sing('vibes', HILL, up=5 - 12, loud=.52); t.pad('glass', near=60, loud=.32); t.bass('round', '1---5---', near=41, loud=.42); t.arp('harp', '0.1.2.1.', near=60, loud=.24, wide=.3); t.arp('musicbox', '........|......4.|........|....4.5.', near=76, loud=.22)
    with t.part(shift(AMBER_HIGH_CHORDS, 5), 'box again'):
        t.sing('musicbox', AMBER_HIGH, up=5, loud=.58); t.sing('flute', AMBER_HIGH, up=5 - 12, loud=.26, main=False); t.pad('glass', near=58, loud=.34); t.bass('round', '1-------', near=41, loud=.42); t.arp('harp', '..1.2.3.', near=60, loud=.24, wide=.3)
    return t


@tune
def house():
    """Indoors, with something on the stove: a small waltz on the second half of the town's tune."""
    t = Tune('house', 104, beats=3, key='F', hall=(1.0, .7, 4200, .22), lufs=-19.5, roof=9000)
    a = 'l8 o5 d4. c <a4 | >c4. <a g4 | f4 d4 g4 | a2. | b4. a g4 | >c4. <b a4 | >d4 c4 <b4 | >c2. | d4. c <a4 | >c4. <a g4 | f4 g4 a4 | d2. | g4 b4 >d4 | c4 <b4 g4 | a4. g f4 | f2.'
    ac = 'Dm | Am7 | Bb | F | Gm7 | Am7 | Bbmaj7 | C7sus4 C7 | Dm | Am7 | Bb | Bb | Gm7 | C7 | F | F'
    with t.part(ac, 'kettle'):
        t.sing('nylon', a, loud=.80, legato=1.3); t.strum('uke', '..o.o.', near=57, loud=.24); t.bass('plucked', '1-----', loud=.62); t.pad('strings', near=57, loud=.16)
    with t.part(shift(WALTZ_CHORDS, -2), 'stove'):
        t.key = 'G'; t.sing('celesta', WALTZ, up=-2 + 12, loud=.46); t.sing('ocarina', WALTZ, up=-2, loud=.44, main=False); t.strum('uke', '..o.o.', near=57, loud=.26); t.bass('plucked', '1-----|1---5-', loud=.62); t.pad('strings', near=57, loud=.18); t.key = 'F'
    with t.part(ac, 'kettle again'):
        t.sing('vibes', a, loud=.56); t.arp('nylon', '0.2.1.', near=53, loud=.42); t.bass('plucked', '1-----', loud=.62); t.pad('strings', near=57, loud=.18); t.arp('celesta', '......|......|......|..3.4.', near=74, loud=.22)
    return t


# ---- the market -----------------------------------------------------------------------------------------------------------------------------
BAZAAR = 'l8 o4 a b >c4 <b >c d4 | e d c <b a4 e4 | >c d e4 d e f4 | g f e d e2 | <a b >c4 <b >c d4 | e f g e d4 <b4 | >c <b a4 b a g+4 | a2. r4'
BAZAAR_CHORDS = 'Am G | Am | C D | Em7 | Am G | C G | F E7 | Am'
STALLS = 'l8 o4 a4. g f=4 a4 | g4. f= d4 g4 | e4. g b4 >d4 | c2. r4 | <a4. g f=4 a4 | b4. a g4 b4 | >c4 <b4 a4 g4 | a2 g+2'
STALLS_CHORDS = 'F | G | Em7 | Am | F | G | C | E7sus4 E7'


@tune
def market_day():
    """The bazaar: three steps up, three steps up, and down the lane again. Hand drums and a lute."""
    t = Tune('market_day', 112, key='G', hall=(1.2, .9, 5200, .22))
    def beat(full):
        t.drum('conga', '..o..o.o', .40); t.drum('bongo', 'x..o....', .30); t.drum('bells', '..i...i.' if not full else '.i.o.i.o', .30); t.drum('kick', 'x..o..o.' if full else 'o.....o.', .42)
        if full: t.drum('clap', '..o...o.', .20)
    with t.part('Am | Am | Am | E7sus4 E7', 'gate'):
        t.arp('lute', '0.2.3.21|0.2.3.4.', near=57, loud=.46); t.bass('wave', '1..1.5..', loud=.62); beat(False)
    with t.part(BAZAAR_CHORDS, 'bazaar'):
        t.sing('reed', BAZAAR, loud=.66); t.arp('lute', '..1.2.1.', near=60, loud=.34, pan=.25); t.bass('wave', '1..1.5..', loud=.62); beat(False)
    with t.part(BAZAAR_CHORDS, 'bazaar again'):
        t.sing('reed', BAZAAR, loud=.60, double=('lute', 0, .62)); t.sing('flute', BAZAAR, up=12, loud=.26, main=False, pan=.3); t.strum('uke', '..o...o.', near=60, loud=.28, pan=-.25); t.bass('wave', '1..1.5.n', loud=.62); beat(True)
    with t.part(STALLS_CHORDS, 'stalls'):
        t.sing('accordion', STALLS, loud=.74, up=12); t.arp('nylon', '0121 3121', near=57, loud=.36, wide=.2); t.pad('strings', near=59, loud=.22); t.bass('wave', '1--.5--.', loud=.60); t.drum('shaker', 'oioi oioi', .30); t.drum('kick', 'o...o...', .36); t.drum('conga', '......oo', .30)
    with t.part(BAZAAR_CHORDS, 'bazaar at noon'):
        t.sing('reed', BAZAAR, loud=.58, double=('lute', 12, .48)); t.sing('ocarina', BAZAAR, loud=.30, main=False, pan=.3); t.strum('uke', '..o...o.', near=60, loud=.30, pan=-.25); t.arp('marimba', '0.2.1.2.', near=57, loud=.32, pan=.35); t.bass('wave', '1..1.5.n', loud=.62); beat(True)
    return t


@tune
def market_night():
    """The bazaar after dark: the same lane under paper lamps, with a swing."""
    t = Tune('market_night', 84, key='G', swing=.33, hall=(1.9, 1.0, 4400, .32), lufs=-19, roof=9000)
    def beat(): t.drum('snare', '..i...i.', .34); t.drum('shaker', 'oioioioi', .24); t.drum('kick', 'o....o..', .36); t.drum('wood', '........|......o.', .16)
    with t.part('Am9 | D9 | Am9 | E7sus4 E7', 'lamps'):
        t.arp('nylon', '0.2.3.2.', near=57, loud=.44); t.bass('plucked', '1..5.1..', loud=.62); t.pad('accordion', near=60, loud=.18); beat()
    with t.part(BAZAAR_CHORDS, 'bazaar'):
        t.sing('vibes', BAZAAR, loud=.58, up=0); t.arp('nylon', '..1.2.1.', near=57, loud=.36, pan=.25); t.pad('accordion', near=60, loud=.16); t.bass('plucked', '1..5.1..', loud=.62); beat()
    with t.part(STALLS_CHORDS, 'stalls'):
        t.sing('accordion', STALLS, loud=.60); t.arp('vibes', '..3...2.', near=64, loud=.26, pan=.3); t.strum('nylon', 'o..o..o.', near=57, loud=.26); t.bass('plucked', '1---5---', loud=.60); beat()
    with t.part(BAZAAR_CHORDS, 'bazaar late'):
        t.sing('flute', BAZAAR, loud=.52, up=0); t.sing('vibes', BAZAAR, up=12, loud=.22, main=False, pan=.3); t.arp('nylon', '0.2.1.2.', near=57, loud=.36, pan=-.2); t.pad('strings', near=59, loud=.18); t.bass('plucked', '1..5.1..', loud=.62); beat()
    return t


@tune
def shop():
    """Mind the bell: big hops and a small tag, over and over, until something is bought."""
    t = Tune('shop', 110, key='F', hall=(.9, .7, 5200, .20), lufs=-19)
    a = 'l8 o5 c r a r g a f4 | d r a r g a f4 | d r b r a b g4 | e r b r a g e4 | c r a r g a >c4 | <a r f r e f a4 | g a b g e f g e | f4 r c f4 r4'
    ac = 'Fmaj7 | Dm7 | Gm7 | C7 | Am7 | Dm7 | Gm7 C7 | F6'
    b = 'l8 o5 d4. c <b4 >d4 | c4. <a g4 a4 | b4. a g4 b4 | a2. r4 | >d4. e f4 d4 | e4 c4 <a4 >c4 | <b=4. a g4 f4 | g2 e4 c4'
    bc = 'Bbmaj7 | Am7 | Gm7 | F | Bbmaj7 | Am7 | G7 | C7sus4 C7'
    def beat(): t.drum('shaker', 'oioi oioi', .28); t.drum('kick', 'o..o....', .36); t.drum('wood', '..o..o..|..o...o.', .20)
    with t.part(ac, 'bell'):
        t.sing('marimba', a, loud=.72); t.strum('pizz', '..o...o.', near=60, loud=.30, pan=-.2); t.bass('plucked', '1..5..1.', loud=.62); beat()
    with t.part(ac, 'bell again'):
        t.sing('celesta', a, loud=.52); t.sing('marimba', a, loud=.46, up=-12, main=False, pan=-.25); t.strum('uke', '..o..o..', near=60, loud=.26, pan=.2); t.bass('plucked', '1..5..1.', loud=.62); beat()
    with t.part(bc, 'shelves'):
        t.sing('ocarina', b, loud=.58); t.arp('nylon', '0.21.2.1', near=57, loud=.38); t.pad('strings', near=58, loud=.20); t.bass('plucked', '1--.5--.', loud=.60); beat()
    with t.part(ac, 'bell last'):
        t.sing('marimba', a, loud=.62, double=('celesta', 12, .36)); t.strum('pizz', '..o...o.', near=60, loud=.30, pan=-.2); t.arp('nylon', '0.21.2.1', near=53, loud=.26, pan=.25); t.bass('plucked', '1..5..1.', loud=.62); beat()
    return t


@tune
def ape():
    """The moneylender's office. Somebody large tries to walk on tiptoe."""
    t = Tune('ape', 96, key='Cm', swing=.33, hall=(1.1, .8, 4200, .24), lufs=-19)
    a = "l8 o4 c' r e' r g4 f+ g | e4 c4 r2 | f' r a' r >c4 <b= >c | <b=4 g4 r g f+ g | >g' r e' r c4 <b= >c | e4. c <a4 >c4 | d4 f4 <b=4 >d4 | c4 r g' <c4 r4"
    ac = 'Cm | Cm | Fm | G7 | Cm | Ab7 | Dm7b5 G7 | Cm'
    b = 'l8 o4 a4. g f4 a4 | g2. r4 | a4. b >c4 <a4 | g2. r4 | >c4 <a4 g4 e4 | f4 a4 >c4 <a4 | f4 d4 a4 f4 | g2 <b=2'
    bc = 'Fm | Cm | Fm | Cm | Ab | Fm | Dm7b5 | G7'
    def beat(): t.drum('wood', 'o...o...|o...o.oo', .24); t.drum('hat', '..o...o.', .22); t.drum('kick', 'o...o...', .40)
    with t.part(ac, 'tiptoe'):
        t.sing('reed', a, up=-12, loud=.80); t.strum('pizz', '..o...o.', near=58, loud=.34); t.bass('plucked', '1.5.1.5.', near=38, loud=.70); beat()
    with t.part(ac, 'tiptoe again'):
        t.sing('reed', a, up=-12, loud=.70, double=('pizz', 24, .50)); t.strum('accordion', '..v...v.', near=58, loud=.26); t.bass('plucked', '1.5.1.5n', near=38, loud=.70); beat()
    with t.part(bc, 'ledger'):
        t.sing('horn', b, loud=.62); t.arp('pizz', '0.2.1.2.', near=58, loud=.34); t.bass('plucked', '1...5...', near=38, loud=.70); t.pad('strings', near=56, loud=.16); beat()
    with t.part(ac, 'tiptoe out'):
        t.sing('vibes', a, loud=.44); t.sing('reed', a, up=-12, loud=.62, main=False); t.strum('pizz', '..o...o.', near=58, loud=.34); t.bass('plucked', '1.5.1.5.', near=38, loud=.70); beat()
    return t


@tune
def workshop():
    """Where things are sawn, nailed and stacked: a song to work to, with the hammer as its drummer."""
    t = Tune('workshop', 112, key='G', swing=.33, hall=(.9, .7, 4800, .20), lufs=-19)
    a = 'l8 o4 g4 g a b4 >d4 | e4 d c d2 | <g4 g a b4 >d4 | f=4 e d c2 | <b4 b >c d4 g4 | e4 c4 <a4 >c4 | <b4 a g a4 f4 | g2. r4'
    ac = 'G | C G | G | F C | G | C Am | G D7 | G'
    b = 'l8 o5 e4. d c4 e4 | d4. c <b4 >d4 | c4. <b a4 >c4 | <b2. r4 | >e4. d c4 e4 | d4 <b4 g4 b4 | a4 >c4 <a4 f4 | g2 f2'
    bc = 'C | G/B | Am7 | Em | C | G | Am7 D7 | D7sus4 D7'
    def beat(full): t.drum('wood', 'o..o.o..|o..o.oo.', .30); t.drum('kick', 'o...o...', .40); t.drum('shaker', '..i...i.', .28); t.drum('triangle' if full else 'hat', '....i...', .16)
    with t.part(ac, 'plank'):
        t.sing('marimba', a, up=12, loud=.62, double=('reed', -12, .40)); t.strum('uke', '..o...o.', near=59, loud=.30, pan=.2); t.bass('plucked', '1...5...', loud=.66); beat(False)
    with t.part(ac, 'nails'):
        t.sing('ocarina', a, up=0, loud=.70); t.arp('marimba', '0.21.2.1', near=57, loud=.32, pan=-.3); t.strum('uke', '..o...o.', near=59, loud=.30, pan=.2); t.bass('plucked', '1...5..n', loud=.66); beat(True)
    with t.part(bc, 'saw'):
        t.sing('accordion', b, loud=.62); t.arp('nylon', '0.2.1.2.', near=57, loud=.36); t.pad('strings', near=57, loud=.14); t.bass('plucked', '1...5...', loud=.64); beat(False)
    with t.part(ac, 'done by noon'):
        t.sing('whistle', a, up=12, loud=.50, double=('marimba', 0, .60)); t.sing('reed', a, loud=.30, main=False, pan=-.2); t.strum('uke', '..o...o.', near=59, loud=.30, pan=.2); t.bass('plucked', '1...5..n', loud=.66); beat(True)
    return t


@tune
def kitchen():
    """Cakes, brews and little bottles: sugar on top, something that simmers underneath."""
    t = Tune('kitchen', 100, key='Bb', hall=(1.1, .8, 5200, .24), lufs=-19)
    a = 'l8 o5 d f b4 a4 f4 | g4. f e4 g4 | c e a4 g4 e4 | f4. e d4 f4 | d g b4 >d4 <b4 | g4. f e4 c4 | f a >c4 <a4 e4 | d4 f4 b4 r4'
    ac = 'Bb | Eb | F7 | Bb | Gm | Cm7 | F7 | Bb'
    b = 'l8 o5 g4. a b4 g4 | f4. g a4 f4 | e4 g4 f4 e4 | d2. r4 | g4. a b4 >d4 | c4 <a4 f4 a4 | b4 g4 e4 c4 | c2 <a2'
    bc = 'Eb | F | Cm7 | Bb | Gm | F | Cm7 | F7sus4 F7'
    simmer = '0.12.1.2'
    def beat(): t.drum('shaker', 'o.i.o.i.', .26); t.drum('kick', 'o.....o.', .32); t.drum('wood', '........|....i.i.', .18)
    with t.part(ac, 'sugar'):
        t.sing('celesta', a, loud=.56); t.arp('pizz', simmer, near=58, loud=.30, pan=-.2); t.bass('plucked', '1...5...', loud=.60); beat()
    with t.part(ac, 'sugar again'):
        t.sing('ocarina', a, up=-12, loud=.60, double=('celesta', 12, .44)); t.arp('pizz', simmer, near=58, loud=.30, pan=-.2); t.pad('strings', near=57, loud=.18); t.bass('plucked', '1...5...', loud=.60); beat()
    with t.part(bc, 'oven'):
        t.sing('accordion', b, loud=.52); t.arp('nylon', '0121 3121', near=57, loud=.32, wide=.2); t.pad('strings', near=57, loud=.18); t.bass('plucked', '1--.5--.', loud=.60); beat()
    with t.part(ac, 'icing'):
        t.sing('musicbox', a, loud=.48, double=('marimba', 0, .60)); t.strum('uke', '..o...o.', near=58, loud=.24, pan=.25); t.arp('pizz', simmer, near=58, loud=.26, pan=-.2); t.bass('plucked', '1...5...', loud=.60); beat(); t.drum('triangle', 'i.......|........', .14)
    return t


@tune
def fortune():
    """Zincrae's tent: a glass ball, a candle, and a note that does not belong to the key."""
    t = Tune('fortune', 84, beats=3, key='Dm', hall=(3.2, 1.35, 4400, .48), echo=(.54, .42, 2400, .6), lufs=-19.5, roof=9500)
    a = 'l8 o5 a4. b= a4 | f2 d4 | e4. f g4 | a2. | >c4. <b= g4 | a4 f4 d4 | e4 g4 c+4 | d2.'
    ac = 'Dm | Bb | C | Dm | C | Dm | A7 | Dm'
    b = 'l8 o5 d4 f4 a4 | >c4. <b a4 | g4 b4 >d4 | <a2. | f4 a4 >d4 | c4 <b4 g4 | g4 e4 c+4 | d2.'
    bc = 'Dm | F | Gm | Dm | Bbmaj7 | C7 | A7 | Dm'
    stars = '......|...4.5|......|..6.4.'
    with t.part('Dm | Bbmaj7 | Dm | A7', 'curtain'):
        t.arp('harp', '012343', near=57, loud=.44, wide=.4); t.pad('glass', near=57, loud=.34); t.bass('round', '1-----', loud=.44); t.arp('celesta', stars, near=74, loud=.26, pan=.3)
    with t.part(ac, 'ball'):
        t.sing('celesta', a, loud=.52); t.arp('harp', '0.1.2.', near=57, loud=.34, wide=.35); t.pad('glass', near=57, loud=.34); t.bass('round', '1-----', loud=.46)
    with t.part(ac, 'ball again'):
        t.sing('ocarina', a, up=-12, loud=.56); t.sing('musicbox', a, loud=.24, main=False, pan=.3); t.arp('harp', '012321', near=57, loud=.34, wide=.35); t.pad('choir', near=57, loud=.20); t.bass('round', '1--5--', loud=.48); t.drum('triangle', 'i.....|......', .16)
    with t.part(bc, 'cards'):
        t.sing('flute', b, up=-12, loud=.60, double=('celesta', 12, .36)); t.arp('harp', '012343', near=57, loud=.36, wide=.4); t.pad('strings', near=57, loud=.22); t.bass('round', '1--5--', loud=.48); t.drum('shaker', '..i..i', .16)
    with t.part(ac, 'candle'):
        t.sing('celesta', a, loud=.46, double=('glass', -12, .50)); t.arp('harp', '0.1.2.', near=57, loud=.34, wide=.35); t.pad('choir', near=57, loud=.20); t.bass('round', '1-----', loud=.46); t.arp('chimes', '......|......|......|3.....', near=74, loud=.18)
    return t


@tune
def boutique():
    """White cloth, pins and a tall mirror. In the middle the shop hums what will be played at the wedding."""
    t = Tune('boutique', 126, beats=3, key='D', hall=(1.6, 1.0, 5200, .30), lufs=-19)
    a = 'l8 o5 f4. g f4 | d4 <b4 >d4 | g4. a g4 | e2. | a4. b a4 | f4 d4 f4 | e4 g4 b4 | a2. | >d4 <b4 g4 | >c4 <a4 e4 | a4. g e4 | f4 d4 <b4 | >g4. f e4 | c4 e4 a4 | >d2. | <a4 f4 r4'
    ac = 'D | Bm | Em7 | A7 | F#m7 | Bm | Em7 | A7 | G | A | F#m7 | Bm | Em7 | A7 | D | D'
    with t.part(ac, 'mirror'):
        t.sing('musicbox', a, loud=.60); t.strum('pizz', '..o.o.', near=57, loud=.30); t.bass('plucked', '1-----', loud=.56); t.pad('glass', near=57, loud=.20)
    with t.part(shift(WALTZ_CHORDS, -5), 'cloth'):
        t.key = 'G'; t.sing('ocarina', WALTZ, up=-5, loud=.58, double=('celesta', 12, .44)); t.arp('harp', '0.1.2.', near=57, loud=.34, wide=.3); t.pad('strings', near=57, loud=.22); t.bass('plucked', '1-----|1---5-', loud=.58); t.key = 'D'
    with t.part(ac, 'mirror again'):
        t.sing('musicbox', a, loud=.52, double=('flute', -12, .46)); t.strum('pizz', '..o.o.', near=57, loud=.28, pan=-.2); t.arp('harp', '......|....34', near=62, loud=.22, pan=.3); t.pad('strings', near=57, loud=.20); t.bass('plucked', '1-----|1---5-', loud=.58); t.drum('triangle', 'i.....|......', .16)
    return t


# ---- outside the walls ----------------------------------------------------------------------------------------------------------------------
@tune
def forest():
    """Light through old leaves. A flute that asks and never quite answers."""
    t = Tune('forest', 92, beats=3, key='D', hall=(2.8, 1.3, 4600, .44), echo=(.98, .4, 2400, .55), lufs=-19)
    a = 'l8 o5 e4. b4. | >c4. <a4. | g a b >d4. | c4 <b a4. | g4. >e4. | d4 <b g4. | a4. >f4. | e2.'
    a2 = 'l8 o5 e4. b4. | >c4. <a4. | g a b >d4. | c4 <b a4. | g4. >e4. | d4 <b g4. | a4 b >c4 d | e2.'
    ac = 'Em7 | A | Em7 | A | Cmaj7 | G | D | A'
    b = 'l8 o5 g4 f e4. | f4 e d4. | d4 c <b4. | b2. | >g4 f e4. | a4 g f4. | b4. g+4. | e2.'
    bc = 'Cmaj7 | D | Bm7 | Em | Cmaj7 | D | E7sus4 E | E'
    with t.part('Em7 | A | Em7 | A', 'path'):
        t.arp('harp', '012321', near=59, loud=.46, wide=.35); t.pad('strings', near=57, loud=.24); t.bass('round', '1-----', loud=.46); t.arp('chimes', '3.....|......|......|......', near=76, loud=.18)
    with t.part(ac, 'leaves'):
        t.sing('flute', a, up=-12, loud=.74); t.arp('harp', '012321', near=59, loud=.36, wide=.35); t.pad('strings', near=57, loud=.28); t.bass('round', '1--5--', loud=.48)
    with t.part(ac, 'leaves again'):
        t.sing('ocarina', a2, up=-12, loud=.66); t.sing('celesta', a2, loud=.18, main=False, pan=.35); t.arp('harp', '012321', near=59, loud=.36, wide=.35); t.pad('strings', near=59, loud=.28); t.bass('round', '1--5--', loud=.48); t.drum('conga', 'o....i', .26); t.drum('shaker', 'i.oi.o', .18)
    with t.part(bc, 'clearing'):
        t.sing('flute', b, up=-12, loud=.70); t.sing('bows', b, up=-24, loud=.30, main=False, pan=-.2); t.arp('harp', '012343', near=59, loud=.38, wide=.35); t.pad('strings', near=60, count=4, loud=.30); t.bass('round', '1--5--', loud=.48); t.drum('conga', 'o....i', .28); t.drum('shaker', 'i.oi.o', .18)
    with t.part(ac, 'leaves at dusk'):
        t.sing('flute', a, up=-12, loud=.70, double=('glass', 12, .30)); t.arp('harp', '012321', near=59, loud=.36, wide=.35); t.pad('strings', near=57, loud=.28); t.bass('round', '1--5--', loud=.48); t.drum('triangle', 'i.....|......', .16)
    return t


@tune
def lake():
    """The big water: a boat song that rocks from one foot to the other."""
    t = Tune('lake', 112, beats=3, key='F', hall=(1.8, 1.1, 5000, .32), lufs=-18.5)
    a = 'l8 o4 f4 a >c4 <a | b4 a g4. | a4 g f4 d | c2. | f4 a >c4 <a | b4 >d f4 d | c4 <b g4 e | f2.'
    ac = 'F | Bb | F | C | F | Bb | C7 | F'
    b = 'l8 o5 d4. <a4. | >c4 <b a4. | b4 a g4 f | a2. | b4 a g4 >d | <a4 g f4 a | g4 f d4 f | g4. e4.'
    bc = 'Dm | Am | Bb | F | Gm | Dm | Bb | C7'
    c = 'l8 o5 f4 e d4 c | d4. <b4. | >c4 <b a4 g | a2. | b4 >c d4 f | e4 c <g4. | a4 b >c4 <e | f2.'
    cc = 'Bb | Bb | F | F | Gm7 | C7 | Am7 C7 | F'
    def beat(): t.drum('shaker', 'o.io.i', .28); t.drum('kick', 'o.....', .36); t.drum('conga', '...o.i', .26)
    with t.part(ac, 'pier'):
        t.sing('whistle', a, up=12, loud=.62); t.arp('nylon', '012321', near=57, loud=.40, wide=.25); t.bass('round', '1--5--', loud=.52); t.pad('accordion', near=57, loud=.14); t.drum('shaker', 'o.io.i', .24)
    with t.part(ac, 'pier again'):
        t.sing('accordion', a, up=12, loud=.62); t.sing('steel', a, up=12, loud=.22, main=False, pan=.35); t.arp('nylon', '012321', near=57, loud=.38, wide=.25); t.bass('round', '1--5--', loud=.52); beat()
    with t.part(bc, 'far out'):
        t.sing('flute', b, loud=.62); t.arp('harp', '012343', near=57, loud=.36, wide=.35); t.pad('strings', near=58, loud=.28); t.bass('round', '1-----', loud=.52); t.drum('swell', 'i.....|......|......|......', .22); t.drum('shaker', 'o.io.i', .22)
    with t.part(cc, 'gulls'):
        t.sing('whistle', c, loud=.56, double=('steel', 0, .40)); t.arp('nylon', '012321', near=57, loud=.38, wide=.25); t.pad('strings', near=58, loud=.22); t.bass('round', '1--5--', loud=.52); beat()
    with t.part(ac, 'back in'):
        t.sing('accordion', a, up=12, loud=.52, double=('whistle', 0, .50)); t.arp('nylon', '012321', near=57, loud=.38, wide=.25); t.bass('round', '1--5--', loud=.52); beat()
    return t


@tune
def barn():
    """Hay, hooves and a hen that has something to say."""
    t = Tune('barn', 122, key='C', hall=(.8, .7, 5000, .18), lufs=-19)
    a = "l8 o5 g' g' e g c4 e4 | d' d' <b >d <g2 | a' a' >c <a f4 a4 | g b >d <b g2 | >g' g' e g c4 <g4 | a g f e f4 a4 | g f e d f e d4 | c4 r4 c4 r4"
    ac = 'C | G | F | G7 | C | F | G7 | C'
    b = 'l8 o4 a4. b >c4 e4 | d4 <b4 g2 | a4. >c <f4 a4 | g2. r4 | a4. b >c4 e4 | g4 e4 c4 <g4 | a4 >d4 c4 <b4 | g2. r4'
    bc = 'Am | G | F | C | Am | C | D7 G7 | G7'
    def beat(): t.drum('kick', 'o...o...', .40); t.drum('snare', '..i...i.', .34); t.drum('wood', '........|.....ooo', .20)
    with t.part(ac, 'hen'):
        t.sing('whistle', a, loud=.56, up=0); t.strum('uke', '..x...x.', near=60, loud=.30); t.bass('plucked', '1...5...', loud=.68); beat()
    with t.part(ac, 'hen again'):
        t.sing('reed', a, up=-12, loud=.64); t.arp('marimba', '..3...2.', near=64, loud=.34, pan=.3); t.strum('uke', '..x...x.', near=60, loud=.28); t.bass('plucked', '1...5..n', loud=.68); beat()
    with t.part(bc, 'cow'):
        t.sing('accordion', b, up=12, loud=.58); t.arp('nylon', '0.2.1.2.', near=57, loud=.36); t.bass('plucked', '1...5...', loud=.66); beat()
    with t.part(ac, 'all of them'):
        t.sing('whistle', a, loud=.46, double=('marimba', 0, .60)); t.sing('reed', a, up=-12, loud=.34, main=False, pan=-.25); t.strum('uke', '..x...x.', near=60, loud=.30); t.bass('plucked', '1...5..n', loud=.68); beat()
    return t


# ---- under the ground ------------------------------------------------------------------------------------------------------------------------
@tune
def dungeon_1():
    """The first floors: a lamp, a stair, and good hopes."""
    t = Tune('dungeon_1', 96, key='Am', hall=(2.4, 1.2, 4200, .38), echo=(.47, .42, 2400, .6), lufs=-19)
    a = 'l8 o4 a4. >e d4 c4 | <a2. r4 | b4. >d c4 <b4 | a2. r4 | >c4. e g4 e4 | f4. e c4 <a4 | b2 a2 | g+2. r4'
    ac = 'Am | F | G | Am | Am7 | F | E7sus4 | E7'
    b = 'l8 o5 f4 e4 d4 a4 | e2. r4 | c4 <b4 a4 >f4 | e2. r4 | d4 e4 f4 a4 | g4 e4 c4 <a4 | b4 >d4 f4 e4 | d4. c <b2'
    bc = 'Dm | Am | F | C | Dm | Am7 | Bm7b5 | E7sus4 E7'
    def beat(full): t.drum('skin', 'o.....i.', .34); t.drum('wood', '...o..o.' if full else '......o.', .18); t.drum('shaker', '..i...i.', .26)
    with t.part('Am | Am | F | E7sus4 E7', 'stair'):
        t.arp('marimba', '0.21.2.1', near=57, loud=.44); t.bass('wave', '1.....5.', loud=.60); beat(False)
    with t.part(ac, 'lamp'):
        t.sing('thin', a, loud=.62); t.arp('marimba', '0.21.2.1', near=57, loud=.38); t.bass('wave', '1..1..5.', loud=.60); t.pad('strings', near=55, loud=.18); beat(True)
    with t.part(ac, 'lamp again'):
        t.sing('ocarina', a, loud=.60); t.arp('marimba', '0.21.2.1', near=57, loud=.36, pan=-.25); t.arp('pizz', '..2...3.', near=64, loud=.30, pan=.3); t.bass('wave', '1..1..5.', loud=.60); t.pad('strings', near=55, loud=.22); beat(True)
    with t.part(bc, 'hall'):
        t.sing('flute', b, loud=.58); t.pad('choir', near=57, loud=.24); t.arp('harp', '0121 2121', near=57, loud=.32, wide=.3); t.bass('wave', '1---5---', loud=.56); beat(False)
    with t.part(ac, 'down'):
        t.sing('thin', a, loud=.52, double=('ocarina', 0, .55)); t.arp('marimba', '0.21.2.1', near=57, loud=.38); t.bass('wave', '1..1..5.', loud=.60); t.pad('strings', near=55, count=4, loud=.22); beat(True)
    return t


@tune
def dungeon_2():
    """The middle floors: water that drips somewhere, and something that listens."""
    t = Tune('dungeon_2', 80, key='G', hall=(3.4, 1.4, 3600, .48), echo=(.56, .46, 2000, .7), lufs=-20, roof=9000)
    a = 'l4 o4 b2 >e f | g2. e | c2 <a b | >e2 d+2 | <b2 >e f | b2. g | a g f e | d+2. r'
    ac = 'Em9 | Cmaj7 | Am7 | B7sus4 B7 | Em9 | G | F#m7b5 | B7'
    b = 'l8 o4 a4. >e a4 g4 | e2. r4 | c4. e g4 a4 | b2. r4 | a4. g e4 c4 | g4. e c4 <g4 | a4 >c4 e4 g4 | f2 d+2'
    bc = 'Am7 | Em7 | Am7 | Em7 | Fmaj7 | C | Am7 | B7'
    drip = '3......4 ....2...'
    with t.part('Em9 | Em9 | Cmaj7 | B7', 'drops'):
        t.arp('vibes', drip, near=64, loud=.34, wide=.5); t.pad('glass', near=55, loud=.30); t.bass('round', '1-------', loud=.46)
    with t.part(ac, 'listen'):
        t.sing('flute', a, loud=.56); t.arp('vibes', drip, near=64, loud=.28, wide=.5); t.pad('glass', near=55, loud=.30); t.bass('round', '1....5..', loud=.50); t.drum('skin', 'i.......', .30)
    with t.part(bc, 'answer'):
        t.sing('celesta', b, loud=.42); t.sing('bows', b, up=-12, loud=.24, main=False, pan=-.2); t.pad('choir', near=57, loud=.22); t.arp('harp', '0.1.2.1.', near=57, loud=.30, wide=.3); t.bass('round', '1---5---', loud=.50); t.drum('skin', 'i.....i.', .28)
    with t.part(ac, 'listen again'):
        t.sing('ocarina', a, loud=.54, double=('glass', 12, .30)); t.arp('vibes', drip, near=64, loud=.28, wide=.5); t.pad('strings', near=55, loud=.22); t.bass('round', '1....5..', loud=.50); t.drum('skin', 'i.....i.', .30); t.drum('wood', '..........i.....', .20)
    return t


@tune
def dungeon_3():
    """The hot floors: big drums far below and horns that do not care for guests."""
    t = Tune('dungeon_3', 104, key='F', hall=(2.6, 1.3, 3800, .38), echo=(.43, .34, 2000, .45), lufs=-18.5)
    a = 'l8 o4 d4. f a4 g f | e f d2. | f4. g b4 a g | a2. r4 | a4. >d d4 c <b | b4 g4 >d2 | e-4. d <b4 g4 | a4 >c+4 <a4 e4'
    ac = 'Dm | Dm | Bb | A7 | Dm | Gm | Eb | A7'
    b = 'l4 o5 d2. <b | a2. r | >e-2. <b | a2. r | >d2 g f | f2 d <b | >e2 d <b | a2 >c+2'
    bc = 'Gm | Dm | Eb | Dm | Gm | Bb | Em7b5 | A7'
    def beat(): t.drum('skin', 'x..o..o.', .50); t.drum('conga', '..o..o.o', .30); t.drum('shaker', '..i...i.', .26)
    with t.part('Dm | Dm | Eb | A7', 'heat'):
        t.arp('pizz', '0.00.0.1', near=50, loud=.44); t.bass('wave', '1.11.1.5', near=38, loud=.60); beat()
    with t.part(ac, 'embers'):
        t.sing('horn', a, loud=.74); t.arp('pizz', '0.21.2.1', near=57, loud=.36); t.bass('wave', '1.11.1.5', near=38, loud=.58); t.pad('strings', near=53, loud=.20); beat()
    with t.part(bc, 'bellows'):
        t.sing('choir', b, loud=.52); t.sing('flute', b, up=0, loud=.28, main=False); t.arp('marimba', '0.21.2.1', near=57, loud=.36); t.bass('wave', '1..1..5.', near=38, loud=.58); beat()
    with t.part(ac, 'embers again'):
        t.sing('horn', a, loud=.62, double=('thin', 12, .38)); t.arp('pizz', '0.21.2.1', near=57, loud=.36); t.bass('wave', '1.11.1.5', near=38, loud=.58); t.pad('strings', near=53, count=4, loud=.24); beat(); t.drum('snare', '....i...|....i.ii', .28)
    return t


@tune
def dungeon_4():
    """The last door. Somebody remembers the tune of the town, in the minor and a long way from home."""
    t = Tune('dungeon_4', 66, key='Gm', hall=(4.0, 1.5, 3400, .55), echo=(.91, .42, 1800, .6), lufs=-20, roof=8500)
    a = 'l8 o4 b a b4 d4 e4 | g4 a2. | b a b4 >d4 <b4 | a2. r4 | >c <b >c4 <e4 g4 | b4 a4 g4 e4 | a b >c4 <a4 f+4 | g2. r4'
    ac = 'Gm | Cm D | Gm/Bb | D7 | Cm7 | Gm Eb | Am7b5 D7 | Gm'
    with t.part('Gm | Eb | Cm | D7sus4 D7', 'door'):
        t.pad('choir', near=55, loud=.34); t.bass('deep', '1-------', near=36, loud=.60); t.arp('chimes', '2.......|........|3.......|........', near=67, loud=.28); t.drum('skin', 'x.......|......i.', .44)
    with t.part(ac, 'far from home'):
        t.sing('musicbox', a, up=12, loud=.40); t.pad('strings', near=55, loud=.26); t.bass('deep', '1-------', near=36, loud=.58); t.drum('skin', 'o.......', .38); t.arp('harp', '....1.2.', near=62, loud=.24)
    with t.part(ac, 'further'):
        t.sing('bows', a, loud=.62); t.pad('choir', near=55, loud=.28); t.arp('harp', '0121 2121', near=55, loud=.30, wide=.3); t.bass('deep', '1---5---', near=36, loud=.58); t.drum('skin', 'x.....o.', .40)
    return t


# ---- when it is serious -----------------------------------------------------------------------------------------------------------------------
@tune
def boss():
    """Against something big. Quick feet, a brave tune, and never shrill."""
    t = Tune('boss', 146, key='G', hall=(1.5, 1.0, 4600, .24), echo=(.31, .3, 2400, .35), lufs=-17.5)
    a = 'l8 o4 e4. f g4 b4 | >c4. <b g2 | a4. b >d4 <a4 | b2. r4 | >e4. d <b4 g4 | g4 e4 g4 >c4 | <a4. b >c4 e4 | d+2. r4'
    ac = 'Em | C | D | Em | Em | C | Am | B7'
    b = 'l8 o5 d2 <b4 g4 | a2. f4 | g4. a b4 >e4 | c2. r4 | d2 <b4 >d4 | f2 d4 <a4 | >g4. f e4 c4 | d+4 f4 b2'
    bc = 'G | D/F# | Em | C | G | D | C | B7'
    def beat(): t.drum('kick', 'x..xx...', .52); t.drum('snare', '..x...x.', .40); t.drum('hat', 'oioioioi', .24); t.drum('skin', 'o.......', .36)
    run = '1.111.35'
    with t.part('Em | Em | C | B7', 'feet'):
        t.bass('wave', run, near=40, loud=.66); t.arp('bows', '0.001.2.', near=52, loud=.40); beat()
    with t.part(ac, 'brave'):
        t.sing('brass', a, loud=.70); t.arp('bows', '0.12.1.2', near=57, loud=.32, pan=-.25); t.bass('wave', run, near=40, loud=.62); beat()
    with t.part(ac, 'braver'):
        t.sing('brass', a, loud=.58, double=('pulse', 12, .46)); t.arp('bows', '0.12.1.2', near=57, loud=.32, pan=-.25); t.pad('strings', near=59, loud=.22); t.bass('wave', run, near=40, loud=.62); beat()
    with t.part(bc, 'light'):
        t.sing('flute', b, loud=.60, double=('bows', -12, .60)); t.arp('harp', '0123 4321', near=59, loud=.36, wide=.35); t.pad('strings', near=59, count=4, loud=.26); t.bass('wave', '1.1.5.1.', near=40, loud=.62); t.drum('kick', 'x...x...', .48); t.drum('snare', '....x...', .36); t.drum('hat', 'oioioioi', .22)
    with t.part(ac, 'brave at last'):
        t.sing('brass', a, loud=.60, double=('pulse', 12, .46)); t.sing('horn', a, up=-12, loud=.34, main=False); t.arp('bows', '0.12.1.2', near=57, loud=.32, pan=-.25); t.pad('strings', near=59, loud=.24); t.bass('wave', run, near=40, loud=.62); beat()
    return t


@tune
def raid():
    """Something is at the walls. A bell, a drum, everybody out."""
    t = Tune('raid', 134, key='Gm', hall=(1.6, 1.0, 4400, .26), lufs=-17.5)
    a = 'l8 o4 g4 g a b4 g4 | >d2 <b4 g4 | g4 b4 >e2 | d2 <a4 f+4 | b4 b a b4 >d4 | c4. <a f4 a4 | g4 b4 >e4 g4 | f+2. r4'
    ac = 'Gm | Gm | Eb | D7 | Gm | F | Eb | D7'
    b = 'l8 o5 g2 d4 <b4 | a2 >f4 c4 | e4. d <b4 g4 | a2. r4 | >e4 d4 c4 <g4 | b4 >d4 f4 d4 | c4 <a4 >e4 c4 | d2 <f+2'
    bc = 'Gm | F | Eb | D | Cm | Bb | Am7b5 | D7'
    def beat(): t.drum('kick', 'x...x...', .50); t.drum('snare', '..o.o.oo|..o.o.o.', .36); t.drum('skin', 'x.....o.', .40); t.drum('hat', '..o...o.', .20)
    down = -3                    # a boss's opening ends on B7, and this must be able to follow it
    with t.part(shift('Gm | Gm | Eb | D7', down), 'bell'):
        t.arp('chimes', '3...3...', near=70, loud=.36); t.bass('wave', '1.1.1.5.', near=40, loud=.64); beat()
    with t.part(shift(ac, down), 'walls'):
        t.sing('horn', a, up=down, loud=.76); t.arp('bows', '0.11.0.1', near=57, loud=.32); t.bass('wave', '1.1.1.5.', near=40, loud=.62); beat()
    with t.part(shift(bc, down), 'gate'):
        t.sing('bows', b, up=down, loud=.62, double=('ocarina', 0, .42)); t.arp('pizz', '0.2.1.2.', near=57, loud=.36); t.pad('strings', near=57, loud=.22); t.bass('wave', '1.1.5.1.', near=40, loud=.62); beat()
    with t.part(shift(ac, down), 'walls again'):
        t.sing('horn', a, up=down, loud=.64, double=('pulse', 12, .42)); t.arp('bows', '0.11.0.1', near=57, loud=.32); t.pad('strings', near=57, loud=.22); t.bass('wave', '1.1.1.5.', near=40, loud=.62); beat(); t.arp('chimes', '3.......', near=70, loud=.24)
    return t


# ---- days to remember --------------------------------------------------------------------------------------------------------------------------
@tune
def wedding():
    """The town's tune as a waltz. At this tempo the dance begins 34.3 seconds in, and that is when the two kiss."""
    t = Tune('wedding', 105, beats=3, key='G', hall=(2.6, 1.3, 5200, .40), lufs=-18)
    up = 3
    with t.part(shift('C | D | G | G', up), 'aisle'):
        t.arp('harp', '012345', near=58, loud=.50, wide=.4); t.pad('strings', near=58, loud=.30); t.bass('deep', '1-----', loud=.5); t.arp('chimes', '3.....|2.....|4.....|......', near=72, loud=.34)
    with t.part(shift(WALTZ_CHORDS, up), 'vows'):
        t.sing('flute', WALTZ, up=up, loud=.72); t.strum('harp', '..o.o.', near=58, loud=.34); t.pad('strings', near=58, loud=.30); t.bass('round', '1-----', loud=.54)
    with t.part(shift(WALTZ_CHORDS, up), 'dance'):
        t.sing('bows', WALTZ, up=up, loud=.66, double=('celesta', 12, .34)); t.sing('horn', WALTZ, up=up - 12, loud=.24, main=False); t.arp('harp', '012343', near=58, loud=.36, wide=.35); t.pad('strings', near=60, count=4, loud=.32); t.bass('round', '1-----|1---5-', loud=.54); t.drum('triangle', '..i.i.', .14); t.arp('chimes', '3.....|......|......|......', near=72, loud=.26)
    return t


@tune
def story():
    """For the first pages: how somebody came to a small town with next to nothing."""
    t = Tune('story', 74, key='G', hall=(2.8, 1.3, 4600, .44), lufs=-20, roof=9000)
    with t.part('Em | C | G | D', 'page'):
        t.arp('harp', '0.1.2.1.', near=59, loud=.46, wide=.3); t.pad('strings', near=55, loud=.22); t.bass('deep', '1-------', loud=.48)
    with t.part(HILL_CHORDS, 'road'):
        t.sing('bows', HILL, up=-12, loud=.60); t.arp('harp', '0.1.2.1.', near=59, loud=.40, wide=.3); t.pad('strings', near=55, loud=.22); t.bass('deep', '1-------', loud=.50)
    with t.part(AMBER_CHORDS, 'town'):
        t.sing('ocarina', AMBER, loud=.60); t.arp('harp', '0121 2121', near=57, loud=.36, wide=.3); t.pad('strings', near=57, loud=.26); t.bass('deep', '1---5---', loud=.50)
    with t.part(HILL_CHORDS, 'road again'):
        t.sing('flute', HILL, up=0, loud=.50); t.sing('bows', HILL, up=-12, loud=.34, main=False); t.arp('harp', '0121 2121', near=59, loud=.36, wide=.3); t.pad('strings', near=57, loud=.26); t.bass('deep', '1---5---', loud=.50)
    return t
