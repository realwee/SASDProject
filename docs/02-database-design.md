# ขั้นตอนที่ 2: Database Design (ER Diagram & Schema)

ฐานข้อมูล: **PostgreSQL** ชื่อฐานข้อมูล `sasd_webboard` (Local) หรือฐานข้อมูลบน Neon.tech (Cloud)
ชื่อตารางและคอลัมน์ใช้รูปแบบ **snake_case** ตามธรรมเนียมของ PostgreSQL (EF Core แปลงจากชื่อ C# ให้อัตโนมัติ เช่น `ParentCommentId` → `parent_comment_id`)

## 2.1 ER Diagram

```mermaid
erDiagram
    users ||--o{ topics : "ตั้งกระทู้ (author_id)"
    users ||--o{ comments : "เขียนความเห็น (author_id)"
    rooms ||--o{ topics : "มีกระทู้ (room_id)"
    topics ||--o{ comments : "มีความเห็น (topic_id)"
    comments |o--o{ comments : "ตอบกลับ (parent_comment_id)"
    topics ||--o{ topic_tags : "ติดแท็ก"
    tags ||--o{ topic_tags : "ถูกใช้ใน"

    users {
        int id PK
        varchar(50) username UK
        varchar(256) email UK
        varchar(500) password_hash
        varchar(100) display_name
        varchar(20) role "Member / Admin"
        timestamptz created_at
        timestamptz updated_at "nullable"
    }

    rooms {
        int id PK
        varchar(100) name UK
        varchar(100) slug UK
        varchar(500) description "nullable"
        varchar(50) icon "nullable"
        int display_order
        timestamptz created_at
        timestamptz updated_at "nullable"
    }

    topics {
        int id PK
        varchar(200) title
        text content
        int view_count "default 0"
        boolean is_pinned "default false"
        int room_id FK
        int author_id FK
        timestamptz created_at
        timestamptz updated_at "nullable"
    }

    comments {
        int id PK
        varchar(5000) content
        int topic_id FK
        int author_id FK
        int parent_comment_id FK "nullable, self-reference"
        timestamptz created_at
        timestamptz updated_at "nullable"
    }

    tags {
        int id PK
        varchar(50) name UK
        timestamptz created_at
        timestamptz updated_at "nullable"
    }

    topic_tags {
        int topic_id PK, FK
        int tag_id PK, FK
        timestamptz tagged_at
    }
```

## 2.2 คำอธิบายตาราง

| ตาราง | Entity (C#) | คำอธิบาย |
|---|---|---|
| `users` | `User` | สมาชิกเว็บบอร์ด เก็บรหัสผ่านแบบ Hash เท่านั้น, `role` เก็บเป็นข้อความ `Member` / `Admin` |
| `rooms` | `Room` | ห้อง/หมวดหมู่ เช่น ห้องเทคโนโลยี, `slug` ใช้ทำ URL สวย ๆ เช่น `/rooms/technology` |
| `topics` | `Topic` | กระทู้ มีหัวข้อ, เนื้อหา, ผู้ตั้ง (`author_id`), ห้อง (`room_id`), วันเวลา (`created_at`/`updated_at`), ยอดเข้าชม และการปักหมุด |
| `comments` | `Comment` | ความเห็นในกระทู้ ถ้า `parent_comment_id` เป็น NULL คือความเห็นหลัก ถ้ามีค่าคือความเห็นย่อย |
| `tags` | `Tag` | แท็ก เช่น `คำถาม`, `รีวิว`, `ข่าวสาร` (เก็บโดยไม่มี `#`) |
| `topic_tags` | `TopicTag` | ตารางกลางของ Many-to-Many ระหว่าง `topics` กับ `tags` |

## 2.3 ความสัมพันธ์ (Relationships) และเหตุผลการออกแบบ

| ความสัมพันธ์ | ประเภท | FK | ON DELETE | เหตุผล |
|---|---|---|---|---|
| Room → Topics | One-to-Many | `topics.room_id` | RESTRICT | ห้ามลบห้องที่ยังมีกระทู้ ป้องกันกระทู้หายทั้งห้อง |
| User → Topics | One-to-Many | `topics.author_id` | RESTRICT | ห้ามลบผู้ใช้ที่ยังมีกระทู้ เพื่อเก็บประวัติ |
| User → Comments | One-to-Many | `comments.author_id` | RESTRICT | เหตุผลเดียวกับด้านบน |
| Topic → Comments | One-to-Many | `comments.topic_id` | CASCADE | ลบกระทู้แล้วความเห็นทั้งหมดถูกลบตาม |
| Comment → Replies | **Self-Referencing** One-to-Many | `comments.parent_comment_id` | CASCADE | ลบความเห็นแม่แล้วความเห็นย่อยถูกลบตาม (Nested Comment) |
| Topic ↔ Tag | **Many-to-Many** ผ่าน `topic_tags` | `topic_id`, `tag_id` | CASCADE ทั้งสองข้าง | ลบกระทู้หรือแท็ก ลบแค่ "การจับคู่" ไม่ลบอีกฝั่ง |

### Nested Comment ทำงานอย่างไร

```text
กระทู้ #1  "แนะนำโน้ตบุ๊กสำหรับเขียนโปรแกรม"
├── ความเห็น id=1  (parent_comment_id = NULL)  "ลอง MacBook Air M4 ครับ"
│   ├── ความเห็น id=3  (parent_comment_id = 1)  "แรม 16GB พอไหมครับ"
│   │   └── ความเห็น id=4  (parent_comment_id = 3)  "พอครับ ถ้าไม่ได้รัน VM"
│   └── ความเห็น id=5  (parent_comment_id = 1)  "+1 แบตอึดมาก"
└── ความเห็น id=2  (parent_comment_id = NULL)  "ThinkPad ก็ดีครับ"
```

ทุกความเห็น (รวมถึงความเห็นย่อย) จะเก็บ `topic_id` ไว้ด้วย ทำให้ดึงความเห็นทั้งกระทู้ได้ด้วย Query เดียว (`WHERE topic_id = @id`) แล้วค่อยประกอบเป็นต้นไม้ (Tree) ในชั้น Service ซึ่งเร็วกว่าการ Query ซ้อนทีละชั้น

## 2.4 Index และ Constraint

| Index | ประเภท | ใช้กับ |
|---|---|---|
| `ix_users_username`, `ix_users_email` | UNIQUE | สมัครสมาชิกห้ามซ้ำ, Login |
| `ix_rooms_name`, `ix_rooms_slug` | UNIQUE | ชื่อห้องและ URL ห้ามซ้ำ |
| `ix_tags_name` | UNIQUE | แท็กห้ามซ้ำ |
| `pk_topic_tags (topic_id, tag_id)` | Composite PK | กระทู้เดียวติดแท็กเดิมซ้ำไม่ได้ |
| `ix_topic_tags_tag_id` | INDEX | กรองกระทู้ตามแท็ก |
| `ix_topics_room_id_created_at` | INDEX | หน้ารายการกระทู้ในห้อง เรียงจากใหม่ไปเก่า |
| `ix_comments_topic_id_created_at` | INDEX | ดึงความเห็นทั้งกระทู้เรียงตามเวลา |
| `ix_comments_parent_comment_id` | INDEX | หาความเห็นย่อย |

## 2.5 SQL Schema

ไฟล์ [`database/schema.sql`](database/schema.sql) คือ SQL ที่ EF Core สร้างจริงจากโค้ด (คำสั่ง `dotnet ef dbcontext script`) ใช้แนบในรายงานได้ทันที ในการใช้งานจริงไม่ต้องรันไฟล์นี้เอง เพราะระบบจะสร้างตารางผ่าน EF Core Migration อัตโนมัติตอนเริ่มรัน (ขั้นตอนที่ 3)

## 2.6 การตัดสินใจออกแบบที่สำคัญ

1. **ใช้ `TopicTag` เป็น Entity แยก** แทนการให้ EF Core สร้างตารางกลางเอง เพื่อให้เห็นตาราง `topic_tags` ใน ER Diagram ชัดเจนตามโจทย์ และเก็บ `tagged_at` ได้
2. **เวลาทั้งหมดเก็บเป็น UTC (`timestamptz`)** แล้วค่อยแปลงเป็นเวลาไทยตอนแสดงผล ป้องกันปัญหาเวลาเพี้ยนเมื่อ Server บน Cloud อยู่ต่างประเทศ
3. **`created_at` / `updated_at` เติมอัตโนมัติ** ใน `AppDbContext.SaveChangesAsync()` ชั้น Service ไม่ต้องเขียนซ้ำ
4. **ใช้ Integer Identity เป็น PK** อ่านง่าย เหมาะกับ URL เช่น `/topics/15`
5. **Fluent API แยกไฟล์ต่อ Entity** (`Configurations/`) ทำให้ Entity เป็น POCO สะอาด ไม่มี Attribute ปน และ `AppDbContext` สั้น
