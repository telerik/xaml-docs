Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class HowToFreezeTheLayout
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-how-to-freeze-the-layout-block_5-vb
        Private Sub DisableMenu()
            Me.radPane1.ContextMenuTemplate = Nothing
            Me.radPane2.ContextMenuTemplate = Nothing
            Me.radPane3.ContextMenuTemplate = Nothing
            Me.radPane4.ContextMenuTemplate = Nothing
        End Sub
        ' << raddocking-how-to-freeze-the-layout-block_5-vb
    End Class
End Namespace
