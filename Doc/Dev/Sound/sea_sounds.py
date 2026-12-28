"""The sounds of The Long Blue, made with the game's own synthesizer: waves against the hull, a gale in the rigging, and gulls.

    python3 sea_sounds.py          writes Airs/sea_waves.wav, Airs/sea_gale.wav and Noises/sea_gulls.wav
"""
import random, wave
from pathlib import Path
import noises as N
from noises import Din, Mix, breathing, fall, flat

OUT = Path(__file__).resolve().parents[3] / 'Assets/Resources/Sound'
RING = 2.0                                                      # what every air has left to ring out with


def gulls():
    """Three gulls who are plainly discussing somebody."""
    d = Din(6.5); d.add(N.gull(), .1); d.add(N.gull_far(), 1.9, .6); d.add(N.gull(), 2.8, .7)
    for i in range(6): t = 4.6 + i * .20; d.add(Din(.2).tone('tri', [(0, 1500), (.05, 2100 - i * 60), (.16, 1200)], fall(.5, .008, .14, deep=3)).tone('pulse', [(0, 1500), (.05, 2100 - i * 60), (.16, 1200)], fall(.14, .008, .13), duty=.3).low(4200), t)
    return d


def waves(side):
    d = N.waves(side); r = random.Random(9)                     # hull timbers over the swell
    for _ in range(7): t = r.uniform(1, 27); f = r.uniform(95, 150); d.add(Din(.9).tone('saw', [(0, f), (.4, f * 1.35), (.85, f * .9)], flat(.10, .15, .35, .35), wobble=20, often=23).band(620, 2.5), t, .5)
    return d


def gale(side):
    d = N.storm(side); a = breathing(26, .0, .32, 2.4, 70); g = breathing(26, 520, 980, 2.4, 70)      # a whistle in the rigging
    return d.add(Din(26).tone('sine', g, [(t, v * .30) for t, v in a], wobble=18, often=5).tone('sine', [(t, f * 1.5) for t, f in g], [(t, v * .10) for t, v in a]))


def air(make, name):
    """Both sides; the loop is whole, so what rings out after it is only its last breath and then nothing."""
    a, z = make(0), make(1); m = Mix(a.seconds); m.l[:] = a.o[:m.n]; m.r[:] = z.o[:m.n]; m.finish(-20, 40, 9000); path = OUT / 'Airs' / f'{name}.wav'; m.save(str(path)); ring(path)


def ring(path):
    with wave.open(str(path)) as f: how, data = f.getparams(), f.readframes(f.getnframes())
    size = how.sampwidth * how.nchannels; short = int(.03 * how.framerate); tail = bytearray()
    for i in range(short):
        for c in range(how.nchannels): q = (i * how.nchannels + c) * 2; tail += round(int.from_bytes(data[q:q + 2], 'little', signed=True) * (1 - i / short)).to_bytes(2, 'little', signed=True)
    tail += bytes(size * (int(RING * how.framerate) - short))
    with wave.open(str(path), 'wb') as f: f.setparams(how); f.writeframes(data + bytes(tail))
    print(path.name, len(data) / size / how.framerate, 'seconds and', RING, 'to ring out')


if __name__ == '__main__':
    d = gulls(); d.level(.8, 40, 9000); d.save(str(OUT / 'Noises' / 'sea_gulls.wav')); print('sea_gulls', d.seconds)
    air(waves, 'sea_waves'); air(gale, 'sea_gale')
