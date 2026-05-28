using System.Collections.Generic;
using System.Data.SQLite;
using OptikRekajaya.Database;
using OptikRekajaya.Models;

namespace OptikRekajaya.Services
{
    public class ProdukService
    {
        public List<Produk> GetAll()
        {
            var list = new List<Produk>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IdProduk, NamaProduk, Kategori, HargaJual, Stok FROM Produk ORDER BY IdProduk DESC";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapReader(reader));
            return list;
        }

        public Produk? GetById(int id)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IdProduk, NamaProduk, Kategori, HargaJual, Stok FROM Produk WHERE IdProduk = @id";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read()) return MapReader(reader);
            return null;
        }

        public List<Produk> Search(string keyword)
        {
            var list = new List<Produk>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT IdProduk, NamaProduk, Kategori, HargaJual, Stok FROM Produk 
                                WHERE NamaProduk LIKE @kw OR 
                                      CAST(IdProduk AS TEXT) LIKE @kw
                                ORDER BY IdProduk DESC";
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapReader(reader));
            return list;
        }

        public List<Produk> GetStokMenipis(int threshold = 5)
        {
            var list = new List<Produk>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IdProduk, NamaProduk, Kategori, HargaJual, Stok FROM Produk WHERE Stok <= @thr ORDER BY Stok";
            cmd.Parameters.AddWithValue("@thr", threshold);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapReader(reader));
            return list;
        }

        public void Add(Produk p)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO Produk (NamaProduk, Kategori, HargaJual, Stok) VALUES (@n,@k,@h,@s)";
            cmd.Parameters.AddWithValue("@n", p.NamaProduk);
            cmd.Parameters.AddWithValue("@k", p.Kategori);
            cmd.Parameters.AddWithValue("@h", p.HargaJual);
            cmd.Parameters.AddWithValue("@s", p.Stok);
            cmd.ExecuteNonQuery();
        }

        public void Update(Produk p)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Produk SET NamaProduk=@n, Kategori=@k, HargaJual=@h, Stok=@s WHERE IdProduk=@id";
            cmd.Parameters.AddWithValue("@n", p.NamaProduk);
            cmd.Parameters.AddWithValue("@k", p.Kategori);
            cmd.Parameters.AddWithValue("@h", p.HargaJual);
            cmd.Parameters.AddWithValue("@s", p.Stok);
            cmd.Parameters.AddWithValue("@id", p.IdProduk);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM Produk WHERE IdProduk=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void KurangiStok(int idProduk, int qty)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE Produk SET Stok = Stok - @qty WHERE IdProduk = @id";
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@id", idProduk);
            cmd.ExecuteNonQuery();
        }

        private static Produk MapReader(SQLiteDataReader r) => new()
        {
            IdProduk   = r.GetInt32(0),
            NamaProduk = r.GetString(1),
            Kategori   = r.GetString(2),
            HargaJual  = Convert.ToDecimal(r[3]),
            Stok       = r.GetInt32(4)
        };
    }
}
