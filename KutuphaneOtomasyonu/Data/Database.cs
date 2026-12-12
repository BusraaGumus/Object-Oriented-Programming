using Microsoft.Data.Sqlite;

namespace KutuphaneOtomasyonu.Data;

public static class Database
{
    private static readonly string DatabaseDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "KutuphaneOtomasyonu");

    public static string DatabasePath => Path.Combine(DatabaseDirectory, "kutuphane.db");

    public static SqliteConnection CreateConnection()
    {
        Directory.CreateDirectory(DatabaseDirectory);
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = DatabasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        };
        return new SqliteConnection(builder.ToString());
    }

    public static void Initialize()
    {
        using var connection = CreateConnection();
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            PRAGMA foreign_keys = ON;

            CREATE TABLE IF NOT EXISTS Kitaplar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Isbn TEXT NOT NULL UNIQUE,
                Ad TEXT NOT NULL,
                Yazar TEXT NOT NULL,
                YayinEvi TEXT NOT NULL,
                BasimYili INTEGER NOT NULL,
                ToplamAdet INTEGER NOT NULL CHECK(ToplamAdet > 0),
                MevcutAdet INTEGER NOT NULL CHECK(MevcutAdet >= 0 AND MevcutAdet <= ToplamAdet)
            );

            CREATE TABLE IF NOT EXISTS Uyeler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AdSoyad TEXT NOT NULL,
                Telefon TEXT NOT NULL,
                Eposta TEXT NOT NULL UNIQUE,
                KayitTarihi TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Oduncler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KitapId INTEGER NOT NULL,
                UyeId INTEGER NOT NULL,
                AlisTarihi TEXT NOT NULL,
                SonTeslimTarihi TEXT NOT NULL,
                IadeTarihi TEXT NULL,
                Durum TEXT NOT NULL CHECK(Durum IN ('Ödünçte', 'İade Edildi')),
                FOREIGN KEY (KitapId) REFERENCES Kitaplar(Id) ON DELETE RESTRICT,
                FOREIGN KEY (UyeId) REFERENCES Uyeler(Id) ON DELETE RESTRICT
            );

            CREATE INDEX IF NOT EXISTS IX_Oduncler_KitapId ON Oduncler(KitapId);
            CREATE INDEX IF NOT EXISTS IX_Oduncler_UyeId ON Oduncler(UyeId);
            CREATE INDEX IF NOT EXISTS IX_Oduncler_Durum ON Oduncler(Durum);
            """;
        command.ExecuteNonQuery();

        Seed(connection);
    }

    private static void Seed(SqliteConnection connection)
    {
        using var countCommand = connection.CreateCommand();
        countCommand.CommandText = "SELECT COUNT(*) FROM Kitaplar;";
        if (Convert.ToInt32(countCommand.ExecuteScalar()) > 0)
            return;

        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Kitaplar (Isbn, Ad, Yazar, YayinEvi, BasimYili, ToplamAdet, MevcutAdet) VALUES
            ('9789750719387', 'Kürk Mantolu Madonna', 'Sabahattin Ali', 'Yapı Kredi', 1943, 4, 4),
            ('9789753638029', 'Saatleri Ayarlama Enstitüsü', 'Ahmet Hamdi Tanpınar', 'Dergâh', 1961, 3, 3),
            ('9789754700114', 'Tutunamayanlar', 'Oğuz Atay', 'İletişim', 1972, 2, 2);

            INSERT INTO Uyeler (AdSoyad, Telefon, Eposta, KayitTarihi) VALUES
            ('Ayşe Yılmaz', '0555 111 22 33', 'ayse@example.com', date('now')),
            ('Mehmet Demir', '0555 444 55 66', 'mehmet@example.com', date('now'));
            """;
        command.ExecuteNonQuery();
        transaction.Commit();
    }
}
