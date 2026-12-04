Imports System.Windows

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class HowtoHowToMoveTabUsingDragAndDrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-howto-how-to-move-tab-using-drag-and-drop-block_3-vb
        Private Sub EnableReordering()
            Me.radTabControl.AllowDragReorder = True
        End Sub
        ' << radtabcontrol-howto-how-to-move-tab-using-drag-and-drop-block_3-vb

    End Class
End Namespace
