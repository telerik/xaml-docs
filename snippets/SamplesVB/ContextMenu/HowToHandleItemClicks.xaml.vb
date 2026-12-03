Imports Telerik.Windows.Controls
Imports Telerik.Windows
Imports System.Windows

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Partial Class HowToHandleItemClicks
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcontextmenu-how-to-handle-item-clicks-block_2-vb
        Private Sub RadMenuItem_Click(sender As Object, e As RadRoutedEventArgs)
            Dim item As RadMenuItem = TryCast(sender, RadMenuItem)
            'implement the logic regarding the instance here.
        End Sub
        ' << radcontextmenu-how-to-handle-item-clicks-block_2-vb

        ' >> radcontextmenu-how-to-handle-item-clicks-block_4-vb
        Private Sub radContextMenu_ItemClick(sender As Object, e As RadRoutedEventArgs)
            Dim item As RadMenuItem = TryCast(e.OriginalSource, RadMenuItem)
            'implement the logic regarding the instance here.
        End Sub
        ' << radcontextmenu-how-to-handle-item-clicks-block_4-vb
    End Class
End Namespace
