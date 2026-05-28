using OptikRekajaya.Models;
using OptikRekajaya.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace OptikRekajaya.Views
{
    public class CartItem : DetailTransaksi
    {
        public int No { get; set; }
    }

    public partial class TransaksiView : UserControl
    {
        private readonly ProdukService    _produkService    = new();
        private readonly TransaksiService _transaksiService = new();
        private readonly ObservableCollection<CartItem> _cart = new();

        public TransaksiView()
        {
            InitializeComponent();
            GridKeranjang.ItemsSource = _cart;
            TxtInfoKasir.Text         = MainWindow.CurrentUser.Username;
            TxtInfoTanggal.Text       = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            _cart.CollectionChanged  += (_, _) => RefreshTotal();
        }

        // ── SEARCH ──────────────────────────────────────────────────────────

        private void TxtSearchProduk_TextChanged(object sender, TextChangedEventArgs e)
        {
            var kw = TxtSearchProduk.Text.Trim();
            if (kw.Length < 1) { PopupProduk.IsOpen = false; return; }

            var results = _produkService.Search(kw);
            ListSearchProduk.ItemsSource = results;
            PopupProduk.IsOpen = results.Count > 0;
        }

        private void ListSearchProduk_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListSearchProduk.SelectedItem is not Produk p) return;
            PopupProduk.IsOpen = false;
            TxtSearchProduk.Text = "";

            var existing = _cart.FirstOrDefault(c => c.IdProduk == p.IdProduk);
            if (existing != null)
            {
                existing.Qty++;
                existing.Subtotal = existing.Harga * existing.Qty;
                GridKeranjang.Items.Refresh();
                RefreshTotal();
            }
            else
            {
                _cart.Add(new CartItem
                {
                    No         = _cart.Count + 1,
                    IdProduk   = p.IdProduk,
                    NamaProduk = p.NamaProduk,
                    Qty        = 1,
                    Harga      = p.HargaJual,
                    Subtotal   = p.HargaJual
                });
            }
        }

        // ── CART LOGIC ──────────────────────────────────────────────────────

        private void BtnPlusQty_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is CartItem item)
            {
                item.Qty++;
                item.Subtotal = item.Harga * item.Qty;
                GridKeranjang.Items.Refresh();
                RefreshTotal();
            }
        }

        private void BtnMinQty_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is CartItem item)
            {
                if (item.Qty > 1)
                {
                    item.Qty--;
                    item.Subtotal = item.Harga * item.Qty;
                    GridKeranjang.Items.Refresh();
                    RefreshTotal();
                }
                else
                {
                    // If Qty goes to 0, ask to remove or just remove
                    BtnHapusItem_Click(sender, e);
                }
            }
        }

        private void BtnHapusItem_Click(object sender, RoutedEventArgs e)
        {
            var item = GridKeranjang.SelectedItem as CartItem ?? (sender as FrameworkElement)?.DataContext as CartItem;
            if (item != null)
            {
                _cart.Remove(item);
                RenumberCart();
                RefreshTotal();
            }
        }

        private void BtnKosongkan_Click(object sender, RoutedEventArgs e)
        {
            _cart.Clear();
            RefreshTotal();
        }

        private void RenumberCart()
        {
            for (int i = 0; i < _cart.Count; i++) _cart[i].No = i + 1;
            GridKeranjang.Items.Refresh();
        }

        private decimal GetTotal() => _cart.Sum(c => c.Subtotal);

        private void RefreshTotal()
        {
            var total = GetTotal();
            TxtTotal.Text = "Rp " + total.ToString("N0");
            TxtMinDP.Text = $"Minimal DP (40%) = Rp {(total * 0.4m):N0}";
            TxtJumlahBayar_TextChanged(null!, null!);
            TxtJumlahDP_TextChanged(null!, null!);
        }

        // ── PAYMENT ─────────────────────────────────────────────────────────

        private void StatusBayar_Changed(object sender, RoutedEventArgs e)
        {
            if (PanelLunas == null) return;
            if (RbLunas.IsChecked == true)
            {
                PanelLunas.Visibility = Visibility.Visible;
                PanelDP.Visibility    = Visibility.Collapsed;
            }
            else
            {
                PanelLunas.Visibility = Visibility.Collapsed;
                PanelDP.Visibility    = Visibility.Visible;
                RefreshTotal();
            }
        }

        private void TxtJumlahBayar_TextChanged(object sender, TextChangedEventArgs e)
        {
            FormatCurrency(TxtJumlahBayar);
            if (TxtKembalian == null) return;
            decimal.TryParse(TxtJumlahBayar?.Text.Replace(",", ""), out var bayar);
            var kembalian = bayar - GetTotal();
            TxtKembalian.Text = "Rp " + (kembalian >= 0 ? kembalian : 0m).ToString("N0");
            TxtKembalian.Foreground = kembalian >= 0
                ? (SolidColorBrush)Application.Current.FindResource("SuccessBrush")
                : (SolidColorBrush)Application.Current.FindResource("DangerBrush");
        }

        private void TxtJumlahDP_TextChanged(object sender, TextChangedEventArgs e)
        {
            FormatCurrency(TxtJumlahDP);
            if (TxtSisaDP == null) return;
            decimal.TryParse(TxtJumlahDP?.Text.Replace(",", ""), out var dp);
            var sisa = GetTotal() - dp;
            
            TxtSisaDP.Text = "Rp " + sisa.ToString("N0");
            if (sisa < 0)
            {
                TxtSisaDP.Foreground = (SolidColorBrush)Application.Current.FindResource("DangerBrush");
            }
            else
            {
                TxtSisaDP.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E67E22"));
            }
        }


        // ── BAYAR ────────────────────────────────────────────────────────────

        private void BtnBayar_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong!", "Perhatian",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var total = GetTotal();

            // Validate stock
            foreach (var item in _cart)
            {
                var produk = _produkService.GetById(item.IdProduk);
                if (produk == null || produk.Stok < item.Qty)
                {
                    MessageBox.Show($"Stok tidak mencukupi untuk produk: {item.NamaProduk}\n" +
                                    $"Stok tersedia: {produk?.Stok ?? 0}", "Stok Tidak Cukup",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            Transaksi trx;
            decimal bayar = 0;
            decimal dp = 0;

            if (RbLunas.IsChecked == true)
            {
                // Lunas
                if (!decimal.TryParse(TxtJumlahBayar.Text.Replace(",", ""), out bayar) || bayar < total)
                {
                    MessageBox.Show("Jumlah bayar kurang dari total harga!", "Perhatian",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                trx = new Transaksi
                {
                    Tanggal          = DateTime.Now,
                    TotalHarga       = total,
                    MetodePembayaran = RbCash.IsChecked == true ? "Cash" : "Qris",
                    JumlahBayar      = bayar,
                    SisaPembayaran   = 0,
                    StatusTransaksi  = "Lunas",
                    NamaPelanggan    = "Umum",
                    NoHP             = "",
                    UkuranR          = string.IsNullOrWhiteSpace(TxtResepR.Text) ? "-" : TxtResepR.Text.Trim(),
                    UkuranL          = string.IsNullOrWhiteSpace(TxtResepL.Text) ? "-" : TxtResepL.Text.Trim()
                };
            }
            else
            {
                // DP
                var nama = TxtNamaPelanggan.Text.Trim();
                var hp   = TxtNoHP.Text.Trim();

                if (string.IsNullOrWhiteSpace(nama))
                { MessageBox.Show("Nama pelanggan wajib diisi untuk transaksi DP.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                if (string.IsNullOrWhiteSpace(hp))
                { MessageBox.Show("No. HP wajib diisi untuk transaksi DP.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

                if (!decimal.TryParse(TxtJumlahDP.Text.Replace(",", ""), out dp))
                { MessageBox.Show("Jumlah DP tidak valid.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning); return; }

                var minDP = total * 0.4m;
                if (dp < minDP)
                {
                    MessageBox.Show($"DP minimal adalah 40% dari total harga.\nMinimal DP: Rp {minDP:N0}",
                        "Validasi DP", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dp > total)
                {
                    MessageBox.Show("Jumlah DP tidak boleh melebihi total harga transaksi.\nJika pembayaran penuh, silakan ubah status pembayaran ke Lunas.",
                        "Validasi DP", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                trx = new Transaksi
                {
                    Tanggal          = DateTime.Now,
                    TotalHarga       = total,
                    MetodePembayaran = RbCash.IsChecked == true ? "Cash" : "Qris",
                    JumlahBayar      = dp,
                    SisaPembayaran   = total - dp,
                    JumlahDP         = dp,
                    StatusTransaksi  = "DP",
                    NamaPelanggan    = nama,
                    NoHP             = hp,
                    UkuranR          = string.IsNullOrWhiteSpace(TxtResepR.Text) ? "-" : TxtResepR.Text.Trim(),
                    UkuranL          = string.IsNullOrWhiteSpace(TxtResepL.Text) ? "-" : TxtResepL.Text.Trim()
                };
            }

            // Tampilkan Konfirmasi Detail Transaksi
            var confirmDlg = new ConfirmTransaksiWindow(trx, _cart);
            confirmDlg.Owner = Window.GetWindow(this);
            if (confirmDlg.ShowDialog() != true)
            {
                return;
            }

            // Simpan Transaksi
            var id = _transaksiService.SimpanTransaksi(trx, _cart.Cast<DetailTransaksi>().ToList());
            trx.IdTransaksi = id;

            if (RbLunas.IsChecked == true)
            {
                var kembalian = bayar - total;
                MessageBox.Show(
                    $"✅ Transaksi berhasil!\n\nTotal   : Rp {total:N0}\n" +
                    $"Bayar   : Rp {bayar:N0}\nKembalian: Rp {kembalian:N0}\n\nNo. Transaksi: TRX-{id:D6}",
                    "Pembayaran Lunas", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(
                    $"✅ Transaksi DP berhasil!\n\nTotal   : Rp {total:N0}\n" +
                    $"DP Dibayar: Rp {dp:N0}\nSisa    : Rp {(total - dp):N0}\n\nNo. Transaksi: TRX-{id:D6}",
                    "Pembayaran DP", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // Tampilkan Struk
            var receipt = new ReceiptWindow(trx, _cart.Cast<DetailTransaksi>().ToList());
            receipt.Owner = Window.GetWindow(this);
            receipt.ShowDialog();

            // Reset
            _cart.Clear();
            TxtJumlahBayar.Text  = "";
            TxtJumlahDP.Text     = "";
            TxtNamaPelanggan.Text = "";
            TxtNoHP.Text         = "";
            TxtResepR.Text       = "";
            TxtResepL.Text       = "";
            TxtInfoTanggal.Text  = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            RefreshTotal();
        }

        // ── VALIDATION ───────────────────────────────────────────────────────

        private void Resep_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                string currentText = textBox.Text;
                string prospectiveText = currentText.Remove(textBox.SelectionStart, textBox.SelectionLength)
                                                    .Insert(textBox.SelectionStart, e.Text);

                e.Handled = !Regex.IsMatch(prospectiveText, "^[+\\-][0-9]?$");
            }
            else
            {
                e.Handled = true;
            }
        }

        private void NumericOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void Currency_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9,]+$");
        }

        private void FormatCurrency(TextBox tb)
        {
            if (tb == null) return;
            string raw = tb.Text.Replace(",", "");
            if (string.IsNullOrEmpty(raw)) 
            {
                if (tb.Text != "") tb.Text = "";
                return;
            }

            if (decimal.TryParse(raw, out decimal val))
            {
                string formatted = val.ToString("N0");
                if (tb.Text != formatted)
                {
                    int caret = tb.SelectionStart;
                    int lengthBefore = tb.Text.Length;
                    tb.Text = formatted;
                    int lengthAfter = tb.Text.Length;
                    tb.SelectionStart = caret + (lengthAfter - lengthBefore);
                    if (tb.SelectionStart < 0) tb.SelectionStart = 0;
                }
            }
        }
    }
}
