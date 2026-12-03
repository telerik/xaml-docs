using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramItemsShapeRaddiagramsFeaturesShapesConnectors : Window
    {
        public DiagramItemsShapeRaddiagramsFeaturesShapesConnectors()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-connectors-example_1_undo_custom_connectors-cs
        public class CustomConnector : RadDiagramConnector, ICloneable
        {
            object ICloneable.Clone()
            {
                CustomConnector diagramConnector = new CustomConnector();
                diagramConnector.Name = this.Name;
                diagramConnector.Offset = this.Offset;
                return diagramConnector;
            }
        }
        // << raddiagram-diagram-items-shape-raddiagrams-features-shapes-connectors-example_1_undo_custom_connectors-cs
    }
}