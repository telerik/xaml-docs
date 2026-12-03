using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramItemsShapeRaddiagramsFeaturesShapes : Window
    {
        public DiagramItemsShapeRaddiagramsFeaturesShapes()
        {
            this.InitializeComponent();
            // >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_3-cs
            RadDiagramShape shape = new RadDiagramShape();
            shape.Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.PredefinedShape);
            // << raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_3-cs
        }



        // >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_6-cs
        public class EmployeeViewModel
        {
            public string ImagePath { get; set; }
            public string JobPosition { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
        }

        void SetDataContext()
        {
            this.DataContext = new EmployeeViewModel()
            {
                ImagePath = "Images/NancyDavolio.jpg",
                FirstName = "Nancy",
                LastName = "Davolio",
                JobPosition = "President Marketing"
            };
        }

        // << raddiagram-diagram-items-shape-raddiagrams-features-shapes-block_6-cs
    }
}