# Integration Checkpoint — Fix: Propose prompt proximity + NPC wander pause

> **วันที่:** 2026-06-18 (ปิด 2026-06-23) · **ประเภท:** Bug fix (NPC propose interaction) · **สถานะ:** ✅ CLOSED — EditMode 1142/1142 + runtime manual ผ่านครบ (มิ้ว)

---

## อาการ (จากรูปที่ 3-4)

| # | อาการ |
|---|-------|
| 1 | prompt `Press P to propose to Puri` ขึ้นใน **Main zone** ทั้งที่ไม่ได้อยู่ใกล้ Puri (ควรขึ้นเฉพาะตอนใกล้ Puri จริง) |
| 2 | ตอนเปิด propose modal กับ Puri → NPC ยังเดิน (wander) อยู่ อยากให้ **หยุดเดิน** ระหว่างคุย |

## Root cause

| # | สาเหตุ | ไฟล์ |
|---|--------|------|
| 1 | `Main.unity` มี NPC เก่า baked ชื่อ `"Puri "` ที่ `MainSceneContentCleanup` สั่ง **SetActive(false)** — แต่ `ProposeInteraction.ResolveMissingNpcs` สแกน `FindObjectsByType<GiftInteraction>(FindObjectsInactive.`**`Include`**`)` รวมตัวที่ถูกปิด → cache Puri ตัวซ่อนใน Main → พอ prime + ยืนใกล้ตำแหน่ง baked เลยขึ้น prompt | `Assets/Scripts/NPC/ProposeInteraction.cs` |
| 2 | propose modal ไม่ได้สั่งหยุด wander ของ NPC (ต่างจาก dialogue / gift menu ที่หยุดผ่าน `NpcSocialInteractWanderPauseBridge`) | เดียวกัน |

> **ทำไม gift hint ถูก แต่ propose ผิด:** `InteractionHintGiftNpcBridge` สแกนด้วย `FindObjectsInactive.`**`Exclude`** จึงไม่เห็น Puri ที่ถูกซ่อน — propose ใช้ `Include` เลยเห็น

## การแก้ (เฉพาะจุด · ไม่ rewrite · ไฟล์เจ้าของฟีเจอร์ตัวเดียว)

**ไฟล์ที่แก้:** `Assets/Scripts/NPC/ProposeInteraction.cs`

1. **proximity:** เปลี่ยน scan `FindObjectsInactive.Include` → **`Exclude`** (ตรงกับ gift hint) → ไม่ cache NPC ที่ถูกซ่อน
2. **กัน race:** ใน `FindClosestEligibleNpcId` เพิ่ม guard `if (!t.gameObject.activeInHierarchy) continue;` — เผื่อ legacy NPC active เสี้ยววินาทีก่อนถูก cleanup ปิด แล้ว cache ค้าง
3. **wander pause:** `OpenModal` → `NpcSocialInteractWanderPauseBridge.OnDialogueOpened(npcTransform)` · `SetModalVisible(false)` → `OnDialogueClosed()` (resume ทุก path: ESC / No / X / หลังแสดงผล)

> ไม่แตะ: `MainSceneContentCleanup`, `GiftInteraction`, `MarriageSystem`, `NpcSocialInteractWanderPauseBridge` (เรียกใช้ของเดิมเท่านั้น), scene assets

## Regression

| ชุด | ผล | ไฟล์ |
|-----|-----|------|
| Full EditMode | **1142/1142** | `TestResults-ProposeFix-FullEditMode.xml` |

> Issue 2 ใช้ `NpcSocialInteractWanderPauseRules` (มี `NpcSocialInteractWanderPauseRulesTests` ครอบอยู่แล้ว) · Issue 1 เป็น runtime scan ใน MonoBehaviour → verify ด้วย manual

## Manual (มิ้ว) — ✅ ผ่านครบ (2026-06-23)

- [x] อยู่ใน **Main** (ไม่ได้อยู่ใกล้ Puri) → prompt `Press P to propose to Puri` **ไม่ขึ้น**
- [x] เดินเข้าใกล้ Puri จริง (ใน `ShopInterior_Pharmacy`) → prompt ขึ้นปกติ
- [x] กดเปิด propose modal → **Puri หยุดเดิน** ระหว่าง modal เปิด
- [x] ปิด modal (ESC / No / X) หรือ propose เสร็จ → Puri เดินต่อตามปกติ
- [x] propose สำเร็จ → `Puri said YES! (-1 Wedding Ring)` + Console `[ProposeInteraction] Proposal accepted by 'puri'` → Relationships: **Puri = [Married]** 10/10·10/10 · propose ซ้ำขึ้น `Proposal failed for 'puri'` (กฎ 1 คู่ ถูกต้อง)

> **หมายเหตุ runtime:** ที่ "ไม่เห็นปุ่ม" รอบก่อน เกิดจากตอนนั้นยังไม่ได้ยืนติด Puri ตัวจริงในซีน interior — เมื่อยืนติดใน `ShopInterior_Pharmacy` prompt ขึ้นและ flow ครบทั้งเส้น (ยืนยันด้วย Diagnose/Relationships panel)

## ✅ CLOSED — runtime manual ผ่านครบ ไม่ต้องแก้โค้ดเพิ่ม
