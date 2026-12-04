using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramToolsFeaturesDrawing : Window
    {
        public DiagramToolsFeaturesDrawing()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-diagram-tools-features-drawing-block_1-cs
        private void Button_Click_PathTool(object sender, RoutedEventArgs e)
        {
            this.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PathTool;
        }

        private void Button_Click_PencilTool(object sender, RoutedEventArgs e)
        {
            this.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PencilTool;
        }
        // << raddiagram-diagram-tools-features-drawing-block_1-cs
    }
}