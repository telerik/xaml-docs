Imports Telerik.Windows.Controls
Imports System.Windows

Namespace RadWindowSamples
    Public Partial Class RadWindowControl3
        Inherits RadWindow
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwindow-how-to-use-keyboard-to-get-user-response-block_3-vb
        Private Sub OnButtonAcceptClicked(sender As Object, e As RoutedEventArgs)
            DialogResult = True
            Close()
        End Sub
        Private Sub OnButtonCancelClicked(sender As Object, e As RoutedEventArgs)
            DialogResult = False
            Close()
        End Sub
        ' << radwindow-how-to-use-keyboard-to-get-user-response-block_3-vb

    End Class
End Namespace
