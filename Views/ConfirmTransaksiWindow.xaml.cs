using OptikRekajaya.Models;
using System.Collections.Generic;
using System.Windows;

namespace OptikRekajaya.Views
{
    public partial class ConfirmTransaksiWindow : Window
    {
        public ConfirmTransaksiWindow(Transaksi trx, IEnumerable<CartItem> items)
        {
            InitializeComponent();
            
            GridDetail.ItemsSource = items;

            // Customer Info
            TxtPelanggan.Text = trx.NamaPelanggan;
            TxtNoHP.Text = string.IsNullOrEmpty(trx.NoHP) ? "-" : trx.NoHP;
            TxtResep.Text = $"R: {trx.UkuranR} | L: {trx.UkuranL}";

            // Payment Details
            TxtMetode.Text = trx.MetodePembayaran;
            TxtTotal.Text = $"Rp {trx.TotalHarga:N0}";

            if (trx.StatusTransaksi == "Lunas")
            {
                LblBayar.Text = "Uang Bayar:";
                TxtBayar.Text = $"Rp {trx.JumlahBayar:N0}";
                
                LblSisaKembali.Text = "Kembalian:";
                decimal kembalian = trx.JumlahBayar - trx.TotalHarga;
                TxtSisaKembali.Text = $"Rp {kembalian:N0}";
                TxtSisaKembali.Foreground = (System.Windows.Media.SolidColorBrush)Application.Current.FindResource("SuccessBrush");
            }
            else
            {
                LblBayar.Text = "DP Dibayar:";
                TxtBayar.Text = $"Rp {trx.JumlahBayar:N0}";
                
                LblSisaKembali.Text = "Sisa Pembayaran:";
                TxtSisaKembali.Text = $"Rp {trx.SisaPembayaran:N0}";
                TxtSisaKembali.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#E67E22"));
            }
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void BtnProses_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
