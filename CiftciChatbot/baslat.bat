@echo off
echo 🌱 PlantPlus Chatbot v4.0 Başlatılıyor...
echo ----------------------------------------

:: .NET SDK kontrolü
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo [HATA] .NET SDK bulunamadı! Lütfen .NET 8 veya üstü bir SDK kurun.
    pause
    exit /b
)

echo [1/2] Proje derleniyor...
dotnet build PlantPlusChatbot.Api\PlantPlusChatbot.Api.csproj -c Release

if %errorlevel% neq 0 (
    echo [HATA] Derleme sırasında bir sorun oluştu.
    pause
    exit /b
)

echo [2/2] API Sunucusu başlatılıyor...
echo Sunucu adresi: http://127.0.0.1:8000
echo Swagger adresi: http://127.0.0.1:8000/swagger

:: Uygulamayı başlat ve tarayıcıyı aç
start http://127.0.0.1:8000/swagger
dotnet run --project PlantPlusChatbot.Api\PlantPlusChatbot.Api.csproj -c Release --no-build
