# ขั้นตอนที่ 1: System Architecture & Solution Structure

## 1.1 ภาพรวมสถาปัตยกรรม (Layered Architecture)

ระบบ Webboard แบ่งออกเป็น 3 ชั้นหลักตามข้อกำหนดของรายวิชา SASD และมีโปรเจกต์ `Shared` สำหรับเก็บ "สัญญา" (DTO) ที่ชั้น Presentation กับชั้น Domain ใช้คุยกัน

```mermaid
flowchart TB
    U["ผู้ใช้ (Web Browser)"]

    subgraph P["Presentation Layer: SASDProject.Web (ASP.NET Core MVC)"]
        MVC["MVC Controllers + Razor Views + Bootstrap 5"]
        AC["ApiClient (HttpClient)"]
    end

    subgraph D["Domain / Business Logic Layer: SASDProject.Api (ASP.NET Core Web API)"]
        CTRL["REST API Controllers (/api/...)"]
        SVC["Services (กฎทางธุรกิจ, ตรวจสิทธิ์, Validation)"]
    end

    subgraph DA["Data Access Layer: SASDProject.DataAccess (EF Core)"]
        REPO["Repositories"]
        CTX["AppDbContext + Entities + Configurations + Migrations"]
    end

    SH["SASDProject.Shared (DTOs / Contracts)"]
    DB[("PostgreSQL (Local หรือ Neon.tech)")]

    U -- "HTTP (HTML)" --> MVC
    MVC --> AC
    AC -- "HTTP REST (JSON)" --> CTRL
    CTRL --> SVC --> REPO --> CTX
    CTX -- "Npgsql" --> DB

    MVC -. ใช้ DTO .-> SH
    CTRL -. ใช้ DTO .-> SH
```

**หลักการสำคัญ**

1. **ทิศทางการพึ่งพา (Dependency) ไปทางเดียว**: Web → (HTTP) → Api → DataAccess → PostgreSQL
2. **ชั้น Presentation ไม่รู้จักฐานข้อมูลเลย**: `SASDProject.Web` ไม่ได้อ้างอิง (reference) `SASDProject.DataAccess` ทุกอย่างต้องผ่าน REST API เท่านั้น ทำให้ในอนาคตเปลี่ยน UI เป็น React / Mobile App ได้โดยไม่ต้องแก้ API
3. **Business Logic อยู่ที่ชั้น Api ที่เดียว**: เช่น "แก้ไขกระทู้ได้เฉพาะเจ้าของหรือ Admin", "ตัด # ออกจากชื่อแท็ก"
4. **Shared เป็นแค่ DTO**: ไม่มี Logic และไม่ขึ้นกับ EF Core จึงให้ทั้ง Web และ Api ใช้ร่วมกันได้ (ไม่ต้องเขียนคลาสซ้ำ 2 ที่)

## 1.2 โครงสร้างโฟลเดอร์ของ Solution

```text
SASDProject/
├── SASDProject.sln                      ← Solution หลัก (เปิดใน Visual Studio 2026)
├── global.json                          ← บังคับใช้ .NET 10 SDK
├── .config/dotnet-tools.json            ← เครื่องมือ dotnet-ef (สำหรับ Migration)
├── docs/                                ← เอกสารประกอบรายงาน
│   ├── 01-architecture.md
│   ├── 02-database-design.md
│   └── database/schema.sql              ← SQL ที่ EF Core สร้างจริง
└── src/
    ├── SASDProject.Shared/              ← DTOs ที่ใช้ร่วมกันระหว่าง Web กับ Api
    │   └── Dtos/                          (สร้างในขั้นตอนที่ 4)
    │
    ├── SASDProject.DataAccess/          ← Data Access Layer (EF Core + Npgsql)
    │   ├── Entities/                      User, Room, Topic, Comment, Tag, TopicTag
    │   ├── Configurations/                Fluent API แยกไฟล์ต่อ Entity
    │   ├── AppDbContext.cs                DbContext + เติม CreatedAt/UpdatedAt อัตโนมัติ
    │   ├── AppDbContextFactory.cs         สำหรับคำสั่ง dotnet ef ตอน Design-time
    │   ├── DependencyInjection.cs         AddDataAccess() สำหรับลงทะเบียน DbContext
    │   ├── Migrations/                    (สร้างในขั้นตอนที่ 3)
    │   ├── Seed/                          (สร้างในขั้นตอนที่ 3)
    │   └── Repositories/                  (สร้างในขั้นตอนที่ 4)
    │
    ├── SASDProject.Api/                 ← Domain Layer (ASP.NET Core Web API)
    │   ├── Controllers/                   REST API: /api/rooms, /api/topics, ...
    │   ├── Services/                      Business Logic
    │   └── Program.cs                     DI, Swagger, CORS, Auto-Migrate
    │
    └── SASDProject.Web/                 ← Presentation Layer (ASP.NET Core MVC)
        ├── Controllers/                   MVC Controllers (เรียก ApiClient)
        ├── Services/ApiClient.cs          ตัวเรียก REST API ด้วย HttpClient
        ├── Views/                         Razor Views + Bootstrap 5
        └── wwwroot/                       CSS / JS / รูปภาพ
```

## 1.3 Project References (ใครอ้างอิงใคร)

| โปรเจกต์ | ประเภท | อ้างอิงโปรเจกต์ | หน้าที่ |
|---|---|---|---|
| `SASDProject.Shared` | Class Library | (ไม่มี) | DTO / Request / Response models |
| `SASDProject.DataAccess` | Class Library | (ไม่มี) | Entities, AppDbContext, Migrations, Repositories |
| `SASDProject.Api` | ASP.NET Core Web API | DataAccess, Shared | REST API + Business Logic |
| `SASDProject.Web` | ASP.NET Core MVC | Shared | หน้าเว็บ เรียก Api ผ่าน HTTP |

## 1.4 NuGet Packages ที่ใช้ (ณ ขั้นตอนที่ 1–2)

| โปรเจกต์ | Package | Version | ใช้ทำอะไร |
|---|---|---|---|
| DataAccess | `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.4 | EF Core Provider สำหรับ PostgreSQL |
| DataAccess | `EFCore.NamingConventions` | 10.0.1 | ตั้งชื่อตาราง/คอลัมน์เป็น snake_case |
| DataAccess | `Microsoft.EntityFrameworkCore.Design` | 10.0.15 | ให้คำสั่ง `dotnet ef` ทำงานได้ |
| Api | `Microsoft.AspNetCore.OpenApi` | 10.0.15 | สร้างเอกสาร OpenAPI (Swagger เพิ่มในขั้นตอนที่ 3) |

> เลือก **.NET 10 (LTS)** เพราะเป็นเวอร์ชัน Long-Term Support ที่ Visual Studio 2026 รองรับเต็มรูปแบบ และมี Docker image อย่างเป็นทางการสำหรับ Deploy ขึ้น Render.com (ถ้าต้องการใช้ .NET 11 ให้เปลี่ยน `TargetFramework` เป็น `net11.0` และอัปเกรดแพ็กเกจ EF Core/Npgsql เป็นเวอร์ชัน 11 ให้ตรงกัน)

## 1.5 การรันและการ Deploy

- **ตอนพัฒนาใน Visual Studio 2026**: คลิกขวาที่ Solution → *Configure Startup Projects…* → เลือก *Multiple startup projects* แล้วตั้ง `SASDProject.Api` และ `SASDProject.Web` เป็น **Start** ทั้งคู่ ฝั่ง Web จะเรียก Api ผ่าน URL ที่ตั้งไว้ใน `appsettings.json` (`ApiSettings:BaseUrl`)
- **ตอน Deploy ขึ้น Render.com**: Dockerfile ตัวเดียวจะ build ทั้ง 2 โปรเจกต์ และรัน Api (ภายใน container ที่ `localhost`) คู่กับ Web (เปิดสู่ภายนอก) ใน container เดียว จึงใช้ Web Service ฟรีของ Render แค่ 1 ตัว และได้ URL สาธารณะ 1 ลิงก์ (รายละเอียดในขั้นตอนที่ 5)
