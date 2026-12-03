using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using System.Collections.Generic;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoCustomConnectors : Window
    {
        public HowtoCustomConnectors()
        {
            this.InitializeComponent();
        }
    }

    // >> raddiagram-howto-custom-connectors-example_1_creating_collection_with_custom_connectors-cs
    public class ConnectorProxy
    {
        public string Name { get; set; }
        public System.Windows.Point Position { get; set; }
    }
    public class Node : NodeViewModelBase
    {
        private ObservableCollection<ConnectorProxy> myConnectors = new ObservableCollection<ConnectorProxy>();

        public Node()
        {
            //Add connectors.
            this.MyConnectors.Add(new ConnectorProxy() { Name = "FirstConnector", Position = new Point(0, 0.3) });
            this.MyConnectors.Add(new ConnectorProxy() { Name = "SecondConnector", Position = new Point(1, 0.3) });
            this.MyConnectors.Add(new ConnectorProxy() { Name = "ThirdConnector", Position = new Point(0.5, 0.8) });
        }

        public ObservableCollection<ConnectorProxy> MyConnectors
        {
            get
            {
                return this.myConnectors;
            }
        }
    }
    public class LinkNode : LinkViewModelBase<NodeViewModelBase>
    {
    }
    public class MyGraphSource : ObservableGraphSourceBase<Node, LinkNode>
    {
        public MyGraphSource()
        {
            Node shape1 = new Node() { Content = "Shape1", Position = new Point(80, 120) };
            this.AddNode(shape1);
        }
    }
    // << raddiagram-howto-custom-connectors-example_1_creating_collection_with_custom_connectors-cs

    // >> raddiagram-howto-custom-connectors-example_2_creating_attached_property-cs
    public static class AttachedProperties
    {
        public static IEnumerable<ConnectorProxy> GetConnectors(DependencyObject obj)
        {
            return (IEnumerable<ConnectorProxy>)obj.GetValue(ConnectorsProperty);
        }

        public static void SetConnectors(DependencyObject obj, IEnumerable<ConnectorProxy> value)
        {
            obj.SetValue(ConnectorsProperty, value);
        }

        public static readonly DependencyProperty ConnectorsProperty =
            DependencyProperty.RegisterAttached("Connectors", typeof(IEnumerable<ConnectorProxy>), typeof(AttachedProperties), new PropertyMetadata(null, OnConnectorsChanged));

        private static void OnConnectorsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var shape = d as RadDiagramShape;
            // You can also check if the collection is INotifyCollectionChanged if you want to change the connectors runtime.
            // var connectors = e.NewValue as INotifyCollectionChanged
            var connectors = e.NewValue as ObservableCollection<ConnectorProxy>;
            if (shape != null && connectors != null)
            {
                foreach (var item in connectors)
                {
                    //Note: the item.Name should be a valid x:Name
                    shape.Connectors.Add(new RadDiagramConnector() { Name = item.Name, Offset = item.Position });
                }
            }
        }
    }
    // << raddiagram-howto-custom-connectors-example_2_creating_attached_property-cs



}