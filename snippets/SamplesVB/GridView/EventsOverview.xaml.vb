Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-events-overview-example_1_shows_if_the_row_is_expanded-vb
        Private Sub ClubsGrid_RowIsExpandedChanged(sender As Object, e As RowEventArgs)
            Dim row = TryCast(e.Row, GridViewRow)
            Call MessageBox.Show(row.IsExpanded.ToString())
        End Sub
        ' << radgridview-events-overview-example_1_shows_if_the_row_is_expanded-vb

        ' >> radgridview-events-overview-example_2_cancel_the_expanding-vb
        Private Sub ClubsGrid_RowIsExpandedChanging(sender As Object, e As RowCancelEventArgs)
            e.Cancel = True
        End Sub
        ' << radgridview-events-overview-example_2_cancel_the_expanding-vb
    End Class
End Namespace
