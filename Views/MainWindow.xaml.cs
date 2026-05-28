using OptikRekajaya.Models;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace OptikRekajaya.Views
{
    public partial class MainWindow : Window
    {
        public static User CurrentUser { get; private set; } = null!;
        private Button? _activeNavBtn;

        public MainWindow(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            TxtRoleUser.Text = user.Role;

            // Hide admin-only menus for Kasir
            if (user.Role == "Kasir")
            {
                BtnProduk.Visibility = Visibility.Collapsed;
                BtnLaporan.Visibility = Visibility.Collapsed;
            }

            // Update date
            TxtTanggal.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("id-ID"));

            // Open dashboard
            NavigateTo("Dashboard", BtnDashboard);
        }

        private void Navigate_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string pageName)
                NavigateTo(pageName, btn);
        }

        private void NavigateTo(string pageName, Button? btn = null)
        {
            // Reset active button style
            if (_activeNavBtn != null)
                _activeNavBtn.Background = Brushes.Transparent;

            _activeNavBtn = btn;
            if (_activeNavBtn != null)
                _activeNavBtn.Background = (SolidColorBrush)Application.Current.FindResource("SidebarActiveBrush");

            Control? view = pageName switch
            {
                "Dashboard"   => new DashboardView(),
                "Transaksi"   => new TransaksiView(),
                "Produk"      => new ProdukView(),
                "TransaksiDP" => new TransaksiDPView(),
                "Laporan"     => new LaporanView(),
                _             => null
            };

            TxtPageTitle.Text = pageName switch
            {
                "Dashboard"   => "📊 Dashboard",
                "Transaksi"   => "🛒 Transaksi Penjualan",
                "Produk"      => "📦 Manajemen Produk",
                "TransaksiDP" => "💳 Transaksi DP / Belum Lunas",
                "Laporan"     => "📋 Laporan",
                _             => pageName
            };

            MainContent.Content = view;
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var res = MessageBox.Show("Yakin ingin keluar?", "Konfirmasi",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (res == MessageBoxResult.Yes)
            {
                new LoginWindow().Show();
                Close();
            }
        }
    }
}
