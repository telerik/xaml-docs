Imports System.Windows

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesRaddiagramsUndoRedo
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-features-raddiagrams-undo-redo-block_2-vb
        Private Sub Undo(sender As Object, e As RoutedEventArgs)
            Me.diagram.Undo()
        End Sub

        Private Sub Redo(sender As Object, e As RoutedEventArgs)
            Me.diagram.Redo()
        End Sub
        ' << raddiagram-features-raddiagrams-undo-redo-block_2-vb
    End Class
End Namespace
