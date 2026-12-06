# AGENTS Guidelines

Purpose: keep AI/Cursor edits safe, reviewable, and consistent with runtime architecture.

## Feature freeze — balance and wiring only (owner, 2026-12-04)

**Do not add new systems.** The project already has more systems than are fully wired or tuned, so
the remaining work is balancing the game and connecting the systems that exist.

> เราจะไม่เพิ่มระบบแล้วนะ เพราะตอนนี้มันเยอะ เราจะปรับบาลานซ์เกมอย่างเดียวให้ระบบทุกระบบเชื่อมกันเท่านั้น

Before writing anything, classify the task:

| Kind | Proceed? |
|---|---|
| Tuning values, CSV rows, formulas | ✅ yes |
| Connecting two systems that already exist | ✅ yes |
| Fixing a bug in a shipped system | ✅ yes |
| A new system, mechanic, screen or file-of-its-own feature | ⛔ **ask the owner first** |

If a balance fix appears to need a new system, say so and ask — do not build it and explain
afterwards. Two features in one week were written before their intent was checked (the pen fence,
and C11 Hero City Defense against a retired plan section); this freeze is the response to that.

**A section in the Master Plan is not authorisation.** The plan is a design target and several of its
sections have been retired. Check `Doc/Dev/Project_Systems_Status.md` first, every time.

## ก่อนเสนอเปลี่ยนพฤติกรรมของระบบที่ทำงานอยู่ — 📗📙📕 "แผนว่าไง"

ห้ามเสนอเปลี่ยนพฤติกรรมของระบบที่รันอยู่แล้ว ก่อนจะตอบ 3 ข้อนี้ **พร้อมเลขหัวข้อ
และข้อความที่ยกมาจริง** ไม่ใช่สรุปจากความจำ:

📗 **แผนเขียนว่าอะไร** — ยกข้อความจาก Master Plan มาตรง ๆ พร้อมเลข §
   ถ้าหาไม่เจอ ให้พูดว่า "หาไม่เจอ" ห้ามเดา
📙 **โค้ดทำอะไรอยู่** — ชื่อไฟล์ + เลขบรรทัด
📕 **ขัดกันตรงไหน** — ถ้าแผนกับโค้ดตรงกัน **แปลว่าไม่ใช่บั๊ก อย่าแก้**

### ทำไมถึงมีกฎนี้

2026-12-05 มีการเสนอ "เก็บ opex เฉพาะวันที่มีรายได้" โดยอ่านแต่โค้ด ไม่ได้เปิดแผน
ของจริง §25 เขียนไว้ชัด **6 ที่** ว่า opex เก็บทุกวันรวมวัน AFK เพราะ**มันคือบทลงโทษ AFK
ที่ออกแบบไว้** — ไม่ใช่บั๊ก การแก้จึงถูก revert ทิ้ง (`9038904`)

สิ่งที่เสียไปไม่ใช่โค้ด แต่คือ **รอบเทสของ owner** ซึ่งแพงกว่ามาก

### ข้อยกเว้น

- แก้ค่าใน CSV / ตัวเลขบาลานซ์ → ไม่ต้องผ่านกฎนี้
- owner สั่งตรง ๆ → owner คือผู้ตัดสิน ไม่ต้องขอแผนมายืนยัน
- **`Doc/Dev/Project_Systems_Status.md` ชนะแผนเสมอ** — หลายหัวข้อในแผนถูกปิดไปแล้ว เช็กที่นี่ก่อน

## Do Not Modify Without Owner Approval

- `Assets/Scripts/Core/GameBootstrapper.cs`
- `Assets/Scripts/Core/SaveSystem.cs`
- `Assets/Scripts/Core/CsvDataLibrary.cs`
- `Assets/Scripts/Economy/LedgerSystem.cs`
- `Assets/Scripts/Economy/InventorySystem.cs`
- `Assets/Scripts/Economy/MarketSystem.cs`
- `Assets/Scripts/Hero/HeroRosterSystem.cs`
- `Assets/Scripts/Hero/HeroGradeExchangeSystem.cs`
- `Assets/Scripts/Economy/CityFinanceSystem.cs`

### Stabilized — UI Polish track OFFICIAL CLOSE (verified runtime 2026-06-23)

> Marriage / propose / hero-bag purchase flow ผ่าน EditMode 1142/1142 + PlayMode 44/44 + manual runtime แล้ว — แก้เฉพาะเมื่อ owner อนุมัติ (กัน regress flow ที่ verify ยากผ่าน automated test เพราะเป็น MonoBehaviour runtime)

- `Assets/Scripts/NPC/MarriageSystem.cs`
- `Assets/Scripts/NPC/ProposeInteraction.cs`
- `Assets/Scripts/NPC/WeddingShopNpc.cs`
- `Assets/Scripts/Inventory/MarriageWeddingRingInventoryBridge.cs`

## Allowed Changes

- UI layout/text/prefab hookups (`Assets/Scripts/UI/*`, scene UI objects)
- Art/audio/VFX assets and import settings under `Assets/Art/*`
- CSV tuning rows under `Assets/Resources/Data/*` (do not break parser contracts)
- Editor utilities and docs (`Assets/Scripts/Tools/Editor/*`, `Doc/*`)
- New tests under `Assets/Tests/Editor/*`

## Required Safety Checks After Changes

1. Lint changed files and fix introduced diagnostics.
2. Recheck duplicate C# filenames and class names.
3. Keep `Main.unity` wiring consistent with setup tooling/tests.
4. Keep docs in sync when behavior or setup steps change.
5. Do not push partially integrated systems.

## Runtime Integration Rules

- Prefer CSV-driven tuning over hardcoded balance values.
- Add fallbacks for missing scene references where practical.
- When adding UI features, also update scene setup tool and wiring tests.
- When adding gameplay behavior, add/extend editor tests for critical paths.
