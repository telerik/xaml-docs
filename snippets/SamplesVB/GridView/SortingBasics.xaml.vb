Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SortingBasics
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-sorting-basics-example_5_cancel_the_sorting_of_a_column-vb
        Private Sub radGridView_Sorting(sender As Object, e As GridViewSortingEventArgs)
            e.Cancel = True
        End Sub
        ' << radgridview-sorting-basics-example_5_cancel_the_sorting_of_a_column-vb

        ' >> radgridview-sorting-basics-example_7_change_the_textalignment_of_the_sorted_column-vb
        Private previousColumn As GridViewColumn
        Private Sub radGridView_Sorted(sender As Object, e As GridViewSortedEventArgs)
            If previousColumn IsNot Nothing Then
                previousColumn.TextAlignment = TextAlignment.Left
            End If

            e.Column.TextAlignment = TextAlignment.Right
            previousColumn = e.Column
        End Sub
        ' << radgridview-sorting-basics-example_7_change_the_textalignment_of_the_sorted_column-vb
    End Class
End Namespace
