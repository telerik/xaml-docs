Imports System
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsReorderingColumns
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-reordering-columns-example_2_disable_reordering_in_code-vb
            Me.radGridView.CanUserReorderColumns = False
            ' << radgridview-columns-reordering-columns-example_2_disable_reordering_in_code-vb

            ' >> radgridview-columns-reordering-columns-example_4_disable_reordering_for_a_particular_column_in_code-vb
            Me.radGridView.Columns(0).IsReorderable = False
            ' << radgridview-columns-reordering-columns-example_4_disable_reordering_for_a_particular_column_in_code-vb

            ' >> radgridview-columns-reordering-columns-example_6_reorder_using_displayindex_in_code-vb
            Me.radGridView.Columns(0).DisplayIndex = 0
            Me.radGridView.Columns(1).DisplayIndex = 2
            Me.radGridView.Columns(2).DisplayIndex = 1
            ' << radgridview-columns-reordering-columns-example_6_reorder_using_displayindex_in_code-vb

            ' >> radgridview-columns-reordering-columns-example_8_using_the_scrollingsettingsbehavior_in_code-vb
            ScrollViewer.SetHorizontalScrollBarVisibility(Me.radGridView, ScrollBarVisibility.Visible)
            ScrollingSettingsBehavior.SetIsEnabled(Me.radGridView, True)
            Call ScrollingSettingsBehavior.SetScrollAreaPadding(Me.radGridView, New Thickness(5, 20, 5, 20))
            ScrollingSettingsBehavior.SetScrollStep(Me.radGridView, 1.5)
            Call ScrollingSettingsBehavior.SetScrollStepTime(Me.radGridView, New TimeSpan(0, 0, 0, 5))
            ' << radgridview-columns-reordering-columns-example_8_using_the_scrollingsettingsbehavior_in_code-vb
        End Sub
    End Class
End Namespace
