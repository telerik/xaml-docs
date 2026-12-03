Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesModalWindows
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ShowNonModalWindow()
            ' >> radwindow-features-modal-windows-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.Show()
            ' << radwindow-features-modal-windows-block_2-vb
        End Sub

        Private Sub ShowModalWindow()
            ' >> radwindow-features-modal-windows-block_4-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.ShowDialog()
            ' << radwindow-features-modal-windows-block_4-vb
        End Sub

    End Class
End Namespace
