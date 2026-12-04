Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerInputEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-visualization-layer-input-events-block_2-vb
        Private Sub MapShapeVisualizationCreated(sender As Object, e As MapShapeOperationEventArgs)
            If e.Visualization IsNot Nothing Then
                ' Attach mouse events to the map shape visualization.
                AddHandler e.Visualization.MouseEnter, AddressOf Visualization_MouseEnter
                AddHandler e.Visualization.MouseLeave, AddressOf Visualization_MouseLeave
            End If
        End Sub

        Private Sub MapShapeVisualizationRemoved(sender As Object, e As MapShapeOperationEventArgs)
            If e.Visualization IsNot Nothing Then
                ' Detach mouse events to the map shape visualization.
                RemoveHandler e.Visualization.MouseEnter, AddressOf Visualization_MouseEnter
                RemoveHandler e.Visualization.MouseLeave, AddressOf Visualization_MouseLeave
            End If
        End Sub

        Private Sub Visualization_MouseEnter(sender As Object, e As MouseEventArgs)
            ' Highlight shape when mouse enter.
            Dim elt As FrameworkElement = TryCast(sender, FrameworkElement)
            If elt IsNot Nothing Then
                Dim data As MapShapeData = TryCast(elt.DataContext, MapShapeData)
                data.UseHighlightFill()
            End If
        End Sub

        Private Sub Visualization_MouseLeave(sender As Object, e As MouseEventArgs)
            ' Use regular fill when mouse leave the shape.
            Dim elt As FrameworkElement = TryCast(sender, FrameworkElement)
            If elt IsNot Nothing Then
                Dim data As MapShapeData = TryCast(elt.DataContext, MapShapeData)
                data.UseRegularFill()
            End If
        End Sub
        ' << radmap-features-visualization-layer-input-events-block_2-vb

    End Class
End Namespace
