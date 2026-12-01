# ขั้นตอนที่ 4: Source Code และ REST API

โค้ดทั้งหมดอยู่ในโฟลเดอร์ `src/` ทุกไฟล์มีคอมเมนต์ภาษาไทยอธิบายจุดสำคัญ เอกสารนี้สรุปว่าแต่ละส่วนอยู่ที่ไหนและทำงานอย่างไร

## 4.1 แผนที่ไฟล์ตาม Layer

| Layer | ไฟล์ | หน้าที่ |
|---|---|---|
| Shared | `Dtos/*.cs` | DTO ที่ส่งผ่าน REST API พร้อม Validation Attribute และข้อความภาษาไทย |
| Data Access | `Entities/*.cs` | POCO 6 ตัว + `BaseEntity` |
| Data Access | `Configurations/*.cs` | Fluent API: ความยาวคอลัมน์, Unique Index, ความสัมพันธ์, ON DELETE |
| Data Access | `AppDbContext.cs` | DbSet + เติม `CreatedAt` / `UpdatedAt` / `TaggedAt` อัตโนมัติ |
| Data Access | `Repositories/*.cs` | Query ทั้งหมดของระบบ (ค้นหา ILIKE, กรองแท็ก, นับจำนวน, `ExecuteUpdate` เพิ่มยอดวิว) |
| Data Access | `Seed/DataSeeder.cs` | ข้อมูลตัวอย่างสำหรับเดโม่ |
| Domain (Api) | `Services/*.cs` | Business Logic: ตรวจสิทธิ์เจ้าของ/Admin, ทำความสะอาดแท็ก, ประกอบ Comment Tree, Hash รหัสผ่าน, ออก JWT |
| Domain (Api) | `Controllers/*.cs` | REST Endpoint (ด้านล่าง) |
| Domain (Api) | `Infrastructure/GlobalExceptionHandler.cs` | แปลง Exception → HTTP Status + ProblemDetails |
| Presentation (Web) | `Services/WebboardApiClient.cs` | เรียก REST API ทุกตัวด้วย HttpClient และแปลง Error เป็น `ApiException` |
| Presentation (Web) | `Controllers/*.cs` | MVC Controller: รับฟอร์ม → เรียก ApiClient → ส่ง ViewModel ให้ View |
| Presentation (Web) | `Views/**/*.cshtml` | Razor + Bootstrap 5 |
| Presentation (Web) | `Views/Topics/_Comment.cshtml` | Partial View ที่เรียกตัวเองซ้ำ (Recursive) เพื่อแสดง Nested Comment ทุกชั้น |

## 4.2 REST API Endpoints

| Method | Endpoint | ต้องล็อกอิน | คำอธิบาย |
|---|---|---|---|
| POST | `/api/auth/register` | | สมัครสมาชิก → คืน JWT |
| POST | `/api/auth/login` | | เข้าสู่ระบบด้วยชื่อผู้ใช้หรืออีเมล → คืน JWT |
| GET | `/api/auth/me` | ✔ | ข้อมูลผู้ใช้ปัจจุบัน |
| GET | `/api/rooms` | | ห้องทั้งหมด + จำนวนกระทู้ |
| GET | `/api/rooms/{slug}` | | ข้อมูลห้อง |
| GET | `/api/tags` | | แท็กทั้งหมด เรียงตามความนิยม |
| GET | `/api/topics?room=&tag=&search=&authorId=&page=&pageSize=` | | ค้นหา/กรอง/แบ่งหน้า (ปักหมุดขึ้นก่อน) |
| GET | `/api/topics/{id}?incrementView=true` | | กระทู้ + ความเห็นแบบต้นไม้ (+1 ยอดวิว) |
| POST | `/api/topics` | ✔ | ตั้งกระทู้ (หัวข้อ, เนื้อหา, ห้อง, แท็ก) |
| PUT | `/api/topics/{id}` | ✔ เจ้าของ/Admin | แก้ไขกระทู้ |
| DELETE | `/api/topics/{id}` | ✔ เจ้าของ/Admin | ลบกระทู้ (ความเห็นถูกลบตาม) |
| PUT | `/api/topics/{id}/pin` | ✔ Admin | ปักหมุด / ยกเลิกปักหมุด |
| GET | `/api/topics/{topicId}/comments` | | ความเห็นทั้งหมดแบบต้นไม้ |
| POST | `/api/topics/{topicId}/comments` | ✔ | เขียนความเห็น (ใส่ `parentCommentId` = ตอบกลับ) |
| PUT | `/api/comments/{id}` | ✔ เจ้าของ/Admin | แก้ไขความเห็น |
| DELETE | `/api/comments/{id}` | ✔ เจ้าของ/Admin | ลบความเห็น (ความเห็นย่อยถูกลบตาม) |
| GET | `/health` | | Health Check |

ตัวอย่าง Response ของ Nested Comment (`GET /api/topics/2`)

```json
{
  "id": 2,
  "title": "แนะนำโน้ตบุ๊กสำหรับเขียนโปรแกรม งบไม่เกิน 35,000 บาท",
  "authorName": "สมชาย ใจดี",
  "createdAt": "2026-11-25T15:01:31Z",
  "tags": ["คำถาม", "แนะนำ"],
  "comments": [
    {
      "id": 1, "parentCommentId": null, "authorName": "ณัฐพงศ์ Dev",
      "content": "แนะนำแรม 16GB ขั้นต่ำครับ...",
      "replies": [
        {
          "id": 8, "parentCommentId": 1, "authorName": "สุดา รักเรียน",
          "content": "32GB เกินงบไหมคะ...",
          "replies": [
            { "id": 11, "parentCommentId": 8, "authorName": "ณัฐพงศ์ Dev", "content": "หาได้ครับ...", "replies": [] }
          ]
        }
      ]
    }
  ]
}
```

รหัส Error ที่ API ส่งกลับ (รูปแบบ ProblemDetails / RFC 7807)

| Status | ตัวอย่างสถานการณ์ | `detail` |
|---|---|---|
| 400 | กรอกหัวข้อสั้นเกินไป | `errors.Title: ["หัวข้อต้องยาว 5-200 ตัวอักษร"]` |
| 401 | รหัสผ่านผิด / ไม่ได้แนบ Token | `ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง` |
| 403 | แก้กระทู้ของคนอื่น | `คุณไม่มีสิทธิ์แก้ไขกระทู้นี้ (ทำได้เฉพาะเจ้าของหรือผู้ดูแลระบบ)` |
| 404 | เปิดกระทู้ที่ถูกลบแล้ว | `ไม่พบกระทู้ที่ต้องการ (อาจถูกลบไปแล้ว)` |
| 409 | สมัครด้วยชื่อผู้ใช้ซ้ำ | `ชื่อผู้ใช้นี้มีผู้ใช้งานแล้ว` |

## 4.3 หน้าเว็บ (MVC Routes)

| URL | หน้า |
|---|---|
| `/` | กระทู้ล่าสุดทุกห้อง (+ `?search=` ค้นหา, `?page=` แบ่งหน้า) |
| `/rooms/{slug}` | กระทู้ในห้อง เช่น `/rooms/technology` |
| `/tags/{name}` | กระทู้ที่ติดแท็ก เช่น `/tags/คำถาม` |
| `/topics/{id}` | อ่านกระทู้ + ความเห็นแบบ Nested + ฟอร์มตอบกลับ |
| `/topics/create` | ตั้งกระทู้ |
| `/topics/{id}/edit` | แก้ไขกระทู้ |
| `/account/login`, `/account/register` | เข้าสู่ระบบ / สมัครสมาชิก |
| `/about` | อธิบายสถาปัตยกรรมและบัญชีทดลอง (ใช้ตอนพรีเซนต์) |
| `/swagger` | Swagger UI ของ REST API (ผ่าน Proxy) |

## 4.4 จุดออกแบบที่น่าอธิบายในรายงาน

1. **Nested Comment แบบ O(n)**: Repository ดึงความเห็นทั้งกระทู้ใน Query เดียว แล้ว `TopicService.BuildCommentTree()` ใช้ Dictionary จับคู่ลูกกับแม่ ไม่ต้อง Query ซ้ำทีละชั้น ส่วนหน้าเว็บใช้ Partial View ที่เรียกตัวเองซ้ำ
2. **อัปเดตแท็กแบบ Diff**: ตอนแก้ไขกระทู้ ลบเฉพาะแท็กที่ถูกเอาออก เพิ่มเฉพาะแท็กใหม่ และสร้าง Tag ใหม่ให้อัตโนมัติถ้ายังไม่มี (`TagRepository.GetOrCreateAsync`)
3. **ตรวจสิทธิ์ 2 ชั้น**: หน้าเว็บซ่อนปุ่มแก้ไข/ลบถ้าไม่ใช่เจ้าของ แต่ API ก็ตรวจซ้ำเสมอ (`TopicService.EnsureCanModify`) เพราะผู้ใช้อาจยิง API ตรงได้
4. **ความปลอดภัย**: รหัสผ่าน Hash ด้วย PBKDF2 (`PasswordHasher`), JWT อายุ 7 วัน, Cookie แบบ HttpOnly, ทุกฟอร์มมี Anti-Forgery Token, ป้องกัน Open Redirect ตอนล็อกอิน
5. **ยอดวิวไม่ชนกัน**: ใช้ `ExecuteUpdateAsync(ViewCount + 1)` ให้ฐานข้อมูลบวกเลขเอง ไม่ต้องอ่านแล้วเขียนกลับ
6. **รองรับ Cloud**: อ่าน Connection String ได้ทั้งแบบ ADO.NET และ URL (`postgresql://`), `EnableRetryOnFailure` รองรับ Neon ที่ตื่นจาก Sleep, Auto-Migrate ตอนเริ่มรัน

## 4.5 ผลการทดสอบ

ทดสอบบน .NET SDK 10.0.404 + PostgreSQL 16

| กรณีทดสอบ | ผลลัพธ์ |
|---|---|
| Build ทั้ง Solution | ผ่าน (0 Warning, 0 Error) |
| Auto-Migrate + Seed บนฐานข้อมูลว่าง | สร้าง 6 ตาราง + ข้อมูลตัวอย่างครบ |
| กรองตามห้อง / แท็ก (`#DotNet` → `dotnet`) / ค้นหา ILIKE | ผ่าน |
| อ่านกระทู้ → ความเห็นซ้อน 3 ชั้นถูกต้อง, ยอดวิว +1 | ผ่าน |
| สมัครสมาชิก, ชื่อผู้ใช้ซ้ำ → 409, รหัสผ่านผิด → 401 | ผ่าน |
| ตั้งกระทู้พร้อมแท็กซ้ำ/มี # → แท็กถูกทำความสะอาด | ผ่าน |
| แก้ไขกระทู้ เปลี่ยนห้อง + แท็ก → `updated_at` ถูกเติม | ผ่าน |
| ตอบกลับความเห็น, ตอบกลับความเห็นของกระทู้อื่น → 400 | ผ่าน |
| ลบความเห็นแม่ → ความเห็นย่อยหายตาม (CASCADE) | ผ่าน |
| แก้/ลบกระทู้ของคนอื่น → 403, ปักหมุดโดยสมาชิก → 403, ไม่ล็อกอิน → 401 | ผ่าน |
| หน้าเว็บ: ล็อกอิน → ตั้งกระทู้ → คอมเมนต์ → ตอบกลับ → แก้ไข → ลบ | ผ่าน |
| หน้าเว็บ: Token หมดอายุ → เด้งไปหน้าล็อกอินพร้อมข้อความ | ผ่าน |
| จำลอง Container (start.sh) + Connection String แบบ `postgresql://` | ผ่าน (`/`, `/swagger`, `/api/*`, `/health` ตอบ 200) |
