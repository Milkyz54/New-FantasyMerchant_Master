# UI Polish Path A — Cursor Account Handoff

> **วันที่:** 2026-06-23  
> **เครื่อง:** เดิม (`C:\New-FantasyMerchant_Master`) · **บัญชี Cursor:** ใหม่ (เปิดโฟลเดอร์เดิมแล้วอ่านไฟล์นี้)

---

## สถานะปัจจุบัน

```
PF ✅  P1 ✅  P2 ✅  P3 ✅  P4 ✅  │  P5-A✅ B✅ C✅ D✅ E✅ F✅  │  🐞 F8✅ WeddingShop✅ Propose✅  │  P6 ✅  │  NC ⏸
```

| รายการ | ค่า |
|--------|-----|
| Regression ล่าสุด (batch ของจริง 2026-06-23) | **EditMode 1142/1142 · PlayMode 44/44 · 0 fail** |
| งานค้าง | 🎉 **UI Polish track OFFICIAL CLOSE (P1–P6)** — เหลือเฉพาะ Phase NC (เลื่อนท้ายสุด) + MVP+ |
| Git commit | **ยังไม่ commit** — อย่า commit จนกว่ามิ้วจะสั่ง |

---

## Hub docs (อ่านตามลำดับ)

1. [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md) — source of truth
2. [`UI_Polish_Integration_Dashboard.md`](UI_Polish_Integration_Dashboard.md) — checklist มิ้ว
3. [`UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md`](UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md) — slice ปัจจุบัน
4. [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md) — P6 tables (OB-T01–T15, E-T01–T06)

---

## §P5-F — สิ่งที่ทำแล้ว (ไม่ต้องทำซ้ำ)

**Goal:** NPC Relationship Milestone toasts (Design §13.5–13.6)

| ไฟล์ | บทบาท |
|------|--------|
| `Assets/Scripts/UI/NPCRelationshipMilestoneRules.cs` | copy EN · heart / marriage |
| `Assets/Scripts/UI/NPCRelationshipMilestone.cs` | show toasts |
| `Assets/Scripts/UI/NPCRelationshipMilestoneHeartTrackRules.cs` | detect red-heart increase |
| `Assets/Scripts/UI/NPCRelationshipMilestoneHeartSubscribeBridge.cs` | `OnRelationshipChanged` |
| `Assets/Scripts/UI/NPCRelationshipMilestoneMarriageSubscribeBridge.cs` | `OnMarriageOccurred` |
| `Assets/Scripts/UI/NPCRelationshipMilestoneMarriageRejectBridge.cs` | propose fail toast |
| `Assets/Tests/Editor/NPCRelationshipMilestoneRulesTests.cs` | 4 EditMode tests |

**Surgical touch:** `ProposeInteraction.cs` → reject เรียก `NPCRelationshipMilestoneMarriageRejectBridge.TryShowRejected()`

**Regression คาดหวัง:** EditMode **1133/1133** (1129 + 4) · PlayMode **44/44**

---

## ขั้นตอนถัดไป (agent / มิ้ว)

### 1. EditMode regression

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.12f1\Editor\Unity.exe" `
  -batchmode -nographics `
  -projectPath "C:\New-FantasyMerchant_Master" `
  -runTests -testPlatform EditMode `
  -testResults "C:\New-FantasyMerchant_Master\TestResults-P5F-FullEditMode.xml" `
  -logFile "C:\New-FantasyMerchant_Master\UnityTest-P5F-FullEditMode.log" `
  -quit
```

Filter เร็ว: `NPCRelationshipMilestoneRulesTests` → **4/4**

### 2. PlayMode manual (miu)

| # | ทดสอบ | Pass เมื่อ |
|---|--------|------------|
| F.1 | ให้ของขวัญ Puri จน red heart ขึ้น | Toast: `Relationship improved! Puri — ❤️ n/10` |
| F.2a | ขอแต่งงานสำเร็จ (pink 10 + Wedding Ring) | Toast: `said yes!` |
| F.2b | ขอแต่งงานไม่ผ่าน (pink < 10) | Toast: `Too soon...` |

### 3. ปิด §P5-F (หลัง manual ผ่าน)

- [ ] ติ๊ก manual ใน `UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md` → **OFFICIAL CLOSE**
- [ ] อัปเดต `UI_Polish_Integration_Checkpoints.md` + `UI_Polish_Integration_Dashboard.md`
- [ ] Regression sign-off: **1133 EM · 44 PM**

### 4. §P6 — Regression + OFFICIAL CLOSE ทั้ง UI Polish track

- รัน OB-T01–T15 + E-T01–T06 ตาม Plan Phase 6
- EditMode baseline 729+ (project ปัจจุบัน ~1133)
- PlayMode 44/44
- ติ๊ก OFFICIAL CLOSE ใน checkpoints + อัปเดต `AGENTS.md` frozen list (หลัง miu sign-off)

**⏸ STOP หลังแต่ละ slice** — EditMode → manual PlayMode → หยุดรอ sign-off

---

## กฎสำคัญ (AGENTS.md)

**ห้ามแก้โดยไม่ได้รับอนุญาต:**

- `GameBootstrapper.cs`, `SaveSystem.cs`, `CsvDataLibrary.cs`
- `LedgerSystem.cs`, `InventorySystem.cs`, `MarketSystem.cs`
- `HeroRosterSystem.cs`, `HeroGradeExchangeSystem.cs`, `CityFinanceSystem.cs`

**แนวทาง:** ระบบใหม่ → ไฟล์ใหม่ · แก้ stable system น้อยที่สุด · ใช้ **bridge** pattern

---

## คีย์ลัด / เครื่องมือ manual (จาก slice ก่อนหน้า)

| คีย์ | ใช้ |
|------|-----|
| **C** | City Dashboard — Net Carbon |
| **Shift+8** | Force Night Festival (Editor, P5-E) |
| **Shift+]** | +1 ชม. |
| **I** | Hero bag — วาง building |

---

## Prompt สำหรับ Cursor chat ใหม่ (copy-paste)

```
โปรเจกต์: C:\New-FantasyMerchant_Master (Unity 6, UI Polish Path A)

อ่านก่อน:
Doc/Documentation/UI_Polish_Onboarding_Dialog_Design_v3_2/UI_Polish_Cursor_Account_Handoff.md
Doc/Documentation/UI_Polish_Onboarding_Dialog_Design_v3_2/UI_Polish_Integration_Checkpoints.md

สถานะ: P5-A–E OFFICIAL CLOSE แล้ว · P5-F code + 4 EM tests แล้ว · รอ manual + close

ทำต่อ:
1) Regression 1133 EM / 44 PM
2) Manual P5-F (Puri gift, marriage accept/reject toasts)
3) OFFICIAL CLOSE P5-F docs
4) เริ่ม §P6

กฎ: AGENTS.md frozen files · bridge pattern · อย่า commit จนกว่าจะสั่ง · STOP หลัง slice checklist
```

---

*Handoff สร้างเมื่อสลับบัญชี Cursor บนเครื่องเดิม — ไม่ต้อง sync ข้ามเครื่อง*
