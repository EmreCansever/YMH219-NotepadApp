using NotepadApp.Models;
using NotepadApp.Services;

namespace NotepadApp
{
    public class MainForm : Form
    {
        private readonly NotDeposu depo;
        private Not? seciliNot;
        private bool listeGuncelleniyor;

        private readonly TextBox txtAra = new TextBox();
        private readonly ListBox lstNotlar = new ListBox();
        private readonly TextBox txtBaslik = new TextBox();
        private readonly ComboBox cmbKategori = new ComboBox();
        private readonly RichTextBox rtbIcerik = new RichTextBox();
        private readonly Label lblTarihler = new Label();
        private readonly Button btnYeni = new Button();
        private readonly Button btnKaydet = new Button();
        private readonly Button btnSil = new Button();
        private readonly Button btnDisaAktar = new Button();
        private readonly ToolStripStatusLabel lblDurum = new ToolStripStatusLabel();
        private readonly ToolStripStatusLabel lblSayac = new ToolStripStatusLabel();
        private readonly ErrorProvider hataGosterici = new ErrorProvider();
        private readonly SplitContainer bolucu = new SplitContainer();

        public MainForm()
        {
            depo = new NotDeposu(NotDeposu.VarsayilanDosyaYolu());

            Text = "YMH219 Not Defteri";
            Font = new Font("Segoe UI", 10F);
            Size = new Size(1000, 640);
            MinimumSize = new Size(820, 520);
            StartPosition = FormStartPosition.CenterScreen;

            ArayuzuOlustur();

            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
        }

        // ---------------- Arayüz ----------------

        private void ArayuzuOlustur()
        {
            var menu = new MenuStrip();
            var dosyaMenu = new ToolStripMenuItem("&Dosya");
            dosyaMenu.DropDownItems.Add("Yeni Not", null, (s, e) => YeniNot());
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add("Notları Kaydet (JSON)", null, (s, e) => TumunuKaydet(true));
            dosyaMenu.DropDownItems.Add("JSON Dosyasından Yükle...", null, (s, e) => JsonDosyasindanYukle());
            dosyaMenu.DropDownItems.Add("Farklı Kaydet (JSON)...", null, (s, e) => FarkliKaydet());
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add("Seçili Notu TXT Olarak Dışa Aktar...", null, (s, e) => DisaAktar());
            dosyaMenu.DropDownItems.Add(new ToolStripSeparator());
            dosyaMenu.DropDownItems.Add("Çıkış", null, (s, e) => Close());
            var yardimMenu = new ToolStripMenuItem("&Yardım");
            yardimMenu.DropDownItems.Add("Kayıt Dosyasının Yeri", null, (s, e) =>
                MessageBox.Show(this, depo.DosyaYolu, "Kayıt Dosyası", MessageBoxButtons.OK, MessageBoxIcon.Information));
            menu.Items.Add(dosyaMenu);
            menu.Items.Add(yardimMenu);

            var durumCubugu = new StatusStrip();
            lblDurum.Spring = true;
            lblDurum.TextAlign = ContentAlignment.MiddleLeft;
            durumCubugu.Items.Add(lblDurum);
            durumCubugu.Items.Add(lblSayac);

            bolucu.Dock = DockStyle.Fill;
            bolucu.FixedPanel = FixedPanel.Panel1;
            bolucu.Padding = new Padding(8);

            // Sol taraf: arama + not listesi
            var solTablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            solTablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            solTablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            solTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            solTablo.Controls.Add(new Label { Text = "Ara (başlık / içerik / kategori):", AutoSize = true }, 0, 0);
            txtAra.Dock = DockStyle.Fill;
            txtAra.PlaceholderText = "Aramak için yazın...";
            txtAra.TextChanged += (s, e) => ListeyiYenile();
            solTablo.Controls.Add(txtAra, 0, 1);
            lstNotlar.Dock = DockStyle.Fill;
            lstNotlar.IntegralHeight = false;
            lstNotlar.SelectedIndexChanged += LstNotlar_SelectedIndexChanged;
            solTablo.Controls.Add(lstNotlar, 0, 2);
            bolucu.Panel1.Controls.Add(solTablo);

            // Sağ taraf: not düzenleme alanı
            var sagTablo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5, Padding = new Padding(6, 0, 0, 0) };
            sagTablo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            sagTablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sagTablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sagTablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sagTablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sagTablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            sagTablo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            sagTablo.Controls.Add(new Label { Text = "Başlık:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            txtBaslik.Dock = DockStyle.Fill;
            txtBaslik.MaxLength = 120;
            sagTablo.Controls.Add(txtBaslik, 1, 0);

            sagTablo.Controls.Add(new Label { Text = "Kategori:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            cmbKategori.Dock = DockStyle.Fill;
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDown;
            sagTablo.Controls.Add(cmbKategori, 1, 1);

            var lblIcerik = new Label { Text = "İçerik:", AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Top, Margin = new Padding(3, 8, 3, 3) };
            sagTablo.Controls.Add(lblIcerik, 0, 2);
            rtbIcerik.Dock = DockStyle.Fill;
            rtbIcerik.Font = new Font("Segoe UI", 11F);
            rtbIcerik.DetectUrls = true;
            sagTablo.Controls.Add(rtbIcerik, 1, 2);

            lblTarihler.AutoSize = true;
            lblTarihler.ForeColor = Color.DimGray;
            sagTablo.Controls.Add(lblTarihler, 1, 3);

            var butonlar = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.LeftToRight };
            ButonHazirla(btnYeni, "Yeni Not", (s, e) => YeniNot());
            ButonHazirla(btnKaydet, "Kaydet", (s, e) => NotuKaydet());
            ButonHazirla(btnSil, "Sil", (s, e) => NotuSil());
            ButonHazirla(btnDisaAktar, "TXT Dışa Aktar", (s, e) => DisaAktar());
            btnKaydet.BackColor = Color.FromArgb(46, 125, 50);
            btnKaydet.ForeColor = Color.White;
            btnSil.BackColor = Color.FromArgb(198, 40, 40);
            btnSil.ForeColor = Color.White;
            butonlar.Controls.AddRange(new Control[] { btnYeni, btnKaydet, btnSil, btnDisaAktar });
            sagTablo.Controls.Add(butonlar, 1, 4);

            bolucu.Panel2.Controls.Add(sagTablo);

            Controls.Add(bolucu);
            Controls.Add(durumCubugu);
            Controls.Add(menu);
            MainMenuStrip = menu;
            AcceptButton = null;
        }

        private static void ButonHazirla(Button buton, string metin, EventHandler tiklama)
        {
            buton.Text = metin;
            buton.AutoSize = true;
            buton.Padding = new Padding(10, 4, 10, 4);
            buton.FlatStyle = FlatStyle.System;
            buton.Click += tiklama;
        }

        // ---------------- Olaylar ----------------

        private void MainForm_Load(object? sender, EventArgs e)
        {
            bolucu.SplitterDistance = 300;

            YuklemeSonucu sonuc = depo.Yukle();
            ListeyiYenile();
            KategorileriYenile();
            YeniNot();
            DurumYaz(sonuc.Mesaj);

            if (!sonuc.Basarili && File.Exists(depo.DosyaYolu))
                MessageBox.Show(this, sonuc.Mesaj, "Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!TumunuKaydet(false))
            {
                var cevap = MessageBox.Show(this, "Notlar kaydedilemedi. Yine de çıkılsın mı?",
                    "Kayıt Hatası", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap == DialogResult.No)
                    e.Cancel = true;
            }
        }

        private void LstNotlar_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (listeGuncelleniyor)
                return;

            if (lstNotlar.SelectedItem is Not not)
                NotuGoster(not);
        }

        // ---------------- İşlemler ----------------

        private void YeniNot()
        {
            seciliNot = null;
            listeGuncelleniyor = true;
            lstNotlar.ClearSelected();
            listeGuncelleniyor = false;

            txtBaslik.Clear();
            cmbKategori.Text = "Genel";
            rtbIcerik.Clear();
            lblTarihler.Text = "Yeni not — henüz kaydedilmedi.";
            hataGosterici.SetError(txtBaslik, string.Empty);
            btnSil.Enabled = false;
            btnDisaAktar.Enabled = false;
            txtBaslik.Focus();
        }

        private void NotuGoster(Not not)
        {
            seciliNot = not;
            txtBaslik.Text = not.Baslik;
            cmbKategori.Text = not.Kategori;
            rtbIcerik.Text = not.Icerik;
            lblTarihler.Text = $"Oluşturulma: {not.OlusturmaTarihi:dd.MM.yyyy HH:mm}    " +
                               $"Son düzenleme: {not.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            hataGosterici.SetError(txtBaslik, string.Empty);
            btnSil.Enabled = true;
            btnDisaAktar.Enabled = true;
        }

        private void NotuKaydet()
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                hataGosterici.SetError(txtBaslik, "Başlık boş bırakılamaz.");
                DurumYaz("Not kaydedilmedi: başlık boş.");
                txtBaslik.Focus();
                return;
            }
            hataGosterici.SetError(txtBaslik, string.Empty);

            try
            {
                if (seciliNot == null)
                {
                    seciliNot = depo.Ekle(txtBaslik.Text, rtbIcerik.Text, cmbKategori.Text);
                    DurumYaz($"\"{seciliNot.Baslik}\" eklendi.");
                }
                else
                {
                    depo.Guncelle(seciliNot, txtBaslik.Text, rtbIcerik.Text, cmbKategori.Text);
                    DurumYaz($"\"{seciliNot.Baslik}\" güncellendi.");
                }

                TumunuKaydet(false);
                ListeyiYenile();
                KategorileriYenile();
                NotuGoster(seciliNot);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Geçersiz Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NotuSil()
        {
            if (seciliNot == null)
            {
                DurumYaz("Silmek için listeden bir not seçin.");
                return;
            }

            var cevap = MessageBox.Show(this, $"\"{seciliNot.Baslik}\" notu silinsin mi?",
                "Notu Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            string baslik = seciliNot.Baslik;
            depo.Sil(seciliNot);
            TumunuKaydet(false);
            ListeyiYenile();
            KategorileriYenile();
            YeniNot();
            DurumYaz($"\"{baslik}\" silindi.");
        }

        private void DisaAktar()
        {
            if (seciliNot == null)
            {
                MessageBox.Show(this, "Dışa aktarmak için önce listeden bir not seçin.",
                    "Not Seçilmedi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Notu TXT olarak dışa aktar",
                Filter = "Metin dosyası (*.txt)|*.txt",
                FileName = GuvenliDosyaAdi(seciliNot.Baslik) + ".txt",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                NotDeposu.TxtOlarakDisaAktar(seciliNot, dialog.FileName);
                DurumYaz($"Dışa aktarıldı: {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Dosya yazılamadı:\n{ex.Message}", "Dışa Aktarma Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TumunuKaydet(bool kullaniciyaBildir)
        {
            try
            {
                depo.Kaydet();
                if (kullaniciyaBildir)
                    DurumYaz($"{depo.NotSayisi} not kaydedildi: {depo.DosyaYolu}");
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Notlar kaydedilemedi:\n{ex.Message}", "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void JsonDosyasindanYukle()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Notları JSON dosyasından yükle",
                Filter = "JSON dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            var cevap = MessageBox.Show(this, "Mevcut notların yerine seçilen dosyadaki notlar yüklenecek. Devam edilsin mi?",
                "JSON Yükle", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            YuklemeSonucu sonuc = depo.DosyadanYukle(dialog.FileName);
            ListeyiYenile();
            KategorileriYenile();
            YeniNot();
            DurumYaz(sonuc.Mesaj);
            if (!sonuc.Basarili)
                MessageBox.Show(this, sonuc.Mesaj, "Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void FarkliKaydet()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Notları farklı kaydet",
                Filter = "JSON dosyası (*.json)|*.json",
                FileName = "notlar_yedek.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                depo.DosyayaKaydet(dialog.FileName);
                DurumYaz($"{depo.NotSayisi} not kaydedildi: {dialog.FileName}");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Dosya yazılamadı:\n{ex.Message}", "Kayıt Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------- Yardımcılar ----------------

        private void ListeyiYenile()
        {
            listeGuncelleniyor = true;
            lstNotlar.BeginUpdate();
            lstNotlar.Items.Clear();
            foreach (Not not in depo.Ara(txtAra.Text))
                lstNotlar.Items.Add(not);
            lstNotlar.EndUpdate();

            if (seciliNot != null && lstNotlar.Items.Contains(seciliNot))
                lstNotlar.SelectedItem = seciliNot;
            listeGuncelleniyor = false;

            lblSayac.Text = string.IsNullOrWhiteSpace(txtAra.Text)
                ? $"Toplam {depo.NotSayisi} not"
                : $"{lstNotlar.Items.Count} / {depo.NotSayisi} not";
        }

        private void KategorileriYenile()
        {
            string mevcut = cmbKategori.Text;
            cmbKategori.Items.Clear();
            var kategoriler = new List<string> { "Genel", "Okul", "Kişisel", "İş" };
            foreach (string k in depo.Kategoriler())
                if (!kategoriler.Contains(k, StringComparer.CurrentCultureIgnoreCase))
                    kategoriler.Add(k);
            cmbKategori.Items.AddRange(kategoriler.ToArray());
            cmbKategori.Text = mevcut;
        }

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = $"{DateTime.Now:HH:mm:ss}  {mesaj}";
        }

        private static string GuvenliDosyaAdi(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return string.IsNullOrWhiteSpace(ad) ? "not" : ad.Trim();
        }
    }
}
