using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;
using System.Globalization;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class HowtoDragCustomToolboxitem : Window
    {
        public HowtoDragCustomToolboxitem()
        {
            this.InitializeComponent();
        }

        // >> raddiagram-howto-drag-custom-toolboxitem-block_2-cs
        public void ToolboxDragDropExample()
        {
            InitializeComponent();
            SerializationService.Default.ItemSerializing += Default_ItemSerializing;
        }

        void Default_ItemSerializing(object sender, SerializationEventArgs<IDiagramItem> e)
        {
            if (e.Entity is RadDiagramShape)
            {
                e.SerializationInfo["MyGeometry"] = (e.Entity as RadDiagramShape).Geometry.ToString(CultureInfo.InvariantCulture);
            }
        }
        // << raddiagram-howto-drag-custom-toolboxitem-block_2-cs
        class ClassWrapper32323
        {

            // >> raddiagram-howto-drag-custom-toolboxitem-block_4-cs
            private void RadDiagram_ShapeDeserialized(object sender, ShapeSerializationRoutedEventArgs e)
            {
                if (e.Shape as RadDiagramShape != null)
                {
                    (e.Shape as RadDiagramShape).Geometry = GeometryParser.GetGeometry(e.SerializationInfo["MyGeometry"].ToString());
                }
            }
            // << raddiagram-howto-drag-custom-toolboxitem-block_4-cs


        }
        class AnotherClass
        {
            class MyShape : RadDiagramShape
            {
                public string Header { get; set; }
            }
            // >> raddiagram-howto-drag-custom-toolboxitem-block_5-cs
            void Default_ItemSerializing(object sender, SerializationEventArgs<IDiagramItem> e)
            {
                if (e.Entity is RadDiagramShape)
                {
                    e.SerializationInfo["MyGeometry"] = (e.Entity as RadDiagramShape).Geometry.ToString(CultureInfo.InvariantCulture);
                    if ((e.Entity as RadDiagramShape).DataContext is MyShape)
                        e.SerializationInfo["DataContent"] = ((e.Entity as RadDiagramShape).DataContext as MyShape).Header;
                }
            }
            private void RadDiagram_ShapeDeserialized(object sender, ShapeSerializationRoutedEventArgs e)
            {
                if (e.Shape as RadDiagramShape != null)
                {
                    (e.Shape as RadDiagramShape).Geometry = GeometryParser.GetGeometry(e.SerializationInfo["MyGeometry"].ToString());
                    (e.Shape as RadDiagramShape).Content = e.SerializationInfo["DataContent"].ToString();
                }
            }
            // << raddiagram-howto-drag-custom-toolboxitem-block_5-cs
        }

        private void RadDiagram_ShapeDeserialized(object sender, ShapeSerializationRoutedEventArgs e)
        {

        }
    }
}