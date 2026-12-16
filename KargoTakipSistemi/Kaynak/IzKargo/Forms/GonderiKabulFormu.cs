using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Solda bilgiler, sağda canlı irsaliye önizlemesi
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class GonderiKabulFormu : TemelForm
    {
        private readonly ComboBox gonderici = Liste(), alici = Liste(), cikis = Liste(), varis = Liste();
        private readonly TurKutusu[] turler =
        {
            new TurKutusu(Zarf.Ad, "Sabit ücret"), new TurKutusu(Paket.Ad, "Ağırlığa göre"), new TurKutusu(Koli.Ad, "Desiye göre")
        };
        private readonly NumericUpDown agirlik = Sayi(3), en = Sayi(2), boy = Sayi(2), yukseklik = Sayi(2);
        private readonly TextBox adres = new TextBox
        {
            Multiline = true, MaxLength = 250, Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle,
            Font = Tema.Yazi(Tema.Govde, 10.5f), BackColor = Tema.Beyaz
        };
        private readonly Label sinir = Yazi("", 9.5f);
        private readonly Irsaliye irsaliye = new Irsaliye();

        public GonderiKabulFormu() : base("Yeni gönderi", 1000, 664)
        {
            var yeni = new Dugme("Yeni müşteri", 130, Stil.Cizgi, YeniMusteri, Simge.Arti) { Anchor = AnchorStyles.Right, Margin = Padding.Empty };
            var turSatiri = Izgara(new[] { 0, 0, 0 }, new[] { 0 }, turler.Select((t, i) => ((Control)t, i, 0)).ToArray());
            var olculer = Serit(en, Carpi(), boy, Carpi(), yukseklik);

            var form = Izgara(new[] { 0, 0 }, new[] { 34, 20, 34, 12, 20, 34, 34, 62, 26, 20, 34, 24, 20, 96, 0 },
                (Izgara(new[] { 0, 130 }, new[] { 0 }, (Yazi("Yeni gönderi", 19, Tema.Dar, Tema.Gece), 0, 0), (yeni, 1, 0)), 0, 0),
                (Yazi("Gönderici"), 0, 1), (Yazi("Alıcı"), 1, 1), (gonderici, 0, 2), (alici, 1, 2),
                (Yazi("Çıkış şubesi"), 0, 4), (Yazi("Varış şubesi"), 1, 4), (cikis, 0, 5), (varis, 1, 5),
                (Yazi("Gönderi türü"), 0, 6), (turSatiri, 0, 7), (sinir, 0, 8),
                (Yazi("Ağırlık (kg)"), 0, 9), (Yazi("En × boy × yükseklik (cm)"), 1, 9), (agirlik, 0, 10), (olculer, 1, 10),
                (Yazi("Teslim adresi"), 0, 12), (adres, 0, 13));
            foreach (var tam in new[] { form.GetControlFromPosition(0, 0), turSatiri, sinir, adres, form.GetControlFromPosition(0, 12) })
                form.SetColumnSpan(tam, 2);
            foreach (Control kutu in new Control[] { gonderici, alici, cikis, varis }) kutu.Margin = new Padding(0, 3, 12, 0);

            var kabul = new Dugme("Gönderiyi kabul et", 196, Stil.Ana, Kaydet, Simge.Onay);
            var vazgec = new Dugme("Vazgeç", 128, Stil.Cizgi, () => DialogResult = DialogResult.Cancel) { Margin = Padding.Empty };
            var yan = Izgara(new[] { 0 }, new[] { 0, 46 }, (irsaliye, 0, 0), (Serit(kabul, vazgec), 0, 1));
            yan.Margin = new Padding(24, 0, 0, 0);

            var sayfa = Izgara(new[] { 0, 340 }, new[] { 0 }, (form, 0, 0), (yan, 1, 0));
            sayfa.Padding = new Padding(24, 18, 24, 18);
            Controls.Add(sayfa);
            CancelButton = vazgec;

            alici.SelectedIndexChanged += (s, e) => adres.Text = (alici.SelectedItem as Musteri)?.Adres ?? "";
            foreach (var kutu in new[] { gonderici, alici, cikis, varis }) kutu.SelectedIndexChanged += (s, e) => Onizle();
            foreach (var tur in turler) tur.CheckedChanged += (s, e) => Onizle();
            foreach (var kutu in new[] { agirlik, en, boy, yukseklik }) kutu.ValueChanged += (s, e) => Onizle();
            adres.TextChanged += (s, e) => Onizle();

            Load += async (s, e) =>
            {
                await Yukle(sinir, () => (VeriTabani.MusterileriGetir(), VeriTabani.SubeleriGetir()), veri =>
                {
                    MusterileriDoldur(veri.Item1, 0, 0);
                    cikis.Items.AddRange(veri.Item2.ToArray());
                    varis.Items.AddRange(veri.Item2.ToArray());
                    Onizle();
                });
            };
            ResumeLayout(true);
        }

        private string SecilenTur => turler.FirstOrDefault(t => t.Checked)?.Text ?? "";

        private static Label Carpi() => new Label { Text = "×", AutoSize = true, ForeColor = Tema.Soluk, Margin = new Padding(0, 6, 4, 0) };

        private static NumericUpDown Sayi(int kesir) => new NumericUpDown
        {
            DecimalPlaces = kesir, Maximum = 1000, Width = 84, Anchor = AnchorStyles.Left, Margin = new Padding(0, 3, 4, 0),
            Font = Tema.Yazi(Tema.Govde, 11), BorderStyle = BorderStyle.FixedSingle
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

        private Gonderi Olustur() => Gonderi.Olustur(SecilenTur, gonderici.SelectedItem as Musteri,
            alici.SelectedItem as Musteri, cikis.SelectedItem as Sube, varis.SelectedItem as Sube,
            agirlik.Value, adres.Text, en.Value, boy.Value, yukseklik.Value);

        // Bilgiler geçerliyse ücreti, değilse eksik olan ilk bilgiyi irsaliyede gösterir.
        private void Onizle()
        {
            string tur = SecilenTur;
            // Ağırlık sınırı, diğer alanlar boşken de hemen uyarılır.
            string asim = agirlik.Value > 0 ? Gonderi.AgirlikHatasi(tur, agirlik.Value) : null;
            sinir.Text = asim != null ? "Ağırlık sınırı aşıldı. " + asim
                : tur == Zarf.Ad ? Zarf.Sinirlar : tur == Paket.Ad ? Paket.Sinirlar
                : tur == Koli.Ad ? Koli.Sinirlar : "Sınırları görmek için tür seçin.";
            sinir.ForeColor = asim != null ? Tema.Uyari : Tema.Soluk;
            agirlik.BackColor = asim != null ? Color.FromArgb(252, 224, 216) : SystemColors.Window;

            var cikisSubesi = cikis.SelectedItem as Sube;
            var varisSubesi = varis.SelectedItem as Sube;
            var bilgi = new IrsaliyeBilgisi
            {
                Tur = tur == "" ? null : tur,
                CikisKodu = cikisSubesi?.Kod, CikisAdi = cikisSubesi?.SubeAdi,
                VarisKodu = varisSubesi?.Kod, VarisAdi = varisSubesi?.SubeAdi,
                Gonderici = (gonderici.SelectedItem as Musteri)?.Ad, Alici = (alici.SelectedItem as Musteri)?.Ad,
                Adres = adres.Text.Trim() == "" ? null : adres.Text.Trim(),
                Olcu = agirlik.Value > 0 ? new Agirlik(agirlik.Value).ToString() : null
            };
            try
            {
                var g = Olustur();
                bilgi.Ucret = g.UcretHesapla().ToString();
                bilgi.Desi = (g as Koli)?.Desi.ToString("0.###");
            }
            catch (ArgumentException eksik)
            {
                bilgi.Not = eksik.Message;
            }
            irsaliye.Goster(bilgi);
        }

        private void Kaydet()
        {
            Gonderi g = null;
            if (!Dene(() =>
            {
                g = Olustur();
                VeriTabani.GonderiKabulEt(g);
            })) return;
            MessageBox.Show(this, "Takip numarası: " + g.TakipNo + "\nÜcret: " + g.Ucret,
                "Gönderi kabul edildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
        }
    }
}
