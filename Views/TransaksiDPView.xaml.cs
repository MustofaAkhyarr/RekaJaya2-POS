using OptikRekajaya.Models;
using OptikRekajaya.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OptikRekajaya.Views
{
    public partial class TransaksiDPView : UserControl
    {
        private readonly TransaksiService _service = new();

        public TransaksiDPView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var list = _service.GetTransaksiBelumLunas();
            GridDP.ItemsSource = list;
            TxtCount.Text     = list.Count.ToString();
            TxtTotalSisa.Text = "Rp " + list.Sum(x => x.SisaPembayaran).ToString("N0");
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadData();

        private void BtnLunasi_Click(object sender, RoutedEventArgs e)
        {
            if (GridDP.SelectedItem is not Transaksi trx)
            {
                MessageBox.Show("Pilih transaksi yang ingin dilunasi.", "Perhatian",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dlg = new InputDialog(
                $"Pelanggan: {trx.NamaPelanggan}\n" +
                $"Total     : Rp {trx.TotalHarga:N0}\n" +
                $"Sisa      : Rp {trx.SisaPembayaran:N0}\n\n" +
                $"Masukkan jumlah pelunasan:",
                "Pelunasan Transaksi",
                trx.SisaPembayaran.ToString());
            dlg.Owner = Window.GetWindow(this);
            if (dlg.ShowDialog() != true) return;
            var input = dlg.ResultValue.Replace(",", "");

            if (string.IsNullOrWhiteSpace(input)) return;

            if (!decimal.TryParse(input, out var jumlah) || jumlah <= 0)
            {
                MessageBox.Show("Jumlah pelunasan tidak valid.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (jumlah < trx.SisaPembayaran)
            {
                MessageBox.Show(
                    $"Jumlah yang dimasukkan (Rp {jumlah:N0}) lebih kecil dari sisa pembayaran (Rp {trx.SisaPembayaran:N0}).\n" +
                    "Pelunasan tidak dapat diproses.", "Perhatian",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _service.LunaskanTransaksi(trx.IdTransaksi, jumlah);

            var kembalian = jumlah - trx.SisaPembayaran;
            var kembalianMsg = kembalian > 0 ? $"\nKembalian: Rp {kembalian:N0}" : "";

            MessageBox.Show($"✅ Transaksi TRX-{trx.IdTransaksi:D6} berhasil dilunasi!{kembalianMsg}",
                "Berhasil", MessageBoxButton.OK, MessageBoxImage.Information);

            // Tampilkan Struk
            // Update trx object for receipt
            trx.JumlahBayar += trx.SisaPembayaran; // Pay exactly the rest
            trx.SisaPembayaran = 0;
            trx.StatusTransaksi = "Lunas";
            var details = _service.GetDetailByTransaksi(trx.IdTransaksi);
            var receipt = new ReceiptWindow(trx, details);
            receipt.Owner = Window.GetWindow(this);
            receipt.ShowDialog();

            LoadData();
        }
        private void BtnCetak_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is Transaksi trx)
            {
                var details = _service.GetDetailByTransaksi(trx.IdTransaksi);
                var receipt = new ReceiptWindow(trx, details);
                receipt.Owner = Window.GetWindow(this);
                receipt.ShowDialog();
            }
        }
    }
}
