using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AracKiralama
{
    public partial class Form1 : Form
    {
        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
        private readonly Veritabani veritabani = new Veritabani();
        private bool hazir;
        private bool yenileniyor;
        private DataRowView gecmisSecimi;

        private DataRowView Secim => dgvAraclar.CurrentRow?.DataBoundItem as DataRowView;

        public Form1()
        {
            InitializeComponent();
            Shown += (_, __) => Yukle();
            btnYenile.Click += (_, __) => Yukle();
            btnAra.Click += (_, __) => Ara();
            txtArama.KeyDown += (_, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                Ara();
            };
            chkMusait.CheckedChanged += (_, __) => Ara();
            dgvAraclar.SelectionChanged += (_, __) =>
            {
                if (yenileniyor) return;
                gecmisSecimi = null;
                dgvKiralamalar.ClearSelection();
                SecilenAracBilgileriniGetir();
            };
            dgvKiralamalar.KeyUp += (_, e) =>
            {
                if (dgvKiralamalar.CurrentRow == null || (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down &&
                    e.KeyCode != Keys.Home && e.KeyCode != Keys.End && e.KeyCode != Keys.PageUp && e.KeyCode != Keys.PageDown &&
                    e.KeyCode != Keys.Space)) return;
                gecmisSecimi = dgvKiralamalar.CurrentRow.DataBoundItem as DataRowView;
                SecilenAracBilgileriniGetir();
            };
            dgvKiralamalar.CellClick += (_, e) =>
            {
                if (e.RowIndex < 0) return;
                gecmisSecimi = dgvKiralamalar.Rows[e.RowIndex].DataBoundItem as DataRowView;
                SecilenAracBilgileriniGetir();
            };
            sekmeler.Selected += (_, __) =>
            {
                gecmisSecimi = null;
                dgvKiralamalar.ClearSelection();
                SecilenAracBilgileriniGetir();
            };
            nudGunSayisi.ValueChanged += (_, __) => lblToplamUcret.Text = "— TL";
            btnAracEkle.Click += (_, __) => Guvenli(AracEkle);
            btnHesapla.Click += (_, __) => Guvenli(() => Hesapla(Secim));
            btnKirala.Click += (_, __) => Guvenli(Kirala);
            btnTeslimAl.Click += (_, __) => Guvenli(TeslimAl);
            btnAracSil.Click += (_, __) => Guvenli(Sil);
        }

        private async void Yukle()
        {
            if (yenileniyor) return;
            yenileniyor = true;
            sekmeler.Enabled = false;
            lblDurum.Text = "SQL Server bağlantısı kuruluyor…";
            try
            {
                await Task.Run(() => veritabani.Hazirla());
                hazir = true;
                ListeleriYenile(Secim == null ? (int?)null : Id(Secim));
                Bildir("SQL Server bağlı");
            }
            catch (Exception hata) when (hata is SqlException || hata is ConfigurationErrorsException || hata is InvalidOperationException)
            {
                hazir = false;
                HataGoster(hata);
            }
            finally
            {
                yenileniyor = false;
                sekmeler.Enabled = true;
                SecilenAracBilgileriniGetir();
            }
        }

        private void Ara()
        {
            if (!hazir || yenileniyor) return;
            Guvenli(() =>
            {
                ListeleriYenile(Secim == null ? (int?)null : Id(Secim));
                Bildir($"{dgvAraclar.Rows.Count} araç gösteriliyor");
            });
        }

        private void ListeleriYenile(int? secilecekId = null)
        {
            var araclar = veritabani.AraclariListele(txtArama.Text.Trim(), chkMusait.Checked);
            var kiralamalar = veritabani.KiralamalariListele();
            var gelir = veritabani.GunlukGelir();

            bool onceki = yenileniyor;
            yenileniyor = true;
            try
            {
                dgvAraclar.DataSource = araclar;
                dgvKiralamalar.DataSource = kiralamalar;
                dgvKiralamalar.CurrentCell = null;
                gecmisSecimi = null;
                dgvAraclar.CurrentCell = null;
                if (secilecekId.HasValue)
                {
                    foreach (DataGridViewRow satir in dgvAraclar.Rows)
                    {
                        if (Id((DataRowView)satir.DataBoundItem) != secilecekId.Value) continue;
                        dgvAraclar.CurrentCell = satir.Cells[0];
                        break;
                    }
                }
                lblGelir.Text = Para(gelir);
            }
            finally
            {
                yenileniyor = onceki;
                SecilenAracBilgileriniGetir();
            }
        }

        private void AracEkle()
        {
            string marka = Zorunlu(txtMarka, "Marka");
            string model = Zorunlu(txtModel, "Model");
            string renk = Zorunlu(txtRenk, "Renk");
            int yil = TamSayi(nudUretimYili, "Üretim yılı");
            int kapi = TamSayi(nudKapiSayisi, "Kapı sayısı");
            if (!decimal.TryParse(nudGunlukUcret.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal ucret)
                || ucret <= 0 || ucret > nudGunlukUcret.Maximum || Math.Round(ucret, 2) != ucret)
                throw new InvalidOperationException("Günlük ücret pozitif olmalı ve en fazla iki ondalık basamak içermelidir.");

            var arac = new Otomobil(marka, model, renk, yil, ucret, kapi,
                (string)cmbYakitTuru.SelectedItem, (string)cmbVitesTuru.SelectedItem);
            int id = veritabani.AracEkle(arac);
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudGunlukUcret.Value = 0;
            nudUretimYili.Value = DateTime.Today.Year;
            nudKapiSayisi.Value = 4;
            cmbYakitTuru.SelectedIndex = 0;
            cmbVitesTuru.SelectedIndex = 0;
            KayitSonrasi(id, $"#{id} · {arac.AracBilgiGetir()} filoya eklendi");
        }

        private decimal Hesapla(DataRowView secim)
        {
            if (secim == null) throw new InvalidOperationException("Önce araç filosundan bir araç seçin.");
            if ((string)secim["Durum"] != "Müsait") throw new InvalidOperationException("Bu araç zaten kirada.");
            int gun = TamSayi(nudGunSayisi, "Gün sayısı");
            decimal toplam = OtomobileDonustur(secim).KiralamaUcretiHesapla(gun);
            lblToplamUcret.Text = Para(toplam);
            return toplam;
        }

        private void Kirala()
        {
            var secim = Secim;
            if (secim == null) throw new InvalidOperationException("Önce araç filosundan bir araç seçin.");
            if ((string)secim["Durum"] != "Müsait") throw new InvalidOperationException("Bu araç zaten kirada.");
            string musteri = Zorunlu(txtMusteri, "Müşteri adı soyadı");
            string telefon = Zorunlu(txtTelefon, "Telefon");
            if (!Regex.IsMatch(telefon, @"^\+?[0-9() -]+$") || Regex.Matches(telefon, "[0-9]").Count < 7)
                throw new InvalidOperationException("En az 7 rakam içeren geçerli bir telefon numarası girin.");

            int id = Id(secim);
            decimal tutar = veritabani.Kirala(id, musteri, telefon, dtpBaslangic.Value, TamSayi(nudGunSayisi, "Gün sayısı"));
            txtMusteri.Clear();
            txtTelefon.Clear();
            nudGunSayisi.Value = 1;
            dtpBaslangic.Value = DateTime.Today;
            KayitSonrasi(id, $"#{id} · Kiralama kaydedildi · {Para(tutar)}");
            lblToplamUcret.Text = Para(tutar);
            MessageBox.Show(this, $"Kiralama kaydedildi. Toplam ücret {Para(tutar)}.", "Kiralama tamamlandı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TeslimAl()
        {
            var secim = gecmisSecimi ?? Secim;
            if (secim == null) throw new InvalidOperationException("Teslim almak için kiradaki bir araç seçin.");
            string durum = (string)secim[gecmisSecimi == null ? "Durum" : "TeslimDurumu"];
            if (durum != "Kirada") throw new InvalidOperationException("Seçilen kayıt aktif bir kiralamaya ait değil.");
            int id = Id(secim);
            if (MessageBox.Show(this, $"#{id} numaralı aracın teslimini onaylıyor musunuz?", "Teslim al",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            veritabani.TeslimAl(id);
            KayitSonrasi(id, $"#{id} · Teslim alındı · Araç müsait");
        }

        private void Sil()
        {
            var secim = Secim;
            if (secim == null) throw new InvalidOperationException("Silmek için bir araç seçin.");
            int id = Id(secim);
            if (MessageBox.Show(this, $"#{id} · {secim["Marka"]} {secim["Model"]} kaydı silinsin mi?",
                    "Aracı sil", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            veritabani.AracSil(id);
            KayitSonrasi(null, $"#{id} · Araç kaydı silindi");
        }

        private void KayitSonrasi(int? id, string mesaj)
        {
            try
            {
                ListeleriYenile(id);
                Bildir(mesaj);
            }
            catch (SqlException)
            {
                Bildir(mesaj + " · Listeler yenilenemedi");
                Uyar("İşlem veritabanına kaydedildi. Güncel kayıtları görmek için Yenile düğmesini kullanın.");
            }
        }

        private void SecilenAracBilgileriniGetir()
        {
            var secim = Secim;
            lblToplamUcret.Text = "— TL";
            btnKirala.Enabled = gecmisSecimi == null;
            btnHesapla.Enabled = gecmisSecimi == null;
            if (gecmisSecimi != null)
            {
                lblSecilen.Text = $"#{Id(gecmisSecimi)} · {gecmisSecimi["Arac"]}";
                lblAracDetay.Text = $"Geçmiş seçimi · {gecmisSecimi["TeslimDurumu"]}";
                return;
            }
            lblSecilen.Text = secim == null ? "Araç seçilmedi" : $"#{Id(secim)} · {OtomobileDonustur(secim).AracBilgiGetir()}";
            lblAracDetay.Text = secim == null ? "Kiralama için filodan bir araç seçin."
                : $"{secim["Durum"]} · {Para((decimal)secim["GunlukUcret"])} / gün";
        }

        private void Guvenli(Action islem)
        {
            if (!hazir)
            {
                Uyar("SQL Server bağlantısı hazır değil. Araç filosundaki Yenile düğmesini kullanın.");
                return;
            }
            try { islem(); }
            catch (Exception hata) when (hata is SqlException || hata is InvalidOperationException || hata is ConfigurationErrorsException)
            {
                HataGoster(hata);
            }
        }

        private void HataGoster(Exception hata)
        {
            string mesaj = hata is SqlException sql
                ? $"SQL Server işlemi tamamlanamadı (kod {sql.Number}). SQL Server örneğini, App.config bağlantı ayarını ve erişim izinlerini kontrol edin."
                : hata.Message;
            Bildir(mesaj);
            Uyar(mesaj);
        }

        private void Bildir(string mesaj) => lblDurum.Text = mesaj;
        private void Uyar(string mesaj) => MessageBox.Show(this, mesaj, "Rota", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private static int Id(DataRowView kayit) => (int)kayit["AracId"];
        private static string Para(decimal deger) => deger.ToString("N2", Tr) + " TL";

        private static string Zorunlu(TextBox kutu, string etiket)
        {
            string deger = kutu.Text.Trim();
            if (deger.Length > 0) return deger;
            kutu.Focus();
            throw new InvalidOperationException($"{etiket} alanını doldurun.");
        }

        private static int TamSayi(NumericUpDown kutu, string etiket)
        {
            if (int.TryParse(kutu.Text, out int deger) && deger >= kutu.Minimum && deger <= kutu.Maximum) return deger;
            kutu.Focus();
            throw new InvalidOperationException($"{etiket} {kutu.Minimum:0} ile {kutu.Maximum:0} arasında bir tam sayı olmalıdır.");
        }

        private static Otomobil OtomobileDonustur(DataRowView kayit) => new Otomobil(
            (string)kayit["Marka"], (string)kayit["Model"], (string)kayit["Renk"], (int)kayit["UretimYili"],
            (decimal)kayit["GunlukUcret"], (int)kayit["KapiSayisi"], (string)kayit["YakitTuru"], (string)kayit["VitesTuru"]);
    }
}