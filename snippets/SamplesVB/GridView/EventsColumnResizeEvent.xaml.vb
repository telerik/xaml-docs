Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsColumnResizeEvent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-events-column-resize-event-example_1_subscribing_to_column_events-vb
            AddHandler Me.gridView.AutoGeneratingColumn, AddressOf Me.gridView_AutoGeneratingColumn
            ' << radgridview-events-column-resize-event-example_1_subscribing_to_column_events-vb
        End Sub

        ' >> radgridview-events-column-resize-event-example_2_cancelling_the_creation_of_datetime_columns-vb
        Private Sub gridView_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            If e.ItemPropertyInfo.PropertyType Is GetType(Date) Then
                e.Cancel = True
            End If
        End Sub
        ' << radgridview-events-column-resize-event-example_2_cancelling_the_creation_of_datetime_columns-vb

        ' >> radgridview-events-column-resize-event-example_3_disable_decreasing_the_column_width-vb
        Private Sub gridView_ColumnWidthChanging(sender As Object, e As ColumnWidthChangingEventArgs)
            If e.HorizontalChangeWidth.Value < 0 Then
                e.Cancel = True
            End If
        End Sub
        ' << radgridview-events-column-resize-event-example_3_disable_decreasing_the_column_width-vb
    End Class
End Namespace
