using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Diagrams.Core;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using System.Windows.Input;
using System;
using System.Globalization;
using Telerik.Windows.Controls.Diagrams;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class FeaturesRaddiagramsSerialization : Window
    {
        public FeaturesRaddiagramsSerialization()
        {
            this.InitializeComponent();
            // >> raddiagram-features-raddiagrams-serialization-registering_the_type_of_custom_raddiagramshape-cs
            DiagramConstants.AllowedSerializationTypes.Add(typeof(MyCustomShape));
            // << raddiagram-features-raddiagrams-serialization-registering_the_type_of_custom_raddiagramshape-cs

            // >> raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_without_public_key_token-cs
            DiagramConstants.SafeSerializationAssemblies.Add("CustomDiagramElements", string.Empty);
            // << raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_without_public_key_token-cs

            // >> raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_with_public_key_token-cs
            DiagramConstants.SafeSerializationAssemblies.Add("CustomDiagramElements", "customdiagramelements-public-key-token-here");
            // << raddiagram-features-raddiagrams-serialization-registring_an_assembly_that_contains_the_custom_elements_types_with_public_key_token-cs
        }

        // >> raddiagram-features-raddiagrams-serialization-save_load_logic-cs
        private string diagramXMLString;

        public void MainWindow()
        {
            StyleManager.ApplicationTheme = new Windows8Theme();
            InitializeComponent();
        }

        private void CommandBinding_Executed_Save(object sender, ExecutedRoutedEventArgs e)
        {
            diagramXMLString = this.diagram.Save();
        }

        private void CommandBinding_Executed_Open(object sender, ExecutedRoutedEventArgs e)
        {
            if (diagramXMLString != null)
            {
                this.diagram.Load(diagramXMLString);
            }
        }

        private void CommandBinding_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = this.diagram.Items.Count > 0;
        }
        // << raddiagram-features-raddiagrams-serialization-save_load_logic-cs
        class WrapperClass1213
        {
            RadDiagram diagram;
            string diagramXMLString;
            // >> raddiagram-features-raddiagrams-serialization-save_load_diagram_viewport-cs
            private double savedZoomFactor;
            Point savedDiagramPosition;
            private void CommandBinding_Executed_Save(object sender, ExecutedRoutedEventArgs e)
            {
                savedZoomFactor = this.diagram.Zoom;
                savedDiagramPosition = this.diagram.Viewport.TopLeft;
                diagramXMLString = this.diagram.Save();
            }

            private void CommandBinding_Executed_Open(object sender, ExecutedRoutedEventArgs e)
            {
                if (diagramXMLString != null)
                {
                    this.diagram.Load(diagramXMLString);
                    this.diagram.BringIntoView(savedDiagramPosition, savedZoomFactor);
                }
            }
            // << raddiagram-features-raddiagrams-serialization-save_load_diagram_viewport-cs
        }


        // >> raddiagram-features-raddiagrams-serialization-handling_the_shapeserialized_and_shapedeserialized_events-cs
        void diagram_ShapeDeserialized(object sender, ShapeSerializationRoutedEventArgs e)
        {
            // load the saved property
            (e.Shape as RadDiagramShape).Opacity = Convert.ToDouble(e.SerializationInfo["Opacity"], CultureInfo.InvariantCulture);
        }

        void diagram_ShapeSerialized(object sender, ShapeSerializationRoutedEventArgs e)
        {
            // save custom or other property
            e.SerializationInfo["Opacity"] = (e.Shape as RadDiagramShape).Opacity.ToInvariant();
        }
        // << raddiagram-features-raddiagrams-serialization-handling_the_shapeserialized_and_shapedeserialized_events-cs

        // >> raddiagram-features-raddiagrams-serialization-handling_the_metadataserialized_event-cs
        private void OnMetadataSerialized(object sender, DiagramSerializationRoutedEventArgs e)
        {
            RadDiagram diagram = (RadDiagram)sender;
            e.SerializationInfo["Opacity"] = diagram.Opacity.ToInvariant();
        }
        // << raddiagram-features-raddiagrams-serialization-handling_the_metadataserialized_event-cs

        // >> raddiagram-features-raddiagrams-serialization-handling_the_metadatadeserialized_event-cs
        private void OnMetadataDeserialized(object sender, Telerik.Windows.Controls.Diagrams.DiagramSerializationRoutedEventArgs e)
        {
            RadDiagram diagram = (RadDiagram)sender;
            diagram.Opacity = Convert.ToDouble(e.SerializationInfo["Opacity"], CultureInfo.InvariantCulture);
        }
        // << raddiagram-features-raddiagrams-serialization-handling_the_metadatadeserialized_event-cs

        class CustomGraphSource
        {
            public CustomGraphSource() { }

            virtual public void SerializeNode(NodeViewModelBase node, SerializationInfo info)
            {
                // Custom serialization logic
            }
            virtual public NodeViewModelBase DeserializeNode(IShape shape, SerializationInfo info)
            {
                // Custom deserialization logic
                return null;
            }
        }
        class MyShape2 : CustomGraphSource
        {
            // >> raddiagram-features-raddiagrams-serialization-serializenode_override-cs
            public override void SerializeNode(NodeViewModelBase node, SerializationInfo info)
            {
                var position = info["Position"];
                info["Position"] = null;
                info["MyPosition"] = position;
                base.SerializeNode(node, info);
            }
            // << raddiagram-features-raddiagrams-serialization-serializenode_override-cs

            // >> raddiagram-features-raddiagrams-serialization-deserializenode_override-cs
            public override NodeViewModelBase DeserializeNode(IShape shape, Telerik.Windows.Diagrams.Core.SerializationInfo info)
            {
                var node = base.DeserializeNode(shape, info);
                if (info["MyPosition"] != null)
                {
                    var position = Utils.ToPoint(info["MyPosition"].ToString());
                    node.Position = position.Value;
                }
                return node;
            }
            // << raddiagram-features-raddiagrams-serialization-deserializenode_override-cs
        }


        // >> raddiagram-features-raddiagrams-serialization-extending_the_raddiagram_control_and_overriding_the_deserialize_method-cs
        public class CustomDiagram : RadDiagram
        {
            public override void Deserialize(SerializationInfo info)
            {
                info[SerializationConstants.BackgroundGridLineStroke] = null;

                base.Deserialize(info);
            }
        }
        // << raddiagram-features-raddiagrams-serialization-extending_the_raddiagram_control_and_overriding_the_deserialize_method-cs

        class MyCustomShape : RadDiagramShape
        {
            public string CustomProperty { get; set; }
        }
    }
}