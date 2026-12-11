# Dungeon Survivor — GI245 Pillar 1 Sample Project

โปรเจกต์ Unity 6 (`6000.5.5f1` URP) สำหรับวิชา **GI245 Game Programming 2** (เสาที่ 1: Architecture)

---

## โครงสร้าง Branch & Tag แบบ Week-Pairing (`w<N>-starter` ↔ `w<N>-final`)

แต่ละสัปดาห์มีคู่ Branch/Tag สำหรับ **จุดเริ่มต้น (Starter)** และ **เฉลยจบสัปดาห์ (Final)**:

| สัปดาห์ | Starter Branch / Tag | Final Branch / Tag | สถานะ & คำอธิบาย |
| :---: | :--- | :--- | :--- |
| **Week 1** | `w1-starter` *(ตรงกับ `main`)* | `w1-final` | `w1-starter` มี Bug Seeds `BS-01`..`BS-09` → `w1-final` แยก God-Class / Player และปิด `BS-03` |
| **Week 2** | `w2-starter` | `w2-final` | Event Channels, Manual DI, EnemyDataSO และ Enemy Runtime Set |
| **Week 3** | `w3-starter` | `w3-final` *(Planned)* | `w3-starter` ใช้ commit เดียวกับ `w2-final` เป็นฐานสำหรับ State Machine, Factory + ObjectPool และ Command |
| **Week 4** | `w4-starter` *(Planned)* | `w4-final` *(Planned)* | `w4-starter` แตกจาก `w3-final` (Mid-Project Requirement Change) |

> **หลักการสำคัญ:** โดยปกติ `w<N>-final` และ `w<N+1>-starter` จะชี้ไปที่โค้ดชุดเดียวกันทุกประการ ยกเว้นเมื่อสัปดาห์ถัดไปต้องเติมไฟล์ตั้งต้นหรือ Asset เพิ่ม (เช่น โมเดลศัตรูใหม่หรือ Prefab เสริม) จึงเพิ่มเฉพาะบน `w<N+1>-starter` โดยไม่ย้อนแก้ประวัติของ `w<N>-final`

---

## สำหรับนักศึกษา (วิธีเริ่มใช้งานและสลับสัปดาห์)

1. **เปิดโปรเจกต์ด้วย Unity `6000.5.5f1`** (ผ่าน Unity Hub → Add project from disk)
2. **เปิด Scene:** `Assets/Scenes/ArenaScene.unity`
3. **การควบคุมในเกม:**
   - `WASD` / Arrow Keys: เคลื่อนที่
   - `Left Mouse`: ยิง Arcane Bolt (เล็งตามเมาส์)
   - `Q`: สกิล Arcane Nova (AOE รอบตัว)
   - `R` (เมื่อ Game Over): Reload Scene
4. **กรณีต้องการ Sync จุดเริ่มต้นของสัปดาห์ใหม่:**
   ```bash
   git fetch --all --tags
   git checkout -b my-w2-work w2-starter
   ```

---

## ตัวอย่างเสริม Week 2 · PlayerEventChannelSO

`Assets/Events/PlayerEvents.asset` รวม `HpChanged` (ส่ง HP ล่าสุดเป็น `int`) และ `Died` (ไม่มี payload) ไว้ใน Asset เดียว เป็นทางเลือกสำหรับ Event ที่อยู่ในระบบ Player เดียวกัน

ถ้าลองปรับ `ArenaScene` ให้ใช้ตัวอย่างนี้ ให้กำหนด `PlayerEvents.asset` ให้ทั้งสาม Component และแก้จุดเชื่อม Event ดังนี้

| Component | จุดเชื่อมกับ PlayerEventChannelSO |
| --- | --- |
| `PlayerHealth` | หลังอัปเดต HP และสถานะตาย ให้เรียก `RaiseHpChanged(CurrentHp)` และเรียก `RaiseDied()` ครั้งเดียวเมื่อผู้เล่นตาย |
| `HpHud` | subscribe `HpChanged` ใน `OnEnable` และ unsubscribe ใน `OnDisable` จากนั้นอ่าน HP ปัจจุบันจาก `PlayerHealth` ตอนเปิด HUD |
| `GameOverHud` | subscribe `Died` ใน `OnEnable` และ unsubscribe ใน `OnDisable` พร้อมอ่าน `PlayerHealth.IsDead` ตอนเปิด HUD |

`ArenaScene` ที่มากับเฉลยใช้ `HpChanged.asset` และ `PlayerDied.asset` แยกกันตามขั้นตอนในบทความ Part B

---

## สำหรับผู้สอน (Progressive Weekly Push — กันเด็กเห็นเฉลยล่วงหน้า)

เวลา Push ขึ้น GitHub ให้ทยอย Push เฉพาะ Branch/Tag ของสัปดาห์นั้นๆ:

- **ก่อนคาบ Week 1:**
  ```bash
  git push origin main w1-starter
  git push origin tag w1-starter
  ```
- **หลังจบ Week 1 / ก่อนคาบ Week 2:**
  ```bash
  git push origin w1-final w2-starter
  git push origin tag w1-final tag w2-starter
  ```
- **สัปดาห์ถัดๆ ไป:** ทำซ้ำแบบเดียวกันกับ `w2-final` / `w3-starter` และ `w3-final` / `w4-starter`

---

## Asset Attribution

- 3D Models & Textures: **KayKit** (`KayKit-Character-Pack-Adventures-1.0`, `KayKit-Character-Pack-Skeletons-1.0`, `KayKit-Dungeon-Remastered-1.0`) — **CC0 1.0 Universal** (ดู `Assets/Art/KayKit/LICENSE_CC0.txt`)
- Audio SFX: Procedural 16-bit PCM WAV (`Assets/Audio/`)
