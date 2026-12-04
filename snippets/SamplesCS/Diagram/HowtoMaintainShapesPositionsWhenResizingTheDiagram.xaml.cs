using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoMaintainShapesPositionsWhenResizingTheDiagram : Window
    {
        public HowtoMaintainShapesPositionsWhenResizingTheDiagram()
        {
            this.InitializeComponent();
        }
        RadDiagram radDiagram;

        // >> raddiagram-howto-maintain-shapes-positions-when-resizing-the-diagram-block_1-cs
        private void RadDiagram_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.PreviousSize != null && e.PreviousSize.Width != 0 && e.PreviousSize.Height != 0)
            {
                double deltaX = (e.NewSize.Width / e.PreviousSize.Width);
                double deltaY = (e.NewSize.Height / e.PreviousSize.Height);

                this.radDiagram.Shapes.ToList().ForEach(x =>
                    {
                        x.Position = new Point(x.Position.X * deltaX, x.Position.Y * deltaY);
                        x.Width = x.Width * deltaX;
                        x.Height = x.Height * deltaY;
                    });
            }
        }
        // << raddiagram-howto-maintain-shapes-positions-when-resizing-the-diagram-block_1-cs
    }
}