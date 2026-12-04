using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.Diagrams.Extensions.ViewModels;
using System;
using Telerik.Windows.Diagrams.Core;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class DiagramItemsFeaturesContainerShapes : Window
    {
        public DiagramItemsFeaturesContainerShapes()
        {
            this.InitializeComponent();
            // >> raddiagram-diagram-items-features-container-shapes-example_4_populate_container_shape_with_items_in_code_behind-cs
            containerShape.Items.Add(new RadDiagramShape() { Content = "Shape 1" });
            // << raddiagram-diagram-items-features-container-shapes-example_4_populate_container_shape_with_items_in_code_behind-cs
        }


        // >> raddiagram-diagram-items-features-container-shapes-example_5_create_viewmodel_which_will_hold_custom_collection_of_business_objects-cs
        public class MainViewModel
        {
            public ObservableCollection<NodeViewModelBase> Nodes { get; set; }

            public MainViewModel()
            {
                this.Nodes = new ObservableCollection<NodeViewModelBase>();
                for (int i = 1; i < 6; i++)
                {
                    this.Nodes.Add(new NodeViewModelBase()
                    {
                        Content = String.Format("Shape {0}", i),
                        Position = new Point(i * 20, i * 45)
                    });
                }
            }
        }

        public void SetDataContext()
        {
            this.xDiagram.DataContext = new MainViewModel();
        }

        // << raddiagram-diagram-items-features-container-shapes-example_5_create_viewmodel_which_will_hold_custom_collection_of_business_objects-cs

        // >> raddiagram-diagram-items-features-container-shapes-example_overriding_event_handlers-cs
        public class CustomShape : RadDiagramContainerShape
        {
            protected override void OnDragEnter(DragItemsEventArgs args)
            {
                base.OnDragEnter(args);
            }
            protected override void OnDragLeave(DragItemsEventArgs args)
            {
                base.OnDragLeave(args);
            }
            protected override void OnDrop(DragItemsEventArgs args)
            {
                base.OnDrop(args);
            }
        }
        // << raddiagram-diagram-items-features-container-shapes-example_overriding_event_handlers-cs
    }
}