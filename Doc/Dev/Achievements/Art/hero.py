"""The player's merchant as he looks at the start of a new game: the same figure, layer for layer, as in Doc/Dev/PixelArt/merchant.py, and his portrait."""
import os
from PIL import Image
import studio
import finish, folk, kit, merchant
from folk import H, W, figure


def figure_(pose='stand', step=0):
    """Stands, runs (step 0 to 7) or is seen from behind."""
    p = {'stand': 0, 'run': folk.WALK + step, 'away': folk.AWAY}[pose]; skin, hair, shirt, trousers = merchant.SKINS[0], merchant.HAIRS[0], merchant.SHIRTS[0], merchant.TROUSERS[0]; out = Image.new('RGBA', (W, H))
    def layer(draw): kit.begin(W, H); draw(); out.alpha_composite(finish.finish(kit.im, 'hero').convert('RGBA'))
    sink = -1 if pose == 'run' and step % 4 == 1 else 0
    if pose != 'away': layer(lambda: folk.back_hair('short', hair, sink, 0))
    layer(lambda: figure('merchant', skin, hair, 'bald', '3f9a5e', shirt, trousers, '5c3422', 'jacket', 'e8b040', scarf='c8463c', carry='purse', back='pack', shirt='efe2c4', only=(p,), build='him'))
    layer(lambda: folk.crown('short', hair, 0, 0) if pose == 'away' else folk.front_hair('short', hair, sink)); return out


def portrait(): return Image.open(os.path.join(studio.SHEETS, 'Tales', 'who_merchant.png')).convert('RGBA')


if __name__ == '__main__':
    import sys
    L = [figure_(), figure_('run', 0), figure_('run', 1), figure_('run', 2), figure_('run', 3), figure_('run', 4), figure_('run', 6), figure_('away'), portrait()]; o = Image.new('RGB', (sum(i.width for i in L) * 5, 600), (92, 104, 112)); x = 0
    for i in L: i = i.resize((i.width * 5, i.height * 5), 0); o.paste(i, (x, 0), i); x += i.width
    o.save(sys.argv[1]); print(o.size, [i.size for i in L])
