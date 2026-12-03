Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class EndUserCapabilitiesDeleteAppointment
        Inherits Window
        Private appointment As Appointment
        Private radScheduleView As RadScheduleView
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-end-user-capabilities-delete-appointment-block_1-vb
            radScheduleView.Remove(appointment)
            ' << radscheduleview-end-user-capabilities-delete-appointment-block_1-vb
        End Sub



    End Class
End Namespace
