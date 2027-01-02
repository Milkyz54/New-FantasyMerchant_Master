"""The noise of tearing down: two blows of the hammer, a crack, and the walls come down in a soft cloud of dust. No coins in it: the game rings them by itself when
the refund arrives (Assets/Scripts/Sound/SoundWatch.cs, Gold). Made with the game's own synthesizer (Doc/Dev/Sound), which is used and not changed.
    python sound.py       writes demolish.wav
"""
import os, random, sys, wave
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(HERE, '..', '..', '..', 'Sound')); sys.dont_write_bytecode = True
from noises import Din, fall, flat, thump


def demolish():
    r = random.Random(24); d = Din(1.75)
    for at, loud in ((0, .75), (.24, 1.0)): d.add(Din(.2).tone('tri', [(0, 400), (.02, 220)], fall(.7 * loud, .0008, .06)).tone('sine', [(0, 150), (.05, 74)], fall(.7 * loud, .001, .12)).hiss(fall(.45 * loud, .0006, .02), seed=7).low(2800), at)
    d.add(Din(.16).tone('saw', [(0, 210), (.1, 120)], fall(.25, .002, .1)).hiss(fall(.35, .001, .05), 'chip', 2600, 5).low(1900), .34); t = .42
    for i in range(11): d.add(thump(.14, r.uniform(150, 360), 84, .46 * .90 ** i, i + 3, 1500), t); t += r.uniform(.035, .11)
    return d.add(Din(1.3).hiss([(0, 0), (.05, .42), (.4, .24), (1.25, 0)], 'brown', seed=9).low([(0, 1500), (1.1, 300)]), .40)


if __name__ == '__main__':
    s = demolish(); s.level(.8, 40, 8500); p = os.path.join(HERE, 'demolish.wav'); s.save(p, half=True)
    with wave.open(p) as w: print(round(w.getnframes() / w.getframerate(), 4), 's', w.getframerate(), 'Hz', w.getnchannels(), 'ear(s)')
