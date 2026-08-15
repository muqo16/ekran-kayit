<div align="center">

<img src="docs/banner.png" alt="Ekran Kayıt Banner" width="100%" style="border-radius: 12px; margin-bottom: 20px;" />

# 🎬 Ekran Kayıt (Screen Recorder Studio)

**Modern, Yüksek Performanslı ve Akıcı Windows Ekran & Ses Kayıt Uygulaması**

[![MIT License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-8.0--windows-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011%20(64--bit)-0078D6?logo=windows)](https://microsoft.com/windows)
[![Author](https://img.shields.io/badge/Geliştirici-Muzaffer%20Ulusoy-FF5722)](https://ulusoydigital.com)
[![Brand](https://img.shields.io/badge/Marka-Ulusoy%20Digital-0284C7)](https://ulusoydigital.com)

<p align="center">
  <a href="#-özellikler">Özellikler</a> •
  <a href="#-hızlı-başlangıç--indirme">İndirme</a> •
  <a href="#-kısayol-tuşları">Kısayol Tuşları</a> •
  <a href="#-ses-karıştırıcı--mikser">Ses Mikseri</a> •
  <a href="#-geliştirici--marka">Geliştirici</a> •
  <a href="#-lisans">Lisans</a>
</p>

---

</div>

## 🌟 Genel Bakış

**Ekran Kayıt**, Windows kullanıcıları için özel olarak tasarlanmış, donanım hızlandırmalı modern bir ekran ve ses kayıt aracıdır. Karmaşık ve ağır kayıt programlarının aksine; minimalist, kesintisiz kayan araç çubuğu, anlık geçici çizim kalemi, bağımsız mikrofon/PC ses mikseri ve akıllı global kısayol desteği ile en pratik deneyimi sunar.

> Developed by **Muzaffer Ulusoy** | [ulusoydigital.com](https://ulusoydigital.com)

---

## ✨ Temel Özellikler

### 🎯 Esnek Kayıt Modları
- **Tam Ekran Kaydı:** Ana monitörünüzün tamamını tek tıkla Full HD (1080p) veya 4K Ultra HD olarak 30 FPS kalitesinde kaydeder.
- **Bölgesel Alan Seçimi (Kırpma):** Ekranın dilediğiniz bir bölgesini farenizle çizerek seçin ve yalnızca o alanı kaydedin.

### 📌 Kesintisiz Kayan Araç Çubuğu (Floating Toolbar)
- Kayıt başladığında ana pencere gizlenir ve ekranın sağ kenarında şık bir kontrol paneli belirir.
- Kayıt durdurulsa bile araç çubuğu kapanmaz; **"KAYDA HAZIR"** modunda kalarak tek tıkla yeni kayıt başlatmanızı sağlar.
- `›` butonu ile sağ kenara ince bir sekme olarak gizlenebilir ve istenildiğinde `‹` ile anında geri açılabilir.

### 🎙️ Bağımsız Ses Mikseri & Seviye Ayarı
- **Mikrofon Düzeyi (%0 – %100):** Kendi sesinizi dilediğiniz seviyede ayarlayın.
- **Sistem / PC Ses Düzeyi (%0 – %100):** Oyun veya müzik sesini mikrofonunuzu bastırmayacak şekilde bağımsız olarak kısın.
- **Tek Tıkla Susturma (Mute):** Kayıt esnasında sağdaki panelden hem mikrofonu hem de PC sesini anlık açıp kapatabilme.
- **Mono / Stereo Desteği:** Tek kanallı mikrofonlar için otomatik mono optimizasyonu.

### ✏️ Anlık Geçici Çizim Kalemi (Live Annotation)
- Sol fare tuşunu belirlediğiniz süre boyunca (örn. 3 saniye) basılı tuttuğunuzda geçici kalem otomatik açılır.
- Ekranda önemli noktaları çizebilir, vurgulayabilirsiniz.
- Çizimler belirlediğiniz süre sonunda (örn. 3 saniye sonra) ekrandan ve videodan otomatik olarak kaybolur.

### ⌨️ Dinamik Kısayol Tuşları (Key-Capture)
- Klavyenizdeki herhangi bir tuş kombinasyonunu (`F9`, `Ctrl+Shift+S`, `Ctrl+Alt+R` vb.) kutuya tıklayıp doğrudan tuşlara basarak atayabilirsiniz.

### 📁 Kalıcı Klasör Hafızası
- Çıktı klasörünüz `ayarlar.json` üzerinden kalıcı olarak saklanır; uygulama her açıldığında kaldığı yerden devam eder.
- Arayüzdeki **"Aç"** butonu ile kayıtlarınıza tek tıkla erişebilirsiniz.

---

## ⌨️ Varsayılan Kısayol Tuşları

| İşlem | Varsayılan Kısayol | Açıklama |
| :--- | :--- | :--- |
| **Kaydı Başlat** | `Ctrl + Alt + R` | Anında ekran kaydını başlatır |
| **Kaydı Durdur** | `Ctrl + Alt + S` | Kaydı bitirir ve videoyu kaydeder |
| **Duraklat / Sürdür** | `Ctrl + Alt + D` | Kaydı duraklatır veya kaldığı yerden devam ettirir |
| **Tam Ekran Görüntüsü** | `Ctrl + Alt + P` | Tüm ekranın resmini çeker ve klasöre kaydeder |
| **Alan Seçerek SS** | `Ctrl + Alt + A` | Seçtiğiniz bölgenin ekran görüntüsünü alır |

*Tüm kısayol kombinasyonları uygulama arayüzünden kişiselleştirilebilir.*

---

## 🚀 Hızlı Başlangıç & İndirme

### 1. Hazır Çalıştırılabilir Sürüm (EXE)
Doğrudan kullanmak için [publish-guncel/EkranKayit.exe](publish-guncel/EkranKayit.exe) dosyasını indirip çalıştırabilirsiniz. Kurulum gerektirmez.

### 2. Kaynak Koddan Derleme
Projeyi yerel ortamınızda çalıştırmak veya geliştirmek için:

```bash
# 1. Depoyu klonlayın
git clone https://github.com/muqo16/ekran-kayit.git

# 2. Proje dizinine gidin
cd ekran-kayit/EkranKayit

# 3. Bağımlılıkları geri yükleyin ve derleyin
dotnet build

# 4. Uygulamayı başlatın
dotnet run
```

---

## 💻 Sistem Gereksinimleri

- **İşletim Sistemi:** Windows 10 / Windows 11 (64-bit)
- **Çalışma Zamanı:** .NET 8.0 Desktop Runtime x64
- **Donanım:** Donanım hızlandırmalı video kodlama (NVENC / Intel QuickSync / AMD AMF) önerilir.

---

## 👨‍💻 Geliştirici & Marka

Bu proje **Muzaffer Ulusoy** tarafından geliştirilmiş olup **Ulusoy Digital** markasının açık kaynaklı bir yazılım ürünüdür.

- **Geliştirici:** Muzaffer Ulusoy
- **Marka / Web Sitesi:** [ulusoydigital.com](https://ulusoydigital.com)
- **GitHub:** [@muqo16](https://github.com/muqo16)

---

## 📄 Lisans

Bu proje **[MIT Lisansı](LICENSE)** kapsamında lisanslanmıştır. Ticari ve kişisel projelerinizde özgürce kullanabilir, değiştirebilir ve dağıtabilirsiniz.
