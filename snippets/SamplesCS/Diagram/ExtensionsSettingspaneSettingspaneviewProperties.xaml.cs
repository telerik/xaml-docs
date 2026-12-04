using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ExtensionsSettingspaneSettingspaneviewProperties : Window
    {
        public ExtensionsSettingspaneSettingspaneviewProperties()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-extensions-settingspane-settingspaneview-properties-example_1_creating_viewmodels-cs
        public class Model : NodeViewModelBase
        {
            public Model()
            {
                Visibility = Visibility.Collapsed;
            }
            public Visibility Visibility { get; set; }
        }

        public class Link : LinkViewModelBase<NodeViewModelBase>
        {
        }

        public class DiagramGraphSource : ObservableGraphSourceBase<NodeViewModelBase, Link>
        {
            public DiagramGraphSource()
            {
                Model shape1 = new Model() { Content = "Shape1", Position = new Point(100, 100), Visibility = Visibility.Visible };
                Model shape2 = new Model() { Content = "Shape2", Position = new Point(300, 100) };

                this.AddNode(shape1);
                this.AddNode(shape2);
            }
        }
        // << raddiagram-extensions-settingspane-settingspaneview-properties-example_1_creating_viewmodels-cs

        // >> raddiagram-extensions-settingspane-settingspaneview-properties-example_3_setting_graphsource_property-cs
        public void SetGraphSource()
        {
            this.diagram.GraphSource = new DiagramGraphSource();
        }
        // << raddiagram-extensions-settingspane-settingspaneview-properties-example_3_setting_graphsource_property-cs

        


    }
}