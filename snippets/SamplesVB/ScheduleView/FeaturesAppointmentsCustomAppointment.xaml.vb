Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Linq
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesAppointmentsCustomAppointment
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-appointments-custom-appointment-block_2-vb
        Public Class Task
            Inherits Appointment
            Private isDoneField As Boolean
            Public Property IsDone As Boolean
                Get
                    Return Storage(Of Task)().isDoneField
                End Get
                Set(value As Boolean)
                    Dim storage = Me.Storage(Of Task)()
                    If storage.isDoneField <> value Then
                        storage.isDoneField = value
                        OnPropertyChanged(Function() IsDone)
                    End If
                End Set
            End Property
            Public Overrides Function Copy() As IAppointment
                Dim newAppointment = New Task()
                newAppointment.CopyFrom(Me)
                Return newAppointment
            End Function
            Public Overrides Sub CopyFrom(other As IAppointment)
                Dim task = TryCast(other, Task)
                If task IsNot Nothing Then
                    IsDone = task.IsDone
                End If
                MyBase.CopyFrom(other)
            End Sub
        End Class
        ' << radscheduleview-features-appointments-custom-appointment-block_2-vb

        Private scheduleView As RadScheduleView
        ' >> radscheduleview-features-appointments-custom-appointment-block_4-vb
        Public Sub SetAppointmentSource()
            ' "this.scheduleView" refers to the RadScheduleView instance that we are targetting
            scheduleView.AppointmentsSource = New TasksCollection()
        End Sub

        Public Class TasksCollection
            Inherits ObservableCollection(Of Task)
            Public Sub New()
                Dim today = Date.Today
                For Each t In Enumerable.Range(9, 14).[Select](Function(i) New Task With {
.Start = today.AddMinutes(i * 60 + 15),
.[End] = today.AddMinutes((i + 1) * 60),
.Subject = String.Format("Task num. {0}", i),
.IsDone = today.AddMinutes((i + 1) * 60) < Date.Now
})
                    Add(t)
                Next
            End Sub
        End Class
        ' << radscheduleview-features-appointments-custom-appointment-block_4-vb

    End Class
End Namespace
