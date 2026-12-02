using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IzKargo.Forms
{
    // Müşteri ve şube listelerinin ortak ekranı: arama, ekleme, düzenleme ve silme
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class TanimFormu<T> : TemelForm where T : class
    {
        private readonly Func<List<T>> getir;
        private readonly Func<T, Form> kayitFormu;
        private readonly Action<T> sil;
        private readonly DataGridView tablo = Tablo();
        private readonly TextBox txtArama = new TextBox { Width = 200, Margin = new Padding(0, 6, 0, 0) };
        private readonly Label bilgi = Yazi("");
        private List<T> kayitlar = new List<T>();

        // sutunlar: özellik adı, başlık, genişlik oranı
        public TanimFormu(string baslik, Func<List<T>> getir, Func<T, Form> kayitFormu, Action<T> sil,
            params (string Alan, string Baslik, int Oran)[] sutunlar) : base(baslik, 1060, 720, false)
        {
            this.getir = getir;
            this.kayitFormu = kayitFormu;
            this.sil = sil;
            foreach (var s in sutunlar) Sutun(tablo, s.Alan, s.Baslik, s.Oran);

            var sayfa = Sayfa(100, 48, 50, 0);
            TamSatir(sayfa, 0, Baslik(baslik, bilgi));
            TamSatir(sayfa, 1, Serit(
                Dugme("Ekle", 80, (s, e) => Duzenle(null), true),
                Dugme("Düzenle", 90, (s, e) => { if (Secili != null) Duzenle(Secili); }),
                Dugme("Sil", 70, (s, e) => Sil()),
                Yazi("   Ara"), txtArama));
            TamSatir(sayfa, 2, tablo);

            txtArama.TextChanged += (s, e) => Filtrele();
            tablo.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Duzenle(Secili); };
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        private T Secili => tablo.CurrentRow?.DataBoundItem as T;

        public override Task Yenile() => Yukle(bilgi, getir, liste =>
        {
            kayitlar = liste;
            Filtrele();
        });

        private void Filtrele()
        {
            var karsilastirma = CultureInfo.CurrentCulture.CompareInfo;
            int satir = tablo.CurrentRow?.Index ?? 0;
            var bulunan = kayitlar.Where(k =>
                karsilastirma.IndexOf(k.ToString(), txtArama.Text.Trim(), CompareOptions.IgnoreCase) >= 0).ToList();
            tablo.DataSource = bulunan;
            bilgi.Text = bulunan.Count == 0 ? "Kayıt bulunamadı." : bulunan.Count + " kayıt";
            if (satir > 0 && satir < bulunan.Count) tablo.CurrentCell = tablo[0, satir];
        }

        private async void Duzenle(T kayit)
        {
            using (var form = kayitFormu(kayit))
                if (form.ShowDialog(TopLevelControl) == DialogResult.OK) await Yenile();
        }

        private async void Sil()
        {
            var kayit = Secili;
            if (kayit == null) return;
            if (MessageBox.Show(TopLevelControl, kayit + "\n\nBu kayıt silinsin mi?", "Kaydı sil", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            if (Dene(() => sil(kayit))) await Yenile();
        }
    }
}
