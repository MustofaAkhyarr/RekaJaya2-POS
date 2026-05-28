using System;

namespace OptikRekajaya.Models
{
    public class Transaksi
    {
        public int IdTransaksi { get; set; }
        public DateTime Tanggal { get; set; } = DateTime.Now;
        public DateTime? TanggalLunas { get; set; }
        public decimal TotalHarga { get; set; }
        public string MetodePembayaran { get; set; } = "Lunas"; // Lunas / DP
        public decimal JumlahBayar { get; set; }
        public decimal SisaPembayaran { get; set; }
        public string StatusTransaksi { get; set; } = "Lunas"; // Lunas / DP / BelumLunas
        public string NamaPelanggan { get; set; } = "";
        public string NoHP { get; set; } = "";
        public string UkuranR { get; set; } = "-";
        public string UkuranL { get; set; } = "-";

        public string TanggalFormatted => Tanggal.ToString("dd/MM/yyyy HH:mm");
        public string TanggalLunasFormatted => TanggalLunas?.ToString("dd/MM/yyyy HH:mm") ?? "-";
        public string TotalHargaFormatted => TotalHarga.ToString("N0");
        public string JumlahBayarFormatted => JumlahBayar.ToString("N0");
        public string SisaPembayaranFormatted => SisaPembayaran.ToString("N0");
        public decimal JumlahDP { get; set; }
        public decimal KasMasuk { get; set; }
        public string KasMasukFormatted => KasMasuk.ToString("N0");
    }
}
