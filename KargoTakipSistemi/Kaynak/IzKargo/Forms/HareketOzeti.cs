using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using IzKargo.Models;

namespace IzKargo.Forms
{
    // Seçilen kaydın değerlerini tek satırda yan yana tutar.
    internal sealed class HareketOzeti : CizimAlani
    {
        private (string Ad, string Deger)[] alanlar = Array.Empty<(string, string)>();

        public HareketOzeti()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Beyaz;
        }

        public void Goster(params (string Ad, string Deger)[] veri)
        {
            alanlar = veri;
            AccessibleName = string.Join(", ", veri.Select(v => v.Ad + ": " + v.Deger));
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            if (alanlar.Length == 0 || en < 140) return;
            float adim = en / (alanlar.Length + .35f);
            using (var ayirac = new Pen(Tema.Cizgi))
            {
                for (int i = 0; i < alanlar.Length; i++)
                {
                    float x = i * adim;
                    if (i != 0) g.DrawLine(ayirac, x, 14, x, boy - 14);
                    float sol = x + (i == 0 ? 0 : 14);
                    float genislik = (i == alanlar.Length - 1 ? en : x + adim) - sol;
                    Cizim.Yazi(g, alanlar[i].Ad, Tema.Govde, 12, Tema.Soluk, new RectangleF(sol, boy / 2 - 23, genislik, 18));
                    Cizim.Yazi(g, alanlar[i].Deger, Tema.Dar, boy < 70 ? 19 : 22, i == 1 ? Tema.Deniz : Tema.Gece,
                        new RectangleF(sol, boy / 2 - 3, genislik, 31));
                }
            }
        }
    }

    // Grafik yalnızca seçilen şubenin veya aramadaki müşterilerin gönderilerini kullanır.
    internal sealed class RotaOzeti : CizimAlani
    {
        private (string Rota, int Adet)[] rotalar = Array.Empty<(string, int)>();
        private int toplam;

        public RotaOzeti()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding(0, 16, 0, 0);
            BackColor = Tema.Beyaz;
        }

        public void Goster(IEnumerable<Gonderi> liste)
        {
            var gruplar = liste.GroupBy(g => (Cikis: g.Cikis.SubeAdi, Varis: g.Varis.SubeAdi))
                .Select(grup => (Rota: grup.Key.Cikis + " → " + grup.Key.Varis, Adet: grup.Count()))
                .OrderByDescending(r => r.Adet).ThenBy(r => r.Rota).ToArray();
            toplam = gruplar.Sum(r => r.Adet);
            rotalar = gruplar.Take(4).ToArray();
            AccessibleName = "En sık kullanılan rotalar. " + string.Join(", ", rotalar.Select(r => r.Rota + ": " + r.Adet));
            Invalidate();
        }

        protected override void Ciz(Graphics g, float en, float boy)
        {
            if (en < 300 || boy < 72) return;
            Cizim.Ikon(g, Simge.Kurye, 18, 15, 23, Tema.Deniz);
            Cizim.Yazi(g, "En sık kullanılan rotalar", Tema.Dar, 17, Tema.Gece, new RectangleF(50, 16, en - 192, 25));
            Cizim.Yazi(g, toplam + " gönderi", Tema.Kalin, 13, Tema.Petrol, new RectangleF(en - 148, 17, 128, 22), StringAlignment.Far);
            if (toplam == 0)
            {
                Cizim.Yazi(g, "Gönderi kaydı yok.", Tema.Govde, 14, Tema.Soluk, new RectangleF(20, 58, en - 40, 24));
                return;
            }
            int adet = Math.Min(rotalar.Length, Math.Max(1, (int)((boy - 54) / 27)));
            float aralik = Math.Min(44, (boy - 54) / adet);
            float baslangic = Math.Min(265, en * .42f), uzunluk = en - baslangic - 108;
            for (int i = 0; i < adet; i++)
            {
                var r = rotalar[i];
                float y = 48 + (i + .5f) * aralik;
                Cizim.Yazi(g, r.Rota, Tema.Kalin, 14, Tema.Murekkep, new RectangleF(20, y - 10, baslangic - 32, 22));
                Cizim.Kutu(g, new RectangleF(baslangic, y - 4, uzunluk, 8), 4, Tema.Kagit);
                float pay = Math.Max(2, uzunluk * r.Adet / rotalar[0].Adet);
                Cizim.Kutu(g, new RectangleF(baslangic, y - 4, pay, 8), Math.Min(4, pay / 2), r.Adet == rotalar[0].Adet ? Tema.Turuncu : Tema.Deniz);
                Cizim.Yazi(g, r.Adet + " adet", Tema.Kalin, 13, Tema.Petrol, new RectangleF(en - 103, y - 10, 83, 22), StringAlignment.Far);
            }
        }
    }
}
