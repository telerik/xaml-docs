using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramItemsShapeRaddiagramsFeaturesShapesPredefinedShapes : Window
    {
        RadDiagramShape diagramShape;
        public DiagramItemsShapeRaddiagramsFeaturesShapesPredefinedShapes()
        {
            this.InitializeComponent();
            // >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-predefined-shapes-create_a_geometry_in_code_behind-cs
            Geometry arrowGeometry = ShapeFactory.GetShapeGeometry(ArrowShapeType.Arrow1);
            diagramShape.Geometry = arrowGeometry;
            // << raddiagram-diagram-items-shape-raddiagrams-features-shapes-predefined-shapes-create_a_geometry_in_code_behind-cs
        }


    }
}