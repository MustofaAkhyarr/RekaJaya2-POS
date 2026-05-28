namespace OptikRekajaya.Models
{
    public class Produk
    {
        public int IdProduk { get; set; }
        public string NamaProduk { get; set; } = "";
        public string Kategori { get; set; } = "Frame"; // Frame, Lensa, Aksesoris
        public decimal HargaJual { get; set; }
        public int Stok { get; set; }

        public string KodeItem => $"PRD{IdProduk:D4}";
        public string HargaFormatted => HargaJual.ToString("N0");
        public string StokDisplay => Stok.ToString();
    }
}
