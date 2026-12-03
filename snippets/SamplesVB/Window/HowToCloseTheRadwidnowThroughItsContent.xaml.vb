Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class HowToCloseTheRadwidnowThroughItsContent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwindow-how-to-close-the-radwidnow-through-its-content-block_4-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Close()
        End Sub
        ' << radwindow-how-to-close-the-radwidnow-through-its-content-block_4-vb
        Friend Class Wrapper
            Inherits Window
            ' >> radwindow-how-to-close-the-radwidnow-through-its-content-block_7-vb
            Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
                Dim window As RadWindow = ParentOfType(Of RadWindow)()
                window.Close()
            End Sub
            ' << radwindow-how-to-close-the-radwidnow-through-its-content-block_7-vb
        End Class
    End Class
End Namespace
