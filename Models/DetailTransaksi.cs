namespace OptikRekajaya.Models
{
    public class DetailTransaksi
    {
        public int IdDetail { get; set; }
        public int IdTransaksi { get; set; }
        public int IdProduk { get; set; }
        public int Qty { get; set; }
        public decimal Harga { get; set; }
        public decimal Subtotal { get; set; }

        // Navigasi / join data
        public string NamaProduk { get; set; } = "";
        public string KodeItem => $"PRD{IdProduk:D4}";

        public string HargaFormatted => Harga.ToString("N0");
        public string SubtotalFormatted => Subtotal.ToString("N0");
    }
}
