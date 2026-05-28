using OptikRekajaya.Models;
using OptikRekajaya.Services;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace OptikRekajaya.Views
{
    public partial class ProdukDialog : Window
    {
        private readonly ProdukService _service = new();
        private readonly Produk? _editProduk;

        public ProdukDialog(Produk? produk)
        {
            InitializeComponent();
            _editProduk = produk;

            if (produk != null)
            {
                TxtTitle.Text     = "Edit Produk";
                TxtNama.Text      = produk.NamaProduk;
                TxtHarga.Text     = produk.HargaJual.ToString("N0");
                TxtStok.Text      = produk.Stok.ToString();

                // Select kategori
                foreach (ComboBoxItem item in CmbKategori.Items)
                    if (item.Content.ToString() == produk.Kategori) { CmbKategori.SelectedItem = item; break; }
            }
            else
            {
                TxtTitle.Text = "Tambah Produk";
            }
        }

        private void BtnSimpan_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNama.Text))
            { MessageBox.Show("Nama produk tidak boleh kosong."); return; }

            if (!decimal.TryParse(TxtHarga.Text.Replace(",", ""), out var harga) || harga < 0)
            { MessageBox.Show("Harga tidak valid."); return; }

            if (!int.TryParse(TxtStok.Text, out var stok) || stok < 0)
            { MessageBox.Show("Stok tidak valid."); return; }

            var kategori = (CmbKategori.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Frame";

            if (_editProduk != null)
            {
                _editProduk.NamaProduk = TxtNama.Text.Trim();
                _editProduk.Kategori   = kategori;
                _editProduk.HargaJual  = harga;
                _editProduk.Stok       = stok;
                _service.Update(_editProduk);
            }
            else
            {
                _service.Add(new Produk
                {
                    NamaProduk = TxtNama.Text.Trim(),
                    Kategori   = kategori,
                    HargaJual  = harga,
                    Stok       = stok
                });
            }

            DialogResult = true;
        }

        private void BtnBatal_Click(object sender, RoutedEventArgs e) => DialogResult = false;

        private void NumericOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9]+$");
        }

        private void Currency_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(e.Text, "^[0-9,]+$");
        }

        private void TxtHarga_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox tb)
            {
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
}
