using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FixedDocumentViewersUI.Dialogs;
using Telerik.Windows.Documents.Fixed.UI.Dialogs;
using Telerik.Windows.Documents.Fixed.UI.Extensibility;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class UiFindDialog : Window
    {
        public UiFindDialog()
        {
            this.InitializeComponent();
            // >> radpdfviewer-ui-find-dialog-block_1-cs
            ExtensibilityManager.RegisterFindDialog(new FindDialog());
            // << radpdfviewer-ui-find-dialog-block_1-cs
        }



        // >> radpdfviewer-ui-find-dialog-block_3-cs
        public class CustomFindDialog : Window, IFindDialog
        {
            public void ShowDialog(FindDialogContext context)
            {
                // ...
            }
        }
        // << radpdfviewer-ui-find-dialog-block_3-cs

    }
}