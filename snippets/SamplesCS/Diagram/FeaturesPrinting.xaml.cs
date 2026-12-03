using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;
using Telerik.Windows.Controls.Diagrams.Extensions;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesPrinting : Window
    {
        private RadDiagram xDiagram;

        public FeaturesPrinting()
        {
            this.InitializeComponent();

            // >> raddiagram-features-printing-block_1-cs
            xDiagram.Print(new RadDiagramPrintSettings("My Diagramming Solution", new Thickness(22, 15, 22, 15)));
            // << raddiagram-features-printing-block_1-cs

            // >> raddiagram-features-printing-block_2-cs
            xDiagram.Print(new RadDiagramPrintSettings("My Diagramming Solution", new Thickness(22, 15, 22, 15), 300));
            // << raddiagram-features-printing-block_2-cs
        }


        // >> raddiagram-features-printing-block_4-cs
        private void Print(object sender, RoutedEventArgs e)
        {
            this.diagram.Print();
        }
        // << raddiagram-features-printing-block_4-cs

        // >> raddiagram-features-printing-block_8-cs
        private void OpenPrintPreview(object sender, RoutedEventArgs e)
        {
            var printPreviewWindow = new RadWindow();
            var printPreview = new RadDiagramPrintPreview { Diagram = this.diagram2 };
            printPreviewWindow.Content = printPreview;
            printPreviewWindow.ResizeMode = ResizeMode.NoResize;
            printPreviewWindow.Width = 800;
            printPreviewWindow.Height = 600;
            printPreviewWindow.ShowDialog();
        }
        // << raddiagram-features-printing-block_8-cs
    }
}