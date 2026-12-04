using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using System;
using Telerik.Windows.Diagrams.Core;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Linq;
using Telerik.Windows.Controls.Diagrams.Extensions;
using System.Windows.Input;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoHowtoExcludeShapesFromSerialization : Window
    {
        public HowtoHowtoExcludeShapesFromSerialization()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-howto-howto-exclude-shapes-from-serialization-example_1_creating_view_models-cs
        public class Node : NodeViewModelBase
        {
            public bool IsStatic { get; set; }
            public Guid Id { get; set; }
        }
        public class Link : LinkViewModelBase<NodeViewModelBase>
        {
        }
        public class MyGraphSource : SerializableGraphSourceBase<Node, Link>
        {
            public MyGraphSource()
            {
                Node saveShape = new Node() { Content = "Shape 1", Position = new System.Windows.Point(122, 122) };
                Node notSaveShape = new Node() { Content = "Shape 2", Position = new System.Windows.Point(500, 100), IsStatic = true };
                this.AddNode(saveShape);
                this.AddNode(notSaveShape);
            }

            public override string GetNodeUniqueId(Node node)
            {
                return node.Id.ToString();
            }

            public override void SerializeNode(Node node, Telerik.Windows.Diagrams.Core.SerializationInfo info)
            {
                base.SerializeNode(node, info);
                info["Content"] = node.Content;
                info["IsStatic"] = node.IsStatic;
            }

            public override Node DeserializeNode(Telerik.Windows.Diagrams.Core.IShape shape, Telerik.Windows.Diagrams.Core.SerializationInfo info)
            {
                base.DeserializeNode(shape, info);
                if (info["Content"] != null)
                {
                    return new Node()
                    {
                        Content = info["Content"].ToString(),
                        IsStatic = info["IsStatic"].ToString() == "true" ? true : false
                    };
                }
                return null;
            }
        }
        // << raddiagram-howto-howto-exclude-shapes-from-serialization-example_1_creating_view_models-cs

        // >> raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_creating_custom_serializationservice-cs
        public class CustomSerializationService : SerializationService
        {
            public CustomSerializationService(IGraphInternal graph) : base(graph) { }

            public override XElement SerializeShapes(IEnumerable<IShape> shapes)
            {
                var filteredShapes = shapes.Where(x =>
                        x is RadDiagramShape &&
                        (x as RadDiagramShape).DataContext is Node &&
                        ((x as RadDiagramShape).DataContext as Node).IsStatic == false);

                return base.SerializeShapes(filteredShapes);
            }
        }
        // << raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_creating_custom_serializationservice-cs


        public partial class MainWindow : Window
        {
            RadDiagram diagram;
            // >> raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_register_the_custom_serializationservice-cs
            private FileManager fileManager;
            public MainWindow()
            {
                this.diagram.GraphSource = new MyGraphSource();
                this.fileManager = new FileManager(this.diagram);
                this.diagram.ServiceLocator.Register<ISerializationService>(new CustomSerializationService(this.diagram));
            }

            static MainWindow()
            {
                var saveBinding = new CommandBinding(DiagramCommands.Save, ExecuteSave);
                var openBinding = new CommandBinding(DiagramCommands.Open, ExecuteOpen);

                CommandManager.RegisterClassCommandBinding(typeof(MainWindow), saveBinding);
                CommandManager.RegisterClassCommandBinding(typeof(MainWindow), openBinding);
            }

            private static void ExecuteOpen(object sender, ExecutedRoutedEventArgs e)
            {
                var owner = sender as MainWindow;
                if (owner != null)
                {
                    owner.diagram.Clear();
                    owner.fileManager.LoadFromFile();
                }
            }

            private static void ExecuteSave(object sender, ExecutedRoutedEventArgs e)
            {
                var owner = sender as MainWindow;
                if (owner != null)
                {
                    owner.fileManager.SaveToFile();
                }
            }
            // << raddiagram-howto-howto-exclude-shapes-from-serialization-example_2_register_the_custom_serializationservice-cs
        }
    }
}