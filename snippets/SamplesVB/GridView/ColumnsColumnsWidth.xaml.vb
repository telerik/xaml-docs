Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumnsWidth
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetDefaultColumnWidth(clubsGrid As RadGridView)
            ' >> radgridview-columns-columns-width-block_2-vb
            clubsGrid.ColumnWidth = New GridViewLength(1, GridViewLengthUnitType.Star)
            ' << radgridview-columns-columns-width-block_2-vb
        End Sub

        Private Sub SetFirstColumnWidth(clubsGrid As RadGridView)
            ' >> radgridview-columns-columns-width-block_4-vb
            clubsGrid.Columns(0).Width = GridViewLength.Auto
            ' << radgridview-columns-columns-width-block_4-vb
        End Sub
    End Class
End Namespace
