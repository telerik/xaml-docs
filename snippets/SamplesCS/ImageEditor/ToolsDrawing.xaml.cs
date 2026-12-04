using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Media.Imaging.Tools;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class ToolsDrawing : Window
    {
        public ToolsDrawing()
        {
            this.InitializeComponent();

            // >> radimageeditor-tools-drawing-example_2_customize_drawtool-cs
            DrawTool drawTool = new DrawTool();
            drawTool.DefaultBrushColor = Colors.Blue;
            drawTool.DefaultBrushSize = 5;
            // << radimageeditor-tools-drawing-example_2_customize_drawtool-cs
        }

    }
}