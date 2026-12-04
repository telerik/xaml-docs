Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ScheduleView
Imports System
Imports System.Linq
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesScheduleviewLoadondemand
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radscheduleview-features-scheduleview-loadondemand-block_2-vb
        Private Sub ScheduleView_Loaded(sender As Object, e As RoutedEventArgs)
            Me.scheduleView.AppointmentsSource = GenerateAppointmentsForRange(New DateSpan(Date.Now, Date.Now.AddDays(2)))
            AddHandler Me.scheduleView.VisibleRangeChanged, AddressOf Me.ScheduleView_VisibleRangeChanged
        End Sub

        Private Sub ScheduleView_VisibleRangeChanged(sender As Object, e As EventArgs)
            Dim scheduleView = TryCast(sender, RadScheduleView)
            Dim range = scheduleView.VisibleRange
            scheduleView.AppointmentsSource = GenerateAppointmentsForRange(range)
        End Sub

        Private Function GenerateAppointmentsForRange(dateSpan As IDateSpan) As ObservableCollection(Of Appointment)
            Dim newSource As ObservableCollection(Of Appointment) = New ObservableCollection(Of Appointment)()

            newSource.AddRange(From i In Enumerable.Range(0, (dateSpan.End - dateSpan.Start).Days * 24) Select New Appointment() With {
.Subject = "Appointment" & i.ToString() & " " & dateSpan.Start.AddHours(i).ToShortDateString(),
.Start = dateSpan.Start.AddHours(i),
.[End] = dateSpan.Start.AddHours(i + 1)
})

            Return newSource
        End Function
        ' << radscheduleview-features-scheduleview-loadondemand-block_2-vb

        ' >> radscheduleview-features-scheduleview-loadondemand-block_4-vb
        Public Class ViewModel
            Inherits ViewModelBase
            Private visibleRangeChangedField As ICommand
            Private appointmentsField As ObservableCollection(Of Appointment)

            Public Sub New()
                Appointments = GenerateAppointmentsForRange(New DateSpan(Date.Now, Date.Now.AddDays(2)))
                VisibleRangeChanged = New DelegateCommand(AddressOf OnVisibleRangeExecuted, AddressOf OnVisibleRangeCanExecute)
            End Sub

            Public Property Appointments As ObservableCollection(Of Appointment)
                Get
                    Return appointmentsField
                End Get
                Private Set(value As ObservableCollection(Of Appointment))
                    appointmentsField = value
                    OnPropertyChanged("Appointments")
                End Set
            End Property

            Public Property VisibleRangeChanged As ICommand
                Get
                    Return visibleRangeChangedField
                End Get
                Set(value As ICommand)
                    visibleRangeChangedField = value
                End Set
            End Property

            Private Sub OnVisibleRangeExecuted(param As Object)
                ' The param is bound to the VisibleRange property in XAML
                GenerateAppointments(TryCast(param, IDateSpan))
            End Sub

            Private Function OnVisibleRangeCanExecute(param As Object) As Boolean
                Return param IsNot Nothing
            End Function

            Private Sub GenerateAppointments(dateSpan As IDateSpan)
                Dim newSource As ObservableCollection(Of Appointment) = New ObservableCollection(Of Appointment)()

                newSource.AddRange(From i In Enumerable.Range(0, (dateSpan.End - dateSpan.Start).Days * 24) Select New Appointment() With {
.Subject = "Appointment" & i.ToString() & " " & dateSpan.Start.AddHours(i).ToShortDateString(),
.Start = dateSpan.Start.AddHours(i),
.[End] = dateSpan.Start.AddHours(i + 1)
})

                Appointments = newSource
            End Sub
            Private Function GenerateAppointmentsForRange(dateSpan As IDateSpan) As ObservableCollection(Of Appointment)
                Dim newSource As ObservableCollection(Of Appointment) = New ObservableCollection(Of Appointment)()
                'Custom code

                Return newSource
            End Function
        End Class
        ' << radscheduleview-features-scheduleview-loadondemand-block_4-vb

    End Class
End Namespace
