"""Shop interiors, the house, the barn and things lying on the ground."""
from kit import *
from buildings import siding, icon, medallion, tiles, ROOFS
from tudor import stall, nameboard, window
import kit


def cabinet(name, sym, back='d0965d', n=6):
    """Display shelf stocked with the shop's own goods."""
    begin(56, 56); b(1, 4, 54, 48, ink); b(2, 5, 52, 46, oak); b(2, 5, 52, 2, hi); b(5, 9, 46, 38, dark(back, .45))
    for y in (26, 45): b(3, y, 50, 4, ink); b(4, y, 48, 3, 'd0965d'); b(4, y, 48, 1, hi)
    for i in range(3):
        for j in range(2): icon(sym, 13 + i * 15, 18 + j * 19)
    b(1, 1, 54, 4, ink); b(2, 2, 52, 2, hi); shade(28, 52, 27, 3); keep(name, 28, 53)


def shop_inside():
    # wall pieces: 48 wide, repeat sideways
    for name, paper, stripe, rail in (('wall_shop', 'e8cf9f', 'dcbf8a', wood), ('wall_home', 'c9dcc4', 'b9cfb4', wood), ('wall_barn', 'b8463f', '9a3936', '6d2a2a')):
        begin(48, 60); b(0, 0, 48, 60, paper)
        for x in range(0, 48, 8): b(x, 0, 3, 60, stripe)
        b(0, 0, 48, 5, ink); b(0, 1, 48, 3, rail); b(0, 1, 48, 1, hi)
        b(0, 38, 48, 22, ink); b(0, 39, 48, 20, rail)
        for x in range(0, 48, 12): b(x + 1, 41, 10, 15, oak); b(x + 1, 41, 10, 1, hi); b(x + 1, 41, 1, 15, hi); b(x + 10, 42, 1, 14, dark(oak))
        b(0, 38, 48, 2, hi); keep(name, 0, 0, tile=True)
    begin(24, 24); b(0, 0, 24, 24, '5b3a2c'); b(0, 0, 24, 2, '8a5a40'); b(0, 22, 24, 2, '3a2620')
    for i in range(5): b(R(0, 16), R(4, 20), R(4, 8), 1, '6d4735')
    keep('t_beam', 0, 0, tile=True)
    begin(108, 40); b(1, 8, 106, 28, ink); siding(2, 9, 104, 26, 'plank'); b(0, 3, 108, 9, ink); b(1, 4, 106, 6, 'd8a56a'); b(1, 4, 106, 2, 'f6d79a')
    for x in (6, 98): b(x, 12, 4, 23, wood); b(x + 1, 12, 1, 23, hi)
    b(12, -4, 14, 10, ink); b(13, 0, 12, 6, 'be5046'); b(14, 1, 5, 3, 'cfeef2'); pot(94, 5, 'ff9db0'); o(50, 4, 6, 2, hi); shade(54, 36, 53, 3); keep('counter', 54, 37)
    begin(96, 60); kit.d.rounded_rectangle((0, 0, 95, 59), radius=4, fill=c(ink)); kit.d.rounded_rectangle((1, 1, 94, 58), radius=4, fill=c('a63c3c')); kit.d.rounded_rectangle((5, 5, 90, 54), radius=3, fill=c(hi)); kit.d.rounded_rectangle((7, 7, 88, 52), radius=3, fill=c('8e2f38'))
    for x in range(14, 86, 12): poly([(x, 30), (x + 5, 22), (x + 10, 30), (x + 5, 38)], 'd8a56a'); poly([(x + 2, 30), (x + 5, 25), (x + 8, 30), (x + 5, 35)], 'a63c3c')
    keep('rug', 48, 30, tile=False)
    begin(60, 34); b(0, 0, 60, 34, ink); b(2, 2, 56, 30, '6a4a35'); b(4, 4, 52, 26, '8d6448')
    for x in range(6, 56, 4): b(x, 5, 1, 24, '7a553d')
    board(30, 13, 'EXIT', '24485a', pad=3); keep('exit_mat', 30, 17)
    for sym in ('seed', 'cow', 'log', 'hammer', 'heart', 'potion', 'cake', 'orb', 'paw', 'sofa', 'beer', 'fish', 'orange', 'koi', 'coin'): cabinet('shelf_' + sym, sym)
    # house furniture
    begin(44, 62); b(1, 4, 42, 54, ink); b(2, 5, 40, 52, oak); b(2, 5, 40, 8, wood); b(4, 6, 36, 2, hi); b(5, 13, 34, 42, '5d8fba'); b(5, 13, 34, 13, 'f3ecd9'); b(9, 15, 26, 9, 'ffffff'); b(9, 22, 26, 2, 'd5dbe2'); b(5, 27, 34, 4, '9fc3e0')
    for y in range(34, 54, 7):
        for x in range(9 + (y % 2) * 4, 36, 9): o(x, y, 2, 2, 'ffd24d'); b(x, y - 1, 1, 1, cream)
    shade(22, 57, 21, 3); keep('bed', 22, 59)
    begin(44, 62); b(2, 4, 40, 54, ink); b(3, 5, 38, 52, 'a8672f'); b(1, 1, 42, 5, ink); b(2, 2, 40, 3, hi); b(21, 6, 2, 49, ink)
    for x in (6, 25): b(x, 10, 13, 26, wood); b(x + 1, 11, 11, 24, 'c98d56'); b(x + 1, 11, 11, 1, hi); b(x, 40, 13, 13, wood); b(x + 1, 41, 11, 11, 'c98d56')
    b(18, 32, 2, 4, 'ffd24d'); b(24, 32, 2, 4, 'ffd24d'); shade(22, 57, 21, 3); keep('wardrobe', 22, 59)
    begin(34, 44); b(3, 14, 28, 26, ink); b(4, 15, 26, 24, oak); b(4, 15, 26, 2, hi); b(7, 19, 20, 8, wood); b(8, 20, 18, 6, 'c98d56'); b(7, 29, 20, 8, wood); b(8, 30, 18, 6, 'c98d56'); o(17, 23, 1, 1, 'ffd24d'); o(17, 33, 1, 1, 'ffd24d'); pot(17, 14, 'ff9db0'); shade(17, 40, 15, 2); keep('furniture', 17, 41)
    begin(26, 48); b(12, 18, 3, 26, ink); b(12, 18, 1, 25, hi); b(6, 42, 15, 4, ink); b(7, 43, 13, 2, oak); poly([(8, 3), (18, 3), (24, 20), (2, 20)], ink); poly([(9, 5), (17, 5), (22, 18), (4, 18)], 'ffca52'); poly([(11, 6), (14, 6), (14, 17), (8, 17)], 'fff3b0'); keep('floor_lamp', 13, 46)


def pickups():
    def mushroom(name, cap, dots, face=False):
        begin(20, 22); b(7, 11, 7, 9, ink); b(8, 11, 5, 8, 'fff0d8'); o(10, 9, 8, 6, ink); o(10, 9, 7, 5, cap); o(8, 7, 3, 2, light(cap)); b(3, 11, 15, 2, dark(cap))
        for x, y in [(6, 8), (11, 6), (14, 10)]: o(x, y, 1.4, 1.2, dots)
        if face: b(8, 14, 1, 2, ink); b(12, 14, 1, 2, ink); b(9, 17, 3, 1, ink)
        shade(10, 20, 7, 1); keep(name, 10, 20)
    mushroom('p_mush_brown', 'a8672f', 'e5c79a'); mushroom('p_mush_red', 'd9483f', 'ffffff'); mushroom('p_mush_gold', 'f4c23f', 'fff8d0'); mushroom('p_mush_poison', '7b3fae', 'c4f05a', True)
    for name, col in (('p_fish_ice', '9be0f5'), ('p_fish', '4f8fd0')):
        begin(28, 18); poly([(1, 2), (1, 15), (9, 8)], ink); poly([(2, 5), (2, 12), (8, 8)], dark(col, .2)); o(16, 8, 10, 6, ink); o(16, 8, 9, 5, col); o(15, 10, 7, 2, 'f3fbff'); b(21, 6, 2, 2, ink); keep(name, 14, 15)
    begin(22, 26)
    for x, h, w in [(6, 13, 4), (15, 11, 3.6), (11, 21, 4.6)]: poly([(x - w - 1, 24), (x - w - 1, 26 - h), (x, 24 - h), (x + w + 1, 26 - h), (x + w + 1, 24)], ink); poly([(x - w, 23), (x - w, 26 - h), (x, 25 - h), (x + w, 26 - h), (x + w, 23)], '8fdcf5'); b(x - w + 1, 27 - h, 2, h - 5, 'e8fbff')
    keep('p_crystal', 11, 24)
    begin(22, 20); poly([(11, 1), (20, 9), (16, 18), (6, 18), (2, 9)], ink); poly([(11, 3), (18, 9), (15, 16), (7, 16), (4, 9)], 'f7dcc4')
    for x in (6, 9, 13, 16): l([(11, 16), (x, 6)], 'e0a58c')
    keep('p_shell', 11, 18)
    begin(24, 24); pts = [(12 + (11 if i % 2 == 0 else 5) * math.sin(i * math.pi / 5), 12 - (11 if i % 2 == 0 else 5) * math.cos(i * math.pi / 5)) for i in range(10)]; poly(pts, ink)
    poly([(12 + (x - 12) * .8, 12 + (y - 12) * .8) for x, y in pts], 'f08a3e'); o(12, 12, 2, 2, 'ffcf8a')
    for i in range(5): t = i * 2 * math.pi / 5; o(12 + 6 * math.sin(t), 12 - 6 * math.cos(t), 1, 1, 'ffcf8a')
    keep('p_starfish', 12, 22)
    begin(24, 22); o(12, 14, 10, 6, ink); o(12, 14, 9, 5, 'c98d56')
    for x in range(4, 21, 3): b(x, 11, 1, 7, '8d5838')
    for x, cl in [(8, 'fff6e6'), (12, 'ffe9c9'), (16, 'fff6e6')]: o(x, 9, 3, 4, ink); o(x, 9, 2, 3, cl)
    kit.d.arc((3, 0, 21, 22), 180, 360, fill='#' + wood, width=2); keep('p_basket', 12, 20)
    begin(30, 24); b(1, 3, 28, 19, ink); b(2, 4, 26, 17, 'fff4dc'); b(2, 4, 26, 1, 'ffffff')
    for y in (8, 11, 14): b(5, y, 18, 1, '8d7a68')
    o(23, 17, 3, 3, 'd9383f'); keep('p_note', 15, 22)
    begin(64, 66); stall(5, 61, 54, '5d4a98', ['b79bea', '6fd0e8', 'ffd24d', 'ff9db0'], 40); [icon(k, x, 33) for x, k in ((18, 'orb'), (32, 'potion'), (46, 'coin'))]; lantern(8, 34); lantern(56, 34); nameboard(32, 49, 'NIGHT', face='2c2050'); shade(32, 61, 30, 3); keep('night_stall', 32, 63)


STRAW = ['5a3a18', '8a5c24', 'b98634', 'dcb050', 'f4d880']


def straw(x0, x1, y0, y1, n):
    for _ in range(n): x, y = R(x0, x1), R(y0, y1); l([(x, y), (x + R(-4, 4), y + R(-2, 2))], pick(STRAW[1:]))


def produce():
    """What each animal gives, as it lies ready in the barn, and the bubble that tells so over the pen."""
    begin(34, 26); o(17, 22, 15, 3, '2a1c20'); o(17, 17, 15, 7, STRAW[0]); o(17, 16, 14, 6, STRAW[2]); o(17, 14, 10, 4, STRAW[0]); straw(5, 29, 13, 21, 46)      # a nest of eggs
    for x, y, co in ((12, 12, 'f2d2ac'), (22, 12, 'fff4e2'), (17, 14, 'ffe6c8')): o(x, y, 4, 5, '6a4636'); o(x, y, 3, 4, dark(co, .82)); o(x - .5, y - .6, 2.4, 3.2, co); b(x - 2, y - 3, 1, 2, 'ffffff')
    straw(6, 28, 18, 21, 16); keep('p_ChickenEgg', 17, 22)
    begin(36, 34); o(18, 30, 15, 3, '2a1c20')                                                                                                                # a churn and a full bottle
    for i, (w, y0, y1) in enumerate(((7, 11, 29), (5, 6, 11))): b(13 - w, y0, w * 2, y1 - y0, '2c3440'); [b(13 - w + 1 + x, y0 + (0 if i else 1), 1, y1 - y0 - (0 if i else 2), ['6d7a88', 'a8b6c2', 'e4eef4', 'c2ced8', '9aa8b4', '7c8a96', '5c6874'][min(6, x * 7 // (w * 2 - 2))]) for x in range(w * 2 - 2)]
    b(7, 4, 12, 3, '2c3440'); b(8, 4, 10, 2, 'd8e2ea'); b(6, 17, 14, 1, '4c5864'); b(6, 25, 14, 1, '4c5864'); l([(5, 14), (3, 18), (5, 22)], '2c3440', 2); l([(21, 14), (23, 18), (21, 22)], '2c3440', 2)
    b(24, 14, 9, 16, '3a4a62'); b(26, 9, 5, 6, '3a4a62'); b(25, 16, 7, 13, 'eef4fa'); b(27, 11, 3, 5, 'eef4fa'); b(25, 16, 2, 13, 'ffffff'); b(31, 17, 1, 12, 'b8c8dc'); b(26, 8, 5, 3, '3f86c0'); b(26, 8, 5, 1, '8cc4ee'); b(25, 20, 7, 5, '6cb0e8'); b(27, 21, 3, 3, 'ffffff'); keep('p_Milk', 18, 30)
    begin(38, 32); o(19, 28, 16, 3, '2a1c20')                                                                                                                # a jar with a dipper, and a piece of comb
    poly([(20, 14), (31, 11), (36, 17), (34, 26), (22, 28)], '6a3410'); poly([(21, 15), (31, 12), (35, 17), (33, 25), (23, 27)], 'e09a24'); [(o(x, y, 2, 1.8, '8a4a10'), o(x, y - .4, 1.3, 1.1, 'ffd860')) for x, y in ((25, 17), (30, 15), (28, 20), (33, 18), (25, 23), (31, 23))]
    b(4, 12, 17, 17, '6a3410'); b(3, 14, 19, 13, '6a3410'); b(5, 13, 15, 15, 'e8a020'); b(4, 15, 17, 11, 'e8a020'); b(5, 14, 4, 12, 'ffd860'); b(6, 15, 1, 8, 'fff6c8'); b(17, 15, 3, 11, 'b8700e'); b(8, 18, 9, 6, 'fff0c8'); b(11, 19, 3, 4, 'e08a10')
    b(5, 7, 15, 6, '4a2416'); b(6, 8, 13, 4, 'c8463c'); b(6, 8, 13, 1, 'f08a70'); [b(x, 9, 1, 3, '8a2a2c') for x in (9, 13, 17)]; l([(17, 7), (23, 1)], '5c2c1e', 2); o(24, 2, 2, 2, 'dca052'); keep('p_Honey', 19, 28)
    begin(38, 30); o(19, 26, 17, 3, '2a1c20'); b(2, 19, 34, 7, '3a1c14'); b(3, 20, 32, 5, '9a5630'); b(3, 20, 32, 1, 'dca052'); [b(x, 21, 1, 4, '5c2c1e') for x in (11, 19, 27)]                       # bacon and a ham on a board
    o(13, 13, 10, 8, '5a1e2a'); o(13, 13, 9, 7, 'c85a62'); o(12, 12, 7, 5, 'ee8e92'); o(12, 11, 4, 3, 'fbb8b4'); o(14, 14, 2.6, 2.2, 'fff0dc'); o(14, 14, 1.2, 1, 'c8a890'); l([(4, 13), (6, 18), (12, 21)], 'fff0dc', 2)
    for i in range(4): x = 22 + i * 3; b(x, 8 - i % 2, 4, 13, '5a1e2a'); b(x, 9 - i % 2, 3, 11, ['e8787c', 'fff0dc', 'd8606a', 'ffd8c8'][i]); b(x + 1, 9 - i % 2, 1, 11, ['fbb8b4', 'f0b0a4', 'f49a98', 'e8787c'][i])
    keep('p_Pork', 19, 26)
    begin(34, 38); poly([(12, 30), (17, 37), (22, 30)], ink); o(17, 16, 16, 15, ink); o(17, 16, 15, 14, 'c9a878'); o(17, 15.5, 14.4, 13.4, 'fff4dc'); poly([(13, 28), (17, 35), (21, 28)], 'fff4dc'); o(13, 9, 6, 4, 'ffffff'); keep('p_ready', 17, 37)


def make_indoors():
    produce()
    shop_inside(); pickups()
