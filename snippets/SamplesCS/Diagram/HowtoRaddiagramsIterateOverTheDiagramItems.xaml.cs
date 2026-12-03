using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;
using System.Linq;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoRaddiagramsIterateOverTheDiagramItems : Window
    {
        RadDiagram xDiagram;
        RadDiagram diagram;
        RadDiagramShape shape;
        public HowtoRaddiagramsIterateOverTheDiagramItems()
        {
            this.InitializeComponent();
            // >> raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_2-cs       
            xDiagram.GetOutgoingConnectionsForShape(shape);
            xDiagram.GetIncomingConnectionsForShape(shape);
            // << raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_2-cs

            // >> raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_1-cs
            this.diagram.Shapes.ToList().ForEach(x =>
            {
                //your custom logic goes here
                (x as RadDiagramShape).Content = "Shape";
            });
            // << raddiagram-howto-raddiagrams-iterate-over-the-diagram-items-block_1-cs
        }

    }
}