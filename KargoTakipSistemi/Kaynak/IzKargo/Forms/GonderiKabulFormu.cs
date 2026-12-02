using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    [System.ComponentModel.DesignerCategory("Code")]
    public sealed class GonderiKabulFormu : TemelForm
    {
        private readonly ComboBox gonderici = Liste(), alici = Liste(), cikis = Liste(), varis = Liste(), tur = Liste();
        private readonly NumericUpDown agirlik = Sayi(3), en = Sayi(2), boy = Sayi(2), yukseklik = Sayi(2);
        private readonly TextBox adres = new TextBox { Multiline = true, MaxLength = 250, Dock = DockStyle.Fill };
        private readonly Label sinir = Yazi("Sınırları görmek için tür seçin.");
        private readonly Label ucret = new Label { AutoSize = true, Anchor = AnchorStyles.Left };
        private readonly Font buyuk = new Font("Segoe UI Semibold", 15f), kucuk = new Font("Segoe UI", 10f);

        public GonderiKabulFormu() : base("Gönderi kabulü", 580, 584, true)
        {
            tur.Items.AddRange(Gonderi.Turler);
            var olculer = Serit(en, Yazi("×"), boy, Yazi("×"), yukseklik);
            olculer.Margin = new Padding(3, 4, 3, 0);

            var sayfa = Sayfa(150, 42, 42, 42, 42, 42, 42, 42, 28, 76, 58, 0);
            Alan(sayfa, 0, "Gönderici", gonderici);
            Alan(sayfa, 1, "Alıcı", alici);
            Alan(sayfa, 2, "Çıkış şubesi", cikis);
            Alan(sayfa, 3, "Varış şubesi", varis);
            Alan(sayfa, 4, "Tür", tur);
            Alan(sayfa, 5, "Ağırlık (kg)", agirlik);
            Alan(sayfa, 6, "En × boy × yük. (cm)", olculer);
            Alan(sayfa, 7, "", sinir);
            Alan(sayfa, 8, "Teslim adresi", adres);
            Alan(sayfa, 9, "Ücret", ucret);
            var kabul = Dugme("Gönderiyi kabul et", 160, (s, e) => Kaydet(), true);
            var vazgec = Dugme("Vazgeç", 90, (s, e) => DialogResult = DialogResult.Cancel);
            var alt = Serit(kabul, Dugme("Yeni müşteri", 120, (s, e) => YeniMusteri()), vazgec);
            alt.Margin = new Padding(0, 8, 0, 0);
            TamSatir(sayfa, 10, alt);
            CancelButton = vazgec;

            alici.SelectedIndexChanged += (s, e) => adres.Text = (alici.SelectedItem as Musteri)?.Adres ?? "";
            foreach (var kutu in new[] { gonderici, alici, cikis, varis, tur })
                kutu.SelectedIndexChanged += (s, e) => Onizle();
            foreach (var kutu in new[] { agirlik, en, boy, yukseklik })
                kutu.ValueChanged += (s, e) => Onizle();
            adres.TextChanged += (s, e) => Onizle();

            Load += async (s, e) =>
            {
                await Yukle(ucret, () => (VeriTabani.MusterileriGetir(), VeriTabani.SubeleriGetir()), veri =>
                {
                    MusterileriDoldur(veri.Item1, 0, 0);
                    cikis.Items.AddRange(veri.Item2.ToArray());
                    varis.Items.AddRange(veri.Item2.ToArray());
                    Onizle();
                });
            };
            ResumeLayout(true);
        }

        private static NumericUpDown Sayi(int kesir) => new NumericUpDown
        {
            DecimalPlaces = kesir, Maximum = 1000, Width = 95, Anchor = AnchorStyles.Left, Margin = new Padding(3, 3, 6, 3)
        };

        private void MusterileriDoldur(List<Musteri> musteriler, int gondericiId, int aliciId)
        {
            gonderici.Items.Clear();
            alici.Items.Clear();
            foreach (var m in musteriler)
            {
                int sira = gonderici.Items.Add(m);
                alici.Items.Add(m);
                if (m.Id == gondericiId) gonderici.SelectedIndex = sira;
                if (m.Id == aliciId) alici.SelectedIndex = sira;
            }
        }

        // Yeni müşteri boş olan kutuya yerleşir. Önceki seçimler ve elle yazılan adres korunur.
        private void YeniMusteri()
        {
            using (var form = new MusteriFormu())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                int g = (gonderici.SelectedItem as Musteri)?.Id ?? 0;
                int a = (alici.SelectedItem as Musteri)?.Id ?? 0;
                string yazilan = adres.Text;
                bool aliciYeni = g != 0 && a == 0;
                if (g == 0) g = form.Musteri.Id;
                else if (aliciYeni) a = form.Musteri.Id;
                if (Dene(() => MusterileriDoldur(VeriTabani.MusterileriGetir(), g, a)) && !aliciYeni) adres.Text = yazilan;
            }
        }

        private Gonderi Olustur() => Gonderi.Olustur(tur.Text, gonderici.SelectedItem as Musteri,
            alici.SelectedItem as Musteri, cikis.SelectedItem as Sube, varis.SelectedItem as Sube,
            agirlik.Value, adres.Text, en.Value, boy.Value, yukseklik.Value);

        // Bilgiler geçerliyse ücreti, değilse eksik olan ilk bilgiyi gösterir.
        private void Onizle()
        {
            sinir.Text = tur.Text == Zarf.Ad ? Zarf.Sinirlar : tur.Text == Paket.Ad ? Paket.Sinirlar
                : tur.Text == Koli.Ad ? Koli.Sinirlar : "Sınırları görmek için tür seçin.";
            try
            {
                var g = Olustur();
                ucret.Font = buyuk;
                ucret.ForeColor = Tema.Deniz;
                ucret.Text = g.UcretHesapla().ToString("N2") + " TL"
                    + (g is Koli koli ? "  (" + koli.Desi.ToString("0.###") + " desi)" : "");
            }
            catch (ArgumentException eksik)
            {
                ucret.Font = kucuk;
                ucret.ForeColor = Tema.Soluk;
                ucret.Text = eksik.Message;
            }
        }

        private void Kaydet()
        {
            Gonderi g = null;
            if (!Dene(() =>
            {
                g = Olustur();
                VeriTabani.GonderiKabulEt(g);
            })) return;
            MessageBox.Show(this, "Takip numarası: " + g.TakipNo + "\nÜcret: " + g.UcretHesapla().ToString("N2") + " TL",
                "Gönderi kabul edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                buyuk.Dispose();
                kucuk.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
