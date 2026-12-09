# Faz 6 — Kullanıcı onayı ve yayın: PR'lar, Store sürümleri

> **Durum:** ⏳ Bekliyor (kullanıcı onayı) · **Tamamlanma:** 10% · **Efor:** tahmin yazılmadı · **Task:** MEW-5

Faz 1–5 bitti; widget ailesi iki uygulamanın `feature/MEW-5-widget-family` branch'lerinde ve ortak `WidgetFamily`
reposunda (`v0.1.0`) duruyor. Hiçbir şey `master`'a ya da Store'a gitmedi. Bu faz kullanıcının denemesini, onayını
ve yayını kapsar.

## Problem

- **Gereksinim (T19):** Geliştirmenin durumu özetlenir; kullanıcı onaylamadığı için yayına alınmamışsa uygulama
  yeniden açılır ki kullanıcı tekrar denesin.
- **Mevcut durum:** MEW `ce0e203`, Task Timer `ff0f8de` branch'lerde; iki repoda da PR yok. Store'da MEW 1.1.0 ve
  Task Timer 1.1.0. Bu bilgisayarda deneme için `MelihCelenk.TaskTimerWidget.Dev` kurulu.

## Çözüm

- **Deneme:** Geliştirme MEW'i `scripts/run.ps1` ile açılır; yanında Task Timer'ın deneme paketi kurulu.
- **Yayın (onaydan sonra):** İki repoda PR açılır ve birleştirilir; MEW ve Task Timer için yeni sürüm numarası
  verilip Store paketleri hazırlanır ve gönderilir; deneme paketi kaldırılır.

## Alt fazlar

| # | Ne yapılıyor | Durum |
|---|--------------|-------|
| 6.1 | Durum özetlenir ve geliştirme sürümü kullanıcının denemesi için yeniden açılır. | 🟢 Tamamlandı |
| 6.2 | Kullanıcı aileyi dener ve yayını onaylar. | ⏳ Bekliyor (kullanıcı) |
| 6.3 | İki repoda PR açılır ve birleştirilir. | ⏳ Bekliyor (6.2) |
| 6.4 | MEW ve Task Timer'ın yeni sürümleri Store'a gönderilir. | ⏳ Bekliyor (6.3) |

## Nasıl kontrol edilir

- [ ] Kompakt simgeye sağ tık: sağda "Task Timer Widget"; tıklanınca Task Timer simgenin yanında açılıyor.
- [ ] MEW açıkken Task Timer (dev) görev çubuğunda yok; MEW kapanınca geri geliyor.

## Kalan

- **6.2–6.4:** Kullanıcının onayı.

## Ayrıntılar

### 6.1 — Durum özetlenir ve geliştirme sürümü kullanıcının denemesi için yeniden açılır.

- **Mevcut durum:** Task'a bir süredir bakılmamıştı.
- **Problem:** Gereksinim (T19).
- **Çözüm:** Repo, PR ve kurulu paketler kontrol edildi; yayına bir şey gitmediği doğrulandı. `scripts/run.ps1` ile
  geliştirme MEW'i yeniden derlenip açıldı; Task Timer deneme paketi hâlâ kurulu.
- **Dosyalar:** —
- **Testler:** —
- **Durum:** 🟢 Tamamlandı.

### 6.2 — Kullanıcı aileyi dener ve yayını onaylar.

- **Mevcut durum:** Kullanıcı kurulu hali henüz denemedi.
- **Problem:** Yayın kullanıcının onayına bağlı.
- **Çözüm:** —
- **Dosyalar:** —
- **Testler:** Kullanıcının gözü.
- **Durum:** ⏳ Bekliyor.

### 6.3 — İki repoda PR açılır ve birleştirilir.

- **Mevcut durum:** PR yok.
- **Problem:** Değişiklikler `master`'a girmeli.
- **Çözüm:** MyEverythingWidget ve TaskTimerWidget'ta `feature/MEW-5-widget-family` → `master` PR'ları.
- **Dosyalar:** —
- **Testler:** CI.
- **Durum:** ⏳ Bekliyor.

### 6.4 — MEW ve Task Timer'ın yeni sürümleri Store'a gönderilir.

- **Mevcut durum:** Store'da iki uygulama da 1.1.0.
- **Problem:** Aile ancak iki uygulamanın yeni sürümleri yayımlanınca kullanıcılara ulaşır.
- **Çözüm:** Sürüm numaraları yükseltilir, Store paketleri hazırlanır; gönderimi kullanıcı Partner Center'dan yapar.
- **Dosyalar:** `src/MyEverythingWidget.App/StoreIdentity.json`, `C:\Kodlar\TaskTimerWidget\src\TaskTimerWidget\Package.appxmanifest`
- **Testler:** —
- **Durum:** ⏳ Bekliyor.

### Doğrulanmayan / dikkat edilmesi gereken

- Yok.

### Referanslar

- `MAIN_TODO.md` → 🎯 Faz Özetleri → Faz 6
