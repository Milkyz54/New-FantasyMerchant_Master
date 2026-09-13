# House Decoration System — Design Document
**Fantasy Merchant** | Version 1.0

---

## Overview

Players can purchase furniture and decorations from a new Construction NPC shop, then place items inside their house using a drag-and-drop system. Items can be rotated and repositioned freely. All placements are saved.

---

## How It Works

1. **Buy** furniture from the Construction NPC shop
2. Item goes into **hero's inventory**
3. **Enter the house** → decoration mode activates
4. **Click item** in inventory → drag and drop onto floor
5. **Rotate** with Q (left) / E (right) keys while placing
6. **Confirm** placement → item is placed in world
7. **Remove** by clicking placed item → returns to inventory

---

## Construction NPC Shop

| Field | Detail |
|---|---|
| NPC Name | Robin |
| Gender | Male |
| Location | City — Construction Shop (new building) |
| Shop Hours | 8:00 – 18:00 |
| Interaction | Press E to open shop |

---

## Furniture Categories & Prices

### 🪵 Flooring (8 styles)
| ID | Name | Price |
|---|---|---|
| FLOOR_01 | Oak Wood | 200g |
| FLOOR_02 | Dark Mahogany | 300g |
| FLOOR_03 | White Marble | 500g |
| FLOOR_04 | Stone Tile | 250g |
| FLOOR_05 | Bamboo | 350g |
| FLOOR_06 | Mosaic Tile | 450g |
| FLOOR_07 | Carpet (Beige) | 300g |
| FLOOR_08 | Hexagon Tile | 400g |

---

### 🎨 Wallpaper (8 colors)
| ID | Name | Price |
|---|---|---|
| WALL_01 | Cream White | 150g |
| WALL_02 | Sky Blue | 150g |
| WALL_03 | Sage Green | 150g |
| WALL_04 | Dusty Rose | 150g |
| WALL_05 | Warm Yellow | 150g |
| WALL_06 | Lavender | 150g |
| WALL_07 | Charcoal | 200g |
| WALL_08 | Forest Green | 200g |

---

### 🛏 Bed (8 styles)
| ID | Name | Price |
|---|---|---|
| BED_01 | Simple Wooden Bed | 800g |
| BED_02 | Cozy Fabric Bed | 1,200g |
| BED_03 | Princess Canopy Bed | 2,000g |
| BED_04 | Japanese Futon | 900g |
| BED_05 | Modern Platform Bed | 1,500g |
| BED_06 | Rustic Log Bed | 1,100g |
| BED_07 | Bunk Bed | 1,800g |
| BED_08 | Royal Gold Bed | 3,500g |

---

### 🛋 Sofa (4 styles)
| ID | Name | Price |
|---|---|---|
| SOFA_01 | Simple Couch | 600g |
| SOFA_02 | Corner Sectional | 1,200g |
| SOFA_03 | Velvet Loveseat | 900g |
| SOFA_04 | Bean Bag Chair | 400g |

---

### 🪟 Window (8 styles)
| ID | Name | Price |
|---|---|---|
| WIN_01 | Simple Square | 300g |
| WIN_02 | Arched Window | 500g |
| WIN_03 | Bay Window | 700g |
| WIN_04 | Stained Glass | 900g |
| WIN_05 | Sliding Glass | 600g |
| WIN_06 | Cottage Window | 400g |
| WIN_07 | Gothic Window | 800g |
| WIN_08 | Panoramic Window | 1,000g |

---

### 📺 TV (4 styles)
| ID | Name | Price | Special |
|---|---|---|---|
| TV_01 | Small CRT TV | 400g | News channel |
| TV_02 | Flat Screen TV | 800g | News channel |
| TV_03 | Large Smart TV | 1,500g | News channel |
| TV_04 | Vintage TV | 600g | News channel |

> **TV Feature:** Press E near TV → shows short daily news (weather, market prices, event hints)

---

### 🗄 TV Stand / Table (8 styles)
| ID | Name | Price |
|---|---|---|
| TVTABLE_01 | Simple Wood Stand | 300g |
| TVTABLE_02 | Modern TV Cabinet | 600g |
| TVTABLE_03 | Floating Shelf | 400g |
| TVTABLE_04 | Rustic Crate Stand | 250g |
| TVTABLE_05 | Glass Entertainment Unit | 800g |
| TVTABLE_06 | Corner TV Stand | 500g |
| TVTABLE_07 | Industrial Metal Stand | 550g |
| TVTABLE_08 | Bamboo TV Table | 350g |

---

### 💡 Ceiling Lamp (8 styles) — Auto On/Off
| ID | Name | Price |
|---|---|---|
| CLAMP_01 | Simple Bulb | 200g |
| CLAMP_02 | Chandelier | 1,200g |
| CLAMP_03 | Paper Lantern | 350g |
| CLAMP_04 | Industrial Pendant | 450g |
| CLAMP_05 | Crystal Chandelier | 2,000g |
| CLAMP_06 | LED Panel | 600g |
| CLAMP_07 | Retro Ceiling Fan Light | 700g |
| CLAMP_08 | Fairy Light Canopy | 800g |

> **Auto:** Turns ON at dusk, OFF at dawn (linked to DailyCycleSystem)

---

### 🪔 Desk Lamp (8 styles) — Auto On/Off
| ID | Name | Price |
|---|---|---|
| DLAMP_01 | Classic Desk Lamp | 180g |
| DLAMP_02 | LED Desk Lamp | 250g |
| DLAMP_03 | Vintage Brass Lamp | 400g |
| DLAMP_04 | Mushroom Lamp | 300g |
| DLAMP_05 | Architect Lamp | 350g |
| DLAMP_06 | Touch Lamp | 280g |
| DLAMP_07 | Lava Lamp | 450g |
| DLAMP_08 | Fairy Jar Lamp | 320g |

---

### 🕯 Floor Lamp (8 styles) — Auto On/Off
| ID | Name | Price |
|---|---|---|
| FLAMP_01 | Simple Torchiere | 250g |
| FLAMP_02 | Arc Floor Lamp | 400g |
| FLAMP_03 | Tripod Floor Lamp | 380g |
| FLAMP_04 | Paper Shade Floor Lamp | 300g |
| FLAMP_05 | Industrial Floor Lamp | 420g |
| FLAMP_06 | Bamboo Floor Lamp | 280g |
| FLAMP_07 | Crystal Floor Lamp | 600g |
| FLAMP_08 | Candelabra Floor Lamp | 500g |

---

### 🧊 Refrigerator (8 styles)
| ID | Name | Price |
|---|---|---|
| FRIDGE_01 | Mini Fridge | 500g |
| FRIDGE_02 | Classic White Fridge | 800g |
| FRIDGE_03 | Stainless Steel Fridge | 1,200g |
| FRIDGE_04 | Retro Fridge | 900g |
| FRIDGE_05 | Side-by-Side Fridge | 1,500g |
| FRIDGE_06 | French Door Fridge | 1,800g |
| FRIDGE_07 | Glass Door Fridge | 1,000g |
| FRIDGE_08 | Smart Fridge | 2,200g |

---

### 🍳 Kitchen Counter (8 styles)
| ID | Name | Price |
|---|---|---|
| KITCHEN_01 | Simple Wood Counter | 600g |
| KITCHEN_02 | Marble Counter | 1,200g |
| KITCHEN_03 | Tiled Counter | 800g |
| KITCHEN_04 | Island Counter | 1,500g |
| KITCHEN_05 | Rustic Counter | 700g |
| KITCHEN_06 | Modern White Counter | 1,000g |
| KITCHEN_07 | Steel Counter | 900g |
| KITCHEN_08 | Butcher Block Counter | 1,100g |

---

### 🍽 Dining Table (8 styles)
| ID | Name | Price |
|---|---|---|
| DTABLE_01 | Round Wooden Table | 500g |
| DTABLE_02 | Rectangle Oak Table | 700g |
| DTABLE_03 | Glass Dining Table | 1,000g |
| DTABLE_04 | Rustic Farm Table | 800g |
| DTABLE_05 | Marble Dining Table | 1,500g |
| DTABLE_06 | Foldable Table | 350g |
| DTABLE_07 | Picnic Style Table | 450g |
| DTABLE_08 | Extendable Table | 900g |

---

### 🪑 Dining Chair (8 styles)
| ID | Name | Price |
|---|---|---|
| DCHAIR_01 | Simple Wood Chair | 150g |
| DCHAIR_02 | Upholstered Chair | 300g |
| DCHAIR_03 | Metal Chair | 200g |
| DCHAIR_04 | Rattan Chair | 280g |
| DCHAIR_05 | Bench Seat | 400g |
| DCHAIR_06 | Windsor Chair | 250g |
| DCHAIR_07 | Velvet Chair | 500g |
| DCHAIR_08 | Stool | 120g |

---

### 🔥 Oven (8 styles)
| ID | Name | Price |
|---|---|---|
| OVEN_01 | Basic Gas Oven | 700g |
| OVEN_02 | Electric Oven | 900g |
| OVEN_03 | Wood-Fired Oven | 1,200g |
| OVEN_04 | Microwave | 400g |
| OVEN_05 | Convection Oven | 1,000g |
| OVEN_06 | Toaster Oven | 350g |
| OVEN_07 | Steam Oven | 1,300g |
| OVEN_08 | Vintage Oven | 800g |

---

### 🫧 Washing Machine (8 styles)
| ID | Name | Price |
|---|---|---|
| WASH_01 | Top-Load Washer | 900g |
| WASH_02 | Front-Load Washer | 1,100g |
| WASH_03 | Combo Washer/Dryer | 1,500g |
| WASH_04 | Portable Washer | 500g |
| WASH_05 | Smart Washer | 1,800g |
| WASH_06 | Vintage Tub Washer | 700g |
| WASH_07 | Mini Washer | 600g |
| WASH_08 | Energy-Star Washer | 1,200g |

---

### 📚 Bookshelf (8 styles)
| ID | Name | Price |
|---|---|---|
| SHELF_01 | Simple Wood Shelf | 400g |
| SHELF_02 | Floating Shelves | 350g |
| SHELF_03 | Ladder Shelf | 500g |
| SHELF_04 | Built-in Bookcase | 800g |
| SHELF_05 | Industrial Shelf | 600g |
| SHELF_06 | Corner Shelf | 450g |
| SHELF_07 | Library Shelf | 900g |
| SHELF_08 | Modular Shelf | 700g |

---

### 🎄 Christmas Tree (8 styles)
| ID | Name | Price | Season |
|---|---|---|---|
| XMAS_01 | Small Pine Tree | 300g | Any |
| XMAS_02 | Classic Green Tree | 500g | Any |
| XMAS_03 | Snow-Covered Tree | 700g | Any |
| XMAS_04 | White Tree | 600g | Any |
| XMAS_05 | Rainbow Tree | 800g | Any |
| XMAS_06 | Gold Tree | 900g | Any |
| XMAS_07 | Pink Tree | 750g | Any |
| XMAS_08 | Giant Decorated Tree | 1,500g | Any |

---

### 🌸 Flower Vase (8 styles)
| ID | Name | Price |
|---|---|---|
| VASE_01 | Simple Glass Vase | 200g |
| VASE_02 | Ceramic Vase | 350g |
| VASE_03 | Crystal Vase | 600g |
| VASE_04 | Rustic Clay Vase | 280g |
| VASE_05 | Gold Vase | 800g |
| VASE_06 | Asian Porcelain Vase | 500g |
| VASE_07 | Hanging Vase | 300g |
| VASE_08 | Rainbow Vase | 700g |

---

### 🌿 Potted Plant (8 styles)
| ID | Name | Price |
|---|---|---|
| PLANT_01 | Small Succulent | 150g |
| PLANT_02 | Monstera | 400g |
| PLANT_03 | Fern | 300g |
| PLANT_04 | Cactus | 200g |
| PLANT_05 | Bamboo Plant | 350g |
| PLANT_06 | Peace Lily | 450g |
| PLANT_07 | Bonsai Tree | 700g |
| PLANT_08 | Hanging Pothos | 280g |

---

### 👗 Wardrobe (8 styles)
| ID | Name | Price | Special |
|---|---|---|---|
| WARD_01 | Simple Wood Wardrobe | 800g | Clothing storage |
| WARD_02 | Sliding Door Wardrobe | 1,200g | Clothing storage |
| WARD_03 | Open Wardrobe | 600g | Clothing storage |
| WARD_04 | Vintage Armoire | 1,000g | Clothing storage |
| WARD_05 | Modern Walk-in | 2,000g | Clothing storage |
| WARD_06 | Japanese Tansu | 900g | Clothing storage |
| WARD_07 | Painted Wardrobe | 850g | Clothing storage |
| WARD_08 | Mirror Wardrobe | 1,100g | Clothing storage |

> **Wardrobe Feature:** Press E to open → shows hero outfit/clothing slots

---

### 🗿 Decorative Statue (8 styles)
| ID | Name | Price |
|---|---|---|
| STAT_01 | Garden Gnome | 250g |
| STAT_02 | Stone Lion | 600g |
| STAT_03 | Buddha Statue | 800g |
| STAT_04 | Mermaid Statue | 700g |
| STAT_05 | Knight Armor | 1,200g |
| STAT_06 | Angel Statue | 900g |
| STAT_07 | Cat Lucky Charm | 350g |
| STAT_08 | Abstract Sculpture | 1,000g |

---

### 🎇 Festival Lights (8 styles) — Auto On/Off
| ID | Name | Price |
|---|---|---|
| FEST_01 | String Fairy Lights | 300g |
| FEST_02 | Lantern Garland | 450g |
| FEST_03 | Star Lights | 400g |
| FEST_04 | Neon Sign | 700g |
| FEST_05 | LED Strip | 350g |
| FEST_06 | Christmas Lights | 500g |
| FEST_07 | Paper Lanterns | 380g |
| FEST_08 | Firefly Lights | 600g |

> **Auto:** Turns ON at dusk, OFF at dawn

---

## Placement Mechanics

### Controls
| Key | Action |
|---|---|
| Click item in inventory | Pick up to place |
| Click on floor | Place item |
| Q | Rotate left 90° |
| E | Rotate right 90° |
| Right-click / ESC | Cancel placement |
| Click placed item | Select (move or remove) |
| Delete / Backspace | Remove placed item → back to inventory |

### Rules
- Items snap to a grid inside the house
- Items cannot overlap
- Flooring and wallpaper cover the whole room (no individual tile placement)
- Rotation available for furniture only (not flooring/wallpaper)

---

## Auto Lighting System

Lamps (ceiling, desk, floor, festival) link to `DailyCycleSystem`:
- **Dusk (18:00)** → all lamps turn ON automatically
- **Dawn (06:00)** → all lamps turn OFF automatically
- Player can also manually toggle any lamp by pressing E near it

---

## TV News System

Press E near any TV → small popup shows today's news:
- Current weather (from WeatherSystem)
- Market price highlight (random item)
- Upcoming event hint (boss raid warning, festival, etc.)
- Refreshes each in-game day

---

## Save / Load

All furniture placements saved in `GameSaveFile`:
```json
"houseFurniture": [
  {
    "itemId": "BED_01",
    "posX": 2.0,
    "posY": 1.0,
    "rotation": 0
  }
]
```

---

## Implementation Plan

### New Files Only
| File | Purpose |
|---|---|
| `HouseDecorationSystem.cs` | Core placement logic, grid, rotation |
| `FurnitureItem.cs` | Data class for placed furniture |
| `DecorationShopPanel.cs` | NPC shop UI for Robin |
| `HouseFurnitureData.json` | All furniture definitions + prices |
| `TVNewsSystem.cs` | Daily news content generator |
| `LampAutoController.cs` | Auto on/off linked to DailyCycleSystem |

### Files to Touch (Minimal)
| File | Change |
|---|---|
| `GameSaveFile.cs` | Add `houseFurniture[]` field |
| `SaveSystem.cs` | Capture + restore furniture placements |
| `ItemDB.json` | Add furniture item entries |

---

## Pricing Summary

| Category | Price Range |
|---|---|
| Flooring | 200 – 500g |
| Wallpaper | 150 – 200g |
| Beds | 800 – 3,500g |
| Sofas | 400 – 1,200g |
| Lamps | 180 – 2,000g |
| Kitchen items | 350 – 2,200g |
| Decorations | 150 – 1,500g |
| Festival lights | 300 – 700g |
