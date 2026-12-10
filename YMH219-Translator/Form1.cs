using System.Net.Http;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _servis = new CeviriServisi();
        private readonly GecmisServisi _gecmis = new GecmisServisi();

        public Form1()
        {
            InitializeComponent();

            // Olaylar burada bağlanır
            Load += Form1_Load;
            btnCevir.Click += btnCevir_Click;
            btnDegistir.Click += btnDegistir_Click;
            btnGecmisTemizle.Click += btnGecmisTemizle_Click;
            lstGecmis.SelectedIndexChanged += lstGecmis_SelectedIndexChanged;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Her ComboBox için ayrı liste kullanılır, böylece seçimler birbirini etkilemez
            cmbKaynak.DataSource = DilListesiOlustur();
            cmbHedef.DataSource = DilListesiOlustur();

            cmbKaynak.SelectedIndex = 0; // İngilizce
            cmbHedef.SelectedIndex = 1;  // Türkçe

            lblDurum.Text = "Hazır.";
            GecmisiYenile();
        }

        private List<Dil> DilListesiOlustur()
        {
            return new List<Dil>
            {
                new Dil("İngilizce", "en"),
                new Dil("Türkçe", "tr"),
                new Dil("Arapça", "ar"),
                new Dil("Almanca", "de"),
                new Dil("Fransızca", "fr"),
                new Dil("İspanyolca", "es"),
                new Dil("Rusça", "ru")
            };
        }

        private void GecmisiYenile()
        {
            lstGecmis.Items.Clear();

            foreach (CeviriKaydi kayit in _gecmis.Kayitlar)
            {
                lstGecmis.Items.Add(kayit);
            }
        }

        private async void btnCevir_Click(object? sender, EventArgs e)
        {
            Dil kaynak = (Dil)cmbKaynak.SelectedItem!;
            Dil hedef = (Dil)cmbHedef.SelectedItem!;

            // İstek sürerken butonu kapat, arayüz donmasın
            btnCevir.Enabled = false;
            lblDurum.ForeColor = Color.Black;
            lblDurum.Text = "Çevriliyor...";

            try
            {
                string ceviri = await _servis.CevirAsync(txtGiris.Text, kaynak.Kod, hedef.Kod);

                txtSonuc.Text = ceviri;
                lblDurum.ForeColor = Color.Green;
                lblDurum.Text = "Çeviri tamamlandı.";

                // Başarılı çeviriyi geçmişe ekle
                _gecmis.Ekle(new CeviriKaydi
                {
                    Tarih = DateTime.Now,
                    KaynakKod = kaynak.Kod,
                    HedefKod = hedef.Kod,
                    Metin = txtGiris.Text,
                    Ceviri = ceviri
                });
                GecmisiYenile();
            }
            catch (ArgumentException ex)
            {
                // Girdi hataları
                lblDurum.ForeColor = Color.OrangeRed;
                lblDurum.Text = ex.Message;
            }
            catch (HttpRequestException)
            {
                // İnternet yok veya servis hatası
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "İnternet bağlantısı yok veya servise ulaşılamıyor.";
            }
            catch (TaskCanceledException)
            {
                // Zaman aşımı
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "İstek zaman aşımına uğradı. Tekrar deneyin.";
            }
            catch (Exception ex)
            {
                lblDurum.ForeColor = Color.Red;
                lblDurum.Text = "Beklenmeyen hata: " + ex.Message;
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }

        private void btnDegistir_Click(object? sender, EventArgs e)
        {
            // Kaynak ve hedef dili yer değiştir
            int kaynakIndex = cmbKaynak.SelectedIndex;
            cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
            cmbHedef.SelectedIndex = kaynakIndex;
        }

        private void btnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            _gecmis.Temizle();
            GecmisiYenile();
        }

        private void lstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Seçilen kaydı giriş ve sonuç kutularında göster
            if (lstGecmis.SelectedItem is CeviriKaydi kayit)
            {
                txtGiris.Text = kayit.Metin;
                txtSonuc.Text = kayit.Ceviri;
            }
        }
    }
}