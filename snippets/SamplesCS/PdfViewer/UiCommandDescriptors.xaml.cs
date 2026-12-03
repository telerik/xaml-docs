using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Commands;
using Telerik.Windows.Documents.Commands.Descriptors;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class UiCommandDescriptors : Window
    {
        public UiCommandDescriptors()
        {
            this.InitializeComponent();
        }

        // >> radpdfviewer-ui-command-descriptors-block_1-cs
        public class FitToWidthCommand : FixedDocumentViewerCommandBase
        {
            private const double PageMargin = 20;

            public FitToWidthCommand(FixedDocumentViewerBase fixedDocumentViewerBase)
                : base(fixedDocumentViewerBase)
            {
            }

            public override void Execute(object parameter)
            {
                double width = this.Viewer.ActualWidth - 2 * PageMargin;
                double pageWidth = this.Viewer.CurrentPage.Size.Width;
                this.Viewer.ScaleFactor = width / pageWidth;
            }
        }
        // << radpdfviewer-ui-command-descriptors-block_1-cs

        // >> radpdfviewer-ui-command-descriptors-block_3-cs
        public class CustomCommandDescriptors : DefaultCommandDescriptors
        {
            private readonly CommandDescriptor fitToWidthCommandDescriptor;

            public CommandDescriptor FitToWidthCommandDescriptor
            {
                get
                {
                    return this.fitToWidthCommandDescriptor;
                }
            }

            public CustomCommandDescriptors(FixedDocumentViewerBase fixedDocumentViewerBase)
                : base(fixedDocumentViewerBase)
            {
                this.fitToWidthCommandDescriptor = new CommandDescriptor(new FitToWidthCommand(fixedDocumentViewerBase));
            }
        }
        // << radpdfviewer-ui-command-descriptors-block_3-cs

        private RadPdfViewer viewer;
        private CustomCommandDescriptors customCommandDescriptors;

        void test5()
        {
            // >> radpdfviewer-ui-command-descriptors-block_5-cs
            this.customCommandDescriptors = new CustomCommandDescriptors(this.viewer);
            // << radpdfviewer-ui-command-descriptors-block_5-cs
        }


    }
}