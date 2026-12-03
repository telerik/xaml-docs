Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoRemoveSomeOfTheAvailableFilterOperators
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-remove-some-of-the-available-filter-operators-block_1-vb
        Private Sub OnRadGridViewFilterOperatorsLoading(sender As Object, e As Telerik.Windows.Controls.GridView.FilterOperatorsLoadingEventArgs)
            If Equals(e.Column.UniqueName, "HireDate") Then
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsEqualTo)
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNotEqualTo)

                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsGreaterThanOrEqualTo)
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsLessThanOrEqualTo)

                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNull)
                e.AvailableOperators.Remove(Telerik.Windows.Data.FilterOperator.IsNotNull)

                e.DefaultOperator1 = Telerik.Windows.Data.FilterOperator.IsGreaterThan
                e.DefaultOperator2 = Telerik.Windows.Data.FilterOperator.IsLessThan
            End If
        End Sub
        ' << radgridview-filtering-how-to-howto-remove-some-of-the-available-filter-operators-block_1-vb
    End Class
End Namespace
