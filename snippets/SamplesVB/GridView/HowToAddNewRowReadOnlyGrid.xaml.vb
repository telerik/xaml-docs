Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToAddNewRowReadOnlyGrid
        Inherits Window
        Private myGridView As RadGridView
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-add-new-row-read-only-grid-example_1_inser_new_row_in_readonly_radgridview-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Dim item = New Club() With {
                .Name = "New Club"
            }
            myGridView.Items.AddNewItem(item)
            myGridView.SelectedItem = item ' select the new row if required
        End Sub
        ' << radgridview-how-to-add-new-row-read-only-grid-example_1_inser_new_row_in_readonly_radgridview-vb
    End Class
End Namespace
