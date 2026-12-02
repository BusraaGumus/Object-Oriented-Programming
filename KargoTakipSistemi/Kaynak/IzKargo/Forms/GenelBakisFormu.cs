using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using IzKargo.Data;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Açılış sayfası: durum özeti ve son gönderiler
    [System.ComponentModel.DesignerCategory("Code")]
    internal sealed class GenelBakisFormu : TemelForm
    {
        private readonly Label bilgi = Yazi("");
        private readonly RotaGorseli gorsel = new RotaGorseli { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 14) };
        private readonly Kart toplam = new Kart("Toplam ücret", Tema.Petrol);
        private readonly Kart hazir = new Kart(Gonderi.Hazirlaniyor, Tema.Turuncu);
        private readonly Kart yolda = new Kart(Gonderi.Yolda, Tema.Deniz);
        private readonly Kart teslim = new Kart(Gonderi.TeslimEdildi, Tema.Murekkep);
        private readonly DataGridView tablo = Tablo();

        public GenelBakisFormu() : base("Genel bakış", 1060, 720, false)
        {
            GonderiSatiri.SutunlariKur((alan, baslik, oran, bicim) => Sutun(tablo, alan, baslik, oran, bicim),
                "TakipNo", "Rota", "Tur", "Ucret", "Durum", "Kabul");
            teslim.Margin = Padding.Empty;

            var sayfa = Sayfa(100, 48, 184, 96, 48, 0);
            TamSatir(sayfa, 0, Baslik("Genel bakış", bilgi));
            TamSatir(sayfa, 1, gorsel);
            TamSatir(sayfa, 2, Kartlar(toplam, hazir, yolda, teslim));
            TamSatir(sayfa, 3, new Label { Text = "Son gönderiler", AutoSize = true, Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                Margin = new Padding(0, 0, 0, 8), Font = new System.Drawing.Font("Segoe UI Semibold", 12f) });
            TamSatir(sayfa, 4, tablo);
            Load += async (s, e) => await Yenile();
            ResumeLayout(true);
        }

        public override Task Yenile()
        {
            var okunamayan = new List<string>();
            return Yukle(bilgi, () => VeriTabani.GonderileriGetir(okunamayan), gonderiler =>
            {
                bilgi.Text = okunamayan.Count == 0 ? "" : okunamayan.Count + " kayıt sınırlara uymadığı için özete katılmadı.";
                toplam.Goster(gonderiler.Sum(g => g.UcretHesapla()).ToString("N2") + " TL", gonderiler.Count + " gönderi");
                DurumGoster(hazir, gonderiler, "Şubede bekliyor");
                DurumGoster(yolda, gonderiler, "Varış şubesine gidiyor");
                DurumGoster(teslim, gonderiler, "Alıcısına ulaştı");
                tablo.DataSource = gonderiler.Take(10).Select(g => new GonderiSatiri(g)).ToList();
                tablo.ClearSelection();

                var son = gonderiler.FirstOrDefault();
                if (son == null) gorsel.Goster("HENÜZ GÖNDERİ YOK", "Kargo Takip Sistemi", "Yeni gönderi ile başlayın.");
                else gorsel.Goster("SON GÖNDERİ   " + son.TakipNo, son.Cikis.SubeAdi + " → " + son.Varis.SubeAdi,
                    son.Tur + "   " + son.UcretHesapla().ToString("N2") + " TL   " + son.Durum);
            }, false);
        }

        private static void DurumGoster(Kart kart, List<Gonderi> gonderiler, string aciklama) =>
            kart.Goster(gonderiler.Count(g => g.Durum == kart.Text).ToString(), aciklama);
    }
}
