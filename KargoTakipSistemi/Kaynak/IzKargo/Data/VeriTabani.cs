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

        private static object Calistir(SqlConnection baglanti, SqlTransaction islem, string sql,
            params SqlParameter[] parametreler)
        {
            using (var komut = new SqlCommand(sql, baglanti, islem))
            {
                komut.Parameters.AddRange(parametreler);
                return komut.ExecuteScalar();
            }
        }

        private static void Yaz(string sql, params SqlParameter[] parametreler)
        {
            using (var baglanti = BaglantiAc())
                Calistir(baglanti, null, sql, parametreler);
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
                m.Id = (int)Calistir(baglanti, null, @"INSERT dbo.Musteriler (AdSoyad, Telefon, Adres, Eposta)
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
        public static List<Gonderi> GonderileriGetir(List<string> okunamayan)
        {
            var musteriler = MusterileriGetir().ToDictionary(m => m.Id);
            var subeler = SubeleriGetir().ToDictionary(s => s.Id);
            var gonderiler = Oku("SELECT * FROM dbo.vw_GonderiDurumlari ORDER BY KabulZamani DESC, GonderiId DESC", o =>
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
                    return g;
                }
                catch (ArgumentException)
                {
                    okunamayan.Add((string)o["TakipNo"]);
                    return null;
                }
            });
            gonderiler.RemoveAll(g => g == null);
            return gonderiler;
        }

        // Gönderi ile ilk takip kaydı aynı işlemde yazılır. Biri başarısız olursa ikisi de geri alınır.
        public static void GonderiKabulEt(Gonderi g)
        {
            using (var baglanti = BaglantiAc())
            using (var islem = baglanti.BeginTransaction())
            {
                DateTime zaman = Simdi();
                string takipNo = YeniTakipNo(baglanti, islem, zaman);
                int id = (int)Calistir(baglanti, islem, @"INSERT dbo.Gonderiler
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
                    P("@ucret", SqlDbType.Decimal, g.UcretHesapla()),
                    P("@zaman", SqlDbType.DateTime2, zaman), P("@adres", SqlDbType.NVarChar, g.TeslimAdresi, 250));

                Calistir(baglanti, islem, @"INSERT dbo.TakipKayitlari (GonderiId, SubeId, Durum, OlayZamani, Aciklama)
VALUES (@gonderi, @sube, @durum, @zaman, @aciklama)",
                    P("@gonderi", SqlDbType.Int, id), P("@sube", SqlDbType.Int, g.Cikis.Id),
                    P("@durum", SqlDbType.NVarChar, Gonderi.Hazirlaniyor, 20), P("@zaman", SqlDbType.DateTime2, zaman),
                    P("@aciklama", SqlDbType.NVarChar, "Şubede kabul edildi.", 200));
                islem.Commit();

                g.Id = id;
                g.TakipNo = takipNo;
                g.KabulZamani = zaman;
                g.Durum = Gonderi.Hazirlaniyor;
            }
        }

        // IZ + yıl + ay + dört haneli sıra. Kilit, iki görevlinin aynı numarayı almasını önler.
        private static string YeniTakipNo(SqlConnection baglanti, SqlTransaction islem, DateTime zaman)
        {
            string onEk = "IZ" + (zaman.Year % 100).ToString("00") + zaman.Month.ToString("00");
            string son = Calistir(baglanti, islem, @"SELECT MAX(TakipNo) FROM dbo.Gonderiler WITH (UPDLOCK, HOLDLOCK)
WHERE TakipNo LIKE @onEk + '[0-9][0-9][0-9][0-9]'", P("@onEk", SqlDbType.VarChar, onEk, 6)) as string;
            int sira = son == null ? 1 : int.Parse(son.Substring(6)) + 1;
            if (sira > 9999)
                throw new InvalidOperationException("Bu ay için takip numarası sınırına ulaşıldı.");
            return onEk + sira.ToString("0000");
        }
    }
}
