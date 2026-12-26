"""Drawing with a pen: the models of forge.py laid on in six strong tones, with a black line round every part (ink.c). Only the
close-ups that open a boss fight are drawn this way.

    f = Pen(w, h); q = f.lump(z=3, tex=sinew()) .limb(...); f.fire(light)
"""
import ctypes, hashlib, os, subprocess, tempfile
import forge
from forge import Fine, Tex, HERE

INK = '0b0812'


def _load():
    files = [os.path.join(HERE, n) for n in ('ink.c', 'forge.c')]; key = hashlib.sha1(b''.join(open(n, 'rb').read() for n in files)).hexdigest()[:12]; made = os.path.join(tempfile.gettempdir(), f'fm_ink_{key}.so')
    if not os.path.exists(made):
        part = f'{made}.{os.getpid()}'; subprocess.run([os.environ.get('CC', 'cc'), '-O3', '-ffast-math', '-shared', '-fPIC', '-o', part, files[0], '-lm'], check=True); os.replace(part, made)
    return ctypes.CDLL(made)


C = _load()

# ---- surfaces: across and wide are counted over the half of a limb that is seen, long and high in units along it; dither softens the steps ------
sinew = lambda amp=1.0, across=5.0, long=16, seed=0, dither=0.0: Tex(21, amp, 0, long, across, seed, shine=dither)
shells = lambda amp=1.0, high=7.0, bow=3.0, seed=0, dither=0.0: Tex(22, amp, 0, high, bow, seed, shine=dither)
scales = lambda amp=1.0, across=3.5, high=4.0, seed=0, dither=0.0: Tex(23, amp, 0, high, across, seed, shine=dither)
bone = lambda amp=1.0, wide=4.0, cracks=9.0, seed=0, dither=0.0: Tex(24, amp, 0, cracks, wide, seed, shine=dither)
strokes = lambda amp=1.0, angle=0, long=12, wide=2.6, seed=0, at=(0, 0), dither=0.0: Tex(25, amp, angle, long, wide, seed, at, shine=dither)


class _Ways:
    """forge.fire() with another hand: the same models, C's own way of laying them on."""
    def __init__(s, ink): s.ink = bytes.fromhex(ink) + b'\xff'
    model = staticmethod(C.model)
    shade = staticmethod(C.inked)
    def colour(s, N, top, who, tone, rim, table, tones, out): C.penned(N, top, who, tone, rim, table, tones, s.ink, out)


class Pen(Fine):
    def __init__(s, w, h, k=1, ink=INK): Fine.__init__(s, w, h, k); s.ink = ink

    def fire(s, light=None):
        was, forge.C = forge.C, _Ways(s.ink)
        try: Fine.fire(s, light)
        finally: forge.C = was
