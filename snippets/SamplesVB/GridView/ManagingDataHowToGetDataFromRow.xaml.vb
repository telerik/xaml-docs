Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ManagingDataHowToGetDataFromRow
        Inherits Window
        Private clubsGrid As RadGridView
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-managing-data-how-to-get-data-from-row-block_1-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Dim club As Club = TryCast(clubsGrid.SelectedItem, Club)
            Dim message = String.Format("Name: {0} " & vbLf & " Established: {1} " & vbLf & " Capacity: {2}", club.Name, club.Established, club.StadiumCapacity)
            MessageBox.Show(message)
        End Sub
        ' << radgridview-managing-data-how-to-get-data-from-row-block_1-vb

        ' >> radgridview-managing-data-how-to-get-data-from-row-block_2-vb
        Private Sub clubsGrid_RowActivated(sender As Object, e As RowEventArgs)
            Dim row = TryCast(e.Row, GridViewRow)
            Dim club As Club = TryCast(row.Item, Club)
            Dim message = String.Format("Name: {0} " & vbLf & " Established: {1} " & vbLf & " Capacity: {2}", club.Name, club.Established, club.StadiumCapacity)
            MessageBox.Show(message)
        End Sub
        ' << radgridview-managing-data-how-to-get-data-from-row-block_2-vb
    End Class
End Namespace
