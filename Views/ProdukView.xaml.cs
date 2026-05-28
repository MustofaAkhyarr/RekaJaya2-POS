using ClosedXML.Excel;
using Microsoft.Win32;
using OptikRekajaya.Models;
using OptikRekajaya.Services;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace OptikRekajaya.Views
{
    public partial class ProdukView : UserControl
    {
        private readonly ProdukService _service = new();

        public ProdukView()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData(string keyword = "")
        {
            GridProduk.ItemsSource = string.IsNullOrWhiteSpace(keyword)
                ? _service.GetAll()
                : _service.Search(keyword);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
            => LoadData(TxtSearch.Text);

        private void BtnTambah_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new ProdukDialog(null);
            if (dlg.ShowDialog() == true) LoadData();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (GridProduk.SelectedItem is not Produk selected)
            {
                MessageBox.Show("Pilih produk yang ingin diedit.", "Perhatian",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dlg = new ProdukDialog(selected);
            if (dlg.ShowDialog() == true) LoadData();
        }

        private void BtnHapus_Click(object sender, RoutedEventArgs e)
        {
            if (GridProduk.SelectedItem is not Produk selected)
            {
                MessageBox.Show("Pilih produk yang ingin dihapus.", "Perhatian",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var res = MessageBox.Show($"Hapus produk \"{selected.NamaProduk}\"?", "Konfirmasi",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (res == MessageBoxResult.Yes)
            {
                _service.Delete(selected.IdProduk);
                LoadData();
            }
        }

        private void BtnCetak_Click(object sender, RoutedEventArgs e)
        {
            var products = _service.GetAll().OrderBy(p => p.Stok).ToList();

            FlowDocument doc = new FlowDocument
            {
                PagePadding = new Thickness(50),
                PageWidth = 1122,  // A4 Landscape width
                PageHeight = 793,  // A4 Landscape height
                ColumnWidth = double.PositiveInfinity,
                Background = Brushes.White,
                FontFamily = new FontFamily("Poppins")
            };

            Paragraph title = new Paragraph(new Run("Laporan Stok Produk"))
            {
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            };
            doc.Blocks.Add(title);

            Table table = new Table { CellSpacing = 0, BorderThickness = new Thickness(1), BorderBrush = Brushes.Black };
            table.Columns.Add(new TableColumn { Width = new GridLength(150) }); // Kode
            table.Columns.Add(new TableColumn { Width = new GridLength(400) }); // Nama
            table.Columns.Add(new TableColumn { Width = new GridLength(180) }); // Kategori
            table.Columns.Add(new TableColumn { Width = new GridLength(180) }); // Harga
            table.Columns.Add(new TableColumn { Width = new GridLength(110) }); // Stok

            TableRowGroup headerGroup = new TableRowGroup();
            TableRow headerRow = new TableRow { Background = Brushes.LightGray, FontWeight = FontWeights.Bold };
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Kode"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Nama Produk"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Kategori"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Harga Jual"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black, TextAlignment = TextAlignment.Right });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Stok"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black, TextAlignment = TextAlignment.Center });
            headerGroup.Rows.Add(headerRow);
            table.RowGroups.Add(headerGroup);

            TableRowGroup dataGroup = new TableRowGroup();
            foreach (var p in products)
            {
                TableRow row = new TableRow();
                Thickness cellBorder = new Thickness(0, 0, 0, 1);
                Brush cellBrush = Brushes.LightGray;

                row.Cells.Add(new TableCell(new Paragraph(new Run(p.KodeItem))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(p.NamaProduk))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(p.Kategori))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(p.HargaFormatted))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(p.Stok.ToString()))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Center, BorderThickness = cellBorder, BorderBrush = cellBrush });
                dataGroup.Rows.Add(row);
            }
            table.RowGroups.Add(dataGroup);
            doc.Blocks.Add(table);

            PrintPreviewWindow preview = new PrintPreviewWindow(doc);
            preview.ShowDialog();
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var products = _service.GetAll().OrderBy(p => p.Stok).ToList();

                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"Data_Produk_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (sfd.ShowDialog() == true)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Data Produk");

                        worksheet.Cell(1, 1).Value = "Kode";
                        worksheet.Cell(1, 2).Value = "Nama Produk";
                        worksheet.Cell(1, 3).Value = "Kategori";
                        worksheet.Cell(1, 4).Value = "Harga Jual";
                        worksheet.Cell(1, 5).Value = "Stok";

                        var headerRange = worksheet.Range("A1:E1");
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        int row = 2;
                        foreach (var p in products)
                        {
                            worksheet.Cell(row, 1).Value = p.KodeItem;
                            worksheet.Cell(row, 2).Value = p.NamaProduk;
                            worksheet.Cell(row, 3).Value = p.Kategori;
                            worksheet.Cell(row, 4).Value = p.HargaJual;
                            worksheet.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
                            worksheet.Cell(row, 5).Value = p.Stok;
                            row++;
                        }

                        worksheet.Columns().AdjustToContents();
                        workbook.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Data berhasil diexport ke Excel.", "Informasi", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
