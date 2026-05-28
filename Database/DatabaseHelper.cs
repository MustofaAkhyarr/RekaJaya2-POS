using System.Data.SQLite;

namespace OptikRekajaya.Database
{
    public static class DatabaseHelper
    {
        public static void InitializeDatabase()
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();

            // Users
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Users (
                    IdUser    INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username  TEXT NOT NULL UNIQUE,
                    Password  TEXT NOT NULL,
                    Role      TEXT NOT NULL DEFAULT 'Kasir'
                );";
            cmd.ExecuteNonQuery();

            // Produk
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Produk (
                    IdProduk    INTEGER PRIMARY KEY AUTOINCREMENT,
                    NamaProduk  TEXT NOT NULL,
                    Kategori    TEXT NOT NULL DEFAULT 'Frame',
                    HargaJual   REAL NOT NULL DEFAULT 0,
                    Stok        INTEGER NOT NULL DEFAULT 0
                );";
            cmd.ExecuteNonQuery();

            // Transaksi
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS Transaksi (
                    IdTransaksi       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Tanggal           TEXT NOT NULL,
                    TotalHarga        REAL NOT NULL DEFAULT 0,
                    MetodePembayaran  TEXT NOT NULL DEFAULT 'Lunas',
                    JumlahBayar       REAL NOT NULL DEFAULT 0,
                    SisaPembayaran    REAL NOT NULL DEFAULT 0,
                    StatusTransaksi   TEXT NOT NULL DEFAULT 'Lunas',
                    NamaPelanggan     TEXT,
                    NoHP              TEXT,
                    UkuranR           TEXT DEFAULT '-',
                    UkuranL           TEXT DEFAULT '-',
                    JumlahDP          REAL DEFAULT 0
                );";
            cmd.ExecuteNonQuery();

            // DetailTransaksi
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS DetailTransaksi (
                    IdDetail     INTEGER PRIMARY KEY AUTOINCREMENT,
                    IdTransaksi  INTEGER NOT NULL,
                    IdProduk     INTEGER NOT NULL,
                    Qty          INTEGER NOT NULL DEFAULT 1,
                    Harga        REAL NOT NULL DEFAULT 0,
                    Subtotal     REAL NOT NULL DEFAULT 0,
                    FOREIGN KEY (IdTransaksi) REFERENCES Transaksi(IdTransaksi),
                    FOREIGN KEY (IdProduk) REFERENCES Produk(IdProduk)
                );";
            cmd.ExecuteNonQuery();

            // Migrations
            try
            {
                var cmdAlter = conn.CreateCommand();
                cmdAlter.CommandText = "ALTER TABLE Transaksi ADD COLUMN TanggalLunas TEXT";
                cmdAlter.ExecuteNonQuery();
            }
            catch (SQLiteException) { /* Ignored if column already exists */ }

            try
            {
                var cmdAlterDrop = conn.CreateCommand();
                cmdAlterDrop.CommandText = "ALTER TABLE DetailTransaksi DROP COLUMN Diskon";
                cmdAlterDrop.ExecuteNonQuery();
            }
            catch (SQLiteException) { /* Ignored if column already dropped */ }

            try
            {
                var cmdAlterResep = conn.CreateCommand();
                cmdAlterResep.CommandText = "ALTER TABLE Transaksi ADD COLUMN UkuranR TEXT DEFAULT '-'";
                cmdAlterResep.ExecuteNonQuery();
                var cmdAlterResep2 = conn.CreateCommand();
                cmdAlterResep2.CommandText = "ALTER TABLE Transaksi ADD COLUMN UkuranL TEXT DEFAULT '-'";
                cmdAlterResep2.ExecuteNonQuery();
            }
            catch (SQLiteException) { /* Ignored if columns already exist */ }

            try
            {
                var cmdAlterDP = conn.CreateCommand();
                cmdAlterDP.CommandText = "ALTER TABLE Transaksi ADD COLUMN JumlahDP REAL DEFAULT 0";
                cmdAlterDP.ExecuteNonQuery();
            }
            catch (SQLiteException) { /* Ignored if column already exists */ }

            SeedData(conn);
        }

        private static void SeedData(SQLiteConnection conn)
        {
            // Seed Users
            var cmdCheck = conn.CreateCommand();
            cmdCheck.CommandText = "SELECT COUNT(*) FROM Users";
            var count = (long)cmdCheck.ExecuteScalar()!;

            if (count == 0)
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Users (Username, Password, Role) VALUES
                    ('admin', 'admin123', 'Admin'),
                    ('kasir', 'kasir123', 'Kasir');";
                cmd.ExecuteNonQuery();
            }

            // Seed Produk
            cmdCheck.CommandText = "SELECT COUNT(*) FROM Produk";
            count = (long)cmdCheck.ExecuteScalar()!;

            if (count == 0)
            {
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Produk (NamaProduk, Kategori, HargaJual, Stok) VALUES
                    ('Frame Ray-Ban Classic', 'Frame', 450000, 15),
                    ('Frame Oakley Sport', 'Frame', 550000, 10),
                    ('Frame Titanium Premium', 'Frame', 750000, 8),
                    ('Lensa Minus Single Vision', 'Lensa', 300000, 25),
                    ('Lensa Progressif Anti Radiasi', 'Lensa', 850000, 12),
                    ('Lensa Photochromic', 'Lensa', 650000, 9),
                    ('Cairan Pembersih Kacamata', 'Aksesoris', 35000, 50),
                    ('Tali Kacamata Sporty', 'Aksesoris', 25000, 40),
                    ('Kotak Kacamata Premium', 'Aksesoris', 75000, 20),
                    ('Lap Microfiber', 'Aksesoris', 15000, 3);";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
