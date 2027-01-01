"""The seven sounds of the trophy hall, written for it and played by the game's own little synthesizer (Doc/Dev/Sound, which is used and not changed).
All of them stand in G, as the tune of the town does, so that they lie on top of the music. The first trophy and the last one share the ring of one coin.
    python trophy_sounds.py          (writes Assets/Achievements/Resources/Achievements/Sounds, and sounds.txt with what was measured)
"""
import math, os, subprocess, sys, tempfile, wave
from array import array
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(os.path.join(HERE, '..', '..', '..', '..')); TOOLS = os.path.join(ROOT, 'Doc', 'Dev', 'Sound')
sys.path.insert(0, TOOLS); sys.dont_write_bytecode = True
from jingles import clock, put, run, beat
from noises import Din, fall, flat, ping, key
OUT = os.path.join(ROOT, 'Assets', 'Achievements', 'Resources', 'Achievements', 'Sounds')


def coin(t, at, loud=.34): put(t, 'celesta', at, .5, 'd6', loud); put(t, 'celesta', at + .07, .9, 'g6', loud * .9); put(t, 'chimes', at + .07, 1.0, 'g6', loud * .5)


def earned():
    """A coin rings, and the first step of the town's tune goes up instead of down."""
    t = clock('earned', 1.7, hall=(1.5, 1.0, 5000, .32), lufs=-20.5); coin(t, 0)
    for at, long, name in ((.16, .15, 'd5'), (.31, .15, 'g5'), (.46, .15, 'b5'), (.61, .15, 'a5'), (.76, .8, 'd6')): put(t, 'ocarina', at, long, name, .44, main=True); put(t, 'musicbox', at, long + .3, name, .26)
    put(t, 'harp', .16, .6, 'g3 d4 b4', .34, roll=.03); put(t, 'harp', .76, .9, 'g3 d4 g4 b4', .36, roll=.03); put(t, 'round', .16, .5, 'g2', .32); put(t, 'round', .76, .8, 'g2', .38); return t


def special():
    """Horns from the town hall: the tune itself, proud, with the coin on its last chord."""
    t = clock('special', 3.2, hall=(1.8, 1.1, 4600, .34), lufs=-19.5)
    for i in range(4): beat(t, 'snare', i * .07, .12 + .05 * i)
    for at, long, name in ((.28, .20, 'b4'), (.48, .20, 'b4'), (.68, .20, 'a4'), (.88, .40, 'b4'), (1.28, .36, 'd5'), (1.66, .18, 'e5'), (1.84, .18, 'f#5'), (2.02, 1.0, 'g5')): put(t, 'horn', at, long, name, .50, main=True); put(t, 'pulse', at, long, name, .14)
    for at, long, low, chord in ((.28, .9, 'g2', 'g3 b3 d4'), (1.28, .36, 'd2', 'f#3 a3 d4'), (1.66, .36, 'c2', 'e3 g3 c4'), (2.02, 1.05, 'g2', 'd3 g3 b3 d4')): put(t, 'strings', at, long, chord, .30); put(t, 'wave', at, long * .8, low, .44)
    beat(t, 'kick', .28, .5); beat(t, 'kick', 1.28, .4); beat(t, 'kick', 2.02, .55); beat(t, 'cymbal', 2.02, .22); run(t, 'harp', 2.02, .06, 'g3 d4 g4 b4 d5 g5', .34, .9); coin(t, 2.34, .30); return t


def last():
    """Everything is found. The tune of the town once more, slowly, and at the very end the first coin again."""
    t = clock('last', 8.2, hall=(2.6, 1.3, 4800, .42), lufs=-19); coin(t, 0, .30); run(t, 'harp', .30, .08, 'g3 b3 d4 g4 b4 d5 g5 b5', .36, .9, grow=.3)
    song = ((1.0, .26, 'b4'), (1.26, .26, 'b4'), (1.52, .26, 'b4'), (1.78, .26, 'a4'), (2.04, .5, 'b4'), (2.54, .5, 'd5'), (3.06, .5, 'e5'), (3.56, .5, 'g5'), (4.06, .5, 'a5'), (4.56, .5, 'f#5'), (5.08, .74, 'b5'), (5.82, .26, 'a5'), (6.08, 1.9, 'g5'))
    for at, long, name in song: put(t, 'ocarina', at, long, name, .48, main=True); put(t, 'horn', at, long, name[:-1] + str(int(name[-1]) - 1), .30)
    for at, long, low, chord in ((1.0, 2.0, 'g2', 'd3 g3 b3'), (3.06, 1.0, 'c2', 'e3 g3 c4'), (4.06, 1.0, 'd2', 'f#3 a3 d4'), (5.08, .95, 'e2', 'e3 g3 b3'), (6.08, 2.0, 'g2', 'd3 g3 b3 d4')): put(t, 'strings', at, long, chord, .32); put(t, 'choir', at, long, chord.split()[-1], .22); put(t, 'deep', at, long * .9, low, .42)
    beat(t, 'swell', 5.2, .24); beat(t, 'cymbal', 6.08, .24); beat(t, 'skin', 6.08, .5); run(t, 'harp', 6.08, .07, 'g3 d4 g4 b4 d5 g5 b5 d6', .36, 1.3); coin(t, 6.9, .34); return t


def open_(): return Din(.75).hiss([(0, 0), (.10, .30), (.26, .10), (.42, 0)], 'pink', seed=12).band([(0, 700), (.2, 1900), (.4, 1100)], .8).add(ping(Din(.6), key('G4'), .34, .5, 0, ((1, 1), (2, .3), (3, .1))), .10).add(ping(Din(.55), key('D5'), .30, .45, 0, ((1, 1), (2, .25), (3, .1))), .20).low(4200)
def group(): return Din(.30).hiss([(0, 0), (.03, .34), (.09, .12), (.13, .26), (.24, 0)], 'pink', seed=5).band([(0, 1500), (.2, 2800)], .9).add(ping(Din(.26), key('B4'), .26, .22, 0, ((1, 1), (2, .25))), .05).low(4200)
def choose(): return Din(.16).tone('tri', [(0, 300), (.02, 210)], fall(.5, .0008, .05)).add(ping(Din(.15), key('D5'), .30, .13, 0, ((1, 1), (2, .2))), .004).low(3600)
def look(): return ping(ping(Din(.55), key('G5'), .26, .40, 0, ((1, 1), (2, .22), (3, .06))), key('D6'), .20, .42, .07, ((1, 1), (2, .18))).low(5000)


PIECES, NOISES = {'earned': earned, 'special': special, 'last': last}, {'open': (open_, .30), 'group': (group, .26), 'choose': (choose, .26), 'look': (look, .24)}


def measure(path):
    with wave.open(path) as w: ears, rate, n = w.getnchannels(), w.getframerate(), w.getnframes(); s = array('h'); s.frombytes(w.readframes(n))
    top = max(map(abs, s)) / 32768; step = rate // 20 * ears; loud = max(math.sqrt(sum(v * v for v in s[i:i + step]) / step) for i in range(0, max(1, len(s) - step), step)) / 32768
    return n / rate, 20 * math.log10(max(top, 1e-6)), 20 * math.log10(max(loud, 1e-6))


def main(also=None):
    """also: a folder for plain waves of all seven, for films."""
    os.makedirs(OUT, exist_ok=True); told = []
    with tempfile.TemporaryDirectory() as d:
        a, b = os.path.join(d, 'wav'), os.path.join(d, 'mp3'); os.makedirs(a); os.makedirs(b)
        for name, f in PIECES.items(): f().render(1.2).save(os.path.join(a, name + '.wav')); told.append((name, *measure(os.path.join(a, name + '.wav'))))
        subprocess.run(['powershell.exe', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', os.path.join(TOOLS, 'mp3.ps1'), a, b], check=True, stdout=subprocess.DEVNULL)
        if also: [open(os.path.join(also, name + '.wav'), 'wb').write(open(os.path.join(a, name + '.wav'), 'rb').read()) for name in PIECES]
        for name in PIECES: open(os.path.join(OUT, name + '.mp3'), 'wb').write(open(os.path.join(b, name + '.mp3'), 'rb').read())
        for name, (f, level) in NOISES.items(): s = f(); s.level(level, 40, 7000); p = os.path.join(OUT, name + '.wav'); s.save(p, half=True); also and open(os.path.join(also, name + '.wav'), 'wb').write(open(p, 'rb').read()); told.append((name, *measure(p)))
    lines = ['sound    seconds  peak dB  loudest 1/20 s dB'] + [f'{n:8} {s:6.2f} {t:8.1f} {l:8.1f}' for n, s, t, l in told]; print(*lines, sep='\n'); open(os.path.join(HERE, 'sounds.txt'), 'w', encoding='utf-8', newline='\n').write('\n'.join(lines) + '\n')


if __name__ == '__main__': main(*sys.argv[1:2])
