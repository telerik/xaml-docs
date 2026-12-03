using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using Telerik.Windows.Diagrams.Core;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoRaddiagramsSerializeDataboundDiagram : Window
    {
        public HowtoRaddiagramsSerializeDataboundDiagram()
        {
            this.InitializeComponent();
        }
        class WrapperClass2323
        {
            // >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_1-cs
            public interface ISerializableGraphSource : IObservableGraphSource
            {
                void SerializeNode(object model, SerializationInfo info);
                void SerializeLink(ILink link, SerializationInfo info);

                object DeserializeNode(IShape shape, SerializationInfo info);
                ILink DeserializeLink(IConnection connection, SerializationInfo info);
            }
            // << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_1-cs

            // >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_2-cs

            public abstract class SerializableGraphSourceBase<TNode, TLink> : ObservableGraphSourceBase<TNode, TLink>,
                                                                              ISerializableGraphSource where TLink : ILink
            {
                public ILink DeserializeLink(IConnection connection, SerializationInfo info)
                {
                    throw new System.NotImplementedException();
                }

                public object DeserializeNode(IShape shape, SerializationInfo info)
                {
                    throw new System.NotImplementedException();
                }

                public abstract string GetNodeUniqueId(TNode node);

                public void SerializeLink(ILink link, SerializationInfo info)
                {
                    throw new System.NotImplementedException();
                }

                public void SerializeNode(object model, SerializationInfo info)
                {
                    throw new System.NotImplementedException();
                }
            }

            // << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_2-cs
        }


        // >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_3-cs
        public class OrgItem : HierarchicalNodeViewModel
        {
            public OrgItem()
            {
            }

            public OrgItem(string title)
            {
                this.Title = title;
            }

            private string title;
            public string Title
            {
                get { return this.title; }
                set
                {
                    if (this.title != value)
                    {
                        this.title = value;
                        this.OnPropertyChanged("Title");
                    }
                }
            }

            public string Id { get; set; }
        }

        public class OrgLink : LinkViewModelBase<OrgItem>
        {
            public OrgLink()
            {
            }

            public OrgLink(OrgItem source, OrgItem target)
                : base(source, target)
            {
            }

            public string Id { get; set; }
        }
        // << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_3-cs

        // >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_4-cs
        public class GraphSource : SerializableGraphSourceBase<OrgItem, OrgLink>
        {
            public override string GetNodeUniqueId(OrgItem node)
            {
                return node.Id;
            }

            public override void SerializeNode(OrgItem node, Telerik.Windows.Diagrams.Core.SerializationInfo info)
            {
                base.SerializeNode(node, info);
                info["Title"] = node.Title;
            }

            public override OrgItem DeserializeNode(Telerik.Windows.Diagrams.Core.IShape shape, Telerik.Windows.Diagrams.Core.SerializationInfo info)
            {
                base.DeserializeNode(shape, info);
                if (info["Title"] != null)
                {
                    return new OrgItem(info["Title"].ToString());
                }
                return null;
            }
        }
        // << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_4-cs

        // >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_6-cs        
        private void BindGraphSource()
        {
            int uniqueIdCounter = 0;
            GraphSource source = new GraphSource();
            OrgItem rootItem = new OrgItem() { Title = "CEO", Position = new Point(200, 20), Id = (uniqueIdCounter++).ToString() };
            source.AddNode(rootItem);

            OrgItem unitOne = new OrgItem() { Title = "Unit Manager USA", Position = new Point(100, 100), Id = (uniqueIdCounter++).ToString() };
            source.AddNode(unitOne);
            source.AddLink(new OrgLink(rootItem, unitOne) { Id = (uniqueIdCounter++).ToString() });

            OrgItem unitTwo = new OrgItem() { Title = "Unit Manager Europe", Position = new Point(300, 100), Id = (uniqueIdCounter++).ToString() };
            source.AddNode(unitTwo);
            source.AddLink(new OrgLink(rootItem, unitTwo) { Id = (uniqueIdCounter++).ToString() });

            this.xDiagram.GraphSource = source;
        }
        // << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_6-cs

        // >> raddiagram-howto-raddiagrams-serialize-databound-diagram-block_7-cs
        private string diagramXMLString;
        private void CommandBinding_Executed_Save(object sender, ExecutedRoutedEventArgs e)
        {
            diagramXMLString = this.xDiagram.Save();
        }

        private void CommandBinding_Executed_Open(object sender, ExecutedRoutedEventArgs e)
        {
            if (diagramXMLString != null)
            {
                this.xDiagram.Load(diagramXMLString);
            }
        }

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.xDiagram.Items.Count > 0;
        }
        // << raddiagram-howto-raddiagrams-serialize-databound-diagram-block_7-cs
    }
}