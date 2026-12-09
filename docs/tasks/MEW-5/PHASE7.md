# Faz 7 — Tanıtım sayfasının yenilenmesi

> **Durum:** 🟡 Kısmi (yayın onayı bekleniyor) · **Tamamlanma:** 90% · **Efor:** tahmin yazılmadı · **Task:** MEW-5

Uygulamanın GitHub Pages sayfası (https://melihcelenk.github.io/MyEverythingWidget/) yeniden tasarlandı. İlk ekranda,
kaydırmadan: ne olduğu (başlık ve bir cümle), widget'ın ekran görüntüsü ve Microsoft Store düğmesi. Örnekler,
özellikler ve teknik bilgiler (lisans, WinUI, .NET) aşağıda.

## Problem

- **Gereksinim (T22):** Sayfa modern bir arayüzle yenilenir. İlk ekranda, kaydırmaya gerek kalmadan ekran görüntüsü ve
  Store'dan indirme düğmesi bulunur; kullanıcı ilk bakışta uygulamanın ne olduğunu anlar ve indirebilir. Lisans ve
  kullanılan teknolojiler gibi bilgiler sayfanın altına iner.
- **Mevcut durum:** Mor degrade arka plan, ortada büyük logo; ilk ekranda ekran görüntüsü yok, Store düğmesi ilk ekranın
  altında; lisans/platform/.NET/WinUI rozetleri başlığın hemen altında.

## Çözüm

- **İlk ekran:** Solda "Free for Windows 10 and 11", başlık, tek cümle, Store düğmesi, "No account. Everything stays on
  your PC." ve dört tür (Apps, Websites, Notes, Pictures); sağda widget'ın büyük ekran görüntüsü.
- **Aşağısı:** Ctrl+V ve kompakt simge örnek kartları, sekiz özellik kartı, ikinci Store düğmesi; en altta lisans,
  WinUI/.NET, GitHub, sürümler, gizlilik.
- **Görünüm:** Açık, sade Windows 11 renkleri (vurgu `#0067c0`); sistem koyu temadaysa koyu sayfa. Telefon ve dar
  ekranlarda tek sütun.
- **Görseller:** Store ekran görüntülerinden widget bölümü kırpıldı (`docs/images/site/`).

## Alt fazlar

| # | Ne yapılıyor | Durum |
|---|--------------|-------|
| 7.1 | Sayfa yeniden tasarlanır: ilk ekranda görüntü ve Store düğmesi, teknik bilgiler altta. | 🟢 Tamamlandı |
| 7.2 | Kullanıcı önizlemeyi görür ve onaylar. | 🟢 Tamamlandı |
| 7.3 | Sayfa `master`'a birleştirilerek yayınlanır. | ⏳ Bekliyor (S08 yayın onayı) |

## Nasıl kontrol edilir

- [ ] `index.html` tarayıcıda açılınca, kaydırmadan başlık, ekran görüntüsü ve Store düğmesi görünüyor.
- [ ] Store düğmesi https://apps.microsoft.com/detail/9NRSQN57C9FH sayfasını açıyor.

## Kalan

- **7.3:** Yayın onayı (S08).

## Ayrıntılar

### 7.1 — Sayfa yeniden tasarlanır: ilk ekranda görüntü ve Store düğmesi, teknik bilgiler altta.

- **Mevcut durum:** Yukarıdaki Problem bölümü.
- **Problem:** Gereksinim (T22).
- **Çözüm:** Yukarıdaki Çözüm bölümü. Önizleme headless Edge ile 1366×768, 1920×1080 ve 600 piksel genişlikte çizildi;
  1366×768'de başlık, görüntü ve Store düğmesi kaydırmadan görünüyor.
- **Dosyalar:** `index.html`, `docs/images/site/hero.png`, `paste.png`, `compact.png`; önizleme
  `screens/site-first-screen.png`, `screens/site-full-page.png`
- **Testler:** Görsel önizleme.
- **Durum:** 🟢 Tamamlandı.

### 7.2 — Kullanıcı önizlemeyi görür ve onaylar.

- **Mevcut durum:** Önizleme hazır.
- **Problem:** Tasarım değişikliği kullanıcının onayıyla yayına çıkar.
- **Çözüm:** Gereksinim (T30): Kullanıcı tanıtım sayfasının yeni tasarımını onayladı. Yayına çıkış ayrı onaya bağlı (S08).
- **Dosyalar:** —
- **Testler:** Kullanıcının gözü.
- **Durum:** 🟢 Tamamlandı.

### 7.3 — Sayfa `master`'a birleştirilerek yayınlanır.

- **Mevcut durum:** Sayfa `feature/MEW-5-widget-family` branch'inde; GitHub Pages `master`'dan yayınlıyor.
- **Problem:** Yayın.
- **Çözüm:** Faz 6'daki PR ile birlikte ya da ayrı bir PR ile.
- **Dosyalar:** —
- **Testler:** —
- **Durum:** ⏳ Bekliyor.

### Doğrulanmayan / dikkat edilmesi gereken

- Telefon genişliği (390 px) headless Edge'in en küçük pencere genişliği yüzünden çizilemedi; 600 px'te tek sütun düzen
  doğru.
- Aile özelliği (Task Timer ile birlikte çalışma) henüz yayımlanmadığı için sayfada anlatılmıyor.

### Referanslar

- `MAIN_TODO.md` → 🎯 Faz Özetleri → Faz 7
