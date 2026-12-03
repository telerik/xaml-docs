Imports System.Windows

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramToolsFeaturesDrawing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-diagram-tools-features-drawing-block_1-vb
        Private Sub Button_Click_PathTool(sender As Object, e As RoutedEventArgs)
            Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PathTool
        End Sub

        Private Sub Button_Click_PencilTool(sender As Object, e As RoutedEventArgs)
            Me.diagram.ActiveTool = Telerik.Windows.Diagrams.Core.MouseTool.PencilTool
        End Sub
        ' << raddiagram-diagram-tools-features-drawing-block_1-vb
    End Class
End Namespace
