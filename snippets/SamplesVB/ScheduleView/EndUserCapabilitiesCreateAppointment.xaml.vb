Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class EndUserCapabilitiesCreateAppointment
        Inherits Window
        Private radScheduleView As RadScheduleView
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-end-user-capabilities-create-appointment-block_2-vb
            Dim appointment As IAppointment = radScheduleView.CreateNew()
            appointment.Start = Date.Now
            appointment.End = Date.Now.AddHours(1)
            appointment.Subject = "New appointment"
            radScheduleView.Commit()
            ' << radscheduleview-end-user-capabilities-create-appointment-block_2-vb
        End Sub



    End Class
End Namespace
