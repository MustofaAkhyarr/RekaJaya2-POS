using OptikRekajaya.Services;
using System;
using System.Windows.Controls;

namespace OptikRekajaya.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly LaporanService _laporan = new();
        private readonly ProdukService  _produk  = new();

        public DashboardView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var stats = _laporan.GetDashboardStats();

            TxtGreeting.Text     = $"Selamat Datang, {MainWindow.CurrentUser.Username}!";

            TxtTotalPenjualan.Text  = "Rp " + stats.TotalFormatted;
            TxtJumlahTransaksi.Text = stats.JumlahTransaksiHariIni.ToString();
            TxtJumlahDP.Text        = stats.JumlahTransaksiDP.ToString();
            TxtStokMenipis.Text     = stats.JumlahProdukMenipis.ToString();

            GridStokMenipis.ItemsSource = _produk.GetStokMenipis();
        }
    }
}
