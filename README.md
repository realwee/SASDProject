# SASD Webboard

Final Project รายวิชา SASD (Software Architecture and System Design) โจทย์ C: Webboard App แนว Reddit / Pantip

**Tech Stack:** ASP.NET Core MVC (Presentation) · ASP.NET Core Web API (Domain) · EF Core 10 (Data Access) · PostgreSQL · .NET 10 LTS · Docker · Render.com · Neon.tech

## ฟีเจอร์

- ตั้งกระทู้ อ่าน แก้ไข ลบ (หัวข้อ, เนื้อหา, ชื่อผู้ตั้ง, วันเวลา)
- ความคิดเห็น และตอบกลับซ้อนกันได้หลายชั้น (Nested Comment / Self-Referencing)
- แท็กกระทู้ และกรองกระทู้ตามแท็ก (Many-to-Many)
- แยกห้อง / หมวดหมู่ (One-to-Many)
- สมัครสมาชิก / เข้าสู่ระบบ (JWT + Cookie), สิทธิ์เจ้าของและผู้ดูแลระบบ, ปักหมุดกระทู้
- ค้นหา แบ่งหน้า นับยอดเข้าชม, Swagger UI สำหรับ REST API

## เริ่มใช้งานเร็ว

1. ติดตั้ง Visual Studio 2026 (ASP.NET and web development) และ PostgreSQL (user `postgres` / รหัสผ่าน `postgres`)
2. เปิด `SASDProject.sln` → เลือก Launch Profile **Api + Web (Webboard)** → กด ▶
3. เว็บ: http://localhost:5273 · Swagger: http://localhost:5067/swagger
4. บัญชีทดลอง: `admin` / `Demo@1234` (ผู้ดูแลระบบ), `somchai` / `Demo@1234` (สมาชิก)

ฐานข้อมูล ตาราง และข้อมูลตัวอย่างถูกสร้างให้อัตโนมัติเมื่อรัน Api ครั้งแรก

## โครงสร้าง

```text
src/
├── SASDProject.Shared/      DTOs ที่ Web กับ Api ใช้ร่วมกัน
├── SASDProject.DataAccess/  Data Access Layer: Entities, AppDbContext, Repositories, Migrations, Seed
├── SASDProject.Api/         Domain Layer: REST API + Business Logic (Services) + JWT + Swagger
└── SASDProject.Web/         Presentation Layer: MVC + Razor + Bootstrap 5 (เรียก Api ผ่าน HttpClient)
```

## เอกสาร

1. [System Architecture & Solution Structure](docs/01-architecture.md)
2. [Database Design (ER Diagram & Schema)](docs/02-database-design.md)
3. [Setup Guide สำหรับ Visual Studio 2026](docs/03-setup-guide.md)
4. [Source Code และ REST API](docs/04-source-code.md)
5. [คู่มือ Deploy ฟรีด้วย Neon.tech + Render.com](docs/05-deploy-guide.md)
6. [รายงานการใช้ AI (AI Usage Log)](docs/06-ai-usage-log.md)

## คำสั่งที่ใช้บ่อย

```bash
dotnet build SASDProject.sln
dotnet tool restore
dotnet ef migrations add <Name> -p src/SASDProject.DataAccess -s src/SASDProject.DataAccess -o Migrations
docker build -t sasd-webboard .
```
