Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ContextMenu
    Public Partial Class HowToSelectTheClickedItemOfRadtreeview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_3-vb
        Private Sub RadContextMenu_Opened3(sender As Object, e As RoutedEventArgs)
        End Sub
        ' << radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_3-vb

        ' >> radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_4-vb
        Private Sub RadContextMenu_Opened4(sender As Object, e As RoutedEventArgs)
            Dim item As RadTreeViewItem = Me.radContextMenu.GetClickedElement(Of RadTreeViewItem)()
        End Sub
        ' << radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_4-vb

        ' >> radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_5-vb
        Private Sub RadContextMenu_Opened(sender As Object, e As RoutedEventArgs)
            Dim item As RadTreeViewItem = Me.radContextMenu.GetClickedElement(Of RadTreeViewItem)()
            If item IsNot Nothing Then
                Me.radTreeView.SelectedItem = item
            End If
        End Sub
        ' << radcontextmenu-how-to-select-the-clicked-item-of-radtreeview-block_5-vb
    End Class
End Namespace
