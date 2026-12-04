Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesClosing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowAndCloseWindow()
            ' >> radwindow-features-closing-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Show()
            '...
            radWindow.Close()
            ' << radwindow-features-closing-block_2-vb
        End Sub

        Private Sub PreventWindowClose()
            ' >> radwindow-features-closing-block_4-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.CanClose = False
            ' << radwindow-features-closing-block_4-vb
        End Sub

        ' >> radwindow-features-closing-block_6-vb
        Private Sub RadWindow_PreviewClosed(sender As Object, e As WindowPreviewClosedEventArgs)
            e.Cancel = True
        End Sub
        ' << radwindow-features-closing-block_6-vb

    End Class
End Namespace
