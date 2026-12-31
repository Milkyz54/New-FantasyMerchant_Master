# Multi-Scene Zone Layout (design lock)

## Scene responsibilities

| Scene | Role | Spawn (default) |
|-------|------|-----------------|
| **Main** | House, farm (`Warehouse`), cow pens, **CommerceHubGate** → CityIndoor, **ForestZoneGate** → ForestZone | Player origin |
| **CityIndoor** | One scene, multiple shop areas via interior doors; amusement/commercial building slots | `CitySpawn` (0, 0) |
| **ForestZone** | Trail → **WaterZone** + Kappa → **DungeonGate** → Dungeon; seasonal spawns (Rainy mushrooms / Winter resources) | `ForestSpawn` (-12, 0) |
| **Dungeon** | Unchanged combat scene | Existing |
| **Barn** | Unchanged livestock interior | Existing |

## CityIndoor shop slots (single scene)

| Area object | Merchant / purpose | `NpcMerchantShopKind` |
|-------------|-------------------|-------------------------|
| `ShopArea_Seed` | NpcShopSeedMerchant | SeedShop (0) |
| `ShopArea_Livestock` | NpcShopLivestockMerchant | LivestockShop (1) |
| `ShopArea_Material` | NpcShopMaterialMerchant | MaterialShop (2) |
| `ShopArea_Building` | NpcShopBuildingMerchant | BuildingShop (3) |
| `ShopArea_Amusement` | Future CityBuilding / buff interact | — |
| `CityExitDoor` | Return to Main | — |

## Main warp anchors

| Object | Position (setup tool) | Target |
|--------|----------------------|--------|
| `CommerceHubGate` | (8, -2, 0) | CityIndoor |
| `ForestZoneGate` | (-10, 0, 0) | ForestZone |
| `FestivalAnchor` | Child of CommerceHubGate | Future festival props |

The setup tool only places the objects. At run time each zone's layout rules move its gates to the far edge of the land, and the hero
always arrives straight in front of the gate they came through (`ZoneReturnAnchorRules`, 2.2 units south of it).

| Zone | Gate | Position in the game (2026-12-24) | Leads to |
|------|------|-----------------------------------|----------|
| Main | `ForestZoneGate` | (-47, 1) | ForestZone |
| Main | `CommerceHubGate` | (47, 1) | CityIndoor |
| ForestZone | `ForestExitPortal` | (-47, -6) | Main |
| ForestZone | `DungeonGate` | (46.4, -6) | Dungeon |
| ForestZone | `LakeZoneGate` | (-6, -27.2) | LakeZone |
| LakeZone | `LakeForestExitGate` | (-6, 35.2) | ForestZone |
| CityIndoor | `CityExitDoor` | (-1.3, -23.4) | Main |
| LakeZone | the boat Maybe Tuesday (`SeaDock`), on 70% of days | (19.9, -5) | OpenSea |
| OpenSea | The Narrows, or Captain Wake on the boat (`SeaVoyage`) | x = -68 on the sea map | LakeZone, at (18.8, -5) |
| OpenSea | Nerissa on the rocks of Mermaid Shoal (`PearlShoal`), 16:00-21:00 while the song is heard | (26.2, -27.5) on the sea map | Pearlmere |
| OpenSea | a hit from the Overdue Fleet (`SeaFleet`), through `StaminaDepletionHandler.TakeHome` | anywhere at sea | Main, in bed the next morning |
| LakeZone | Nerissa beside the pier (`PearlPier`), 15:00-20:00 after the first visit | (15.4, -5.2) | Pearlmere |
| Pearlmere | the Stair of Air (`StairOfAir`), until 23:00 | (36.5, 4.6) | OpenSea beside the boat, or LakeZone at (17.4, -5) |
| Pearlmere | Nerissa brings everybody home at 23:00 (`PearlTravel.Home`) | anywhere in the city | Main, in front of the house (-1.5, -1.8) |
| LakeZone | the lamp on the pier (`PawPier`), 15:00-19:00 on a day with paw prints | (12, -4.2) | PawprintHarbor |
| PawprintHarbor | the harbor bell, or Oar at 23:00 (`PawHarbor`) | beside the landing | LakeZone at (11.4, -5) |

After moving a gate run `grounds.py` and `maps.py` in `Doc/Dev/PixelArt`, so that the road and the small map follow it.

## Dungeon return

Entering dungeon from **ForestZone** sets `DungeonNavContext` return to **ForestZone** at the gate position.  
Entering from legacy **Main** gate (if left enabled) returns to **Main**.

## Editor menu

- `FantasyMerchant/Zone Scenes/Create ForestZone + CityIndoor Scenes`
- `FantasyMerchant/Zone Scenes/Wire Main Warp Gates`
- `FantasyMerchant/Zone Scenes/Apply Main Cleanup (disable moved content)`

## Integration status (2026-05-18)

- **Committed** on `pr-1`: zone scenes in build, `ZoneSceneTeleport` / `ZoneTransitionRuntimeGuard`, nav contexts, shop registry.
- **EditMode:** `MultiSceneZoneIntegrationTests` (6) + `ZoneNavContextTests` (3) + `ShopInteriorSystemTests` (6) = **15**.
- **Teleport API:** ใช้ `ApplyToPlayer(GameObject player, Vector3 pos)` เมื่อมีหลาย Player ใน Editor (เช่น Main เปิดค้าง).
- **Manual smoke:** Main → Forest → CityIndoor → ShopInterior (อย่างน้อย Seed + Pharmacy) → กลับ Main.
