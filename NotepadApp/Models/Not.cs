using System.Text;

namespace NotepadApp.Models
{
    /// <summary>
    /// Tek bir notu temsil eder. JSON serileştirme için özellikleri public get/set'tir.
    /// </summary>
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string Kategori { get; set; } = "Genel";
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlemeTarihi { get; set; } = DateTime.Now;

        public Not()
        {
        }

        public Not(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = OlusturmaTarihi;
        }

        /// <summary>
        /// Notun içeriğini değiştirir ve düzenleme tarihini günceller.
        /// </summary>
        public void Guncelle(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = string.IsNullOrWhiteSpace(kategori) ? "Genel" : kategori;
            DuzenlemeTarihi = DateTime.Now;
        }

        /// <summary>
        /// Notun başlık, içerik veya kategorisinde aranan metin geçiyor mu?
        /// </summary>
        public bool Iceriyor(string arananMetin)
        {
            if (string.IsNullOrWhiteSpace(arananMetin))
                return true;

            var karsilastirma = StringComparison.CurrentCultureIgnoreCase;
            return Baslik.Contains(arananMetin, karsilastirma)
                || Icerik.Contains(arananMetin, karsilastirma)
                || Kategori.Contains(arananMetin, karsilastirma);
        }

        /// <summary>
        /// Notu .txt dışa aktarımı için düz metne çevirir.
        /// </summary>
        public string DuzMetneCevir()
        {
            var sb = new StringBuilder();
            sb.AppendLine(Baslik);
            sb.AppendLine(new string('=', Math.Max(Baslik.Length, 10)));
            sb.AppendLine($"Kategori        : {Kategori}");
            sb.AppendLine($"Oluşturulma     : {OlusturmaTarihi:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Son düzenleme   : {DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
            sb.AppendLine();
            sb.AppendLine(Icerik);
            return sb.ToString();
        }

        public override string ToString()
        {
            return $"[{Kategori}] {Baslik}";
        }
    }
}
