Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class HowToGetItemByPath
        Inherits Window
        Private radTreeView As RadTreeView
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-how-to-get-item-by-path-block_4-vb
        Private Sub GetTreeViewItemByPath()
            Dim path = "Sport Categories|Football|Soccer"
            Dim targetItem = radTreeView.GetItemByPath(path, "|")
        End Sub
        ' << radtreeview-how-to-get-item-by-path-block_4-vb

        ' >> radtreeview-how-to-get-item-by-path-block_6-vb
        Private Sub AddEventHandler()
            AddHandler radTreeView.Loaded, New RoutedEventHandler(AddressOf radTreeView_Loaded)
        End Sub
        Private Sub radTreeView_Loaded(sender As Object, e As RoutedEventArgs)
            ' If the treeview is data bound, use the
            ' GetItemByPath method here - when the treeview has already loaded.
        End Sub
        ' << radtreeview-how-to-get-item-by-path-block_6-vb

        ' >> radtreeview-how-to-get-item-by-path-block_8-vb
        Private Sub GetTreeViewItemByPath2()
            Dim path = "Sport Categories|Football|Soccer"
            radTreeView.PathSeparator = "|"
            Dim targetItem = radTreeView.GetItemByPath(path)
        End Sub
        ' << radtreeview-how-to-get-item-by-path-block_8-vb

    End Class
End Namespace
