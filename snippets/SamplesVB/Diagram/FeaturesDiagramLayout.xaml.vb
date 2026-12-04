Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesDiagramLayout
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-features-diagram-layout-block_2-vb
        Private Sub Layout(sender As Object, e As RoutedEventArgs)
            Me.diagram.Layout()
        End Sub
        ' << raddiagram-features-diagram-layout-block_2-vb

        ' >> raddiagram-features-diagram-layout-block_4-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim settings As SugiyamaSettings = New SugiyamaSettings() With {
    .HorizontalDistance = 50,
    .VerticalDistance = 20,
    .Orientation = Orientation.Horizontal,
    .TotalMargin = New Size(20, 20),
    .ShapeMargin = New Size(10, 10)
}
            Me.diagram.Layout(LayoutType.Sugiyama, settings)
        End Sub
        ' << raddiagram-features-diagram-layout-block_4-vb


    End Class
    Friend Class Wrapper23
        Private diagram As RadDiagram
        ' >> raddiagram-features-diagram-layout-block_5-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim settings As TreeLayoutSettings = New TreeLayoutSettings() With {
    .TreeLayoutType = TreeLayoutType.TreeDown,
    .VerticalDistance = 20
}
            settings.Roots.Add(diagram.Shapes(0))
            diagram.Layout(LayoutType.Tree, settings)
        End Sub
        ' << raddiagram-features-diagram-layout-block_5-vb
    End Class

End Namespace
