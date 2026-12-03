Imports System
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls.GridView.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsFrozenColumns
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-frozen-columns-setting_leftfrozencolumncount-vb
            Me.radGridView.LeftFrozenColumnCount = 2
            ' << radgridview-columns-frozen-columns-setting_leftfrozencolumncount-vb

            ' >> radgridview-columns-frozen-columns-setting_rightfrozencolumncount-vb
            Me.radGridView.RightFrozenColumnCount = 2
            ' << radgridview-columns-frozen-columns-setting_rightfrozencolumncount-vb

            ' >> radgridview-columns-frozen-columns-subscribing_to_the_frozencolumnschanged_event-vb
            AddHandler Me.gridView.FrozenColumnsChanged, New EventHandler(Of FrozenColumnsChangedEventArgs)(AddressOf gridView_FrozenColumnsChanged)
            ' << radgridview-columns-frozen-columns-subscribing_to_the_frozencolumnschanged_event-vb

            ' >> radgridview-columns-frozen-columns-setting_the_leftfrozencolumnsplitterthreshold_and_rightfrozencolumnsplitterthreshold_properties-vb
            Me.radGridView.LeftFrozenColumnSplitterThreshold = 0.3
            Me.radGridView.RightFrozenColumnSplitterThreshold = 0.7
            ' << radgridview-columns-frozen-columns-setting_the_leftfrozencolumnsplitterthreshold_and_rightfrozencolumnsplitterthreshold_properties-vb
        End Sub

        ' >> radgridview-columns-frozen-columns-using_the_frozencolumnschanged_event-vb
        Private Sub gridView_FrozenColumnsChanged(sender As Object, e As FrozenColumnsChangedEventArgs)
            Dim msg = "Added: " & String.Join(", ", e.AddedFrozenColumns.Select(Function(x) x.UniqueName)) & vbLf & "Removed: " & String.Join(", ", e.RemovedFrozenColumns.Select(Function(x) x.UniqueName)) & vbLf & "All: " & String.Join(", ", e.AllFrozenColumns.Select(Function(x) x.UniqueName))
            MessageBox.Show(msg)
        End Sub
        ' << radgridview-columns-frozen-columns-using_the_frozencolumnschanged_event-vb


    End Class
End Namespace
