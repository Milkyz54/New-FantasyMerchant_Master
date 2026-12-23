"""What a hammer or a raid boss leaves of a building. Made from the finished picture itself, so every house breaks in its own colours:
_dmg1 cracks and broken panes, _dmg2 holes through roof and wall, _ruin a fallen corner, bare rafters, soot and rubble. Also the smoke,
the small fires and the flying bits that go with them."""
import math, random
from PIL import Image
import finish, kit
from clay import noise
from tudor import GLOW, tone

hx = lambda s: tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
VOID = [hx(q) for q in ('0e0a14', '181020', '241824', '32222a')]
BEAM = [hx(q) for q in ('2e1814', '56301e', '82502e', 'b07a44')]
STONE = [hx(q) for q in ('2e2c3a', '4c4a58', '726f7a', '9c98a0', 'c4beba')]
LIT = {finish.grade(tone(GLOW, k / 20)[:3]) for k in range(-40, 160)}
GLASS = [hx(q) for q in ('0e1422', '182236', '26344c')]


def is_building(name): return name.startswith('b_')


class Wreck:
    def __init__(s, im, seed):
        s.im = im.copy(); s.px = s.im.load(); s.w, s.h = im.size; s.r = random.Random(seed); s.seed = seed % 97; s.old = im.load()
        solid = [(x, y) for y in range(s.h) for x in range(s.w) if s.old[x, y][3] > 200]; s.x0, s.x1 = min(p[0] for p in solid), max(p[0] for p in solid); s.y0, s.y1 = min(p[1] for p in solid), max(p[1] for p in solid)
        s.bw, s.bh = s.x1 - s.x0 + 1, s.y1 - s.y0 + 1; s.mid = (s.x0 + s.x1) / 2; s.soot = []; s.right = s.r.random() < .6

    def solid(s, x, y): return 0 <= x < s.w and 0 <= y < s.h and s.px[x, y][3] > 200
    def dot(s, x, y, col):
        x, y = round(x), round(y)
        if 0 <= x < s.w and 0 <= y < s.h: s.px[x, y] = (*col, 255)
    def mul(s, x, y, k, add=0):
        if s.solid(x, y): p = s.px[x, y]; s.px[x, y] = (*(max(0, min(255, round(v * k + add))) for v in p[:3]), p[3])

    def panes(s, share):
        """Lit windows go dark; a few splinters stay in the frame."""
        lit = lambda x, y: s.solid(x, y) and s.px[x, y][:3] in LIT; done = set()
        for y in range(s.h):
            for x in range(s.w):
                if (x, y) in done or not lit(x, y): continue
                heap, stack = [], [(x, y)]; done.add((x, y))
                while stack:
                    a, e = stack.pop(); heap.append((a, e))
                    for i, j in ((1, 0), (-1, 0), (0, 1), (0, -1), (2, 0), (-2, 0), (0, 2), (0, -2)):
                        q = (a + i, e + j)
                        if q not in done and lit(*q): done.add(q); stack.append(q)
                if s.r.random() > share: continue
                foot = max(q[1] for q in heap); top = min(q[1] for q in heap)
                for a, e in heap: s.px[a, e] = (*GLASS[min(2, max(0, int((e - top) / max(1, foot - top) * 2.4)))], 255)
                for _ in range(len(heap) // 14 + (len(heap) > 8)): a, e = s.r.choice(heap); s.dot(a, e, hx('9cc4d8')); s.dot(a + 1, e + 1, hx('5a7e9a'))

    def crack(s, x, y, n, way):
        """A crooked dark line with a lit edge, forking now and then."""
        for i in range(n):
            if s.solid(round(x), round(y)): s.mul(round(x), round(y), .30); s.mul(round(x) + 1, round(y), 1.18, 6)
            if i % 3 == 0 and s.solid(round(x), round(y) + 1): s.mul(round(x), round(y) + 1, .42)
            way += s.r.uniform(-.75, .75); way = max(.2, min(math.pi - .2, way)); x += math.cos(way) * 1.1; y += math.sin(way)
            if n > 9 and s.r.random() < .11: s.crack(x, y, n // 3, way + s.r.choice((-1, 1)) * .9)

    def hole(s, cx, cy, rx, ry, beams=2):
        """Broken through: darkness, a few beams, splintered edges."""
        n = 15; rag = [s.r.uniform(.70, 1.12) for _ in range(n)]
        def inside(x, y, grow=0):
            u, v = (x - cx) / (rx + grow), (y - cy) / (ry + grow); t = (math.atan2(v, u) / math.tau % 1) * n; i = int(t) % n; return math.hypot(u, v) < rag[i] + (rag[(i + 1) % n] - rag[i]) * (t - int(t))
        ys, xs = range(int(cy - ry * 1.3) - 3, int(cy + ry * 1.3) + 4), range(int(cx - rx * 1.3) - 3, int(cx + rx * 1.3) + 4); gone = {(x, y) for y in ys for x in xs if inside(x, y) and s.solid(x, y)}
        rim = {(x, y) for y in ys for x in xs if (x, y) not in gone and inside(x, y, 1.8) and s.solid(x, y)}
        for x, y in gone: t = (y - cy) / ry * .5 + .5; s.px[x, y] = (*VOID[max(0, min(3, int(t * 2.6 + noise(x * .4, y * .4, s.seed) * 1.6)))], 255)
        for x, y in rim: s.mul(x, y, .50 if y < cy - ry * .2 or x < cx - rx * .5 else 1.30, 0 if y < cy else 8)
        for i in range(beams):
            a = s.r.uniform(-.5, .5) + (0 if i % 2 else 1.35); x, y = cx + s.r.uniform(-.5, .5) * rx, cy + s.r.uniform(-.4, .4) * ry; part = s.r.uniform(-.2, .9)
            for k in range(-int(rx + ry), int(rx + ry)):
                if k > part * (rx + ry) * .5: continue
                X, Y = round(x + math.cos(a) * k), round(y + math.sin(a) * k)
                for d in range(3):
                    q = (X, Y + d) if abs(math.cos(a)) > .6 else (X + d, Y)
                    if q in gone: s.px[q] = (*BEAM[(3, 2, 1)[d]], 255)
        s.soot.append((cx, cy - ry * .6, max(rx, ry) * 2.0)); [s.crack(cx + math.cos(t) * rx, cy + math.sin(t) * ry, s.r.randint(7, 15), s.r.uniform(.4, 2.7)) for t in (s.r.uniform(0, 6.3) for _ in range(3))]

    def fall(s, share):
        """The corner of the roof has come down: a ragged edge, rafters in the open, darkness behind them."""
        d = 1 if s.right else -1; ex = s.x1 if s.right else s.x0; reach = s.bw * share; deep = s.bh * share * .92; jag = [s.r.uniform(-3.2, 3.2) for _ in range(60)]
        def cut(x):
            t = ((x - ex) * -d) / reach                                    # 0 at the outer edge, 1 where the roof still stands
            return None if t > 1 else s.y0 + deep * (1 - max(0, t) ** 1.7) + jag[int(x // 3) % 60]
        edge = {}
        for x in range(s.w):
            y0 = cut(x)
            if y0 is None: continue
            had = [y for y in range(0, int(y0)) if s.solid(x, y)]
            for y in range(0, max(0, int(y0))): s.px[x, y] = (0, 0, 0, 0)
            if had: edge[x] = (int(y0), had[0])
        for x, (y, top) in edge.items():
            tall = 4 + round(noise(x * .23, 3.3, s.seed) * 7)
            for k in range(tall):
                if s.solid(x, y + k): s.px[x, y + k] = (*VOID[min(3, k // 3)], 255)
            if s.solid(x, y + tall): s.mul(x, y + tall, 1.35, 10)
            if s.solid(x, y + tall + 1): s.mul(x, y + tall + 1, .55)
        xs = sorted(edge)
        for x in xs[3::9]:                                                  # what is left of the rafters
            y, top = edge[x]; long = min(y - top, s.r.randint(7, 20)) + 5; lean = d * s.r.uniform(-.45, -.15)
            for k in range(-5, long): X = x + lean * k; [s.dot(X + i, y + 3 - k, BEAM[(3, 2, 1)[i]] if k < long - 2 else BEAM[2 - i // 2]) for i in range(3 if k < long - 1 else 1)]
        if len(xs) > 14:                                                    # and one long beam across them
            a, e = xs[2], xs[-4]; ya, ye = edge[a][0] - 5, edge[e][0] - 7
            for x in range(a, e): t = (x - a) / (e - a); y = ya + (ye - ya) * t; [s.dot(x, y + i, BEAM[(3, 2, 0)[i]]) for i in range(3)] if .06 < t < .8 else None
        s.soot.append((ex - d * reach * .4, s.y0 + deep * .7, s.bw * .42))

    def smudge(s, dull):
        """Soot over the holes, dust on the rest."""
        for y in range(s.h):
            for x in range(s.w):
                if not s.solid(x, y): continue
                k = 0
                for cx, cy, r in s.soot: q = math.hypot(x - cx, (y - cy) * (.62 if y < cy else 1.2)) / r; k = max(k, (1 - q) if q < 1 else 0)
                k *= .45 + .9 * noise(x * .16, y * .13, s.seed); m = min(.62, k * .80); r, g, b_, a = s.px[x, y]; f = 1 - m
                if dull: v = .3 * r + .59 * g + .11 * b_; r, g, b_ = (q + (v * t - q) * dull for q, t in ((r, 1.0), (g, .95), (b_, .92)))
                s.px[x, y] = (round(r * f + 6 * m), round(g * f + 4 * m), round(b_ * f + 12 * m), a)

    def rubble(s, much):
        """What came down lies at the foot of the wall, in the colours of the roof and the wall."""
        q = s.r; roof = [s.old[x, y][:3] for x, y in ((q.randint(s.x0, s.x1), q.randint(s.y0, s.y0 + int(s.bh * .38))) for _ in range(120)) if s.old[x, y][3] > 200 and sum(s.old[x, y][:3]) > 130] or [STONE[2]]
        wall = [s.old[x, y][:3] for x, y in ((q.randint(s.x0, s.x1), q.randint(s.y1 - int(s.bh * .42), s.y1)) for _ in range(80)) if s.old[x, y][3] > 200 and sum(s.old[x, y][:3]) > 200] or [STONE[3]]; d = 1 if s.right else -1
        heaps = [(s.mid + d * s.bw * .30, s.bw * (.16 + .12 * much), 3 + 13 * much), (s.mid - d * s.bw * .24, s.bw * (.09 + .09 * much), 1 + 7 * much)]; bits = []
        for cx, wide, tall in heaps:
            for _ in range(int(wide * tall * .30)): u = q.gauss(0, .5); u = max(-1, min(1, u)); up = tall * (1 - u * u) * q.random(); bits.append((s.y1 - 1 - up + q.uniform(0, 3), cx + u * wide, q.random()))
        for y, x, k in sorted(bits):
            if k < .16:                                                    # a splintered plank
                a = q.uniform(-.7, .7); n = q.randint(6, 13)
                for i in range(n): X, Y = x + math.cos(a) * i, y - 2 + math.sin(a) * i; s.dot(X, Y, BEAM[3]); s.dot(X, Y + 1, BEAM[2]); s.dot(X, Y + 2, BEAM[0])
                continue
            col = q.choice(roof) if k < .55 else q.choice(wall) if k < .75 else q.choice(STONE[1:4]); w, h = q.randint(3, 6), q.randint(2, 4); up = tuple(min(255, round(v * 1.28 + 10)) for v in col); low = tuple(round(v * .52) for v in col)
            for j in range(h):
                for i in range(w):
                    if (i, j) in ((0, 0), (w - 1, 0)) and w > 3 and q.random() < .6: continue
                    s.dot(x - w / 2 + i, y - h + j, up if j == 0 or i == 0 and j < h - 1 else low if j == h - 1 or i == w - 1 else col)
            for i in range(w): s.dot(x - w / 2 + i, y, VOID[1]) if q.random() < .8 else None


def broken(im, name, level):
    s = Wreck(im, sum(ord(q) * (i + 7) for i, q in enumerate(name)) * 31); q = s.r; d = 1 if s.right else -1; at = lambda u, v: (s.mid + d * u * s.bw, s.y0 + v * s.bh)
    if level == 1:
        s.panes(.4); [s.crack(*at(q.uniform(-.34, .36), v), round(s.bh * .17), q.uniform(.9, 2.2)) for v in (.34, .48, .62)]; x, y = at(.22, .26); s.hole(x, y, s.bw * .07 + 1, s.bw * .055 + 1, 1); s.smudge(.05); s.rubble(.05)
    elif level == 2:
        s.panes(.7); x, y = at(.20, .27); s.hole(x, y, s.bw * .15, s.bh * .10, 3); x, y = at(-.24, .66); s.hole(x, y, s.bw * .095, s.bh * .085, 2); [s.crack(*at(q.uniform(-.36, .38), v), round(s.bh * .2), q.uniform(.8, 2.3)) for v in (.30, .42, .54, .66)]; s.smudge(.12); s.rubble(.5)
    else:
        s.panes(1); x, y = at(-.20, .36); s.hole(x, y, s.bw * .12, s.bh * .085, 3); x, y = at(.20, .70); s.hole(x, y, s.bw * .15, s.bh * .12, 3); [s.crack(*at(q.uniform(-.38, .38), v), round(s.bh * .22), q.uniform(.7, 2.4)) for v in (.36, .46, .56, .66, .74)]; s.fall(.60); s.smudge(.24); s.rubble(1)
    return s.im, [(x, y) for x, y, _ in s.soot][:3]


def wrecks(parts, lamps):
    """Adds the broken pictures of every building that is already painted."""
    out = {}
    for name in [n for n in parts if is_building(n)]:
        im, px, py, tile = parts[name]
        for tag, level in (('_dmg1', 1), ('_dmg2', 2), ('_ruin', 3)):
            q, holes = broken(im, name, level); out[name + tag] = (q, px, py, tile)
            if level > 1: lamps[name + tag + '_vents'] = [(round(x - px), round(py - y), 0, 's') for x, y in holes]      # where smoke and flames come out
        lamps[name + '_dmg1'] = lamps.get(name, [])[::2]
    return out


def make_after():
    """Smoke, fire and bits, and the motes round a great soul."""
    for f, n in enumerate((3, 5, 7)):
        kit.begin(9, 9); kit.b(4, 4 - n // 2, 1, n, 'd4e8ff'); kit.b(4 - n // 2, 4, n, 1, 'd4e8ff'); kit.b(3, 3, 3, 3, 'f2f9ff'); kit.b(4, 4, 1, 1, 'ffffff'); kit.keep(f'soul_mote-{f}', 4.5, 4.5)
    for f in range(6):
        w, h = 34, 56; im = Image.new('RGBA', (w, h)); px = im.load(); r = random.Random(4); puffs = []
        for i in range(9): t = (i / 9 + f / 6 / 9 * 1.0) % 1; t = (i + f / 6) / 9; puffs.append((17 + math.sin(i * 2.1 + t * 2) * (2 + t * 6) + t * 5, h - 5 - t * (h - 14), 3.2 + t * 6.4, t))
        for x in range(w):
            for y in range(h):
                best = None
                for cx, cy, k, t in puffs:
                    q = math.hypot(x - cx, (y - cy) * 1.1) / k
                    if q < 1 and (best is None or q < best[0]): best = (q, t, (x - cx) / k * .6 + (y - cy) / k * .8)
                if best: q, t, lit = best; n = noise(x * .3, y * .3 + f, 5); tone = [(34, 28, 38), (58, 50, 60), (90, 80, 88), (126, 116, 120)][max(0, min(3, int(1.7 - lit * 1.5 + n * 1.3 - .4)))]; a = min(1, (1 - t) * 1.7) * (1 if q < .72 else .72); px[x, y] = (*tone, round(196 * a) // 24 * 24)
        kit.im = im; kit.keep(f'ruin_smoke-{f}', 17, h - 2)
    FIRE = [hx(q) for q in ('8a1e14', 'd84a1c', 'f88a2a', 'ffc84a', 'fff4b0')]
    for f in range(4):
        w, h = 20, 26; im = Image.new('RGBA', (w, h)); px = im.load()
        for x in range(w):
            for y in range(h):
                t = (h - 1 - y) / (h - 2); wide = max(0, 1 - t) ** .75 * 8.2 + .5; mid = 9.5 + math.sin(t * 5 + f * 1.57) * 2.4 * t; q = abs(x - mid) / wide + (noise(x * .42, y * .28 + f * 2.3, 7) - .5) * .7 * t
                if q < 1 and t < .96: k = 4.6 - q * 3.2 - t * 2.6; px[x, y] = (*FIRE[max(0, min(4, int(k + .4)))], 255)
        kit.im = im; kit._lit.clear(); kit.lamp(10, 14, 26, 'f'); kit.keep(f'ruin_fire-{f}', 10, h - 1)
    kit._lit.clear(); r = random.Random(9); bits = [(r.uniform(.25, math.pi - .25), r.uniform(.6, 1.25), r.choice(('b', 's', 's', 'r')), r.randint(2, 4)) for _ in range(26)]
    for f in range(5):
        w, h = 96, 84; kit.begin(w, h); t = (f + .7) / 5
        for a, v, kind, k in bits:
            x, y = w / 2 + math.cos(a) * v * 46 * t, h - 14 - math.sin(a) * v * 78 * t + 62 * t * t
            if y > h - 4: y = h - 4
            tone = {'b': ('b07a44', '82502e'), 's': ('9c98a0', '4c4a58'), 'r': ('b8502a', '5a1f1a')}[kind]
            if kind == 'b': e = a + t * 6; kit.l([(x, y), (x + math.cos(e) * k * 2.4, y + math.sin(e) * k * 2.4)], tone[0], 2); kit.l([(x, y + 1), (x + math.cos(e) * k * 2.4, y + 1 + math.sin(e) * k * 2.4)], tone[1])
            else: kit.b(x, y, k, k, tone[1]); kit.b(x, y, k - 1, k - 1, tone[0])
        kit.keep(f'ruin_bits-{f}', w / 2, h - 4)
