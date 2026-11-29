# YMH219 - Not Defteri Uygulaması (NotepadApp)

Notları bilgisayarda kalıcı olarak saklayan bir **Windows Forms** not defteri uygulaması.
Projenin odağı **dosya işlemleri (File I/O)** ve **JSON serileştirme**dir: notlar bir `List<Not>`
koleksiyonunda tutulur, her işlemden sonra JSON dosyasına yazılır ve uygulama yeniden açıldığında
otomatik olarak geri yüklenir.

> Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi.

## Kullanılan Teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çalışma zamanı |
| Windows Forms | Masaüstü arayüz (ListBox, TextBox, RichTextBox, ComboBox, MenuStrip, StatusStrip, ErrorProvider) |
| `System.Text.Json` | Not listesinin JSON'a serileştirilmesi / JSON'dan okunması |
| `System.IO` (`File`, `StreamWriter`, `Directory`) | Kayıt dosyası, yedekleme ve `.txt` dışa aktarma |

Harici NuGet paketi kullanılmamıştır; tüm kütüphaneler .NET ile birlikte gelir.

## Kurulum ve Çalıştırma

1. Gereksinim: Windows, **Visual Studio 2026** (".NET masaüstü geliştirme" iş yükü) veya .NET 10 SDK.
2. Depoyu klonlayın:
   ```bash
   git clone https://github.com/EmreCansever/YMH219-NotepadApp.git
   ```
3. `NotepadApp.sln` dosyasını Visual Studio ile açın.
4. **Ctrl+F5** (Hata Ayıklama Olmadan Başlat) ile çalıştırın.

Komut satırından: `dotnet run --project NotepadApp`

Notlar şu dosyada saklanır: `%AppData%\YMH219-NotepadApp\notlar.json`
(Uygulama içinde **Yardım → Kayıt Dosyasının Yeri** menüsünden de görülebilir.)

## Temel Özellikler

- **Not ekleme, listeleme, düzenleme ve silme** (başlık + içerik + kategori). Silmeden önce onay sorulur.
- **Oluşturma ve son düzenleme tarihi**: her notta tutulur ve ekranda gösterilir; liste en son düzenlenen not en üstte olacak şekilde sıralanır.
- **JSON serileştirme ile kalıcılık**: her ekleme/güncelleme/silme işleminden sonra ve form kapanırken otomatik kaydedilir; açılışta otomatik geri yüklenir.
- **JSON Kaydet / Yükle**: `Dosya` menüsünden notlar elle kaydedilebilir, farklı bir JSON dosyasına yedeklenebilir veya başka bir JSON dosyasından yüklenebilir.
- **TXT dışa aktarma**: seçili not, başlık / kategori / tarihlerle birlikte `StreamWriter` ile düz metin dosyasına yazılır.
- **Arama / filtreleme**: başlık, içerik veya kategoriye göre anlık arama.
- **Kategori desteği**: Genel, Okul, Kişisel, İş veya kullanıcının yazdığı yeni bir kategori.
- **Hata yönetimi**:
  - Kayıt dosyası yoksa uygulama çökmez, boş not defteriyle başlar.
  - JSON dosyası bozuksa okunamayan dosyanın `.bozuk.json` uzantılı yedeği alınır ve kullanıcı uyarılır.
  - Dosya okuma/yazma ve erişim izni hataları yakalanıp mesaj kutusuyla bildirilir.
  - Kayıt sırasında önce geçici dosyaya yazılıp sonra yerine taşınır; yazma yarıda kalırsa eski kayıt bozulmaz.
  - Boş başlıkla kayıt engellenir (ErrorProvider + durum çubuğu mesajı).

## Sınıf Tasarımı

```
NotepadApp/
├── Program.cs              → Uygulamanın giriş noktası
├── MainForm.cs             → Arayüz ve olay yönetimi (yalnızca kullanıcı etkileşimi)
├── Models/
│   └── Not.cs              → Tek bir not: Id, Baslik, Icerik, Kategori, OlusturmaTarihi, DuzenlemeTarihi
└── Services/
    └── NotDeposu.cs        → List<Not> yönetimi, arama, JSON kaydet/yükle, TXT dışa aktarma
```

- `Not`: veriyi ve nota özgü davranışları (`Guncelle`, `Iceriyor`, `DuzMetneCevir`) içerir.
- `NotDeposu`: koleksiyonu kapsüller (dışarıya `IReadOnlyList<Not>` verir), dosya işlemlerini tek yerde toplar.
- `YuklemeSonucu`: yükleme işleminin başarılı olup olmadığını ve kullanıcıya gösterilecek mesajı taşır.
- `MainForm`: iş kurallarını `NotDeposu`'na bırakır; sadece arayüzü günceller.

## Ekran Görüntüleri

**Ana ekran — not listesi ve düzenleme alanı**

![Ana ekran](docs/screenshots/01-ana-ekran.png)

**Arama / filtreleme ("okul" araması)**

![Arama](docs/screenshots/02-arama.png)

**Uygulama kapatılıp yeniden açıldığında notlar JSON'dan otomatik yüklenir**

![Yeniden açılış](docs/screenshots/03-yeniden-acilis.png)

**Dosya menüsü — JSON kaydet/yükle ve TXT dışa aktarma**

![Dosya menüsü](docs/screenshots/04-dosya-menusu.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar düz metin olarak saklanır; RichTextBox'taki kalın/italik gibi biçimlendirmeler kaydedilmez.
- Kayıt dosyası şifrelenmez; hassas bilgi saklamak için uygun değildir.
- "JSON Dosyasından Yükle" mevcut notların yerine seçilen dosyadaki notları getirir (birleştirme yapmaz); bu yüzden işlem öncesinde onay sorulur.
- Geliştirme fikirleri: notları birleştirerek içe aktarma, etiketler (birden fazla kategori), karanlık tema, geri al (undo).

## Öğrenci

- **Ad Soyad:** Emre Cansever
- **Öğrenci No:** 250541060
- **Ders:** Nesne Tabanlı Programlama (YMH 219)
