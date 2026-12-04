Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TreeListView
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreelistview-events-block_1-vb
        Private Sub RadTreeListView_PreviewDragEnded(sender As Object, e As RadTreeListViewDragEndedEventArgs)
            Dim draggedItems = e.DraggedItems
        End Sub
        ' << radtreelistview-events-block_1-vb

    End Class
End Namespace
