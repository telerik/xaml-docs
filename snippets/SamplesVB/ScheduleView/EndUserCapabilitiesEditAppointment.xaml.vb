Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class EndUserCapabilitiesEditAppointment
        Inherits Window
        Private radScheduleView As RadScheduleView
        Public Sub New()
            Me.InitializeComponent()
            Dim appointment As Appointment = New Appointment()
            ' >> radscheduleview-end-user-capabilities-edit-appointment-block_2-vb
            If radScheduleView.BeginEdit(appointment) Then
                appointment.Subject = "New Subject"
                radScheduleView.Commit()
            End If
            ' << radscheduleview-end-user-capabilities-edit-appointment-block_2-vb
        End Sub



    End Class
End Namespace
