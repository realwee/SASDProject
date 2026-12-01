# ขั้นตอนที่ 5: คู่มือ Deploy เว็บขึ้นออนไลน์ฟรี (Neon.tech + Render.com)

ผลลัพธ์: ได้ลิงก์ `https://<ชื่อที่ตั้ง>.onrender.com` เปิดเดโม่จากเครื่องไหนก็ได้ (รวมถึงมือถือ)

```mermaid
flowchart LR
    GH["GitHub: SASDProject"] -- "Auto Deploy เมื่อ push" --> R
    subgraph R["Render.com (Docker, Free)"]
        WEB["SASDProject.Web :PORT"] -- "HTTP localhost:5000" --> API["SASDProject.Api"]
    end
    U["ผู้ชม / อาจารย์"] -- "https://xxx.onrender.com" --> WEB
    API -- "SSL" --> NEON[("Neon.tech PostgreSQL (Free)")]
```

## 5.0 ไฟล์ที่ใช้ Deploy (มีใน repo แล้ว)

| ไฟล์ | หน้าที่ |
|---|---|
| `Dockerfile` | Multi-stage: ใช้ `sdk:10.0` build ทั้ง Api และ Web แล้วคัดลอกผลลัพธ์ไปไว้ใน `aspnet:10.0` (เล็กกว่า) |
| `docker/start.sh` | รัน Api ที่ `127.0.0.1:5000` เบื้องหลัง รอจนพร้อม แล้วรัน Web ที่พอร์ต `$PORT` ของ Render |
| `.dockerignore` | ไม่ส่ง bin/obj/.git เข้า Docker build |
| `render.yaml` | (ไม่บังคับ) Blueprint สำหรับสร้าง Service อัตโนมัติ |

## 5.1 สร้างฐานข้อมูล PostgreSQL ฟรีบน Neon.tech

1. เข้า https://neon.tech → **Sign Up** (เลือก Continue with GitHub ได้)
2. ระบบจะให้สร้าง Project แรก
   - **Project name**: `sasd-webboard`
   - **Postgres version**: 17 (หรือล่าสุด)
   - **Region**: **AWS Asia Pacific (Singapore)** ใกล้ไทยที่สุด
   - กด **Create project**
3. ที่หน้า Dashboard กดปุ่ม **Connect** (มุมขวาบน)
   - Database: `neondb`, Role: `neondb_owner`
   - **ปิด** ตัวเลือก **Connection pooling** (ใช้ Direct connection เพื่อให้ EF Core Migration ทำงานได้ถูกต้อง)
   - คัดลอก Connection String หน้าตาประมาณนี้
     ```
     postgresql://neondb_owner:xxxxxxxx@ep-cool-name-123456.ap-southeast-1.aws.neon.tech/neondb?sslmode=require
     ```
4. เก็บ Connection String นี้ไว้ (ห้าม Commit ลง GitHub) ระบบรองรับรูปแบบ URL นี้โดยตรงไม่ต้องแปลง

> ไม่ต้องสร้างตารางเอง เมื่อแอปเริ่มรันครั้งแรกจะ Migrate + Seed ให้อัตโนมัติ
>
> ทดสอบจากเครื่องตัวเองก่อนได้: วาง Connection String ใน `src/SASDProject.Api/appsettings.Development.json`
> ```json
> "ConnectionStrings": { "DefaultConnection": "postgresql://neondb_owner:...neon.tech/neondb?sslmode=require" }
> ```

## 5.2 Push โค้ดขึ้น GitHub

```bash
cd SASDProject
git add .
git commit -m "SASD Webboard: complete source code"
git push origin main
```

> Render ต้องเข้าถึง repo ได้: ถ้า repo `realwee/SASDProject` เป็นของเพื่อน ให้คนที่เป็นเจ้าของ repo เป็นคนสร้าง Service บน Render หรือ Fork มาไว้ในบัญชีตัวเองก่อน

## 5.3 สร้าง Web Service บน Render.com

1. เข้า https://render.com → **Get Started** → สมัครด้วย **GitHub**
2. Dashboard → **+ New** → **Web Service**
3. แท็บ **Git Provider** → **Configure account** อนุญาตให้ Render เห็น repo `SASDProject` → เลือก repo แล้วกด **Connect**
4. กรอกการตั้งค่า

   | ช่อง | ค่า |
   |---|---|
   | Name | `sasd-webboard` (จะได้ URL `https://sasd-webboard.onrender.com` ถ้าชื่อว่าง) |
   | Language | **Docker** (Render ตรวจพบ Dockerfile ให้เอง) |
   | Branch | `main` |
   | Region | **Singapore (Southeast Asia)** |
   | Root Directory | เว้นว่าง |
   | Instance Type | **Free** |

5. เลื่อนลงไปที่ **Environment Variables** → **Add Environment Variable**

   | Key | Value |
   |---|---|
   | `ConnectionStrings__DefaultConnection` | Connection String จาก Neon (ข้อ 5.1) |
   | `Jwt__Key` | กด **Generate** ให้ Render สุ่มให้ หรือพิมพ์ข้อความสุ่มยาว ≥ 32 ตัวอักษร |

6. เปิด **Advanced** → **Health Check Path** ใส่ `/health`
7. กด **Deploy Web Service** แล้วรอ 5–10 นาที (ครั้งแรก Docker ต้องดาวน์โหลด .NET SDK)
8. ดู Log จนเห็น
   ```
   [start] API is up (waited 4s).
   [start] Starting SASDProject.Web on port 10000 ...
   Application started.
   ```
   และสถานะขึ้น **Live** สีเขียว
9. เปิดลิงก์ `https://sasd-webboard.onrender.com` ✅

> ทางเลือก: ใช้ **+ New → Blueprint** แล้วเลือก repo ระบบจะอ่าน `render.yaml` และสร้าง Service + สุ่ม `Jwt__Key` ให้ เหลือแค่กรอก Connection String

## 5.4 ตรวจสอบหลัง Deploy

| URL | ผลที่ควรได้ |
|---|---|
| `/` | หน้าแรกมีกระทู้ตัวอย่าง 8 กระทู้ |
| `/topics/2` | กระทู้โน้ตบุ๊ก มีความเห็นซ้อน 3 ชั้น |
| `/swagger` | Swagger UI ของ REST API |
| `/api/rooms` | JSON รายชื่อห้อง |
| `/health` | `Healthy` |

ล็อกอินทดลอง `admin` / `Demo@1234`

## 5.5 เทคนิคสำหรับวันพรีเซนต์

1. **ปลุกเว็บก่อนเริ่ม 2–3 นาที**: Render Free จะหลับหลังไม่มีคนใช้ 15 นาที และ Neon จะหลับหลัง 5 นาที การเปิดครั้งแรกอาจใช้เวลา 30–60 วินาที
2. เตรียมแท็บไว้ 3 แท็บ: หน้าแรก, กระทู้ `/topics/2` (Nested Comment), `/swagger` (REST API)
3. สาธิตตามลำดับ: สมัครสมาชิก → ตั้งกระทู้พร้อมแท็ก → กดแท็กเพื่อกรอง → เข้าห้อง → ตอบกลับความเห็นซ้อน → แก้ไข/ลบ → ล็อกอิน `admin` แล้วปักหมุด → เปิด Swagger ยิง `GET /api/topics/2` ให้ดู JSON
4. เปิด **Neon → Tables** ให้ดูข้อมูลในตาราง `topics`, `comments` (คอลัมน์ `parent_comment_id`), `topic_tags`

## 5.6 ปัญหาที่พบบ่อยตอน Deploy

| อาการใน Log | สาเหตุ / วิธีแก้ |
|---|---|
| `ไม่พบ Connection String` | ยังไม่ได้ตั้ง `ConnectionStrings__DefaultConnection` (ขีดล่าง 2 ตัว) |
| `API process exited` + `password authentication failed` | คัดลอก Connection String ไม่ครบ ลองกด Reset password ใน Neon แล้วคัดลอกใหม่ |
| `Timeout` ตอน Migrate | Neon กำลังตื่น ลองกด **Manual Deploy → Restart** |
| ล็อกอินแล้วหลุดเองหลังเว็บหลับ | ปกติของ Free tier (Cookie Key เปลี่ยนเมื่อ Container เริ่มใหม่) ล็อกอินใหม่ได้เลย |
| Build ล้ม `NETSDK1045` | ตรวจว่า Dockerfile ใช้ `sdk:10.0` และไม่ได้แก้ `global.json` เป็นเวอร์ชันอื่น |

## 5.7 ทดสอบ Docker ในเครื่องก่อน (ไม่บังคับ)

ถ้าติดตั้ง Docker Desktop

```bash
docker build -t sasd-webboard .
docker run --rm -p 8080:8080 -e ConnectionStrings__DefaultConnection="postgresql://...neon.tech/neondb?sslmode=require" sasd-webboard
```

แล้วเปิด http://localhost:8080
