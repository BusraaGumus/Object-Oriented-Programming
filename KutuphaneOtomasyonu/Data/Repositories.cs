using System.Data;
using Microsoft.Data.Sqlite;
using KutuphaneOtomasyonu.Models;

namespace KutuphaneOtomasyonu.Data;

public sealed class KitapRepository
{
    public List<Kitap> Listele(string arama = "")
    {
        var sonuc = new List<Kitap>();
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Isbn, Ad, Yazar, YayinEvi, BasimYili, ToplamAdet, MevcutAdet
            FROM Kitaplar
            WHERE $arama = '' OR Isbn LIKE $desen OR Ad LIKE $desen OR Yazar LIKE $desen
            ORDER BY Ad;
            """;
        command.Parameters.AddWithValue("$arama", arama.Trim());
        command.Parameters.AddWithValue("$desen", $"%{arama.Trim()}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            sonuc.Add(new Kitap(
                reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetString(4), reader.GetInt32(5),
                reader.GetInt32(6), reader.GetInt32(7)));
        }
        return sonuc;
    }

    public void Ekle(Kitap kitap)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Kitaplar (Isbn, Ad, Yazar, YayinEvi, BasimYili, ToplamAdet, MevcutAdet)
            VALUES ($isbn, $ad, $yazar, $yayinEvi, $basimYili, $toplamAdet, $toplamAdet);
            """;
        KitapParametreleri(command, kitap);
        command.ExecuteNonQuery();
    }

    public void Guncelle(Kitap kitap)
    {
        using var connection = Database.CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var adetCommand = connection.CreateCommand();
        adetCommand.Transaction = transaction;
        adetCommand.CommandText = "SELECT ToplamAdet - MevcutAdet FROM Kitaplar WHERE Id = $id;";
        adetCommand.Parameters.AddWithValue("$id", kitap.Id);
        var odunctekiAdet = Convert.ToInt32(adetCommand.ExecuteScalar());
        if (kitap.ToplamAdet < odunctekiAdet)
            throw new InvalidOperationException($"Bu kitabın {odunctekiAdet} adedi ödünçte. Toplam adet bunun altına indirilemez.");

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            UPDATE Kitaplar
            SET Isbn = $isbn, Ad = $ad, Yazar = $yazar, YayinEvi = $yayinEvi,
                BasimYili = $basimYili, ToplamAdet = $toplamAdet,
                MevcutAdet = $toplamAdet - $odunctekiAdet
            WHERE Id = $id;
            """;
        KitapParametreleri(command, kitap);
        command.Parameters.AddWithValue("$odunctekiAdet", odunctekiAdet);
        command.Parameters.AddWithValue("$id", kitap.Id);
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public void Sil(int id)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Kitaplar WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    private static void KitapParametreleri(SqliteCommand command, Kitap kitap)
    {
        command.Parameters.AddWithValue("$isbn", kitap.Isbn.Trim());
        command.Parameters.AddWithValue("$ad", kitap.Ad.Trim());
        command.Parameters.AddWithValue("$yazar", kitap.Yazar.Trim());
        command.Parameters.AddWithValue("$yayinEvi", kitap.YayinEvi.Trim());
        command.Parameters.AddWithValue("$basimYili", kitap.BasimYili);
        command.Parameters.AddWithValue("$toplamAdet", kitap.ToplamAdet);
    }
}

public sealed class UyeRepository
{
    public List<Uye> Listele(string arama = "")
    {
        var sonuc = new List<Uye>();
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, AdSoyad, Telefon, Eposta, KayitTarihi
            FROM Uyeler
            WHERE $arama = '' OR AdSoyad LIKE $desen OR Telefon LIKE $desen OR Eposta LIKE $desen
            ORDER BY AdSoyad;
            """;
        command.Parameters.AddWithValue("$arama", arama.Trim());
        command.Parameters.AddWithValue("$desen", $"%{arama.Trim()}%");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            sonuc.Add(new Uye(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), DateTime.Parse(reader.GetString(4))));
        }
        return sonuc;
    }

    public void Ekle(Uye uye)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Uyeler (AdSoyad, Telefon, Eposta, KayitTarihi)
            VALUES ($adSoyad, $telefon, $eposta, $kayitTarihi);
            """;
        UyeParametreleri(command, uye);
        command.ExecuteNonQuery();
    }

    public void Guncelle(Uye uye)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Uyeler
            SET AdSoyad = $adSoyad, Telefon = $telefon, Eposta = $eposta
            WHERE Id = $id;
            """;
        UyeParametreleri(command, uye);
        command.Parameters.AddWithValue("$id", uye.Id);
        command.ExecuteNonQuery();
    }

    public void Sil(int id)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Uyeler WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    private static void UyeParametreleri(SqliteCommand command, Uye uye)
    {
        command.Parameters.AddWithValue("$adSoyad", uye.AdSoyad.Trim());
        command.Parameters.AddWithValue("$telefon", uye.Telefon.Trim());
        command.Parameters.AddWithValue("$eposta", uye.Eposta.Trim().ToLowerInvariant());
        command.Parameters.AddWithValue("$kayitTarihi", uye.KayitTarihi.ToString("yyyy-MM-dd"));
    }
}

public sealed class OduncRepository
{
    public DataTable Listele(string durum = "Tümü")
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT o.Id, k.Ad AS Kitap, u.AdSoyad AS Uye,
                   o.AlisTarihi AS [Alış Tarihi], o.SonTeslimTarihi AS [Son Teslim],
                   COALESCE(o.IadeTarihi, '') AS [İade Tarihi],
                   CASE WHEN o.Durum = 'Ödünçte' AND date(o.SonTeslimTarihi) < date('now')
                        THEN 'Gecikmiş' ELSE o.Durum END AS Durum
            FROM Oduncler o
            INNER JOIN Kitaplar k ON k.Id = o.KitapId
            INNER JOIN Uyeler u ON u.Id = o.UyeId
            WHERE $durum = 'Tümü' OR o.Durum = $durum
            ORDER BY o.Id DESC;
            """;
        command.Parameters.AddWithValue("$durum", durum);
        return Oku(command);
    }

    public void OduncVer(Odunc odunc)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using var kontrol = connection.CreateCommand();
        kontrol.Transaction = transaction;
        kontrol.CommandText = """
            SELECT MevcutAdet,
                   EXISTS(SELECT 1 FROM Oduncler
                          WHERE KitapId = $kitapId AND UyeId = $uyeId AND Durum = 'Ödünçte')
            FROM Kitaplar WHERE Id = $kitapId;
            """;
        kontrol.Parameters.AddWithValue("$kitapId", odunc.KitapId);
        kontrol.Parameters.AddWithValue("$uyeId", odunc.UyeId);
        using var reader = kontrol.ExecuteReader();
        if (!reader.Read() || reader.GetInt32(0) <= 0)
            throw new InvalidOperationException("Seçilen kitabın mevcut kopyası bulunmuyor.");
        if (reader.GetBoolean(1))
            throw new InvalidOperationException("Bu üye aynı kitabı zaten ödünç almış.");
        reader.Close();

        using var insert = connection.CreateCommand();
        insert.Transaction = transaction;
        insert.CommandText = """
            INSERT INTO Oduncler (KitapId, UyeId, AlisTarihi, SonTeslimTarihi, IadeTarihi, Durum)
            VALUES ($kitapId, $uyeId, $alis, $sonTeslim, NULL, 'Ödünçte');
            """;
        insert.Parameters.AddWithValue("$kitapId", odunc.KitapId);
        insert.Parameters.AddWithValue("$uyeId", odunc.UyeId);
        insert.Parameters.AddWithValue("$alis", odunc.AlisTarihi.ToString("yyyy-MM-dd"));
        insert.Parameters.AddWithValue("$sonTeslim", odunc.SonTeslimTarihi.ToString("yyyy-MM-dd"));
        insert.ExecuteNonQuery();

        using var update = connection.CreateCommand();
        update.Transaction = transaction;
        update.CommandText = "UPDATE Kitaplar SET MevcutAdet = MevcutAdet - 1 WHERE Id = $id;";
        update.Parameters.AddWithValue("$id", odunc.KitapId);
        update.ExecuteNonQuery();
        transaction.Commit();
    }

    public void IadeAl(int oduncId)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using var find = connection.CreateCommand();
        find.Transaction = transaction;
        find.CommandText = "SELECT KitapId FROM Oduncler WHERE Id = $id AND Durum = 'Ödünçte';";
        find.Parameters.AddWithValue("$id", oduncId);
        var kitapId = find.ExecuteScalar();
        if (kitapId is null)
            throw new InvalidOperationException("Bu kayıt daha önce iade edilmiş veya bulunamadı.");

        using var updateLoan = connection.CreateCommand();
        updateLoan.Transaction = transaction;
        updateLoan.CommandText = """
            UPDATE Oduncler SET IadeTarihi = $iadeTarihi, Durum = 'İade Edildi' WHERE Id = $id;
            """;
        updateLoan.Parameters.AddWithValue("$iadeTarihi", DateTime.Today.ToString("yyyy-MM-dd"));
        updateLoan.Parameters.AddWithValue("$id", oduncId);
        updateLoan.ExecuteNonQuery();

        using var updateBook = connection.CreateCommand();
        updateBook.Transaction = transaction;
        updateBook.CommandText = "UPDATE Kitaplar SET MevcutAdet = MevcutAdet + 1 WHERE Id = $id;";
        updateBook.Parameters.AddWithValue("$id", Convert.ToInt32(kitapId));
        updateBook.ExecuteNonQuery();
        transaction.Commit();
    }

    private static DataTable Oku(SqliteCommand command)
    {
        var table = new DataTable();
        using var reader = command.ExecuteReader();
        table.Load(reader);
        return table;
    }
}

public sealed class RaporRepository
{
    public DataTable Filtrele(DateTime baslangic, DateTime bitis, string durum)
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT o.Id, k.Ad AS Kitap, k.Yazar, u.AdSoyad AS Uye,
                   o.AlisTarihi AS [Alış Tarihi], o.SonTeslimTarihi AS [Son Teslim],
                   COALESCE(o.IadeTarihi, '') AS [İade Tarihi],
                   CASE WHEN o.Durum = 'Ödünçte' AND date(o.SonTeslimTarihi) < date('now')
                        THEN 'Gecikmiş' ELSE o.Durum END AS Durum
            FROM Oduncler o
            INNER JOIN Kitaplar k ON k.Id = o.KitapId
            INNER JOIN Uyeler u ON u.Id = o.UyeId
            WHERE date(o.AlisTarihi) BETWEEN date($baslangic) AND date($bitis)
              AND ($durum = 'Tümü'
                   OR ($durum = 'Gecikmiş' AND o.Durum = 'Ödünçte' AND date(o.SonTeslimTarihi) < date('now'))
                   OR o.Durum = $durum)
            ORDER BY o.AlisTarihi DESC;
            """;
        command.Parameters.AddWithValue("$baslangic", baslangic.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$bitis", bitis.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$durum", durum);
        var table = new DataTable();
        using var reader = command.ExecuteReader();
        table.Load(reader);
        return table;
    }

    public DataTable EnCokOduncAlinanlar()
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT k.Ad AS Kitap, k.Yazar, COUNT(o.Id) AS [Ödünç Sayısı]
            FROM Kitaplar k
            LEFT JOIN Oduncler o ON o.KitapId = k.Id
            GROUP BY k.Id, k.Ad, k.Yazar
            ORDER BY COUNT(o.Id) DESC, k.Ad
            LIMIT 10;
            """;
        var table = new DataTable();
        using var reader = command.ExecuteReader();
        table.Load(reader);
        return table;
    }

    public (int Kitap, int Uye, int AktifOdunc, int Geciken) Ozet()
    {
        using var connection = Database.CreateConnection();
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
              (SELECT COUNT(*) FROM Kitaplar),
              (SELECT COUNT(*) FROM Uyeler),
              (SELECT COUNT(*) FROM Oduncler WHERE Durum = 'Ödünçte'),
              (SELECT COUNT(*) FROM Oduncler WHERE Durum = 'Ödünçte' AND date(SonTeslimTarihi) < date('now'));
            """;
        using var reader = command.ExecuteReader();
        reader.Read();
        return (reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2), reader.GetInt32(3));
    }
}
