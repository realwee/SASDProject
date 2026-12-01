# ขั้นตอนที่ 3: Setup Guide สำหรับ Visual Studio 2026

## 3.1 สิ่งที่ต้องติดตั้ง

| โปรแกรม | หมายเหตุ |
|---|---|
| Visual Studio 2026 | ติ๊ก Workload **ASP.NET and web development** (มี .NET 10 SDK มาให้แล้ว) |
| PostgreSQL 16 ขึ้นไป | ดาวน์โหลดจาก postgresql.org ตอนติดตั้งให้ตั้งรหัสผ่านของ user `postgres` เป็น `postgres` (หรือแก้ใน appsettings.json ให้ตรง) |
| pgAdmin 4 (ไม่บังคับ) | ใช้ดูตารางและข้อมูลในฐานข้อมูล (มากับตัวติดตั้ง PostgreSQL) |
| Git | สำหรับ Push ขึ้น GitHub |

> ไม่อยากติดตั้ง PostgreSQL ในเครื่อง? ใช้ฐานข้อมูลบน Neon.tech ได้เลย (ดู [05-deploy-guide.md](05-deploy-guide.md) ข้อ 5.1) แล้วนำ Connection String มาใส่ใน `appsettings.Development.json` ของโปรเจกต์ Api

## 3.2 เปิดและรันโปรเจกต์ (วิธีเร็วที่สุด)

1. Clone repo: `git clone https://github.com/realwee/SASDProject.git` หรือแตกไฟล์ zip
2. ดับเบิลคลิก `SASDProject.sln` เพื่อเปิดใน Visual Studio 2026
3. ตรวจสอบ Connection String ใน `src/SASDProject.Api/appsettings.json`
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Host=localhost;Port=5432;Database=sasd_webboard;Username=postgres;Password=postgres"
   }
   ```
4. ที่แถบเครื่องมือด้านบน เลือก Launch Profile **Api + Web (Webboard)** แล้วกด ▶ (F5)
   - ถ้าไม่เห็นตัวเลือกนี้: คลิกขวาที่ Solution → **Configure Startup Projects…** → **Multiple startup projects** → ตั้ง `SASDProject.Api` และ `SASDProject.Web` เป็น **Start**
5. ครั้งแรกที่รัน Api จะ **สร้างฐานข้อมูล + ตารางทั้งหมด + ข้อมูลตัวอย่างให้อัตโนมัติ** (Auto-Migrate + Seed)
6. เบราว์เซอร์จะเปิด 2 แท็บ
   - หน้าเว็บ: http://localhost:5273
   - Swagger ของ API: http://localhost:5067/swagger
7. ล็อกอินทดลองด้วย `admin` / `Demo@1234` (ผู้ดูแลระบบ) หรือ `somchai` / `Demo@1234` (สมาชิก)

## 3.3 ขั้นตอนการสร้าง Solution ตั้งแต่ศูนย์ (อธิบายในรายงาน)

### ผ่านหน้าจอ Visual Studio 2026

1. **File → New → Project → Blank Solution** ตั้งชื่อ `SASDProject`
2. คลิกขวาที่ Solution → **Add → New Solution Folder** ชื่อ `src` (ไม่บังคับ)
3. เพิ่มโปรเจกต์ 4 ตัว (คลิกขวา Solution → **Add → New Project…**) เลือก Framework **.NET 10.0 (Long Term Support)** ทุกตัว

   | Template | ชื่อโปรเจกต์ | ตัวเลือกสำคัญ |
   |---|---|---|
   | Class Library | `SASDProject.Shared` | |
   | Class Library | `SASDProject.DataAccess` | |
   | ASP.NET Core Web API | `SASDProject.Api` | ติ๊ก **Use controllers**, Authentication = None |
   | ASP.NET Core Web App (Model-View-Controller) | `SASDProject.Web` | Authentication = None |

4. เชื่อม Reference ระหว่าง Layer: คลิกขวาที่โปรเจกต์ → **Add → Project Reference…**
   - `SASDProject.Api` → ติ๊ก `SASDProject.DataAccess` และ `SASDProject.Shared`
   - `SASDProject.Web` → ติ๊ก `SASDProject.Shared` **เท่านั้น** (ห้ามอ้างอิง DataAccess เพื่อบังคับให้ผ่าน API)
5. ติดตั้ง NuGet Packages: คลิกขวาที่โปรเจกต์ → **Manage NuGet Packages…** → แท็บ Browse

### หรือใช้ Command Line (ได้ผลเหมือนกัน)

```bash
dotnet new sln -n SASDProject --format sln
dotnet new classlib -n SASDProject.Shared     -o src/SASDProject.Shared     -f net10.0
dotnet new classlib -n SASDProject.DataAccess -o src/SASDProject.DataAccess -f net10.0
dotnet new webapi   -n SASDProject.Api        -o src/SASDProject.Api        -f net10.0 --use-controllers
dotnet new mvc      -n SASDProject.Web        -o src/SASDProject.Web        -f net10.0
dotnet sln add src/SASDProject.Shared src/SASDProject.DataAccess src/SASDProject.Api src/SASDProject.Web

dotnet add src/SASDProject.Api reference src/SASDProject.DataAccess src/SASDProject.Shared
dotnet add src/SASDProject.Web reference src/SASDProject.Shared
```

## 3.4 NuGet Packages

| โปรเจกต์ | Package | Version |
|---|---|---|
| SASDProject.DataAccess | `Npgsql.EntityFrameworkCore.PostgreSQL` | 10.0.4 |
| SASDProject.DataAccess | `EFCore.NamingConventions` | 10.0.1 |
| SASDProject.DataAccess | `Microsoft.EntityFrameworkCore.Design` | 10.0.15 |
| SASDProject.Api | `Swashbuckle.AspNetCore` | 10.3.1 |
| SASDProject.Api | `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.15 |

```bash
dotnet add src/SASDProject.DataAccess package Npgsql.EntityFrameworkCore.PostgreSQL -v 10.0.4
dotnet add src/SASDProject.DataAccess package EFCore.NamingConventions -v 10.0.1
dotnet add src/SASDProject.DataAccess package Microsoft.EntityFrameworkCore.Design -v 10.0.15
dotnet add src/SASDProject.Api package Swashbuckle.AspNetCore -v 10.3.1
dotnet add src/SASDProject.Api package Microsoft.AspNetCore.Authentication.JwtBearer -v 10.0.15
```

> ระวัง: ถ้ากด Install เวอร์ชันล่าสุด (11.x) จะติดตั้งไม่ได้กับ .NET 10 ต้องเลือกเวอร์ชัน 10.x ให้ตรงกันทุกตัว

## 3.5 ไฟล์ตั้งค่าที่สำคัญ

### `src/SASDProject.Api/appsettings.json`

| Key | ความหมาย | ค่าบน Cloud (Environment Variable) |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | Connection String ของ PostgreSQL (รองรับทั้งแบบ `Host=...` และ `postgresql://...`) | `ConnectionStrings__DefaultConnection` |
| `Jwt:Key` | Secret สำหรับเซ็น JWT (ยาว ≥ 32 ตัวอักษร) ถ้าเว้นว่างระบบจะสุ่มให้ทุกครั้งที่เปิด | `Jwt__Key` |
| `Cors:AllowedOrigins` | Origin ที่อนุญาตให้เรียก API ข้ามโดเมน (ว่าง = อนุญาตทั้งหมด) | `Cors__AllowedOrigins__0` |
| `Database:AutoMigrate` | สร้าง/อัปเดตตารางอัตโนมัติตอนเริ่มรัน | |
| `Database:SeedDemoData` | ใส่ข้อมูลตัวอย่างถ้าฐานข้อมูลว่าง | |
| `Swagger:Enabled` | เปิดหน้า Swagger UI | |

> ใน .NET เครื่องหมาย `:` ใน appsettings.json จะเขียนเป็น `__` (ขีดล่าง 2 ตัว) เมื่อเป็น Environment Variable

### `src/SASDProject.Web/appsettings.json`

| Key | ความหมาย |
|---|---|
| `ApiSettings:BaseUrl` | URL ของ Web API ที่หน้าเว็บจะเรียก (Local = `http://localhost:5067/`) |
| `ApiSettings:EnableProxy` | ส่งต่อ `/api/*` และ `/swagger/*` ไปยัง Web API เพื่อให้เปิด Swagger ผ่าน URL ของหน้าเว็บได้ |

### `Program.cs` ของ Api ทำอะไรบ้าง (ไฟล์จริงอยู่ที่ `src/SASDProject.Api/Program.cs`)

1. **Data Access**: `AddDataAccess(connectionString)` ลงทะเบียน `AppDbContext` (Npgsql + snake_case + Retry) และ Repositories ทั้งหมด
2. **Dependency Injection**: ลงทะเบียน Services (`AuthService`, `TopicService`, ...) แบบ Scoped
3. **JWT Authentication**: ตรวจ Token ที่แนบมาใน Header `Authorization: Bearer ...`
4. **CORS**: Policy `WebClient` อนุญาต Origin ตามค่าใน config
5. **Swagger**: พร้อมปุ่ม Authorize สำหรับวาง JWT
6. **Global Exception Handler**: แปลง Exception เป็น ProblemDetails (JSON) พร้อมข้อความภาษาไทย
7. **Auto-Migrate + Seed**: `db.Database.MigrateAsync()` แล้วตามด้วย `DataSeeder.SeedAsync(...)`

### `Program.cs` ของ Web ทำอะไรบ้าง

1. ลงทะเบียน `IWebboardApiClient` เป็น Typed HttpClient ชี้ไปที่ `ApiSettings:BaseUrl` พร้อม `BearerTokenHandler` ที่แนบ JWT ให้อัตโนมัติ
2. Cookie Authentication: หลังล็อกอิน เก็บ JWT ไว้ใน Cookie (เข้ารหัสและ HttpOnly)
3. `ApiExceptionFilter`: จัดการ Error จาก API (401 → พาไปล็อกอิน, 403 → แจ้งเตือน, 404 → หน้า NotFound)
4. `ApiProxyMiddleware`: ส่งต่อ `/api` และ `/swagger` ไปยัง Api

## 3.6 EF Core Migration

เครื่องมือ `dotnet-ef` ถูกกำหนดไว้ใน `.config/dotnet-tools.json` แล้ว ติดตั้งด้วยคำสั่ง

```bash
dotnet tool restore
```

คำสั่งที่ใช้บ่อย (รันที่โฟลเดอร์ราก ที่มีไฟล์ `SASDProject.sln`)

```bash
# สร้าง Migration ใหม่ (เมื่อแก้ไข Entity)
dotnet ef migrations add <ชื่อMigration> -p src/SASDProject.DataAccess -s src/SASDProject.DataAccess -o Migrations

# อัปเดตฐานข้อมูลด้วยตนเอง (ปกติไม่ต้อง เพราะ Api ทำ Auto-Migrate ให้ตอนเริ่มรัน)
dotnet ef database update -p src/SASDProject.DataAccess -s src/SASDProject.DataAccess

# สร้างไฟล์ SQL ของทั้งฐานข้อมูล (ใช้แนบรายงาน)
dotnet ef dbcontext script -p src/SASDProject.DataAccess -s src/SASDProject.DataAccess -o docs/database/schema.sql

# ลบฐานข้อมูลทิ้งเพื่อเริ่มใหม่ (ข้อมูลตัวอย่างจะถูกใส่ใหม่ตอนรัน Api)
dotnet ef database drop -p src/SASDProject.DataAccess -s src/SASDProject.DataAccess
```

> คำสั่งเหล่านี้ใช้ `AppDbContextFactory` ซึ่งอ่าน Connection String จาก Environment Variable `ConnectionStrings__DefaultConnection` ก่อน ถ้าไม่มีจะใช้ `localhost` ตามค่าเริ่มต้น
>
> ใน Visual Studio ใช้ **Package Manager Console** ได้เช่นกัน: เลือก Default project เป็น `SASDProject.DataAccess` แล้วพิมพ์ `Add-Migration ชื่อ` / `Update-Database`

## 3.7 Seed Data (ข้อมูลตัวอย่าง)

ไฟล์ `src/SASDProject.DataAccess/Seed/DataSeeder.cs` ทำงานเฉพาะตอนที่ยังไม่มีห้องในฐานข้อมูล

| ข้อมูล | รายละเอียด |
|---|---|
| ผู้ใช้ 4 คน | `admin` (Admin), `somchai`, `suda`, `nattapong` รหัสผ่าน `Demo@1234` ทุกคน |
| ห้อง 4 ห้อง | ห้องเทคโนโลยี, ห้องพูดคุยทั่วไป, ห้องการเรียน, ห้องบันเทิง |
| แท็ก 6 แท็ก | คำถาม, รีวิว, ข่าวสาร, แนะนำ, dotnet, ช่วยด้วย |
| กระทู้ 8 กระทู้ | กระจายทุกห้อง มีกระทู้ปักหมุด 1 กระทู้ และวันที่ย้อนหลังให้ดูสมจริง |
| ความเห็น 12 รายการ | มี Nested Comment ซ้อนกันถึง 3 ชั้น (เช่น กระทู้โน้ตบุ๊ก และกระทู้ EF Core) |

## 3.8 แก้ปัญหาที่พบบ่อย

| อาการ | วิธีแก้ |
|---|---|
| หน้าเว็บขึ้น "ไม่สามารถเชื่อมต่อกับ Web API ได้" | ยังไม่ได้รัน `SASDProject.Api` หรือพอร์ตไม่ตรงกับ `ApiSettings:BaseUrl` |
| Api เปิดไม่ขึ้น: `password authentication failed for user "postgres"` | รหัสผ่านใน Connection String ไม่ตรงกับที่ตั้งตอนติดตั้ง PostgreSQL |
| Api เปิดไม่ขึ้น: `Connection refused` | PostgreSQL Service ยังไม่ทำงาน เปิดได้จาก Services ของ Windows (postgresql-x64-16) |
| ล็อกอินแล้วถูกเด้งออกเองหลังรีสตาร์ต Api | ไม่ได้ตั้ง `Jwt:Key` ระบบจึงสุ่ม Key ใหม่ทุกครั้ง ใส่ค่าใน `appsettings.Development.json` (มีให้แล้ว) |
| อยากล้างข้อมูลแล้วเริ่มใหม่ | `dotnet ef database drop ...` แล้วรัน Api ใหม่ |
