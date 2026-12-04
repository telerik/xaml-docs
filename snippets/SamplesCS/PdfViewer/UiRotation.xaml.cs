using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class UiRotation : Window
    {
        RadPdfViewer pdfViewer;
        public UiRotation()
        {
            this.InitializeComponent();
            // >> radpdfviewer-ui-rotation-block_2-cs
            this.pdfViewer.SetRotationAngle(RotationAngle.Degrees180);
            // << radpdfviewer-ui-rotation-block_2-cs

            // >> radpdfviewer-ui-rotation-block_3-cs
            RotationAngle currentAngle = this.pdfViewer.RotationAngle;
            // << radpdfviewer-ui-rotation-block_3-cs
        }



    }
}