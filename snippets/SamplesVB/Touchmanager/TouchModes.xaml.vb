Imports System.Windows
Imports Telerik.Windows.Input.Touch

Namespace WpfApplication.SamplesCS.Touchmanager
    Public Partial Class TouchModes
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> touchmanager-touch-modes-block_3-vb
            Telerik.Windows.Input.Touch.TouchManager.SetTouchMode(Me.element, TouchMode.HitTestVisible)
            ' << touchmanager-touch-modes-block_3-vb
        End Sub

    End Class
End Namespace
