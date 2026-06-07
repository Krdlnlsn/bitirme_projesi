@echo off
chcp 65001 > nul
echo.
echo ╔════════════════════════════════════════════════════════╗
echo ║     ZİRAAT MÜHENDİSİ CHATBOT SİSTEMİ v1.0            ║
echo ║     ML.NET Tabanlı Teknik/Bilimsel Danışma Servisi     ║
echo ╚════════════════════════════════════════════════════════╝
echo.
echo Port 9000 üzerinde başlatılıyor...
echo Swagger arayüzü: http://localhost:9000/swagger
echo.
cd /d "%~dp0ZiraatChatbot.Api"
dotnet run --configuration Release
pause
