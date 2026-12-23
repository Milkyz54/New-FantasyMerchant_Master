"""Trees, bushes and boulders lit from the top left: many small leaves in seven tones, no black outline."""
from kit import *
import kit

ramp = lambda s: s.split()
LEAF = {
 'green': ramp('0c2420 14382a 1f5231 35703a 57923f 86b548 bfd963'), 'deep': ramp('081f22 0f3330 17493b 246246 3a7f50 5f9f58 98c46a'),
 'lime': ramp('13301f 23492a 3a6a2e 5f8f36 8ab140 b6d052 e4ee86'), 'gold': ramp('33160f 5a2a16 8a4619 ba6a1f dd9430 f4bf4c ffe68c'),
 'rose': ramp('331428 5a2442 87395c b5587a d9829c f2b0bf ffe0e4'), 'red': ramp('2c0d12 551a1c 862a22 b4452a d96a38 f09a52 ffcf85'),
 'pine': ramp('081f22 0f3532 1a5042 28694c 45885a 74ab5e b0cf74'), 'snow': ramp('0b2b2c 17474a 3f7480 86aeba bfd6dd e6f0f3 ffffff'),
}
BARK = ramp('180b0c 341713 55281a 7d4426 a8683a')
PALE = ramp('3a3440 6e6670 a79fa2 d8d0c8 f6f0e6')
ROCK = ramp('150f18 2a2029 453642 63505a 877177 ac968f d2c0ac')


def canopy(circles, cols, blossom=None, density=.75):
    """Round tufts of leaves. Each tuft is lit on its own and the whole crown again, so the far side falls into shade."""
    x0, x1 = min(x - r for x, y, r in circles), max(x + r for x, y, r in circles); y0, y1 = min(y - r for x, y, r in circles), max(y + r for x, y, r in circles)
    cx, cy, w, h = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2, (y1 - y0) / 2; n = len(cols) - 1
    for x, y, r in sorted(circles, key=lambda q: q[1]):
        o(x, y, r * .97, r * .97, cols[0]); marks = []
        for _ in range(int(r * r * density)):
            t = random.random() * math.tau; q = r * math.sqrt(random.random()) * 1.02; dx, dy = q * math.cos(t), q * math.sin(t); a, e = x + dx, y + dy
            v = .52 * (-dx * .55 - dy * .84) / r - .42 * ((a - cx) / w * .62 + (e - cy) / h * .8) + random.random() * .46 - .2
            marks.append((v, a, e))
        for v, a, e in sorted(marks):
            k = max(1, min(n, int(1 + (v + .72) / 1.44 * n)))
            b(a - 1, e + 1, 3, 1, cols[max(0, k - 2)]); b(a - 1, e, 3, 1, cols[k]); b(a, e - 1, 1, 1, cols[min(n, k + (random.random() < .3))])
        for _ in range(int(r / 3)): b(x + R(int(-r * .2), int(r * .7)), y + R(0, int(r * .7)), R(2, 3), R(1, 2), cols[0])
        if blossom:
            for _ in range(int(r / 3)):
                t = random.random() * math.tau; q = r * .82 * math.sqrt(random.random()); a = x + q * math.cos(t); e = y + q * math.sin(t); co = pick(blossom)
                if (a - cx) / w + (e - cy) / h > .5: co = dark(co, .35)
                b(a - 1, e, 3, 1, co); b(a, e - 1, 1, 3, co); b(a, e, 1, 1, cream)


def trunk(x, g, h, w, bark=None):
    bark = bark or BARK
    for i in range(int(h)):
        y = g - i; flare = max(0, 6 - i) * .9 + max(0, i - h + 8) * .35; a = round(x - w / 2 - flare); n = round(w + flare * 2)
        for q in range(n):
            t = q / n; k = 4 if t < .12 else 3 if t < .34 else 2 if t < .66 else 1 if t < .9 else 0
            if (a + q) * 7 % 5 == 0 and (i // 6 + q) % 3: k -= 1
            if i > h - 9: k -= 2
            b(a + q, y, 1, 1, bark[max(0, k)])
    for s in (-1, 1, 0): l([(x + s * w * .4, g - 4), (x + s * (w * .5 + 5), g + 1 + abs(s) * -1)], bark[2 if s < 0 else 1], 2)


def pine(x, g, h, w=23, snow=False, tiers=6):
    trunk(x, g, 13, max(4, w * .28)); cols = LEAF['pine']; white = LEAF['snow']; top = g - h; low = g - 8
    for i in range(tiers):
        y = low - i * (low - top - 14) / (tiers - 1) * .93; r = w * (1 - i / tiers * .86); t = 13 + 9 * (1 - i / tiers); marks = []
        poly([(x - r, y), (x - r * .4, y + 2), (x + r * .4, y + 2), (x + r, y), (x + 1, y - t), (x - 1, y - t)], cols[0])
        for _ in range(int(r * t * .8)):
            f = random.random() ** .8; s = random.random() * 2 - 1; a = x + s * r * (1 - f * .94); e = y - f * t + abs(s) * 1.5
            v = -s * .5 + (1 - f) * .55 - .2 + (random.random() - .5) * .5 - (.25 if s > .4 else 0); marks.append((e, v, a, s))
        for e, v, a, s in sorted(marks):
            k = max(1, min(6, int(3.0 + v * 3.6))); use = white if snow and v > .12 else cols; q = 1 if s > 0 else -1
            b(a, e, 1, 1, use[k]); b(a + q, e + 1, 1, 1, use[k]); b(a + q * 2, e + 2, 1, 1, use[max(0, k - 1)])
    l([(x, top + 2), (x, top - 3)], cols[4]); b(x - 1, top - 1, 1, 3, cols[5])


def boulder(x, y, rx, ry, seed=0, cols=None, moss=True):
    """A stone with flat facets; (x, y) is its middle."""
    cols = cols or ROCK; q = random.Random(seed * 7 + 3); cuts = [(q.uniform(-1, 1), q.uniform(-1, 1), q.uniform(-.9, .9)) for _ in range(9)]
    for j in range(int(y - ry), int(y + ry) + 1):
        for i in range(int(x - rx), int(x + rx) + 1):
            u, v = (i - x) / rx, (j - y) / ry; t = math.atan2(v, u); edge = abs(u) ** 2.4 + abs(v) ** 2.4 + .09 * math.sin(3 * t + seed) + .06 * math.sin(5 * t + seed * 2)
            if edge > 1 or not (0 <= i < kit.im.width and 0 <= j < kit.im.height): continue
            near = sorted(((u - a) ** 2 + (v - e) ** 2, f) for a, e, f in cuts); k = 3.3 - u * 1.5 - v * 2.0 + near[0][1] * .9
            if near[1][0] - near[0][0] < .05: k -= 1.3
            if edge > .86: k -= 1.4 if u + v > -.2 else -.5
            k += (random.random() - .5) * .7; co = cols[max(0, min(6, int(k)))]
            if moss and v < -.35 + .2 * math.sin(i * .7 + seed) and near[0][1] > -.3: co = LEAF['green'][max(2, min(5, int(k)))]
            b(i, j, 1, 1, co)


def sprigs(x, y, w, n, cols=None):
    """Blades of grass round a foot."""
    cols = cols or LEAF['green']
    for _ in range(n): a = x + R(-w, w); l([(a, y), (a + R(-2, 2), y - R(2, 6))], cols[R(2, 5)])
