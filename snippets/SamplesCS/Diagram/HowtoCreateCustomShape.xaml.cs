using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoCreateCustomShape : Window
    {
        public HowtoCreateCustomShape()
        {
            this.InitializeComponent();
        }
        class WrapperClass23232
        {
            // >> raddiagram-howto-create-custom-shape-block_1-cs
            public class CustomShape : Control
            {
                static CustomShape()
                {
                    DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomShape), new FrameworkPropertyMetadata(typeof(CustomShape)));
                }
            }
            // << raddiagram-howto-create-custom-shape-block_1-cs
        }





        // >> raddiagram-howto-create-custom-shape-block_6-cs
        public class CustomDiagram : RadDiagram
        {
            protected override bool IsItemItsOwnShapeContainerOverride(object item)
            {
                return item is CustomShape;
            }

            protected override Telerik.Windows.Diagrams.Core.IShape GetShapeContainerForItemOverride(object item)
            {
                return new CustomShape();
            }
        }
        // << raddiagram-howto-create-custom-shape-block_6-cs
    }
    // >> raddiagram-howto-create-custom-shape-block_3-cs
    public class CustomShape : Telerik.Windows.Controls.Diagrams.RadDiagramShapeBase
    {

    }
    // << raddiagram-howto-create-custom-shape-block_3-cs
}