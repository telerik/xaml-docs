Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.TreeListView
    Public Partial Class FeaturesFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreelistview-features-filtering-block_1-vb

        Private Sub radTreeListView_DistinctValuesLoading(sender As Object, e As GridViewDistinctValuesLoadingEventArgs)
            e.ItemsSource = WarehouseService.GetNames()
        End Sub
        ' << radtreelistview-features-filtering-block_1-vb

    End Class
End Namespace
