Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToHowtoDeferFilteringUntilTheFilterButtonIsClicked
        Inherits Window
        Private GridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-howto-defer-filtering-until-the-filter-button-is-clicked-example_1_set_the_isfilteringdeferred_on_all_columns-vb
        Private Sub GridView_Loaded(sender As Object, e As RoutedEventArgs)
            For Each column In GridView.Columns
                column.IsFilteringDeferred = True
            Next
        End Sub
        ' << radgridview-filtering-how-to-howto-defer-filtering-until-the-filter-button-is-clicked-example_1_set_the_isfilteringdeferred_on_all_columns-vb
    End Class
End Namespace
