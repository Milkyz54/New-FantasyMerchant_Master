"""Weather: drops, splashes, flakes and leaves for the atlas, and the big sheets of fog, cloud shadow and sunbeams (python3 sky.py)."""
from kit import *
import kit, os, sys


def make_weather():
    for name, run in (('w_rain', 0), ('w_rainslant', 3), ('w_rainblown', 7)):
        begin(11, 21); px = kit.im.load()
        for y in range(20): x = 1 + round(run * y / 19); px[x, y] = (186, 216, 242, 30 + y * 10); (y > 13) and px.__setitem__((x + 1, y), (232, 245, 255, 150))
        keep(name, 1 + run, 20)
    for f, (w, h) in enumerate(((3, 3), (5, 5), (7, 3))):
        begin(16, 10); o(8, 7, w, max(1, w // 3), 'a8d4ee60')
        for dx, dy in ((-w, -h + 1), (w, -h + 1), (0, -h), (-w // 2, -h - 1 + f), (w // 2, -h + f)): b(8 + dx, 7 + dy, 1, 1, 'e6f6ffd0' if f < 2 else 'c2e2f490')
        if f == 0: b(8, 5, 1, 2, 'f4fcff')
        keep(f'w_splash-{f}', 8, 7)
    begin(3, 3); b(0, 0, 2, 2, 'ffffff'); keep('w_flake0', 1, 1)
    begin(5, 5); b(1, 0, 1, 3, 'eef6ff'); b(0, 1, 3, 1, 'eef6ff'); b(1, 1, 1, 1, 'ffffff'); keep('w_flake1', 2, 2)
    begin(7, 7); b(3, 0, 1, 7, 'e4f0ff'); b(0, 3, 7, 1, 'e4f0ff'); [b(x, y, 1, 1, 'ffffff') for x, y in ((1, 1), (5, 1), (1, 5), (5, 5), (3, 3), (2, 2), (4, 2), (2, 4), (4, 4))]; keep('w_flake2', 3, 3)
    for i, (dk, md, lt) in enumerate((('7a2a14', 'd0641e', 'f4a83c'), ('6a4a10', 'd8a22c', 'fae070'), ('2c4a1c', '6c9a34', 'b4d460'))):
        for f in range(2):
            begin(9, 9)
            if f == 0: poly([(1, 5), (3, 2), (7, 1), (6, 5), (3, 7)], md); l([(1, 6), (6, 2)], dk); b(4, 2, 2, 1, lt)
            else: poly([(1, 3), (5, 2), (7, 5), (5, 6), (2, 5)], md); l([(1, 3), (6, 5)], dk); b(3, 3, 2, 1, lt)
            keep(f'w_leaf{i}-{f}', 4, 4)


def sheets():
    BAYER = [[(v + .5) / 16 for v in q] for q in ([0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5])]
    def field(w, h, layers, seed):
        out = [0.0] * (w * h)
        for cx, cy, weight in layers:
            rr = random.Random(seed + cx * 7 + cy); v = [[rr.uniform(-1, 1) for _ in range(cx)] for _ in range(cy)]
            im = Image.new('F', (cx + 4, cy + 4)); im.putdata([v[(y - 2) % cy][(x - 2) % cx] for y in range(cy + 4) for x in range(cx + 4)])
            for i, q in enumerate(im.resize((w, h), Image.BICUBIC, box=(2, 2, cx + 2, cy + 2)).getdata()): out[i] += q * weight
        return out
    def sheet(name, w, h, vals, steps):
        im = Image.new('RGBA', (w, h)); im.putdata([(255, 255, 255, int(255 * min(steps, int(max(0, min(1, v)) * steps + BAYER[i // w % 4][i % w % 4])) / steps)) for i, v in enumerate(vals)])
        im.save(os.path.join(kit.OUT, name + '.png'), optimize=True); print(name, im.size)
    sheet('Fog', 480, 240, [.42 + v * .75 for v in field(480, 240, ((4, 3, 1), (9, 7, .5), (22, 20, .22)), 3)], 7)
    sheet('Clouds', 640, 480, [(v - .12) * 2.6 for v in field(640, 480, ((4, 3, 1), (9, 8, .35), (26, 22, .10)), 9)], 4)
    w, h = 640, 440; vals = []                                                        # sunbeams from the top left corner
    for y in range(h):
        for x in range(w):
            ax, ay = x + 90, y + 170; turn = math.atan2(ay, ax); far = math.hypot(ax, ay) / 760; v = 0
            for mid, wide, power in ((.50, .030, .55), (.62, .055, .9), (.76, .026, .5), (.88, .060, .8), (1.06, .034, .55), (1.20, .05, .4)): v += power * max(0, 1 - abs(turn - mid) / wide) ** .8
            vals.append(max(0, min(1, v * max(0, 1 - far) ** 1.1)))
    sheet('Rays', w, h, vals, 9)


if __name__ == '__main__': sheets()
