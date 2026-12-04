Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-filtering-block_1-vb
        Public ReadOnly Property AppointmentsFilter As Predicate(Of IAppointment)
            Get
                Return AddressOf Filter
            End Get
        End Property

        Public Function Filter(appointment As IAppointment) As Boolean
            Dim app = TryCast(appointment, Appointment)
            Return app IsNot Nothing AndAlso TodaysAppointments(app)
        End Function

        Public Function TodaysAppointments(app As Appointment) As Boolean
            Return app IsNot Nothing AndAlso app.Start.Date = Date.Today
        End Function
        ' << radscheduleview-features-filtering-block_1-vb

        ' >> radscheduleview-features-filtering-block_3-vb
        Public ReadOnly Property OccurenceFilter As Predicate(Of IOccurrence)
            Get
                Return AddressOf Filter
            End Get
        End Property

        Public Function Filter(occurance As IOccurrence) As Boolean
            Dim occ = TryCast(occurance, Occurrence)
            Return occ IsNot Nothing AndAlso IsOccurenceShort(occ)
        End Function

        Public Function IsOccurenceShort(occ As Occurrence) As Boolean
            Return occ.End - occ.Start <= TimeSpan.FromHours(1)
        End Function
        ' << radscheduleview-features-filtering-block_3-vb

    End Class
End Namespace
