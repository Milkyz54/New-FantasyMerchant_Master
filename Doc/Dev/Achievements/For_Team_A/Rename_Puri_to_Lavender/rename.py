"""Puri is called Lavender. Run once, from the top folder of the project:

    python Doc/Dev/Achievements/For_Team_A/Rename_Puri_to_Lavender/rename.py [project]

Only the name that is read changes. Her id stays "puri", so saves, hearts, marriage and pictures are as they were. The wallpaper that is called
Lavender already gets the mark of no width behind its name (Doc/Dev/Languages/README.md), or she would be translated like a colour.
The lists of words and the tables made from them are changed alike, each in its own place. Doc/Dev/Languages/tables.py is not run: on 2 January 2027 it
would have thrown away 29 lines of Debt.csv that are in no list. Running this again changes nothing.
"""
import os, re, sys

ROOT = os.path.abspath(sys.argv[1] if len(sys.argv) > 1 else '.'); NAME = re.compile(r'(?<![A-Za-z_])Puri(?![A-Za-z_])')
DATA, WORDS, TABLES = 'Assets/Resources/Data/', 'Doc/Dev/Languages/words/', 'Assets/Resources/Languages/'


def change(path, *steps):
    """Every step: what is looked for, what it becomes, and how often it must be there."""
    full = os.path.join(ROOT, path); raw = open(full, 'rb').read(); text = raw.decode('utf-8'); n = 0
    for find, put, often in steps:
        text, k = (find.subn(put, text) if hasattr(find, 'subn') else (text.replace(find, put), text.count(find))); n += k
        if k not in (0, often): print(f'  look at {path}: {k} places, {often} were expected')
    if text.encode('utf-8') != raw: open(full, 'wb').write(text.encode('utf-8'))
    print(f'{n:3} {path}')


assert os.path.isfile(os.path.join(ROOT, DATA, 'NPCData.json')), ROOT + ' is not the project'
change(DATA + 'NPCData.json', (NAME, 'Lavender', 1))
change(DATA + 'DialogueData.json', (NAME, 'Lavender', 8))
change(DATA + 'HeartEventData.json', (NAME, 'Lavender', 7))
change(DATA + 'SystemDialogData.json', (NAME, 'Lavender', 2))
change(DATA + 'HouseFurnitureData.json', ('"nameEn": "Lavender"', '"nameEn": "Lavender\\u200b"', 1))
change(WORDS + 'Furniture.txt', ('\nLavender|', '\nLavender\\u200b|', 1))
change(TABLES + 'Furniture.csv', ('\nLavender,', '\nLavender\u200b,', 1))
for name, often in (('Names', 9), ('Talk', 72), ('Hearts', 63)): change(WORDS + name + '.txt', (NAME, 'Lavender', often))
for name, often in (('Names', 10), ('Talk', 80), ('Hearts', 70)): change(TABLES + name + '.csv', (NAME, 'Lavender', often))       # one language more: Traditional Chinese
change('Doc/Dev/Languages/README.md', (NAME, 'Lavender', 1))
change('Assets/Scripts/Map/ShopInteriorRegistry.cs', ('ShopNpcSpawnDef("Puri", "puri"', 'ShopNpcSpawnDef("Lavender", "puri"', 1))
change('Assets/Tests/Editor/NPCRelationshipSystemTests.cs', ('Assert.AreEqual("Puri", puri.nameEn)', 'Assert.AreEqual("Lavender", puri.nameEn)', 1))
left = [n for n in (WORDS + 'Names.txt', WORDS + 'Talk.txt', WORDS + 'Hearts.txt', TABLES + 'Names.csv', TABLES + 'Talk.csv', TABLES + 'Hearts.csv', *(DATA + f for f in ('NPCData.json', 'DialogueData.json', 'HeartEventData.json', 'SystemDialogData.json'))) if NAME.search(open(os.path.join(ROOT, n), encoding='utf-8-sig').read())]
print('her old name is left in:', left or 'nothing')
