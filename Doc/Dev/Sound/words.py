"""What each sound is for, and how loud it is when it is made for the first time. Afterwards the table Sounds.csv has the last word."""
WORDS, LOUD = {}, {}


def say(text):
    for line in text.strip().splitlines():
        name, loud, what = line.split(None, 2)
        WORDS[name] = what
        if loud != '-': LOUD[name] = float(loud)


say("""
title         .75 Title page
story         .60 First pages of a new game
home_day      .55 Farm and town by day
home_night    .60 Farm and town by night
house         .55 In the house by day
market_day    .50 Market by day
market_night  .55 Market by night
shop          .50 Shops for seed and animals and fish
workshop      .50 Shops for tools and houses
kitchen       .50 Cakes and beer and medicine
fortune       .55 Zincrae
boutique      .50 Wedding shop
ape           .55 The Ape's office
forest        .50 Forest
lake          .50 Lake
barn          .50 Barn
dungeon_1     .55 Dungeon floors 1 to 3
dungeon_2     .62 Dungeon floors 4 and 7 to 9
dungeon_3     .55 Dungeon floors 5 and 6
dungeon_4     .65 Dungeon floor 10
boss          .62 Fight with a boss
raid          .62 A boss is in the market
wedding       .80 Wedding
mist_air      .29 Mist drifting over the valley
flood_street  .68 Water along the market streets
wind          .50 Wind
leaves        .50 Leaves in the wind
falls         .95 Waterfall
brook         .60 Brook
waves         .80 Waves on the beach
rain          .75 Rain
rain_hard     .95 Heavy rain
storm         .90 Storm
snow          .50 Wind over snow
crickets      .34 Crickets at night
cave          .60 Under the ground
fire          .55 Fire
opening       .85 A boss is shown: roar at 1.62 s and title at 2.45 s
victory       .80 A boss has fallen
joy           .80 The hero dances with a boss's heart
levelup       .75 A level more
skillup       .60 A level more in farming or fishing
faint         .75 The hero falls
goodnight     .75 Going to bed
morning       .75 Getting up
logo          .85 The studio's name is written
summon_call   .80 The summoning: heart and shapes
summon_eyes   .80 The summoning: two eyes
summon_come   .85 The summoning: somebody has come
summon_quiet  .75 The summoning: nobody has come
found         .70 A chest is open
""")
say("""
blip - A letter of what somebody says
press - A button
tick - A small step in a list
window_open - A window opens
window_close - A window closes
deny - That does not work
shine - The light of a new level
twinkle - The light of a new level in farming or fishing
coins_in - Gold comes in
coins_out - Gold goes out
paper - A letter is unfolded
stamp - The Ape's stamp
note - A message appears
sold - Something has been sold
gift - A present is given
door - A door
shop_bell - The bell over a shop's door
stairs - Stairs
gate - A heavy gate
chest - A chest is opened
pickup - Something is picked up
trap - Spikes come out of the floor
warp - Carried somewhere else
hoe - Hoe
sickle - Sickle
chop - Axe on wood
mine - Pick on stone
pour - Watering can
sow - Seed is scattered
harvest - A crop is pulled out
eat - Eating
cast - The line is cast
plop - The float lands
bite - A fish bites
reel - The reel turns
splash - Something falls into the water
lost - The fish is gone
drink - Drinking
swap - Another hero steps in
set_down - Furniture is put down
anvil - Repaired or made better
hammer - Something is built
bubbles - Something brews
heart - A boss's heart beats in Zincrae's hands
step_grass - A foot comes down on grass or straw
step_sand - A foot comes down on sand
step_wood - A foot comes down on boards
step_stone - A foot comes down on stone
step_snow - A foot comes down on snow
great - A very hard blow
hurt - The hero is hit
puff - A monster turns to smoke
ouch_boss - A boss is hit
slam - A giant fist comes down
crumble - Walls fall
alarm - The town's alarm bell
hen - Hen
cow - Cow
sheep - Sheep
goat - Goat
pig - Pig
horse - Horse
buffalo - Buffalo
cat - Cat
yip - Small dog
bees - Bees
duck - Duck
deer - Deer
rooster - Rooster
seal - Seal
seal_low - Large seal
gull - Gull
gull_far - Gulls far away
bird_1 - Bird
bird_2 - Bird
bird_3 - Bird
bird_4 - Cuckoo
bird_5 - Bird
bird_6 - Bird
owl - Owl
frog - Frog
drip - A drop falls in a cave
drip_low - A drop falls in a cave
wedding_bells - Wedding bells
applause - Applause
thunder - Thunder
thunder_far - Thunder far away
demolish - A building is torn down
""")
HEROES = 'the merchant|the warrior|the archer|the mage|the paladin|the assassin|the dragon knight'.split('|')
for i, who in enumerate(HEROES): WORDS[f'swing_HR00{i}'] = f'Weapon of {who} through the air'; WORDS[f'hit_HR00{i}'] = f'Weapon of {who} meets a monster'
for i, who in enumerate('Slime Goblin Wolf Skeleton Orc Elemental Phantom'.split(), 1): WORDS[f'ouch_MS00{i}'] = f'{who} is hit'; WORDS[f'gone_MS00{i}'] = f'{who} is beaten'
for boss in 'SLIME_KING GOBLIN_CHIEF ALPHA_WOLF SKELETON_LORD ORC_WARLORD ELDER_ELEMENTAL LICH CURSED_ALPHA PHANTOM_KNIGHT ABYSS_LORD BS001 BS002 BS003 BS004 BS005 APE'.split(): WORDS['roar_' + boss] = f'Roar of {boss}'
