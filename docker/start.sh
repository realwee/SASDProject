#!/bin/bash
# สคริปต์เริ่มต้นของ Container: รัน Web API เบื้องหลัง แล้วรันเว็บ MVC เป็นโปรเซสหลัก
set -e

API_PORT=5000
API_URL="http://127.0.0.1:${API_PORT}"
WEB_PORT="${PORT:-8080}"

echo "[start] Starting SASDProject.Api on ${API_URL} ..."
cd /app/api
ASPNETCORE_URLS="${API_URL}" dotnet SASDProject.Api.dll &
API_PID=$!

# รอให้ API เปิดพอร์ต (API จะเปิดพอร์ตหลัง Migrate + Seed ฐานข้อมูลเสร็จ) สูงสุด 120 วินาที
# ใช้ /dev/tcp ของ bash เพราะ image aspnet ไม่มี curl/wget
waited=0
until (exec 3<>"/dev/tcp/127.0.0.1/${API_PORT}") 2>/dev/null; do
  if ! kill -0 "$API_PID" 2>/dev/null; then
    echo "[start] API process exited. ตรวจสอบค่า ConnectionStrings__DefaultConnection" >&2
    exit 1
  fi
  if [ "$waited" -ge 120 ]; then
    echo "[start] API not ready after 120s, starting Web anyway." >&2
    break
  fi
  waited=$((waited + 1))
  sleep 1
done
echo "[start] API is up (waited ${waited}s)."

echo "[start] Starting SASDProject.Web on port ${WEB_PORT} ..."
cd /app/web
ApiSettings__BaseUrl="${API_URL}/" ASPNETCORE_URLS="http://0.0.0.0:${WEB_PORT}" exec dotnet SASDProject.Web.dll
