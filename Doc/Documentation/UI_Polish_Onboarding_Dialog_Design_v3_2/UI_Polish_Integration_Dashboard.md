# UI Polish + Onboarding — Integration Dashboard

> **อัปเดต:** 2026-06-23 · **สถานะ:** 🎉 **UI Polish track OFFICIAL CLOSE (P1–P6)** · 🐞 F8/WeddingShop/Propose ✅ ปิดครบ  
> **Regression ล่าสุด (batch ของจริง):** **EditMode 1142/1142 · PlayMode 44/44 · 0 fail** (2026-06-23)  
> **Handoff (สลับบัญชี Cursor):** [`UI_Polish_Cursor_Account_Handoff.md`](UI_Polish_Cursor_Account_Handoff.md)  
> **Hub หลัก:** [`UI_Polish_Integration_Checkpoints.md`](UI_Polish_Integration_Checkpoints.md)  
> **แผน:** [`UI_Polish_Implementation_Plan_v1_0.md`](UI_Polish_Implementation_Plan_v1_0.md)

---

## ภาพรวมเร็ว

```
PF ✅  P1 ✅  P2 ✅  P3 ✅  P4 ✅  │  P5-A ✅  P5-B ✅  P5-C ✅  P5-D ✅  P5-E ✅  P5-F ✅  P6 ✅  │  NC ⏸
```

| ช่วง | สถานะ | Regression ล่าสุด |
|------|--------|-------------------|
| §P5 Dialog pool | P5-A–F ✅ | **1142 EM** |
| 🐞 Bug fixes | F8 ✅ · Wedding Shop ✅ · Propose ✅ | **1142 EM** |
| §P6 Regression close | 🎉 **OFFICIAL CLOSE** | **1142 EM · 44 PM** (batch) |

---

## ✅ ปิดแล้ว (OFFICIAL CLOSE)

| Slice | Checkpoint doc | สรุปสั้น |
|-------|----------------|----------|
| P5-E World events | [`UI_Polish_P5E_WorldEventNotification_Scope_Checkpoint.md`](UI_Polish_P5E_WorldEventNotification_Scope_Checkpoint.md) | Blood Moon · Festival · Kappa · Carbon · EN toast |
| P5-F NPC milestone | [`UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md`](UI_Polish_P5F_NPCRelationshipMilestone_Scope_Checkpoint.md) | heart up + marriage accept/reject toast (F.1/F.2a/F.2b ผ่าน) |
| 🐞 F8 → Hero Bag | [`Fix_F8_TestItemGranter_HeroBag_Checkpoint.md`](Fix_F8_TestItemGranter_HeroBag_Checkpoint.md) | F8 grant เข้า hero bag + แก้ id |
| 🐞 Wedding Shop → Hero Bag + hint | [`Fix_WeddingShop_HeroBag_Hint_Checkpoint.md`](Fix_WeddingShop_HeroBag_Hint_Checkpoint.md) | ซื้อ/ขายเข้า hero bag · ซ่อน hint ตอนเปิดร้าน · ring dual-source |
| 🐞 Propose proximity + wander pause | [`Fix_ProposeInteraction_Proximity_WanderPause_Checkpoint.md`](Fix_ProposeInteraction_Proximity_WanderPause_Checkpoint.md) | prompt ไม่ขึ้นใน Main · ขึ้นเมื่อใกล้ Puri จริง · NPC หยุดเดินตอน modal · propose → said yes |

---

## 🔄 ค้าง / ถัดไป

| ลำดับ | งาน | สถานะ |
|-------|-----|--------|
| **1** | §P6 Regression + OFFICIAL CLOSE | ⏳ เริ่มได้ |

---

**🎉 §P5-F + Wedding Shop + Propose fix CLOSED (manual ผ่านครบ 2026-06-23) — ถัดไป: §P6 Regression close**
