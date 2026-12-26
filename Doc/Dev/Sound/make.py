"""Makes every sound of the game anew: python make.py [names...]

Tunes, airs (what goes on in the background: wind, waves, rain) and pieces become .mp3, noises .wav, all below Assets/Resources/Sound. The
table Assets/Resources/Data/Sounds.csv says how loud each one is and how long; its lengths are written here, its loudness is kept as it
stands there, so that it can be tuned in the table without touching anything else.
"""
import csv, os, shutil, subprocess, sys, tempfile, wave
from array import array

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.environ.get('SOUND_ROOT') or os.path.abspath(os.path.join(HERE, '..', '..', '..'))
SOUND, TABLE = os.path.join(ROOT, 'Assets', 'Resources', 'Sound'), os.path.join(ROOT, 'Assets', 'Resources', 'Data', 'Sounds.csv')
FOLDER = dict(tune='Tunes', air='Airs', piece='Pieces', noise='Noises')
RING, OVER = 3.0, 2.0                       # a tune rings on after its last bar; an air fades out over its own beginning, which fades in


def names():
    from tunes import TUNES; from jingles import JINGLES; from noises import NOISES, LOOPS
    return [('tune', n) for n in TUNES] + [('air', n) for n in LOOPS] + [('piece', n) for n in JINGLES] + [('noise', n) for n in NOISES]


def make(kind, name, out):
    """One sound as a wave file; gives back how long its body is."""
    from chip import RATE, Mix
    path = os.path.join(out, kind, name + '.wav')
    if kind == 'tune':
        from tunes import TUNES
        t = TUNES[name](); t.render(RING).save(path); return t.seconds
    if kind == 'piece':
        from jingles import JINGLES
        t = JINGLES[name](); t.render(2.5).save(path); return t.seconds
    from noises import NOISES, LOOPS
    if kind == 'noise':
        d = NOISES[name](); d.level(.8, 40, 8500); d.save(path, half=True)
        with wave.open(path) as w: return w.getnframes() / w.getframerate()
    a, b = LOOPS[name](0), LOOPS[name](1); m = Mix(a.seconds); m.l[:] = a.o[:m.n]; m.r[:] = b.o[:m.n]; m.finish(-24, 40, 8000); m.save(path)
    with wave.open(path) as w: s = array('h'); s.frombytes(w.readframes(w.getnframes()))
    k = int(OVER * RATE); tail = s[:2 * k]                                                 # what is heard twice adds up to itself again
    for i in range(k):
        for ear in (2 * i, 2 * i + 1): tail[ear] = int(tail[ear] * (1 - i / k)); s[ear] = int(s[ear] * i / k)
    with wave.open(path, 'wb') as w: w.setnchannels(2); w.setsampwidth(2); w.setframerate(RATE); w.writeframes((s + tail).tobytes())
    return m.n / RATE


def encode(out):
    for kind in ('tune', 'air', 'piece'):
        here, there = os.path.join(out, kind), os.path.join(out, kind + '-mp3'); os.makedirs(there, exist_ok=True)
        if not os.listdir(here): continue
        if os.name == 'nt': yield subprocess.Popen(['powershell.exe', '-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', os.path.join(HERE, 'mp3.ps1'), here, there], stdout=subprocess.DEVNULL), there, kind
        else:
            for f in os.listdir(here): subprocess.run(['ffmpeg', '-y', '-loglevel', 'error', '-i', os.path.join(here, f), '-b:a', '128k', os.path.join(there, f[:-4] + '.mp3')], check=True)
            yield None, there, kind


def main(only):
    todo = [x for x in names() if not only or x[1] in only]; hands = min(5, os.cpu_count() or 2, len(todo))
    with tempfile.TemporaryDirectory() as out:
        for kind in FOLDER: os.makedirs(os.path.join(out, kind)); os.makedirs(os.path.join(SOUND, FOLDER[kind]), exist_ok=True)
        busy = [subprocess.Popen([sys.executable, os.path.abspath(__file__), '--hand', out, str(i), str(hands)] + only, stdout=subprocess.PIPE, text=True) for i in range(hands)]; long = {}
        for p in busy:
            said, _ = p.communicate(); assert p.returncode == 0, 'one of the hands dropped something'
            for line in said.splitlines(): kind, name, s = line.split(); long[name] = float(s)
        for p, there, kind in list(encode(out)):
            if p and p.wait(): raise SystemExit('no mp3 came out')
            for f in os.listdir(there): shutil.copyfile(os.path.join(there, f), os.path.join(SOUND, FOLDER[kind], f))
        for f in os.listdir(os.path.join(out, 'noise')): shutil.copyfile(os.path.join(out, 'noise', f), os.path.join(SOUND, FOLDER['noise'], f))
    table(long)


def table(long):
    from noises import LEVEL; from words import WORDS, LOUD
    old = {}
    if os.path.exists(TABLE):
        with open(TABLE, encoding='utf-8', newline='') as f: old = {r['Id']: r for r in csv.DictReader(f)}
    with open(TABLE, 'w', encoding='utf-8', newline='') as f:
        w = csv.writer(f, lineterminator='\r\n'); w.writerow(['Id', 'Kind', 'Loud', 'Seconds', 'What'])
        for kind, name in names():
            r = old.get(name)
            if not r and name not in long: continue
            loud = r['Loud'] if r else f'{LOUD.get(name, LEVEL.get(name, .8)):.2f}'; s = f'{long[name]:.4f}' if name in long else r['Seconds']; w.writerow([name, kind, loud, s, WORDS.get(name, '')])


if __name__ == '__main__':
    a = sys.argv[1:]
    if a and a[0] == '--hand':
        out, i, hands, only = a[1], int(a[2]), int(a[3]), a[4:]; todo = [x for x in names() if not only or x[1] in only]
        for k, n in todo[i::hands]: print(k, n, f'{make(k, n, out):.6f}', flush=True)
    else: main(a)
