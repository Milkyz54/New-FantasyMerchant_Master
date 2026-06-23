# Integration Checkpoint — Fix: Wedding Shop (Hero Bag purchase + Open-shop hint)

> **วันที่:** 2026-06-18 · **ประเภท:** Bug fix (NPC shop / inventory / UI hint) · **สถานะ:** ✅ EditMode 1142/1142 · ✅ runtime manual ผ่าน (มิ้ว) · **CLOSED**

---

## อาการ (จากรูปที่ 5–6)

| # | อาการ |
|---|-------|
| 1 | ป้าย hint `WeddingShopNpc [F] Open shop` **ไม่หายไป** ตอนเปิดหน้าร้าน/คุยกับ NPC (ค้างทับ panel) |
| 2 | ซื้อของจาก Wedding Shop → **เงินโดนหัก แต่ของไม่เข้ากระเป๋า** (Hero Bag ว่าง) — ขอเช็กทุกร้าน NPC |

## Root cause

| # | สาเหตุ | ไฟล์ |
|---|--------|------|
| 1 | `SyncWeddingHints()` register hint จาก proximity อย่างเดียว ไม่เช็คว่า panel เปิดอยู่ (ต่างจาก `SyncConstructionHints` ที่ใช้ `IsShopOpen`) | `Assets/Scripts/UI/InteractionHintGiftNpcBridge.cs` |
| 2a | `WeddingShopNpc.TryBuy` ใส่ของเข้า **merchant `InventorySystem`** (`inv.AddItem`) — แต่ Hero Bag panel อ่านจาก `HeroInventorySystem` (คนละคลังตั้งแต่ HS5/HS6c) | `Assets/Scripts/NPC/WeddingShopNpc.cs` |
| 2b | ไอเทมแต่งงานทั้ง 4 (`BridalDress`, `GroomSuit`, `WeddingRing`, `Flowers`) **ไม่มีใน `ItemDB.json`** → ถึงจะ route เข้า hero bag ก็โดน `CanAcceptInHeroBag` reject | `Assets/Resources/Data/ItemDB.json` |
| 2c | `MarriageSystem` อ่าน/หัก `WeddingRing` จาก **merchant** เท่านั้น → ถ้าย้ายแหวนไป hero bag การขอแต่งงานจะพัง | `Assets/Scripts/NPC/MarriageSystem.cs` |

**ตรวจทุกร้าน NPC แล้ว:** ร้านปกติ (Seed/Livestock/Material/Noland/Robin/Building) route เข้า hero bag ผ่าน `NpcShopPurchaseGrantBridge` / `BuildingSystem` อยู่แล้ว ✓ — มีแค่ **Wedding Shop** ร้านเดียวที่ใช้ merchant inventory (legacy hardcoded shop)

## การแก้ (เฉพาะจุด · ไม่ rewrite · preserve stable logic)

### Issue 1 — hint
- **ไฟล์ใหม่:** `Assets/Scripts/UI/InteractionHintWeddingNpcRules.cs` (mirror `InteractionHintConstructionNpcRules`)
- `WeddingShopNpc.cs`: เพิ่ม `public bool IsShopOpen => panelVisible;` (additive อย่างเดียว)
- `InteractionHintGiftNpcBridge.SyncWeddingHints`: เปลี่ยน predicate proximity → `InteractionHintWeddingNpcRules.CanShowWeddingOpenHint(npc)` (ซ่อน hint เมื่อ panel เปิด)

### Issue 2 — purchase เข้า hero bag + แหวนแต่งงาน
- `ItemDB.json`: เพิ่ม 4 entries (`BridalDress`, `GroomSuit`, `WeddingRing`, `Flowers`) — category `wedding` (ไม่ใช่ equipment), `npcBuyPrice:0` + `sellPrice:0` (ไม่รั่วไปร้านอื่น / Sell tab รวม)
- `WeddingShopNpc.cs`: `TryBuy`/`RefreshRows`/`TrySell` → ใช้ hero bag (`HeroInventoryNpcShopGrantBridge.TryGrantToActiveHero` + `HeroInventorySystem.CountItem/TryRemoveItem` + `HeroInventorySaveBridge.CaptureAndSave`) · ซื้อ grant ล้มเหลว = **refund อัตโนมัติ** (เงินไม่หาย)
- **ไฟล์ใหม่:** `Assets/Scripts/Inventory/MarriageWeddingRingInventoryBridge.cs` — resolve แหวนข้าม hero bag (ใหม่) + merchant (เซฟเก่า/debug) แบบ dual-source
- `MarriageSystem.cs`: 3 call site (CanProposeTo / TryPropose consume / rollback) → เรียก bridge (preserve fallback merchant → ของเดิม + debug ยังใช้ได้)

> ไม่แตะ: `InventorySystem`, `HeroInventorySystem`, `NpcShopPurchaseGrantBridge`, ร้าน NPC อื่น, daily-gift-from-spouse

## Regression

| ชุด | ผล | ไฟล์ |
|-----|-----|------|
| Filter `WeddingShopHeroBagItemDbTests\|MarriageWeddingRingInventoryBridgeTests\|TestItemGranterHeroBagGrantTests` | **9/9** | `TestResults-WeddingFix-Filter.xml` |
| Full EditMode | **1142/1142** (1135 + 7) | `TestResults-WeddingFix-FullEditMode.xml` |

## Manual (มิ้ว) — ✅ ผ่าน

- [x] เข้าใกล้ Wedding Shop → กด F เปิดร้าน → **hint หาย**
- [x] ซื้อของ 4 อย่าง → เปิด Hero Bag (**I**) → **ของเข้าครบ + เงินหักถูก**
- [x] propose ด้วยแหวนที่ซื้อใหม่ → `said yes!`
- [x] ร้าน NPC อื่นซื้อแล้วของเข้า hero bag เหมือนเดิม

## ✅ CLOSED — 2026-06-18 (manual ผ่าน)
