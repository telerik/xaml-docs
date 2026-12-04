Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoHideTheFilterButton
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-hide-the-filter-button-example_2_hide_filter_button_in_code_behind-vb

        Private Sub Grid_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            If e.ItemPropertyInfo.PropertyType Is GetType(String) Then
                e.Column.IsFilteringDeferred = False
                e.Column.ShowFilterButton = False
            End If
        End Sub
        ' << radgridview-filtering-how-to-howto-hide-the-filter-button-example_2_hide_filter_button_in_code_behind-vb
    End Class
End Namespace
