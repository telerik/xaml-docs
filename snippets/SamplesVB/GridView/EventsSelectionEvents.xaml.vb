Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsSelectionEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-events-selection-events-subscribing_to_the_selectionchanging_event-vb
        Private Sub SelectionChanging(sender As Object, e As SelectionChangingEventArgs)
        End Sub
        ' << radgridview-events-selection-events-subscribing_to_the_selectionchanging_event-vb

        ' >> radgridview-events-selection-events-subscribing_to_the_selectionchanged_event-vb
        Private Sub SelectionChanged(sender As Object, e As SelectionChangeEventArgs)
        End Sub
        ' << radgridview-events-selection-events-subscribing_to_the_selectionchanged_event-vb

        ' >> radgridview-events-selection-events-subscribing_to_the_currentcellinfochanged_event-vb
        Private Sub CurrentCellInfoChanged(sender As Object, e As GridViewCurrentCellInfoChangedEventArgs)
        End Sub
        ' << radgridview-events-selection-events-subscribing_to_the_currentcellinfochanged_event-vb

        ' >> radgridview-events-selection-events-subscribing_to_the_selectedcellschanging_event-vb
        Private Sub SelectedCellsChanging(sender As Object, e As GridViewSelectedCellsChangingEventArgs)
        End Sub
        ' << radgridview-events-selection-events-subscribing_to_the_selectedcellschanging_event-vb

        ' >> radgridview-events-selection-events-subscribing_to_the_selectedcellschanged_event-vb
        Private Sub SelectedCellsChanged(sender As Object, e As GridViewSelectedCellsChangedEventArgs)
        End Sub
        ' << radgridview-events-selection-events-subscribing_to_the_selectedcellschanged_event-vb
    End Class
End Namespace
