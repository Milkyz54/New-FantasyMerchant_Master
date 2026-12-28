"""Draw independent outfit frames with the game's figure rig. Run with Pillow from this folder."""
from pathlib import Path
import uuid
import kit, folk, finish
from PIL import Image

# Rows match HeroOutfit.Head. Each hat has a second row with spectacles.
HATS = [None, ('straw', 'b13145'), ('helm', '567386'), ('cap', '985637'),
        ('witch', '56349d'), ('helm', 'b2233d'), ('helm', 'f3e7bc'),
        ('hood', '322638'), ('horns', '5a3449')]
front, back, figure = folk.headgear, folk.headgear_behind, folk.figure
poses = ['-0','-1','-2','_hurt','_down'] + [
    f'_{action}-{i}' for action, count in [('work',len(folk.WORK)), ('walk',8), ('back',9), ('sit',3)] for i in range(count)]

def glasses(dy):
    for x,w in ((11,7),(19,6)):
        for y in (20,26): folk.dot(x+1,y+dy,'482533',w-2,1)
        for edge in (x,x+w-1): folk.dot(edge,21+dy,'482533',1,5)
        folk.dot(x+1,21+dy,'d7fbff',2,1)
        folk.dot(x+1,26+dy,'c48338',2,1)
    folk.dot(18,22+dy,'96532c')
    folk.dot(8,22+dy,'482533',3,1)

def trim(kind, col, dy, gold='e8b040'):
    if kind != 'empty': front(kind,col,dy,gold)
    if specs: glasses(dy)

def reverse(kind, col, dy, gold='e8b040'):
    if kind == 'hood': folk.shape(folk.E(16,16+dy,12,12), col, 3.1)
    elif kind != 'empty': back(kind,col,dy,gold)
    if specs: back('glasses',col,dy)

def dressed(name, *args, **kw):
    if name != who: return
    if hat: kw['hat'],kw['hatc'] = hat
    elif not kw.get('hat'): kw['hat'] = 'empty'
    figure(name,*args,**kw)

def save(sheet, hero):
    path = Path(kit.OUT) / ('Wear' + hero + '.bytes')
    sheet.save(path,format='PNG')
    meta = Path(str(path) + '.meta')
    if not meta.exists(): meta.write_text('fileFormatVersion: 2\nguid: ' + uuid.uuid4().hex + '\n', encoding='ascii', newline='\n')

if __name__ == '__main__':
    folk.figure, folk.headgear, folk.headgear_behind = dressed, trim, reverse
    for index in range(7):
        hero = f'HR{index:03}'
        who = 'hero_' + hero
        sheet = Image.new('RGBA',(50*len(poses),18*50) if index else (68,46*18))
        for row in range(1,18):
            specs,hat = row >= 9, HATS[row%9]
            if not index:
                for i,draw in enumerate((trim,reverse)):
                    kit.begin(34,46)
                    draw(*(hat or ('empty','')),0)
                    sheet.paste(finish.finish(kit.im,'hero'),(i*34,row*46))
                continue
            kit.parts.clear()
            folk.heroes()
            folk.make_later()
            for i,pose in enumerate(poses):
                drawing = kit.parts[who+pose][0]
                assert drawing.width <= 50 and drawing.height <= 50
                sheet.paste(finish.finish(drawing,who),(i*50,row*50))
        save(sheet, hero)
        print(hero,len(poses),flush=True)
