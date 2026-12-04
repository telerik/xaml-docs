Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class RowDetailsProgramming
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-row-details-programming-example_2_setting_the_background_of_the_detailselement-vb
        Private Sub radGridView_LoadingRowDetails(sender As Object, e As GridViewRowDetailsEventArgs)
            Dim element As StackPanel = TryCast(e.DetailsElement, StackPanel)
            If e.Row.IsAlternating Then
                element.Background = New SolidColorBrush(Colors.Black)
            Else
                element.Background = New SolidColorBrush(Colors.White)
            End If
        End Sub
        ' << radgridview-row-details-programming-example_2_setting_the_background_of_the_detailselement-vb

        ' >> radgridview-row-details-programming-example_3_accessing_the_expanded_item-vb
        Private Sub clubsGrid_LoadingRowDetails(sender As Object, e As GridViewRowDetailsEventArgs)
            Dim club = TryCast(e.Row.DataContext, Club)
        End Sub
        ' << radgridview-row-details-programming-example_3_accessing_the_expanded_item-vb
    End Class
End Namespace
