# Multi-Scene Zone Layout (design lock)

## Scene responsibilities

| Scene | Role | Spawn (default) |
|-------|------|-----------------|
| **Main** | House, farm (`Warehouse`), cow pens, **CommerceHubGate** → CityIndoor, **ForestZoneGate** → ForestZone | Player origin |
| **CityIndoor** | One scene, multiple shop areas via interior doors; amusement/commercial building slots | `CitySpawn` (0, 0) |
| **ForestZone** | Trail → **WaterZone** + Kappa → **DungeonGate** → Dungeon | `ForestSpawn` (-12, 0) |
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

## Dungeon return

Entering dungeon from **ForestZone** sets `DungeonNavContext` return to **ForestZone** at the gate position.  
Entering from legacy **Main** gate (if left enabled) returns to **Main**.

## Editor menu

- `FantasyMerchant/Zone Scenes/Create ForestZone + CityIndoor Scenes`
- `FantasyMerchant/Zone Scenes/Wire Main Warp Gates`
- `FantasyMerchant/Zone Scenes/Apply Main Cleanup (disable moved content)`
