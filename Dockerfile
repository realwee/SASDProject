# =====================================================================
# Dockerfile สำหรับ Deploy SASD Webboard ขึ้น Render.com (หรือ Cloud ใดก็ได้ที่รองรับ Docker)
#
# แนวคิด: Container เดียวรัน 2 โปรเจกต์
#   - SASDProject.Api  (Domain Layer)        ฟังอยู่ที่ http://127.0.0.1:5000 (ภายใน Container เท่านั้น)
#   - SASDProject.Web  (Presentation Layer)  ฟังที่พอร์ต $PORT ที่ Render กำหนด (เปิดสู่ภายนอก)
# หน้าเว็บ MVC เรียก REST API ผ่าน HTTP ภายใน Container ทำให้ยังคงแยก Layer ชัดเจน
# แต่ใช้ Web Service ฟรีของ Render แค่ 1 ตัว
# =====================================================================

# ---------- Stage 1: Build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# คัดลอกเฉพาะไฟล์โปรเจกต์ก่อน แล้ว restore เพื่อใช้ Docker layer cache (build รอบถัดไปเร็วขึ้น)
COPY global.json SASDProject.sln ./
COPY src/SASDProject.Shared/SASDProject.Shared.csproj src/SASDProject.Shared/
COPY src/SASDProject.DataAccess/SASDProject.DataAccess.csproj src/SASDProject.DataAccess/
COPY src/SASDProject.Api/SASDProject.Api.csproj src/SASDProject.Api/
COPY src/SASDProject.Web/SASDProject.Web.csproj src/SASDProject.Web/
RUN dotnet restore SASDProject.sln

# คัดลอกซอร์สโค้ดทั้งหมด แล้ว publish ทั้ง 2 โปรเจกต์
COPY . .
RUN dotnet publish src/SASDProject.Api/SASDProject.Api.csproj -c Release -o /app/api --no-restore /p:UseAppHost=false
RUN dotnet publish src/SASDProject.Web/SASDProject.Web.csproj -c Release -o /app/web --no-restore /p:UseAppHost=false

# ---------- Stage 2: Runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/api ./api
COPY --from=build /app/web ./web
COPY docker/start.sh ./start.sh
RUN sed -i 's/\r$//' ./start.sh && chmod +x ./start.sh

# ใช้ Workstation GC เพื่อประหยัดหน่วยความจำ (Render Free Instance มี RAM 512 MB)
ENV ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_gcServer=0 \
    DOTNET_GCConserveMemory=5 \
    PORT=8080

EXPOSE 8080

ENTRYPOINT ["./start.sh"]
