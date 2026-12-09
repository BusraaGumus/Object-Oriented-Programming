using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace AracKiralama
{
    internal sealed class Veritabani
    {
        private string Baglanti => ConfigurationManager.ConnectionStrings["AracKiralama"].ConnectionString;

        public void Hazirla()
        {
            SemayiHazirla();
            if (bool.TryParse(ConfigurationManager.AppSettings["OrnekVerileriYukle"], out bool ornekVeriler) && ornekVeriler)
                OrnekVerileriHazirla();
        }

        private void OrnekVerileriHazirla()
        {
            using (var baglanti = Ac())
            using (var komut = new SqlCommand(@"SELECT CASE WHEN
                (NOT EXISTS (SELECT 1 FROM dbo.Araclar) AND NOT EXISTS (SELECT 1 FROM dbo.Kiralamalar))
                OR EXISTS (SELECT 1 FROM dbo.Kiralamalar WHERE Telefon = N'0000000000'
                    AND MusteriAdSoyad IN (N'Örnek Müşteri 01', N'Örnek Müşteri 02', N'Örnek Müşteri 03', N'Örnek Müşteri 04', N'Örnek Müşteri 05'))
                THEN 1 ELSE 0 END;", baglanti))
            {
                if ((int)komut.ExecuteScalar() == 1)
                    BetigiCalistir(baglanti, "OrnekVeriler.sql");
            }
        }

        private void SemayiHazirla()
        {
            // İlk bağlantı havuza alınmaz. Veritabanı henüz yoksa 4060 hatası sonraki bağlantıya taşınmaz.
            var ilkBaglanti = new SqlConnectionStringBuilder(Baglanti) { Pooling = false };
            try
            {
                using (var baglanti = Ac(ilkBaglanti.ConnectionString))
                using (var komut = new SqlCommand(
                    "SELECT CASE WHEN OBJECT_ID(N'dbo.Araclar', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NOT NULL THEN 1 ELSE 0 END", baglanti))
                    if ((int)komut.ExecuteScalar() == 1) return;
            }
            catch (SqlException hata) when (hata.Number == 4060) { }

            var ayar = new SqlConnectionStringBuilder(Baglanti) { InitialCatalog = "master" };
            using (var baglanti = new SqlConnection(ayar.ConnectionString))

            {
                baglanti.Open();
                BetigiCalistir(baglanti, "Veritabani.sql");
            }
        }

        private static void BetigiCalistir(SqlConnection baglanti, string kaynak)
        {
            using (var okuyucu = new StreamReader(typeof(Veritabani).Assembly.GetManifestResourceStream(kaynak)))
            {
                foreach (string parca in Regex.Split(okuyucu.ReadToEnd(), @"^GO[ \t]*\r?$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(parca)) continue;
                    using (var komut = new SqlCommand(parca, baglanti)) komut.ExecuteNonQuery();
                }
            }
        }

        private SqlConnection Ac(string baglantiCumlesi = null)
        {
            var baglanti = new SqlConnection(baglantiCumlesi ?? Baglanti);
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

        public DataTable AraclariListele(string arama, bool sadeceMusait)
        {
            const string sql = @"SELECT AracId, Marka, Model, Durum, GunlukUcret, Renk, UretimYili, KapiSayisi, YakitTuru, VitesTuru
                FROM dbo.Araclar
                WHERE (@Musait = 0 OR Durum = N'Müsait')
                  AND (CHARINDEX(@Arama, Marka) > 0 OR CHARINDEX(@Arama, Model) > 0 OR @Arama = N'')
                ORDER BY AracId DESC;";
            return Liste(sql, Metin("@Arama", 50, arama), new SqlParameter("@Musait", SqlDbType.Bit) { Value = sadeceMusait });
        }

        public DataTable KiralamalariListele() => Liste(@"SELECT k.KiralamaId, k.AracId, a.Marka + N' ' + a.Model AS Arac,
            k.MusteriAdSoyad, k.Telefon, k.BaslangicTarihi, k.GunSayisi, k.ToplamUcret, k.TeslimDurumu
            FROM dbo.Kiralamalar k INNER JOIN dbo.Araclar a ON a.AracId = k.AracId ORDER BY k.KiralamaId DESC;");

        public decimal GunlukGelir()
        {
            using (var baglanti = Ac())
            using (var komut = new SqlCommand(@"SELECT COALESCE(SUM(ToplamUcret), 0) FROM dbo.Kiralamalar
                WHERE BaslangicTarihi = @Bugun;", baglanti))
            {
                komut.Parameters.Add("@Bugun", SqlDbType.Date).Value = DateTime.Today;
                return (decimal)komut.ExecuteScalar();
            }
        }

        private DataTable Liste(string sql, params SqlParameter[] parametreler)
        {
            using (var baglanti = Ac())
            using (var komut = new SqlCommand(sql, baglanti))
            using (var adapter = new SqlDataAdapter(komut))
            {
                komut.Parameters.AddRange(parametreler);
                var tablo = new DataTable();
                adapter.Fill(tablo);
                return tablo;
            }
        }

        public int AracEkle(Otomobil arac)
        {
            const string sql = @"INSERT INTO dbo.Araclar (Marka, Model, Renk, UretimYili, GunlukUcret, KapiSayisi, YakitTuru, VitesTuru)
                OUTPUT INSERTED.AracId VALUES (@Marka, @Model, @Renk, @Yil, @Ucret, @Kapi, @Yakit, @Vites);";
            using (var baglanti = Ac())
            using (var komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(new[] { Metin("@Marka", 50, arac.Marka), Metin("@Model", 50, arac.Model),
                    Metin("@Renk", 30, arac.Renk), Sayi("@Yil", arac.UretimYili), Tutar("@Ucret", 10, arac.GunlukUcret),
                    Sayi("@Kapi", arac.KapiSayisi), Metin("@Yakit", 30, arac.YakitTuru), Metin("@Vites", 30, arac.VitesTuru) });
                return (int)komut.ExecuteScalar();
            }
        }

        public decimal Kirala(int id, string musteri, string telefon, DateTime tarih, int gun)
        {
            decimal toplam = 0;
            Islem((baglanti, transaction) =>
            {
                using (var komut = new SqlCommand(@"UPDATE dbo.Araclar SET Durum = N'Kirada'
                    OUTPUT INSERTED.Marka, INSERTED.Model, INSERTED.Renk, INSERTED.UretimYili, INSERTED.GunlukUcret,
                    INSERTED.KapiSayisi, INSERTED.YakitTuru, INSERTED.VitesTuru
                    WHERE AracId = @Id AND Durum = N'Müsait';", baglanti, transaction))
                {
                    komut.Parameters.Add(Sayi("@Id", id));
                    using (var kayit = komut.ExecuteReader())
                    {
                        if (!kayit.Read()) throw new InvalidOperationException("Bu araç şu anda kiralamaya uygun değil.");
                        var arac = new Otomobil(kayit.GetString(0), kayit.GetString(1), kayit.GetString(2), kayit.GetInt32(3),
                            kayit.GetDecimal(4), kayit.GetInt32(5), kayit.GetString(6), kayit.GetString(7));
                        toplam = arac.KiralamaUcretiHesapla(gun);
                    }
                }
                Calistir(baglanti, transaction, @"INSERT INTO dbo.Kiralamalar
                    (AracId, MusteriAdSoyad, Telefon, BaslangicTarihi, GunSayisi, ToplamUcret)
                    VALUES (@Id, @Musteri, @Telefon, @Tarih, @Gun, @Toplam);",
                    Sayi("@Id", id), Metin("@Musteri", 100, musteri), Metin("@Telefon", 20, telefon),
                    new SqlParameter("@Tarih", SqlDbType.Date) { Value = tarih.Date }, Sayi("@Gun", gun), Tutar("@Toplam", 13, toplam));
            });
            return toplam;
        }

        public void TeslimAl(int id)
        {
            Islem((baglanti, transaction) =>
            {
                if (Calistir(baglanti, transaction, @"UPDATE dbo.Araclar SET Durum = N'Müsait'
                    WHERE AracId = @Id AND Durum = N'Kirada';", Sayi("@Id", id)) != 1)
                    throw new InvalidOperationException("Bu araç için aktif kiralama bulunamadı.");
                if (Calistir(baglanti, transaction, @"UPDATE dbo.Kiralamalar SET TeslimDurumu = N'Teslim Edildi'
                    WHERE AracId = @Id AND TeslimDurumu = N'Kirada';", Sayi("@Id", id)) != 1)
                    throw new InvalidOperationException("Aktif kiralama kaydı bulunamadı. İşlem geri alındı.");
            });
        }

        public void AracSil(int id)
        {
            Islem((baglanti, transaction) =>
            {
                // Kiralama eklenirken de önce araç satırı kilitlenir.
                if (Calistir(baglanti, transaction, @"DELETE FROM dbo.Araclar WHERE AracId = @Id AND Durum = N'Müsait'
                    AND NOT EXISTS (SELECT 1 FROM dbo.Kiralamalar WHERE AracId = @Id);", Sayi("@Id", id)) != 1)
                    throw new InvalidOperationException("Kiralama geçmişi bulunan araçlar silinemez.");
            });
        }

        private void Islem(Action<SqlConnection, SqlTransaction> eylem)
        {
            using (var baglanti = Ac())
            using (var transaction = baglanti.BeginTransaction())
            {
                eylem(baglanti, transaction);
                transaction.Commit();
            }
        }

        private static int Calistir(SqlConnection baglanti, SqlTransaction transaction, string sql, params SqlParameter[] parametreler)
        {
            using (var komut = new SqlCommand(sql, baglanti, transaction))
            {
                komut.Parameters.AddRange(parametreler);
                return komut.ExecuteNonQuery();
            }
        }

        private static SqlParameter Sayi(string ad, int deger) => new SqlParameter(ad, SqlDbType.Int) { Value = deger };
        private static SqlParameter Metin(string ad, int uzunluk, string deger) =>
            new SqlParameter(ad, SqlDbType.NVarChar, uzunluk) { Value = deger };
        private static SqlParameter Tutar(string ad, byte precision, decimal deger) =>
            new SqlParameter(ad, SqlDbType.Decimal) { Precision = precision, Scale = 2, Value = deger };
    }
}