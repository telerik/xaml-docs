Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesResizing
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub DisableResizing()
            ' >> radwindow-features-resizing-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.ResizeMode = ResizeMode.NoResize
            ' << radwindow-features-resizing-block_2-vb
        End Sub

    End Class
End Namespace
