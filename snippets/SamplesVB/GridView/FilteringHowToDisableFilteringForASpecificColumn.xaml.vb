Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FilteringHowToDisableFilteringForASpecificColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-filtering-how-to-disable-filtering-for-a-specific-column-example_2_disable_the_filtering_of_the_name_column_when_generating_it-vb
        Private Sub Grid_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            If Equals(e.ItemPropertyInfo.Name, "Name") Then
                e.Column.IsFilterable = False
            End If
        End Sub
        ' << radgridview-filtering-how-to-disable-filtering-for-a-specific-column-example_2_disable_the_filtering_of_the_name_column_when_generating_it-vb
    End Class
End Namespace
