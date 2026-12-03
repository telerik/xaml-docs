Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingHowToGetAggregates
        Inherits Window
        Private radGridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-grouping-how-to-get-aggregates-example_1_obtaining_group_aggregates-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            For Each item As QueryableCollectionViewGroup In radGridView.Items.Groups
                If item.Key.Equals("24") Then
                    Call MessageBox.Show(item.AggregateResults(0).FormattedValue.ToString())
                End If
            Next
        End Sub
        ' << radgridview-grouping-how-to-get-aggregates-example_1_obtaining_group_aggregates-vb
    End Class
End Namespace
