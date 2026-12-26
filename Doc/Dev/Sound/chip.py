"""Hands notes and shapes to chip.c and takes sound back. Needs a C compiler once: clang or gcc, or Visual Studio on Windows.

    b = Mix(seconds); b.play(notes, patches); b.finish(...); b.save('file.wav')
"""
import ctypes, glob, hashlib, math, os, struct, subprocess, sys, tempfile, wave
from array import array

HERE = os.path.dirname(os.path.abspath(__file__))
RATE = 44100


def _load():
    src = os.path.join(HERE, 'chip.c'); key = hashlib.sha1(open(src, 'rb').read()).hexdigest()[:12]; win = os.name == 'nt'; made = os.path.join(tempfile.gettempdir(), f'fm_chip_{key}.' + ('dll' if win else 'so'))
    if not os.path.exists(made):
        part = f'{made}.{os.getpid()}'; studio = sorted(glob.glob(r'C:\Program Files*\Microsoft Visual Studio\*\*\VC\Auxiliary\Build\vcvars64.bat')) if win else []
        if studio and 'CC' not in os.environ:
            with tempfile.TemporaryDirectory() as d:
                bat = os.path.join(d, 'b.bat'); open(bat, 'w').write(f'@call "{studio[-1]}" >nul 2>nul\n@cd /d "{d}"\n@cl /nologo /O2 /fp:fast /LD /wd4244 /wd4305 "{src}" /Fe:"{part}"\n')
                r = subprocess.run(['cmd', '/c', bat], capture_output=True, text=True)
                if not os.path.exists(part): raise SystemExit(r.stdout + r.stderr)
        else: subprocess.run([os.environ.get('CC', 'cc'), '-O3', '-ffast-math', '-shared', '-fPIC', '-o', part, src, '-lm'], check=True)
        try: os.replace(part, made)
        except PermissionError: pass                        # somebody else was quicker
    return ctypes.CDLL(made)


C = _load()
D, I, F = ctypes.c_double, ctypes.c_int, ctypes.POINTER(ctypes.c_float)
PD = ctypes.POINTER(D)


class Note(ctypes.Structure):
    _fields_ = [(n, D) for n in 'start length pitch slid glide loud pan'.split()] + [('voice', ctypes.c_int32), ('seed', ctypes.c_int32)]


_ONE = 'kind sine tri pulse saw duty sway detune sub breath attack decay sustain release cut open shut bite tremor depth after'.split()


class Patch(ctypes.Structure):
    _fields_ = [(n, D) for n in _ONE] + [('ratio', D * 4), ('part', D * 4), ('fade', D * 4)] + [(n, D) for n in 'damp bright steps gain hall echo wide'.split()]


WAVES, BELL, PLUCK, DRUM, SUNG = range(5)


def patch(kind=WAVES, **k):
    p = Patch(); p.kind = kind; p.duty = .5; p.attack = .005; p.decay = .3; p.sustain = .7; p.release = .12; p.cut = 5000; p.shut = .2; p.bite = .75; p.tremor = 5.2; p.after = .22; p.gain = .5; p.hall = .25; p.damp = 1.5; p.bright = .5
    for n, v in k.items():
        if n in ('ratio', 'part', 'fade'):
            for i, x in enumerate(v): getattr(p, n)[i] = x
        else:
            assert any(n == f[0] for f in Patch._fields_), n
            setattr(p, n, v)
    return p


C.play.argtypes = [ctypes.POINTER(Note), I, ctypes.POINTER(Patch), F, F, F, F, F, F, I]
C.hall.argtypes = [F, F, F, F, I, D, D, D, D]
C.echo.argtypes = [F, F, F, F, I, D, D, D, D]
C.tone.argtypes = [F, I, I, PD, I, PD, I, D, D, D, D]
C.hiss.argtypes = [F, I, I, PD, I, PD, I, I]
C.sieve.argtypes = [F, I, I, PD, I, D]
C.swell.argtypes = [F, I, PD, I]
C.press.argtypes = [F, I, D]
C.ring.argtypes = [F, I, PD, I, D]
C.crush.argtypes = [F, I, D, D]
C.strum.argtypes = [F, I, D, D, D, D, I]
C.finish.argtypes = [F, F, I, D, D, D, D]
C.shelf.argtypes = [F, I, D, D, I]
C.octaves.argtypes = [F, I, PD]
C.peak.argtypes = [F, I]; C.peak.restype = D
C.loudness.argtypes = [F, F, I]; C.loudness.restype = D
C.look.argtypes = [F, I, I, I, I, D, D, F]
C.bright.argtypes = [F, I]; C.bright.restype = D
C.halve.argtypes = [F, I, F]


def buf(n): return (ctypes.c_float * n)()


def line(points):
    """A number, or pairs of time and value."""
    if isinstance(points, (int, float)): points = [(0, points)]
    flat = [float(x) for p in points for x in p]
    return (D * len(flat))(*flat), len(flat) // 2


class Mix:
    """Two ears full of sound, and what goes to the hall and to the echo."""
    def __init__(s, seconds):
        s.n = int(seconds * RATE); s.l, s.r, s.hl, s.hr, s.el, s.er = (buf(s.n) for _ in range(6))

    def play(s, notes, patches):
        a = (Note * len(notes))(*notes); p = (Patch * len(patches))(*patches); C.play(a, len(notes), p, s.l, s.r, s.hl, s.hr, s.el, s.er, s.n)

    def rooms(s, hall=None, echo=None):
        """hall: seconds, size, dull (Hz), wet. echo: seconds, back, dull, wet. The echo is heard in the hall as well."""
        if echo: C.echo(s.el, s.er, s.l, s.r, s.n, *echo); C.echo(s.el, s.er, s.hl, s.hr, s.n, echo[0], echo[1], echo[2], echo[3] * .3)
        if hall: C.hall(s.hl, s.hr, s.l, s.r, s.n, *hall)

    def loud(s): return C.loudness(s.l, s.r, s.n)
    def peak(s): return max(C.peak(s.l, s.n), C.peak(s.r, s.n))
    def bright(s): return C.bright(s.l, s.n)

    def balance(s, bright=0.0):
        """Opens the door a little for a mix that is too dark and takes away what booms: softer than most music, but not under a blanket."""
        for _ in range(2):
            o = [(a + b) / 2 for a, b in zip(octaves(s.l, s.n), octaves(s.r, s.n))]; middle = max(o[3:6]); air = max(o[6] + 9, o[7] + 15); up = max(-3.0, min(9.0, middle - air + bright)); down = max(-7.0, min(2.0, middle - 2.0 - max(o[1], o[2])))
            for ear in (s.l, s.r): C.shelf(ear, s.n, 1500, up, 1); C.shelf(ear, s.n, 130, down, 0)
        return s

    def finish(s, lufs=-18, low=36, high=11000, most=.89):
        """Cuts the rumble and the hiss, brings it to this loudness and bends what is still too high."""
        C.finish(s.l, s.r, s.n, low, high, 1.0, 1e9)
        for _ in range(3):
            now = s.loud(); C.finish(s.l, s.r, s.n, 5, 20000, 10 ** ((lufs - now) / 20), most)
        return s

    def save(s, path, mono=False):
        l, r = array('h', bytes(2 * s.n)), None
        out = array('h', bytes(2 * s.n * (1 if mono else 2)))
        if mono:
            for i in range(s.n): out[i] = int(max(-1, min(1, (s.l[i] + s.r[i]) * .5)) * 32767)
        else:
            out[0::2] = array('h', [int(max(-1, min(1, x)) * 32767) for x in s.l]); out[1::2] = array('h', [int(max(-1, min(1, x)) * 32767) for x in s.r])
        with wave.open(path, 'wb') as w: w.setnchannels(1 if mono else 2); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(out.tobytes())


# ---- one noise, laid on in layers --------------------------------------------------------------------------------------------------
class Din:
    """One ear of sound that is built up, filtered and bent: d = Din(.4); d.tone('pulse', [(0, 880), (.1, 440)], [(0, 0), (.005, .5), (.4, 0)])"""
    KINDS = dict(sine=0, tri=1, pulse=2, saw=3, chip=4)

    def __init__(s, seconds): s.seconds = seconds; s.n = max(1, int(seconds * RATE)); s.o = buf(s.n)

    def new(s): return Din(s.seconds)

    def tone(s, wave, f, a, duty=.5, wobble=0, often=6, phase=0.0): p, n = line(f); q, m = line(a); C.tone(s.o, s.n, s.KINDS[wave], p, n, q, m, duty, wobble, often, phase); return s

    def hiss(s, a, colour='white', clock=None, seed=1): q, m = line(a); c, k = line(clock) if clock else (None, 0); C.hiss(s.o, s.n, dict(white=0, pink=1, brown=2, chip=3)[colour], q, m, c, k, seed); return s

    def sieve(s, kind, f, q=.7): p, n = line(f); C.sieve(s.o, s.n, dict(low=0, band=1, high=2, notch=3)[kind], p, n, q); return s
    def low(s, f, q=.7): return s.sieve('low', f, q)
    def high(s, f, q=.7): return s.sieve('high', f, q)
    def band(s, f, q=1.0): return s.sieve('band', f, q)
    def swell(s, a): p, n = line(a); C.swell(s.o, s.n, p, n); return s
    def press(s, drive): C.press(s.o, s.n, drive); return s
    def ring(s, f, deep=1.0): p, n = line(f); C.ring(s.o, s.n, p, n, deep); return s
    def crush(s, rate, steps=16): C.crush(s.o, s.n, rate, steps); return s
    def strum(s, f, seconds, bright=.5, loud=1.0, seed=1): C.strum(s.o, s.n, f, seconds, bright, loud, seed); return s

    def add(s, other, at=0.0, loud=1.0):
        a = int(at * RATE); o, t = s.o, other.o
        for i in range(max(0, -a), min(other.n, s.n - a)): o[a + i] += t[i] * loud
        return s

    def gain(s, g):
        for i in range(s.n): s.o[i] *= g
        return s

    def stereo(s, wide=0.0, hall=None):
        """Into two ears; hall as in Mix.rooms, and the tail needs room at the end."""
        m = Mix(s.seconds); ctypes.memmove(m.l, s.o, 4 * s.n); ctypes.memmove(m.r, s.o, 4 * s.n)
        if hall: ctypes.memmove(m.hl, s.o, 4 * s.n); ctypes.memmove(m.hr, s.o, 4 * s.n); m.rooms(hall)
        return m

    def peak(s): return C.peak(s.o, s.n)

    def level(s, most=.7, floor=30, roof=12000):
        """Takes the rumble and the hiss off and makes its highest point this high."""
        other = buf(s.n); C.finish(s.o, other, s.n, floor, roof, 1.0, 1e9); top = s.peak(); return s.gain(most / top) if top > 0 else s

    def save(s, path, half=False):
        """half: 22050 samples a second instead of 44100, and no silence at the end."""
        o = s.o
        if half:
            small = buf(s.n // 2); C.halve(s.o, s.n, small); last = max((i for i in range(len(small)) if abs(small[i]) > .0012), default=0); o = small[:min(len(small), last + 200)]
            for i in range(min(150, len(o))): o[-1 - i] *= i / 150
        out = array('h', [int(max(-1, min(1, x)) * 32767) for x in o])
        with wave.open(path, 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE // 2 if half else RATE); w.writeframes(out.tobytes())


def look(sound, n, path, wide=1200, high=300, size=4096, lowest=40, highest=16000, seconds=None, marks=()):
    """A picture of what is in it: time to the right, pitch upwards, bright is loud."""
    from PIL import Image, ImageDraw
    out = buf(wide * high); C.look(sound, n, size, wide, high, lowest, highest, out); im = Image.new('RGB', (wide, high)); px = im.load()
    for x in range(wide):
        for y in range(high):
            v = max(0.0, min(1.0, (out[x * high + y] + 84) / 78)); px[x, high - 1 - y] = (int(255 * min(1, v * 1.9)), int(255 * max(0, min(1, v * 1.9 - .55))), int(255 * max(0, min(1, (.35 - abs(v - .3)) * 2 + max(0, v * 3 - 2.2)))))
    d = ImageDraw.Draw(im)
    for f in (110, 220, 440, 880, 1760, 3520, 7040): y = high - 1 - int(high * math.log(f / lowest) / math.log(highest / lowest)); d.line((0, y, 5, y), fill=(255, 255, 255)); d.text((8, y - 5), str(f), fill=(180, 180, 200))
    for m in marks: d.line((m * wide, 0, m * wide, 8), fill=(120, 255, 120))
    im.save(path)



def octaves(sound, n): out = (D * 10)(); C.octaves(sound, n, out); return list(out)


def load(path):
    """A wave file back as two ears."""
    with wave.open(path, 'rb') as w: k, n, a = w.getnchannels(), w.getnframes(), array('h'); a.frombytes(w.readframes(n))
    m = Mix(n / RATE); m.l[:] = [x / 32768 for x in a[0::k]][:m.n]; m.r[:] = [x / 32768 for x in a[k - 1::k]][:m.n]; return m
