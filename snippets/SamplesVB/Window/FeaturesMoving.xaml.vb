Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class FeaturesMoving
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub DisableMoving()
            ' >> radwindow-features-moving-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.CanMove = False
            ' << radwindow-features-moving-block_2-vb
        End Sub

    End Class
End Namespace
