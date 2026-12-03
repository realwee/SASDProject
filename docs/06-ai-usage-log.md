# ขั้นตอนที่ 6: รายงานการใช้ AI (AI Usage Log)

> เอกสารนี้สรุปตามความจริงว่าใช้ AI ช่วยในส่วนใด ผลเป็นอย่างไร และตรวจสอบ/แก้ไขอะไรบ้าง
> ส่วนที่ 6.5 เป็นส่วนที่ **ผู้จัดทำต้องกรอกเอง** หลังจากตรวจทานโค้ดและทดลองรันด้วยตนเอง

## 6.1 ข้อมูลทั่วไป

| หัวข้อ | รายละเอียด |
|---|---|
| เครื่องมือ AI | Claude (Anthropic) รุ่น Claude Opus 5.5 ผ่าน Claude.ai (Projects / Claude Code) |
| ช่วงเวลาที่ใช้ | 1 ธันวาคม 2569 |
| รูปแบบการใช้ | ให้ AI สวมบทบาท Senior .NET Software Architect ออกแบบสถาปัตยกรรม เขียนโค้ด ทดสอบ และเขียนเอกสาร ทีละขั้นตอน |

## 6.2 Prompt หลักที่ใช้

ใช้ Prompt แบบ Role Prompting กำหนดให้ AI เป็น "Senior Full-Stack .NET Software Architect & DevOps Engineer" พร้อมระบุ

- Tech Stack บังคับ: ASP.NET Core MVC (Presentation), ASP.NET Core Web API (Domain), EF Core (Data Access), PostgreSQL
- โจทย์ C: Webboard App ฟีเจอร์ขั้นต่ำ (Topic CRUD, Comment) และฟีเจอร์เสริม (Nested Comment, Tag, Room, ระบบผู้ใช้)
- Deliverables 6 ข้อ: โครงสร้าง Solution, Database Design, Setup Guide, Full Source Code, คู่มือ Deploy (Dockerfile + Neon + Render), AI Usage Log
- ให้ทำทีละขั้นตอน เริ่มจากขั้นตอนที่ 1–2 ก่อน แล้วจึงสั่งให้ทำส่วนที่เหลือให้ครบ

## 6.3 ส่วนที่ AI ช่วยทำ และผลลัพธ์

| # | งาน | สิ่งที่ AI ทำ | ผลลัพธ์ |
|---|---|---|---|
| 1 | ออกแบบสถาปัตยกรรม | เสนอแยก 4 โปรเจกต์ (Shared, DataAccess, Api, Web) และให้ Web ไม่อ้างอิง DataAccess เพื่อบังคับให้ทุกอย่างผ่าน REST API | ได้ Layered Architecture ที่ทิศทาง Dependency ชัดเจน (ดู `01-architecture.md`) |
| 2 | ออกแบบฐานข้อมูล | ออกแบบ 6 ตาราง, ER Diagram (Mermaid), เลือก ON DELETE ของแต่ละความสัมพันธ์พร้อมเหตุผล, ใช้ snake_case และ timestamptz | `02-database-design.md` + `schema.sql` ที่สร้างจาก EF Core จริง |
| 3 | Entities + DbContext | เขียน Entity, Fluent API แยกไฟล์, Self-Referencing Comment, Many-to-Many ผ่าน `TopicTag`, เติมเวลาอัตโนมัติใน SaveChanges | Build ผ่าน |
| 4 | Repositories + Seed + Migration | เขียน Repository 5 ตัว, DataSeeder (ผู้ใช้/ห้อง/แท็ก/กระทู้/ความเห็นซ้อน), สร้าง Migration `InitialCreate` | ฐานข้อมูลว่างถูกสร้างและมีข้อมูลตัวอย่างครบเมื่อรัน |
| 5 | Web API | Services (Business Logic), Controllers, JWT, Swagger, CORS, Global Exception Handler, Auto-Migrate | ทดสอบ Endpoint ทั้งหมดด้วย curl ผ่าน (ดู `04-source-code.md` ข้อ 4.5) |
| 6 | MVC + UI | ApiClient (HttpClient), Cookie Auth เก็บ JWT, Controllers, Razor Views + Bootstrap 5, Recursive Partial สำหรับ Nested Comment, แสดงเวลาไทย พ.ศ. | ทดสอบการใช้งานจริงผ่านหน้าเว็บครบทุกฟีเจอร์ |
| 7 | Deploy | Dockerfile แบบ Multi-stage, `start.sh` รัน 2 โปรเจกต์ใน Container เดียว, รองรับ Connection String แบบ URL ของ Neon, `render.yaml` | จำลองการรันแบบ Container ในเครื่องผ่าน |
| 8 | เอกสาร | เขียนเอกสาร 01–06 เป็นภาษาไทย | ใช้ประกอบรายงานได้ |

## 6.4 การตรวจสอบและแก้ไขระหว่างพัฒนา (ปัญหาที่เจอจริง)

AI ไม่ได้เขียนครั้งเดียวแล้วจบ แต่ Build และรันทดสอบกับ PostgreSQL 16 จริงหลังเขียนแต่ละส่วน ปัญหาที่พบและวิธีแก้มีดังนี้

| # | ปัญหาที่พบ | สาเหตุ | วิธีแก้ |
|---|---|---|---|
| 1 | ติดตั้ง Npgsql/EF Core ไม่ได้ (NU1202) | NuGet เลือกเวอร์ชันล่าสุด 11.0 ซึ่งรองรับเฉพาะ .NET 11 | ระบุเวอร์ชัน 10.x ให้ตรงกับ .NET 10 ทุกแพ็กเกจ |
| 2 | คำสั่ง `dotnet ef` ใช้ไม่ได้ | ไม่มีแพ็กเกจ `Microsoft.EntityFrameworkCore.Design` ในโปรเจกต์ที่ใช้เป็น Startup | ย้ายแพ็กเกจไปไว้ที่ DataAccess และเพิ่ม `AppDbContextFactory` ให้ Migration รันได้โดยไม่ต้องพึ่ง Api |
| 3 | `GET /api/tags` ตอบ 500 | EF Core แปลง `OrderBy` บน property ของ record ที่ Select มาแล้วเป็น SQL ไม่ได้ | เปลี่ยนให้ `OrderBy` บน Entity ก่อนแล้วค่อย `Select` |
| 4 | Warning NU1510 | ใส่แพ็กเกจ `Microsoft.Extensions.Identity.Core` ซ้ำกับที่มีใน Shared Framework | ลบ PackageReference ออก |
| 5 | ภาษาไทยใน HTML กลายเป็น `&#xE2B;...` | Razor Encoder ค่าเริ่มต้นแปลงอักขระที่ไม่ใช่ Latin | ตั้ง `WebEncoderOptions` ให้รองรับ `UnicodeRanges.All` |
| 6 | ข้อความ "ไม่มีสิทธิ์" ไม่แสดงหลังโดนปฏิเสธ (403) | TempData ไม่ถูกบันทึกเมื่อผลลัพธ์มาจาก Exception Filter | เรียก `tempData.Save()` เองใน `ApiExceptionFilter` |
| 7 | Token หมดอายุตอนส่งความเห็น แล้วล็อกอินใหม่กลับไปหน้า 404 | `returnUrl` เป็น URL ของ POST ซึ่งเปิดด้วย GET ไม่ได้ | ใช้ Referer (หน้าที่ผู้ใช้อยู่ก่อนกดส่ง) เป็น `returnUrl` แทน |
| 8 | Sidebar แสดงแท็กที่ไม่มีกระทู้ (0) | แท็กที่ถูกถอดออกจากกระทู้ยังอยู่ในตาราง | กรองแสดงเฉพาะแท็กที่มีกระทู้อย่างน้อย 1 |
| 9 | Script รอ API ใน Docker ใช้ `wget` ไม่ได้ | Image `aspnet:10.0` ไม่มี curl/wget | เปลี่ยนเป็นตรวจพอร์ตด้วย `/dev/tcp` ของ bash |
| 10 | หน้าเว็บดูเป็น Template ทั่วไป ฟอนต์ไม่สวย (ผู้จัดทำทักท้วงหลังเห็นเดโม่) | ใช้ Bootstrap เกือบค่าเริ่มต้น + ไล่สีม่วง | ออกแบบธีมใหม่ "กระดาษ + หมึก": ฟอนต์ IBM Plex Sans Thai, รายการกระทู้แบบแถว, ช่องนับความเห็น, Sidebar แบบเรียบ |

นอกจากนี้ได้ตรวจสอบประเด็นความปลอดภัย: Hash รหัสผ่าน, Anti-Forgery Token ทุกฟอร์ม, ป้องกัน Open Redirect, API ตรวจสิทธิ์ซ้ำแม้หน้าเว็บจะซ่อนปุ่มแล้ว, ไม่เก็บ Secret (Connection String ของ Cloud และ JWT Key) ไว้ใน GitHub

## 6.5 การตรวจสอบโดยผู้จัดทำ

| หัวข้อ | สิ่งที่ผู้จัดทำทำ |
|---|---|
| ตรวจฐานข้อมูล | ตรวจการออกแบบตารางตามหลักในชีตประกอบการเรียน และทดลองรันฐานข้อมูลใน pgAdmin |
| ตรวจ Model | เปรียบเทียบ Models ที่ AI เขียนกับผล Scaffold จากฐานข้อมูล |
| อ่านและทำความเข้าใจโค้ด | แบ่งกันอ่านทุก Method ใน Services และ Controllers ตามส่วนที่แต่ละคนรับผิดชอบนำเสนอ |
| ทดสอบ API | ทดสอบทุก Endpoint ผ่าน Swagger และไฟล์ `SASDProject.Api.http` |
| ทดสอบหน้าเว็บ | ทดลองใช้งานจริงทุกฟีเจอร์ และทักท้วงเรื่องดีไซน์จนเปลี่ยนเป็นธีมใหม่ ฟอนต์ IBM Plex Sans Thai (ตาราง 6.4 ข้อ 10) |
| เวอร์ชันแพ็กเกจ | ตรวจความถูกต้องของโค้ดและปรับแพ็กเกจให้ตรงกับ .NET 10 ที่ใช้งาน |
| Deploy ขึ้น Render + Neon | ใช้งานได้จริงที่ https://sasd-webboard.onrender.com |

## 6.6 ข้อสรุป

- AI ช่วยลดเวลาการเขียนโค้ดซ้ำ ๆ (Boilerplate) และการตั้งค่า Deploy ได้มาก และช่วยอธิบายเหตุผลการออกแบบที่นำไปใช้ในรายงานได้
- ผลลัพธ์จาก AI ไม่ได้ถูกต้องทั้งหมดตั้งแต่ครั้งแรก (ดูตาราง 6.4) จำเป็นต้อง Build, รัน และทดสอบจริงทุกครั้ง
- ผู้จัดทำยังต้องรับผิดชอบการทำความเข้าใจโค้ดทุกส่วน เพื่อให้อธิบายและตอบคำถามระหว่างการนำเสนอได้
