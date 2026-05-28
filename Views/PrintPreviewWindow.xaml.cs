using System;
using System.IO;
using System.IO.Packaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Xps;
using System.Windows.Xps.Packaging;

namespace OptikRekajaya.Views
{
    public partial class PrintPreviewWindow : Window
    {
        private Uri _documentUri;
        private Package _package;

        public PrintPreviewWindow(FlowDocument document)
        {
            InitializeComponent();
            
            // Convert FlowDocument to XPS to show paginated pages in DocumentViewer
            MemoryStream ms = new MemoryStream();
            _package = Package.Open(ms, FileMode.Create, FileAccess.ReadWrite);
            _documentUri = new Uri($"pack://InMemoryDocument_{Guid.NewGuid():N}.xps");
            PackageStore.AddPackage(_documentUri, _package);
            
            XpsDocument xpsDocument = new XpsDocument(_package, CompressionOption.SuperFast, _documentUri.AbsoluteUri);
            XpsDocumentWriter writer = XpsDocument.CreateXpsDocumentWriter(xpsDocument);
            writer.Write(((IDocumentPaginatorSource)document).DocumentPaginator);
            
            DocViewer.Document = xpsDocument.GetFixedDocumentSequence();
            
            this.Closed += PrintPreviewWindow_Closed;
        }

        private void PrintPreviewWindow_Closed(object? sender, EventArgs e)
        {
            PackageStore.RemovePackage(_documentUri);
            _package?.Close();
        }

        private void BtnPrint_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                printDialog.PrintDocument(((IDocumentPaginatorSource)DocViewer.Document).DocumentPaginator, "Cetak Produk");
            }
        }
    }
}
