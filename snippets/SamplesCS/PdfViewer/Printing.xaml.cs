using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Fixed.Print;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class Printing : Window
    {
        RadPdfViewer pdfViewer;
        public Printing()
        {
            this.InitializeComponent();
            // >> radpdfviewer-printing-block_2-cs
            PrintSettings settings = new PrintSettings()
            {
                DocumentName = "My document",
                PageMargins = new Thickness(50),
                UseDefaultPrinter = true
            };

            this.pdfViewer.Print(settings);
            // << radpdfviewer-printing-block_2-cs
        }



    }
}