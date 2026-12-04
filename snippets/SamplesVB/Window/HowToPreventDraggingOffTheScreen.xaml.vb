Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class HowToPreventDraggingOffTheScreen
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub RestrictDragging()
            ' >> radwindow-how-to-prevent-dragging-off-the-screen-block_2-vb
            Dim radWindow As RadWindow = New RadWindow()
            radWindow.IsRestricted = True
            ' << radwindow-how-to-prevent-dragging-off-the-screen-block_2-vb
        End Sub

    End Class
End Namespace
