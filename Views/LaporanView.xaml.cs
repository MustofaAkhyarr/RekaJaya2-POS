using OptikRekajaya.Services;
using OptikRekajaya.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClosedXML.Excel;
using Microsoft.Win32;
using System.Windows.Documents;
using System.Windows.Media;

namespace OptikRekajaya.Views
{
    public partial class LaporanView : UserControl
    {
        private readonly LaporanService    _laporan    = new();
        private readonly TransaksiService  _transaksi  = new();
        private List<Transaksi> _semuaTransaksi = new();

        public LaporanView()
        {
            InitializeComponent();
            InitComboBoxBulan();
            LoadAllData();
        }

        private void InitComboBoxBulan()
        {
            var bulanNames = new[] {
                "Januari","Februari","Maret","April","Mei","Juni",
                "Juli","Agustus","September","Oktober","November","Desember"
            };
            foreach (var b in bulanNames) CmbBulan.Items.Add(b);
            CmbBulan.SelectedIndex = DateTime.Now.Month - 1;
            TxtTahun.Text = DateTime.Now.Year.ToString();
        }

        private void LoadAllData()
        {
            // Tab Harian — today by default
            var harian = _laporan.GetHarian(DateTime.Today);
            GridHarian.ItemsSource = harian;
            TxtTotalHarian.Text = "Rp " + harian.Sum(x => x.KasMasuk).ToString("N0");

            // Tab Semua Transaksi
            _semuaTransaksi = _laporan.GetAllTransaksi();
            GridSemua.ItemsSource = _semuaTransaksi;

            // Tab Transaksi DP
            GridLaporanDP.ItemsSource = _semuaTransaksi
                .Where(t => !string.IsNullOrWhiteSpace(t.NoHP) && 
                            !string.IsNullOrWhiteSpace(t.NamaPelanggan) && 
                            !t.NamaPelanggan.Equals("Umum", StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Tab Belum Lunas
            GridBelumLunas.ItemsSource = _transaksi.GetTransaksiBelumLunas();
        }

        private void BtnLaporanHarian_Click(object sender, RoutedEventArgs e)
        {
            if (DpHarian.SelectedDate == null) return;
            var harian = _laporan.GetHarian(DpHarian.SelectedDate.Value);
            
            if (CmbMetodeHarian.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Semua")
            {
                harian = harian.Where(t => t.MetodePembayaran == selected.Content.ToString()).ToList();
            }

            GridHarian.ItemsSource = harian;
            TxtTotalHarian.Text = "Rp " + harian.Sum(x => x.KasMasuk).ToString("N0");
        }

        private void BtnLaporanBulanan_Click(object sender, RoutedEventArgs e)
        {
            if (CmbBulan.SelectedIndex < 0) return;
            if (!int.TryParse(TxtTahun.Text, out var tahun)) { MessageBox.Show("Tahun tidak valid"); return; }
            var bulan    = CmbBulan.SelectedIndex + 1;
            var bulanan  = _laporan.GetBulanan(bulan, tahun);
            
            if (CmbMetodeBulanan.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Semua")
            {
                bulanan = bulanan.Where(t => t.MetodePembayaran == selected.Content.ToString()).ToList();
            }

            GridBulanan.ItemsSource = bulanan;
            TxtTotalBulanan.Text = "Rp " + bulanan.Sum(x => x.KasMasuk).ToString("N0");
        }

        private void TxtSearchSemua_TextChanged(object sender, TextChangedEventArgs e)
        {
            FilterSemuaTransaksi();
        }

        private void CmbMetodeSemua_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterSemuaTransaksi();
        }

        private void FilterSemuaTransaksi()
        {
            if (GridSemua == null) return;
            
            var keyword = TxtSearchSemua?.Text?.Trim().ToLower() ?? "";
            var filtered = _semuaTransaksi.AsEnumerable();

            if (!string.IsNullOrEmpty(keyword))
            {
                filtered = filtered.Where(t =>
                    $"trx-{t.IdTransaksi:D6}".Contains(keyword) ||
                    (t.NamaPelanggan != null && t.NamaPelanggan.ToLower().Contains(keyword)) ||
                    (t.NoHP != null && t.NoHP.ToLower().Contains(keyword)) ||
                    (t.MetodePembayaran != null && t.MetodePembayaran.ToLower().Contains(keyword))
                );
            }

            if (CmbMetodeSemua?.SelectedItem is ComboBoxItem selected && selected.Content.ToString() != "Semua")
            {
                filtered = filtered.Where(t => t.MetodePembayaran == selected.Content.ToString());
            }

            GridSemua.ItemsSource = filtered.ToList();
        }

        private void BtnCetakStruk_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is Transaksi trx)
            {
                var details = _transaksi.GetDetailByTransaksi(trx.IdTransaksi);
                var receipt = new ReceiptWindow(trx, details);
                receipt.Owner = Window.GetWindow(this);
                receipt.ShowDialog();
            }
        }

        private void BtnCetakHarian_Click(object sender, RoutedEventArgs e)
        {
            if (GridHarian.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                CetakLaporan($"Laporan Harian - {DpHarian.SelectedDate:dd MMM yyyy}", data);
            else
                MessageBox.Show("Tidak ada data untuk dicetak.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnExportHarian_Click(object sender, RoutedEventArgs e)
        {
            if (GridHarian.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                ExportExcel("Laporan_Harian", data);
            else
                MessageBox.Show("Tidak ada data untuk diexport.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnCetakBulanan_Click(object sender, RoutedEventArgs e)
        {
            if (GridBulanan.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                CetakLaporan($"Laporan Bulanan - {CmbBulan.Text} {TxtTahun.Text}", data);
            else
                MessageBox.Show("Tidak ada data untuk dicetak.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnExportBulanan_Click(object sender, RoutedEventArgs e)
        {
            if (GridBulanan.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                ExportExcel("Laporan_Bulanan", data);
            else
                MessageBox.Show("Tidak ada data untuk diexport.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnCetakSemua_Click(object sender, RoutedEventArgs e)
        {
            if (GridSemua.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                CetakLaporan("Laporan Semua Transaksi", data);
            else
                MessageBox.Show("Tidak ada data untuk dicetak.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnExportSemua_Click(object sender, RoutedEventArgs e)
        {
            if (GridSemua.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                ExportExcel("Laporan_Semua_Transaksi", data);
            else
                MessageBox.Show("Tidak ada data untuk diexport.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnCetakBelumLunas_Click(object sender, RoutedEventArgs e)
        {
            if (GridBelumLunas.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                CetakLaporan("Laporan Transaksi Belum Lunas", data);
            else
                MessageBox.Show("Tidak ada data untuk dicetak.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void BtnExportBelumLunas_Click(object sender, RoutedEventArgs e)
        {
            if (GridBelumLunas.ItemsSource is IEnumerable<Transaksi> data && data.Any())
                ExportExcel("Laporan_Belum_Lunas", data);
            else
                MessageBox.Show("Tidak ada data untuk diexport.", "Perhatian", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void CetakLaporan(string judul, IEnumerable<Transaksi> data)
        {
            FlowDocument doc = new FlowDocument
            {
                PagePadding = new Thickness(50),
                PageWidth = 1122,
                PageHeight = 793,
                ColumnWidth = double.PositiveInfinity,
                Background = Brushes.White,
                FontFamily = new FontFamily("Poppins")
            };

            Paragraph title = new Paragraph(new Run(judul))
            {
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            };
            doc.Blocks.Add(title);

            Table table = new Table { CellSpacing = 0, BorderThickness = new Thickness(1), BorderBrush = Brushes.Black };
            table.Columns.Add(new TableColumn { Width = new GridLength(110) }); // No
            table.Columns.Add(new TableColumn { Width = new GridLength(150) }); // Tanggal
            table.Columns.Add(new TableColumn { Width = new GridLength(200) }); // Pelanggan
            table.Columns.Add(new TableColumn { Width = new GridLength(100) }); // Metode
            table.Columns.Add(new TableColumn { Width = new GridLength(120) }); // Total
            table.Columns.Add(new TableColumn { Width = new GridLength(110) }); // Bayar
            table.Columns.Add(new TableColumn { Width = new GridLength(110) }); // Sisa
            table.Columns.Add(new TableColumn { Width = new GridLength(100) }); // Status

            TableRowGroup headerGroup = new TableRowGroup();
            TableRow headerRow = new TableRow { Background = Brushes.LightGray, FontWeight = FontWeights.Bold };
            bool isKasMasukReport = judul.Contains("Harian") || judul.Contains("Bulanan");
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("No. Transaksi"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Tanggal"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Pelanggan"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Metode"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run(isKasMasukReport ? "Kas Masuk" : "Total"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black, TextAlignment = TextAlignment.Right });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Bayar"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black, TextAlignment = TextAlignment.Right });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Sisa"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black, TextAlignment = TextAlignment.Right });
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run("Status"))) { Padding = new Thickness(5), BorderThickness = new Thickness(0,0,0,1), BorderBrush = Brushes.Black, TextAlignment = TextAlignment.Center });
            headerGroup.Rows.Add(headerRow);
            table.RowGroups.Add(headerGroup);

            TableRowGroup dataGroup = new TableRowGroup();
            foreach (var t in data)
            {
                TableRow row = new TableRow();
                Thickness cellBorder = new Thickness(0, 0, 0, 1);
                Brush cellBrush = Brushes.LightGray;

                row.Cells.Add(new TableCell(new Paragraph(new Run($"TRX-{t.IdTransaksi:D6}"))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(t.TanggalFormatted))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(t.NamaPelanggan))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(t.MetodePembayaran))) { Padding = new Thickness(5), BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(isKasMasukReport ? t.KasMasukFormatted : t.TotalHargaFormatted))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(t.JumlahBayarFormatted))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(t.SisaPembayaranFormatted))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, BorderThickness = cellBorder, BorderBrush = cellBrush });
                row.Cells.Add(new TableCell(new Paragraph(new Run(t.StatusTransaksi))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Center, BorderThickness = cellBorder, BorderBrush = cellBrush });
                dataGroup.Rows.Add(row);
            }

            // Footer row for summary
            decimal totalKasMasuk = isKasMasukReport ? data.Sum(x => x.KasMasuk) : data.Sum(x => x.TotalHarga);
            decimal totalSisaBayar = data.Sum(x => x.SisaPembayaran);

            TableRow footerRow = new TableRow { FontWeight = FontWeights.Bold };
            Thickness footerBorder = new Thickness(0, 0, 0, 2);
            Brush footerBrush = Brushes.Black;

            footerRow.Cells.Add(new TableCell(new Paragraph(new Run("Total Kas Masuk"))) { Padding = new Thickness(5), ColumnSpan = 2, BorderThickness = footerBorder, BorderBrush = footerBrush });
            footerRow.Cells.Add(new TableCell(new Paragraph(new Run($"Rp {totalKasMasuk:N0}"))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, ColumnSpan = 2, BorderThickness = footerBorder, BorderBrush = footerBrush });
            footerRow.Cells.Add(new TableCell(new Paragraph(new Run("Total Sisa Bayar"))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, ColumnSpan = 2, BorderThickness = footerBorder, BorderBrush = footerBrush });
            footerRow.Cells.Add(new TableCell(new Paragraph(new Run($"Rp {totalSisaBayar:N0}"))) { Padding = new Thickness(5), TextAlignment = TextAlignment.Right, ColumnSpan = 2, BorderThickness = footerBorder, BorderBrush = footerBrush });
            dataGroup.Rows.Add(footerRow);

            table.RowGroups.Add(dataGroup);
            doc.Blocks.Add(table);

            PrintPreviewWindow preview = new PrintPreviewWindow(doc);
            preview.ShowDialog();
        }

        private void ExportExcel(string fileNamePrefix, IEnumerable<Transaksi> data)
        {
            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    FileName = $"{fileNamePrefix}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (sfd.ShowDialog() == true)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Laporan");

                        bool isKasMasukReport = fileNamePrefix.Contains("Harian") || fileNamePrefix.Contains("Bulanan");
                        worksheet.Cell(1, 1).Value = "No. Transaksi";
                        worksheet.Cell(1, 2).Value = "Tanggal";
                        worksheet.Cell(1, 3).Value = "Pelanggan";
                        worksheet.Cell(1, 4).Value = "Metode";
                        worksheet.Cell(1, 5).Value = isKasMasukReport ? "Kas Masuk" : "Total Harga";
                        worksheet.Cell(1, 6).Value = "Jumlah Bayar";
                        worksheet.Cell(1, 7).Value = "Sisa";
                        worksheet.Cell(1, 8).Value = "Status";

                        var headerRange = worksheet.Range("A1:H1");
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        int row = 2;
                        foreach (var t in data)
                        {
                            worksheet.Cell(row, 1).Value = $"TRX-{t.IdTransaksi:D6}";
                            worksheet.Cell(row, 2).Value = t.TanggalFormatted;
                            worksheet.Cell(row, 3).Value = t.NamaPelanggan;
                            worksheet.Cell(row, 4).Value = t.MetodePembayaran;
                            worksheet.Cell(row, 5).Value = isKasMasukReport ? t.KasMasuk : t.TotalHarga;
                            worksheet.Cell(row, 5).Style.NumberFormat.Format = "#,##0";
                            worksheet.Cell(row, 6).Value = t.JumlahBayar;
                            worksheet.Cell(row, 6).Style.NumberFormat.Format = "#,##0";
                            worksheet.Cell(row, 7).Value = t.SisaPembayaran;
                            worksheet.Cell(row, 7).Style.NumberFormat.Format = "#,##0";
                            worksheet.Cell(row, 8).Value = t.StatusTransaksi;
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
