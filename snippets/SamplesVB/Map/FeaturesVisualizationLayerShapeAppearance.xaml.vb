Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Windows.Input
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerShapeAppearance
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-visualization-layer-shape-appearance-block_2-vb
        Public Partial Class HighlightShapeOnMouseClick
            Inherits UserControl
            Private Sub MapShapeVisualizationCreated(sender As Object, e As MapShapeOperationEventArgs)
                If e.Visualization IsNot Nothing Then
                    ' Attach mouse events to the map shape visualization.
                    AddHandler e.Visualization.MouseLeftButtonDown, AddressOf Visualization_MouseLeftButtonDown
                End If
            End Sub

            Private Sub MapShapeVisualizationRemoved(sender As Object, e As MapShapeOperationEventArgs)
                If e.Visualization IsNot Nothing Then
                    ' Detach mouse events to the map shape visualization.
                    RemoveHandler e.Visualization.MouseLeftButtonDown, AddressOf Visualization_MouseLeftButtonDown
                End If
            End Sub

            Private Sub Visualization_MouseLeftButtonDown(sender As Object, e As MouseButtonEventArgs)
                Dim elt As FrameworkElement = TryCast(sender, FrameworkElement)
                If elt IsNot Nothing Then
                    Dim data As MapShapeData = TryCast(elt.DataContext, MapShapeData)
                    If data.IsHighlighted Then
                        data.UseRegularFill()
                    Else
                        data.UseHighlightFill()
                    End If
                End If

                e.Handled = True
            End Sub
        End Class

        ' << radmap-features-visualization-layer-shape-appearance-block_2-vb
        Private Sub MapShapeVisualizationCreated(sender As Object, e As MapShapeOperationEventArgs)

        End Sub

        Private Sub MapShapeVisualizationRemoved(sender As Object, e As MapShapeOperationEventArgs)

        End Sub
    End Class
End Namespace
