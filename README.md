# LocalMindApi

Lokal AI ga ulangan, savol–javob va chat tarixlarini boshqaruvchi ASP.NET Core Web API.

---

## Asosiy imkoniyatlar

- **Chat API**: Savol yuborish va AI javobini qaytarish (stream yoki to‘liq matn).
- **Chat tarixi**: Foydalanuvchi yoki sessiya bo‘yicha xabarlarni saqlash va olish.
- **Lokal LLM**: Ollama / LM Studio / OpenAI-compatible server orqali ishlash.
- **Middlewares**: Global xatoliklarni tutish, audit/log.
- **DTO + Service + Repository** qatlamlari.

---

## Arxitektura va papkalar tuzilmasi

```
LocalMindApi/
├─ Controllers/           # REST endpointlar (Chat, History, Health)
├─ CustomExceptions/      # Domen/xizmat xatolik turlari
├─ DataContext/           # DB konteksti yoki ulanish factory (IDbConnection)
├─ DTOs/                  # Kirish/chiqish modellari (request/response)
├─ Helpers/               # Yordamchi klasslar (mapper, utils, result)
├─ Middlewares/           # Xatolik hamda log middlewar’lari
├─ Migrations/            # (ixtiyoriy) sxema migratsiyalari
├─ Models/                # Domen modellari (Chat, Message, User ...)
├─ Repositories/          # Ma’lumotlar qatlamı (interface + impl)
├─ Services/              # Biznes mantiq (ChatService, HistoryService ...)
├─ appsettings.json       # Sozlamalar (DB, AI, Logging ...)
├─ appsettings.Development.json
├─ Program.cs             # DI, middleware pipeline, swagger va h.k.
└─ LocalMindApi.csproj
```

> **Ma’lumotlar bazasi**: Repozitoriylar orqali ishlaydi. Dapper yoki boshqa providerdan foydalanishingiz mumkin. `Migrations/` bo‘lsa – migratsiyalar shu yerda.

---

## Talablar

- .NET 9 yoki undan yuqori SDK
- SQL serveri (PostgreSQL/MySQL/SQL Server – qaysi biri ishlatilgan bo‘lsa)
- Lokal LLM provayderi (quyidagilardan biri):

  - **Ollama** ([http://localhost:11434](http://localhost:11434))
  - **LM Studio Server** (OpenAI-compatible)
  - **OpenAI-compatible** API (base URL + API KEY)

---

## Sozlash (appsettings.json)

`appsettings.json` uchun namunaviy konfiguratsiya:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=localmind;Username=postgres;Password=postgres"
  },
  "Ai": {
    "Provider": "Ollama", // Ollama | OpenAICompatible | LMStudio
    "BaseUrl": "http://localhost:11434", // Masalan: Ollama
    "ApiKey": "", // OpenAI-compatible bo‘lsa kiriting
    "Model": "llama3:8b" // Siz ishlatayotgan model nomi
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

> **Eslatma**: DB provayderingizga mos ulanish satrini kiriting. `Ai` bo‘limidagi `BaseUrl/ApiKey/Model` ni o‘z muhitlaringizga moslang.

---

## Tez start

```bash
# 1) Bog‘liqliklarni tiklash
 dotnet restore

# 2) (ixtiyoriy) migratsiyalarni qo‘llash
 # EF/FluentMigrator/DbUp ga qarab bu bosqich o‘zgaradi
 # masalan: dotnet ef database update

# 3) Ishga tushirish
 dotnet run --project LocalMindApi
```

Ishga tushgach, Scalar odatda shu manzilda bo'ladi:

```
http://localhost:5000/scalar
```

> Port `launchSettings.json` yoki `ASPNETCORE_URLS` ga qarab farq qilishi mumkin.

---

## API foydalanish

### 1) Savol berish (Chat)

**POST** `/api/chat/ask`

**Body (JSON, misol):**

```json
{
  "userId": "u-123",
  "message": "Salom, bugun ob-havo qanday?",
  "stream": false,
  "metadata": { "lang": "uz" }
}
```

**Javob (JSON, misol):**

```json
{
  "answer": "Bugun quyoshli...",
  "conversationId": "c-abc",
  "usage": { "promptTokens": 45, "completionTokens": 32 }
}
```

> Agar **stream** qo‘llab-quvvatlansa, `text/event-stream` orqali qadam-baqadam yuboriladi.

### 2) Chat tarixini olish

**GET** `/api/chat/history?userId=u-123&take=50&skip=0`

**Javob (JSON, misol):**

```json
{
  "items": [
    { "role": "user", "content": "...", "ts": "2025-08-13T10:00:00Z" },
    { "role": "assistant", "content": "...", "ts": "2025-08-13T10:00:02Z" }
  ],
  "total": 200
}
```

## Kod tamoyillari

- **DTO/Model** ajratilgan.
- **Service** qatlamida biznes mantiq, **Repository** qatlamida DB ishlari.
- **Middleware** orqali global exception handling.
- **CancellationToken** va **async/await**.
- **Options pattern**: `AiOptions`, `DbOptions`.

---

## Xatoliklarni boshqarish

- `CustomExceptions/` ichida domen xatoliklari.
- Middleware HTTP 4xx/5xx ga mos JSON javob qaytaradi:

```json
{
  "error": {
    "code": "ValidationError",
    "message": "Message bo'sh bo'lmasligi kerak"
  }
}
```

---

## Xavfsizlik

- **API Key** yoki **Bearer JWT** bilan himoyalash.

---

## Aloqa

- Telegram: https://t.me/theboburmengliyev

---

### AIApi:

![Images](./Pictures/AiApi.png)

### AIApiStreamFalse:

![Images](./Pictures/AiApiStreamFalse.png)

### ResponceApiAI:

![Images](./Pictures/ResponceApiAI.png)

### LocalAIRequest:

![Images](./Pictures/Scalar_LocalAiRequest.png)

### LocalAIRequest2:

![Images](./Pictures/Scalar_LocalAiRequest2.png)

### FinishGetAllResponseApiAI:

![Images](./Pictures/FinishGetAllResponseApiAI.png)
