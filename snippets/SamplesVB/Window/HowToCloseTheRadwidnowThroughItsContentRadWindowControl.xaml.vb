Imports Telerik.Windows.Controls
Imports System.Windows

Namespace RadWindowSamples
    Public Partial Class RadWindowControl2
        Inherits RadWindow
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwindow-how-to-close-the-radwidnow-through-its-content-block_7-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Dim window As RadWindow = ParentOfType(Of RadWindow)()
            window.Close()
        End Sub
        ' << radwindow-how-to-close-the-radwidnow-through-its-content-block_7-vb

    End Class
End Namespace
