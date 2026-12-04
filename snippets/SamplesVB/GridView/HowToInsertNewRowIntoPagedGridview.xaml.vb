Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToInsertNewRowIntoPagedGridview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-insert-new-row-into-paged-gridview-block_1-vb
        Private Sub clubsGrid_AddingNewDataItem(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewAddingNewEventArgs)
            Dispatcher.BeginInvoke(New Action(Sub() CType(sender, RadGridView).Items.MoveToLastPage()))
        End Sub
        ' << radgridview-how-to-insert-new-row-into-paged-gridview-block_1-vb
    End Class
End Namespace
