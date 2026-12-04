Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoChangeTheDefaultSelectedFilterOperator
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-change-the-default-selected-filter-operator-block_1-vb
        Private Sub OnRadGridViewFilterOperatorsLoading(sender As Object, e As Telerik.Windows.Controls.GridView.FilterOperatorsLoadingEventArgs)
            If Equals(e.Column.UniqueName, "HireDate") Then
                e.DefaultOperator1 = Telerik.Windows.Data.FilterOperator.IsGreaterThan
                e.DefaultOperator2 = Telerik.Windows.Data.FilterOperator.IsLessThan
            End If
        End Sub
        ' << radgridview-filtering-how-to-howto-change-the-default-selected-filter-operator-block_1-vb
    End Class
End Namespace
