"""The painted layers of the told scenes of The Long Blue (SeaTales.cs): the boat has come, the storm, the Overdue Fleet, waking at home, and Ink.
A stage is 640 x 360 dots; 25 of them at the top and 44 at the bottom lie under the dark bars. The bedroom is painted half as large and shown twice as large,
so it has the same dots as the people in it. Ships, people, gulls and fish on the stage are the game's own pictures and are not painted here.

Run from this folder with Pillow installed:  python3 longblue_tales.py            writes LongBlueTales.png and .txt
                                             python3 longblue_tales.py look [day storm dusk room eve]   lays the layers and the game's people together, to look at
"""
import math, os, random, sys
from PIL import Image, ImageDraw
import beach, kit, longblue, vista as v
from clay import noise
from kit import b, l, mix, o, poly
from pearl_scenes import full_moon, haze
from story import small
from vista import clip, hx, lerp, ramp

W, H = 640, 360
parts = {}
A = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../Assets/Resources/PixelArt/')


def keep(name, px=0, py=0, im=None): im = im or kit.im; parts[name] = (im, px, py, False)


def step(t, n=6): return int(clip(t) * n + .5) / n


def glow(x, y, wide, high, col, k, n=7):
    """Light on what is painted already, in flat steps."""
    px, w, h = v.pen(); c = hx(col)
    for b_ in range(max(0, int(y - high)), min(h, int(y + high))):
        for a in range(max(0, int(x - wide)), min(w, int(x + wide))):
            d = math.hypot((a - x) / wide, (b_ - y) / high); q = step((1 - d) ** 1.5 * k if d < 1 else 0, n)
            if q > 0 and px[a, b_][3]: px[a, b_] = lerp(px[a, b_][:3], c, q) + (255,)


def water(y0, y1, tones, seed, near=.0, far=.46, sun=None, wide=(6, 46), shine=.62, spark=None, large=17):
    """The open sea in rows that grow towards us; tones run dark to light. sun is where its road of light comes down."""
    px, w, h = v.pen(); t_ = ramp(tones); n = len(t_); s = hx(spark) if spark else None
    for y in range(y0, min(h, y1)):
        d = (y - y0) / max(1, y1 - y0)
        for x in range(w):
            k = noise((x - w * .5) / (5 + d * large) + 60, y * (1.0 - d * .55), seed); t = far + (near - far) * d + (k - .5) * .62 + (noise(x * .012, y * .05, seed + 4) - .5) * .20
            if sun is not None:
                g = abs(x - sun) / (wide[0] + d * wide[1])
                if g < 1 and k > .40 + .16 * g: t += shine * (1 - g * .45)
            c = t_[int(clip(t, 0, .999) * n)]
            if s and k > .845 - d * .05: c = s
            px[x, y] = c + (255,)


def swell(name, w, h, line, tones, seed, crest=3.0, foam=('f6fffc', 'b4e0e6'), lean=.055, px_=0, py_=0):
    """One wave as a layer of its own: line(x) is its upper edge. White where it breaks, and streaks that follow its back."""
    kit.begin(w, h); px = kit.im.load(); t_ = ramp(tones); n = len(t_); f0, f1 = hx(foam[0]), hx(foam[1])
    for x in range(w):
        top = line(x); rise = line(x + 4) - line(x - 4); high = clip((h * .62 - top) / (h * .62)); edge = crest * (.35 + 1.1 * noise(x * .07, seed, 3)) * (.45 + high)
        for y in range(max(0, int(top)), h):
            e = y - top; r = y - top * .72; k = noise(x * .035 + r * .05, r * .30, seed); q = noise(x * .012 - r * .02, r * .075, seed + 5)
            t = .74 - e / h * .80 - rise * lean + (k - .5) * .46 + (q - .5) * .34 + (.16 if e < edge + 3 else 0); c = t_[int(clip(t, 0, .999) * n)]
            if e < edge: c = f0
            elif e < edge * 2.3 and noise(x * .16, y * .5, seed + 2) > .52: c = f1
            elif e < 46 and noise(x * .055 + e * .03, e * .20 - x * .012, seed + 8) > .77: c = f1 if e > 9 else f0         # threads of foam that slide down its back
            px[x, y] = c + (255,)
    keep(name, px_, py_)


def world(name):
    """A picture of the game's own sheets by its name, with the point it stands on."""
    if not world.all:
        for sheet in ('World', 'LongBlue', 'LongBlueFleet', 'LongBlueFolk', 'LongBlueBeach', 'LongBlueCatch', 'Extras'):
            im = Image.open(A + sheet + '.png').convert('RGBA')
            for row in open(A + sheet + '.txt', encoding='utf-8'):
                q = row.split()
                if len(q) == 7 and q[0] != '@': x, y, w, h, a, e = map(int, q[1:]); world.all[q[0]] = (im, (x, y, x + w, y + h), a, e)
    im, box, a, e = world.all[name]; return im.crop(box), a, e


world.all = {}


# ---- 1  the boat has come -------------------------------------------------------------------------------------------------------------------------
SHORE = lambda x: 40 + 9 * math.sin(x * .0105 + .5) + 4 * math.sin(x * .031 + 1) - 16 * math.exp(-((x + 40) / 170) ** 2)


def day():
    line = 158; kit.begin(W, H); v.heaven('2a76c4 3c8cd4 54a4e0 74bcea 9cd4f0 c6eaf4 ecf8f0', 3, line + 6, .55); glow(-40, 0, 520, 260, 'fff2c8', .62, 16); glow(-40, 0, 260, 150, 'fffbe4', .5, 12)
    water(line, 330, '1a5a98 206cac 2684bc 34a0c8 4cbccc 70d2d0 9ce4d6', 7, .70, .16, 70, (30, 120), .13, 'f0fffa', 9); keep('st_day')
    kit.begin(960, 150); v.cumulus([(140, 146, 300, 96), (404, 147, 190, 56), (690, 146, 360, 116), (900, 147, 130, 44)], 'ffffff fffaf0 eef4f4 d4e6f0 b4d0e6 98bcdc', 5, 'd4ecf4', False); keep('st_day_clouds', 0, 146)
    isle('st_isle', 'd4ecf4', .34)
    kit.begin(700, 170); px = kit.im.load(); sand, wet = ramp('b4844e c89a5e d8b074 e6c68a f0d8a0 fae8b8'), ramp('8e7250 a68a62 bea476 d2bc8c')
    for x in range(700):
        s = SHORE(x)
        for y in range(int(s), 170):
            e = y - s; k = noise(x * .035, y * .09, 4); r = math.sin((y - s * .6) * .55 + noise(x * .02, y * .04, 9) * 9)
            if e < 13 + 5 * noise(x * .05, 2, 6): px[x, y] = wet[int(clip(.24 + e / 24 + (noise(x * .05, y * .5, 3) - .5) * .5 + (.35 if e < 6 and noise(x * .03, y * .6, 8) > .55 else 0), 0, .999) * 4)] + (255,)
            else: px[x, y] = sand[int(clip(.66 - (y - s) / 340 + (k - .5) * .50 + r * .035 + (noise(x * .6, y * .7, 5) - .5) * .20 + .16 * math.exp(-x / 260), 0, .999) * 6)] + (255,)
    q = random.Random(12)
    for i in range(42):
        x = q.uniform(8, 692); y = SHORE(x) + q.uniform(20, 118); c = q.choice(('fff4e0', 'f4c8b0', 'e8a08c', 'c89a6a', 'fffaf0')); b(x, y, q.choice((1, 2, 2, 3)), 1, c); b(x, y + 1, 2, 1, 'a87c4c')
    for x, y, c in ((226, 116, 'f0784a'), (612, 92, 'f2a04a')):                                                                    # two starfish
        o(x + 1, y + 2, 7, 3, 'b4844e')
        for i in range(5): a = i * math.tau / 5 - 1.4; l([(x, y), (x + math.cos(a) * 7, y + math.sin(a) * 5)], c, 3)
        o(x, y, 2.4, 2, mix(c, 'ffffff', .4))
    keep('st_sand', 0, 0)
    for f in range(6):                                                                                                                # the last of every wave, and the two behind it
        kit.begin(700, 80); px = kit.im.load(); ph = (f % 3) * math.tau / 3
        for x in range(700):
            for m, (off, fat, gap) in enumerate(((-1 + 2.2 * math.sin(x * .021 + ph), 2.6, .10), (-9 + 2.0 * math.sin(x * .017 + ph + 1), 1.8, .42), (-20 + 2.4 * math.sin(x * .013 + ph + 2.4), 1.2, .55))):
                if (m == 0) != (f < 3) or noise(x * .045 + m * 7, (f % 3) * .6, 5 + m) < gap: continue
                y = SHORE(x) + off
                for j in range(int(fat * (.6 + noise(x * .11, m, f % 3))) + 1): px[x, int(clip(y + j, 0, 79))] = hx('ffffff' if j == 0 or m == 0 else 'c8f4ec') + (255 if m < 2 else 200,)
        keep(f'st_lace-{f}' if f < 3 else f'st_lines-{f - 3}', 0, 0)
    palm()


def isle(name, fog, much, light=None):
    """Lantern Rock on the line of the sea."""
    kit.begin(300, 150); foot = 142; v.cliffs([(150, 92, 118, 1.7), (96, 104, 60, 1.5), (214, 102, 64, 1.6)], '3a4a50 54666a 74868a 98a8a4 bcc8bc dce0cc', 4, foot, fog, 0, .8, '2c6a44 3c8450 58a05a 86bc6a', blur=.35)
    v.conifers(lambda x: 112 - 14 * math.exp(-((x - 150) / 60) ** 2), '163c34 1f5240 2c6c4a 43885a 6aa868', 6, (13, 27), 6, None, x0=70, x1=138); v.conifers(lambda x: 114 - 12 * math.exp(-((x - 150) / 60) ** 2), '163c34 1f5240 2c6c4a 43885a 6aa868', 9, (12, 24), 6, None, x0=180, x1=236)
    im = haze(kit.im, fog, much); tower, a, e = world('lighthouse-0'); tower = haze(small(tower, .72), fog, much * .7); im.alpha_composite(tower, (166 - tower.width // 2, 104 - round(e * .72)))
    if light: im = v.mood(im, *light)
    kit.im = im; kit.d = ImageDraw.Draw(im)
    for x in range(26, 276):
        if noise(x * .11, 3, 2) > .32: b(x, foot - 1 + (x // 9) % 2, 2, 1, 'f4fffa' if not light else 'b8b0d0')
    keep(name, 150, foot)


def palm():
    """A large one that leans into the picture from the left."""
    random.seed(8); kit.begin(330, 330); cols = beach.PALM_LEAF[0]; back = [mix(q, '0b2a34', .38) for q in cols]; bx, tx, ty, g = 60, 128, 118, 330; n = g - ty
    for i in range(n):
        t = i / n; x = bx + (tx - bx) * t ** 1.6; y = g - i; w = (13.0 - 5.6 * t) * (1 + .10 * (i % 11 > 8)) + 7 * max(0, 1 - i / 18) ** 1.5; a, e = round(x - w), round(x + w)
        for q in range(a, e + 1):
            u = (q - a) / max(1, e - a); k = 4.9 - 4.6 * u ** .9 + (-1.6 if i % 11 == 0 else .6 if i % 11 in (9, 10) else 0) + (noise(q * .3, y * .5, 3) - .5) * 1.4 - (1.7 if i > n - 22 else 0); b(q, y, 1, 1, beach.PALM_BARK[max(0, min(5, int(k)))])
    tones = ramp('0c3428 14502f 1f6d38 2f8c40 52aa48 86c852 bfe070'); shade = ramp('082820 0d3a2a 144e34 1c6038'); px = kit.im.load(); R = 128

    def frond(a, long, cols, drop, fat):
        """A long rib that bends under its own weight, with narrow leaves hanging from both sides of it."""
        pts = []; x, y = tx, ty
        for i in range(int(long)): u = i / long; w_ = a + drop * u * u * (1 if math.cos(a) >= 0 else -1); x += math.cos(w_); y += math.sin(w_); pts.append((x, y, w_, u))
        n_ = len(cols)
        for side in (-1, 1):
            for i, (x, y, w_, u) in enumerate(pts):
                if i % 3: continue
                reach = fat * (math.sin(math.pi * min(1, u * .86 + .12)) ** .7) * (.82 + .36 * noise(i * .7, a * 5, 3)); dirx, diry = math.cos(w_ + side * 1.05), math.sin(w_ + side * 1.05); lit = .62 - side * (.20 if math.cos(a) >= 0 else -.20) - .16 * u
                for j in range(int(reach)):
                    s = j / reach; X, Y = x + dirx * j * .86 + math.cos(w_) * s * 7, y + diry * j * .80 + s * s * 9 + math.sin(w_) * s * 4; c = cols[int(clip(lit + .22 * (1 - abs(2 * s - .7)) - .24 * s + (noise(i * .9, j * .3, 7) - .5) * .22, 0, .999) * n_)] + (255,)
                    for q in range(3 if s < .72 else 2 if s < .9 else 1):
                        if 0 <= X + q < 330 and 0 <= Y < 330: px[int(X + q), int(Y)] = c
        for x, y, w_, u in pts:
            if 0 <= x < 330 and 1 <= y < 330: px[int(x), int(y)] = cols[-1] + (255,); px[int(x), int(y - 1)] = cols[-2] + (255,)

    for a, q in ((-2.62, .92), (-.50, .92), (-2.05, .80), (-1.08, .82), (-1.56, .66), (2.9, .84), (.22, .84)): frond(a, R * q, shade, 1.5, 34)
    for a, q in ((2.70, .72), (.46, .72)): frond(a, R * q, tones[:5], 1.0, 28)
    for a, e in ((-10, 13), (11, 15), (0, 20), (17, 7), (-17, 6)):
        for j in range(-9, 10):
            for i in range(-9, 10):
                if i * i + j * j <= 70: b(tx + a + i, ty + e + j, 1, 1, beach.NUT[max(0, min(4, int(2.4 - i * .20 - j * .24)))])
    for a, q in ((-3.02, 1.0), (-.12, 1.0), (-2.68, 1.0), (-.46, 1.0), (-2.24, .84), (-.90, .86), (-1.82, .62), (-1.28, .58)): frond(a, R * q, tones, 1.35, 30)
    keep('st_palm', 60, 330)


def sparkle():
    """What blinks on the water, the white burst where a bow goes in, foam at the foot of a wave, rings round somebody who stands on the water, and a lighthouse's beam."""
    for f in range(3):
        kit.begin(440, 22); px = kit.im.load()
        for x in range(440):
            u = abs(x - 220) / 212
            if u >= 1: continue
            fat = (1 - u ** 3) * (3 + 9 * noise(x * .06, f * .7, 4)); mid = 11 + 2.4 * math.sin(x * .045 + f * 2.1)
            for y in range(int(mid - fat * .55), int(mid + fat * .45) + 1):
                e = abs(y - mid) / max(1, fat)
                if noise(x * .13, y * .5 + f, 7) > .22 + e * .7: px[x, y] = hx('f4fbff' if e < .30 else 'c0dcf0' if e < .46 else '88b0d8') + (255,)
        keep(f'st_belt-{f}', 220, 11)
    for f in range(4):
        kit.begin(150, 30); px = kit.im.load()
        for m in range(2):
            u = (f / 4 + m * .5) % 1; rx, ry = 14 + 58 * u, 2.4 + 10.5 * u
            for i in range(int(rx * 7)):
                a = i / (rx * 7) * math.tau
                if noise(math.cos(a) * 3 + 9, math.sin(a) * 3 + m * 5, 3) > .30 + .40 * u: px[int(75 + math.cos(a) * rx), int(15 + math.sin(a) * ry)] = hx('f4ffff' if u < .5 else 'b8e4f4') + (int(255 * (1 - u * .7)),)
        keep(f'st_ring-{f}', 75, 15)
    kit.begin(420, 90); px = kit.im.load()
    for x in range(420):
        half = 3 + x * .098
        for y in range(90):
            e = abs(y - 45) / half
            if e < 1: px[x, y] = (255, 255, 255, int(255 * (1 - x / 420) ** 1.2 * (1 if e < .42 else .62 if e < .74 else .34)))
    keep('st_beam', 0, 45)
    for f, wide in enumerate((3, 9, 15, 7)):
        kit.begin(17, 3); b(8 - wide // 2, 1, wide, 1, 'ffffff')
        if f in (1, 2): b(7, 0, 3, 1, 'ffffff'); b(6, 2, 5, 1, 'ffffff')
        keep(f'st_glint-{f}', 8, 1)
    for f in range(5):
        r = random.Random(3); kit.begin(120, 90); u = f / 4
        for i in range(150):
            a = r.uniform(-2.7, -.45); far = r.uniform(12, 58) * (.35 + .85 * u); x, y = 60 + math.cos(a) * far * 1.05, 80 + math.sin(a) * far + 34 * u * u * r.uniform(.5, 1.2); s = max(1, round((4.6 - 3.4 * u) * r.uniform(.4, 1)))
            if r.random() > u * .62: b(x, y, s, s, 'ffffff' if i % 3 else 'c8eaf0')
        keep(f'st_spray-{f}', 60, 82)


# ---- 4  the storm ----------------------------------------------------------------------------------------------------------------------------------
BOLT = 470                                                                                                                           # where it comes down
HUMP = lambda x: 96 - 84 * math.exp(-((x - 400) / 126) ** 2) - 5 * math.sin(x * .017) + 90 * (math.exp(-x / 46) + math.exp((x - 800) / 46))       # the mountain of water: the scene in SeaTales.cs has the same line


def storm():
    line = 196; kit.begin(W, line + 30); v.heaven('0c1426 121e34 1a2a42 243850 30485c 42606c 5c7c80', 4, line, .9)
    v.cumulus([(80, 176, 330, 60), (330, 182, 380, 52), (590, 178, 300, 60)], '6a8088 566c78 445866 344656 263648 1a283a', 21, '30485c', False, (-.5, -1)); v.cumulus([(40, 120, 420, 86), (300, 108, 380, 74), (560, 124, 420, 92)], '54687a 445668 344558 283648 1c283a 121c2c', 9, '1a2a42', False, (-.5, -1)); v.cumulus([(150, 56, 420, 70), (470, 48, 460, 66)], '40526a 334458 273549 1c2839 131d2d 0c1422', 15, '121e34', False, (-.5, -1))
    keep('st_storm'); im = kit.im.copy(); q = im.load()
    for y in range(im.height):
        for x in range(W):
            p = q[x, y][:3]; d = math.hypot((x - BOLT) / 330, (y - 96) / 170); k = step(.22 + .58 * max(0, 1 - d) ** 1.3 + (noise(x * .03, y * .05, 2) - .5) * .14, 14); q[x, y] = lerp(tuple(min(255, int(c * 1.75 + 10)) for c in p), hx('dfe8ff'), k) + (255,)
    keep('st_storm_lit', im=im)
    for f in range(2):
        r = random.Random(31 + f * 5); kit.begin(200, 190); shine = Image.new('RGBA', (200, 190)); d = ImageDraw.Draw(shine)

        def fork(x, y, to, wide, sway):
            pts = [(x, y)]
            while y < to: y += r.uniform(9, 19); x += r.uniform(-1, 1) * sway + (104 - x) * .10 - 2; pts.append((clip(x, 16, 184), min(y, to)))
            d.line(pts, fill=(150, 170, 255, 90), width=wide * 4 + 3); d.line(pts, fill=(196, 208, 255, 190), width=wide * 2 + 1); l(pts, 'ffffff', wide); return pts
        main = fork(104 + f * 8, 0, 188, 3, 13)
        for i in (3, 5, 7):
            if i < len(main): x, y = main[i]; fork(x, y, y + r.uniform(34, 70), 1, 17)
        shine.alpha_composite(kit.im); keep(f'st_bolt-{f}', 104, 0, shine)
    kit.begin(W, 190); water(0, 190, '0c1c30 122a42 1a3c54 265266 38707c 5c949a', 3, .40, .30, spark='a8ccd0'); keep('st_storm_sea')
    swell('st_swell_far', 860, 96, lambda x: 30 + 11 * math.sin(x * .021) + 6 * math.sin(x * .049 + 2), '10263c 183850 235066 336c7c 4f8e96 7cb4b4', 5, 3.2)
    swell('st_swell', 800, 210, HUMP, '0c2036 12304a 1c465e 2a6274 40868e 68acac 98d0c8', 6, 5.0)
    swell('st_swell_near', 900, 130, lambda x: 40 + 17 * math.sin(x * .0165 + 1) + 7 * math.sin(x * .043) + 3 * math.sin(x * .11), '0a1a2c 0f283e 173c54 22566a 347682 549a9e 84c4be', 8, 5.6)
    r = random.Random(4); kit.begin(320, 180); px = kit.im.load()
    for _ in range(95):
        x, y, long, a = r.uniform(0, 320), r.uniform(0, 180), r.randint(9, 22), r.choice((70, 110, 150))
        for j in range(long): px[int(x - j * .36) % 320, int(y + j) % 180] = (188, 214, 232, a)
    keep('st_rain')


# ---- 5  the Overdue Fleet ----------------------------------------------------------------------------------------------------------------------------
SUN = 250                                                                                                                             # between the boat and the flagship


def dusk():
    line = 200; kit.begin(W, H); v.heaven('1a1236 2a1a48 421f54 66285a 94345a c04c54 e4744e f8a45c ffd084', 6, line + 4, .7); v.orb(SUN, 186, 30, 'fff0c0', 'ffb060', 6, 1.34)
    v.wisps(26, 'd8605c f08a5c 8c3a60', 3, 96, 170, (40, 190)); v.cumulus([(60, 150, 260, 46), (350, 140, 210, 34), (600, 152, 240, 52)], 'f8a868 dc6c60 a8445e 74305a 4c2450 341a44', 12, 'c05058', False, (-.2, 1)); v.cumulus([(200, 70, 330, 46), (520, 62, 330, 56)], 'd86a62 a4405e 70305a 4a2350 321a44 221336', 8, '421f54', False, (-.2, 1))
    water(line, H, '1c1438 2a1c48 402858 5e386a 884a74 c0686c f0a070', 9, .12, .44, SUN, (24, 96), .56, 'ffd49a'); keep('st_dusk')
    for i, (w, h, seed, a) in enumerate(((760, 120, 3, 210), (820, 150, 7, 235), (900, 130, 11, 245))):                              # banks of fog that come apart
        kit.begin(w, h); px = kit.im.load(); c0, c1 = hx(('b8788a', 'a8687e', '8e5874')[i]), hx(('e8a898', 'd09090', 'b47a88')[i])
        for y in range(h):
            for x in range(w):
                side = clip(min(x, w - x) / 120); up = 1 - abs(y - h * .56) / (h * .56); k = side * clip(up * 1.7) * (.35 + 1.15 * noise(x * .018, y * .050, seed)) + (noise(x * .06, y * .13, seed + 2) - .5) * .30; q = step(k - .14, 5)
                if q > 0: px[x, y] = (c1 if noise(x * .02, y * .06 + .2, seed) > .50 + .34 * max(0, y / h - .30) else c0) + (int(a * q),)
        keep(f'st_fog{i}', w // 2, h // 2)
    swell('st_dusk_near', 900, 120, lambda x: 34 + 12 * math.sin(x * .017 + 2) + 6 * math.sin(x * .041), '140e2c 201640 322252 4c3064 744274 aa5c78 e08c78', 5, 3.6, ('ffe8d0', 'e8a898'))


# ---- 6  waking at home ---------------------------------------------------------------------------------------------------------------------------------
def room():
    """320 x 180, shown twice as large."""
    w, h = 320, 180; kit.begin(w, h); sun = lambda x, y: .22 * math.exp(-((x - 206 + (y - 60) * .5) / 60) ** 2) - x / w * .05
    v.planks(0, w, 0, 118, '2c1712 432418 5e3522 7a482c 966038 b07c4c', 4, False, 17, sun); v.beam(0, 12, w, 22, '24120e 3a1f16 5a3422 7c4c30 a06c42', 3); v.beam(0, 108, w, 118, '24120e 3a1f16 5a3422 7c4c30 a06c42', 5, .06)
    v.planks(0, w, 118, h, '3a2018 54301f 70442a 8c5a36 a87448 c69460', 7, True, 12, lambda x, y: .30 * (abs(x - 176 + (y - 118) * .9) < 46) * (y > 122))
    px = kit.im.load(); x0, y0, x1, y1 = 176, 32, 246, 92                                                                            # the window, and the morning in it
    for y in range(y0, y1):
        for x in range(x0, x1): t = (y - y0) / (y1 - y0); px[x, y] = lerp(hx('8cd0ec'), hx('fff0b8'), step(t * 1.15 + (noise(x * .05, y * .3, 2) - .5) * .25, 7)) + (255,)
    keep_ = kit.im; o(214, 78, 9, 9, 'fffbe0'); o(214, 78, 12, 12, 'fff2b4'); o(214, 78, 8, 8, 'fffdf0')
    for x in range(x0, x1):
        g = 80 + 4 * math.sin(x * .09) + 3 * noise(x * .15, 2, 3)
        for y in range(int(g), y1): px[x, y] = hx('5c9c5c' if y - g < 2 else '3e7c50' if (x + y) % 5 else '4c8c56') + (255,)
    for x in (184, 192, 238): o(x, 79, 5, 6, '2f6a48'); o(x - 1, 77, 3, 4, '4c8c56')
    for a, e, c, z in ((x0 - 5, y0 - 5, x1 - x0 + 10, 5), (x0 - 5, y1, x1 - x0 + 10, 5), (x0 - 5, y0, 5, y1 - y0), (x1, y0, 5, y1 - y0), (x0, 60, x1 - x0, 3), (210, y0, 3, y1 - y0)): b(a, e, c, z, '5a3422'); b(a, e, c, 1, 'c69460'); b(a, e, 1, z, 'a06c42')
    b(x0 - 9, y1 + 5, x1 - x0 + 18, 4, '7c4c30'); b(x0 - 9, y1 + 5, x1 - x0 + 18, 1, 'd8a468')
    for s, x in ((1, x0 - 8), (-1, x1 + 7)):                                                                                              # curtains
        for j in range(y0 - 7, y1 + 3):
            wide = 15 - 6 * math.sin((j - y0) / 70 * 3.0) + (3 if j > y1 - 10 else 0)
            for i in range(int(wide)): k = (i + (j // 13)) % 5; b(x + s * i - (s < 0), j, 1, 1, ('f6e2c4', 'ecd0ac', 'd8b48c', 'ecd0ac', 'fff2dc')[k] if j < y1 else 'c89c78')
    b(x0 - 13, y0 - 10, x1 - x0 + 26, 3, 'b98030'); b(x0 - 13, y0 - 10, x1 - x0 + 26, 1, 'f2cc74'); [o(x, y0 - 9, 2.6, 2.6, 'dfae4a') for x in (x0 - 14, x1 + 14)]
    b(118, 40, 40, 30, '5a3422'); b(119, 41, 38, 28, 'b98030'); b(121, 43, 34, 24, '8cd0e0'); b(121, 57, 34, 10, '2c8cb4'); [b(121 + i * 5, 58 + i % 2, 3, 1, 'c8f0ec') for i in range(7)]; poly([(138, 46), (138, 56), (147, 56)], 'fff6de'); poly([(136, 48), (136, 56), (130, 56)], 'f2aa68'); poly([(128, 57), (149, 57), (145, 61), (132, 61)], '875534')    # a small boat in a frame
    b(268, 52, 46, 3, '7c4c30'); b(268, 52, 46, 1, 'd8a468')                                                                             # a shelf
    for x, t_, c in ((271, 12, 'b83c58'), (275, 14, '2f7a80'), (279, 11, 'dfae4a'), (283, 13, '4a5a9c'), (287, 12, '8a5230')): b(x, 52 - t_, 3, t_, c); b(x, 52 - t_, 1, t_, mix(c, 'ffffff', .3))
    o(302, 46, 6, 5.4, 'f0905a'); o(300, 44, 3, 2.6, 'ffc890'); b(299, 39, 7, 2, '3c8450'); b(301, 35, 2, 5, '58a05a'); b(305, 34, 2, 6, '3c8450')
    v.shafts(w, h, [(222, 20, -.72), (190, 13, -.72)], 'fff0c0', 58); light = kit.im; keep_.alpha_composite(light.crop((0, 40, w, h)), (0, 40)); kit.im = keep_; kit.d = ImageDraw.Draw(keep_)
    for y in range(138, 168):                                                                                                               # a round rug
        for x in range(120, 262):
            d = math.hypot((x - 190) / 70, (y - 153) / 13)
            if d < 1: kit.im.putpixel((x, y), hx('8a2f45' if d > .92 else 'e8c890' if d > .80 else 'b04a5c' if (int(d * 10) % 2 == 0) else 'c86a70') + (255,))
    keep('st_room')
    kit.begin(132, 96); g = 94                                                                                                              # the bed: head to the left
    o(66, g - 1, 62, 3, '24120e')
    b(4, 8, 10, 86, '5a3422'); b(4, 8, 3, 86, 'a06c42'); b(13, 8, 1, 86, '3a1f16'); o(9, 7, 6, 6, '7c4c30'); o(7, 5, 3, 3, 'c69460')
    b(14, 20, 6, 48, '70442a'); b(14, 20, 6, 2, 'c69460')
    b(14, 56, 114, 12, 'f4ecdc'); b(14, 56, 114, 2, 'fffaf0'); b(14, 66, 114, 2, 'c8bca8'); b(14, 68, 114, 16, '70442a'); b(14, 68, 114, 2, 'a06c42'); b(14, 82, 114, 2, '3a1f16')
    o(40, 40, 22, 17, 'd8d0c4'); o(39, 38, 21, 16, 'fffaf0'); o(34, 32, 12, 8, 'ffffff'); [b(24 + i * 6, 49 + i % 2, 3, 1, 'e0d8cc') for i in range(5)]; keep('st_bed', 0, g)
    kit.begin(112, 70); g = 68; px = kit.im.load()                                                                                        # the quilt lies over whoever is in it
    for x in range(0, 100):
        top = 20 - 5 * math.exp(-((x - 24) / 24) ** 2) - 4 * math.exp(-((x - 78) / 14) ** 2)
        for y in range(int(top), 56):
            band = (x + (y - top) * .12) // 13 % 4; c = ('3a78a8', '4c92bc', 'f0dcb0', '4c92bc')[int(band)]; k = (y - top) / 40 + (noise(x * .10, y * .12, 6) - .5) * .5 + x / 100 * .18
            px[x, y] = lerp(hx(mix(c, 'ffffff', .22 if y - top < 2 else 0)), hx('1c2c50'), step(k * .55 - .08, 6)) + (255,)
        if x % 4 < 2: px[x, 56] = hx('f0dcb0') + (255,)
    b(98, 6, 10, 62, '5a3422'); b(98, 6, 3, 62, 'a06c42'); b(107, 6, 1, 62, '3a1f16'); o(103, 5, 6, 6, '7c4c30'); o(101, 3, 3, 3, 'c69460'); keep('st_quilt', 0, g)
    kit.begin(24, 12); b(3, 3, 18, 6, 'fff6ec'); b(3, 3, 18, 1, 'ffffff'); b(3, 8, 18, 1, 'd8c8bc'); b(1, 5, 3, 4, 'f0e4d8'); b(20, 5, 3, 4, 'e0d0c4'); b(10, 4, 4, 4, 'd84c58'); b(9, 5, 6, 2, 'd84c58'); b(10, 4, 1, 1, 'f08c90'); keep('st_bandage', 12, 6)
    kit.begin(64, 44); g = 42; o(32, g - 1, 30, 3, '24120e')                                                                             # the crate, open above
    for i in range(3): y = 14 + i * 9; b(4, y, 56, 8, ('c08a50', 'b07c46', '9c6c3c')[i]); b(4, y, 56, 1, 'e8bc7c'); b(4, y + 7, 56, 1, '5a3422'); [b(8 + (j * 17 + i * 7) % 48, y + 3 + j % 3, 6, 1, '8a5a34') for j in range(4)]
    for x in (4, 53): b(x, 12, 7, 30, 'a87444'); b(x, 12, 2, 30, 'dcae74'); b(x + 6, 12, 1, 30, '5a3422'); b(x + 2, 17, 2, 2, '3a2018'); b(x + 2, 35, 2, 2, '3a2018')
    keep('st_crate', 32, g)
    kit.begin(64, 16); o(32, 12, 28, 8, '3a2018'); o(32, 12, 26, 6.6, '24120e'); [b(9 + (i * 13) % 46, 8 + (i * 5) % 6, 5, 2, 'dff4f4' if i % 3 else 'a8d4e0') for i in range(13)]; keep('st_crate_in', 32, 12)
    kit.begin(22, 62); g = 60; o(11, g - 1, 8, 2.4, '24120e'); b(10, 20, 3, 39, '4a5a72'); b(10, 20, 1, 39, '9cb4d8'); b(5, 56, 13, 3, '34486a'); o(11, 12, 8, 8, 'dfae4a'); o(11, 12, 6.6, 6.6, 'ffd27a'); o(10, 11, 4, 4, 'fffbe0'); keep('st_lamp', 11, g)


# ---- 7  Ink ---------------------------------------------------------------------------------------------------------------------------------------------
def eve():
    line = 190; kit.begin(W, H); v.heaven('10163e 1a2054 2a2c6e 42408a 6654a0 9068a8 bc82a8 e4a4a0 f8c8a4', 7, line + 4, .7); q = random.Random(5); [b(q.uniform(0, W), q.uniform(0, 96), 1 + (i % 9 == 0), 1 + (i % 9 == 0), q.choice(('fff8dc', 'a8b4e0', 'ffd8f0'))) for i in range(120)]
    full_moon(436, 88, 40, 'fff6e0', 'f4d8d8'); v.wisps(30, 'c890b4 e8b4b0 8a6cb0', 8, 104, 176, (40, 200)); v.cumulus([(560, 176, 230, 36), (300, 180, 160, 22)], 'f4c4b0 cc94b0 9c74ac 6e5a9c 4e4684', 14, 'bc82a8', False, (-.6, -1))
    water(line, H, '101a48 182862 243c80 38569c 5a78b4 94a0c8 f0c8c0', 11, .16, .42, 436, (18, 78), .60, 'e8f0ff'); keep('st_eve')
    isle('st_isle_eve', '8a6cb0', .30, ((.62, .56, .80), (14, 10, 34)))
    swell('st_eve_near', 900, 120, lambda x: 36 + 11 * math.sin(x * .016 + 1) + 6 * math.sin(x * .043), '0c1238 142050 1e3270 2e4c90 4a70ac 7ca0c4 c0d8dc', 7, 3.4, ('f4fbff', 'a8c8e8'))
    kit.begin(420, 150); px = kit.im.load(); t_ = ramp('101a4c 182c68 264688 3e68a4 6090bc 98c0d0'); mid = 210                             # the wave he comes out of
    for x in range(420):
        u = (x - mid) / 200
        if abs(u) >= 1: continue
        top = 128 - 104 * (1 - abs(u) ** 1.7) * (1 + .05 * math.sin(x * .11))
        for y in range(int(top), 150):
            e = y - top; k = noise(x * .05, e * .16, 4); t = .80 - e / 150 - u * .22 + (k - .5) * .5; c = t_[int(clip(t, 0, .999) * 6)]
            if e < 5 + 5 * noise(x * .12, 2, 5): c = hx('f4fbff')
            elif noise(x * .07, e * .09, 9) > .70: c = hx('b8d8ec')
            px[x, y] = c + (255,)
    keep('st_wave', mid, 128)


ALL = dict(sparkle=sparkle, day=day, storm=storm, dusk=dusk, room=room, eve=eve)


# ---- to look at ------------------------------------------------------------------------------------------------------------------------------------------
def put(on, im, x, y, z=1.0, flip=False, turn=0, alpha=1.0):
    pic, a, e = im if isinstance(im, tuple) and len(im) == 3 else (parts[im][0], parts[im][1], parts[im][2]) if im in parts else world(im)
    if flip: pic = pic.transpose(Image.FLIP_LEFT_RIGHT); a = pic.width - a
    if z != 1: pic = pic.resize((round(pic.width * z), round(pic.height * z)), Image.NEAREST); a, e = a * z, e * z
    if turn: big = Image.new('RGBA', (pic.width * 3, pic.height * 3)); big.alpha_composite(pic, (pic.width, pic.height)); big = big.rotate(turn, Image.NEAREST, center=(pic.width + a, pic.height + e)); a, e, pic = a + pic.width, e + pic.height, big
    if alpha < 1: pic = pic.copy(); pic.putalpha(pic.getchannel('A').point(lambda q: int(q * alpha)))
    X, Y = round(x - a), round(y - e); cut = pic.crop((max(0, -X), max(0, -Y), min(pic.width, on.width - X), min(pic.height, on.height - Y)))
    if cut.width > 0 and cut.height > 0: on.alpha_composite(cut, (max(0, X), max(0, Y)))


def vessel(way, sails=True, hero=None):
    """The Maybe Tuesday in one picture, standing on the foot of her mast."""
    im = Image.new('RGBA', (420, 330)); s = 'r' if way > 0 else 'l'; X, Y = 210, 240
    for n, dx, dy in ((f'lb_deck_{s}', 0, -34), ('lb_lamp', -132 * way, -8), ('lb_wake-0', -77 * way, -19), ('lb_wheel-0', 89 * way, 3), (f'lb_sail_{s}-0' if sails else f'lb_rig_{s}', 0, 0), (f'lb_side_{s}', 0, 30), (f'lb_run_{s}-0', 0, 32)):
        if n.startswith('lb_side') and hero: put(im, hero, X + 62 * way, Y + 5)
        put(im, n, X + dx, Y + dy)
    return im, X, Y


def ship(kind, way, crew=True):
    im = Image.new('RGBA', (460, 480)); s = 'r' if way > 0 else 'l'; X, Y = 230, 380; put(im, f'lf_{kind}_back_{s}', X, Y); put(im, f'lf_{kind}_sail_{s}-0', X, Y)
    if kind == 'big' and crew: [put(im, n, X + dx * way, Y - dy) for n, dx, dy in (('carry-0', -42, 42), ('ditto-0', 30, 42), ('margo-0', 92, 46))]
    put(im, f'lf_{kind}_front{"" if kind == "big" else "1"}_{s}', X, Y); put(im, f'lf_{kind}_foam_{s}-0', X, Y); return im, X, Y


def look(which):
    out = []
    for n in which:
        im = Image.new('RGBA', (W, H), (0, 0, 0, 255))
        if n == 'day':
            put(im, 'st_day', 0, 0); put(im, 'st_day_clouds', -60, 160); put(im, 'st_isle', 560, 164); put(im, 'st_lines-0', -20, 232); put(im, vessel(-1), 436, 235); put(im, 'st_sand', -20, 232); put(im, 'st_lace-0', -20, 232); put(im, 'hero_HR000_back-0', 236, 306); put(im, 'tully_tell-1', 196, 312); put(im, 'crab-0', 330, 300); put(im, 'st_palm', 40, 330); put(im, 'gull-0', 300, 80)
        if n == 'storm':
            put(im, 'st_storm', 0, 0); put(im, 'st_storm_lit', 0, 0); put(im, 'st_bolt-0', BOLT, 10); put(im, 'st_storm_sea', 0, 190); put(im, 'st_swell_far', -60, 176); put(im, 'st_swell', -110, 160); put(im, vessel(1), 300, 214, turn=11); put(im, 'st_swell_near', -80, 228); [put(im, 'st_rain', x, y) for x in (0, 320) for y in (0, 180)]
        if n == 'dark':
            put(im, 'st_storm', 0, 0); put(im, 'st_storm_sea', 0, 190); put(im, 'st_swell_far', -60, 176); put(im, 'st_swell', 60, 160); put(im, vessel(1), 300, 234, turn=-6); put(im, 'st_swell_near', -180, 228); [put(im, 'st_rain', x, y) for x in (0, 320) for y in (0, 180)]
        if n == 'dusk':
            put(im, 'st_dusk', 0, 0); put(im, ship('small', -1), 246, 206, 1 / 3, alpha=.7); put(im, 'st_fog0', 240, 196, alpha=.4); put(im, ship('big', -1), 470, 262, 4 / 3); put(im, vessel(1), 120, 268, 2 / 3); put(im, 'st_dusk_near', -100, 262); put(im, 'st_fog2', 60, 300, alpha=.5)
        if n == 'room':
            small_ = Image.new('RGBA', (320, 180)); put(small_, 'st_room', 0, 0); put(small_, 'st_bed', 14, 150); put(small_, 'hero_HR000-0', 56, 112); put(small_, 'st_bandage', 56, 83); put(small_, 'st_quilt', 40, 152); put(small_, 'st_crate_in', 188, 122); [put(small_, k, x, y) for k, x, y in (('i_sea_squid', 176, 119), ('i_sea_dragon', 200, 118), ('i_sea_jelly', 188, 122))]; put(small_, 'st_crate', 188, 152); put(small_, 'npc_noland-0', 246, 152); put(small_, 'st_lamp', 286, 150); im = small_.resize((W, H), Image.NEAREST)
        if n == 'crest':
            put(im, 'st_eve', 0, 0); put(im, 'st_beam', 113, 78, turn=14, alpha=.4); put(im, 'st_isle_eve', 96, 196); put(im, 'ink_l_run-2', 460, 160, 2 / 3); put(im, 'st_wave', 452, 262); im.paste(world.eve.crop((0, 262, W, H)), (0, 262)); put(im, 'st_belt-0', 452, 262); put(im, vessel(1), 176, 246); put(im, 'st_eve_near', -90, 268)
        if n == 'eve':
            put(im, 'st_eve', 0, 0); world.eve = parts['st_eve'][0]; put(im, 'st_isle_eve', 96, 196); put(im, vessel(1), 170, 250); put(im, 'st_ring-1', 486, 272, 4 / 3); put(im, 'ink_l-0', 486, 272, 5 / 3); put(im, 'st_eve_near', -90, 268)
        d = ImageDraw.Draw(im); d.rectangle((0, 0, W, 24), fill=(5, 8, 15)); d.rectangle((0, 316, W, 360), fill=(5, 8, 15)); out.append(im)
    out = [im for im in out if im.getextrema()[0][1] > 20]; big = Image.new('RGB', (W * 2, H * 2 * len(out))); [big.paste(im.convert('RGB').resize((W * 2, H * 2), Image.NEAREST), (0, i * H * 2)) for i, im in enumerate(out)]; big.save(os.path.join(os.environ['S'], 'r7c/tales_look.png')); print(big.size)


if __name__ == '__main__':
    which = [a for a in sys.argv[1:] if a in ALL] or list(ALL)
    for n in which: ALL[n]()
    if 'look' in sys.argv: look(which + ['dark'] * ('storm' in which) + ['crest'] * ('eve' in which))
    else: longblue.pack(longblue.crop(parts), 'LongBlueTales', 2048)
