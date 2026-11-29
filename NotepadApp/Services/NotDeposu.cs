using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using NotepadApp.Models;

namespace NotepadApp.Services
{
    /// <summary>
    /// Notları bellekte bir List&lt;Not&gt; içinde tutar; JSON dosyasına kaydeder ve geri yükler.
    /// </summary>
    public class NotDeposu
    {
        private readonly List<Not> notlar = new List<Not>();

        private static readonly JsonSerializerOptions JsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public string DosyaYolu { get; private set; }

        public IReadOnlyList<Not> Notlar => notlar;

        public int NotSayisi => notlar.Count;

        public NotDeposu(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        /// <summary>
        /// Varsayılan kayıt yeri: %AppData%\YMH219-NotepadApp\notlar.json
        /// </summary>
        public static string VarsayilanDosyaYolu()
        {
            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-NotepadApp");
            return Path.Combine(klasor, "notlar.json");
        }

        public Not Ekle(string baslik, string icerik, string kategori)
        {
            BaslikKontrol(baslik);
            var yeniNot = new Not(baslik.Trim(), icerik, kategori.Trim());
            notlar.Add(yeniNot);
            return yeniNot;
        }

        public void Guncelle(Not not, string baslik, string icerik, string kategori)
        {
            BaslikKontrol(baslik);
            if (!notlar.Contains(not))
                throw new InvalidOperationException("Güncellenmek istenen not listede bulunamadı.");

            not.Guncelle(baslik.Trim(), icerik, kategori.Trim());
        }

        public bool Sil(Not not)
        {
            return notlar.Remove(not);
        }

        /// <summary>
        /// Arama metnine uyan notları, en son düzenlenen en üstte olacak şekilde döndürür.
        /// </summary>
        public List<Not> Ara(string arananMetin)
        {
            return notlar
                .Where(n => n.Iceriyor(arananMetin))
                .OrderByDescending(n => n.DuzenlemeTarihi)
                .ToList();
        }

        public List<string> Kategoriler()
        {
            return notlar.Select(n => n.Kategori)
                         .Distinct(StringComparer.CurrentCultureIgnoreCase)
                         .OrderBy(k => k)
                         .ToList();
        }

        /// <summary>
        /// Tüm notları JSON olarak DosyaYolu'na yazar.
        /// </summary>
        public void Kaydet()
        {
            DosyayaKaydet(DosyaYolu);
        }

        public void DosyayaKaydet(string yol)
        {
            string? klasor = Path.GetDirectoryName(yol);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(notlar, JsonAyarlari);

            // Önce geçici dosyaya yazıp sonra yerine taşıyoruz;
            // yazma sırasında hata olursa eski kayıt bozulmaz.
            string geciciYol = yol + ".tmp";
            File.WriteAllText(geciciYol, json, Encoding.UTF8);
            File.Move(geciciYol, yol, overwrite: true);
        }

        /// <summary>
        /// DosyaYolu'ndaki JSON'u yükler. Dosya yoksa veya bozuksa uygulama çökmez,
        /// boş listeyle devam edilir ve sonuç mesajı döndürülür.
        /// </summary>
        public YuklemeSonucu Yukle()
        {
            return DosyadanYukle(DosyaYolu);
        }

        public YuklemeSonucu DosyadanYukle(string yol)
        {
            if (!File.Exists(yol))
            {
                notlar.Clear();
                return new YuklemeSonucu(false, "Kayıt dosyası bulunamadı, yeni bir not defteri başlatıldı.");
            }

            try
            {
                string json = File.ReadAllText(yol, Encoding.UTF8);
                var okunan = string.IsNullOrWhiteSpace(json)
                    ? new List<Not>()
                    : JsonSerializer.Deserialize<List<Not>>(json, JsonAyarlari) ?? new List<Not>();

                notlar.Clear();
                notlar.AddRange(okunan.Where(n => n != null));
                DosyaYolu = yol;
                return new YuklemeSonucu(true, $"{notlar.Count} not yüklendi.");
            }
            catch (JsonException)
            {
                string yedekYol = Path.ChangeExtension(yol, ".bozuk.json");
                File.Copy(yol, yedekYol, overwrite: true);
                notlar.Clear();
                return new YuklemeSonucu(false,
                    $"Kayıt dosyası bozuk olduğu için okunamadı. Yedeği alındı: {yedekYol}");
            }
            catch (IOException ex)
            {
                notlar.Clear();
                return new YuklemeSonucu(false, $"Dosya okunamadı: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                notlar.Clear();
                return new YuklemeSonucu(false, $"Dosyaya erişim izni yok: {ex.Message}");
            }
        }

        /// <summary>
        /// Tek bir notu StreamWriter ile düz metin (.txt) olarak dışa aktarır.
        /// </summary>
        public static void TxtOlarakDisaAktar(Not not, string yol)
        {
            using var yazici = new StreamWriter(yol, false, Encoding.UTF8);
            yazici.Write(not.DuzMetneCevir());
        }

        private static void BaslikKontrol(string baslik)
        {
            if (string.IsNullOrWhiteSpace(baslik))
                throw new ArgumentException("Not başlığı boş olamaz.");
        }
    }

    public class YuklemeSonucu
    {
        public bool Basarili { get; }
        public string Mesaj { get; }

        public YuklemeSonucu(bool basarili, string mesaj)
        {
            Basarili = basarili;
            Mesaj = mesaj;
        }
    }
}
