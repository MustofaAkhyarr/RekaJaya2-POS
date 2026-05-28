using System;
using System.Collections.Generic;
using System.Data.SQLite;
using OptikRekajaya.Database;
using OptikRekajaya.Models;

namespace OptikRekajaya.Services
{
    public class TransaksiService
    {
        private readonly ProdukService _produkService = new();

        /// <summary>
        /// Simpan transaksi baru beserta detail. Stok otomatis dikurangi.
        /// </summary>
        public int SimpanTransaksi(Transaksi t, List<DetailTransaksi> details)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            using var trx = conn.BeginTransaction();

            try
            {
                // Insert Transaksi
                var cmd = conn.CreateCommand();
                cmd.Transaction = trx;
                cmd.CommandText = @"
                    INSERT INTO Transaksi 
                        (Tanggal, TanggalLunas, TotalHarga, MetodePembayaran, JumlahBayar, SisaPembayaran, StatusTransaksi, NamaPelanggan, NoHP, UkuranR, UkuranL, JumlahDP)
                    VALUES (@tgl, @tgllunas, @total, @metode, @bayar, @sisa, @status, @nama, @hp, @ukurR, @ukurL, @jumlahdp);
                    SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@tgl",      t.Tanggal.ToString("yyyy-MM-dd HH:mm:ss"));
                object tgllunasVal = (t.StatusTransaksi == "Lunas") ? t.Tanggal.ToString("yyyy-MM-dd HH:mm:ss") : DBNull.Value;
                cmd.Parameters.AddWithValue("@tgllunas", tgllunasVal);
                cmd.Parameters.AddWithValue("@total",    (double)t.TotalHarga);
                cmd.Parameters.AddWithValue("@metode",   t.MetodePembayaran);
                cmd.Parameters.AddWithValue("@bayar",    (double)t.JumlahBayar);
                cmd.Parameters.AddWithValue("@sisa",     (double)t.SisaPembayaran);
                cmd.Parameters.AddWithValue("@status",   t.StatusTransaksi);
                cmd.Parameters.AddWithValue("@nama",     t.NamaPelanggan ?? "");
                cmd.Parameters.AddWithValue("@hp",       t.NoHP ?? "");
                cmd.Parameters.AddWithValue("@ukurR",    string.IsNullOrEmpty(t.UkuranR) ? "-" : t.UkuranR);
                cmd.Parameters.AddWithValue("@ukurL",    string.IsNullOrEmpty(t.UkuranL) ? "-" : t.UkuranL);
                cmd.Parameters.AddWithValue("@jumlahdp", (double)t.JumlahDP);

                var idTransaksi = Convert.ToInt32(cmd.ExecuteScalar());

                // Insert Detail + kurangi stok
                foreach (var d in details)
                {
                    var cmdDetail = conn.CreateCommand();
                    cmdDetail.Transaction = trx;
                    cmdDetail.CommandText = @"
                        INSERT INTO DetailTransaksi (IdTransaksi, IdProduk, Qty, Harga, Subtotal)
                        VALUES (@tid, @pid, @qty, @harga, @sub)";
                    cmdDetail.Parameters.AddWithValue("@tid",   idTransaksi);
                    cmdDetail.Parameters.AddWithValue("@pid",   d.IdProduk);
                    cmdDetail.Parameters.AddWithValue("@qty",   d.Qty);
                    cmdDetail.Parameters.AddWithValue("@harga", (double)d.Harga);
                    cmdDetail.Parameters.AddWithValue("@sub",   (double)d.Subtotal);
                    cmdDetail.ExecuteNonQuery();

                    // Kurangi stok
                    var cmdStok = conn.CreateCommand();
                    cmdStok.Transaction = trx;
                    cmdStok.CommandText = "UPDATE Produk SET Stok = Stok - @qty WHERE IdProduk = @pid";
                    cmdStok.Parameters.AddWithValue("@qty", d.Qty);
                    cmdStok.Parameters.AddWithValue("@pid", d.IdProduk);
                    cmdStok.ExecuteNonQuery();
                }

                trx.Commit();
                return idTransaksi;
            }
            catch
            {
                trx.Rollback();
                throw;
            }
        }

        /// <summary>Lunasi transaksi DP yang tersisa.</summary>
        public void LunaskanTransaksi(int idTransaksi, decimal jumlahPelunasan)
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Transaksi
                SET JumlahBayar     = JumlahBayar + @lns,
                    SisaPembayaran  = 0,
                    StatusTransaksi = 'Lunas',
                    TanggalLunas    = @tgl
                WHERE IdTransaksi = @id";
            cmd.Parameters.AddWithValue("@lns", (double)jumlahPelunasan);
            cmd.Parameters.AddWithValue("@tgl", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.Parameters.AddWithValue("@id",  idTransaksi);
            cmd.ExecuteNonQuery();
        }

        public List<Transaksi> GetAll()
        {
            var list = new List<Transaksi>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Transaksi ORDER BY Tanggal DESC";
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapReader(r));
            return list;
        }

        public List<Transaksi> GetTransaksiDP()
        {
            var list = new List<Transaksi>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Transaksi WHERE StatusTransaksi='DP' ORDER BY Tanggal DESC";
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapReader(r));
            return list;
        }

        public List<Transaksi> GetTransaksiBelumLunas()
        {
            var list = new List<Transaksi>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Transaksi WHERE StatusTransaksi != 'Lunas' ORDER BY Tanggal DESC";
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapReader(r));
            return list;
        }

        public List<DetailTransaksi> GetDetailByTransaksi(int idTransaksi)
        {
            var list = new List<DetailTransaksi>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT d.IdDetail, d.IdTransaksi, d.IdProduk, d.Qty, d.Harga, d.Subtotal, p.NamaProduk
                FROM DetailTransaksi d
                JOIN Produk p ON p.IdProduk = d.IdProduk
                WHERE d.IdTransaksi = @id";
            cmd.Parameters.AddWithValue("@id", idTransaksi);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new DetailTransaksi
                {
                    IdDetail    = r.GetInt32(0),
                    IdTransaksi = r.GetInt32(1),
                    IdProduk    = r.GetInt32(2),
                    Qty         = r.GetInt32(3),
                    Harga       = Convert.ToDecimal(r[4]),
                    Subtotal    = Convert.ToDecimal(r[5]),
                    NamaProduk  = r.GetString(6)
                });
            }
            return list;
        }

        private static Transaksi MapReader(SQLiteDataReader r)
        {
            var t = new Transaksi
            {
                IdTransaksi       = r.GetInt32(r.GetOrdinal("IdTransaksi")),
                Tanggal           = DateTime.Parse(r.GetString(r.GetOrdinal("Tanggal"))),
                TotalHarga        = Convert.ToDecimal(r[r.GetOrdinal("TotalHarga")]),
                MetodePembayaran  = r.GetString(r.GetOrdinal("MetodePembayaran")),
                JumlahBayar       = Convert.ToDecimal(r[r.GetOrdinal("JumlahBayar")]),
                SisaPembayaran    = Convert.ToDecimal(r[r.GetOrdinal("SisaPembayaran")]),
                StatusTransaksi   = r.GetString(r.GetOrdinal("StatusTransaksi")),
                NamaPelanggan     = r.IsDBNull(r.GetOrdinal("NamaPelanggan")) ? "" : r.GetString(r.GetOrdinal("NamaPelanggan")),
                NoHP              = r.IsDBNull(r.GetOrdinal("NoHP")) ? "" : r.GetString(r.GetOrdinal("NoHP"))
            };

            try
            {
                int dpIdx = r.GetOrdinal("JumlahDP");
                if (!r.IsDBNull(dpIdx)) t.JumlahDP = Convert.ToDecimal(r[dpIdx]);
            }
            catch (IndexOutOfRangeException) { }
            
            try
            {
                int tgllunasIdx = r.GetOrdinal("TanggalLunas");
                if (!r.IsDBNull(tgllunasIdx))
                {
                    t.TanggalLunas = DateTime.Parse(r.GetString(tgllunasIdx));
                }
            }
            catch (IndexOutOfRangeException) { /* Ignore if schema hasn't migrated */ }
            
            try
            {
                int ukurRIdx = r.GetOrdinal("UkuranR");
                if (!r.IsDBNull(ukurRIdx)) t.UkuranR = r.GetString(ukurRIdx);

                int ukurLIdx = r.GetOrdinal("UkuranL");
                if (!r.IsDBNull(ukurLIdx)) t.UkuranL = r.GetString(ukurLIdx);
            }
            catch (IndexOutOfRangeException) { /* Ignore if schema hasn't migrated */ }
            
            return t;
        }
    }
}
