# Ziraat Mühendisi Chatbot API v1.0

> ML.NET tabanlı, bilimsel ve teknik bitki hastalığı danışma servisi.

## Mimari

CiftciChatbot ile **aynı mimari yapıya** sahiptir:
- **Backend**: ASP.NET Core 9 + ML.NET 5
- **Intent Motoru**: N-Gram FeaturizeText + One-vs-All (Averaged Perceptron)
- **Port**: `8001` (CiftciChatbot 8000, bu 8001)

## Çiftçi Chatbotu'ndan Farkı

| Özellik | Çiftçi Chatbotu | Ziraat Mühendisi Chatbotu |
|---|---|---|
| **Dil tonu** | Samimi, anlaşılır | Teknik, bilimsel |
| **Port** | 8000 | 8001 |
| **Intent sayısı** | 5 | 6 |
| **Hedef kitle** | Çiftçi | Teknik personel |

## Intent Kategorileri

| Intent | Açıklama |
|---|---|
| `TESHIS_VE_BELIRTILER` | Klinik belirtiler, semptom sorguları |
| `ETIYOLOJI` | Patojen, yayılım mekanizması, epidemiyoloji |
| `KIMYASAL_MUCADELE` | Etken madde, doz, FRAC rotasyonu, PHI |
| `BIYOLOJIK_MUCADELE` | Biyoajan, IPM, organik sertifikalı çözümler |
| `PROFILAKSI_VE_ONLEM` | Koruyucu ilaçlama, dayanıklı çeşit, karantina |
| `KULTUREL_YONLENDIRME` | Kültürel sorular → Çiftçi Chatbotuna yönlendirir |

## Başlatma

```bat
baslat.bat
```

Veya:

```bash
cd ZiraatChatbot.Api
dotnet run
```

## Endpoint

```
POST http://localhost:8001/analyze
Content-Type: application/json

{
  "text": "hangi fungisit kullanılır",
  "disease_tag": "Domates - Erken Yanıklık"
}
```

Swagger: `http://localhost:8001/swagger`

## Yönlendirme Mantığı

- **Kimyasal/biyolojik mücadele, teşhis, etiyoloji** → Ziraat Mühendisi cevaplar
- **Sulama, ekim, gübreleme, kültürel önlemler** → Çiftçi Chatbotuna yönlendirir
