Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Calendar
    Public Partial Class FeaturesEvents
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcalendar-features-events-block_3-vb
            Me.LayoutRoot.AddHandler(RadCalendar.SelectionChangedEvent, New SelectionChangedEventHandler(AddressOf OnCalendarSelectionChanged))
            ' << radcalendar-features-events-block_3-vb
        End Sub
        Private Sub OnCalendarSelectionChanged(sender As Object, e As SelectionChangedEventArgs)
        End Sub

        Public Partial Class Default_Cs
            Inherits UserControl
            Private Sub InitializeComponent()

            End Sub
            Private calendar As RadCalendar
            Private message As TextBox
            ' >> radcalendar-features-events-block_1-vb
            Public Sub New()
                InitializeComponent()
                AddHandler calendar.SelectionChanged, AddressOf calendar_SelectionChanged

                AddHandler calendar.SelectionChanged, AddressOf calendar_SelectionChanged
            End Sub

            Private Sub calendar_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)
                message.Text = String.Format("{0} dates have been selected.", calendar.SelectedDates.Count)
            End Sub
            ' << radcalendar-features-events-block_1-vb
        End Class



    End Class

End Namespace
