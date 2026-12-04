Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radscheduleview-getting-started-getting-started-block_3-vb
    Public Class MyViewModel
        Private appointmentsField As ObservableCollection(Of Appointment)

        Public ReadOnly Property Appointments As ObservableCollection(Of Appointment)
            Get
                If appointmentsField Is Nothing Then
                    appointmentsField = CreateAppointments()
                End If
                Return appointmentsField
            End Get
        End Property

        Private Function CreateAppointments() As ObservableCollection(Of Appointment)
            Dim apps As ObservableCollection(Of Appointment) = New ObservableCollection(Of Appointment)()

            Dim app1 = New Appointment() With {
    .Subject = "Front-End Meeting",
    .Start = Date.Today.AddHours(9),
    .[End] = Date.Today.AddHours(10)
}
            apps.Add(app1)

            Dim app2 = New Appointment() With {
    .Subject = "Planning Meeting",
    .Start = Date.Today.AddHours(11),
    .[End] = Date.Today.AddHours(12)
}
            apps.Add(app2)

            Return apps
        End Function
    End Class
    ' << radscheduleview-getting-started-getting-started-block_3-vb
End Namespace
