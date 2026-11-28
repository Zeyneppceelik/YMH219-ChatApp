# 💬 YMH219 - İstemci-Sunucu Chat Uygulaması

![Dil](https://img.shields.io/badge/Dil-C%23-239120)
![Framework](https://img.shields.io/badge/.NET-8.0-512BD4)
![Arayüz](https://img.shields.io/badge/Aray%C3%BCz-Windows%20Forms-0078D6)

## 📌 Proje Hakkında

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında C# ve Windows Forms ile geliştirilmiş TCP/IP tabanlı bir sohbet uygulamasıdır. Bir **sunucu** ve ona bağlanan bir veya daha fazla **istemci** aynı bilgisayarda ya da aynı yerel ağda gerçek zamanlı olarak mesajlaşabilir.

Projenin amacı; istemci-sunucu mimarisini, TCP üzerinden veri iletimini, async/await ile eş zamanlı çalışmayı ve arayüzün başka thread'lerden güvenli şekilde güncellenmesini uygulamalı olarak göstermektir.

**Kullanılan ders kavramları**
- TCP/IP temelleri: `TcpListener` (sunucu) ve `TcpClient` (istemci)
- `NetworkStream` üzerinde `StreamReader` / `StreamWriter` ile satır tabanlı mesajlaşma
- Asenkron işlemler (`async` / `await`, `CancellationToken`) ve hata yönetimi
- Thread güvenliği: `lock`, `SemaphoreSlim`, `Invoke` / `BeginInvoke`
- Form kontrolleri, mesaj listesi ve bağlantı durumu göstergesi

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# | Programlama dili |
| .NET 8 | Çalışma ortamı |
| Windows Forms | Sunucu ve istemci arayüzleri |
| System.Net.Sockets | TCP bağlantıları |
| Visual Studio 2022 | Geliştirme ortamı |
| NuGet paketleri | Kullanılmamıştır |

## 🚀 Kurulum ve Çalıştırma

1. Depoyu klonlayın:
   ```sh
   git clone https://github.com/Zeyneppceelik/YMH219-ChatApp.git
   ```
2. `ChatUygulamasi.sln` dosyasını Visual Studio 2022 ile açın.
3. Çözüme sağ tıklayıp **Başlangıç Projelerini Yapılandır → Birden çok başlangıç projesi** seçin, `ChatServerGUI` ve `ChatClientGUI` için **Başlat** seçin.
4. **F5** ile başlatın. İkinci bir istemci için `ChatClientGUI\bin\Debug\net8.0-windows\ChatClientGUI.exe` dosyasını ayrıca açabilirsiniz.

**Kullanım**
1. Sunucu penceresinde portu kontrol edip (varsayılan `7890`) **Sunucuyu Başlat**'a basın.
2. İstemcide sunucu IP'sini (aynı bilgisayar için `127.0.0.1`, aynı ağdaki başka bilgisayar için sunucu ekranında yazan IP), portu ve kullanıcı adını girip **Bağlan**'a basın.
3. Mesaj yazıp **Gönder**'e veya Enter'a basın. Özel mesaj için: `/w kullanıcıadı mesaj`
4. **Bağlantıyı Kes** ile sohbetten ayrılın.

> Başka bir bilgisayardan bağlanırken Windows Güvenlik Duvarı sunucu için izin isteyebilir.

## ✨ Temel Özellikler

**Sunucu (ChatServerGUI)**
- Belirtilen portta tüm ağ arayüzlerini dinler, aynı anda birden fazla istemciyi kabul eder.
- **Bağlı istemciler listelenir:** kullanıcı adı, IP adresi:port ve bağlanma saati.
- Gelen mesajları diğer istemcilere iletir, katılma/ayrılma duyurularını yapar.
- Tüm olaylar saat bilgisiyle sunucu kayıtlarında gösterilir.
- Aynı kullanıcı adıyla ikinci bağlantıyı reddeder.
- Bilgisayarın yerel IP adreslerini gösterir. Port kullanılıyorsa uyarı verir.

**İstemci (ChatClientGUI)**
- Sunucu IP'si, port ve **kullanıcı adı** ile bağlanma.
- **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri.
- Gönderilen ve alınan mesajlar **zaman bilgisiyle** gösterilir.
- Bağlantı durumu renkli olarak gösterilir: "Bağlı (ad)" / "Bağlı değil".
- Sunucu kapanırsa veya bağlantı koparsa uygulama **kapanmaz**, kullanıcıya bildirilir.

**İsteğe bağlı geliştirmeler**
- Birden fazla istemcinin aynı sohbet odasına katılması
- **Özel mesaj:** `/w kullanıcıadı mesaj`
- **Mesaj geçmişinin dosyaya kaydedilmesi:** sunucudaki "Geçmişi Kaydet" butonu

### Sınıf Yapısı

| Proje | Sınıf | Sorumluluğu |
|---|---|---|
| ChatServerGUI | `ChatServer` | `TcpListener` ile istemci kabulü, her istemcinin async dinlenmesi, mesaj iletme, özel mesaj, istemci listesi (`lock` ile) |
| ChatServerGUI | `ClientInfo` | Bağlı istemcinin adı, IP:port, bağlanma saati ve mesaj gönderme (`SemaphoreSlim` ile) |
| ChatServerGUI | `Form1` | Sunucu arayüzü: başlat/durdur, istemci listesi, kayıtlar, geçmişi kaydetme |
| ChatClientGUI | `ChatConnection` | Sunucuya bağlanma, mesaj gönderme, gelen mesajları async dinleme, bağlantıyı kesme |
| ChatClientGUI | `Form1` | İstemci arayüzü: bağlantı bilgileri, mesaj listesi, durum göstergesi |

### Mesaj Protokolü

Her mesaj tek bir satırdır (`StreamWriter.WriteLine` / `StreamReader.ReadLine`):
1. İstemcinin gönderdiği **ilk satır kullanıcı adıdır**.
2. Sonraki her satır bir sohbet mesajıdır. `/w ad mesaj` ile başlayan satırlar özel mesajdır.
3. Sunucu mesajları `[gönderen]: mesaj` biçiminde iletir, duyurular `--- ... ---` biçimindedir.

### Hata Yönetimi

| Durum | Davranış |
|---|---|
| Sunucu kapalı / IP yanlış | "Sunucuya bağlanılamadı" mesajı, 5 saniye zaman aşımı, uygulama çalışmaya devam eder |
| Bağlantı aniden koptu | `IOException` yakalanır, istemcide "bağlantı koptu" yazar, butonlar sıfırlanır |
| Port kullanılıyor / geçersiz port | Sunucuda uyarı mesajı gösterilir |
| Aynı kullanıcı adı | Sunucu bağlantıyı reddeder ve sebebini bildirir |
| Olmayan kullanıcıya özel mesaj | Gönderene uyarı gider |

## 📸 Ekran Görüntüleri

**İstemci:** bağlantı, katılma duyuruları ve özel mesaj

![İstemci](screenshots/istemci.png)

**Sunucu:** bağlı istemciler listesi ve saatli sunucu kayıtları

![Sunucu](screenshots/sunucu.png)

## 📝 Bilinen Sınırlamalar / Geliştirme Notları

- Mesajlar şifrelenmeden düz metin olarak gönderilir. Uygulama yalnızca yerel ağ ve eğitim amaçlıdır.
- Tek bir sohbet odası vardır. Mesaj geçmişi yalnızca "Geçmişi Kaydet" ile dosyaya yazılır, kalıcı veritabanı yoktur.
- Proje 2025 yılında konsol tabanlı sunucu ve Windows Forms istemci olarak yazılmıştı. 2026'da föy gereksinimlerine göre sunucuya Windows Forms arayüzü eklenmiş, bağlantı kodu async/await ve StreamReader/StreamWriter yapısına geçirilmiştir.

## 👩‍💻 Geliştirici

- **Ad Soyad:** Zeynep Çelik
- **Öğrenci No:** 240541057
- **Ders:** YMH 219 - Nesne Tabanlı Programlama
