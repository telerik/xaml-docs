using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class StylesAndTemplatesStylingShapesWithGraphsource : Window
    {
        public StylesAndTemplatesStylingShapesWithGraphsource()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_1_creating_the_viewmodels-cs
        public class ContainerModel : ContainerNodeViewModelBase<object>
        {
        }
        public class Model : NodeViewModelBase
        {
        }
        public class Link : LinkViewModelBase<NodeViewModelBase>
        {
        }
        public class MyGraphSource : ObservableGraphSourceBase<NodeViewModelBase, Link>
        {
            public MyGraphSource()
            {
                ContainerModel containerModel = new ContainerModel() { Content = "Container Model", Position = new Point(250, 100) };
                Model model = new Model()
                {
                    Content = "Custom Model",
                    Position = new Point(250, 100),
                };
                containerModel.AddItem(model);
                this.AddNode(containerModel);
            }
        }
        // << raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_1_creating_the_viewmodels-cs

        // >> raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_3_setting_graphsource_property-cs
        public void MainWindow()
        {
            InitializeComponent();
            this.diagram.GraphSource = new MyGraphSource();
        }
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as RadButton;
            switch (button.Content)
            {
                case "Pointer Tool":
                    this.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PointerTool;
                    break;
                case "Path Tool":
                    this.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PathTool;
                    break;
                case "Pencil Tool":
                    this.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PencilTool;
                    break;
                case "Text Tool":
                    this.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.TextTool;
                    break;
                case "Connector Tool":
                    diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.ConnectorTool;
                    break;
                default:
                    break;
            }
        }
        // << raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_3_setting_graphsource_property-cs


    }
    // >> raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_4_creating_a_custom_styleselector-cs
    public class ShapeStyleSelector : StyleSelector
    {
        public Style ContainerStyle { get; set; }
        public Style ShapeStyle { get; set; }
        public Style TextToolShape { get; set; }
        public override Style SelectStyle(object item, DependencyObject container)
        {
            if (container is RadDiagramContainerShape)
            {
                return ContainerStyle;
            }

            if (container is RadDiagramShape)
            {
                return ShapeStyle;
            }

            if (container is RadDiagramTextShape)
            {
                return TextToolShape;
            }
            return base.SelectStyle(item, container);
        }
    }
    // << raddiagram-styles-and-templates-styling-shapes-with-graphsource-example_4_creating_a_custom_styleselector-cs
}