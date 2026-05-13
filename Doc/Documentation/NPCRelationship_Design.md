# NPC Relationship System — Design Document
**Fantasy Merchant** | Version 1.0

---

## Overview

Players can build friendships and romantic relationships with NPCs by giving gifts they love. Relationships are tracked with a heart system. At maximum relationship, the player can propose marriage.

---

## Heart System

| Stage | Hearts | Color | Unlock |
|---|---|---|---|
| Friend | 1–7 | ❤️ Red | Chat, small hints |
| Close Friend | 8–10 | ❤️ Red | Special dialogue |
| Romantic | 1–10 | 🩷 Pink | Date events, proposal |
| Married | — | 💍 | NPC moves into house |

- **5 gifts = +1 heart** (both red and pink stages)
- Red hearts max = 10 → pink hearts unlock
- Pink hearts max = 10 → marriage available
- Only 1 gift per NPC per day counts toward hearts
- Same-gender relationships fully supported

---

## Gift Mechanics

| Action | Heart Change |
|---|---|
| Give loved gift | +1 heart (per 5 gifts) |
| Give neutral gift | No change |
| Give disliked gift | -0.5 heart |
| Talk daily (no gift) | +0.1 heart (passive, max once/day) |

### How to Give a Gift
1. Have the loved item in inventory
2. Walk near NPC → press **F** to interact
3. Select "Give Gift" from dialogue
4. If NPC loves it → heart progress increases

---

## NPC Roster

### 1. Niko — Pharmacist
| Field | Detail |
|---|---|
| Gender | Male |
| Role | Pharmacy owner |
| Family | Father of Puri |
| Loved Gift | Apple |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Pharmacy |
| Dateable | No (but friendship unlocks Puri events) |
| Personality | Warm, protective father, loves gardening |

---

### 2. Puri — Nurse
| Field | Detail |
|---|---|
| Gender | Female |
| Role | Nurse at Niko's pharmacy |
| Family | Daughter of Niko |
| Loved Gift | Apple (same as father) |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Pharmacy |
| Dateable | ✅ Yes |
| Personality | Cheerful, hardworking, secretly loves adventure |

---

### 3. Marisa — Fortune Teller
| Field | Detail |
|---|---|
| Gender | Female |
| Role | Fortune teller shop owner |
| Loved Gift | GrilledFish |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Fortune Shop |
| Dateable | ✅ Yes |
| Personality | Mysterious, wise, speaks in riddles |

---

### 4. Marin — Dog Shop Owner
| Field | Detail |
|---|---|
| Gender | Female |
| Role | Pet shop owner (dogs) |
| Loved Gift | GrilledChicken |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Pet Shop |
| Dateable | ✅ Yes |
| Personality | Energetic, loves animals, always cheerful |

---

### 5. Namisa — Cake Shop Owner
| Field | Detail |
|---|---|
| Gender | Female |
| Role | Bakery/cake shop owner |
| Family | Mother of Ayumi |
| Loved Gift | FriedEgg |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Cake Shop |
| Dateable | ✅ Yes |
| Personality | Warm, motherly, great baker |

---

### 6. Ayumi — Cake Shop Helper
| Field | Detail |
|---|---|
| Gender | Female |
| Role | Helps at mother's cake shop |
| Family | Daughter of Namisa |
| Loved Gift | Omelette |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Cake Shop |
| Dateable | ✅ Yes |
| Personality | Shy, artistic, loves drawing |

---

### 7. Astra — Brewery Owner
| Field | Detail |
|---|---|
| Gender | Male |
| Role | Brewery owner |
| Loved Gift | ChickenSalad |
| Shop Hours | 19:00 – 23:00 |
| Location | City — Brewery |
| Dateable | ✅ Yes |
| Personality | Loud, generous, tells great stories |

---

### 8. Rawin — Orange Farm Owner
| Field | Detail |
|---|---|
| Gender | Female |
| Role | Orange orchard owner |
| Loved Gift | GrilledChicken |
| Shop Hours | 10:00 – 16:00 |
| Location | City outskirts — Orange Farm |
| Dateable | ✅ Yes |
| Personality | Calm, hardworking, loves sunsets |

---

### 9. Set — Fish Farm Owner
| Field | Detail |
|---|---|
| Gender | Male |
| Role | Fish farm owner |
| Loved Gift | GrilledFish |
| Shop Hours | 10:00 – 16:00 |
| Location | City outskirts — Fish Farm |
| Dateable | ✅ Yes |
| Personality | Quiet, patient, loves fishing stories |

---

### 10. Mawinie — Fishing Gear Shop
| Field | Detail |
|---|---|
| Gender | Male |
| Role | Fishing equipment shop owner |
| Loved Gift | GrilledChicken |
| Shop Hours | 10:00 – 16:00 |
| Location | City — Fishing Shop |
| Dateable | ✅ Yes |
| Personality | Enthusiastic, expert fisherman, always has tips |

---

## Marriage System

### Requirements
- Pink hearts = 10 (max)
- Player must have **Wedding Ring** item (craftable or purchased)
- NPC must not already be married

### Proposal
1. Equip Wedding Ring in hand
2. Talk to NPC at max pink hearts
3. Select "Propose" option
4. NPC accepts → marriage event cutscene

### After Marriage
- NPC moves into hero's house
- NPC patrols inside the house/farm area
- NPC gives a small daily gift (random item)
- NPC does **not** interfere with any game systems
- Player can still give daily gifts to maintain relationship

---

## Relationship UI

### Social Menu (Press **R** to open)
- Grid of NPC portrait cards
- Each card shows:
  - NPC face placeholder (or sprite when available)
  - NPC name
  - Heart bar (red 10 + pink 10)
  - Current heart count (e.g. ❤️ 6/10)
- Cards sorted by relationship level (highest first)

### In-World Indicator
- Small heart icon above NPC when nearby
- Color = red or pink based on current stage

---

## Implementation Plan

### Files to Create (New Only)
| File | Purpose |
|---|---|
| `NPCRelationshipSystem.cs` | Core relationship data + heart tracking |
| `NPCData.cs` | ScriptableObject or data class for NPC info |
| `GiftInteraction.cs` | Handle gift giving near NPC |
| `RelationshipPanel.cs` | Social menu UI |
| `MarriageSystem.cs` | Proposal + marriage logic |
| `NPCData.json` | All NPC definitions (loved gifts, hours, etc.) |

### Files to Touch (Minimal)
| File | Change |
|---|---|
| `InventorySystem.cs` | Read item from bag for gift giving |
| `DailyCycleSystem.cs` | Reset daily gift counter on day advance |

---

## Data Structure

```json
{
  "npcs": [
    {
      "id": "niko",
      "nameEn": "Niko",
      "gender": "male",
      "role": "Pharmacist",
      "lovedGiftId": "Apple",
      "shopOpenHour": 10,
      "shopCloseHour": 16,
      "dateable": false,
      "familyMemberId": "puri"
    }
  ]
}
```

---

## Wedding Ring Recipe
| Item | Qty |
|---|---|
| GoldenScissors | 1 |
| MagicCrystal | 2 |
| **Output** | WeddingRing x1 |

Price if purchased from shop: **5,000 gold**
