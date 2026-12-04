Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.Diagrams.Extensions.ViewModels
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramItemsFeaturesContainerShapes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-diagram-items-features-container-shapes-example_4_populate_container_shape_with_items_in_code_behind-vb
            Me.containerShape.Items.Add(New RadDiagramShape() With {
                .Content = "Shape 1"
            })
            ' << raddiagram-diagram-items-features-container-shapes-example_4_populate_container_shape_with_items_in_code_behind-vb
        End Sub


        ' >> raddiagram-diagram-items-features-container-shapes-example_5_create_viewmodel_which_will_hold_custom_collection_of_business_objects-vb
        Public Class MainViewModel
            Public Property Nodes As ObservableCollection(Of NodeViewModelBase)

            Public Sub New()
                Nodes = New ObservableCollection(Of NodeViewModelBase)()
                For i = 1 To 5
                    Nodes.Add(New NodeViewModelBase() With {
    .Content = String.Format("Shape {0}", i),
    .Position = New Point(i * 20, i * 45)
})
                Next
            End Sub
        End Class

        Public Sub SetDataContext()
            Me.xDiagram.DataContext = New MainViewModel()
        End Sub

        ' << raddiagram-diagram-items-features-container-shapes-example_5_create_viewmodel_which_will_hold_custom_collection_of_business_objects-vb

        ' >> raddiagram-diagram-items-features-container-shapes-example_overriding_event_handlers-vb
        Public Class CustomShape
            Inherits RadDiagramContainerShape
            Protected Overrides Sub OnDragEnter(args As DragItemsEventArgs)
                MyBase.OnDragEnter(args)
            End Sub
            Protected Overrides Sub OnDragLeave(args As DragItemsEventArgs)
                MyBase.OnDragLeave(args)
            End Sub
            Protected Overrides Sub OnDrop(args As DragItemsEventArgs)
                MyBase.OnDrop(args)
            End Sub
        End Class
        ' << raddiagram-diagram-items-features-container-shapes-example_overriding_event_handlers-vb
    End Class
End Namespace
