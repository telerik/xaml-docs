Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsHowToSelectionchangedComboboxcolumn
        Inherits Window
        Private radGridView As RadGridView = New RadGridView()

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-vb
            radGridView.AddHandler(Primitives.Selector.SelectionChangedEvent, New SelectionChangedEventHandler(AddressOf OnSelectionChanged))
            ' << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-vb

        End Sub


        ' >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-vb
        Private Sub OnSelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            If e.RemovedItems.Count > 0 Then
                'your code here
            End If
        End Sub
        ' << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-vb

        ' >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-vb
        'this.radGridView.AddHandler(RadComboBox.SelectionChangedEvent, new Telerik.Windows.Controls.SelectionChangedEventHandler(OnSelectionChanged));
        ' << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_1_add_a_handler_for_the_selectionchanged_event-vb

        ' >> radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-vb
        'private void OnSelectionChanged(object sender, Telerik.Windows.Controls.SelectionChangedEventArgs e)
        '{
        '    if (e.RemovedItems.Count > 0)
        '    {
        '        //your code here
        '    }
        '}
        ' << radgridview-columns-how-to-selectionchanged-comboboxcolumn-example_2_handle_the_selectionchanged_event-vb
    End Class
End Namespace
