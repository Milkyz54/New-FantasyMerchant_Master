"""The 22 kinds of house furniture, eight colours each: furn_<first part of the item id>_<01..08>."""
from kit import *
import kit

TONES = ['be5046', '237e7d', 'd88630', '668349', 'a85879', '725998', '4777a5', '6b6470']
WOODS = ['b86a39', '8d5838', 'd0965d', '6d4534', 'a8672f', 'c98d56', '7a4a35', 'd8ac7a']


def box(x, y, w, h, col, top=None):
    b(x, y, w, h, ink); b(x + 1, y + 1, w - 2, h - 2, col); b(x + 1, y + 1, w - 2, 1, light(col, .35)); b(x + w - 3, y + 2, 2, h - 3, dark(col, .2))
    if top: b(x, y, w, 5, ink); b(x + 1, y + 1, w - 2, 3, top); b(x + 1, y + 1, w - 2, 1, light(top, .4))


def make_furniture():
    for v in range(8):
        t = TONES[v]; w = WOODS[v]; n = f'_{v + 1:02d}'
        def done(kind, x, y, tile=False): keep('furn_' + kind + n, x, y, tile)
        begin(24, 24); b(0, 0, 24, 24, w)
        for y in (0, 6, 12, 18): b(0, y, 24, 1, light(w, .25)); b(0, y + 5, 24, 1, dark(w, .3)); b((y * 7) % 20 + 2, y, 1, 6, dark(w, .3))
        done('FLOOR', 12, 12, True)
        begin(24, 24); b(0, 0, 24, 24, light(t, .55))
        for x in range(0, 24, 6): b(x, 0, 2, 24, light(t, .35)); o(x + 4, 6 + x % 12, 1, 1, t); o(x + 4, 18 - x % 12, 1, 1, t)
        done('WALL', 12, 12, True)
        begin(30, 46); box(1, 2, 28, 42, w); b(4, 9, 22, 32, light(t, .1)); b(4, 9, 22, 11, cream); b(7, 11, 16, 6, 'ffffff'); b(4, 20, 22, 3, light(t, .5)); o(15, 30, 4, 4, light(t, .35)); shade(15, 43, 14, 2); done('BED', 15, 44)
        begin(48, 32); box(5, 2, 38, 18, t); box(1, 9, 8, 19, dark(t, .1)); box(39, 9, 8, 19, dark(t, .1)); box(8, 15, 32, 13, light(t, .12)); b(24, 16, 1, 9, dark(t, .3)); b(5, 28, 3, 2, wood); b(40, 28, 3, 2, wood); shade(24, 29, 22, 2); done('SOFA', 24, 30)
        begin(30, 32); box(2, 2, 26, 26, w); b(5, 5, 20, 20, '9bdcf0'); b(5, 5, 20, 8, 'c9f1fb'); b(14, 4, 2, 22, w); b(4, 14, 22, 2, w); b(3, 3, 5, 20, light(t, .2)); b(22, 3, 5, 20, light(t, .2)); b(0, 27, 30, 4, ink); b(1, 28, 28, 2, hi); done('WIN', 15, 31)
        begin(36, 30); box(1, 1, 34, 22, '3a3546'); b(4, 4, 28, 16, '1f2a44'); b(4, 4, 28, 8, light(t, .1)); o(24, 9, 4, 3, hi); b(4, 13, 28, 7, dark(t, .3)); b(12, 23, 12, 3, ink); b(8, 26, 20, 3, ink); done('TV', 18, 29)
        begin(40, 24); box(1, 3, 38, 18, w, light(w, .2)); b(5, 11, 13, 7, dark(w, .35)); b(22, 11, 13, 7, dark(w, .35)); b(11, 14, 2, 1, t); b(28, 14, 2, 1, t); shade(20, 21, 19, 2); done('TVTABLE', 20, 22)
        begin(28, 34); b(13, 0, 2, 12, ink); poly([(8, 10), (20, 10), (26, 24), (2, 24)], ink); poly([(9, 11), (19, 11), (24, 23), (4, 23)], t); b(4, 21, 20, 2, light(t, .5)); o(14, 26, 5, 4, 'fff3b0'); done('CLAMP', 14, 32)
        begin(20, 26); poly([(5, 1), (15, 1), (19, 12), (1, 12)], ink); poly([(6, 2), (14, 2), (17, 11), (3, 11)], t); b(4, 9, 12, 2, 'fff3b0'); b(9, 12, 2, 8, ink); o(10, 21, 6, 3, ink); o(10, 20, 5, 2, w); done('DLAMP', 10, 24)
        begin(26, 50); b(12, 18, 3, 28, ink); b(12, 18, 1, 27, light(w)); b(5, 44, 17, 4, ink); b(6, 45, 15, 2, w); poly([(8, 3), (18, 3), (24, 20), (2, 20)], ink); poly([(9, 5), (17, 5), (22, 18), (4, 18)], light(t, .35)); b(4, 16, 18, 2, 'fff3b0'); done('FLAMP', 13, 48)
        begin(28, 48); box(1, 1, 26, 44, light(t, .45)); b(2, 17, 24, 1, ink); b(21, 7, 2, 7, ink); b(21, 22, 2, 9, ink); b(5, 23, 9, 7, cream); b(6, 24, 3, 1, 'be5046'); shade(14, 45, 13, 2); done('FRIDGE', 14, 46)
        begin(48, 34); box(1, 6, 46, 26, w, 'c6ccd0'); b(18, 7, 12, 3, '6a7184'); b(23, 1, 2, 7, 'a8b0c0'); b(23, 1, 6, 2, 'a8b0c0')
        for x in (4, 18, 32): b(x, 15, 11, 14, dark(w, .25)); b(x + 1, 16, 9, 12, light(t, .15)); b(x + 8, 20, 1, 4, hi)
        shade(24, 31, 23, 2); done('KITCHEN', 24, 32)
        begin(48, 34); b(5, 14, 5, 18, ink); b(38, 14, 5, 18, ink); b(6, 14, 3, 17, w); b(39, 14, 3, 17, w); kit.d.rounded_rectangle((0, 3, 47, 19), radius=4, fill=c(ink)); kit.d.rounded_rectangle((1, 4, 46, 16), radius=4, fill=c(light(w, .15))); b(13, 4, 22, 13, t); b(13, 4, 22, 1, light(t, .4)); o(24, 9, 5, 3, cream); o(24, 8, 2, 2, 'be5046'); shade(24, 31, 20, 2); done('DTABLE', 24, 32)
        begin(22, 36); box(3, 2, 16, 18, w); b(6, 5, 10, 12, t); box(2, 18, 18, 7, light(t, .15)); b(3, 25, 3, 9, ink); b(16, 25, 3, 9, ink); shade(11, 33, 9, 2); done('DCHAIR', 11, 34)
        begin(32, 38); box(1, 4, 30, 32, light(t, .35), '6a7184'); b(5, 16, 22, 14, ink); b(6, 17, 20, 12, '3a2f3a'); o(16, 25, 7, 3, 'e2762a'); b(5, 14, 22, 1, 'c6ccd0')
        for x in (6, 12, 18, 24): o(x, 11, 1, 1, ink)
        shade(16, 35, 15, 2); done('OVEN', 16, 36)
        begin(30, 36); box(1, 2, 28, 32, 'e8eaec', light(t, .3)); o(15, 20, 10, 10, ink); o(15, 20, 9, 9, 'a8b0c0'); o(15, 20, 6, 6, '4fb2dc'); b(11, 17, 5, 1, 'd4f2ff'); o(24, 9, 1, 1, t); shade(15, 33, 14, 2); done('WASH', 15, 34)
        begin(36, 50); box(1, 1, 34, 46, w)
        for j, y in enumerate((5, 18, 31)):
            b(4, y, 28, 12, dark(w, .45)); x = 5
            for i in range(7): h = 7 + (i * 5 + v + j) % 4; b(x, y + 12 - h, 3, h, TONES[(i + v + j) % 8]); b(x, y + 13 - h, 3, 1, hi); x += 4 if i != 3 else 3
        shade(18, 47, 17, 2); done('SHELF', 18, 48)
        begin(36, 54); b(15, 42, 6, 9, wood)
        for y, ww in ((4, 9), (15, 13), (27, 16)): poly([(18, y - 4), (18 + ww + 1, y + 16), (18 - ww - 1, y + 16)], ink); poly([(18, y - 1), (18 + ww - 1, y + 14), (18 - ww + 1, y + 14)], '2f7a4a'); poly([(17, y + 1), (18, y + 13), (18 - ww + 3, y + 13)], '4b9a5b')
        for i, (x, y) in enumerate([(15, 14), (21, 17), (11, 27), (18, 25), (25, 29), (8, 40), (16, 38), (23, 41), (28, 39)]): o(x, y, 1.5, 1.5, TONES[(v + i) % 7]); b(x - 1, y - 1, 1, 1, 'ffffff')
        poly([(18, 0), (20, 4), (18, 7), (16, 4)], 'ffd24d'); b(8, 50, 20, 3, t); shade(18, 51, 14, 2); done('XMAS', 18, 52)
        begin(18, 32); [l([(9, 16), (x, y)], '4b8b3b') for x, y in ((4, 6), (9, 3), (14, 7))]
        for x, y in ((4, 6), (9, 3), (14, 7)): o(x, y, 3, 3, ink); o(x, y, 2, 2, light(TONES[(v + 4) % 8], .25)); b(x, y, 1, 1, hi)
        o(9, 23, 6, 7, ink); o(9, 23, 5, 6, t); b(6, 15, 7, 3, ink); b(7, 15, 5, 2, light(t, .3)); b(6, 20, 2, 5, light(t, .5)); done('VASE', 9, 30)
        begin(26, 38)
        for a in range(7): x = 13 + (a - 3) * 3.6; y = 5 + abs(a - 3) * 3; l([(13, 25), (x, y)], '2f6540', 3); l([(13, 24), (x, y)], ['4b8b3b', '6cb04a', '3f9a6a'][a % 3], 1); o(x, y, 2, 3, ['4b8b3b', '6cb04a', '3f9a6a'][(a + v) % 3])
        b(6, 23, 14, 5, ink); b(7, 24, 12, 3, light(t, .2)); poly([(7, 27), (19, 27), (17, 36), (9, 36)], ink); poly([(8, 28), (18, 28), (16, 35), (10, 35)], t); shade(13, 36, 9, 1); done('PLANT', 13, 36)
        begin(34, 50); box(1, 3, 32, 44, w); b(16, 5, 2, 41, ink); b(0, 1, 34, 5, ink); b(1, 2, 32, 3, light(w, .35)); b(4, 9, 10, 32, light(t, .1)); b(20, 9, 10, 32, light(t, .1)); b(4, 9, 10, 1, cream); b(20, 9, 10, 1, cream); b(13, 25, 2, 4, 'ffd24d'); b(19, 25, 2, 4, 'ffd24d'); shade(17, 47, 16, 2); done('WARD', 17, 48)
        begin(26, 44); s = mix('c3bdb2', t, .25); box(3, 32, 20, 10, '8d8790'); o(13, 8, 6, 6, ink); o(13, 8, 5, 5, s); poly([(7, 32), (8, 15), (18, 15), (19, 32)], ink); poly([(8, 32), (9, 16), (17, 16), (18, 32)], s); b(9, 16, 3, 15, light(s, .35)); l([(17, 18), (22, 8)], ink, 3); l([(17, 18), (22, 8)], s); o(22, 7, 2, 2, 'ffd24d'); shade(13, 41, 11, 2); done('STAT', 13, 42)
        begin(48, 20); l([(1, 3), (12, 10), (24, 12), (36, 10), (47, 3)], ink, 1)
        for i, (x, y) in enumerate(((4, 6), (12, 11), (20, 13), (28, 13), (36, 11), (44, 6))): o(x, y + 2, 2.6, 3, ink); o(x, y + 2, 1.6, 2, light(TONES[(i + v) % 7], .3)); b(x - 1, y + 1, 1, 1, 'ffffff')
        done('FEST', 24, 18)
