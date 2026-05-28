using System;
using System.Collections.Generic;
using System.Data.SQLite;
using OptikRekajaya.Database;
using OptikRekajaya.Models;

namespace OptikRekajaya.Services
{
    public class DashboardStats
    {
        public decimal TotalPenjualanHariIni { get; set; }
        public int JumlahTransaksiHariIni { get; set; }
        public int JumlahTransaksiDP { get; set; }
        public int JumlahProdukMenipis { get; set; }

        public string TotalFormatted => TotalPenjualanHariIni.ToString("N0");
    }

    public class LaporanService
    {
        public DashboardStats GetDashboardStats()
        {
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var stats = new DashboardStats();

            var harian = GetHarian(DateTime.Today);
            stats.TotalPenjualanHariIni = harian.Sum(x => x.KasMasuk);
            stats.JumlahTransaksiHariIni = harian.Count(x => x.StatusTransaksi != "Pelunasan");

            var cmd = conn.CreateCommand();
            // Transaksi DP
            cmd.CommandText = "SELECT COUNT(*) FROM Transaksi WHERE StatusTransaksi != 'Lunas'";
            stats.JumlahTransaksiDP = Convert.ToInt32(cmd.ExecuteScalar());

            // Produk stok menipis
            cmd.CommandText = "SELECT COUNT(*) FROM Produk WHERE Stok <= 5";
            stats.JumlahProdukMenipis = Convert.ToInt32(cmd.ExecuteScalar());

            return stats;
        }

        private Transaksi CloneTransaksi(Transaksi t)
        {
            return new Transaksi
            {
                IdTransaksi = t.IdTransaksi,
                Tanggal = t.Tanggal,
                TanggalLunas = t.TanggalLunas,
                TotalHarga = t.TotalHarga,
                MetodePembayaran = t.MetodePembayaran,
                JumlahBayar = t.JumlahBayar,
                SisaPembayaran = t.SisaPembayaran,
                StatusTransaksi = t.StatusTransaksi,
                NamaPelanggan = t.NamaPelanggan,
                NoHP = t.NoHP,
                UkuranR = t.UkuranR,
                UkuranL = t.UkuranL,
                JumlahDP = t.JumlahDP
            };
        }

        public List<Transaksi> GetHarian(DateTime tanggal)
        {
            var all = GetAllTransaksi();
            var result = new List<Transaksi>();
            foreach (var t in all)
            {
                // 1. Check DP/Initial portion
                if (t.Tanggal.Date == tanggal.Date)
                {
                    var clone = CloneTransaksi(t);
                    if (t.JumlahDP > 0)
                    {
                        clone.KasMasuk = t.JumlahDP;
                        clone.StatusTransaksi = "DP";
                    }
                    else if (t.StatusTransaksi == "DP")
                    {
                        clone.KasMasuk = t.JumlahBayar;
                        clone.StatusTransaksi = "DP";
                    }
                    else
                    {
                        clone.KasMasuk = t.TotalHarga;
                        clone.StatusTransaksi = "Lunas";
                    }
                    result.Add(clone);
                }

                // 2. Check Pelunasan portion
                if (t.TanggalLunas != null && t.TanggalLunas.Value.Date == tanggal.Date)
                {
                    if (t.Tanggal.Date != t.TanggalLunas.Value.Date || t.JumlahDP > 0)
                    {
                        var clone = CloneTransaksi(t);
                        decimal pelunasan = t.TotalHarga - t.JumlahDP;
                        if (pelunasan > 0)
                        {
                            clone.KasMasuk = pelunasan;
                            clone.StatusTransaksi = "Pelunasan";
                            clone.Tanggal = t.TanggalLunas.Value;
                            result.Add(clone);
                        }
                    }
                }
            }
            return result;
        }

        public List<Transaksi> GetBulanan(int bulan, int tahun)
        {
            var all = GetAllTransaksi();
            var result = new List<Transaksi>();
            foreach (var t in all)
            {
                // 1. Check DP/Initial portion
                if (t.Tanggal.Month == bulan && t.Tanggal.Year == tahun)
                {
                    var clone = CloneTransaksi(t);
                    if (t.JumlahDP > 0)
                    {
                        clone.KasMasuk = t.JumlahDP;
                        clone.StatusTransaksi = "DP";
                    }
                    else if (t.StatusTransaksi == "DP")
                    {
                        clone.KasMasuk = t.JumlahBayar;
                        clone.StatusTransaksi = "DP";
                    }
                    else
                    {
                        clone.KasMasuk = t.TotalHarga;
                        clone.StatusTransaksi = "Lunas";
                    }
                    result.Add(clone);
                }

                // 2. Check Pelunasan portion
                if (t.TanggalLunas != null && t.TanggalLunas.Value.Month == bulan && t.TanggalLunas.Value.Year == tahun)
                {
                    if (t.Tanggal.Date != t.TanggalLunas.Value.Date || t.JumlahDP > 0)
                    {
                        var clone = CloneTransaksi(t);
                        decimal pelunasan = t.TotalHarga - t.JumlahDP;
                        if (pelunasan > 0)
                        {
                            clone.KasMasuk = pelunasan;
                            clone.StatusTransaksi = "Pelunasan";
                            clone.Tanggal = t.TanggalLunas.Value;
                            result.Add(clone);
                        }
                    }
                }
            }
            return result;
        }

        public List<Transaksi> GetAllTransaksi()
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

        public List<Produk> GetStokProduk()
        {
            var list = new List<Produk>();
            using var conn = SQLiteConnectionHelper.GetConnection();
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT IdProduk, NamaProduk, Kategori, HargaJual, Stok FROM Produk ORDER BY IdProduk DESC";
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Produk
                {
                    IdProduk   = r.GetInt32(0),
                    NamaProduk = r.GetString(1),
                    Kategori   = r.GetString(2),
                    HargaJual  = Convert.ToDecimal(r[3]),
                    Stok       = r.GetInt32(4)
                });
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
