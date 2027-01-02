"""The open sea has tunes of its own, and the Maybe Tuesday is heard: her wake, her sails, her anchor, her timbers.

    python boat_songs.py [names...]        makes them, or only these, below Assets/Resources/Sound (or below SOUND_ROOT, as make.py does)
    python boat_songs.py judge             says what an ear would mind in the melodies

Both tunes stand in C, where Nerissa sings her five notes (A C E D C, song_far): from the rocks she is heard over them. The lake keeps its
rocking boat song; out here the tune walks in four, and the sixteenths under it are the water along the hull. By night the same melody
stands over other chords, and in the middle of it the strings answer with her five notes.
"""
import os, random, sys, tempfile, shutil, wave
import noises
from band import Tune
from noises import Din, breathing, fall, flat, ping, round_, thump

ALL = {}


def made(kind, loud, what):
    def put(f): ALL[f.__name__] = (kind, f, loud, what); return f
    return put


# ---- the tunes ----------------------------------------------------------------------------------------------------------------------------
BLUE = 'l8 o5 c4. <g >c4 e4 | d2. <g4 | >c4. <a >c4 e4 | f4 e4 c2 | g4. e c4 e4 | a4 g4 f4 c4 | d4. e f4 <b4 | >c2. r4'
BLUE_CHORDS = 'C | G/B | Am7 | Fmaj7 | C/E | F | Dm7 G7 | C'
BLUE_HIGH = 'l8 o5 c4. <g >c4 e4 | d2. <g4 | >c4. <a >c4 e4 | f4 e4 c2 | g4. e c4 g4 | a4 >c4 <a4 g4 | f4. e d4 <b4 | >c2. r4'
BLUE_NIGHT = 'Am7 | Em7 | Fmaj7 | Dm9 | C/G | Fmaj7 | Dm7 G7 | Am7'
FAR = 'l8 o5 e2 d4 c4 | <a2. >c4 | e4. d c4 <g4 | >d2. r4 | e2 g4 e4 | d4. <b g4 b4 | a4 >c4 f4 e4 | d2. r4'
FAR_CHORDS = 'Am | F | C/G | G | Am | Em7 | Fmaj7 | G7sus4 G7'
WIND = 'l8 o5 a4. g f4 a4 | b4. a g4 d4 | g4. f e4 <b4 | >c2. e4 | f4. e d4 f4 | g4. f d4 <b4 | >c4 d4 e4 g4 | d2. r4'
WIND_CHORDS = 'F | G | Em7 | Am7 | Dm7 | G7 | Am7 | G7sus4 G7'
HERS = 'l4 o4 a >c e2 | d c2 r | e g e2 | d2 <b a'
HERS_CHORDS = 'Am | Fmaj7 | C/G | G'


@made('tune', .54, 'The Long Blue by day')
def sea_day():
    """No island for an hour, and every sail is up: a horn that looks far ahead, and the water running along underneath."""
    t = Tune('sea_day', 100, key='C', hall=(2.1, 1.15, 5200, .36), echo=(.45, .30, 2600, .45), lufs=-18.5)
    def water(loud, voice='nylon'): t.arp(voice, '0123 2101 2343 2121', near=57, loud=loud, wide=.35)
    def deck(full):
        t.drum('shaker', 'o.iio.ii', .22); t.drum('skin', 'o.....i.|o..i..o.' if full else 'o.......', .34)
        if full: t.drum('kick', 'o...o...', .30); t.drum('conga', '..i...o.', .22)
        t.drum('swell', 'i.......|........|........|........', .20)
    with t.part('C | F/C | C | G7sus4', 'the sails fill'):
        water(.34, 'harp'); t.pad('strings', near=57, loud=.24); t.bass('round', '1-------', loud=.50); t.arp('horn', '........|........|........|....1.2.', near=55, loud=.34); t.drum('swell', 'o.......|........|i.......|........', .24)
    with t.part(BLUE_CHORDS, 'long blue'):
        t.sing('horn', BLUE, up=-12, loud=.60, double=('nylon', 12, .44)); water(.34); t.pad('strings', near=57, loud=.20); t.bass('round', '1--.5---', loud=.54); deck(False)
    with t.part(BLUE_CHORDS.replace('Dm7 G7', 'G7sus4 G7'), 'and the gulls'):
        t.sing('bows', BLUE_HIGH, loud=.54, double=('whistle', 0, .40)); water(.34); t.pad('strings', near=55, loud=.18); t.pad('horn', near=52, count=2, loud=.16); t.bass('plucked', '1--.5-.1', loud=.62); deck(True)
    with t.part(FAR_CHORDS, 'nothing in sight'):
        t.sing('flute', FAR, loud=.62); water(.30, 'harp'); t.pad('strings', near=59, loud=.24); t.pad('glass', near=57, loud=.16); t.bass('round', '1---5---', loud=.48); t.drum('shaker', '..i...i.', .18); t.drum('swell', 'i.......|........|........|........', .24); t.arp('celesta', '........|....4.5.|........|..5.4.3.', near=74, loud=.18, pan=.35)
    with t.part(WIND_CHORDS, 'the wind turns'):
        t.sing('whistle', WIND, loud=.44, double=('bows', -12, .84)); water(.34); t.strum('uke', '..o...o.', near=60, loud=.22, short=.6); t.pad('strings', near=57, loud=.20); t.bass('plucked', '1--.5-.n', loud=.62); deck(True)
    with t.part(BLUE_CHORDS.replace('Dm7 G7', 'G7sus4 G7'), 'all sails'):
        t.sing('horn', BLUE_HIGH, up=-12, loud=.54, double=('bows', 12, .70)); t.sing('flute', BLUE_HIGH, loud=.24, main=False, pan=.3); water(.36); t.pad('strings', near=57, count=4, loud=.24); t.bass('plucked', '1--.5-.1', loud=.64); t.bass('deep', '1-------', near=36, loud=.26); deck(True)
    return t


@made('tune', .57, 'The Long Blue by night')
def sea_night():
    """A lamp at the stern, a road of moonlight, and five notes that come from somewhere else."""
    t = Tune('sea_night', 64, key='C', hall=(3.3, 1.4, 4200, .48), echo=(.70, .38, 2200, .5), lufs=-19.5, roof=9000)
    def water(loud): t.arp('harp', '0.1.2.3.2.1.2.1.', near=57, loud=loud, wide=.4)
    with t.part('Am7 | Fmaj7 | Am7 | Fmaj7', 'the lamp'):
        water(.34); t.pad('glass', near=57, loud=.30); t.bass('round', '1-------', near=41, loud=.44); t.arp('chimes', '........|4.......|........|3.......', near=72, loud=.15); t.drum('swell', 'i.......|........', .18)
    with t.part(BLUE_NIGHT, 'long dark blue'):
        t.sing('ocarina', BLUE, loud=.46); water(.28); t.pad('glass', near=57, loud=.26); t.pad('strings', near=52, count=2, loud=.14); t.bass('round', '1---5---', near=41, loud=.44); t.drum('swell', 'i.......|........|........|........', .18)
    with t.part(HERS_CHORDS, 'five notes'):
        t.sing('bows', HERS, loud=.46); t.sing('glass', HERS, up=12, loud=.30, main=False, pan=.25); water(.24); t.pad('strings', near=55, loud=.20); t.bass('round', '1-------', near=41, loud=.42)
    with t.part(FAR_CHORDS, 'the road of light'):
        t.sing('vibes', FAR, loud=.54); water(.26); t.pad('strings', near=57, loud=.20); t.pad('glass', near=60, loud=.18); t.bass('round', '1---5---', near=41, loud=.44); t.arp('celesta', '........|....4.3.|........|..4...5.', near=74, loud=.15, pan=.35)
    with t.part(BLUE_NIGHT, 'home is somewhere there'):
        t.sing('horn', BLUE, up=-12, loud=.40, double=('musicbox', 24, .42)); water(.28); t.pad('glass', near=57, loud=.26); t.bass('round', '1-------', near=41, loud=.44); t.drum('swell', 'i.......|........|........|........', .16)
    return t


# ---- the boat -----------------------------------------------------------------------------------------------------------------------------
def boat_wake(side):
    """Water that runs along the planks: it rushes, it gurgles, and now and then the bow goes through a small one. Sixteen seconds, and round again."""
    long, r = 18, random.Random(700 + side)
    d = Din(long).hiss(breathing(long, .30, .52, 1.3, 701 + side), 'pink', seed=702 + side).band(breathing(long, 480, 820, 1.7, 703 + side), .7)
    d.add(Din(long).hiss(breathing(long, .04, .11, .8, 704 + side), 'white', seed=705 + side).band(breathing(long, 2300, 3300, 1.1, 706 + side), .8))
    d.add(Din(long).hiss(breathing(long, .16, .30, 2.2, 707), 'brown', seed=708).low(220))
    bows = random.Random(709)
    for i in range(6):                                                                        # the bow goes into one: both ears in the same moment
        t = 1.6 + i * 2.65 + bows.uniform(-.4, .4); d.add(Din(1.3).hiss([(0, 0), (.10, .46), (.34, .24), (1.2, 0)], 'pink', seed=720 + i * 2 + side).band([(0, 700), (.12, 1900), (1.1, 800)], .6), t, bows.uniform(.55, .9))
    for i in range(150):                                                                      # and what gurgles behind her
        t = r.uniform(0, long - .2); f = r.uniform(330, 820); d.add(Din(.11).tone('sine', [(0, f), (.06, f * r.uniform(1.3, 1.9))], fall(r.uniform(.03, .12), .004, .05)), t)
    return round_(d.low(3400, .6), 2)


def cloth(d, at, loud, seed, dark=900, snap=.05):
    """Canvas claps once: a low slap, and the crackle of its edge."""
    d.add(Din(.32).hiss(fall(loud, .004, .16), 'brown', seed=seed).band([(0, dark), (.16, dark * .55)], .7), at).add(Din(.12).hiss(fall(loud * .5, .002, snap), 'pink', seed=seed + 1).band(2100, .8), at + .004); return d


def rope(d, start, end, many, loud, seed, high=1250):
    """A rope runs through its block: wood that ticks, and a little squeal."""
    r = random.Random(seed)
    for i in range(many): x = i / many; d.add(Din(.05).tone('tri', high * r.uniform(.7, 1.1), fall(loud * r.uniform(.5, 1), .001, .016)).hiss(fall(loud * .5, .0008, .010), 'pink', seed=seed + i), start + (end - start) * x ** .9)
    return d


@made('noise', .54, 'The sails go up')
def boat_sails_up():
    """Hand over hand, the canvas claps twice, and then it takes the wind."""
    d = Din(2.2); rope(d, .02, .92, 17, .34, 740); d.add(Din(1.0).hiss([(0, 0), (.15, .16), (.8, .22), (.95, 0)], 'pink', seed=760).band([(0, 900), (.9, 1700)], .8))
    cloth(d, .50, .50, 762); cloth(d, .78, .66, 764); cloth(d, 1.02, .95, 766, 520, .07)
    d.add(Din(1.0).hiss([(0, 0), (.06, .42), (.30, .26), (.95, 0)], 'pink', seed=768).band([(0, 420), (.10, 760), (.9, 360)], .6), 1.02).add(thump(.4, 105, 52, .55, 770, 500), 1.03)
    return d.low(6000)


@made('noise', .48, 'The sails come down')
def boat_sails_down():
    d = Din(1.7); rope(d, .0, .55, 20, .26, 780, 1050)
    for i, (t, p) in enumerate(((.10, .55), (.27, .62), (.45, .52), (.62, .44), (.83, .30))): cloth(d, t, p, 790 + 3 * i, 760 - 60 * i)
    d.add(Din(.8).hiss([(0, 0), (.1, .24), (.5, .10), (.75, 0)], 'brown', seed=806).band(520, .7), .70)
    return d.low(4600)


@made('noise', .44, 'The anchor goes down')
def boat_anchor():
    """A few links over the rail, and the splash of something that does not float."""
    d = Din(2.0); r = random.Random(811)
    for i in range(11): t = .02 + i * .052 + r.uniform(-.008, .008); ping(d, 1050 * r.uniform(.86, 1.2), .20 + .012 * i, .07, t, ((1, 1), (1.53, .6), (2.64, .35))); d.hiss(fall(.16, .0006, .010, t), 'white', seed=812 + i)
    d.add(Din(1.2).hiss([(0, 0), (.02, .95), (.16, .46), (.5, .16), (1.15, 0)], 'pink', seed=830).band([(0, 1700), (.2, 900), (1.1, 420)], .5), .62).add(thump(.5, 120, 42, .95, 832, 700), .62)
    for i in range(22): t = .86 + r.random() * .9; f = r.uniform(260, 620); d.add(Din(.12).tone('sine', [(0, f), (.06, f * 1.7)], fall(.20 * (1.9 - t), .004, .05)), t)
    return d.low(5200)


@made('noise', .42, 'The boat comes about')
def boat_about():
    """The boom swings over, the sail is empty for a moment, and then it is full on the other side."""
    d = Din(1.15).hiss([(0, 0), (.16, .34), (.34, .12), (.5, 0)], 'pink', seed=840).band([(0, 420), (.2, 980), (.45, 520)], .8); cloth(d, .24, .42, 842); cloth(d, .40, .95, 844, 560, .06)
    d.add(Din(.6).hiss([(0, 0), (.04, .30), (.55, 0)], 'pink', seed=846).band([(0, 640), (.5, 340)], .6), .42); rope(d, .05, .36, 6, .22, 848)
    return d.add(timber(random.Random(850), .34), .44, .5).low(5600)


def timber(r, long):
    """Oak that gives: many small slips, slower at both ends, in the voice of a thick plank."""
    d = Din(long + .1); t = 0.0
    while t < long: x = t / long; d.add(Din(.03).hiss(fall(r.uniform(.5, 1) * (1 - abs(2 * x - 1) ** 3), .0006, .010), seed=1 + int(t * 9000)), t); t += 1 / (26 + 46 * (x if x < .6 else 1.2 - x) + r.uniform(-4, 4))
    out = d.new()
    for f, p in ((310, 1.0), (590, .8), (1120, .35)): e = d.new(); e.add(d); out.add(e.band([(0, f * .88), (long * .6, f * 1.14), (long, f * .95)], 7), 0, p)
    return out


@made('noise', .34, 'Her timbers give a little')
def boat_creak(): return Din(1.25).add(timber(random.Random(861), .74)).add(timber(random.Random(862), .30), .86, .55).tone('sine', [(0, 92), (.5, 108), (1.1, 88)], [(0, 0), (.3, .012), (1.1, 0)]).low(3000)


@made('noise', .30, 'A rope pulls at its block')
def boat_rope():
    d = Din(.95); d.tone('tri', [(0, 610), (.22, 720), (.40, 650)], [(0, 0), (.08, .10), (.28, .14), (.42, 0)], wobble=60, often=31).tone('tri', [(.5, 560), (.72, 640), (.85, 600)], [(0, 0), (.5, 0), (.6, .09), (.86, 0)], wobble=50, often=27)
    return rope(d, .04, .82, 9, .20, 870, 900).band(900, .5).low(3600)


# ---- into the files -----------------------------------------------------------------------------------------------------------------------
ALL['boat_wake'] = ('air', boat_wake, .70, 'Water runs along the boat'); noises.LOOPS['boat_wake'] = boat_wake       # make.py knows how an air is closed to a ring


def main(only):
    from make import FOLDER, RING, SOUND, encode, make
    with tempfile.TemporaryDirectory() as out:
        for kind in FOLDER: os.makedirs(os.path.join(out, kind)); os.makedirs(os.path.join(SOUND, FOLDER[kind]), exist_ok=True)
        for name in only or ALL:
            kind, f, loud, what = ALL[name]; wav = os.path.join(out, kind, name + '.wav')
            if kind == 'air': seconds = make(kind, name, out)
            elif kind == 'noise':
                d = f(); d.level(.8, 40, 8500); d.save(wav, half=True)
                with wave.open(wav) as w: seconds = w.getnframes() / w.getframerate()
            else: t = f(); t.render(RING).save(wav); seconds = t.seconds
            print(f'{name},{kind},{loud:.2f},{seconds:.4f},{what}', flush=True)                                    # its row in Sounds.csv
        for p, there, kind in list(encode(out)):
            if p and p.wait(): raise SystemExit('no mp3 came out')
            for f in os.listdir(there): shutil.copyfile(os.path.join(there, f), os.path.join(SOUND, FOLDER[kind], f))
        for f in os.listdir(os.path.join(out, 'noise')): shutil.copyfile(os.path.join(out, 'noise', f), os.path.join(SOUND, FOLDER['noise'], f))
        if os.environ.get('KEEP'): shutil.copytree(out, os.environ['KEEP'], dirs_exist_ok=True)


if __name__ == '__main__':
    a = sys.argv[1:]
    if a[:1] == ['judge']:
        for name in a[1:] or ALL:
            if ALL[name][0] == 'tune': t = ALL[name][1](); print(name, f'{t.seconds:.1f} s', *t.judge(), sep='\n   ')
    else: main(a)
