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
| 6.2 | Kullanıcı aileyi dener ve yayını onaylar. | 🟡 Kısmi (denedi ve düzeltmeleri onayladı; yayın onayı S08) |
| 6.3 | İki repoda PR açılır ve birleştirilir. | ⏳ Bekliyor (6.2) |
| 6.4 | MEW ve Task Timer'ın yeni sürümleri Store'a gönderilir. | ⏳ Bekliyor (6.3) |
| 6.5 | MEW açılınca yanındaki aile widget'ıyla çakışmaz. | 🟢 Tamamlandı |
| 6.6 | Küçültülmüş aile widget'ı menüden açılınca simgenin yanında açılır ve kaybolmaz. | 🟢 Tamamlandı |
| 6.7 | Store'a gidecek paketlerin kendisi bu bilgisayarda uçtan uca denenir; indirme düğmesi Store sayfasını gerçekten açar. | 🟡 Kısmi (iki kopya kurulu; kullanıcı aileyi deniyor) |
| 6.8 | Bir aile widget'ı açıkken sağ tık menüsü onun altında kalmaz. | 🟡 Kısmi (testler yeşil; kullanıcı deniyor) |
| 6.9 | Task Timer: boş ekran cümlesi sığar, Hakkında bağlantıları üzerine gelince görünür kalır, melihcelenk.com bağlantısı eklenir. | 🟡 Kısmi (kullanıcı deniyor) |
| 6.10 | Task Timer issue #18 (uzaklaşma, kapanma/uyku) ve ayarlar düğmesi → Task Timer `docs/tasks/TTW-18/MAIN_TODO.md`. | 🟡 Kodlandı, kullanıcı denemesi bekliyor |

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

### 6.5 — MEW açılınca yanındaki aile widget'ıyla çakışmaz.

- **Mevcut durum:** Kompakt simge açılınca widget, simgenin yanındaki Task Timer'a doğru büyüyüp onun altında kalıyor.
- **Problem:** Gereksinim (T20): MEW açıldığında yanındaki aile widget'ının üstüne binmesi ve onun altında kalması
  çözülür. Neden: iki pencere de her zaman üstte, en son öne gelen üstte kalıyor; widget simgenin ekranın içine
  bakan köşesinden büyüyor.
- **Çözüm (S06 → A):** Kompakt simge açılınca ve kapanınca (`ApplyLayoutMode`), simgeden açılmış üyelere yeni konum
  gönderilir; üyeler açılan widget'ın aynı kenarına kayar, simgeye dönünce simgenin yanına döner. Açılan widget öne
  gelir. Bir üye MEW'e bağlandığı anda güncel konumunu alır (bağlanmadan gönderilen konum kayboluyordu).
- **Dosyalar:** `src/MyEverythingWidget.App/MainWindow.xaml.cs`, `MainWindow.Family.cs`, `App.xaml.cs`,
  `tests/MyEverythingWidget.UiTests/WidgetFamilyTests.cs`
- **Testler:** Sandbox: yeni test önce kırmızı, sonra yeşil; `WidgetFamilyTests` + `PackagedAppTests` + `AppItemTests`
  17 testten 16'sı geçti. Kalan `AppItemTests.IconDialog_OpensAgain(Browse)` tek başına 6/6 geçiyor (sıraya bağlı,
  MEW-4'ten kalan kararsız test; aile koduyla ilgisi yok). Tüm paket (131) bir önceki koşuda bu düzeltmeden önce
  koşuldu. `SecondStartOfTheMember` sabit 5 sn yerine ikinci başlatmanın kapanmasını bekliyor.
- **Durum:** 🟢 Tamamlandı.

### 6.6 — Küçültülmüş aile widget'ı menüden açılınca simgenin yanında açılır ve kaybolmaz.

- **Mevcut durum:** Kullanıcının denemesinde Task Timer ilk açılışta başka bir yerde açıldı, ikincisinde doğru yerde.
- **Problem:** Gereksinim (T28): İlk açılıştaki yanlış konumun nedeni bulunur. Task Timer günlüğüne göre pencere
  13:51'de simge durumuna küçültülmüştü; simge durumundaki pencere önce taşınıp sonra öne getirilince Windows onu eski
  yerinde açıyor. Ayrıca MEW açıkken görev çubuğunda düğmesi olmadığı için küçültülmüş Task Timer'a görev çubuğundan
  ulaşılamıyor.
- **Çözüm (S07 → B):** Açma isteğinde küçültülmüş pencere önce açılıyor, sonra yerleştiriliyor. MEW açıkken Task
  Timer küçültülünce görev çubuğu düğmesi geri geliyor, açılınca yine kalkıyor.
- **Dosyalar:** `C:\Kodlar\TaskTimerWidget\src\TaskTimerWidget\Family\FamilyMembership.cs`, `IFamilyWindow.cs`,
  `Views\MainWindow.Family.cs`; MEW `tests/MyEverythingWidget.UiTests/WidgetFamilyTests.cs`, `Infrastructure/Win32.cs`
- **Testler:** Task Timer `MinimizedWindowTests` (6; önce 3 kırmızı); Sandbox `MinimizedMember_IsOnTheTaskbar_AndOpensNextToTheIconFromTheMenu`;
  aile + paketli uygulama testleri 7/7.
- **Durum:** 🟢 Tamamlandı.

### 6.7 — Store'a gidecek paketlerin kendisi bu bilgisayarda uçtan uca denenir; indirme düğmesi Store sayfasını gerçekten açar.

- **Mevcut durum:** Aile yalnız deneme paketleriyle denendi: Sandbox'ta imzasız paketler, bu bilgisayarda paketsiz
  MEW ile `MelihCelenk.TaskTimerWidget.Dev`. İndirme düğmesinin görünmesi Sandbox'ta test edildi; tıklayınca Store'un
  açılması hiç denenmedi (Sandbox'ta ağ yok, test düğmeye basmıyor). Birim testi yalnız doğru ürün kimliğinin
  istendiğini doğruluyor.
- **Problem:** Gereksinim (T31): Kurulu olmayan Task Timer'ın Store'a yönlendirilmesi ve Store'dan gelecek
  sürümlerin birlikte çalışması, yayından önce gerçek paketlerle doğrulanır.
- **Çözüm (plan):** Store'a gönderilecek 1.2.0 paketleri (Store kimliğiyle) `scripts/sign-local-test.ps1`'deki yerel
  test sertifikasıyla imzalanıp bu bilgisayara kurulur; Store'daki 1.1.0 kurulumlar yerinde güncellenir, veri korunur.
  Sıra:
  1. Yalnız MEW 1.2.0 kurulu (Task Timer Store 1.1.0): menüde bilgi + "indir" düğmesi; düğme Store'da Task Timer
     sayfasını açıyor.
  2. Task Timer 1.2.0 kurulur: menüde Task Timer; açma, görev çubuğundan çekilme, kenara yerleşme, sürükleme,
     küçültme, MEW kapanınca geri gelme.
  3. Deneme paketi `MelihCelenk.TaskTimerWidget.Dev` kaldırılır.
  Store'un sonra yayımlayacağı paketler aynı kaynaktan, yalnız Store imzasıyla gelir.
  Gereksinim (T32): Bu deneme yapılır.
- **Yapılan:**
  - Deneme kopyaları **1.1.90.0** numarasıyla yapıldı: Store'daki 1.1.0'ın yerine geçer (veri korunur) ve Store'un
    yayımlayacağı 1.2.0 sonra bunun üstüne kurulur. 1.2.0 ile denenseydi Store aynı numaralı paketi güncelleme olarak
    kurmayabilirdi.
  - `scripts/publish-msix.ps1 -Store -Version 1.1.90.0` ve `scripts/sign-local-test.ps1` ile MEW; `scripts/build-member-msix.ps1
    -StoreCopy -Version 1.1.90.0` ile Task Timer (Store kimliği, Windows App SDK Store'dan, yerel sertifikayla imzalı).
  - `MelihCelenk.TaskTimerWidget.Dev` kaldırıldı; geliştirme MEW'i kapatıldı (iki hub aynı anda çalışmasın).
  - Adım 1: MEW 1.1.90 kuruldu (Store'daki Task Timer 1.1.0 olduğu gibi). Kullanıcı indirme düğmesini deniyor.
  - Adım 1 sonucu: indirme düğmesi Store kopyasında çıktı (kullanıcı gördü).
  - Adım 2: Task Timer 1.1.90 kopyası Store sürümünün yerine kuruldu; görevler korundu. Kullanıcı menüden açmayı
    deniyor.
- **Dosyalar:** `scripts/publish-msix.ps1` (`-Version`), `scripts/build-member-msix.ps1` (`-StoreCopy`, `-Version`)
- **Testler:** Kullanıcıyla birlikte, bu bilgisayarda.
- **Durum:** 🟡 Kısmi.

### 6.8 — Bir aile widget'ı açıkken sağ tık menüsü onun altında kalmaz.

- **Mevcut durum:** 6.7 denemesinde Task Timer simgenin sağında açıkken simgeye yeniden sağ tıklanınca menüdeki
  "Task Timer Widget" düğmesi Task Timer'ın altında kaldı.
- **Problem:** Gereksinim (T36): Aile widget'ı açıkken sağ tık menüsü onun altında kalmaz. Neden: menü düğmesi
  widget'ın açıldığı yere düşüyor; iki pencere de her zaman üstte ve en son öne gelen Task Timer üstte kalıyor.
- **Neden (ayrıntı):** Task Timer menüden ikinci kez öne getirildiğinde Windows ön plan iznini ona vermiyor; MEW
  etkin pencere olarak kalıyor ama Task Timer onun üstüne çıkıyor. Sonraki sağ tık MEW'i zaten etkin olduğu için öne
  almıyor; menü MEW'in hemen üstünde, yani Task Timer'ın altında açılıyor. İlk açılışta bu olmuyor; bu yüzden ilk
  Sandbox denemesi hatayı üretmedi.
- **Çözüm:** S10 → A. Menü açılmadan önce MEW penceresi, etkinleştirilmeden her zaman üstte duran pencerelerin en
  üstüne alınıyor (`SetWindowPos`, `HWND_TOPMOST`, `SWP_NOACTIVATE`); menü ona bağlı olduğu için onunla birlikte
  üste çıkıyor.
- **Dosyalar:** `src/MyEverythingWidget.App/MainWindow.Family.cs`, `src/MyEverythingWidget.App/Interop/NativeMethods.cs`,
  `src/MyEverythingWidget.App/MainWindow.xaml`
- **Testler:** `WidgetFamilyTests.MenuOpenedAgain_IsAboveTheMemberOpenedNextToTheIcon` (Sandbox): Task Timer simgenin
  yanında açılır; üç tur boyunca menü açılır, menü düğmesinin olduğu noktadaki pencerenin MEW'e ait olduğu kontrol
  edilir, düğmeyle Task Timer öne getirilir. Kırmızı: 2. turda menü Task Timer'ın altında. Düzeltmeden sonra yeşil;
  bütün aile testleri yeşil (biri ilk koşuda uygulama açılışında UIA zaman aşımına düştü, tek başına yeşil).
- **Deneme:** Düzeltilmiş MEW Store kopyası 1.1.91 olarak kullanıcının bilgisayarına kuruldu.
  Kullanıcının denemesinde menü yine Task Timer'ın altında kaldı (T43): kullanıcı önce Task Timer'da çalışmıştı, yani
  sağ tık anında etkin pencere Task Timer'dı; test bu durumu denemiyordu. Teste Task Timer'a tıklanan 3. ve 4. turlar
  eklendi.
- **Kayıt (T49):** Kullanıcının bilgisayarında menü açıkken pencere sırası: menü penceresi → MEW → Task Timer; yani menü
  üstte. Asıl neden görünüm: kullanıcı MEW'i koyu temada kullanıyor ve düğmenin arka planı (WinUI varsayılan düğme
  dolgusu) koyu temada neredeyse saydam; altındaki açık gri Task Timer düğmenin içinden görünüyor ve düğme "arkada"
  gibi duruyor. Sandbox açık temada olduğu için düğme orada opak beyaz.
- **Düzeltme 2:** Menü düğmeleri ve "indir" kartı temanın opak dolgularını kullanır (`SolidBackgroundFillColor*`;
  yüksek kontrastta sistem renkleri). Test: `WidgetFamilyTests.MenuInDarkTheme_HidesTheMemberBehindIt` MEW'i koyu
  temada açar ve Task Timer'ın üstüne düşen düğme bölgesinin parlaklığını ölçer. Kırmızı: 0,82 (düğme beyaz Task
  Timer'ın üstünde görünmez); düzeltmeden sonra yeşil. Beklenen görünüm: `screens/6.8-menu-dark.png` (koyu tema),
  `screens/6.8-menu-light.png` (açık tema, Task Timer etkinken sağ tık). Düzeltilmiş MEW Store kopyası 1.1.92 olarak
  kullanıcının bilgisayarına kuruldu.
- Gereksinim (T45): Kullanıcıya deneme verilmeden önce beklenen sonuç Sandbox ekran görüntüsüyle gösterilir.
- **Durum:** 🟡 Kısmi (kullanıcı deniyor).

### 6.9 — Task Timer: boş ekran cümlesi, Hakkında bağlantıları, melihcelenk.com

- **Mevcut durum:** Görev yokken "Click the + button to add your first task" cümlesi pencereye sığmıyor, kesiliyor.
  Hakkında kutusunda bir bağlantının üzerine gelince yazı beyazlaşıp kayboluyor. Hakkında'da geliştiricinin sitesi yok.
- **Problem:** Gereksinim (T56): Cümle sığar; bağlantılar üzerine gelince görünür kalır; Hakkında'ya melihcelenk.com
  eklenir. Ayrı bir branch'te yapılır, master'a push edilmez. Neden: cümle tek satır ve sarılmıyor; bağlantının üzerine
  gelince rengi Windows temasından geliyor (koyu temada beyaza yakın), kutu ise hep açık yeşil.
- **Çözüm:**
  - Task Timer branch'i `feature/TTW-about-links-empty-state` (`feature/MEW-5-widget-family`'den; Store paketi aile
    özelliğini de taşısın diye).
  - Cümle kelime sınırında alt satıra geçer; boş ekran kenarlardan 16 px boşluk bırakır.
  - Bağlantıların üzerine gelince ve basılınca rengi sabit (mavi / koyu mavi).
  - Bağlantılar tek listeden gelir (`About/AboutLinks.cs`): e-posta, melihcelenk.com, Website (uygulama sitesi), Rate.
- **Dosyalar:** `C:\Kodlar\TaskTimerWidget\src\TaskTimerWidget\About\AboutLinks.cs`,
  `…\Views\MainWindow.xaml`, `…\Views\MainWindow.xaml.cs`, `…\tests\TaskTimerWidget.Tests\About\AboutLinksTests.cs`
- **Testler:** `AboutLinksTests` (3): melihcelenk.com var; e-posta, site ve Store sayfası duruyor; her bağlantının
  yazısı var. Kırmızı → yeşil; Task Timer birim testleri 19/19.
- **Görünüm (Sandbox, koyu Windows teması):** `screens/6.9-ttw-empty.png` (cümle iki satıra sığıyor),
  `screens/6.9-ttw-about-hover.png` (Hakkında; fare sırayla her bağlantının üzerinde, bağlantılar mavi kalıyor).
  Önizleme commit'lenmeyen geçici bir Sandbox testiyle alındı.
- **Commit:** Task Timer `51c2b42` (`feature/TTW-about-links-empty-state`, push edildi; master'a dokunulmadı).
- **Deneme:** Task Timer Store kopyası 1.1.92 kullanıcının bilgisayarına kuruldu.
- **Durum:** 🟡 Kısmi (kullanıcı deniyor).

### Doğrulanmayan / dikkat edilmesi gereken

- Yok.

### Referanslar

- `MAIN_TODO.md` → 🎯 Faz Özetleri → Faz 6

## 6.10 Task Timer issue #18 — uzaklaşma, kapanma ve uyku

- **Gereksinim (T60):** Issue #18 çözülür; MEW'deki gibi bir ayarlar düğmesi ve "şu kadar süre bilgisayar başında
  değilsem görevi durdur" ayarı eklenir; keylogger yöntemi kullanılmaz.
- **Gereksinim (T62):** Üç faz yapılır; ekran görüntüleri orantı ve UI standartları için incelenir.
- **Kararlar:** S11 B (durduğu ana kadar sayılır), S12 A (kendiliğinden devam etmez, kartta not), S13 A (varsayılan
  kapalı, 5 dakika, ayar açıkken kilit hemen durdurur).
- **Yapılan:** Task Timer `feature/TTW-18-afk-shutdown` (`46c33e4`); ayrıntı Task Timer `docs/tasks/TTW-18/MAIN_TODO.md`.
- **Testler:** Task Timer birim testleri 48/48; Sandbox'ta uzaklaşma uçtan uca (1 dakika → görev 60. saniyede durdu,
  not göründü, `tasks.json` 60 sn ve `isRunning: false`, `.bak` yedeği paket klasöründe oluştu); widget ailesi UI
  testleri 8/8.
- **UI incelemesi:** İlk denemede dişli alt sırada `+`'ya yapışık ve sağa yığılmıştı, aç/kapa Windows dilinde
  "Açık/Kapalı" yazıyordu; dişli başlık çubuğuna alındı, "On/Off" yapıldı.
  `screens/ttw18-settings-hover.png`, `screens/ttw18-settings-on.png`, `screens/ttw18-paused-away.png`,
  `screens/ttw18-restarted.png`.
- **Deneme:** Task Timer Store kopyası 1.1.93 kullanıcının bilgisayarına kuruldu; uyku/kilit/kapanma dinleyicisi
  açılışta kayıtlı. Gerçek uyku, kilit ve Windows kapanması Sandbox'ta denenemedi; kullanıcının bilgisayarında
  denenecek.

