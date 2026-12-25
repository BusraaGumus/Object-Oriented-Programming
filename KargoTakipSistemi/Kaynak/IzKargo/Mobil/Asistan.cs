using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IzKargo.Models;

namespace IzKargo.Mobil
{
    // Kural tabanlı kargo asistanı: soruyu anahtar sözcüklerden tanır, yanıtı gönderinin kayıtlarından kurar.
    // Teslim süresi tahmini geçmiş teslimatların ortanca süresidir. İnternet ya da dış servis kullanmaz.
    internal static class Asistan
    {
        public static readonly string[] HazirSorular =
            { "Kargom nerede?", "Ne zaman gelir?", "Ücreti ne kadar?", "Teslim adresi neresi?" };

        private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

        // Aynı rotada en az üç teslimat varsa onlardan, yoksa tüm teslimatlardan hesaplanır.
        public static DateTime? TahminiTeslim(Gonderi g, IEnumerable<Gonderi> gecmisGonderiler)
        {
            var teslim = gecmisGonderiler.Where(x => x.TeslimEdildiMi && x.Id != g.Id && x.SonHareket > x.KabulZamani).ToList();
            var rota = teslim.Where(x => x.Cikis.Id == g.Cikis.Id && x.Varis.Id == g.Varis.Id).ToList();
            var sureler = (rota.Count >= 3 ? rota : teslim).Select(x => (x.SonHareket - x.KabulZamani).Ticks).OrderBy(t => t).ToList();
            return sureler.Count == 0 ? (DateTime?)null : g.KabulZamani.AddTicks(sureler[sureler.Count / 2]);
        }

        public static string Cevapla(string soru, Gonderi g, IList<TakipKaydi> gecmis, DateTime? tahmin, DateTime simdi)
        {
            string s = Sadelestir(soru);
            bool Var(params string[] sozcukler) => sozcukler.Any(s.Contains);

            if (Var("iptal", "degis", "sikayet", "hasar", "kayip"))
                return "Bu işlemi buradan yapamıyorum. " + g.Varis.SubeAdi + " şubesine başvurun: " + g.Varis.Adres
                    + ", " + g.Varis.Ilce + " / " + g.Varis.Il + ".";
            if (Var("ne zaman", "gelir", "gelecek", "ulas", "tahmin", "gecik", "kac gun", "teslim edil"))
                return TeslimYaniti(g, tahmin, simdi);
            if (Var("ucret", "fiyat", "para", "tutar", "kac tl", "odeme"))
                return "Gönderi ücreti " + g.Ucret + ". Tür: " + g.Tur + ", ağırlık: " + g.AgirlikKg.ToString("0.###", Tr) + " kg.";
            if (Var("adres"))
                return "Teslim adresi: " + g.TeslimAdresi;
            if (Var("sube"))
                return "Çıkış şubesi " + g.Cikis.SubeAdi + " (" + g.Cikis.Il + "), varış şubesi " + g.Varis.SubeAdi + " (" + g.Varis.Il + ").";
            if (Var("nerede", "durum", "nerde", "son hareket", "kargom", "yolda"))
            {
                var son = gecmis.LastOrDefault();
                return son == null ? "Henüz bir hareket kaydı yok."
                    : "Kargonuzun durumu: " + g.Durum + ". Son hareket " + Zaman(son.OlayZamani) + ", " + son.Sube.SubeAdi + " şubesi.";
            }
            if (Var("merhaba", "selam", "gunaydin", "iyi gunler"))
                return "Merhaba! " + g.TakipNo + " numaralı kargonuzla ilgili ne öğrenmek istersiniz?";
            if (Var("tesekkur", "sagol", "sag ol"))
                return "Rica ederim, iyi günler.";
            return "Bunu anlayamadım. Kargonun nerede olduğunu, ne zaman geleceğini, ücretini, adresini ve şubelerini sorabilirsiniz.";
        }

        public static string TeslimYaniti(Gonderi g, DateTime? tahmin, DateTime simdi)
        {
            if (g.TeslimEdildiMi) return "Kargonuz " + Zaman(g.SonHareket) + " tarihinde teslim edildi.";
            if (tahmin == null) return "Tahmin için henüz yeterli teslimat kaydı yok.";
            if (tahmin.Value < simdi)
                return "Benzer gönderilere göre beklenen süre aşıldı. Ayrıntı için " + g.Varis.SubeAdi + " şubesine başvurabilirsiniz.";
            return "Benzer gönderilere göre tahmini teslim: " + tahmin.Value.ToString("d MMMM dddd", Tr) + ". Bu bir tahmindir, kesin tarih değildir.";
        }

        private static string Zaman(DateTime t) => t.ToString("d MMMM HH:mm", Tr);

        // Büyük/küçük harf ve Türkçe karakter farkını ortadan kaldırır.
        private static string Sadelestir(string metin) => (metin ?? "").ToLower(Tr)
            .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i').Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');
    }
}
