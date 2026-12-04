using System.IO;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class SaveAs : Window
    {
        RadPdfViewer pdfViewer;
        public SaveAs()
        {
            this.InitializeComponent();
            // >> radpdfviewer-save-as-block_2-cs

            this.pdfViewer.CommandDescriptors.SaveAsCommandDescriptor.Command.Execute(null);
            // << radpdfviewer-save-as-block_2-cs

            // >> radpdfviewer-save-as-block_3-cs

            this.pdfViewer.Save(new FileStream("Sample.pdf", FileMode.CreateNew));
            // << radpdfviewer-save-as-block_3-cs
        }



    }
}