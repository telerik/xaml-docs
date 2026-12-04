Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.DataForm

    Public Partial Class HowToHowtoSelectionchangedComboboxfield
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.DataForm

    Public Class SelectionChangedComboboxfieldSample1
        Inherits Window
        Public Sub New()
            ' >> raddataform-how-to-howto-selectionchanged-comboboxfield-example_1_adding_event_handler_for_the_selectionchanged_event-vb
            [AddHandler](Primitives.Selector.SelectionChangedEvent, New SelectionChangedEventHandler(AddressOf OnSelectionChanged))
            ' << raddataform-how-to-howto-selectionchanged-comboboxfield-example_1_adding_event_handler_for_the_selectionchanged_event-vb
        End Sub

        ' >> raddataform-how-to-howto-selectionchanged-comboboxfield-example_2_check_if_any_items_were_unselected-vb
        Private Sub OnSelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            If e.RemovedItems.Count > 0 Then
                'your code here
            End If
        End Sub
        ' << raddataform-how-to-howto-selectionchanged-comboboxfield-example_2_check_if_any_items_were_unselected-vb
    End Class
End Namespace
