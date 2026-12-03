Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ComboBox
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SubscribeToDropDownOpened()
            ' >> radcombobox-events-overview-example_2_subscribing_to_an_event_in_code-vb
            AddHandler Me.radComboBox.DropDownOpened, AddressOf Me.RadComboBox_DropDownOpened
            ' << radcombobox-events-overview-example_2_subscribing_to_an_event_in_code-vb
        End Sub

        ' >> radcombobox-events-overview-example_3_dropdownopened_event_handler-vb
        Private Sub RadComboBox_DropDownOpened(sender As Object, e As EventArgs)
            Dim radComboBox = CType(sender, RadComboBox)
        End Sub
        ' << radcombobox-events-overview-example_3_dropdownopened_event_handler-vb

        ' >> radcombobox-events-overview-example_4_dropdownclosed_event_handler-vb
        Private Sub RadComboBox_DropDownClosed(sender As Object, e As EventArgs)
            Dim radComboBox = CType(sender, RadComboBox)
        End Sub
        ' << radcombobox-events-overview-example_4_dropdownclosed_event_handler-vb

        ' >> radcombobox-events-overview-example_5_selectionchanged_event_handler-vb
        Private Sub RadComboBox_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            Dim radComboBox = CType(sender, RadComboBox)
            Dim selectedItems = e.AddedItems
            Dim unselectedItems = e.RemovedItems
        End Sub
        ' << radcombobox-events-overview-example_5_selectionchanged_event_handler-vb
    End Class
End Namespace
