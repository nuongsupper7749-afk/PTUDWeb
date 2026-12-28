@echo off
chcp 65001 >nul
echo ============================================================
echo   KHOI DONG KHACH SAN CONG CHUA (5122) + CONG MOMO (5299)
echo ============================================================

start "Cong thanh toan MoMo (5299)" cmd /k "cd /d "%~dp0MoMoMockGateway" && dotnet run --launch-profile http"
timeout /t 2 /nobreak >nul
start "Khach san Cong Chua (5122)" cmd /k "cd /d "%~dp0CongChua" && dotnet run --launch-profile http"

echo Da mo 2 cua so chay song song:
echo   - Cong MoMo gia lap : http://localhost:5299
echo   - Web Cong Chua     : http://localhost:5122
pause
