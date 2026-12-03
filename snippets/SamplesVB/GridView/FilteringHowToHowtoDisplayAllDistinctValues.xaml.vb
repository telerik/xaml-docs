Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoDisplayAllDistinctValues
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-display-all-distinct-values-block_1-vb
        Private Sub OnRadGridViewDistinctValuesLoading(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
            e.ItemsSource = CType(sender, RadGridView).GetDistinctValues(e.Column, False)
        End Sub
        ' << radgridview-filtering-how-to-howto-display-all-distinct-values-block_1-vb

        ' >> radgridview-filtering-how-to-howto-display-all-distinct-values-block_2-vb
        Private Sub OnRadGridViewDistinctValuesLoading2(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
            e.ItemsSource = CType(sender, RadGridView).GetDistinctValues(e.Column, True, 15)
        End Sub
        ' << radgridview-filtering-how-to-howto-display-all-distinct-values-block_2-vb

        ' >> radgridview-filtering-how-to-howto-display-all-distinct-values-block_3-vb
        Private Sub OnRadGridViewFiltered(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewFilteredEventArgs)
            For Each item In e.ColumnFilterDescriptor.DistinctFilter.FilterDescriptors
                item.IsCaseSensitive = False
            Next
        End Sub

        Private Sub OnRadGridViewDistinctValuesLoading3(sender As Object, e As Telerik.Windows.Controls.GridView.GridViewDistinctValuesLoadingEventArgs)
            e.ItemsSource = CType(sender, RadGridView).GetDistinctValues(e.Column, False).OfType(Of String)().[Select](Function(x) x.ToLower()).Distinct()
        End Sub
        ' << radgridview-filtering-how-to-howto-display-all-distinct-values-block_3-vb
    End Class
End Namespace
