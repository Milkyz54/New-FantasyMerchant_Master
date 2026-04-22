# Asset Store Import Guide (RPG 2D)

This folder is prepared so new visual packs from Unity Asset Store can be dropped in without mixing runtime code/data.

## Recommended flow

0. In Unity menu run `FantasyMerchant/Project Setup/Prepare Project For Asset Store`.
1. Import package into `Assets/Art/AssetStore/_Incoming/<PackName>/`.
2. Review licenses and remove demo scenes/scripts you do not use.
3. Move finalized assets into category folders under `Assets/Art/Production/`.
4. Keep original sources in `_Incoming` for rollback/reference.
5. Create your own reusable prefabs in `Assets/Art/Production/Prefabs/`.

## Folder rules

- `_Incoming`: raw imported package files (do not edit heavily).
- `Production`: cleaned and game-ready assets used by scenes/prefabs.
- `UI`: UI sprites/icons/panels only.
- `Characters`: player/NPC/enemy sprites and animations.
- `Environment`: tilesets, maps, props, backgrounds.
- `VFX`: particles, slash effects, hit effects, magic effects.
- `Audio`: SFX/BGM/ambient.

## Naming convention

- Prefix by group: `chr_`, `env_`, `ui_`, `vfx_`, `sfx_`, `bgm_`.
- Example: `chr_merchant_idle`, `env_town_tileset_a`, `ui_shop_panel`.

## Keep gameplay code separate

Gameplay systems remain in `Assets/Scripts`.
Runtime data remains in `Assets/Resources/Data`.

## One-click check before Play

Run `FantasyMerchant/Project Setup/Validate Ready To Play`.
If presentation assets are still missing, the game will run in placeholder mode instead of breaking.
