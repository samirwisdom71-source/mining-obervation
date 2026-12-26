# نشر Mining Observatory على fmo.fnrc.gov.ae

| المشروع | الوصف |
|---------|--------|
| `MiningObservatory.API` | REST + Swagger + SignalR |
| `MiningObservatory.Web` | Razor MVC + Blazor Server |

> React (`MiningObservatoryReact`) **ليس** جزءاً من النشر.

---

## Windows Server (IIS) — **الطريقة الموصى بها**

**دليل كامل:** [`windows/README.md`](windows/README.md)

```powershell
# 1. بناء
.\deploy\production\build-release.ps1

# 2. انسخ artifacts\api و artifacts\web إلى C:\inetpub\mining-observatory\

# 3. على السيرفر (Admin PowerShell)
.\deploy\production\windows\setup-iis.ps1 -CertificateThumbprint "YOUR_THUMBPRINT"
```

| URL | الخدمة |
|-----|--------|
| `https://fmo.fnrc.gov.ae/` | Web |
| `https://fmo.fnrc.gov.ae/swagger/index.html` | API (عبر proxy) |
| `https://fmo.fnrc.gov.ae/Portal` | Blazor |

---

## Linux (nginx) — بديل

راجع الملفات: `nginx-fmo.fnrc.gov.ae.conf`, `mining-observatory-*.service`

```bash
bash deploy/production/build-release.sh
```

---

## ملفات الإعداد

| Windows | Linux |
|---------|-------|
| `windows/api.appsettings.Production.json.example` | `api.env.example` |
| `windows/web.appsettings.Production.json.example` | `web.env.example` |
| `windows/setup-iis.ps1` | `mining-observatory-api.service` |
