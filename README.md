<div align="center">

# ⚙️ GearCore

**Izgara tabanlı dişli çark yerleştirme ve zincirleme tetikleme mekaniğiyle yeniden yorumlanmış, dalga bazlı bir 2D aksiyon-strateji / tower defense oyunu.**

![Unity](https://img.shields.io/badge/Unity-6.0_LTS-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-.NET-512BD4?logo=csharp&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Mobil-3DDC84)
![Tür](https://img.shields.io/badge/Tür-Tower_Defense-orange)
![Durum](https://img.shields.io/badge/Durum-Tamamlandı-brightgreen)

</div>

<p align="center">
  <img src="docs/images/main-menu.png" width="180" alt="Ana menü" />
  <img src="docs/images/forge.png" width="180" alt="Demirhane" />
  <img src="docs/images/gem-system.png" width="180" alt="Gem sistemi" />
  <img src="docs/images/library.png" width="180" alt="Kütüphane" />
</p>

---

## 📖 Hakkında

**GearCore**, Unity ile iki akademik dönem boyunca geliştirilmiş bir mobil oyundur. Klasik tower defense formülüne **dişli çark mekaniği** metaforuyla yeni bir katman ekler: oyuncu ızgaraya dişliler yerleştirir, bu dişliler birbirine bağlanarak sistemler oluşturur ve **ana çark** tüm sistemi sırayla tetikler. Tetiklenen her dişli kendi işini yapar: ateş topu fırlatır, dost birlik çağırır, üssü iyileştirir ya da altın üretir.

Her wave iki aşamadan oluşur:

1. **🔧 İnşa aşaması (Build):** Altınla dişli satın al, ızgaraya yerleştir, aynı seviyedeki dişlileri birleştir (merge), gem tak.
2. **⚔️ Savaş aşaması (Combat):** Dişli zinciri çalışır, birlikler çağrılır ve düşman dalgası karşılanır.

> Bu proje, Konya Teknik Üniversitesi Bilgisayar Mühendisliği Bölümü **Bitirme Projesi** kapsamında geliştirilmiştir.

---

## ✨ Özellikler

### Oynanış
- **Izgara tabanlı yerleştirme:** 4×5 ızgara üzerinde sürükle-bırak ile dişli yerleştirme
- **Zincirleme tetikleme:** Ana çark, bağlı dişli gruplarını (GearSystem) yukarı, sol, aşağı, sağ sırasıyla tetikler. Bağlantılar BFS algoritmasıyla bulunur
- **Charge sistemi:** Dişliler yük biriktirir, yük 1.0'a ulaşınca davranışlarını çalıştırır; bağlı grubun toplam `gearEffect` değeri sistem çarpanını belirler
- **Merge mekaniği:** Aynı tür ve aynı seviyedeki iki dişli birleşip bir üst seviyeye yükselir (DOTween animasyonlu)
- **Gem modifikasyonları:** Belirli sayıda düşman öldürüldüğünde sahneye gem düşer, dişliye takılarak ondan çıkan birliklere efekt kazandırır
  - 🔥 **Ateş Gem'i:** Yanma (burn) efekti, süre ve saniyelik hasar
  - 💧 **Mavi Gem:** Sersemletme (stun) efekti
- **Prosedürel seviyeler:** Düşman sayısı, can, spawn hızı ve ödül çarpanları seviye numarasına göre formülle üretilir
- **Tutorial level:** Dişli yerleştirme, wave başlatma, gem ve merge mekaniklerini adım adım öğretir
- **Kütüphane ekranı:** Tüm dişli, düşman ve dost birimlerin detay kartları; kilitli içerikte açılma koşulu bilgisi

### Ekonomi ve ilerleme
- **Çift para birimi:** 💰 **Altın** (tur içi, anlık kararlar) ve 💎 **Elmas** (kalıcı, uzun vadeli yatırım)
- **Kalıcı yükseltmeler:** Saldırı gücü artışı ve her tur başında +1 altın sağlayan altın artışı
- **Seviye kilitleri:** İlerleme ve yükseltmeler `PlayerPrefs` ile cihazda saklanır
- **Ses yönetimi:** Merkezi `AudioManager`, ses seviyesi / sessize alma ayarı ve rastgele pitch varyasyonu

### ⚙️ Dişli çeşitleri

| Dişli | Tür | Etkisi | Gem uyumu |
|---|---|---|---|
| **MainGear** | Tetikleyici | Bağlı sistemleri tetikler | – |
| **FireGear** | Saldırı | En yakın düşmana ateş topu fırlatır | 🔥 |
| **CreateCharGear** | Destek | Standart dost birlik (yakın dövüşçü / uzun menzilli) çağırır | 🔥 💧 |
| **Can Gear** | Destek | Üssün canını yeniler | – |
| **Altın Gear** | Ekonomi | +1 altın ekler | – |
| **Tank Gear** | Savunma | Yüksek canlı, yavaş Tank birimi çağırır | 🔥 💧 |
| **Suikastçi Gear** | Saldırı | Düşük canlı, hızlı ve yüksek hasarlı Suikastçi çağırır | 🔥 💧 |

### 👾 Birimler

| Birim | Taraf | Can | Hız | Hasar | Özellik |
|---|---|---|---|---|---|
| Standart Düşman | Düşman | Orta | Orta | Orta | – |
| Düşman Tank | Düşman | Çok yüksek | Çok yavaş | Orta | Yüksek hasar emici |
| Standart Ally | Dost | Orta | Orta | Orta | – |
| Tank Ally | Dost | Çok yüksek | Çok yavaş | Orta | Düşman dalgasını yavaşlatır |
| Suikastçi Ally | Dost | Düşük | Çok hızlı | Çok yüksek | Güçlü düşmanları hızla bertaraf eder |

---

## 🖼️ Ekran Görüntüleri

<table>
  <tr>
    <td align="center"><img src="docs/images/main-menu.png" width="200" /><br/><sub>Ana menü</sub></td>
    <td align="center"><img src="docs/images/level-select.png" width="200" /><br/><sub>Bölüm seçimi</sub></td>
    <td align="center"><img src="docs/images/tutorial.png" width="200" /><br/><sub>Eğitim bölümü</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/images/forge.png" width="200" /><br/><sub>Demirhane</sub></td>
    <td align="center"><img src="docs/images/gem-system.png" width="200" /><br/><sub>Gem sistemi</sub></td>
    <td align="center"><img src="docs/images/library.png" width="200" /><br/><sub>Kütüphane</sub></td>
  </tr>
</table>

---

## 🏗️ Mimari

Kod tabanı (47'den fazla C# dosyası) altı katmana ayrılmıştır:

| Katman | Sorumluluk | Başlıca sınıflar |
|---|---|---|
| 1 · Meta / Kalıcı veri | Oyuncu verisi, ses, seviye ilerlemesi | `PlayerDataManager`, `LevelProgressManager`, `AudioManager` |
| 2 · Sahne ve UI | Sahne yükleme, menü, sonuç ekranı | `GameManagerSingleton`, `LoadingManager`, `MenuManager` |
| 3 · Ekonomi | Altın / elmas, dükkân işlemleri | `GoldManager`, `ShopManager`, `GemRunManager` |
| 4 · Board / Build Phase | Izgara, slot, dişli yerleştirme, sürükleme | `SlotManager`, `Slot`, `MainGear`, `Gear`, `GearDragHandler` |
| 5 · Action Phase | Düşman / ally spawn, çarpışma, hasar | `EnemySpawner`, `EnemyBehavior`, `AllyBehavior`, `FireProjectile` |
| 6 · Modifier Layer | Veri tanımları, gem efektleri | `GearData`, `AllyData`, `EnemyData`, `GemData`, `RuntimeLevelData` |

### Kullanılan teknik ve desenler

- **ScriptableObject tabanlı veri yönetimi:** `GearData`, `AllyData`, `EnemyData`, `GemData` Inspector üzerinden, kod değiştirmeden düzenlenir
- **Singleton yöneticiler:** `GameManager`, `AudioManager`, `UIManager`, `GoldManager`, `PlayerDataManager`, `LevelProgressManager`, `EnemyManager`, `AllyManager`, `GemRunManager`
- **Event-driven iletişim:** `OnWaveStarted`, `OnWaveEnded`, `OnAllWavesEnded`, `OnGameOver` olayları sistemleri gevşek bağlı şekilde koordine eder
- **BFS ile komşuluk tespiti:** `MainGear.FindAllSystems()` ızgaradaki bağlı dişli gruplarını bulur
- **Polimorfik davranışlar:** Soyut `GearBehavior` sınıfından türeyen yeni davranışlar mevcut kodu değiştirmeden eklenebilir

  | Sınıf | İşlev |
  |---|---|
  | `CreateCharBehvior` | Ally prefab'ı spawn eder (fire / stun infusion desteği) |
  | `FireGearBehavior` | En yakın düşmana fireball fırlatır |
  | `HealBaseBehavior` | Üssün canını yeniler |
  | `AddGoldBehavior` | Altın miktarını artırır |

- **Prosedürel içerik üretimi:** `LevelGenerator`, seviye numarasına göre zorluk parametrelerini hesaplar
- **Coroutine tabanlı zamanlama** ve `SceneManager.LoadSceneAsync` ile asenkron sahne geçişleri
- **Sahneler:** `MainMenuScene`, `LevelSelectScene`, `GameplayScene`, `LoadingScene`

<details>
<summary><b>🔄 Wave döngüsü akış şeması</b></summary>
<br/>
<p align="center">
  <img src="docs/images/wave-flow.png" width="520" alt="Wave döngüsü akış şeması" />
</p>
</details>

---

## 🛠️ Teknolojiler

| Bileşen | Araç |
|---|---|
| Oyun motoru | Unity 6.0 LTS |
| Dil | C# (.NET) |
| IDE | Visual Studio 2022 |
| Animasyon | DOTween |
| UI metin | TextMeshPro |
| Fizik | Unity Physics 2D |
| Veri kalıcılığı | Unity PlayerPrefs |
| Versiyon kontrolü | Git |
| Görsel üretim | Krita, Unity Asset Store, yapay zekâ destekli görsel araçlar |

---

## 🚀 Kurulum

> Projeyi çalıştırmak için **Unity Hub** ve **Unity 6.0 LTS** gerekir.

```bash
# Depoyu klonla
git clone https://github.com/<kullanici-adi>/GearCore.git
```

1. Unity Hub'da **Add → Add project from disk** ile klonlanan klasörü seç
2. Unity 6.0 LTS ile projeyi aç (paketler ilk açılışta otomatik yüklenir)
3. `MainMenuScene` sahnesini aç ve **Play** tuşuna bas

DOTween paketi projede yoksa Asset Store veya Package Manager üzerinden eklenmelidir.

---

## 🎮 Nasıl oynanır?

1. Ana menüden bir bölüm seç. İlk kez oynuyorsan **tutorial** ile başla
2. Dükkândan bir dişliyi ızgaradaki boş bir slota sürükle (yeterli altının olmalı)
3. Dişlileri ana çarka bağlanacak şekilde yan yana yerleştir. Bağlı dişliler tek bir sistem oluşturur
4. Aynı tür ve seviyedeki iki dişliyi aynı slota bırakıp **birleştir**
5. Düşman öldürdükçe düşen **gem**'leri bir dişliye sürükleyerek birimlerine efekt kazandır
6. **Wave**'i başlat ve dişli zincirinin üssünü savunmasını izle
7. Kazandığın **elmaslarla** kalıcı yükseltmeler al, yeni dişlilerin kilidini aç

---

## 🧪 Test sonuçları

| Test senaryosu | Sonuç |
|---|---|
| Wave başında altın sıfırlama (50 altınla başlama) | ✅ Başarılı |
| Merge sistemi, aynı dişli türü | ✅ Başarılı |
| Stun efekti | ✅ Başarılı |
| PlayerPrefs ses kaydı | ✅ Başarılı |
| Level select, 50 buton performansı | ✅ Başarılı |
| Kütüphane, kilitli dişli gösterimi | ✅ Başarılı |
| Burn efekti, çoklu kaynak | ⚠️ İyileştirme gerekli |

---

## ⚠️ Bilinen sorunlar ve yol haritası

**Bilinen sorunlar**
- Birden fazla ally aynı düşmana burn uyguladığında birden fazla `BurnRoutine` paralel çalışıyor ve hasar beklenenden yüksek olabiliyor. Çözüm olarak mevcut coroutine'i durdurmak veya burn stack sayısını sınırlamak planlanıyor
- Hızlı sahne geçişlerinde event aboneliklerinin `OnDestroy` içinde sistematik kaldırılması gerekiyor
- `AudioManager` içindeki `PlayGemApplied()` ve `PlayAttackSound()` sessize alma durumunda da çalıyor. Tüm ses metotları `GetFinalVolume()` kullanacak şekilde düzeltilecek
- Farklı ekran çözünürlüklerinde ve cihaz profillerinde kapsamlı mobil test henüz tamamlanmadı

**Yol haritası**
- [ ] Yeni gem tipleri (hız artışı, zehir alanı, kalkan)
- [ ] Yeni düşman çeşitleri (zırhlı, uçan, boss)
- [ ] Ally ve enemy için object pooling
- [ ] Çevrimiçi liderlik tablosu ve bulut senkronizasyonu
- [ ] Daha zengin merge zincirleri ve görsel geri bildirim

---

## 📚 Dokümantasyon

Projenin tasarım kararları, literatür taraması ve deneysel sonuçları **Bitirme Projesi Raporu**'nda ayrıntılı olarak anlatılmıştır.

---

## 👤 Geliştirici

**Burak Abanoz**
Konya Teknik Üniversitesi · Mühendislik ve Doğa Bilimleri Fakültesi · Bilgisayar Mühendisliği

**Proje danışmanı:** Prof. Dr. İsmail Babaoğlu

---

## 📄 Lisans

Lisans bilgisi henüz eklenmedi. Depoya bir `LICENSE` dosyası eklendiğinde burada belirtilecektir.

---

<div align="center">
<sub>GearCore · Konya Teknik Üniversitesi Bitirme Projesi · 2026</sub>
</div>
