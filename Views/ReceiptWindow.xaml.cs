using OptikRekajaya.Models;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OptikRekajaya.Views
{
    public partial class ReceiptWindow : Window
    {
        public ReceiptWindow(Transaksi trx, List<DetailTransaksi> details)
        {
            InitializeComponent();
            LoadData(trx, details);
        }

        private void LoadData(Transaksi trx, List<DetailTransaksi> details)
        {
            TxtNoTrx.Text = $"TRX-{trx.IdTransaksi:D6}";
            TxtTanggal.Text = trx.Tanggal.ToString("dd/MM/yyyy HH:mm");
            TxtKasir.Text = MainWindow.CurrentUser?.Username ?? "Admin";
            TxtStatus.Text = trx.StatusTransaksi.ToUpper();
            
            if (trx.StatusTransaksi == "Lunas")
                TxtStatus.Foreground = (SolidColorBrush)Application.Current.FindResource("SuccessBrush");
            else
                TxtStatus.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E67E22"));

            TxtPelanggan.Text = $"Pelanggan: {trx.NamaPelanggan}";
            if (!string.IsNullOrEmpty(trx.NoHP))
                TxtPelanggan.Text += $" ({trx.NoHP})";

            ItemsList.ItemsSource = details;

            // Prescription
            if (trx.UkuranR == "-" && trx.UkuranL == "-")
            {
                PanelPrescription.Visibility = Visibility.Collapsed;
            }
            else
            {
                PanelPrescription.Visibility = Visibility.Visible;
                TxtUkuranR.Text = $"Right: {trx.UkuranR}";
                TxtUkuranL.Text = $"Left: {trx.UkuranL}";
            }

            TxtTotal.Text = $"Rp {trx.TotalHarga:N0}";
            TxtBayar.Text = $"Rp {trx.JumlahBayar:N0}";
            TxtMetode.Text = $"Metode: {trx.MetodePembayaran}";

            if (trx.StatusTransaksi == "Lunas")
            {
                RowSisa.Visibility = Visibility.Collapsed;
                RowKembalian.Visibility = Visibility.Visible;
                decimal kembalian = trx.JumlahBayar - trx.TotalHarga;
                TxtKembalian.Text = $"Rp {(kembalian > 0 ? kembalian : 0):N0}";
            }
            else
            {
                RowKembalian.Visibility = Visibility.Collapsed;
                RowSisa.Visibility = Visibility.Visible;
                TxtSisa.Text = $"Rp {trx.SisaPembayaran:N0}";
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                PrintDialog printDlg = new PrintDialog();
                if (printDlg.ShowDialog() == true)
                {
                    // Scale the receipt to fit the paper width if needed
                    // For standard thermal printer (usually 280-300 units wide)
                    double margin = 10;
                    Size pageSize = new Size(printDlg.PrintableAreaWidth - margin * 2, ReceiptContent.ActualHeight);
                    ReceiptContent.Measure(pageSize);
                    ReceiptContent.Arrange(new Rect(new Point(margin, 0), pageSize));

                    printDlg.PrintVisual(ReceiptContent, "Struk Transaksi Aplikasi POS Optik Reka Jaya 2");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mencetak: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
