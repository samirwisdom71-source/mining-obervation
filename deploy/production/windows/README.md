# نشر Mining Observatory على Windows Server (IIS)

الدومين: **https://fmo.fnrc.gov.ae**  
Swagger: **https://fmo.fnrc.gov.ae/swagger/index.html**

## المشاريع المُنشرة

| المكوّن | المشروع |
|---------|---------|
| **API** | `MiningObservatory.API` |
| **Web** | `MiningObservatory.Web` (Razor MVC + Blazor Server) |

> مشروع React **ليس** جزءاً من النشر.

---

## 1. متطلبات السيرفر

ثبّت على Windows Server:

| المكوّن | الرابط |
|---------|--------|
| **IIS** | Server Manager → Add Roles → Web Server (IIS) |
| **.NET 9 Hosting Bundle** | https://dotnet.microsoft.com/download/dotnet/9.0 |
| **URL Rewrite** | https://www.iis.net/downloads/microsoft/url-rewrite |
| **ARR** (Application Request Routing) | https://www.iis.net/downloads/microsoft/application-request-routing |
| **SQL Server** | قاعدة `MiningObservatoryV1` |

بعد تثبيت Hosting Bundle أعد تشغيل IIS:

```powershell
iisreset
```

فعّل **WebSocket Protocol** في IIS:
- Server Manager → Add Roles → Web Server → Application Development → **WebSocket Protocol**

---

## 2. بناء الحزم (على جهاز التطوير)

```powershell
cd D:\samier\mining-observation
.\deploy\production\build-release.ps1
```

الناتج:
- `deploy\production\artifacts\api\`
- `deploy\production\artifacts\web\`

---

## 3. نسخ الملفات للسيرفر

انسخ المجلدين إلى السيرفر:

```
C:\inetpub\mining-observatory\api\
C:\inetpub\mining-observatory\web\
```

يمكنك استخدام RDP أو:

```powershell
robocopy .\deploy\production\artifacts\api \\SERVER\C$\inetpub\mining-observatory\api /MIR
robocopy .\deploy\production\artifacts\web \\SERVER\C$\inetpub\mining-observatory\web /MIR
```

**مهم:** لا تمسح مجلد `wwwroot\uploads` عند التحديث — فيه ملفات مرفوعة.

---

## 4. إعداد appsettings (على السيرفر)

انسخ وعدّل ملفات الإعدادات:

```powershell
copy deploy\production\windows\api.appsettings.Production.json.example C:\inetpub\mining-observatory\api\appsettings.Production.json
copy deploy\production\windows\web.appsettings.Production.json.example C:\inetpub\mining-observatory\web\appsettings.Production.json
notepad C:\inetpub\mining-observatory\api\appsettings.Production.json
notepad C:\inetpub\mining-observatory\web\appsettings.Production.json
```

املأ على الأقل:
- `ConnectionStrings:DefaultConnection`
- `JWT:Key`
- بيانات Algolia و SMTP إن لزم

---

## 5. إعداد IIS (تلقائي)

شغّل **PowerShell كمسؤول** على السيرفر:

```powershell
cd C:\path\to\mining-observation\deploy\production\windows

# بدون SSL (اختبار محلي)
.\setup-iis.ps1

# مع شهادة SSL
.\setup-iis.ps1 -CertificateThumbprint "YOUR_CERT_THUMBPRINT"
```

### ماذا يفعل السكربت؟

| موقع IIS | المسار | الربط |
|----------|--------|-------|
| `MiningObservatory-API` | `C:\inetpub\mining-observatory\api` | `http://127.0.0.1:5000` (داخلي) |
| `MiningObservatory-Web` | `C:\inetpub\mining-observatory\web` | `https://fmo.fnrc.gov.ae` |

موقع **Web** يوجّه تلقائياً:
- `/api/*` → API
- `/swagger` → API
- `/hubs/notifications` → API
- `/` و `/Portal` → Blazor/Razor

---

## 6. إعداد SSL يدوياً (إن لم تستخدم السكربت)

1. اربط شهادة SSL بـ `fmo.fnrc.gov.ae` في IIS
2. Site Bindings → HTTPS → port 443
3. App Pool لكل موقع: **No Managed Code**

---

## 7. قاعدة البيانات

إذا ظهر `Invalid object name 'SiteContentAssets'` على السيرفر، شغّل السكربت الآمن التالي على `MiningObservatoryV1` ثم أعد تدوير موقع Web:

```powershell
sqlcmd -S YOUR_SQL_HOST -d MiningObservatoryV1 -E -i .\ensure-cms-tables.sql
```

لا تشغّل `dotnet ef database update` على الإنتاج إذا كانت ترحيلات Sprint 2/3 غير مؤكدة — السكربت أعلاه ينشئ الجدولين الناقصين فقط.

```powershell
# من جهاز التطوير (بعد ضبط connection string)
dotnet ef database update --project MiningObservatoryBack-main\MiningObservatoryBack-main\MiningObservatory.DAL
```

---

## 8. التحقق

| URL | المتوقع |
|-----|---------|
| https://fmo.fnrc.gov.ae/ | الصفحة الرئيسية |
| https://fmo.fnrc.gov.ae/swagger/index.html | Swagger |
| https://fmo.fnrc.gov.ae/health/ready | فحص SQL + الخدمات |
| https://fmo.fnrc.gov.ae/Portal | بوابة الإدارة (Blazor) |

### استكشاف الأخطاء

```powershell
# لوجات stdout
type C:\inetpub\mining-observatory\api\logs\stdout*.log
type C:\inetpub\mining-observatory\web\logs\stdout*.log

# Event Viewer → Windows Logs → Application
```

---

## تحديث نسخة جديدة

```powershell
# 1. أوقف المواقع (اختياري)
Stop-Website -Name MiningObservatory-API
Stop-Website -Name MiningObservatory-Web

# 2. انسخ الملفات الجديدة (بدون مسح uploads)
robocopy .\artifacts\api C:\inetpub\mining-observatory\api /MIR /XD wwwroot\uploads logs
robocopy .\artifacts\web C:\inetpub\mining-observatory\web /MIR /XD wwwroot\uploads logs

# 3. أعد web.config من القوالب
copy deploy\production\windows\api.web.config C:\inetpub\mining-observatory\api\web.config
copy deploy\production\windows\web.web.config C:\inetpub\mining-observatory\web\web.config

# 4. شغّل
Start-Website -Name MiningObservatory-API
Start-Website -Name MiningObservatory-Web
```

---

## ملاحظات

- **Blazor Server** يحتاج WebSocket — مفعّل في `web.web.config`
- **Swagger** مفعّل في الإنتاج عبر `FeatureFlags:EnableSwagger`
- استخدم **نفس JWT Key** في API و Web
- للتوسع الأفقي: sticky sessions أو instance واحدة لـ Blazor
