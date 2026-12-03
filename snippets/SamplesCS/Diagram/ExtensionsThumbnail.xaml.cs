using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams.Extensions;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ExtensionsThumbnail : Window
    {
        public ExtensionsThumbnail()
        {
            this.InitializeComponent();
            // >> raddiagram-extensions-thumbnail-block_2-cs
            RadDiagramThumbnail xDiagramThumbnail = new RadDiagramThumbnail() { Diagram = this.xDiagram };

            this.LayoutRoot.Children.Add(xDiagramThumbnail);
            // << raddiagram-extensions-thumbnail-block_2-cs
        }


    }
}