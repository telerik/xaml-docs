Imports System
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToScrollItem
        Inherits Window
        Private radgridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-how-to-scroll-item-example_1_scroll_to_the_last_row_and_last_column-vb
            radgridView.ScrollIntoViewAsync(radgridView.Items(radgridView.Items.Count - 1), radgridView.Columns(radgridView.Columns.Count - 1), New Action(Of FrameworkElement)(Sub(f) TryCast(f, GridViewRow).IsSelected = True)) 'the row
            'the column
            ' the callback method; if it is not necessary, you may set that parameter to null;
            ' << radgridview-columns-how-to-scroll-item-example_1_scroll_to_the_last_row_and_last_column-vb

            ' >> radgridview-columns-how-to-scroll-item-example_2_scroll_into_the_last_row_and_last_column_of_radgridview-vb
            radgridView.ScrollIndexIntoViewAsync(radgridView.Items.Count - 1, radgridView.Columns(radgridView.Columns.Count - 1), New Action(Of FrameworkElement)(Sub(f) TryCast(f, GridViewRow).IsSelected = True), Nothing) 'the row
            'the column
            ' the callback method; if it is not necessary, you may set that parameter to null;
            ' << radgridview-columns-how-to-scroll-item-example_2_scroll_into_the_last_row_and_last_column_of_radgridview-vb
        End Sub
    End Class
End Namespace
