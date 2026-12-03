Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class SortingHowToNone
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-sorting-how-to-none-block_1-vb
        Private Sub clubsGrid_Sorting(sender As Object, e As GridViewSortingEventArgs)
            If e.NewSortingState = SortingState.None Then
                e.NewSortingState = SortingState.Ascending
            End If
        End Sub
        ' << radgridview-sorting-how-to-none-block_1-vb
    End Class
End Namespace
