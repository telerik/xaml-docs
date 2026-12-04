Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class HowtoAddRadcomboboxToEditappointmentdialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_1-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Public Property Locations As ObservableCollection(Of String)
            Public Property Appointments As ObservableCollection(Of Appointment)

            Public Sub New()
                Appointments = New ObservableCollection(Of Appointment)()
                Locations = New ObservableCollection(Of String)() From {
                    "Sofia-301 Dobrudja",
                    "Sofia-303 Trakia",
                    "Sofia-304 Rose Fields",
                    "Sofia-405 Iskar",
                    "Sofia-605 Pirin"
                }
            End Sub
        End Class
        ' << radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_1-vb


        Private Sub SetDataContext()
            ' >> radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_4-vb
            Me.scheduleView1.DataContext = New MainViewModel()
            ' << radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_4-vb
        End Sub

    End Class
End Namespace
