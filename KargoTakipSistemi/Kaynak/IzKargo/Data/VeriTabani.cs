using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using IzKargo.Models;

namespace IzKargo.Data
{
    // Bütün SQL işlemleri burada toplanır. Kullanıcıdan gelen değerler her zaman parametreyle gönderilir.
    public static class VeriTabani
    {
        // ---- Ortak yardımcılar ----

        private static SqlConnection BaglantiAc()
        {
            var ayar = ConfigurationManager.ConnectionStrings["IzKargo"];
            if (ayar == null)
                throw new InvalidOperationException("App.config içinde IzKargo bağlantısı bulunamadı.");
            var baglanti = new SqlConnection(ayar.ConnectionString);
            try
            {
                baglanti.Open();
                return baglanti;
            }
            catch
            {
                baglanti.Dispose();
                throw;
            }
        }

        private static SqlParameter P(string ad, SqlDbType tur, object deger, int boyut = 0)
        {
            var p = new SqlParameter(ad, tur) { Value = deger ?? DBNull.Value };
            if (boyut > 0) p.Size = boyut;
            return p;
        }

        private static List<T> Oku<T>(string sql, Func<SqlDataReader, T> cevir, params SqlParameter[] parametreler)
        {
            var liste = new List<T>();
            using (var baglanti = BaglantiAc())
            using (var komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                using (var okuyucu = komut.ExecuteReader())
                    while (okuyucu.Read())
                        liste.Add(cevir(okuyucu));
            }
            return liste;
        }

        private static object Calistir(SqlConnection baglanti, string sql, params SqlParameter[] parametreler)
        {
            using (var komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                return komut.ExecuteScalar();
            }
        }

        private static void Yaz(string sql, params SqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAc())
                Calistir(baglanti, sql, parametreler);
        }

        private static DateTime Simdi()
        {
            DateTime t = DateTime.Now;
            return new DateTime(t.Year, t.Month, t.Day, t.Hour, t.Minute, t.Second);
        }

        // ---- Müşteriler ----

        public static List<Musteri> MusterileriGetir() => Oku(
            "SELECT MusteriId, AdSoyad, Telefon, Adres, Eposta FROM dbo.Musteriler ORDER BY AdSoyad",
            o => new Musteri((string)o["AdSoyad"], (string)o["Telefon"], o["Adres"] as string, o["Eposta"] as string)
                { Id = (int)o["MusteriId"] });

        // Id sıfırsa yeni kayıt ekler, değilse var olanı günceller. Şubede de aynıdır.
        public static void MusteriKaydet(Musteri m)
        {
            var degerler = new List<SqlParameter>
            {
                P("@ad", SqlDbType.NVarChar, m.Ad, 100), P("@telefon", SqlDbType.VarChar, m.Telefon, 11),
                P("@adres", SqlDbType.NVarChar, m.Adres, 250), P("@eposta", SqlDbType.NVarChar, m.Eposta, 150)
            };
            if (m.Id != 0)
            {
                degerler.Add(P("@id", SqlDbType.Int, m.Id));
                Yaz(@"UPDATE dbo.Musteriler
SET AdSoyad=@ad, Telefon=@telefon, Adres=@adres, Eposta=@eposta WHERE MusteriId=@id", degerler.ToArray());
                return;
            }
            using (var baglanti = BaglantiAc())
                m.Id = (int)Calistir(baglanti, @"INSERT dbo.Musteriler (AdSoyad, Telefon, Adres, Eposta)
VALUES (@ad, @telefon, @adres, @eposta); SELECT CAST(SCOPE_IDENTITY() AS int);", degerler.ToArray());
        }

        public static void MusteriSil(Musteri m) =>
            Yaz("DELETE dbo.Musteriler WHERE MusteriId=@id", P("@id", SqlDbType.Int, m.Id));

        // ---- Şubeler ----

        public static List<Sube> SubeleriGetir() => Oku(
            "SELECT SubeId, Kod, SubeAdi, Il, Ilce, Adres FROM dbo.Subeler ORDER BY SubeAdi",
            o => new Sube((string)o["Kod"], (string)o["SubeAdi"], (string)o["Il"], (string)o["Ilce"], (string)o["Adres"])
                { Id = (int)o["SubeId"] });

        public static void SubeKaydet(Sube s)
        {
            Yaz(s.Id == 0
                ? "INSERT dbo.Subeler (Kod, SubeAdi, Il, Ilce, Adres) VALUES (@kod, @ad, @il, @ilce, @adres)"
                : "UPDATE dbo.Subeler SET Kod=@kod, SubeAdi=@ad, Il=@il, Ilce=@ilce, Adres=@adres WHERE SubeId=@id",
                P("@id", SqlDbType.Int, s.Id), P("@kod", SqlDbType.VarChar, s.Kod, 6),
                P("@ad", SqlDbType.NVarChar, s.SubeAdi, 70), P("@il", SqlDbType.NVarChar, s.Il, 40),
                P("@ilce", SqlDbType.NVarChar, s.Ilce, 50), P("@adres", SqlDbType.NVarChar, s.Adres, 200));
        }

        public static void SubeSil(Sube s) =>
            Yaz("DELETE dbo.Subeler WHERE SubeId=@id", P("@id", SqlDbType.Int, s.Id));

        // ---- Gönderiler ----

        // Sınırlar konmadan önce kaydedilmiş uygunsuz bir gönderi listeyi durdurmaz, numarası okunamayan'a yazılır.
        public static List<Gonderi> GonderileriGetir(List<string> okunamayan) =>
            GonderiOku("ORDER BY KabulZamani DESC, GonderiId DESC", okunamayan);

        // Takip numarasıyla tek gönderi. Yoksa null döner.
        public static Gonderi GonderiBul(string takipNo, List<string> okunamayan) =>
            GonderiOku("WHERE TakipNo=@no", okunamayan, P("@no", SqlDbType.VarChar, takipNo, 20)).FirstOrDefault();

        private static List<Gonderi> GonderiOku(string kosul, List<string> okunamayan, params SqlParameter[] parametreler)
        {
            var musteriler = MusterileriGetir().ToDictionary(m => m.Id);
            var subeler = SubeleriGetir().ToDictionary(s => s.Id);
            var gonderiler = Oku("SELECT * FROM dbo.vw_GonderiDurumlari " + kosul, o =>
            {
                try
                {
                    var g = Gonderi.Olustur((string)o["Tur"], musteriler[(int)o["GondericiId"]],
                        musteriler[(int)o["AliciId"]], subeler[(int)o["CikisSubeId"]], subeler[(int)o["VarisSubeId"]],
                        (decimal)o["AgirlikKg"], (string)o["TeslimAdresi"], o["EnCm"] as decimal? ?? 0,
                        o["BoyCm"] as decimal? ?? 0, o["YukseklikCm"] as decimal? ?? 0);
                    g.Id = (int)o["GonderiId"];
                    g.TakipNo = (string)o["TakipNo"];
                    g.KabulZamani = (DateTime)o["KabulZamani"];
                    g.Durum = o["Durum"] as string;
                    g.KuryeId = o["KuryeId"] as int?;
                    g.SonHareket = o["SonHareket"] as DateTime? ?? g.KabulZamani;
                    g.KayitliUcret = new Ucret((decimal)o["Ucret"]);
                    return g;
                }
                catch (ArgumentException hata)
                {
                    okunamayan.Add(o["TakipNo"] + " (" + o["AgirlikKg"] + " kg) — " + hata.Message);
                    return null;
                }
            }, parametreler);
            gonderiler.RemoveAll(g => g == null);
            return gonderiler;
        }

        // Gönderi ile ilk takip kaydı aynı işlemde yazılır. Biri başarısız olursa ikisi de geri alınır.
        public static void GonderiKabulEt(Gonderi g)
        {
            using (var oturum = new KayitOturumu(BaglantiAc(), "Gönderi kabulü"))
            {
                DateTime zaman = Simdi();
                string takipNo = YeniTakipNo(oturum, zaman);
                Ucret ucret = g.UcretHesapla();
                int id = (int)oturum.Calistir(@"INSERT dbo.Gonderiler
    (TakipNo, GondericiId, AliciId, CikisSubeId, VarisSubeId, Tur, AgirlikKg, EnCm, BoyCm, YukseklikCm,
     Ucret, KabulZamani, TeslimAdresi)
VALUES (@no, @gonderici, @alici, @cikis, @varis, @tur, @agirlik, @en, @boy, @yukseklik, @ucret, @zaman, @adres);
SELECT CAST(SCOPE_IDENTITY() AS int);",
                    P("@no", SqlDbType.VarChar, takipNo, 20),
                    P("@gonderici", SqlDbType.Int, g.Gonderici.Id), P("@alici", SqlDbType.Int, g.Alici.Id),
                    P("@cikis", SqlDbType.Int, g.Cikis.Id), P("@varis", SqlDbType.Int, g.Varis.Id),
                    P("@tur", SqlDbType.NVarChar, g.Tur, 10), P("@agirlik", SqlDbType.Decimal, g.AgirlikKg),
                    P("@en", SqlDbType.Decimal, g.EnCm), P("@boy", SqlDbType.Decimal, g.BoyCm),
                    P("@yukseklik", SqlDbType.Decimal, g.YukseklikCm),
                    P("@ucret", SqlDbType.Decimal, ucret.Tutar),
                    P("@zaman", SqlDbType.DateTime2, zaman), P("@adres", SqlDbType.NVarChar, g.TeslimAdresi, 250));

                HareketEkle(oturum, id, new TakipKaydi(Gonderi.Hazirlaniyor, zaman, g.Cikis, "Şubede kabul edildi."));
                oturum.Onayla();

                g.Id = id;
                g.TakipNo = takipNo;
                g.KabulZamani = g.SonHareket = zaman;
                g.Durum = Gonderi.Hazirlaniyor;
                g.KayitliUcret = ucret;
            }
        }

        // ---- Raporlar ----

        // Seçilen günde her şubenin kabul ettiği gönderi ve geliri. Kaydı olmayan şube sıfırla görünür.
        public static List<SubeRaporu> SubeGunRaporu(DateTime gun) => Oku(@"SELECT s.SubeId, s.Kod, s.SubeAdi,
    COUNT(g.GonderiId) AS Adet, ISNULL(SUM(g.Ucret), 0) AS Gelir
FROM dbo.Subeler s
LEFT JOIN dbo.Gonderiler g ON g.CikisSubeId=s.SubeId AND g.KabulZamani>=@gun AND g.KabulZamani<@ertesi
GROUP BY s.SubeId, s.Kod, s.SubeAdi
ORDER BY Gelir DESC, s.SubeAdi",
            o => new SubeRaporu((int)o["SubeId"], (string)o["Kod"], (string)o["SubeAdi"], (int)o["Adet"], new Ucret((decimal)o["Gelir"])),
            P("@gun", SqlDbType.DateTime2, gun.Date), P("@ertesi", SqlDbType.DateTime2, gun.Date.AddDays(1)));

        public static DateTime? SonGonderiGunu() =>
            Oku("SELECT MAX(KabulZamani) FROM dbo.Gonderiler", o => o[0] as DateTime?).FirstOrDefault()?.Date;

        // ---- Takip ----

        // Gönderiyi bir sonraki duruma geçirir. Kurye yalnızca yola çıkarken gereklidir.
        public static void DurumIlerlet(Gonderi g, Kurye kurye, string aciklama)
        {
            using (var oturum = new KayitOturumu(BaglantiAc(), "Durum değişimi " + g.TakipNo))
            {
                // Ekran açıkken başka biri ilerletmiş olabilir.
                var guncel = oturum.Calistir(@"SELECT TOP (1) Durum FROM dbo.TakipKayitlari WITH (UPDLOCK, HOLDLOCK)
WHERE GonderiId=@id ORDER BY OlayZamani DESC, TakipKaydiId DESC", P("@id", SqlDbType.Int, g.Id)) as string;
                if (guncel != g.Durum)
                    throw new InvalidOperationException("Gönderinin durumu başka bir yerde değişmiş. Listeyi yenileyin.");

                TakipKaydi kayit = g.SonrakiHareket(kurye, aciklama, Simdi());
                if (kayit.Durum == Gonderi.Yolda)
                    oturum.Calistir("UPDATE dbo.Gonderiler SET KuryeId=@kurye WHERE GonderiId=@id",
                        P("@kurye", SqlDbType.Int, kurye.Id), P("@id", SqlDbType.Int, g.Id));
                HareketEkle(oturum, g.Id, kayit);
                oturum.Onayla();

                if (kayit.Durum == Gonderi.Yolda) g.KuryeId = kurye.Id;
                g.Durum = kayit.Durum;
                g.SonHareket = kayit.OlayZamani;
            }
        }

        private static void HareketEkle(KayitOturumu oturum, int gonderiId, TakipKaydi k) =>
            oturum.Calistir(@"INSERT dbo.TakipKayitlari (GonderiId, SubeId, Durum, OlayZamani, Aciklama)
VALUES (@gonderi, @sube, @durum, @zaman, @aciklama)",
                P("@gonderi", SqlDbType.Int, gonderiId), P("@sube", SqlDbType.Int, k.Sube.Id),
                P("@durum", SqlDbType.NVarChar, k.Durum, 20), P("@zaman", SqlDbType.DateTime2, k.OlayZamani),
                P("@aciklama", SqlDbType.NVarChar, k.Aciklama, 200));

        public static List<TakipKaydi> GecmisGetir(int gonderiId)
        {
            var subeler = SubeleriGetir().ToDictionary(s => s.Id);
            return Oku(@"SELECT SubeId, Durum, OlayZamani, Aciklama FROM dbo.TakipKayitlari
WHERE GonderiId=@id ORDER BY OlayZamani, TakipKaydiId",
                o => new TakipKaydi((string)o["Durum"], (DateTime)o["OlayZamani"], subeler[(int)o["SubeId"]], o["Aciklama"] as string),
                P("@id", SqlDbType.Int, gonderiId));
        }

        // ---- Kuryeler ----

        public static List<Kurye> KuryeleriGetir() => Oku(
            "SELECT KuryeId, SubeId, AdSoyad, SicilNo FROM dbo.Kuryeler ORDER BY AdSoyad",
            o => new Kurye((string)o["AdSoyad"], (string)o["SicilNo"], (int)o["SubeId"]) { Id = (int)o["KuryeId"] });

        public static void KuryeKaydet(Kurye k) =>
            Yaz(k.Id == 0
                ? "INSERT dbo.Kuryeler (SubeId, AdSoyad, SicilNo) VALUES (@sube, @ad, @sicil)"
                : "UPDATE dbo.Kuryeler SET SubeId=@sube, AdSoyad=@ad, SicilNo=@sicil WHERE KuryeId=@id",
                P("@id", SqlDbType.Int, k.Id), P("@sube", SqlDbType.Int, k.SubeId),
                P("@ad", SqlDbType.NVarChar, k.AdSoyad, 100), P("@sicil", SqlDbType.VarChar, k.SicilNo, 12));

        public static void KuryeSil(Kurye k) =>
            Yaz("DELETE dbo.Kuryeler WHERE KuryeId=@id", P("@id", SqlDbType.Int, k.Id));

        // IZ + yıl + ay + dört haneli sıra. Kilit, iki görevlinin aynı numarayı almasını önler.
        private static string YeniTakipNo(KayitOturumu oturum, DateTime zaman)
        {
            string onEk = "IZ" + (zaman.Year % 100).ToString("00") + zaman.Month.ToString("00");
            string son = oturum.Calistir(@"SELECT MAX(TakipNo) FROM dbo.Gonderiler WITH (UPDLOCK, HOLDLOCK)
WHERE TakipNo LIKE @onEk + '[0-9][0-9][0-9][0-9]'", P("@onEk", SqlDbType.VarChar, onEk, 6)) as string;
            int sira = son == null ? 1 : int.Parse(son.Substring(6)) + 1;
            if (sira > 9999)
                throw new InvalidOperationException("Bu ay için takip numarası sınırına ulaşıldı.");
            return onEk + sira.ToString("0000");
        }
    }
}
