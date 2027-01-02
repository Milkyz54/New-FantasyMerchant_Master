"""The Forgotten Debt: the two tunes of Plumhollow, the music of the three endings, the first morning, and the spoon in the tea cup.

    python debt_songs.py [names...]        makes them, or only these, below Assets/Resources/Sound (or below SOUND_ROOT, as make.py does)
    python debt_songs.py judge             says what an ear would mind in the melodies

Plumhollow sings in five notes (D E F# A B), one for each of its stone governors. The endings are the town's own tune (AMBER in tunes.py):
whoever pays hears it stop before its last note, because that line is left empty; where the town is told, the witnesses join in one after the
other; whoever signs again hears it in the minor, with a clock, and it does not come home. After the signing the morning stays silent.
"""
import os, sys, tempfile, shutil, wave
from band import Tune, shift
from noises import Din, fall, ping
from tunes import AMBER, AMBER_CHORDS, AMBER_HIGH, AMBER_HIGH_CHORDS

ALL = {}


def made(kind, loud, what):
    def put(f): ALL[f.__name__] = (kind, f, loud, what); return f
    return put


# ---- Plumhollow, in D -------------------------------------------------------------------------------------------------------------------
STEPS = 'l8 o4 a4 b >d e4 d4 | f4. e d2 | <b4 a b >d4 e4 | <a2. r4 | a4 b >d e4 f4 | a4. f e4 d4 | e4 d <b a4 >e4 | d2. r4'
STEPS_CHORDS = 'D | Bm7 | G | A | D/F# | Bm7 | Em7 A | D'
STEPS_NIGHT = 'Bm7 | Gmaj7 | Em7 | A | D/F# | Bm7 | Em7 A | Bm7'
RIVER = 'l8 o5 b4. a b4 >d4 | <a4. f e4 d4 | e4 f a b4 a4 | f2. r4 | b4. >d <b4 a4 | a4 f e f4 a4 | b4 a f e4 d4 | e2. r4'
RIVER_CHORDS = 'G | D/F# | Em7 | Bm7 | G | D/F# | Em7 | A7sus4 A'
BRIDGE = 'l8 o4 f4 a b >d4 <b4 | b4. a b2 | a4 >d e f4 e4 | e2. r4 | f4. e d4 <b4 | >d4. <b a4 b4 | >e4 d <b >d4 e4 | <a2. r4'
BRIDGE_CHORDS = 'Bm7 | G | D | A | Bm7 | G | Em7 | A7sus4 A7'


@made('tune', .55, 'Plumhollow by day')
def plum_day():
    """Terraces, tea and somebody sweeping a step: a lute that hops, a flute above the roofs."""
    t = Tune('plum_day', 96, key='D', hall=(1.8, 1.05, 5000, .32), echo=(.47, .34, 2600, .5), lufs=-19)
    def walk(full):
        t.drum('wood', 'o..i..o.|o..i.oi.', .26); t.drum('shaker', '..i...i.', .24)
        if full: t.drum('conga', '..o..o.i', .26); t.drum('kick', 'o.....o.', .30)
    with t.part('D | G/D | D | A7sus4', 'gate'):
        t.arp('lute', '0.2.3.2.|0.2.4.3.', near=57, loud=.44); t.arp('harp', '........|..4.5.6.|........|..5.4.3.', near=66, loud=.34, wide=.3); t.bass('plucked', '1---5---', loud=.54); t.arp('chimes', '4.......|........', near=72, loud=.16); t.drum('wood', 'o.......|o...i...', .24)
    with t.part(STEPS_CHORDS, 'steps'):
        t.sing('flute', STEPS, loud=.68); t.arp('lute', '0.2.1.3.', near=57, loud=.36, pan=.22); t.bass('plucked', '1--.5--.', loud=.58); t.pad('glass', near=57, loud=.16); walk(False)
    with t.part(STEPS_CHORDS, 'steps again'):
        t.sing('bows', STEPS, loud=.58, double=('lute', 12, .46)); t.arp('harp', '0.1.2.3.', near=57, loud=.32, wide=.35); t.bass('plucked', '1--.5-.1', loud=.58); t.pad('strings', near=57, loud=.16); t.arp('celesta', '........|....4.5.|........|..5.4.3.', near=74, loud=.22, pan=.35); walk(True)
    with t.part(RIVER_CHORDS, 'river'):
        t.sing('flute', RIVER, up=-12, loud=.40, main=False); t.sing('ocarina', RIVER, loud=.56); t.arp('harp', '0123 4321', near=57, loud=.34, wide=.4); t.pad('strings', near=59, loud=.20); t.bass('plucked', '1---5---', loud=.56); walk(False)
    with t.part(BRIDGE_CHORDS, 'bridge'):
        t.sing('bows', BRIDGE, loud=.62); t.arp('lute', '0..2..3.', near=57, loud=.34, pan=.25); t.pad('glass', near=57, loud=.24); t.bass('round', '1---5---', loud=.50); t.drum('wood', 'o.......|....i...', .22); t.drum('triangle', 'i.......|........', .14)
    with t.part(STEPS_CHORDS, 'steps home'):
        t.sing('flute', STEPS, loud=.60, double=('bows', -12, .50)); t.arp('lute', '0.2.1.3.', near=57, loud=.36, pan=.22); t.arp('harp', '..2...3.', near=64, loud=.28, pan=-.25); t.bass('plucked', '1--.5-.1', loud=.58); t.pad('strings', near=57, loud=.18); walk(True)
    return t


@made('tune', .58, 'Plumhollow by night')
def plum_night():
    """The same steps under the lanterns. The same notes stand over other chords now, and nobody is in a hurry to shut."""
    t = Tune('plum_night', 66, key='D', hall=(3.0, 1.3, 4200, .46), echo=(.68, .40, 2200, .5), lufs=-20, roof=9000)
    with t.part('Bm7 | Gmaj7 | Bm7 | Gmaj7', 'lanterns'):
        t.arp('harp', '0.1.2.3.', near=57, loud=.38, wide=.35); t.pad('glass', near=57, loud=.30); t.bass('round', '1-------', near=41, loud=.44); t.arp('chimes', '........|3.......|........|4.......', near=71, loud=.18); t.drum('wood', 'o.......|........', .16)
    with t.part(STEPS_NIGHT, 'steps'):
        t.sing('vibes', STEPS, loud=.56); t.arp('harp', '0.1.2.1.', near=57, loud=.28, wide=.3); t.pad('glass', near=57, loud=.28); t.bass('round', '1---5---', near=41, loud=.44); t.drum('wood', 'o.......|......i.', .16)
    with t.part(RIVER_CHORDS, 'river'):
        t.sing('bows', RIVER, up=-12, loud=.54); t.arp('harp', '0.1.2.3.', near=57, loud=.28, wide=.35); t.pad('strings', near=55, loud=.22); t.bass('round', '1---5---', near=41, loud=.44); t.arp('musicbox', '........|....5.4.|........|..4.5...', near=74, loud=.18, pan=.3)
    with t.part(STEPS_NIGHT, 'steps, and the water'):
        t.sing('flute', STEPS, loud=.46); t.sing('musicbox', STEPS, up=12, loud=.24, main=False, pan=.25); t.arp('harp', '0123 2121', near=57, loud=.26, wide=.35); t.pad('glass', near=57, loud=.28); t.bass('round', '1-------', near=41, loud=.44); t.drum('wood', 'o.......|........', .16)
    return t


# ---- the last night -----------------------------------------------------------------------------------------------------------------------
@made('piece', .66, 'The Final Account: paid in full')
def last_song1():
    """The town's tune, alone. The last bar belongs to a name that is not written, so nobody sings it."""
    t = Tune('last_song1', 68, key='G', hall=(2.8, 1.25, 4600, .44), lufs=-19.5, roof=9500); up = 3
    with t.part(shift('Cmaj7 | D7sus4', up), 'the pen is put down'):
        t.arp('harp', '0.1.2.3.', near=58, loud=.44, wide=.3, hold=2); t.pad('glass', near=58, loud=.24); t.bass('deep', '1-------', loud=.44)
    with t.part(shift(AMBER_CHORDS, up), 'the town'):
        t.sing('ocarina', AMBER[:AMBER.rindex('|')] + '| r1', up=up, loud=.62); t.arp('harp', '0.2.1.2.', near=58, loud=.36, wide=.3, hold=2); t.pad('strings', near=57, loud=.24); t.bass('deep', '1---5---', loud=.48)
    with t.part(shift('G', up), 'the empty line'):
        t.arp('harp', '0...2...', near=58, loud=.26, wide=.3, hold=4); t.pad('glass', near=58, loud=.20); t.bass('deep', '1-------', loud=.40)
    return t


@made('piece', .68, 'The Final Account: the town is told')
def last_song2():
    """One of them begins. By the eighth bar four of them are playing, and then everybody is."""
    t = Tune('last_song2', 84, key='G', hall=(2.4, 1.2, 5200, .40), lufs=-18.5)
    lines, chords = [x.strip() for x in AMBER[len('l8 o4 '):].split('|')], [x.strip() for x in AMBER_CHORDS.split('|')]
    came = []
    for i, (who, loud, pan) in enumerate([('nylon', .74, -.10), ('ocarina', .50, .20), ('bows', .40, -.25), ('horn', .30, .15)]):
        came.append((who, loud, pan)); first = 2 * i
        with t.part(' | '.join(chords[first:first + 2]), f'witness {i + 1}'):
            words = 'l8 o4 ' + ' | '.join(lines[first:first + 2])
            for n, (voice, v, side) in enumerate(came): t.sing(voice, words, up=-12 if voice == 'horn' else 0, loud=v, pan=side, main=n == 0, legato=1.2 if voice == 'nylon' else .96)
            t.bass('plucked', '1---5---', loud=.40 + .05 * i); t.arp('harp', '0.2.1.2.', near=57, loud=.16 + .06 * i, wide=.3)
            if i > 1: t.pad('strings', near=57, loud=.10 * i)
    with t.part(shift(AMBER_HIGH_CHORDS, 2), 'everybody'):
        t.sing('flute', AMBER_HIGH, up=2, loud=.62, double=('bows', 0, .60)); t.sing('ocarina', AMBER_HIGH, up=2, loud=.30, main=False, pan=.25); t.sing('horn', AMBER_HIGH, up=2 - 12, loud=.30, main=False, pan=-.15); t.arp('harp', '0123 4321', near=57, loud=.36, wide=.35); t.pad('strings', near=59, count=4, loud=.30); t.pad('choir', near=62, count=3, loud=.24); t.bass('plucked', '1--.5-.1', loud=.58); t.bass('deep', '1-------', loud=.34)
        t.drum('shaker', 'o.i.o.i.', .28); t.drum('conga', '..o...o.', .24); t.drum('kick', 'o.....o.', .30)
    with t.part(shift('G', 2), 'by the same light'):
        t.arp('harp', '0123 4567', near=57, loud=.34, wide=.4, hold=3); t.pad('strings', near=59, count=4, loud=.28); t.pad('choir', near=62, loud=.22); t.bass('deep', '1-------', loud=.44); t.arp('chimes', '3.......', near=74, loud=.22)
    return t


@made('piece', .66, 'The Final Account: signed again')
def last_song3():
    """The tune of the town in the minor on a music box, and a clock. It stops on a chord that wants to go on."""
    t = Tune('last_song3', 60, key='Gm', hall=(3.6, 1.45, 3600, .52), echo=(.75, .42, 1900, .55), lufs=-20, roof=8500)
    words = 'l8 o4 b a b4 d4 e4 | g4 a2. | b a b4 >d4 <b4 | a2. r4 | >c <b >c4 <e4 g4 | b4 a4 g4 e4 | a b >c4 <a4 f+4 | g2. r4'
    with t.part('Gm | Ebmaj7', 'the clock'):
        t.drum('wood', 'i...i...', .30); t.pad('glass', near=55, loud=.28); t.bass('deep', '1-------', near=36, loud=.50); t.arp('harp', '....1.2.', near=62, loud=.20)
    with t.part('Gm | Cm D | Gm/Bb | D7 | Cm7 | Gm Eb | Am7b5 D7 | Ebmaj7', 'the same name'):
        t.sing('musicbox', words, up=12, loud=.46); t.sing('bows', words, loud=.26, main=False, pan=-.2); t.pad('strings', near=55, loud=.22); t.bass('deep', '1-------', near=36, loud=.52); t.arp('harp', '....1.2.', near=62, loud=.22); t.drum('wood', 'i...i...', .26)
    with t.part('D7sus4', 'not home'):
        t.pad('glass', near=55, loud=.28); t.bass('deep', '1-------', near=36, loud=.46); t.drum('wood', 'i...i...', .22); t.arp('musicbox', '0.......', near=79, loud=.20)
    return t


@made('piece', .66, 'The first morning after the account was closed')
def last_dawn():
    """A chair is carried out in front of the shop."""
    t = Tune('last_dawn', 84, key='G', hall=(1.9, 1.05, 5200, .34), lufs=-19)
    with t.part('G | C/G | G | C/G', 'shutters'):
        t.arp('nylon', '0.2.3.2.', near=55, loud=.42); t.bass('round', '1---5---', loud=.44); t.arp('celesta', '........|....4.5.|........|..3.4.5.', near=74, loud=.24, pan=.3); t.pad('glass', near=59, loud=.18)
    with t.part(AMBER_HIGH_CHORDS, 'the chair'):
        t.sing('ocarina', AMBER_HIGH, loud=.58, double=('celesta', 12, .24)); t.arp('nylon', '0121 2121', near=55, loud=.34, wide=.2); t.pad('strings', near=59, loud=.20); t.bass('round', '1---5---', loud=.50); t.drum('shaker', '..i...i.', .20)
    with t.part('G', 'sit and rest'):
        t.arp('nylon', '0.1.2.3.', near=55, loud=.32, hold=3); t.pad('strings', near=59, loud=.18); t.bass('round', '1-------', loud=.42)
    return t


# ---- the tea cup --------------------------------------------------------------------------------------------------------------------------
@made('noise', .42, 'A spoon in a tea cup')
def debt_spoon():
    """Round the cup three times, a touch of the rim each time, and then the spoon is laid on the saucer."""
    d = Din(1.9)
    for i, t in enumerate((.02, .34, .63)):
        d.hiss(fall(.05, .05, .20, t), 'pink', seed=510 + i)                                                        # the spoon goes through the tea
        ping(d, 1480 * (1, 1.06, .97)[i], (.50, .36, .44)[i], .42, t + .10, ((1, 1), (1.52, .30), (2.31, .34), (3.42, .12)))   # porcelain
        d.hiss(fall(.12, .0006, .012, t + .10), 'white', seed=520 + i)
    ping(d, 1130, .55, .62, 1.02, ((1, 1), (1.49, .40), (2.24, .26), (3.10, .10))); ping(d, 1172, .22, .30, 1.09, ((1, 1), (2.3, .3)))
    d.hiss(fall(.16, .0006, .018, 1.02), 'white', seed=530)
    return d


# ---- into the files -----------------------------------------------------------------------------------------------------------------------
def main(only):
    from make import FOLDER, RING, SOUND, encode
    with tempfile.TemporaryDirectory() as out:
        for kind in FOLDER: os.makedirs(os.path.join(out, kind)); os.makedirs(os.path.join(SOUND, FOLDER[kind]), exist_ok=True)
        for name in only or ALL:
            kind, f, loud, what = ALL[name]; t = f(); wav = os.path.join(out, kind, name + '.wav')
            if kind == 'noise':
                t.level(.8, 40, 8500); t.save(wav, half=True)
                with wave.open(wav) as w: seconds = w.getnframes() / w.getframerate()
            else: t.render(RING if kind == 'tune' else 2.5).save(wav); seconds = t.seconds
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
            if ALL[name][0] != 'noise': t = ALL[name][1](); print(name, f'{t.seconds:.1f} s', *t.judge(), sep='\n   ')
    else: main(a)
