"""The band: instruments, a way to write tunes down, and players who know what to do with a line of chords.

    t = Tune('home', 92, key='G')
    with t.part('G | C | D7 | G'):                       # so many bars, a chord or two (or more) in each
        t.sing('ocarina', 'r8 d8 g8 a8 b4. a8 | ...')    # a melody, note by note
        t.arp('harp', '0123 2321')                       # steps of the chord, so many to a bar
        t.bass('wave', '1..5 1..5')
        t.drum('shaker', 'x.x.x.x.')

Melodies: letters are notes (c+ sharp, c- flat, c= natural), a number is the length (4 a quarter, 8 an eighth, 4. half as long again), r is
silence, o5 sets the octave, > and < go up and down one, l8 sets the usual length, ~ slides into the next note, _ ties two of a kind, | must
fall on a bar line, v9 sets how loud (0 to 15) and ' plays a note short.
"""
import math, random, re
from chip import Mix, Note, RATE, WAVES, BELL, PLUCK, DRUM, SUNG, patch

VOICES = dict(
    # winds and handheld leads
    flute=patch(sine=.62, tri=.24, pulse=.34, duty=.5, breath=.05, attack=.05, decay=.4, sustain=.82, release=.16, cut=5200, depth=13, tremor=5.0, after=.28, gain=.50, hall=.42, echo=.16),
    ocarina=patch(sine=.60, tri=.16, pulse=.42, duty=.5, breath=.03, attack=.026, decay=.3, sustain=.8, release=.13, cut=4600, depth=11, tremor=5.4, after=.25, gain=.54, hall=.38, echo=.14),
    whistle=patch(sine=.52, tri=.24, pulse=.34, duty=.25, breath=.035, attack=.02, decay=.25, sustain=.78, release=.10, cut=6400, depth=15, tremor=5.8, after=.2, gain=.44, hall=.45, echo=.2),
    pulse=patch(pulse=.62, sine=.25, duty=.25, detune=5, attack=.006, decay=.35, sustain=.55, release=.10, cut=3300, open=1.0, shut=.10, depth=10, tremor=5.6, after=.22, gain=.38, hall=.3, echo=.24, wide=.35),
    square=patch(pulse=.6, sine=.25, duty=.5, detune=4, attack=.008, decay=.4, sustain=.6, release=.10, cut=2600, open=.8, shut=.12, depth=9, tremor=5.2, after=.3, gain=.40, hall=.28, echo=.18, wide=.3),
    thin=patch(pulse=.55, sine=.2, duty=.14, sway=.05, detune=6, attack=.006, decay=.3, sustain=.5, release=.10, cut=3600, open=.8, shut=.1, depth=9, after=.25, gain=.34, hall=.3, echo=.26, wide=.4),
    reed=patch(pulse=.5, saw=.12, duty=.5, attack=.018, decay=.3, sustain=.7, release=.09, cut=2000, open=.8, shut=.09, bite=.9, depth=8, tremor=4.8, after=.3, gain=.48, hall=.25, echo=.08),
    accordion=patch(pulse=.5, sine=.2, duty=.42, detune=14, attack=.035, decay=.5, sustain=.85, release=.11, cut=3200, depth=0, gain=.33, hall=.28, echo=.08, wide=.6),
    brass=patch(saw=.8, sine=.2, detune=5, attack=.04, decay=.4, sustain=.72, release=.14, cut=1300, open=1.4, shut=.22, bite=.8, depth=7, tremor=5.0, after=.35, gain=.46, hall=.42, wide=.35),
    horn=patch(saw=.5, sine=.6, detune=4, attack=.06, decay=.6, sustain=.8, release=.20, cut=950, open=1.0, shut=.35, depth=5, after=.4, gain=.54, hall=.5, wide=.3),
    # what lies underneath
    strings=patch(saw=.75, detune=11, attack=.28, decay=1.2, sustain=.85, release=.55, cut=1900, open=.35, shut=.8, bite=.65, depth=6, tremor=4.6, after=.5, gain=.24, hall=.55, wide=.85),
    bows=patch(saw=.8, detune=8, attack=.06, decay=.5, sustain=.75, release=.24, cut=2400, open=.6, shut=.25, depth=11, tremor=5.2, after=.3, gain=.32, hall=.48, wide=.5),
    choir=patch(SUNG, saw=1, detune=13, attack=.32, decay=1.4, sustain=.9, release=.6, cut=2600, depth=10, tremor=4.7, after=.5, gain=.62, hall=.65, wide=.8),
    organ=patch(sine=.6, tri=.35, pulse=.1, duty=.5, detune=3, sub=.25, attack=.03, decay=.6, sustain=.92, release=.14, cut=2200, gain=.30, hall=.6, wide=.4),
    glass=patch(sine=.75, tri=.2, detune=8, attack=.5, decay=2, sustain=.8, release=.9, cut=2400, gain=.26, hall=.7, echo=.2, wide=.7),
    # struck
    celesta=patch(BELL, ratio=(1, 4, 8.2, 0), part=(.85, .22, .05, 0), fade=(.62, .24, .08, 1), attack=.001, breath=.03, gain=.46, hall=.45, echo=.25, release=9),
    musicbox=patch(BELL, ratio=(1, 3.01, 6.2, 9.4), part=(.8, .2, .10, .04), fade=(.75, .28, .10, .05), attack=.001, breath=.05, gain=.44, hall=.5, echo=.2, release=9),
    marimba=patch(BELL, ratio=(1, 3.95, 9.2, 0), part=(.95, .20, .06, 0), fade=(.24, .07, .03, 1), attack=.002, breath=.10, gain=.62, hall=.28, echo=.1, release=9),
    vibes=patch(BELL, ratio=(1, 4.0, 10.0, 0), part=(.9, .13, .02, 0), fade=(1.1, .35, .06, 1), attack=.002, breath=.02, gain=.44, hall=.4, echo=.15, release=.5),
    chimes=patch(BELL, ratio=(1, 2.76, 5.4, 8.93), part=(.7, .4, .2, .08), fade=(1.7, 1.0, .5, .2), attack=.002, gain=.30, hall=.7, echo=.12, release=9),
    steel=patch(BELL, ratio=(1, 2.0, 3.0, 4.1), part=(.8, .35, .16, .06), fade=(.42, .30, .16, .08), attack=.004, breath=.04, gain=.44, hall=.35, echo=.18, release=9),
    piano=patch(BELL, ratio=(1, 2.002, 3.006, 4.012), part=(.75, .34, .14, .07), fade=(1.05, .55, .30, .18), attack=.002, breath=.03, gain=.46, hall=.35, echo=.06, release=.45),
    # plucked
    harp=patch(PLUCK, damp=2.4, bright=.58, cut=7600, gain=.60, hall=.42, echo=.16, release=9),
    nylon=patch(PLUCK, damp=1.5, bright=.46, cut=5400, gain=.78, hall=.25, echo=.06, release=.35),
    uke=patch(PLUCK, damp=.75, bright=.56, cut=6200, gain=.72, hall=.22, echo=.04, release=.25),
    pizz=patch(PLUCK, damp=.36, bright=.38, cut=4200, gain=.95, hall=.42, echo=.10, release=.3),
    lute=patch(PLUCK, damp=1.1, bright=.74, cut=7000, gain=.58, hall=.32, echo=.16, release=.4),
    # low
    wave=patch(tri=.95, steps=7.5, attack=.004, decay=.5, sustain=.62, release=.07, cut=1300, open=.9, shut=.07, gain=.62, hall=.06),
    round=patch(sine=.8, tri=.35, attack=.008, decay=.6, sustain=.66, release=.09, cut=1500, gain=.64, hall=.06),
    deep=patch(sine=.6, tri=.4, sub=.4, detune=4, attack=.09, decay=1, sustain=.85, release=.3, cut=460, gain=.56, hall=.2, wide=.2),
    plucked=patch(PLUCK, damp=.8, bright=.20, cut=1500, gain=1.05, hall=.10, release=.22),
    drums=patch(DRUM, gain=.62, hall=.16, echo=.0),
)
KIT = dict(kick=0, snare=1, hat=2, open=3, shaker=4, wood=5, skin=6, bongo=7, swell=8, triangle=9, bells=10, conga=11, clap=12, cymbal=13)
AT = dict(kick=0, snare=.05, hat=.3, open=.3, shaker=-.32, wood=.4, skin=0, bongo=.28, swell=0, triangle=-.4, bells=.35, conga=-.22, clap=-.05, cymbal=.1)
NAMES = list(VOICES)

STEP = dict(c=0, d=2, e=4, f=5, g=7, a=9, b=11)
SHARPS = 'fcgdaeb'
KEYS = {k: v for v, ks in {0: 'C Am', 1: 'G Em', 2: 'D Bm', 3: 'A F#m', 4: 'E C#m', 5: 'B G#m', 6: 'F# D#m', -1: 'F Dm', -2: 'Bb Gm', -3: 'Eb Cm', -4: 'Ab Fm', -5: 'Db Bbm', -6: 'Gb Ebm'}.items() for k in ks.split()}
KINDS = {'': (0, 4, 7), 'm': (0, 3, 7), '7': (0, 4, 7, 10), 'maj7': (0, 4, 7, 11), 'm7': (0, 3, 7, 10), 'sus4': (0, 5, 7), 'sus2': (0, 2, 7), '7sus4': (0, 5, 7, 10), 'add9': (0, 4, 7, 14), 'madd9': (0, 3, 7, 14), 'dim': (0, 3, 6),
         'dim7': (0, 3, 6, 9), 'm7b5': (0, 3, 6, 10), '6': (0, 4, 7, 9), 'm6': (0, 3, 7, 9), '9': (0, 4, 7, 10, 14), 'maj9': (0, 4, 7, 11, 14), 'm9': (0, 3, 7, 10, 14), 'aug': (0, 4, 8), '5': (0, 7), 'mmaj7': (0, 3, 7, 11)}


def tone_of(name): return (STEP[name[0].lower()] + name.count('#') - name[1:].count('b')) % 12


def chord(name):
    """'Am7/G' -> (root, tones above it, bass), all as steps of the octave."""
    m = re.fullmatch(r'([A-G][#b]?)([^/]*)(?:/([A-G][#b]?))?', name)
    assert m and m[2] in KINDS, f'what chord is {name}?'
    root = tone_of(m[1]); return root, KINDS[m[2]], tone_of(m[3]) if m[3] else root


class Tune:
    def __init__(s, name, tempo, beats=4, key='C', swing=0.0, hall=(1.7, 1.0, 5200, .30), echo=None, lufs=-18, roof=10500, seed=5):
        s.name, s.tempo, s.beats, s.key, s.swing, s.hall, s.lufs, s.roof = name, tempo, beats, key, swing, hall, lufs, roof
        s.echo = echo if echo is not None else (.75 * 60 / tempo, .36, 2600, .55); s.at = 0.0; s.notes = []; s.sung = []; s.dice = random.Random(seed); s.marks = {}; s.bars = 0; s.book = []

    # ---- time is counted in beats; swing moves the off-beats a little back --------------------------------------------------------------
    def when(s, beat):
        whole = math.floor(beat); part = beat - whole
        if s.swing and part: part = part * (1 + s.swing) if part <= .5 else .5 * (1 + s.swing) + (part - .5) * (1 - s.swing)
        return (whole + part) * 60 / s.tempo

    def add(s, voice, beat, length, pitch, loud=.7, pan=0.0, slid=None, loose=.004, short=1.0):
        a, b = s.when(beat), s.when(beat + length); n = Note(); n.start = max(0, a + s.dice.uniform(-loose, loose)); n.length = max(.03, (b - a) * short); n.pitch = pitch; n.loud = max(.02, min(1, loud * s.dice.uniform(.95, 1.03))); n.pan = pan
        if slid is not None: n.slid, n.glide = slid, .07
        n.voice = NAMES.index(voice); n.seed = s.dice.randrange(1, 1 << 30); s.notes.append(n)

    def part(s, chords, name=None):
        s.now = [bar.split() for bar in chords.replace('\n', ' ').split('|')]; s.here = s.at; s.at += len(s.now) * s.beats; s.bars += len(s.now)
        if name: s.marks[name] = s.here
        s.plan = []
        for i, bar in enumerate(s.now):
            for j, c in enumerate(bar): s.plan.append((s.here + (i + j / len(bar)) * s.beats, s.beats / len(bar), c))
        s.book += s.plan; return s

    def __enter__(s): return s
    def __exit__(s, *a): return False

    def chord_at(s, beat):
        got = s.plan[0]
        for p in s.plan:
            if p[0] <= beat + 1e-6: got = p
        return got

    # ---- a melody ------------------------------------------------------------------------------------------------------------------------
    def read(s, text, octave=5):
        """Yields beat, length, pitch, slid from, loud, short."""
        flats = KEYS[s.key]; signs = {x: 1 for x in SHARPS[:flats]} if flats >= 0 else {x: -1 for x in SHARPS[::-1][:-flats]}
        beat, usual, loud, prev, slide, tie = 0.0, 1.0, 10, None, False, False; out = []
        for m in re.finditer(r"([a-gr])([+\-=]?)(\d*)(\.*)('?)|(o)(\d)|(>)|(<)|(l)(\d+)(\.*)|(\|)|(~)|(_)|(v)(\d+)|(\S)", text):
            g = m.groups()
            if g[0]:
                length = 4 / int(g[2]) if g[2] else usual; add = length
                for _ in g[3]: add /= 2; length += add
                if g[0] == 'r': tie = False
                else:
                    p = 12 * (octave + 1) + STEP[g[0]] + (1 if g[1] == '+' else -1 if g[1] == '-' else 0 if g[1] == '=' else signs.get(g[0], 0))
                    if tie: assert out and abs(out[-1][2] - p) < .01, f'{s.name}: tied to another note'; out[-1][1] += length
                    else: out.append([beat, length, p, prev if slide else None, loud, bool(g[4])])
                    prev, slide, tie = p, False, False
                beat += length
            elif g[5]: octave = int(g[6])
            elif g[7]: octave += 1
            elif g[8]: octave -= 1
            elif g[9]:
                usual = 4 / int(g[10]); add = usual
                for _ in g[11]: add /= 2; usual += add
            elif g[12]:
                off = beat / s.beats; assert abs(off - round(off)) < 1e-6, f'{s.name}: bar line at beat {beat} of {text[max(0, m.start() - 40):m.start() + 1]!r}'
            elif g[13]: slide = True
            elif g[14]: tie = True
            elif g[15]: loud = int(g[16])
            else: raise ValueError(f'{s.name}: {g[17]!r} in {text!r}')
        assert abs(beat - len(s.now) * s.beats) < 1e-6, f'{s.name}: {beat / s.beats} bars sung over {len(s.now)}: {text[:60]!r}'
        return out

    def sing(s, voice, text, loud=.75, pan=0.0, octave=5, up=0, main=True, legato=.96, double=None):
        """The tune itself. `double`: another voice in unison or an octave away, (voice, steps, loudness)."""
        got = s.read(text, octave)
        for beat, length, p, slid, v, short in got:
            strong = 1.0 if abs(beat % s.beats) < 1e-6 else .95 if abs(beat % 1) < 1e-6 else .88
            s.add(voice, s.here + beat, length, p + up, loud * strong * (v / 10), pan, None if slid is None else slid + up, .003, .45 if short else legato)
            if double: s.add(double[0], s.here + beat, length, p + up + double[1], loud * double[2] * strong * (v / 10), -pan, None, .005, .45 if short else legato)
            if main: s.sung.append((s.here + beat, length, p + up))
        return s

    # ---- chords --------------------------------------------------------------------------------------------------------------------------
    def tones(s, name, near, count=4):
        """The chord's tones from about this pitch upwards, so that hands need not jump."""
        root, kind, _ = chord(name); steps = sorted({(root + k) % 12 for k in kind}); out = []; p = near - 6
        while len(out) < count:
            if p % 12 in steps: out.append(p)
            p += 1
        return out

    def _steps(s, pattern, per=None):
        cells = pattern.replace(' ', ''); return cells, s.beats / len(cells) if per is None else per

    def arp(s, voice, pattern, near=62, loud=.5, pan=0.0, hold=1, wide=0.0, until=None):
        """One bar of steps, 0 the lowest tone of the chord; '.' silence, '-' holds on. Several bars may be given, parted by '|'."""
        bars = pattern.split('|')
        for i in range(len(s.now) if until is None else until):
            cells, each = s._steps(bars[i % len(bars)])
            for j, c in enumerate(cells):
                if c in '.-': continue
                long = 1
                while j + long < len(cells) and cells[j + long] == '-': long += 1
                beat = s.here + i * s.beats + j * each; k = int(c, 36); t = s.tones(s.chord_at(beat)[2], near, k + 1)
                s.add(voice, beat, each * max(long, hold), t[k], loud * (1.0 if j == 0 else .82 if (j * each) % 1 else .92), pan + wide * ((k % 4) / 3 - .5) * 2)
        return s

    def strum(s, voice, pattern, near=60, count=3, loud=.4, pan=0.0, spread=.012, short=1.0, wide=.25):
        """x the whole chord, o softly, 'v' short; '.' silence, '-' holds on."""
        bars = pattern.split('|')
        for i in range(len(s.now)):
            cells, each = s._steps(bars[i % len(bars)])
            for j, c in enumerate(cells):
                if c in '.-': continue
                long = 1
                while j + long < len(cells) and cells[j + long] == '-': long += 1
                beat = s.here + i * s.beats + j * each; t = s.tones(s.chord_at(beat)[2], near, count)
                for k, p in enumerate(t): s.add(voice, beat + k * spread, each * long * (.35 if c == 'v' else 1), p, loud * dict(x=1, o=.62, v=.85)[c], pan + wide * (k / max(1, count - 1) - .5) * 2, short=short)
        return s

    def pad(s, voice='strings', near=60, count=3, loud=.4, pan=0.0, wide=.5, overlap=.12):
        """Lies under everything; a tone two chords share is not struck again."""
        i = 0; held = {}
        for beat, length, name in s.plan:
            t = s.tones(name, near, count)
            for p in list(held):
                if p not in t: a, v = held.pop(p); s.add(voice, a, beat - a + overlap, p, loud, v, loose=.01)
            for k, p in enumerate(t):
                if p not in held: held[p] = (beat, pan + wide * (k / max(1, count - 1) - .5) * 2)
        for p, (a, v) in held.items(): s.add(voice, a, s.at - a, p, loud, v, loose=.01)
        return s

    def bass(s, voice, pattern, near=40, loud=.7, pan=0.0, short=.92):
        """1 the root, 5 the fifth, 3 the third, 8 the octave, 6 the sixth, 7 the seventh, 2 the second, n a step below the next chord's root."""
        bars = pattern.split('|')
        for i in range(len(s.now)):
            cells, each = s._steps(bars[i % len(bars)])
            for j, c in enumerate(cells):
                if c in '.-': continue
                long = 1
                while j + long < len(cells) and cells[j + long] == '-': long += 1
                beat = s.here + i * s.beats + j * each; root, kind, low = chord(s.chord_at(beat)[2]); base = near - 5 + (low - (near - 5)) % 12
                if c == '1': p = base
                elif c == '8': p = base + 12
                elif c == 'n':
                    nxt = [x for x in s.plan if x[0] > beat + 1e-6]; r = chord(nxt[0][2])[2] if nxt else chord(s.plan[0][2])[2]; p = near - 5 + (r - (near - 5)) % 12; p += -2 if p > base else 2
                else:
                    want = {'3': kind[1] if len(kind) > 1 else 7, '5': next((k for k in kind if k in (6, 7, 8)), 7), '7': next((k for k in kind if k in (9, 10, 11)), 12), '6': 9, '2': 2}[c]; p = (root + want) % 12; p = near - 5 + (p - (near - 5)) % 12
                    if p < base: p += 12
                s.add(voice, beat, each * long, p, loud * (1 if j == 0 else .88), pan, loose=.002, short=short)
        return s

    def drum(s, name, pattern, loud=.6, pan=None):
        """x loud, o softly, i hardly there."""
        bars = pattern.split('|')
        for i in range(len(s.now)):
            cells, each = s._steps(bars[i % len(bars)])
            for j, c in enumerate(cells):
                if c != '.': s.add('drums', s.here + i * s.beats + j * each, each, KIT[name], loud * dict(x=1, o=.62, i=.34)[c], AT[name] if pan is None else pan, loose=.003)
        return s

    def hit(s, name, beat, loud=.6): s.add('drums', s.here + beat, 1, KIT[name], loud, AT[name], loose=0); return s

    # ---- all together ---------------------------------------------------------------------------------------------------------------------
    @property
    def seconds(s): return s.when(s.at)

    def render(s, tail=3.0, bright=0.0):
        m = Mix(s.seconds + tail); m.play(s.notes, list(VOICES.values())); m.rooms(s.hall, s.echo); return m.balance(bright).finish(s.lufs, 38, s.roof)

    def judge(s):
        """What an ear would mind in the tune itself: long or stressed notes that rub against the chord, wild leaps, notes too high or too low."""
        out = []; last = None; strong = {0, s.beats / 2} if s.beats != 3 else {0}
        for beat, length, p in s.sung:
            root, kind, low = chord([c for c in s.book if c[0] <= beat + 1e-6][-1][2]); have = {(root + k) % 12 for k in kind} | {low}; pc = p % 12; where = f'bar {int(beat // s.beats) + 1} beat {beat % s.beats + 1:g}'
            heavy = length >= 1 or beat % s.beats in strong and length >= .5; name = [c for c in s.book if c[0] <= beat + 1e-6][-1][2]
            if pc not in have and heavy:
                if (pc - 1) % 12 in have: out.append(f'{where}: {NOTE[pc]} rubs from above on {name}')
                elif (pc + 1) % 12 in have and not (pc - root) % 12 == 11 - 0 * 1 or (pc - root) % 12 == 6 and length >= 1: out.append(f'{where}: {NOTE[pc]} rubs from below on {name}')
            if last is not None and abs(p - last) > 12: out.append(f'{where}: leaps {p - last}')
            if not 48 <= p <= 91: out.append(f'{where}: {p} out of reach')
            last = p
        return out

    def roll(s, path, wide=1300, high=360):
        """The whole tune as a picture: the melody bright, all else dim."""
        from PIL import Image, ImageDraw
        im = Image.new('RGB', (wide, high), (14, 14, 26)); d = ImageDraw.Draw(im); x = lambda b: b / s.at * wide; y = lambda p: high - (p - 28) * high / 70
        for b in range(0, int(s.at) + 1, s.beats): d.line((x(b), 0, x(b), high), fill=(70, 70, 100) if b // s.beats % 8 == 0 else (32, 32, 52))
        for n in s.notes:
            if NAMES[n.voice] == 'drums': continue
            c = (70 + 40 * (n.voice % 4), 80 + 30 * (n.voice % 3), 150); t = n.start * s.tempo / 60; d.line((x(t), y(n.pitch), x(t + n.length * s.tempo / 60), y(n.pitch)), fill=c, width=3)
        for b, l, p in s.sung: d.line((x(b), y(p), x(b + l) - 1, y(p)), fill=(255, 220, 90), width=4)
        for b, l, c in s.book: d.text((x(b) + 2, high - 12), c, fill=(150, 200, 150))
        for n, b in s.marks.items(): d.text((x(b) + 2, 2), n, fill=(255, 255, 255))
        im.save(path)


NOTE = 'C C# D Eb E F F# G Ab A Bb B'.split()


def shift(chords, n):
    """The same chords so many steps higher."""
    return re.sub(r'[A-G][#b]?(?=[^|]*)', lambda m: NOTE[(tone_of(m[0]) + n) % 12] if m[0] else '', chords)
